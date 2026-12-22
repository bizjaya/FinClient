# Changelog

## Unreleased

- FinGraph: `DtoTickBatch` carries `AsofByDax`, each enabled exchange's last successful price write (Unix ms); `AsofUnixMs` is now the oldest of those times. Spec refreshed from the live API and all three languages regenerated.

## 0.21.0 (2026-12-19)

- Breaking: FinGraph, FinNews and FinSocial default to api.<brand>.io. Per-call paths move from /api to the host root; plan paths keep /v1.
- Regenerate all three clients from the new public-only documents. Surface selection reads x-fin-surface (call or plan), independently of the path.
- Site, member and fleet endpoints stay on x.<brand>.io and are excluded from these clients.

## 0.20.0 (2026-12-14)

- Breaking split: TradePlex accounts, orders, SSE, webhooks and DTOs moved to TradePlexClient (NuGet), @bizjaya/tradeplexclient (npm) and tradeplexclient (PyPI). No aliases or re-exports remain.
- Top-level TradePlex key/host options removed. Configure Graph, News and Social separately.
- Refreshed FinGraph, FinNews and FinSocial public specs and regenerated all three languages.
- FinGraph: remove `/api/ohlcv/*` and `/v1/ohlcv/*` methods (TP543 Q966-A). The public SDK includes typed TA, levels,
  ratings, candle and chart pattern, and calendar methods. Market and screener models carry `Fresh`, `TAStatus`,
  `TATrendStatus`, `DataAsOf` and `WindowSeconds`; `SumVal`, `MavVal` and `OscVal` are removed from affected DTOs.
- FinNews: news lists accept the optional `breaking` filter; `NewsItem` and `NewsDetail` include `Breaking`,
  `BreakingAtUtc` and `BreakingSymbols`.

## 0.19.0 (2026-12-05)

- Breaking enum rename: FinCopy AMode method 5 is FIXD (fixed risk/reward) in the specification and all three SDKs. Update callers from FIRR to FIXD; its numeric identity remains 5. No alias is retained.
- Regenerated the .NET, TypeScript and Python clients from the renamed specification.


## 0.18.0 (2026-12-02)

- FinAdvisor settings, previews and asks carry Standard / Deep depth; state includes the account's Plan, DeepAllowed,
  IncludedDepth, StandardCredits and StandardMaxPairs. Preview helpers in all three languages accept depth.
- Send `SourceApp: FINQUEST` for asks whose email and bot notices FinQuest delivers. TradePlex still records Activity;
  other asks keep TradePlex delivery. Ask replies include SourceApp and Login alongside ACNO and lifecycle fields.
- `FadvSourceApp` is an enum (`TRADEPLEX`, `FINQUEST`) in all three SDKs; ask replies also carry its `SourceApp_` twin.
- The existing decide helpers support queued cancellation (`Cancel`) and per-symbol decisions (`Pairs`) on the same route.
- Refresh the full FinCopy snapshot from the branch API, also carrying its existing demo eligibility and risk fields
  (`KnownDemo`, `MemberHasUsed`, `ServerName`, `AccessPoint`, `RiskAccepted`) and strategy `PicGlyph`.

## 0.17.0 (2026-11-30)

This is a breaking rename of FinCopy's public API: FinTrader replaces AIBot and FinAdvisor replaces Advisor.
Update every caller at the FinCopy cutover; old methods, DTOs, fields and routes are removed. FinCopy's snapshot is
refreshed from FC.Api's renamed public document, and all three SDKs carry version 0.17.0.

### Changed

| 0.16.0 (.NET; TypeScript and Python alike) | 0.17.0 | Route or field |
| --- | --- | --- |
| `GetAIBotAsync` | `GetFtrdAsync` | `GET /v1/fxs/accounts/{acno}/ftrd` |
| `SetAIBotStateAsync`, `RetuneAIBotAsync`, `SaveAIBotSettingsAsync` | `SetFtrdStateAsync`, `RetuneFtrdAsync`, `SaveFtrdSettingsAsync` | `POST ftrd/state`, `ftrd/retune`, `ftrd/settings` |
| `SetAIBotPairModeAsync`, `SaveAIBotPairRulesAsync` | `SetFtrdPairModeAsync`, `SaveFtrdPairRulesAsync` | `POST ftrd/pair-mode`, `ftrd/pair-rules` |
| `AIBotTicketsAsync`, `AIBotAdviceAsync`, `AIBotDecisionsAsync` | `FtrdTicketsAsync`, `FtrdAdviceAsync`, `FtrdDecisionsAsync` | `GET ftrd/tickets`, `ftrd/advice`, `ftrd/decisions` |
| `PreviewAdvisorAsync`, `SendAdvisorAsync` | `PreviewFadvAsync`, `SendFadvAsync` | `GET fadv/preview`, `POST fadv/asks` |
| `GetAdvisorSettingsAsync`, `SaveAdvisorSettingsAsync` | `GetFadvSettingsAsync`, `SaveFadvSettingsAsync` | `GET`, `PUT fadv/settings` |
| `AdvisorHistoryAsync`, `AdvisorHistoryViewAsync` | `FadvHistoryAsync`, `FadvHistoryViewAsync` | `GET fadv/asks`, `fadv/asks/{id}` |
| `DecideAdvisorAsync`, `UndoAdvisorAsync` | `DecideFadvAsync`, `UndoFadvAsync` | `PATCH fadv/asks/{id}`, `POST fadv/undo` |
| `DtoAIBotFullAuto`, `DtoAIBotFullAutoDecision`, `CmdAIBotFullAutoSettings`, `CmdAIBotFullAutoState` | `DtoFtrdAuto`, `DtoFtrdAutoDecision`, `CmdFtrdAutoSettings`, `CmdFtrdAutoState` | Dashboard, decisions and commands |
| `DtoAdvState`, `DtoAdvStg`, `DtoAdvAskPreview`, `DtoFxsAdvAsk`, `CmdAdvAskMake/Ptch/Rset`, `CmdAdvStgEdit`, `AdvAskStatus`, `AdvDecision` | `DtoFadvState`, `DtoFadvStg`, `DtoFadvAskPreview`, `DtoFxsFadvAsk`, `CmdFadvAskMake/Ptch/Rset`, `CmdFadvStgEdit`, `FadvAskStatus`, `FadvDecision` | FinAdvisor types |
| Other `AIBot*`, `*Advisor*`, `*FullAuto*` types and fields | `Ftrd*`, `*Fadv*`, `*FtrdAuto*` | For example `AIBotMode` -> `FtrdMode`, `FxsAdvisorSettings` -> `FxsFadvSettings`, `FxsFullAutoSettings` -> `FxsFtrdAutoSettings` |

