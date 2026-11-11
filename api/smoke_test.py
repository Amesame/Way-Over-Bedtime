#!/usr/bin/env python3
"""End-to-end smoke test for the deployed Way Over Bedtime API."""
from __future__ import annotations

import json
import os
import secrets
import sys
import urllib.error
import urllib.request
import uuid

BASE = os.environ.get("API_BASE", "https://wayoverbedtime-api.sliderboo.io.vn").rstrip("/")
TIMEOUT = 5


def request(method: str, path: str, payload: dict | None = None, token: str | None = None):
    body = json.dumps(payload).encode("utf-8") if payload is not None else None
    headers = {"Accept": "application/json"}
    if body is not None:
        headers["Content-Type"] = "application/json"
    if token:
        headers["Authorization"] = f"Bearer {token}"

    req = urllib.request.Request(BASE + path, data=body, headers=headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=TIMEOUT) as response:
            raw = response.read()
            return response.status, json.loads(raw) if raw else None
    except urllib.error.HTTPError as error:
        raw = error.read()
        try:
            parsed = json.loads(raw) if raw else None
        except json.JSONDecodeError:
            parsed = raw.decode("utf-8", "replace")
        return error.code, parsed


def expect(condition: bool, message: str) -> None:
    if not condition:
        raise AssertionError(message)
    print("PASS", message)


def guest() -> tuple[str, str, str]:
    nickname = "Smoke" + secrets.token_hex(4)
    status, body = request("POST", "/v1/guests", {"nickname": nickname})
    expect(status == 201, f"register {nickname} -> 201")
    expect(body["nickname"] == nickname, "registration returns nickname")
    expect(isinstance(body.get("bearerToken"), str) and len(body["bearerToken"]) > 20, "registration returns token")
    return body["guestId"], nickname, body["bearerToken"]


def run_payload(night: int, elapsed: int, run_id: str | None = None) -> dict:
    specs = {
        1: ("FightPanda", 60, 2, 0, 0),
        2: ("JumpingPanda", 100, 2, 1, 0),
        3: ("LaneRunner", 50, 2, 1, 1),
    }
    minigame, objective, mother, father, shadow = specs[night]
    return {
        "runId": run_id or str(uuid.uuid4()),
        "nightId": night,
        "rulesVersion": "standard-v4",
        "profileId": "standard-v4",
        "mode": "Standard",
        "outcome": "Victory",
        "elapsedMs": elapsed,
        "minigameId": minigame,
        "objectiveProgress": objective,
        "motherSurvivals": mother,
        "fatherSurvivals": father,
        "shadowDefences": shadow,
    }


def main() -> int:
    status, body = request("GET", "/health")
    expect(status == 200 and body.get("status") == "ok", "health endpoint")
    print("BASE", BASE)

    guest1_id, guest1_name, guest1_token = guest()
    guest2_id, guest2_name, guest2_token = guest()

    night1 = run_payload(1, 61000)
    status, body = request("POST", "/v1/runs", night1, guest1_token)
    expect(status == 201 and body.get("status") == "accepted", "Night 1 valid run -> 201")

    status, body = request("POST", "/v1/runs", night1, guest1_token)
    expect(status == 200 and body.get("status") == "accepted", "identical Night 1 retry -> 200")

    changed = dict(night1, elapsedMs=62000)
    status, body = request("POST", "/v1/runs", changed, guest1_token)
    expect(status == 409 and body["error"]["code"] == "RUN_CONFLICT", "changed payload same runId -> 409")

    night2 = run_payload(2, 200000)
    status, body = request("POST", "/v1/runs", night2, guest1_token)
    expect(status == 201, "Night 2 valid run -> 201")

    night3 = run_payload(3, 234000)
    status, body = request("POST", "/v1/runs", night3, guest1_token)
    expect(status == 201, "Night 3 valid run -> 201")
    status, body = request("POST", "/v1/runs", run_payload(3, 300000), guest1_token)
    expect(status == 201, "Night 3 slower run accepted")

    status, body = request("GET", "/v1/leaderboards?nightId=3&rulesVersion=standard-v4&limit=20")
    expect(status == 200 and body["nightId"] == 3, "Night 3 leaderboard readable")
    expect(any(entry["nickname"] == guest1_name and entry["elapsedMs"] == 234000 for entry in body["entries"]),
           "leaderboard exposes best run per guest")
    expect(sum(1 for entry in body["entries"] if entry["nickname"] == guest1_name) == 1,
           "leaderboard has one entry per guest")

    bad_duration = run_payload(1, 5000)
    status, body = request("POST", "/v1/runs", bad_duration, guest1_token)
    expect(status == 422 and body["error"]["code"] == "INVALID_DURATION", "Night 1 minimum duration enforced")

    bad_game = run_payload(2, 200000)
    bad_game["minigameId"] = "FightPanda"
    status, body = request("POST", "/v1/runs", bad_game, guest1_token)
    expect(status == 422 and body["error"]["code"] == "OBJECTIVE_MISMATCH", "night/game mapping enforced")

    bad_counter = run_payload(1, 61000)
    bad_counter["shadowDefences"] = 1
    status, body = request("POST", "/v1/runs", bad_counter, guest1_token)
    expect(status == 422 and body["error"]["code"] == "INVALID_COUNTERS", "ineligible counters rejected")

    bad_rules = run_payload(3, 234000)
    bad_rules["rulesVersion"] = "standard-v3"
    status, body = request("POST", "/v1/runs", bad_rules, guest1_token)
    expect(status == 422 and body["error"]["code"] == "RULES_MISMATCH", "old rules rejected")

    status, body = request("POST", "/v1/runs", run_payload(3, 240000))
    expect(status == 401 and body["error"]["code"] == "UNAUTHORIZED", "missing bearer rejected")

    deletion_id = str(uuid.uuid4())
    status, body = request("DELETE", "/v1/guests/me", {"deletionId": deletion_id}, guest2_token)
    expect(status == 204, "guest deletion -> 204")
    status, body = request("DELETE", "/v1/guests/me", {"deletionId": deletion_id}, guest2_token)
    expect(status == 204, "deletion receipt retry -> 204")
    status, body = request("POST", "/v1/runs", run_payload(3, 260000), guest2_token)
    expect(status == 401, "deleted guest token is rejected")

    status, body = request("GET", "/v1/leaderboards?nightId=3&rulesVersion=standard-v4&limit=20")
    expect(not any(entry["nickname"] == guest2_name for entry in body["entries"]), "deleted guest removed from board")

    print("ALL SMOKE TESTS PASSED")
    print("guest1", guest1_id, guest1_name)
    return 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except AssertionError as failure:
        print("FAIL", failure)
        sys.exit(1)
