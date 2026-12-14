using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fin;

/// <summary>How one Fin service is reached: its name in messages, its key header, its key and its address.</summary>
internal sealed class FinServiceConfig
{
    public FinServiceConfig(string label, string keyHeader, string? apiKey, Uri baseUri, bool keyRequiredAtUse, string keyHint)
    {
        Label = label;
        KeyHeader = keyHeader;
        ApiKey = apiKey?.Trim() ?? "";
        BaseUri = baseUri;
        KeyRequiredAtUse = keyRequiredAtUse;
        KeyHint = keyHint;
    }

    /// <summary>The service's name in error messages, such as "FinGraph".</summary>
    public string Label { get; }
    /// <summary>The request header that carries the API key.</summary>
    public string KeyHeader { get; }
    public string ApiKey { get; }
    public Uri BaseUri { get; }
    /// <summary>When true a missing key fails the first call; otherwise requests go out without one (a member session authenticates them).</summary>
    public bool KeyRequiredAtUse { get; }
    /// <summary>What to tell the caller to set when the key is missing.</summary>
    public string KeyHint { get; }
}

internal sealed class FinHttpTransport
{
    /// <summary>A server Retry-After longer than this is not waited out: the call fails and reports it.</summary>
    internal static readonly TimeSpan MaxServerRetryAfter = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromSeconds(30);
    private static readonly HttpMethod PatchMethod = new("PATCH");
    internal static readonly JsonSerializerOptions ReadOptions = CreateSerializerOptions(omitNulls: false);
    internal static readonly JsonSerializerOptions WriteOptions = CreateSerializerOptions(omitNulls: true);
    private static readonly object RandomGate = new();
    private static readonly Random Jitter = new();
    private readonly HttpClient _http;
    private readonly FinClientOptions _options;
    private readonly FinServiceConfig _service;
    private readonly Uri _baseUri;

