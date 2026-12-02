from __future__ import annotations

import json
from urllib.parse import urlsplit

from tests.conftest import MakeClient, envelope, path_of, query_of


def test_fadv_routes_preserve_owner_account_commands_and_idempotency(make_client: MakeClient) -> None:
    client, transport = make_client(
        envelope({"PreviewId": "preview"}),
        envelope({"Id": "ask", "Status": "QUEUED"}),
        envelope({"ACNO": 42, "Balance": 30}),
        envelope({"ACNO": 42, "Balance": 30}),
        envelope([{"Id": "ask", "Refunded": True}],
                 paging={"pageNo": 2, "pageSize": 10, "pageCount": 2, "resCount": 11}),
        envelope({"Id": "ask", "Status": "READY"}),
    )
    a = client.copy.accounts
    assert a.preview_fadv(42, "PLAN", ["EURUSD", "XAUUSD"], depth="DEEP")["PreviewId"] == "preview"
    assert path_of(transport.last) == "/v1/fxs/accounts/42/fadv/preview"
    assert query_of(transport.last) == {"kind": ["PLAN"], "syms": ["EURUSD", "XAUUSD"], "depth": ["DEEP"]}
    ask = a.send_fadv(42, {"ACNO": 42, "PreviewId": "preview", "Kind": "PLAN",
                           "Depth": "DEEP", "SourceApp": "FINQUEST"},
                      idempotency_key="send-one")
    assert ask["Status"] == "QUEUED"
    assert (transport.last.method, path_of(transport.last)) == ("POST", "/v1/fxs/accounts/42/fadv/asks")
    assert json.loads(transport.last.body)["PreviewId"] == "preview"
    assert json.loads(transport.last.body)["Depth"] == "DEEP"
    assert json.loads(transport.last.body)["SourceApp"] == "FINQUEST"
    assert transport.last.headers["Idempotency-Key"] == "send-one"
    assert a.get_fadv_settings(42)["Balance"] == 30
    assert (transport.last.method, path_of(transport.last)) == ("GET", "/v1/fxs/accounts/42/fadv/settings")
    a.save_fadv_settings(42, {"ACNO": 42, "Settings": {"Enabled": True, "PaidReasks": False}},
                            idempotency_key="save-one")
    assert (transport.last.method, path_of(transport.last)) == ("PUT", "/v1/fxs/accounts/42/fadv/settings")
    assert json.loads(transport.last.body)["Settings"]["PaidReasks"] is False
    history = a.fadv_history(42, {"PageNo": 2, "PageSize": 10})
    assert history.items[0]["Refunded"] is True
    assert path_of(transport.last) == "/v1/fxs/accounts/42/fadv/asks"
    assert query_of(transport.last) == {"PageNo": ["2"], "PageSize": ["10"]}
    a.fadv_history_view(42, "ask/one", sent=True)
    assert urlsplit(transport.last.url).path.endswith("/fadv/asks/ask%2Fone")
    assert query_of(transport.last) == {"sent": ["true"]}
    decision = {"ACNO": 42, "Account": "DECLINE", "Pairs": [{"SYM": "EURUSD", "Decision": "ACCEPT"}]}
    a.decide_fadv(42, "ask/one", decision, idempotency_key="decide-one")
    assert transport.last.method == "PATCH"
    assert path_of(transport.last) == "/v1/fxs/accounts/42/fadv/asks/ask%2Fone"
    assert json.loads(transport.last.body)["Pairs"][0]["Decision"] == "ACCEPT"
    a.undo_fadv(42, {"ACNO": 42}, idempotency_key="undo-one")
    assert (transport.last.method, path_of(transport.last)) == ("POST", "/v1/fxs/accounts/42/fadv/undo")
    assert transport.last.headers["Idempotency-Key"] == "undo-one"
    a.get_ftrd(42)
    assert path_of(transport.last).endswith("/42/ftrd")
    a.ftrd_decisions(42)
    assert path_of(transport.last).endswith("/42/ftrd/decisions")
    assert all(r.headers["X-Api-Key"] == "copy-key" for r in transport.requests)


def test_fadv_preview_and_view_send_no_query_by_default(make_client: MakeClient) -> None:
    client, transport = make_client(envelope({"PreviewId": "preview"}))
    client.copy.accounts.preview_fadv(42)
    assert query_of(transport.last) == {}
    client.copy.accounts.fadv_history_view(42, "ask")
    assert query_of(transport.last) == {}

    client.copy.accounts.decide_fadv(42, "ask", {"ACNO": 42, "Cancel": True}, idempotency_key="cancel-one")
    assert transport.last.method == "PATCH"
    assert json.loads(transport.last.body) == {"ACNO": 42, "Cancel": True}
