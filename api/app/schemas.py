from __future__ import annotations

import re
from uuid import UUID

from pydantic import BaseModel, ConfigDict, Field, field_validator

NICKNAME_PATTERN = re.compile(r"^[A-Za-z0-9_]{3,16}$")


class GuestCreate(BaseModel):
    model_config = ConfigDict(extra="forbid")

    nickname: str = Field(min_length=3, max_length=16)

    @field_validator("nickname")
    @classmethod
    def validate_nickname(cls, value: str) -> str:
        if not NICKNAME_PATTERN.fullmatch(value):
            raise ValueError("Use 3-16 ASCII letters, digits or underscores.")
        return value


class RunCreate(BaseModel):
    model_config = ConfigDict(extra="forbid")

    runId: UUID
    nightId: int = Field(ge=1, le=3)
    rulesVersion: str
    profileId: str
    mode: str
    outcome: str
    elapsedMs: int = Field(ge=0)
    minigameId: str
    objectiveProgress: int = Field(ge=0)
    motherSurvivals: int = Field(ge=0)
    fatherSurvivals: int = Field(ge=0)
    shadowDefences: int = Field(ge=0)


class DeletionRequest(BaseModel):
    model_config = ConfigDict(extra="forbid")

    deletionId: UUID