TypeScript uses lower camel case without `Async` (`getFtrd`, `previewFadv`, `fadvHistory`); Python uses snake case
(`get_ftrd`, `ftrd_decisions`, `preview_fadv`, `fadv_history`, `fadv_history_pages`). FinTrader's former full-auto
types collapse to one `FtrdAuto` prefix. The noun `Advice` stays, including `DtoFcAdviceSummary` and `ftrd/advice`.
Account identity, PascalCase commands, paging and idempotency behavior stay the same.

The refreshed document also carries FinAdvisor's rating payload types, including `FinRatingReading` and its parts.
FinGraph, FinNews and FinSocial specifications and generated surfaces are unchanged.

## 0.16.0 (2026-11-26)

This is a breaking change for everyone who calls FinCopy's account Advisor. FinCopy moved the Advisor to
`/v1/fxs/accounts/{acno}/advisor` and retired `/aibot/advisor/*`, `/aibot/advise` and `/aibot/advice/decide|undo`, so the
0.15.0 methods answer 404 against the live API. The FinCopy snapshot is refreshed from FinCopy's current API document.

### Changed

- The Advisor methods call the new routes, take the new commands and return the ask or the Advisor state:

  | 0.15.0 (.NET; TypeScript and Python alike) | 0.16.0 | Route |
  | --- | --- | --- |
  | `PreviewAdvisorAsync(acno, kind)` → `DtoAdvisorPreview` | `PreviewAdvisorAsync(acno, kind, symbols)` → `DtoAdvAskPreview` | `GET advisor/preview` |
  | `SendAdvisorAsync(acno, CmdAdvisorSend)` → `DtoAIBotFullAuto` | `SendAdvisorAsync(acno, CmdAdvAskMake)` → `DtoFxsAdvAsk` | `POST advisor/asks` |
  | `AdviseAIBotNowAsync(acno)` (.NET, TypeScript) | `SendAdvisorAsync(acno, new CmdAdvAskMake { ACNO = acno, Kind = "ON_DEMAND" })` | `POST advisor/asks` |
  | (none) | `GetAdvisorSettingsAsync(acno)` → `DtoAdvState` | `GET advisor/settings` |
  | `SaveAdvisorSettingsAsync(acno, CmdAdvisorSettings)` → `DtoAIBotFullAuto` | `SaveAdvisorSettingsAsync(acno, CmdAdvStgEdit)` → `DtoAdvState` | `PUT advisor/settings` |
  | `AdvisorHistoryAsync(acno)` → the latest 100 `DtoAIBotAdvice` | `AdvisorHistoryAsync(acno, page)` → a page of `DtoFxsAdvAsk` | `GET advisor/asks` |
  | `AdvisorHistoryViewAsync(acno, id)` → `DtoAIBotAdvice` | `AdvisorHistoryViewAsync(acno, id, sent)` → `DtoFxsAdvAsk` | `GET advisor/asks/{id}` |
  | `DecideAIBotAdviceAsync(acno, CmdAIBotAdviceDecide)` | `DecideAdvisorAsync(acno, id, CmdAdvAskPtch)` → `DtoFxsAdvAsk` | `PATCH advisor/asks/{id}` |
  | `UndoAIBotAdviceAsync(acno, CmdAIBotAdviceUndo)` | `UndoAdvisorAsync(acno, CmdAdvAskRset)` → `DtoFxsAdvAsk` | `POST advisor/undo` |

  TypeScript uses the same names in lower camel case without `Async` (`adviseAIBotNow`, `decideAIBotAdvice` and
  `undoAIBotAdvice` become `sendAdvisor`, `decideAdvisor` and `undoAdvisor`); Python uses `preview_advisor`, `send_advisor`,
  `get_advisor_settings`, `save_advisor_settings`, `advisor_history` (with `advisor_history_pages`), `advisor_history_view`,
  `decide_advisor` and `undo_advisor` (`decide_aibot_advice` and `undo_aibot_advice` are gone).
