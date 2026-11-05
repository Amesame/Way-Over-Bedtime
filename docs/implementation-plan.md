# Assignment 2 implementation plan

Use report version 1.1 as the acceptance baseline. The six weeks are relative to Assignment 2, not course deadlines. No implemented or measured result is claimed.

## Scope

- Three nights: Fight Panda/Mother; Jumping Panda/Mother+Father; Panda Lane Runner/Mother+Father+Shadow.
- Shared 48-dp swipes, minigame taps, two-finger sleep and flashlight; freeze hidden-phone minigames, preserve state on pause and give 3 s resume preparation.
- Mother/Father/Shadow use music-only lead-ins, no threat alerts. Sound is required. Father's fake departure/recheck is one unresolved musical encounter; hiding the phone never silences enemy music.
- Tutorial, menus, records/badges, local progress with backup, guest HTTPS leaderboard, explicit submissions and offline recovery.
- No cloud saves, email/password accounts, ads, purchases, multiplayer or unfinished-night persistence.

## Delivery

| Week | Work and exit evidence |
|---|---|
| 1 | Pin Unity/packages, configure landscape/ARM64/API levels, inventory actual asset rights; install a reproducible Android APK. |
| 2 | Implement C1 gestures and C2 Fight/Jump/Lane rules; check lane edges, collision, scoring and hidden-phone freeze. |
| 3 | Implement eligible enemies and music motifs; verify fake return, scheduling, cue/phase resume and one result. |
| 4 | Add tutorial, menus, progress, records, guest API, submissions/cache and lifecycle recovery. |
| 5 | Exercise network/storage failures, token/deletion security, accessibility and device profiling. |
| 6 | Run all Must acceptance subcases, fix failures, clean-checkout build and rehearse the three-night demo. |

## Targets and evidence

Reference device: Xiaomi 14T Pro, Android 16/API 36. Android floor API 26, target API 34+, ARM64; iOS 13+ remains unverified without macOS/Xcode and a device. Report targets: at least 95% of frames within 16.7 ms, touch response p95 at most 100 ms, cold launch at most 5 s, peak encounter memory 400 MB.

Record Pass/Fail/Blocked by build, device and acceptance subcase. Confirm class/team details, interview method/date/consent, asset licences and individual contributions. The report defines full requirements, API contracts, mockups and checks; the browser walkthrough is not gameplay/backend acceptance evidence.
