from __future__ import annotations

from .schemas import RunCreate

RULES = "standard-v4"
NIGHT_OBJECTIVES = {
    1: ("FightPanda", 60),
    2: ("JumpingPanda", 100),
    3: ("LaneRunner", 50),
}
NIGHT_ONE_MINIMUM_MS = 59000


def validate_run(run: RunCreate) -> tuple[str | None, str | None]:
    """Return (error_code, message) or (None, None) for a valid Standard v4 victory."""
    if (
        run.rulesVersion != RULES
        or run.profileId != RULES
        or run.mode != "Standard"
        or run.outcome != "Victory"
    ):
        return "RULES_MISMATCH", "Only Standard victories for standard-v4 are accepted."

    expected = NIGHT_OBJECTIVES.get(run.nightId)
    if expected is None:
        return "OBJECTIVE_MISMATCH", "Check this night's objective."

    minigame, objective = expected
    if run.minigameId != minigame or run.objectiveProgress != objective:
        return "OBJECTIVE_MISMATCH", "Check this night's objective."

    if run.nightId == 1 and (run.fatherSurvivals != 0 or run.shadowDefences != 0):
        return "INVALID_COUNTERS", "Night 1 has no Father or Shadow counters."
    if run.nightId == 2 and run.shadowDefences != 0:
        return "INVALID_COUNTERS", "Night 2 has no Shadow counter."

    if run.nightId == 1 and run.elapsedMs < NIGHT_ONE_MINIMUM_MS:
        return "INVALID_DURATION", "Night 1 runs must last at least 59 seconds."

    return None, None
