# Plan

Adapt the friend-authored Unity game *Way Over Bedtime* into a phone-in-hand horror-stealth microgame for Android and iOS, and use the Assignment 1 report as the acceptance baseline. The six-week schedule is relative to the start of Assignment 2; it is not a course deadline.

## Scope
- **In:** Unity/URP 2D reuse of bedroom, Rabbit/Panda presentation, parent animation and audio; swipe/tap/two-finger gesture layer; 60-health Panda battle with 1.0 s cooldown; 10–15 s parent cycle with 4 s warning and 5 s inspection; tutorial; menu, pause, settings; haptics and redundant visual cues; lifecycle pause/resume; versioned preference storage; Android APK and iOS configuration.
- **Out:** accounts, cloud saves, advertisements, purchases, multiplayer, leaderboards, mid-night persistence and any network service. The genre and product rationale for omitting ranking is recorded in the report (Section 1.6) and in the change log.

## Measured targets
- Reference phone: Xiaomi 14T Pro — Dimensity 9300+, 12 GB physical RAM (+6 GB virtual), 512 GB, Android 16/API 36, build BP2A.250605.031.A3.
- Android API 26 floor / API 34 target, IL2CPP, ARM64; iOS 13.0 floor. Landscape only, 1920×1080 reference canvas.
- ≥95% of frames ≤16.7 ms over a ten-minute scripted encounter; touch-to-response p95 ≤100 ms; cold launch ≤5 s; peak memory ≤400 MB.
- iOS installation evidence is blocked without macOS/Xcode and a device; that coverage gap is reported, not inferred.

## Action items
- [ ] **Week 1 — Establish the build:** import the reused Unity project into the working repository (or a dedicated branch), inventory assets and licences, pin Unity and packages, set identifier/API floor/orientation, install an empty APK. Record provenance.
- [ ] **Week 2 — Gesture layer:** implement C1 classification (region, 80 px threshold, cancellation, one command per gesture) and C2 authoritative phone state; unit-test boundaries at 79/80/81 px and multi-touch interruption.
- [ ] **Week 3 — Gameplay integration:** connect bedroom, Panda battle, parent cycle, audio and visuals; apply the health divisor, parent-delay removal and terminal latch corrections; verify AT-04 and AT-05.
- [ ] **Week 4 — UX and platform:** tutorial, menus, settings persistence with backup, haptics adapter, safe areas, lifecycle pause with three-second preparation; verify AT-07, AT-08 and layout cases.
- [ ] **Week 5 — Polish and measure:** comfort options, art/copy revision, reference-device frame, latency, memory, rotation and contrast measurements; fix defects.
- [ ] **Week 6 — Accept and deliver:** full acceptance run, clean-checkout build, contribution and change records, demo rehearsal, evidence pack.

## Open items
- Cover fields (instructor, class, team, student names/IDs) and the actual submission date.
- Asset authorship and licence confirmation for every reused item.
- iOS hardware availability.
- Whether the team records optional participant feedback; no study is currently conducted and none is claimed.

The report contains the detailed requirements, architecture, data contracts, mockups, traceability and acceptance catalogue. Nothing above claims an implemented or tested mobile build.
