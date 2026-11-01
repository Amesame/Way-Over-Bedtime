# Assignment 2 implementation plan

Version 0.3 — 1 November 2026. Build the original Android precision platformer and required anonymous leaderboard specified in `assignment-1/report.tex`. Player submission is opt-in; leaderboard implementation, deployment and failure handling are Must scope. Offline gameplay remains independent of service availability. The six-week roadmap is relative to kickoff, not a claimed course deadline.

## Scope and acceptance
- **Must:** Unity 6000.3.8f1; landscape Android API 26+/ARM64; charged multi-touch jumping; one three-zone course with at least 30 platforms; tutorial; screens S1–S9; lifecycle-safe local progress; settings/statistics; deployed HTTPS leaderboard, anonymous sessions, consent, retry/cache/outbox, deletion and retention; reproducible APK/backend instructions and acceptance evidence.
- **Should:** FR-11 mirrored controls and optional haptics. Cosmetic skins and a second course remain Could.
- **Excluded:** multiplayer, purchases/ads, cloud saves, level editor, iOS, authoritative anti-cheat and copied commercial assets.
- **Save contract:** snapshot captures at most 4 active seconds apart and durable validated commits within 1 wall-clock second under healthy storage give at most 5 active seconds of sudden-kill loss. Missed budgets are visible. Completion atomically persists result/current-result selection/personal record and clears the active run; failure remains paused and cannot enable submission. OS callbacks are best effort.
- **Measurement contract:** minimum supported RAM is 3 GB; the reference phone is a Xiaomi 14T Pro (Dimensity 9300+, 12 GB physical RAM, 512 GB, Android 16/API 36). A 60 fps rendering target is distinct from the 95%-within-20-ms frame gate. No device or staging result is claimed yet.
- **Service environment:** required ranking API and PostgreSQL run on an Oracle Cloud Infrastructure Always Free VM with 24 GB RAM; deployment configuration is recorded with the load evidence.

## Six-week roadmap

| Stage | Implementation and responsibility | Evidence gate |
| --- | --- | --- |
| Week 1 | Build owner pins dependencies/toolchain, sets unique Android identifier and API 26 floor, establishes component boundaries and installs an empty APK. Backend owner provisions the service on the selected VM and records the environment. | Reproducible installation and deployment skeleton; build subset of AT-15 only. |
| Week 2 | Gameplay owner implements input/charge/movement/collisions in an arena. Backend owner implements guest/session/database contracts. | AT-02 and arena portions of AT-03/NFR-02; API contract fixtures. Course/lifecycle dependencies remain open. |
| Week 3 | Gameplay/content owners build tutorial, complete route/camera/summit/statistics. Backend owner implements ordering and idempotent submission. | Full traversal and AT-04; partial AT-07/09 teaching/statistics; API fixtures. Durable completion and tutorial flags wait for persistence. |
| Week 4 | Data/UI owners implement serialized generation-based saves, recovery, pause, settings, confirmations and atomic completion. | Full AT-01/05/06/07/08/09 and AT-13 layout/compatibility evidence; close earlier partial cases. |
| Week 5 | Backend/data/UI owners integrate required leaderboard, credentials, durable outbox/cache, deletion and offline/error states on deployed HTTPS staging. Add FR-11 if feasible. | Required AT-10/14, NFR-10 timing/load evidence, offline regression checks; AT-11 if implemented. |
| Week 6 | All owners resolve defects; quality owner executes the final functional and performance suite on the reference phone. Build/backend owners finalize reproducible release/deployment. | Full applicable acceptance suite, AT-12/15, signed APK, deployment/build instructions, raw evidence, actual contributions/change record and A02 demonstration. |

Early milestones collect **partial evidence**, not completed AT passes while dependent clauses are missing. Final acceptance uses the release candidate. All current AT statuses remain **Not run**. The backend is not deferred behind a gate requiring its own acceptance to have already passed.

## Evidence and presentation

A01 delivers the cited specification and navigable static design; its 6–8 minute walkthrough explains the problem, scope, architecture/data contracts, screen routes and planned acceptance. It does not claim playable behavior, device measurements or participant results.

A02 demonstrates the actual APK and deployed service: tutorial/jumps/falls, interruption recovery, settings, legitimately completed results, opt-in ranking, offline fallback and profile-deletion route. Test records identify subcase, requirement, build/device/environment, inputs, expected/actual outcome and evidence. A debug summit shortcut cannot establish release-course traversability.

No external participant study is conducted or reported. Tutorial quality is verified through deterministic AT-09 teaching and state checks; conclusions about comfort or learnability remain design intentions.

## Remaining inputs

- Actual team responsibilities and submission dates are not inferred or fabricated.
- Reference device and hosting are selected; remaining deployment details and the date of measurement must be recorded with the evidence. Missing data leaves the affected results Blocked.
- The report's NFR protocols define frame, input, save-loss, startup, memory, battery, compatibility and network measurements. The backend owner records service deployment and staging-only load-test configuration; production rate limits are tested separately.
