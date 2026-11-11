from __future__ import annotations

import os
from functools import lru_cache


@lru_cache(maxsize=1)
def get_settings() -> "Settings":
    return Settings()


class Settings:
    def __init__(self) -> None:
        self.database_url = os.environ.get(
            "DATABASE_URL",
            "postgresql://wayoverbedtime:wayoverbedtime@db:5432/wayoverbedtime",
        )
        self.token_hmac_secret = os.environ.get("TOKEN_HMAC_SECRET", "")
        if not self.token_hmac_secret:
            raise RuntimeError("TOKEN_HMAC_SECRET is required")

        self.enforce_https = os.environ.get("ENFORCE_HTTPS", "1") == "1"
        origins = os.environ.get("ALLOWED_ORIGINS", "*").strip()
        self.allowed_origins = [origin.strip() for origin in origins.split(",") if origin.strip()]
        self.max_body_bytes = int(os.environ.get("MAX_BODY_BYTES", "16384"))
        self.deletion_receipt_hours = int(os.environ.get("DELETION_RECEIPT_HOURS", "24"))


settings = get_settings()