- A sent ask comes back `QUEUED`: read it again with `AdvisorHistoryViewAsync`, or follow the change feed, for its answer.
  `DecideAdvisorAsync` names the ask in the route, decides pair by pair (`Pairs`) and the account block (`Account`), or cancels
  a queued ask (`Cancel`). The preview's id is `PreviewId`.
- The preview no longer sends `kind=ON_DEMAND` when no kind is given (FinCopy's default is the same); `symbols` picks the pairs.
- TypeScript argument positions: `previewAdvisor(acno, kind?, symbols?, options)`, `advisorHistory(acno, page?, options)`,
  `advisorHistoryView(acno, id, sent?, options)` and `decideAdvisor(acno, id, command, options)`.
- The AIBot dashboard (`DtoAIBotFullAuto`) no longer carries the Advisor: `AdvisorAllowed`, `AdvisorStaff`, `AdvisorBalance`,
  `Advisor`, `AdviceMode`, `AdviceTime`, `AdviceCallsToday`, `AdviceMaxPerDay`, `LastAdviceAt`, `CanUndoAdvice`, `AdvisorOff`
  and `Advice` are gone; `GetAdvisorSettingsAsync` returns them as `DtoAdvState` (`Allowed`, `Staff`, `Balance`, `Settings`,
  `AsksToday`, `Ceiling`, `LastAdviceAt`, `UndoAskId`, `OffReason`, `Running`, `Newest`). The dashboard has `AdvisorLine`, a
  one-line summary. `FxsFullAutoSettings.UndoAdviceId` is gone (`DtoAdvState.UndoAskId`).
- Removed types: `CmdAdvisorSend`, `CmdAdvisorSettings`, `DtoAdvisorPreview`, `DtoAIBotAdvice`, `CmdAIBotAdviceDecide`,
  `CmdAIBotAdviceUndo`, `FxsAIBotAdvisorChange` and `FxsAIBotAdvisorPair` (now `FxsAdvChange` and `FxsAdvAskPair`).
- FinGraph's snapshot takes its current price for `/v1/stats/aggregate`: 1 credit per call (the Python method's docstring says
  so; nothing else in FinGraph, FinNews or FinSocial changed).

### Added

- The early trail's four values (`BETAP`, `BETDP`, `SETAP`, `SETDP`) and the buy and sell add caps (`BADDCAP`, `SADDCAP`) on the
  AIBot settings command, the symbol settings, the strategy's symbol ranges and the account's symbol settings.
- DYNM's values (`DYMAX`, `DYTGT`, `DYCAP`, `DYSTEP`, `DYCOOL`, `DYGATE` with `DynGate`, `DYSIDE` with `DynSide`) on the same
  types, its ledger (`FxsAIBotDynLedger`, `DynEnd`; `Dyn` and `DynLine` on AIBot pairs, `DynmOwed` and `DynmRefusal` on the
  dashboard) and the ledger step `DynStep` on orders, settled orders and AIBot outcomes.
