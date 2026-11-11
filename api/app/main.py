from __future__ import annotations

import logging
from contextlib import asynccontextmanager
from datetime import datetime, timedelta, timezone
from uuid import uuid4

import psycopg2
from fastapi import Depends, FastAPI, Query, Request, Response
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import JSONResponse
from psycopg2.extras import RealDictCursor

from . import db
from .config import settings
from .rate_limit import RateLimitExceeded, client_ip, enforce_rate_limit, rate_limit
from .schemas import DeletionRequest, GuestCreate, RunCreate
from .security import bearer_token, generate_bearer_token, hash_run_payload, hash_token
from .validation import validate_run

logger = logging.getLogger("wayoverbedtime.api")


class ApiError(Exception):
    def __init__(self, status_code: int, code: str, message: str, retryable: bool = False):
        self.status_code = status_code
        self.code = code
        self.message = message
        self.retryable = retryable


def error_response(status_code: int, code: str, message: str, retryable: bool = False,
                   headers: dict[str, str] | None = None) -> JSONResponse:
    return JSONResponse(
        status_code=status_code,
        content={"error": {"code": code, "message": message, "retryable": retryable}},
        headers=headers,
    )


@asynccontextmanager
async def lifespan(_: FastAPI):
    db.init_pool()
    db.init_schema()
    yield
    db.close_pool()


app = FastAPI(
    title="Way Over Bedtime API",
    version="1.0.0",
    description="Guest registration, Standard-v4 run submission, leaderboards and deletion.",
    lifespan=lifespan,
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=settings.allowed_origins,
    allow_credentials=False,
    allow_methods=["GET", "POST", "DELETE", "OPTIONS"],
    allow_headers=["Authorization", "Content-Type"],
    max_age=600,
)


@app.middleware("http")
async def request_guard(request: Request, call_next):
    if settings.enforce_https and request.url.path not in {"/health", "/"}:
        forwarded_proto = request.headers.get("x-forwarded-proto", "")
        if forwarded_proto != "https" and request.url.scheme != "https":
            return error_response(403, "HTTPS_REQUIRED", "Use HTTPS for this API.")

    content_length = request.headers.get("content-length")
    if content_length:
        try:
            if int(content_length) > settings.max_body_bytes:
                return error_response(413, "PAYLOAD_TOO_LARGE", "The request body is too large.")
        except ValueError:
            return error_response(400, "INVALID_REQUEST", "The request is malformed.")

    return await call_next(request)


@app.exception_handler(ApiError)
async def api_error_handler(_: Request, exc: ApiError):
    return error_response(exc.status_code, exc.code, exc.message, exc.retryable)


@app.exception_handler(RateLimitExceeded)
async def rate_limit_handler(_: Request, exc: RateLimitExceeded):
    return error_response(
        429,
        "RATE_LIMITED",
        "Too many requests. Try again shortly.",
        True,
        headers={"Retry-After": str(exc.retry_after)},
    )


@app.exception_handler(RequestValidationError)
async def validation_error_handler(_: Request, __: RequestValidationError):
    return error_response(400, "INVALID_REQUEST", "Check the request fields.")


@app.exception_handler(psycopg2.Error)
async def database_error_handler(_: Request, __: psycopg2.Error):
    logger.exception("Database request failed")
    return error_response(503, "SERVICE_UNAVAILABLE", "The service is temporarily unavailable.", True)


def _authenticate(request: Request, conn) -> dict:
    token = bearer_token(request)
    if not token:
        raise ApiError(401, "UNAUTHORIZED", "A guest identity is required.")

    with conn.cursor(cursor_factory=RealDictCursor) as cursor:
        cursor.execute(
            "SELECT id, nickname FROM guests WHERE token_hash = %s",
            (hash_token(token),),
        )
        guest = cursor.fetchone()

    if guest is None:
        raise ApiError(401, "UNAUTHORIZED", "The guest identity is not valid.")
    return guest


@app.get("/")
async def root():
    return {
        "service": "wayoverbedtime-api",
        "version": "1.0.0",
        "docs": "/docs",
        "health": "/health",
    }


@app.get("/health")
async def health():
    if not db.healthcheck():
        return error_response(503, "SERVICE_UNAVAILABLE", "Database is unavailable.", True)
    return {"status": "ok", "database": "ok"}


@app.post("/v1/guests", dependencies=[Depends(rate_limit("guests", 5))])
async def create_guest(payload: GuestCreate):
    guest_id = uuid4()
    token = generate_bearer_token()

    with db.connection() as conn:
        with conn.cursor() as cursor:
            cursor.execute(
                "INSERT INTO guests (id, nickname, token_hash) VALUES (%s, %s, %s)",
                (guest_id, payload.nickname, hash_token(token)),
            )

    return JSONResponse(
        status_code=201,
        content={"guestId": str(guest_id), "nickname": payload.nickname, "bearerToken": token},
        headers={"Cache-Control": "no-store"},
    )


