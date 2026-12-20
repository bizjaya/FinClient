/** The key and address of one of the other Fin services (FinGraph, FinNews or FinSocial). */
export interface FinServiceOptions {
  /** The service's API key, sent in the `FinUsrKey` header. Keep it in trusted server-side code. */
  apiKey: string;
  /** Absolute API root. Defaults to `https://api.fingraph.io`, `https://api.finnews.io` or `https://api.finsocial.io`. */
  baseUrl?: string;
}

/**
 * Shared timeout, retries and fetch, with one key and address per service.
 */
export interface FinClientOptions {
  /** FinGraph: market data, tickers, signals and statistics. */
  graph?: FinServiceOptions;
  /** FinNews: news, sentiment, trending, sources and videos. */
  news?: FinServiceOptions;
  /** FinSocial: prediction markets, social posts, authors and videos. */
  social?: FinServiceOptions;
  /** Per-attempt timeout in milliseconds. Defaults to 30 seconds. */
  timeoutMs?: number;
  /** Retries after the initial request. Defaults to 3. */
  maxRetries?: number;
  /** Optional fetch implementation, primarily useful for tests. */
  fetch?: typeof fetch;
  /** Fetch credentials mode. Session clients default to include; key clients default to same-origin. */
  credentials?: "omit" | "same-origin" | "include";
  /** Optional retry wait implementation, primarily useful for tests. */
  retryDelay?: (milliseconds: number, signal?: AbortSignal) => Promise<void>;
  /** Optional jitter source, primarily useful for tests. */
  random?: () => number;
}

export interface FinRequestOptions {
  signal?: AbortSignal;
  /** Supply a stable key when the same write will be retried by the caller. */
  idempotencyKey?: string;
}