- A pair's running DYNM ledger on the pair lists and the pair view: `DtoFxsPair.Dyn`, a read-only `DtoFxsPairDyn` (`Owed`,
  `Step`, `Max`, `Side`, `StepOpen`, `Wait`), null where no ledger is open. On AIBot pairs, `DynNext` (`DtoAIBotDynNext`: the
  side rule and, per side it allows, `DtoAIBotDynNextSide` with the next step's `Lot`, `StepLoss`, `Partial`, `End` and `Why`).
- The camp (`FxsCamp`: `Camp` on a strategy's AIBot block and in the AIBot values), on / off values with a state
  (`DtoAIBotValues.Switches`), and the Trend guard and TA-Guard (`TrendGuard`, `TaGuard` on the entry rules and in the values).
- The Advisor's own types: `DtoAdvState`, `DtoAdvStg`, `DtoAdvAskPreview`, `DtoFxsAdvAsk`, `CmdAdvAskMake`, `CmdAdvAskPtch`,
  `CmdAdvAskRset`, `CmdAdvStgEdit`, `AdvAskStatus`, `AdvDecision` and their parts; `Advised` on AIBot pairs; `NotifyEmail`,
  `NotifyBot` and `UndoAskId` on `FxsAdvisorSettings`.

## 0.15.0 (2026-11-26)

### Added

- FinCopy close reason `ETRAIL` (Early trail, `FxsCloseReason.ETRAIL = 11` in .NET): the EA's early trail closed the leg before
  its TP, either at the SL it had moved or by the EA's own close at that level. FinCopy's EA reports it from version 2.44.
- FinCopy method `DYNM` (the dynamic martingale, `AMode.DYNM = 7` in .NET) in side modes, pending modes, allowed modes and the
  AIBot method values.

### Upgrading

- Earlier versions read these values as unknown. In .NET a close reason reads `UNK`, and a method reads null on a side or
  pending mode and `NONE` inside an allowed-modes list; TypeScript and Python pass the string through, outside their types. A
  `switch` over `AMode` or `FxsCloseReason` that lists every member needs a case for the new one.

## 0.14.0 (2026-11-24)

- Add account AI Advisor Preview, Send, settings and history methods in .NET, TypeScript and Python, using the account owner's FinCopy key. FinCopy retains Ultra entitlement, included reviews, credit charging and refunds.
- Refresh the FinCopy OpenAPI snapshot and generated DTOs for Advisor settings, balance, included-review state, context and payment history, AIBot posture and hourly records. Existing Accept/Decline and Undo methods use the same account service.
- Python also exposes the account AIBot dashboard, decision record, Accept/Decline and Undo methods.

## 0.13.0 (2026-11-22)

### Added

- FinCopy AIBot account routes for reading the dashboard, tickets, advice and decisions; switching state, retuning and saving
  settings; changing pair mode and rules; requesting advice; approving or rejecting advice; and undoing the latest advice.
- .NET and TypeScript FinClient methods and generated DTOs for the FinCopy AIBot routes. Writes accept an
  `Idempotency-Key` through the request options.

## 0.12.0 (2026-11-21)

This is a breaking change for everyone who calls FinGraph, FinNews or FinSocial: the three services were redesigned, and every
generated method, query type and reply type is regenerated from their new API documents. FinCopy is unchanged.

### Added

- FinGraph: `markets` (`eqtUsa`, `crypto`, `dax`, `forex`, `futures`, `metals`, `indices`), `screens` (`eqtUsa`, `crypto`, `dax`,
  `fxs`, each taking the lane as its first argument), `record` (`calls`, the closed calls) and `ticks` (`eqtUsa`, `dax`, `fxs`).
  Tickers and assets page with `page` and `size`; exchanges are named (BINANCE, KUCOIN, HUOBI, KRAKEN, GATEIO, OKX).
- FinNews: `mood` (daily mood), `trending` (symbols), a single `categories` list and `sentiment.history`, beside `news`
  (`news.list`, `news.view`), `sources` and `videos` (`videos.list`, `videos.view`).
- FinSocial: `pulse` (`pulse.pulse`, `pulse.history`), `posts`, `videos`, `creators` and `markets` (`markets.markets`,
  `markets.market`, `markets.moves`, `markets.resolved`).
- Symbol lookups: `syms` takes up to 50 names, and the reply's `NotFound` lists the names no row carries. In Python the
  `Page` returned by a list has them as `not_found`.
- `paging` on every list reply: `pageNo`, `pageSize`, `pageCount` and `resCount`.
- Python: runnable examples rewritten for the new operations (`finsocial_pulse.py` replaces `finsocial_trending.py`).

### Changed

- Lists take plain query values instead of one JSON `qry` value: `page` (from 1), `size` (1 to 50), `sort` (a field name; a minus
  sign in front sorts high to low) and the filters each endpoint lists. The typed query classes of .NET (`QueApiNewsList`, ...)
  and the `qry` object of TypeScript and Python are gone; pass the values as named arguments (.NET, Python) or in the options
  object (TypeScript).
- The list iterators (`listPages` / `listItems`, `ListPagesAsync` / `ListItemsAsync`, `<operation>_pages` /
  `<operation>_items`) advance `page` and stop after the last page the `paging` block names, or at an empty page.
- Every `/v1` operation needs a key; no operation of these services is open without one.
- The group and method names follow the new documents with the rule of 0.11.0: the group is the operation's first tag and the
  method the action part of its operation id (`Pub_MarketsController_EqtUsa` is `fin.graph.v1.markets.eqtUsa()` and
  `fin.Graph.V1.Markets.EqtUsaAsync()`).
- A method that returns a list returns the whole reply, as before, now with `paging` and `NotFound`. In Python, FinGraph,
  FinNews and FinSocial lists that carry `paging` return a `Page`.
- Types are regenerated from the new documents (`Dto...` row types, `ApiMktPageOf...`, `NwsPageOf...` and `ApiPageOf...` page
  types); read the generated types for the exact fields of each row.

### Removed

- FinGraph: the signal snapshot and lane operations (`apcasst`, `daxdat`, `fxstikr`, `klseprc`, `sigcry`, `sigeqt`, `tvdusaeqt`
  snapshots; `sigdax` and `sigfxs` fast price, fast volume, top gain, top lose and breakout), `signals` recent and by symbol,
  stats movers and volume, and the asset names and types lists.
- FinNews: the category counts and tree, entities, news groups, similar and trending lists, news by id and by checksum, rating
  requests, sentiment aggregate, trending and by symbol, source lookups by key, trending tickers and topics, and video
  transcripts and ratings. Use `news`, `sentiment.history`, `mood`, `trending`, `categories`, `sources` and `videos`.
- FinSocial: the `social` group (authors, posts, sentiment, trending, watched) and the market events, history, list, pulse and
  view operations. Use `pulse`, `posts`, `creators` and `markets`.
- The `qry` query object and the limit and offset iterators.

## 0.11.0 (2026-11-20)

### Added

- FinGraph, FinNews and FinSocial, in TypeScript (`fin.graph`, `fin.news`, `fin.social`) and .NET (`fin.Graph`, `fin.News`,
  `fin.Social`). Every operation in each service's OpenAPI document is a method, with its generated 200 reply type.
- Two surfaces, kept apart. `/api` operations are charged in credits per call on any plan and sit on the service's groups
  (`fin.graph.tickers.list()`, `fin.Graph.Tickers.ListAsync()`); `/v1` operations are included in paid plans, gated by
  package tier, and sit under `v1` (`fin.graph.v1.tickers.list()`, `fin.Graph.V1.Tickers.ListAsync()`). The group is the
  operation's tag and the method its operation id's action (`Api_NewsController_RatingMake` is `ratingMake` / `RatingMakeAsync`).
- Client options: optional `graph`, `news` and `social` blocks, each `{ apiKey, baseUrl? }` (.NET: `FinClientOptions.Graph`,
  `News` and `Social`, each a `FinServiceOptions`), with the defaults `https://x.fingraph.io`, `https://x.finnews.io` and
  `https://x.finsocial.io`. Timeouts, retries and the HTTP client are shared. The top-level `apiKey` is optional when a block
  is given; a service whose key is missing throws a clear error when you first call it. Existing FinCopy code is unchanged.
- FinGraph, FinNews and FinSocial take the key in the `FinUsrKey` header; FinCopy keeps `X-Api-Key`.
- `qry`: list endpoints that take one JSON `qry` value take it as a typed options object (TypeScript) or a generated query class
  (.NET: `QueApiNewsList`, ...) and send it as JSON. Other operations take their named query fields.
- Paging helpers on every list that pages: `listPages` / `listItems` (TypeScript, `for await`) and `ListPagesAsync` /
  `ListItemsAsync` (.NET, `IAsyncEnumerable`). They advance `pageNo` for `qry` lists and `offset` for FinGraph's limit and
  offset lists, and stop on an empty page or when the paging information says it was the last.
- `FinApiError` (TypeScript) and `FinApiException` (.NET) carry the API's own error code (`error` / `Error`: `invalid_api_key`,
  `insufficient_credits`, `package_not_allowed`, ...) and the extra fields of a refusal: `lane`, `limit`, `catag` and `tier`. A
  `429` still honours `Retry-After`.
- OpenAPI snapshots for the three services (`spec/fingraph-v1.json`, `spec/finnews-v1.json`, `spec/finsocial-v1.json`), types
  generated from each (TypeScript schema files under `src/generated/`; .NET DTOs in `Fin.Graph`, `Fin.News` and `Fin.Social`),
  and resource classes generated from them by `scripts/generate-surface.mjs`. CI regenerates and diffs each, and the daily
  drift check covers all four documents.
- A runnable example per service per language.

- Python: the `finclient` package for Python 3.10 and newer, with no runtime dependencies. One `FinClient` reaches FinCopy
  (`fin.copy`), FinGraph (`fin.graph`), FinNews (`fin.news`) and FinSocial (`fin.social`); each part has its own key,
  sent as `X-Api-Key` for FinCopy and as `FinUsrKey` for the others, and its own base URL.
- Python: the FinCopy surface mirrors the TypeScript client in snake_case (accounts, orders, fx, changes, webhooks, the
  event stream and the webhook signature check).
- Python: every FinGraph, FinNews and FinSocial operation is reachable, `/api` operations as `fin.<part>.<group>.<operation>()`
  and `/v1` operations as `fin.<part>.v1.<group>.<operation>()`. A filter object is passed as keyword arguments or a dict
  and sent as the `qry` parameter; list operations have `_pages` and `_items` iterators that follow `pageNo` or `offset`.
- Python: typed request and response shapes (`TypedDict` and `Literal`) generated from the four API snapshots in `spec/`
  by `scripts/generate_python.py`; CI regenerates them and fails on a difference.
- Python: one exception hierarchy under `FinApiError` (`AuthenticationError`, `InsufficientCreditsError`,
  `PermissionDeniedError`, `NotFoundError`, `RateLimitError`, `ServerError`), carrying the API's code and the limit
  fields; retries with backoff on 429 (honouring `Retry-After`) and on 502, 503 and 504 for requests that are safe to repeat.
- Snapshots of the FinGraph, FinNews and FinSocial API descriptions in `spec/`.
- The release workflow publishes the Python package to PyPI through trusted publishing, beside NuGet and npm; CI checks
  that all three packages carry the same version.

### Changed

- The default error message of `FinApiError` and `FinApiException` is now "The Fin API request failed."

## 0.10.0 (2026-11-19)

- Regenerate FinCopy DTOs for the T709 SL model and account limits.
- Carry native Fixed / My range / Strategy values and cached ranges in account contracts, including nullable Any steps and boolean / enum choices.
- Account patches accept ordinary per-value state edits; AIBot-only controls remain on FinCopy's member API.
- Rename AMode DCAW/DCAG to WDCA/GDCA; numeric IDs remain 1 and 2.
- Keep the .NET and TypeScript generated contracts matched to the FinCopy public OpenAPI source.

## 0.9.0 (2026-11-18)

Regenerated from FinCopy's T709 API document. FinCopy strategies now hold ranges and per-side signal sets; several facts
that FinCopy held twice keep one home. **Breaking:** the removed fields below, and strategy numbers that were plain numbers.

### Added

- `DecRng` (`Min`, `Def`, `Max`): every number a strategy holds is a range. The account and each pair keep one value, read
  against the strategy's range; a cascade sends each range's `Def`.
- `SigMins` and `SigMinsRng`, with `Signal`, `Trend` and `Confidence`: the per-side signal minimums (`BuySig`, `SellSig`,
  `BuyTrd`, `SellTrd` (null = Any), `Conf`, `Score` 0-10). A signal minimum may be any step of `Signal` (BUY `VSS`-`VSB`, a BUY
  passing at or above it; SELL mirrored, `VSB`-`VSS`, passing at or below it; `N` lets a neutral reading through), and a trend
  minimum any step of `Trend`. Strategies (`DtoFxsStg`, `CmdFxsStgMake`, `CmdFxsStgPatch`) and accounts (`DtoFxsAcct`) carry
  `SigCold`, `SigWarm` and `SigHot`; HOT has no score.
- `DtoFxsStgSymRng`: a strategy's symbol template, its numbers as ranges, per side.
- `FxsFullAutoSettings.OpenPerSide`: most AIBot trades open on one side at once.
- `DtoFxsAccountState.ISNO`: the strategy the account follows (0 = none).
- `CmdApiFxsAcctPatch.SigCold`, `SigWarm` and `SigHot`: the account's own three signal sets, each optional (absent leaves it
  as stored) and replaced whole, checked as the member's own AIBot settings are and written to the account log. A signal
  minimum may be any step of `Signal` (BUY `VSS`-`VSB`, SELL mirrored); a trend minimum any step of `Trend` (BUY `VSD`-`VSU`,
  SELL mirrored), or null for Any. `CmdApiFxsAcctPatch.TrPin`: a member session (cookie or Telegram bearer) that sends any of
  the three sets gives its Trading PIN, as the member's own AIBot settings do; an API key does not.
