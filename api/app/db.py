from __future__ import annotations

import time
from contextlib import contextmanager
from typing import Iterator

import psycopg2
from psycopg2 import pool
from psycopg2.extras import register_uuid

from .config import settings

register_uuid()

_connection_pool: pool.ThreadedConnectionPool | None = None

SCHEMA = """
CREATE TABLE IF NOT EXISTS guests (
    id uuid PRIMARY KEY,
    nickname varchar(16) NOT NULL,
    token_hash char(64) NOT NULL UNIQUE,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT guests_nickname_format CHECK (nickname ~ '^[A-Za-z0-9_]{3,16}$')
);

CREATE TABLE IF NOT EXISTS runs (
    run_id uuid PRIMARY KEY,
    guest_id uuid NOT NULL REFERENCES guests(id) ON DELETE CASCADE,
    night_id integer NOT NULL CHECK (night_id BETWEEN 1 AND 3),
    rules_version text NOT NULL,
    profile_id text NOT NULL,
    mode text NOT NULL,
    outcome text NOT NULL,
    elapsed_ms bigint NOT NULL CHECK (elapsed_ms >= 0),
    minigame_id text NOT NULL,
    objective_progress integer NOT NULL CHECK (objective_progress >= 0),
    mother_survivals integer NOT NULL CHECK (mother_survivals >= 0),
    father_survivals integer NOT NULL CHECK (father_survivals >= 0),
    shadow_defences integer NOT NULL CHECK (shadow_defences >= 0),
    payload_hash char(64) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS runs_guest_idx ON runs (guest_id);
CREATE INDEX IF NOT EXISTS runs_board_idx
    ON runs (night_id, rules_version, profile_id, mode, outcome, elapsed_ms, created_at, run_id);

CREATE TABLE IF NOT EXISTS deletion_receipts (
    token_hash char(64) NOT NULL,
    deletion_id uuid NOT NULL,
    expires_at timestamptz NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (token_hash, deletion_id)
);

CREATE INDEX IF NOT EXISTS deletion_receipts_expiry_idx ON deletion_receipts (expires_at);
"""


def init_pool() -> None:
    global _connection_pool
    if _connection_pool is not None:
        return

    last_error: Exception | None = None
    for _ in range(30):
        try:
            _connection_pool = pool.ThreadedConnectionPool(
                minconn=1,
                maxconn=10,
                dsn=settings.database_url,
                options="-c statement_timeout=5000",
            )
            return
        except psycopg2.Error as error:
            last_error = error
            time.sleep(1)

    raise RuntimeError("Could not connect to PostgreSQL") from last_error


def close_pool() -> None:
    global _connection_pool
    if _connection_pool is not None:
        _connection_pool.closeall()
        _connection_pool = None


def init_schema() -> None:
    with connection() as conn:
        with conn.cursor() as cursor:
            cursor.execute(SCHEMA)


@contextmanager
def connection() -> Iterator[psycopg2.extensions.connection]:
    if _connection_pool is None:
        raise RuntimeError("Database pool is not initialized")

    conn = _connection_pool.getconn()
    try:
        yield conn
        conn.commit()
    except Exception:
        conn.rollback()
        raise
    finally:
        _connection_pool.putconn(conn)


def healthcheck() -> bool:
    try:
        with connection() as conn:
            with conn.cursor() as cursor:
                cursor.execute("SELECT 1")
                return cursor.fetchone()[0] == 1
    except Exception:
        return False
