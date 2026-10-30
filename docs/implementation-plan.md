# Plan

Build an original Android precision platformer inspired by Jump King's charge-and-release mechanic. Use the Assignment 1 report as the proposed acceptance baseline, implement and validate the offline game first, then add the optional leaderboard if the required features are stable. The six-week schedule below is relative to kickoff; it is not a course deadline.

## Scope
- In: Unity 6000.3.8f1; landscape Android; multi-touch charged jumping; one vertical course with three zones and at least 30 platforms; tutorial; menus/settings; pause and interruption handling; robust local saves; personal statistics; installable APK and acceptance evidence. Online ranking and mirrored controls/haptics are Should features.
- Out: multiplayer, purchases/ads, cloud saves, level editor, iOS distribution, advanced anti-cheat, and copied commercial game assets.

## Action items
- [ ] **Week 1 — Freeze the specification:** review `assignment-1/report.tex`, complete team details, gather participant evidence, confirm backend grading expectations, select real test hardware, and approve FR/NFR/UC/AT IDs.
- [ ] **Week 1 — Establish the build:** pin dependencies, choose the Android application identifier, confirm API 26+/ARM64 support, create the layered `Assets/Game` folders, and install a first APK with reproducible instructions.
- [ ] **Week 2 — Implement and validate the jump mechanic:** add InputRouter, JumpModel and PlayerMotor; check charge clamping, direction choice, grounded checks, multi-touch cancellation, wall/ceiling collisions, and 30/60 fps consistency (AT-02/03).
- [ ] **Week 3 — Complete the playable course:** build tutorial and three-zone route, vertical camera, bottom floor, summit, timer and statistics; record a complete traversal and prepare the mid-term APK (AT-04/07/09).
- [ ] **Week 4 — Add reliable saves:** implement versioned snapshots, periodic/landing/pause saves, serialized writes, backup recovery, schema checks and storage-failure messages; exercise interruption and process-kill cases (AT-05/06).
- [ ] **Week 4 — Complete the UI:** implement screens S1–S9, pause/settings, confirmation and recovery variants; verify safe areas, scaled controls, mute/reduced-motion behavior and real-device usability (AT-01/08/13).
- [ ] **Week 5 — Add accepted Should features:** implement the documented ranking API, secure anonymous credentials, outbox/cache, idempotent uploads, deletion and failure states; then mirrored controls/haptics. Defer them through documented scope control if Must features remain incomplete (AT-10/11/14).
- [ ] **Week 6 — Validate and deliver:** execute every Must acceptance case, measure performance and compatibility, resolve defects, build/install from a clean checkout, and deliver APK, README, change log, test evidence, actual contributions and demo script (AT-12/15).

## Open questions
- Who are the team members, which responsibilities will each own, and what are the actual submission dates?
- Which Android phones are available for reference performance and minimum compatibility checks?
- Does the instructor require a live backend for this game, making FR-10 Must rather than Should?

The report contains the detailed architecture, data/API contract, mockups, traceability matrix and test catalogue. Every item above is planned; none claims completed gameplay implementation.