- `DtoFxsStgRank` and `DtoFxsStg.Rank`: a strategy's ranking from its followers' last 30 days, rebuilt by FinCopy each night
  (`Followers`, `Trades`, `Wins`, `PnlAmt`, `EqtBase` and how it was valued, `PnlPct`, `WinPct`, `MaxDDPct`, `Score` 0-100 or
  null for "New" under 10 closed trades, `WinFrom` / `WinTo`). No ratings. `PnlPct` and `MaxDDPct` are null when the followers'
  equity base is zero or less (nothing to measure against), and the score is then null too.
- `DtoFxsStg.PicFile` and `PicUrl`: the strategy's picture, a 256 px WebP FinCopy made, served at `PicUrl` (a path on the API's
  origin, `/media/stg/<file>`); null when the strategy has none.
- `CmdFxsStgAIBot.Protection` (`SL` or `DCA`, the ladder) and `CmdFxsStgPatch.Clear` (the nullable ACCSTG / SYMSTG ranges to
  empty); `CmdFxsStgMake` / `CmdFxsStgPatch` carry `TrPin` (FinCopy's member routes ask the Trading PIN; an API key does not).
- Types already in FinCopy's API and now in the SDKs: `CmdFxsStgAIBot`, `FxsAIBotStgLimits`, `FxsAIBotStgPair`,
  `FxsAIBotEntryRules`, `DtoFxsStgCascadeChange`, and the AIBot fields of the cascade preview and result.

### Changed

- `DtoFxsStg.SYMSTG` is a `DtoFxsStgSymRng`, and `DtoFxsStgAccStg`'s numbers (`DAYTP`, `DAYSL`, `POCNT`, `DCAIVMINS`,
  `POCLSMINS`, `MAXDDFRC`, `MAXDLYSECS`, `SYNCSECS`) and `DCACooloffMins` are `DecRng`, on the strategy only.
