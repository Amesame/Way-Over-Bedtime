# Way Over Bedtime API

FastAPI + PostgreSQL service for guest registration, Standard-v4 run submission,
leaderboards and guest deletion. The Unity client treats submission as explicit
and retries the identical `runId` after a timeout.

## Deployment status

Live at `https://wayoverbedtime-api.sliderboo.io.vn`. PostgreSQL is not
published to the host; only the API joins `caddy_default`. The public smoke
test passed guest registration, Night 1/2/3 submissions, idempotent retry,
409 conflicts, validation errors, best-per-guest boards, deletion and the
24-hour receipt retry on 11 November 2026. A separate registration-limit check
returned 201 five times, then 429 on the sixth request; test data was removed.

## Routes

| Route | Behaviour |
|---|---|
| `GET /health` | API and database health; no auth |
| `POST /v1/guests` | `nickname` 3–16 ASCII letters/digits/underscore → 201 `guestId`, `nickname`, `bearerToken` |
| `POST /v1/runs` | Bearer auth; Standard-v4 victory; 201 accepted, 200 identical retry, 409 changed payload/owner |
| `GET /v1/leaderboards?nightId=3&rulesVersion=standard-v4&limit=20` | Public top-20 best-per-guest board |
| `DELETE /v1/guests/me` | Bearer auth + `deletionId` UUID; 204; a 24-hour hash-only receipt makes a lost-response retry safe |

Validation rules:
- `rulesVersion` and `profileId` must equal `standard-v4`.
- `mode` must be `Standard`; `outcome` must be `Victory`.
- Night 1: `FightPanda`, progress 60; `fatherSurvivals` and `shadowDefences` must be zero; minimum 59,000 ms.
- Night 2: `JumpingPanda`, progress 100; `shadowDefences` must be zero.
- Night 3: `LaneRunner`, progress 50.
- `motherSurvivals`, `fatherSurvivals` and `shadowDefences` are nonnegative integers.

Rate limits per client IP: 5 guest registrations, 10 run submissions and 60 board reads per minute. A 429 includes `Retry-After`.

## Deploy on the existing VPS

The service is designed to run beside Caddy on `caddy_default` and is reached as
`wayoverbedtime-api.sliderboo.io.vn`.

```sh
# from the repository checkout on the server (or rsync this api/ directory first)
cd ~/wayoverbedtime-api
cp .env.example .env
# replace both values with fresh strong secrets; never commit .env
chmod 600 .env

docker compose up -d --build
docker compose ps
docker exec wayoverbedtime-api python -c "import urllib.request; print(urllib.request.urlopen('http://127.0.0.1:8000/health').read().decode())"
curl -fsS https://wayoverbedtime-api.sliderboo.io.vn/health
```

Caddy route on the host:

```caddyfile
wayoverbedtime-api.sliderboo.io.vn {
    reverse_proxy wayoverbedtime-api:8000
}
```

Reload Caddy after adding the route:

```sh
docker exec caddy-caddy-1 caddy reload --config /etc/caddy/Caddyfile
```

The PostgreSQL port is not published; only the API container joins the Caddy
network. `.env`, the database volume and tokens are not committed.

## Smoke test

```sh
cd api
API_BASE=https://wayoverbedtime-api.sliderboo.io.vn python3 smoke_test.py
```

The test registers two guests, submits valid Night 1/2/3 runs, verifies
idempotency and conflict handling, validation errors, best-per-guest ordering,
deletion and deletion-receipt retry. It is intentionally rate-limit aware.

## Security boundaries

- Raw guest tokens are returned once and are never stored; only an HMAC-SHA256
  keyed hash is persisted.
- Deletion receipts store only the token hash, deletion ID and expiry; no nickname
  or score.
- Authorization headers and request bodies are not logged by the application.
- The API uses the `X-Real-IP` header set by Caddy, with the nearest
  `X-Forwarded-For` hop as a fallback; do not publish port 8000 directly.
- Metadata validation cannot prove honest gameplay; it is not anti-cheat.
