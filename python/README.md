# FinClient

FinGraph, FinNews and FinSocial API clients for .NET, TypeScript and Python.

TradePlex's client moved to [TradePlexClient](https://github.com/bizjaya/TradePlexClient) in 0.20.0; install its separate packages for trading accounts, orders, streams and webhooks. No TradePlex aliases remain here.



The client reaches FinGraph (markets, screens, closed calls, tickers, candles and statistics), FinNews
(news, sentiment, mood, trending, sources and videos) and FinSocial (pulse, posts, videos, prediction markets and creators). Install the package
(`dotnet add package FinClient` or `npm install @bizjaya/finclient`). Each service has its own API key, sent in the
`FinUsrKey` header, and its own address (`https://api.fingraph.io`, `https://api.finnews.io`,
`https://api.finsocial.io`). Give the client a block for each service you use; and a service whose key is missing throws a clear error when you first call it.

```csharp
using var fin = new FinClient(new FinClientOptions
{
    Graph = new FinServiceOptions(Environment.GetEnvironmentVariable("FINGRAPH_API_KEY")!),
    News = new FinServiceOptions(Environment.GetEnvironmentVariable("FINNEWS_API_KEY")!),
    Social = new FinServiceOptions(Environment.GetEnvironmentVariable("FINSOCIAL_API_KEY")!),
});
```

```ts
const fin = new FinClient({
  graph: { apiKey: process.env.FINGRAPH_API_KEY! },
  news: { apiKey: process.env.FINNEWS_API_KEY! },
  social: { apiKey: process.env.FINSOCIAL_API_KEY! },
});
```

### Two surfaces

Every operation in each service's OpenAPI document is a method, and the two surfaces are kept apart because they are billed
differently:

| | `/` operations | `/v1` operations |
| --- | --- | --- |
| Billing | Charged in credits per call, on any plan. | Included in paid plans, gated by package tier. |
| TypeScript | `fin.graph.tickers.list()` | `fin.graph.v1.tickers.list()` |
| .NET | `fin.Graph.Tickers.ListAsync()` | `fin.Graph.V1.Tickers.ListAsync()` |

The group is the operation's tag (`tickers`, `news`, `markets`, ...) and the method is the action part of its operation id
(`Pub_MarketsController_EqtUsa` is `fin.graph.v1.markets.eqtUsa()` and `fin.Graph.V1.Markets.EqtUsaAsync()`). Path parameters
are required positional arguments, then come the query and the per-request options (an abort signal or cancellation token).
Every `/v1` operation needs a key. A method returns the documented 200 reply, typed from the API's document. Refusals
(`401` `invalid_api_key`, `402` `insufficient_credits`, `403` `package_not_allowed`, `429` rate limited) throw `FinApiError` /
`FinApiException` with the API's error code, message and the limit fields (`lane`, `limit`, `catag`, `tier`); a `429` is retried
after `Retry-After`. The full naming and argument rules are in the [TypeScript](./typescript/README.md) and
[.NET](./dotnet/README.md) READMEs.

### Filtering and paging

Lists take plain query values: `page` (from 1) and `size` (1 to 50), `sort` (a field name; a minus sign in front sorts high to
low), and the filters each endpoint lists. Symbol lookups take `syms`, up to 50 names, comma-separated and in any case;
the names no row carries come back in the reply's `NotFound`. Every reply that lists carries `paging` with `pageNo`,
`pageSize`, `pageCount` and `resCount`. Lists that page also have iterators over pages and over items that advance `page`
and stop after the last page or at an empty page.

```csharp
var page = await fin.News.News.ListAsync(syms: "AAPL,MSFT", sort: "-published", page: 1, size: 20);
await foreach (var article in fin.News.News.ListItemsAsync(syms: "AAPL"))
    Console.WriteLine(article.Title);
```

```ts
const page = await fin.news.news.list({ syms: "AAPL,MSFT", sort: "-published", page: 1, size: 20 });
for await (const article of fin.news.news.listItems({ syms: "AAPL" })) console.log(article.Title);
```

Other operations take their own named query values the same way: `fin.graph.markets.eqtUsa({ syms: "NVDA,MSFT", sort: "-chg1d" })`.
A runnable example for each service is in `typescript/examples`, `dotnet/examples` and `python/examples`, reading its key from
an environment variable (`FINGRAPH_API_KEY`, `FINNEWS_API_KEY`, `FINSOCIAL_API_KEY`).


```python
from finclient import FinClient, ServiceOptions
client = FinClient(news=ServiceOptions(api_key="your-key"))
articles = client.news.v1.news.all(pageSize=10)
```

The FinNews list operations accept `breaking=True` to filter to breaking news:

```python
articles = client.news.news.list(syms="AAPL", breaking=True)
```

See spec/README.md for regeneration.