- `FxsAIBotPreferences.Protection`: `DCA` is the ladder.

### Removed

- `EnDcaGate` (`CmdApiFxsAcctPatch`, `CmdFxsStgMake`, `CmdFxsStgPatch`, `DtoFxsStg`, `DtoFxsAcct`): the DCA gate is
  `ACCSTG.DCAGATE` alone.
- `DtoFxsAcct.AIBotRiskPct` (risk a trade is `SYMSTG.BRISK` / `SRISK`) and `AIBotDailyLossPct` (the daily loss is
  `ACCSTG.DAYSL`).
- `FxsFullAutoSettings.DailyLossPct`, `RiskDial`, `RiskCeiling` and `AdviceTimes` (the risk dial is gone; one `AdviceTime`).
- `FxsAIBotPreferences.StopStyle`, `LadderEnabled` and `MaxLayers` (the hard SL is `BHRSL` / `SHRSL`, the ladder is
  Protection `DCA`, the most levels and groups are `BLMAX` / `BGMAX`).

## 0.8.0 (2026-11-14)

### Added

- `AdoptOpenTradesAsync` (.NET) and `adoptOpenTrades` (TypeScript): `POST /v1/fxs/accounts/{acno}/trade/adopt`. One press makes every market
  position opened outside FinCopy on the account FinCopy's own, keeping its ticket, lot, price and open time. FinCopy enables each trade's
  pair within the plan's pair limit, oldest first; a pair that does not fit is refused whole and listed with its tickets (`Refused`).
  The broker's TP and SL on an adopted trade stay until its side gets an add or the symbol's TP or SL settings change. `Preview: true`
  returns what would happen and changes nothing. It needs the Trade permission and an EA of 2.38 or later, and honours `Idempotency-Key`.
- Types `CmdApiFxsAdopt`, `DtoApiFxsAdopt`, `DtoApiFxsAdoptPair` and `DtoApiFxsAdoptRefused`, generated from FinCopy's T709 API document.

### Removed

- `ImportOpenLegsAsync` / `importOpenLegs` (`POST /v1/fxs/accounts/{acno}/open-legs/import`) and its types
  `CmdApiFxsOpenLeg`, `CmdApiFxsOpenLegImport` and `DtoApiFxsOpenLegImport`: the FINQ5 open-legs import is gone; use Adopt open trades.

