from __future__ import annotations

import hashlib
import hmac
import json
import secrets

from fastapi import Request

from .config import settings


def generate_bearer_token() -> str:
    return secrets.token_urlsafe(32)


def hash_token(token: str) -> str:
    """Store only a keyed hash; the raw guest token never reaches the database."""
    return hmac.new(
        settings.token_hmac_secret.encode("utf-8"),
        token.encode("utf-8"),
        hashlib.sha256,
    ).hexdigest()


def hash_run_payload(payload: dict) -> str:
    """Canonical payload hash used for idempotent run retries."""
    canonical = json.dumps(payload, sort_keys=True, separators=(",", ":"), ensure_ascii=True)
    return hashlib.sha256(canonical.encode("utf-8")).hexdigest()


def bearer_token(request: Request) -> str | None:
    header = request.headers.get("authorization", "")
    scheme, _, value = header.partition(" ")
    if scheme.lower() != "bearer" or not value.strip():
        return None
    return value.strip()