    /// <summary>Creates the transport for FinGraph, FinNews or FinSocial: the shared timeout and retry settings, that service's key and address.</summary>
    public FinHttpTransport(HttpClient http, FinClientOptions shared, FinServiceConfig service)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _options = (shared ?? throw new ArgumentNullException(nameof(shared))).Snapshot();
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _baseUri = service.BaseUri;
    }

    /// <summary>Waits between attempts. Replaceable so tests run without real delays.</summary>
    internal Func<TimeSpan, CancellationToken, Task> Delay { get; set; } = (delay, token) => Task.Delay(delay, token);

    public async Task<T> SendApiAsync<T>(string method, string pathAndQuery, object? body, string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var reply = await ExchangeAsync(method, pathAndQuery, body, idempotencyKey, cancellationToken).ConfigureAwait(false);
        if (!reply.Ok) throw Refusal(reply.Status, reply.Raw, reply.RetryAfter);
        if (string.IsNullOrWhiteSpace(reply.Raw))
            throw new FinApiException(reply.Status, $"The {_service.Label} API returned an empty response.", errorCode: "empty_response");
        try
        {
            using (var document = JsonDocument.Parse(reply.Raw))
            {
                // The /api routes wrap their data in an envelope that can say it failed even on HTTP 200.
                if (document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("isOk", out var ok) && ok.ValueKind == JsonValueKind.False)
                    throw Refusal(reply.Status, reply.Raw, reply.RetryAfter);
            }
            var value = JsonSerializer.Deserialize<T>(reply.Raw, ReadOptions);
            if (value is null)
                throw new FinApiException(reply.Status, $"The {_service.Label} API returned an empty response.", errorCode: "empty_response");
            return value;
        }
        catch (JsonException ex)
        {
            throw new FinApiException(reply.Status, $"The {_service.Label} API returned an invalid response.", innerException: ex,
                errorCode: "invalid_response");
        }
    }

    private async Task<Exchange> ExchangeAsync(string method, string path, object? body, string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_service.ApiKey) && _service.KeyRequiredAtUse)
            throw new InvalidOperationException($"{_service.Label} needs an API key. Set {_service.KeyHint} when you create the FinClient.");
        var httpMethod = method.ToUpperInvariant() switch
        {
            "GET" => HttpMethod.Get,
            "POST" => HttpMethod.Post,
            "PUT" => HttpMethod.Put,
            "PATCH" => PatchMethod,
            "DELETE" => HttpMethod.Delete,
            _ => throw new ArgumentOutOfRangeException(nameof(method), "Unsupported HTTP method.")
        };
        var isWrite = httpMethod != HttpMethod.Get;
        // One key per logical call, reused on every retry, so the API applies a write once however often it is sent.
        var requestKey = isWrite ? (idempotencyKey is null ? Guid.NewGuid().ToString("N") : ValidIdempotencyKey(idempotencyKey)) : null;
        var requestJson = body is null ? null : JsonSerializer.Serialize(body, body.GetType(), WriteOptions);
        var requestUri = new Uri(_baseUri, path.TrimStart('/'));

        for (var retry = 0; ; retry++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            HttpResponseMessage response;
            string raw;
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(_options.Timeout);
                using var request = new HttpRequestMessage(httpMethod, requestUri);
                if (!string.IsNullOrWhiteSpace(_service.ApiKey))
                    request.Headers.TryAddWithoutValidation(_service.KeyHeader, _service.ApiKey);
                if (requestKey is not null) request.Headers.TryAddWithoutValidation("Idempotency-Key", requestKey);
                if (requestJson is not null) request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");
                response = await _http.SendAsync(request, HttpCompletionOption.ResponseContentRead, timeout.Token).ConfigureAwait(false);
                raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException ex)
            {
                if (retry < _options.MaxRetries)
                {
                    await Delay(Backoff(retry), cancellationToken).ConfigureAwait(false);
                    continue;
                }
                throw new FinApiException(0,
                    $"The {_service.Label} API did not answer within {_options.Timeout.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture)} seconds.",
                    innerException: ex, errorCode: "timeout");
            }
            catch (HttpRequestException ex)
            {
                if (retry < _options.MaxRetries)
                {
                    await Delay(Backoff(retry), cancellationToken).ConfigureAwait(false);
                    continue;
                }
                throw new FinApiException(0, $"The {_service.Label} API could not be reached.", innerException: ex, errorCode: "network");
            }

            using (response)
            {
                var status = (int)response.StatusCode;
                var serverWait = RetryAfterOf(response.Headers.RetryAfter);
                if (IsRetryable(response.StatusCode))
                {
                    if (retry < _options.MaxRetries && (serverWait is null || serverWait <= MaxServerRetryAfter))
                    {
                        var wait = serverWait ?? (status == 429 ? RateLimitBackoff(retry) : Backoff(retry));
                        if (wait > TimeSpan.Zero) await Delay(wait, cancellationToken).ConfigureAwait(false);
                        continue;
                    }
                    return new Exchange(response.StatusCode, raw, serverWait, retryable: true);
                }
                return new Exchange(response.StatusCode, raw, serverWait, retryable: false);
            }
        }
    }

    private readonly struct Exchange
    {
        public Exchange(HttpStatusCode statusCode, string raw, TimeSpan? retryAfter, bool retryable)
        {
            StatusCode = statusCode;
            Raw = raw;
            RetryAfter = retryAfter;
            Retryable = retryable;
        }
        public HttpStatusCode StatusCode { get; }
        public int Status => (int)StatusCode;
        public bool Ok => (int)StatusCode is >= 200 and < 300;
        public string Raw { get; }
        public TimeSpan? RetryAfter { get; }
        /// <summary>A retryable status that ran out of retries (or whose Retry-After was too long to wait out).</summary>
        public bool Retryable { get; }
    }

    private static string ValidIdempotencyKey(string key)
    {
        if (key.Length is < 1 or > 120 || string.IsNullOrWhiteSpace(key) || key.Any(char.IsControl))
            throw new ArgumentException("An idempotency key must be 1 to 120 characters long and contain no control characters.",
                "idempotencyKey");
        return key;
    }

    private static JsonSerializerOptions CreateSerializerOptions(bool omitNulls)
    {
        var options = new JsonSerializerOptions { PropertyNamingPolicy = null, PropertyNameCaseInsensitive = false };
        // A request body sends only what the caller set; the API reads a missing field and a null one the same way.
        if (omitNulls) options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.Converters.Add(new FinTolerantEnumConverterFactory());
        return options;
    }

    private static bool IsRetryable(HttpStatusCode status) => status == (HttpStatusCode)429
        || status == HttpStatusCode.BadGateway || status == HttpStatusCode.ServiceUnavailable || status == HttpStatusCode.GatewayTimeout;

    private static TimeSpan? RetryAfterOf(RetryConditionHeaderValue? retryAfter)
    {
        var delay = retryAfter?.Delta;
        if (delay is null && retryAfter?.Date is { } date) delay = date - DateTimeOffset.UtcNow;
        return delay is { } value && value < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }

    /// <summary>Server errors: 250 ms doubling, with jitter, at most 30 s.</summary>
    private static TimeSpan Backoff(int retry) =>
        TimeSpan.FromMilliseconds(Math.Min(MaxBackoff.TotalMilliseconds, 250 * Math.Pow(2, retry) * NextJitter()));

    /// <summary>A rate limit with no Retry-After: 1 s doubling, with jitter, never under 1 s, at most 30 s.</summary>
    private static TimeSpan RateLimitBackoff(int retry)
    {
        var seconds = Math.Min(MaxBackoff.TotalSeconds, Math.Pow(2, retry)) * NextJitter();
        return TimeSpan.FromSeconds(Math.Min(MaxBackoff.TotalSeconds, Math.Max(1, seconds)));
    }

    private static double NextJitter()
    {
        lock (RandomGate) return 0.75 + Jitter.NextDouble() * 0.5;
    }

    private static IReadOnlyList<string> ErrorStrings(JsonElement errors) =>
        errors.ValueKind == JsonValueKind.Array
            ? errors.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.String ? x.GetString() ?? "" : x.GetRawText()).ToList()
            : Array.Empty<string>();

    private string SafeFallbackMessage(HttpStatusCode status) =>
        $"The {_service.Label} API request failed with HTTP {(int)status} ({status.ToString().ToUpperInvariant()}).";

    /// <summary>
    /// Reads a refusal from any of the three reply shapes: FinApiError (<c>{ error, message, lane, limit, catag, tier }</c>),
    /// the /v1 error body (<c>{ error: { code, message } }</c>) and the /api envelope (<c>{ isOk, code, message, errors }</c>).
    /// </summary>
    private FinApiException Refusal(int statusCode, string raw, TimeSpan? retryAfter)
    {
        int? code = null;
        string? message = null, error = null, lane = null, catag = null, tier = null;
        JsonElement? limit = null;
        IReadOnlyList<string>? errors = null;
        try
        {
            using var document = JsonDocument.Parse(raw);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("code", out var codeElement) && codeElement.ValueKind == JsonValueKind.Number
                    && codeElement.TryGetInt32(out var parsedCode)) code = parsedCode;
                message = Text(root, "message");
                if (root.TryGetProperty("errors", out var errorsElement)) errors = ErrorStrings(errorsElement);
                if (root.TryGetProperty("error", out var errorElement))
                {
                    if (errorElement.ValueKind == JsonValueKind.Object)
                    {
                        error = Text(errorElement, "code") ?? Text(errorElement, "Code");
                        message ??= Text(errorElement, "message") ?? Text(errorElement, "Message");
                    }
                    else error = errorElement.ValueKind == JsonValueKind.String ? errorElement.GetString() : null;
                }
                lane = Text(root, "lane");
                catag = Text(root, "catag");
                tier = Text(root, "tier");
                if (root.TryGetProperty("limit", out var limitElement) && limitElement.ValueKind != JsonValueKind.Null)
                    limit = limitElement.Clone();
            }
        }
        catch (JsonException) { }
        return new FinApiException(statusCode, message ?? SafeFallbackMessage((HttpStatusCode)statusCode), code, errors,
            errorCode: statusCode == 429 ? "rate_limited" : null, retryAfter: retryAfter,
            error: error, lane: lane, limit: limit, catag: catag, tier: tier);
    }

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value)
            ? value.ValueKind switch { JsonValueKind.String => value.GetString(), JsonValueKind.Number => value.GetRawText(), _ => null }
            : null;
}