## 0.7.0 (2026-11-13)

### Changed

- Rename mode 5 to `FIRR` (Fixed Risk/Reward); the numeric identity stays 5.
- Regenerate both clients from FinCopyâ€™s T709 API document.
- Use the shared mode names with codes: DCA Whole Side (DCAW), DCA Per Group (DCAG), Detached Grid (GRID), Contra Offset (CONT), Fixed Risk/Reward (FIRR), Copy Trade (COPY).

## 0.6.0 (2026-11-12)

### Added
- Pair lists and pair views expose read-only `AIBotMode`: `OFF` (Off), `EXITS` (Exits only), or `FULL` (Full auto).
  Both clients are generated from the same API spec. The public API cannot change this mode.

## 0.5.0 (2026-11-11)

### Changed

- Refresh the FXS schema for FinCopy's AMode rollout: per-side modes are DCAW, DCAG, GRID, CONT, FRRR and COPY, with the matching mode and risk settings.
- Remove the retired Independent-orders field from the FinCopy strategy/account API shape.
- Mode names: DCA Whole Side (DCAW), DCA Per Group (DCAG), Detached Grid (GRID), Contra Offset (CONT), Fixed Risk:Reward (FRRR), Copy Trade (COPY). `FXMODE` is gone; `BAMODE` / `SAMODE` carry the mode.
- The trailing switch `BTRAIL` / `STRAIL` replaces the TP and TS notches (`BHRTP`, `SHRTP`, `BHRTS`, `SHRTS` are gone); the SL keeps its notch.
- Fixed Risk:Reward settings `BFRATIO` / `SFRATIO` and `BRISK` / `SRISK`; the allowed modes AIBot may switch a side to, `BALLOWED` / `SALLOWED`.

### Added

- Rebalance: `RebalanceMode` (OFF, AUTO, MANUAL) on the account as `REBALMODE`, the order action `RBL`, the close reason `RBL`, and `RebalId` on order rows that belong to one rebalance.
- The day stop: `DAYSTOP`, `DAYTP`, `DAYSL` on the account, the close reason `DAY`, and the refusal codes `DAYSTOP` and `AMODE` (a side's mode refuses the order); `NOT_CLOSED` when the broker kept a position FinCopy asked to close.
- Unreferenced Telegram copy schemas dropped from the public document.

## 0.4.0 (2026-11-10)

### Added

- Idempotency-key protection for account, pair, symbol, DCA, strategy, instrument, credential, webhook and terminal write routes. Reusing a key cannot apply the write a second time.
- Filter reachable accounts by the caller's external reference.
- Join the account waitlist and import already-open broker legs into a hosted account, preserving the supplied order IDs and tickets.
- Update the broker login, server and password through the account credentials route.
- Instrument suggestions and confirmation are now fully described in the API schema; confirmation uses `PUT` and returns the confirmed FinGraph instrument.
- .NET and TypeScript SDK methods for waitlist join and open-leg import.
## 0.3.0 (2026-11-10)

### Changed

- **Breaking:** strategies take no account. `Copy.Fx.StrategiesAsync()` (.NET) and `copy.fx.strategies()` (TypeScript) list
  your own strategies and FinCopy's presets; the `acno` argument is gone, because FinCopy no longer shares accounts between
  members (an account is reached only by its owner). The API ignores an `acno` sent by an older SDK.
- Fleet accounts no longer carry `USRMAILS` (the members an account was shared with), and the demo-availability answer no
  longer carries `DurationHours`: the demo's length is in the public settings and may be part of an hour.
- The API description and comments say a key reaches only its member's own accounts, and every trading PIN is the
  member's own.

### Added

- Edit order (`CmdFxsModify`) carries `TrailPercent`: a trade's own TS as a percent of its TP money (needs FinCopy's EA
  2.35); null keeps the TS the order has, 0 removes it. Orders, archived orders and pre-trade legs carry `TSP`.
- Orders and archived orders carry `AIBotRole`, `AIBotAuto`, `AutoDecisionId` and `PlannedHoldMins` (who manages a trade
  for AIBot); fleet accounts carry `FullAuto`, `BrokerEnvironment`, `PairLimitOverride` and `PairLimitLastKnown`; account
  state carries `PairLimit` and `PairPreviews`; strategies carry `AIBot`.
- Pair instrument suggestions and confirmation: `GET /v1/fxs/accounts/{acno}/pairs/instrument-suggestions/{symbol}` and
  `PUT /v1/fxs/accounts/{acno}/pairs/instrument-confirm`.
- Hosted terminals carry `OpenAlerts`, `PriceLagSec` and `PriceTickAt`; hosted accounts carry `MemberTerminalAlerts`; paged
  answers may carry `grps`.

## 0.2.2 (2026-10-28)

### Fixed

- Broker search (`Copy.Fx.BrokersAsync` in .NET, `copy.fx.brokers` in TypeScript) sends the search text as `query`, the
  parameter the API reads. Earlier versions sent it as `Q`, which the API does not read, so the search text had no
  effect.

## 0.2.1 (2026-10-26)

### Changed

- Both SDKs default to `https://api.fincopy.io`, FinCopy's API address. `https://api.fincopy.pro` keeps answering for a
  year, so earlier versions keep working until you upgrade.
