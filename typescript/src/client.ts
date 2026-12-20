import { FinHttpTransport, type FinServiceConfig } from "./http-transport.js";
import { FinGraph } from "./graph.generated.js";
import { FinNews } from "./news.generated.js";
import { FinSocial } from "./social.generated.js";
import type { FinClientOptions, FinServiceOptions } from "./options.js";

/**
 * FinGraph, FinNews and FinSocial public APIs. Keep keys in trusted server-side code.
 */
export class FinClient {
  /** FinGraph: market data, tickers, signals and statistics. */
  readonly graph: FinGraph;
  /** FinNews: news, sentiment, trending, sources and videos. */
  readonly news: FinNews;
  /** FinSocial: prediction markets, social posts, authors and videos. */
  readonly social: FinSocial;

  constructor(options: FinClientOptions) {
    this.graph = new FinGraph(service(options, "FinGraph", "graph", options.graph, "https://api.fingraph.io"));
    this.news = new FinNews(service(options, "FinNews", "news", options.news, "https://api.finnews.io"));
    this.social = new FinSocial(service(options, "FinSocial", "social", options.social, "https://api.finsocial.io"));
  }
}

/** FinGraph, FinNews and FinSocial take the key in the FinUsrKey header; a missing key fails the first call, not the constructor. */
function service(options: FinClientOptions, label: string, block: string, own: FinServiceOptions | undefined, defaultBaseUrl: string): FinHttpTransport {
  const config: FinServiceConfig = {
    label,
    keyHeader: "FinUsrKey",
    apiKey: own?.apiKey,
    baseUrl: own?.baseUrl ?? defaultBaseUrl,
    requireKey: "use",
    keyHint: `${block}: { apiKey }`,
  };
  return new FinHttpTransport(options, config);
}
