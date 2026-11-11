from __future__ import annotations

import math
import threading
import time

from fastapi import Request


class RateLimitExceeded(Exception):
    def __init__(self, retry_after: int) -> None:
        self.retry_after = max(1, retry_after)


class RateLimiter:
    def __init__(self) -> None:
        self._buckets: dict[tuple[str, str], list[float]] = {}
        self._lock = threading.Lock()

    def hit(self, scope: str, identity: str, limit: int, window_seconds: int = 60) -> int | None:
        now = time.monotonic()
        key = (scope, identity)
        cutoff = now - window_seconds

        with self._lock:
            bucket = self._buckets.get(key, [])
            bucket = [timestamp for timestamp in bucket if timestamp > cutoff]

            if len(bucket) >= limit:
                retry_after = math.ceil(window_seconds - (now - bucket[0]))
                self._buckets[key] = bucket
                return max(1, retry_after)

            bucket.append(now)
            self._buckets[key] = bucket

        return None


limiter = RateLimiter()


def client_ip(request: Request) -> str:
    real_ip = request.headers.get("x-real-ip", "")
    if real_ip:
        return real_ip.strip()[:128]

    forwarded = request.headers.get("x-forwarded-for", "")
    if forwarded:
        parts = [part.strip() for part in forwarded.split(",") if part.strip()]
        if parts:
            # Caddy appends the observed peer to any incoming header; use the
            # nearest hop rather than a client-supplied prefix.
            return parts[-1][:128]
    return request.client.host if request.client else "unknown"


def rate_limit(scope: str, limit: int):
    async def dependency(request: Request) -> None:
        retry_after = limiter.hit(scope, client_ip(request), limit)
        if retry_after is not None:
            raise RateLimitExceeded(retry_after)

    return dependency


def enforce_rate_limit(scope: str, identity: str, limit: int) -> None:
    retry_after = limiter.hit(scope, identity, limit)
    if retry_after is not None:
        raise RateLimitExceeded(retry_after)