- Order and hedge requests name their AIBot fields `AIBotAdviceId` and `AIBotAcceptedSettings`, as the API now does
  (they were `AskAiAdviceId` and `AskAiAcceptedSettings`). Code that sets the old names must use the new ones.
- TypeScript: Node.js 20 or newer is required; Node.js 18 has had no security fixes since April 2025. The package is
  built for Node.js 20. The .NET package's support (.NET Standard 2.0 and .NET 8) is unchanged.
- TypeScript test and build tools updated: vite 8, vitest 5, tsup 9, openapi-typescript 7.13 and @types/node 26.
- Account disconnect stops and removes the terminal, forgets the broker password and frees its seat. Customer account
  settings and trade history remain; a free demo's account and terminal records are deleted. Open orders stay at the
  broker, and virtual exits stop working while no terminal runs.

### Added

- Fleet accounts carry `AIBotRiskPct`, `AIBotPropFirm` and `AIBotDailyLossPct`; pairs carry `AIMeta` and `AIMisc`.
- Hosted accounts and terminals carry `TMNO`, the terminal's number; fleet accounts carry `AccountName`, the name on the
  MetaTrader account.
- Account disconnect accepts the member trading PIN in the DELETE request body when a session account requires one.

## 0.2.0 (2026-10-21)

### BREAKING

- Accounts are addressed by their numeric ACNO, not by a text account id. Every account method takes `long acno` (.NET)
  or `acno: number` (TypeScript), and the routes move to `/v1/fxs/accounts/{acno}`.
- Account lists, pairs, orders, history, activity and operations return a page: `FinPage<T>.Items` (.NET) and
  `page.items` (TypeScript), with the paging block beside them.
- Per-account order reads move from `Orders` to `Accounts`: `Orders.ListAsync` / `orders.list` is now
  `Accounts.OrdersAsync` / `accounts.orders`; `Orders.GetAsync` / `orders.get` is `Accounts.OrderAsync` / `accounts.order`;
  `Orders.HistoryAsync` and `Orders.HistoryItemAsync` are `Accounts.HistoryAsync` and `Accounts.HistoryItemAsync`.
- Account settings: `GetTradingAsync` / `getTrading` is `GetSettingsAsync` / `getSettings`, and `PatchTradingAsync` /
  `patchTrading` is `PatchSettingsAsync` / `patchSettings`, taking `CmdApiFxsAcctPatch`.
- TypeScript pairs: `accounts.listPairs` is `accounts.pairs` and `accounts.getPair` is `accounts.pair`.
- Request types follow the public API: `CmdApiFxsOrdrMake`, `CmdApiFxsHedgeMake`, `CmdApiFxsPreInfo`, `CmdApiFxsPairPatch`
  and `CmdApiFxsAcctPatch` replace the 0.1 commands. None of them carries an account id; the ACNO is in the path.
- `FinPageQuery` keeps `PageNo`, `PageSize`, `Search`, `SortBy`, `SrchBy` and `Include`. `PageOff`, `IsAsc`, `SortCol`,
  `SortDir`, `SrchCol` and `SrchVal` are removed: the API works them out and never read them from a request.
- `Fx.StrategiesAsync` / `fx.strategies` take an optional `acno` before the cancellation token or request options.
- TypeScript: `FinWebhook` moves to its own entry, `@bizjaya/finclient/webhook`, because it needs Node.js's crypto module.
  The main entry no longer imports any Node.js built-in, so it can run in a browser.

### Migrating from 0.1

1. Read each account's `ACNO` (from `Accounts.ListAsync` / `accounts.list`) and pass it wherever you passed the account
   id.
2. Iterate `page.Items` / `page.items` instead of the list itself.
3. Rename the moved methods and request types listed above; remove any account id from request bodies.
4. In TypeScript, change `import { FinWebhook } from "@bizjaya/finclient"` to
   `import { FinWebhook } from "@bizjaya/finclient/webhook"`.

### Added

- Lists across every account a key or session can reach: pairs, orders, history, activity, DCA proposals, terminal
  operations, and the performance window and bars, each with an optional `acno` filter.
- Strategies: list (optionally for one account's owner), read, create, change and delete; preview and apply a strategy to
  an account.
- Account lifecycle and results: demo accounts, external reference, symbols, quotes, DCA queue, performance, activity,
  broker password change, start, stop, restart and remove.
- Signals, alerts, broker search and the live event stream (`Fx.ReadStreamAsync` / `fx.stream()`).
- Member session authentication through a caller-owned `HttpClient` (.NET) or a custom `fetch` (TypeScript); the API key
  is optional in that mode.

### Changed

- Both SDKs default to `https://api.fincopy.pro`.
- The event stream does not reconnect. A connection that cannot open or breaks reports a `network` error; cancelling ends
  it on every .NET target, including .NET Standard 2.0.
- TypeScript makes idempotency keys with Web Crypto when it is available, and otherwise without it (Node.js 18).
- .NET and TypeScript DTOs are regenerated from the current public OpenAPI document.

## 0.1.1 - 2026-10-21

- The npm package is published as `@bizjaya/finclient`: npm refused the unscoped name `finclient` as too close to an
  existing package. No code change; the .NET package is identical to 0.1.0.

## 0.1.0 - 2026-10-21

- Initial public FinCopy SDK for .NET and TypeScript.
