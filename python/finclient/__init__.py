"""FinClient: one client for the FinGraph, FinNews and FinSocial APIs."""
from __future__ import annotations

from ._errors import (
    ApiConnectionError,
    ApiResponseError,
    AuthenticationError,
    FinApiError,
    InsufficientCreditsError,
    MissingApiKeyError,
    NotFoundError,
    PermissionDeniedError,
    RateLimitError,
    ServerError,
)
from ._paging import Page, PageInfo
from ._transport import HttpRequest, HttpResponse, StreamResponse, Transport, TransportError, UrllibTransport
from ._version import __version__
from .client import FinClient, ServiceOptions

__all__ = [
    "ApiConnectionError",
    "ApiResponseError",
    "AuthenticationError",
    "FinApiError",
    "FinClient",
    "HttpRequest",
    "HttpResponse",
    "InsufficientCreditsError",
    "MissingApiKeyError",
    "NotFoundError",
    "Page",
    "PageInfo",
    "PermissionDeniedError",
    "RateLimitError",
    "ServerError",
    "ServiceOptions",
    "StreamResponse",
    "Transport",
    "TransportError",
    "UrllibTransport",
    "__version__",
]