@app.post("/v1/runs")
async def submit_run(payload: RunCreate, request: Request):
    payload_dict = payload.model_dump(mode="json")
    payload_hash = hash_run_payload(payload_dict)

    with db.connection() as conn:
        guest = _authenticate(request, conn)
        enforce_rate_limit("runs", client_ip(request), 10)

        error_code, message = validate_run(payload)
        if error_code is not None:
            raise ApiError(422, error_code, message or "Check this run.")
        with conn.cursor() as cursor:
            cursor.execute(
                """
                INSERT INTO runs (
                    run_id, guest_id, night_id, rules_version, profile_id, mode, outcome,
                    elapsed_ms, minigame_id, objective_progress, mother_survivals,
                    father_survivals, shadow_defences, payload_hash
                ) VALUES (%s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s, %s)
                ON CONFLICT (run_id) DO NOTHING
                RETURNING run_id
                """,
                (
                    payload.runId,
                    guest["id"],
                    payload.nightId,
                    payload.rulesVersion,
                    payload.profileId,
                    payload.mode,
                    payload.outcome,
                    payload.elapsedMs,
                    payload.minigameId,
                    payload.objectiveProgress,
                    payload.motherSurvivals,
                    payload.fatherSurvivals,
                    payload.shadowDefences,
                    payload_hash,
                ),
            )
            inserted = cursor.fetchone()

        if inserted is not None:
            return JSONResponse(
                status_code=201,
                content={"runId": str(payload.runId), "status": "accepted"},
                headers={"Cache-Control": "no-store"},
            )

        with conn.cursor(cursor_factory=RealDictCursor) as cursor:
            cursor.execute(
                "SELECT guest_id, payload_hash FROM runs WHERE run_id = %s",
                (payload.runId,),
            )
            existing = cursor.fetchone()

    if existing and existing["guest_id"] == guest["id"] and existing["payload_hash"] == payload_hash:
        return JSONResponse(
            status_code=200,
            content={"runId": str(payload.runId), "status": "accepted"},
            headers={"Cache-Control": "no-store"},
        )

    raise ApiError(409, "RUN_CONFLICT", "This run ID is already used for another payload or guest.")


@app.get("/v1/leaderboards", dependencies=[Depends(rate_limit("reads", 60))])
async def leaderboard(
    nightId: int = Query(ge=1, le=3),
    rulesVersion: str = Query(default="standard-v4"),
    limit: int = Query(default=20, ge=1, le=20),
):
    if rulesVersion != "standard-v4":
        raise ApiError(422, "RULES_MISMATCH", "Only standard-v4 boards are available.")

    with db.connection() as conn:
        with conn.cursor(cursor_factory=RealDictCursor) as cursor:
            cursor.execute(
                """
                WITH best AS (
                    SELECT DISTINCT ON (r.guest_id)
                        r.guest_id, r.run_id, r.elapsed_ms, r.created_at
                    FROM runs r
                    WHERE r.night_id = %s
                      AND r.rules_version = %s
                      AND r.profile_id = %s
                      AND r.mode = 'Standard'
                      AND r.outcome = 'Victory'
                    ORDER BY r.guest_id, r.elapsed_ms ASC, r.created_at ASC, r.run_id ASC
                ), ranked AS (
                    SELECT b.run_id, b.elapsed_ms, g.nickname,
                           ROW_NUMBER() OVER (
                               ORDER BY b.elapsed_ms ASC, b.created_at ASC, b.run_id ASC
                           ) AS rank
                    FROM best b
                    JOIN guests g ON g.id = b.guest_id
                )
                SELECT rank, nickname, elapsed_ms, run_id
                FROM ranked
                ORDER BY rank
                LIMIT %s
                """,
                (nightId, rulesVersion, rulesVersion, limit),
            )
            rows = cursor.fetchall()

    entries = [
        {
            "rank": row["rank"],
            "nickname": row["nickname"],
            "elapsedMs": row["elapsed_ms"],
            "runId": str(row["run_id"]),
        }
        for row in rows
    ]
    return {
        "nightId": nightId,
        "rulesVersion": rulesVersion,
        "fetchedAtUtc": datetime.now(timezone.utc).isoformat().replace("+00:00", "Z"),
        "entries": entries,
    }


@app.delete("/v1/guests/me", dependencies=[Depends(rate_limit("deletions", 10))])
async def delete_guest(payload: DeletionRequest, request: Request):
    token = bearer_token(request)
    if not token:
        raise ApiError(401, "UNAUTHORIZED", "A guest identity is required.")

    token_hash = hash_token(token)
    now = datetime.now(timezone.utc)

    with db.connection() as conn:
        with conn.cursor() as cursor:
            cursor.execute(
                """
                SELECT 1 FROM deletion_receipts
                WHERE token_hash = %s AND deletion_id = %s AND expires_at > now()
                """,
                (token_hash, payload.deletionId),
            )
            if cursor.fetchone() is not None:
                return Response(status_code=204)

        guest = _authenticate(request, conn)
        with conn.cursor() as cursor:
            cursor.execute("DELETE FROM guests WHERE id = %s", (guest["id"],))
            cursor.execute(
                """
                INSERT INTO deletion_receipts (token_hash, deletion_id, expires_at)
                VALUES (%s, %s, %s)
                ON CONFLICT (token_hash, deletion_id) DO NOTHING
                """,
                (token_hash, payload.deletionId, now + timedelta(hours=settings.deletion_receipt_hours)),
            )

    return Response(status_code=204)
