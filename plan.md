# Way Over Bedtime — Assignment 2 Implementation Plan

**Baseline:** report version 1.1 / rules `standard-v4` (5 November 2026)
**Branch:** `Hoang` @ `db8ced6` (worktree `/mnt/D/bk/mobiledev/BTL-Mobile-Hoang`)
**Unity:** `6000.3.8f1` (Unity 6.3 LTS), URP 2D, Input System 1.18
**Status:** Night 1 prototype only. No Assignment 2 acceptance evidence yet.

This plan is the working checklist. The report remains the acceptance contract; where this plan and the report disagree, the report wins and the difference must be logged in `CHANGELOG.md`.

## Progress log — 2026-11-10

- [x] C1 `MobileGestureManager`, C3 `NightController`, C7 `ThreatDirector` extracted from `GameManagerScript`; scene rewired.
- [x] Enemy soundtrack and phone audio use separate `AudioSource`s.
- [x] Core asmdef + EditMode tests: 20/20 passed.
- [x] PlayMode scene/audio tests: 2/2 passed.
- [x] Bundle ID `com.smaicao.wayoverbedtime`, minSdk 26, landscape-only, ARM64/IL2CPP build script.
- [x] Android Build Support installed through Unity Hub.
- [x] Baseline APK: IL2CPP/ARM64 build succeeded (`Builds/Android/WayOverBedtime.apk`, 41 MB). Device install/run pending (no adb device).

---

## 0. Current state (verified on branch `Hoang`)

| Area | Current state |
|---|---|
| Scenes | `TitleScene`, `GameScene`, `DeathScene`, `WinScene` — all in build settings |
| Active scene | `Untitled` (empty, only `Main Camera`) |
| Scripts | 8: `GameManagerScript`, `PlayerScript`, `ParentScript`, `CameraManagerScript`, `AudioManagerScript`, `ButtonScript`, `PlayerVisualScript`, `ParentVisualScript` |
| Gameplay | Night 1 only: swipe phone up/down, tap to attack, two-finger eyes closed, panda 60 HP, 1 s cooldown, parent check, jumpscare/defeat, win scene |
| Parent check | random 10–15 s → footsteps 4 s → 1.4 s warning → 5 s inspection → continue |
| Result | HP ≤ 0 → `WinScene`; unsafe during check → jumpscare 2 s → `DeathScene` |
| Audio | One `musicSource` follows phone power; this violates the required phone-independent enemy soundtrack |
| Threats | Mother-like single check only. No scheduler, no Father fake departure/recheck, no Shadow/flashlight |
| Data | No local save, progress, records, settings, badges, submissions or API |
| Tests | No test assembly or automated tests |
| Android | minSdk 25 (target is 26), ARM64, IL2CPP for Android, auto-rotate, bundle ID still `com.DefaultCompany.2D-Project` |
| Active build target | `StandaloneLinux64`, not Android |
| Tooling | Unity MCP active on `http://127.0.0.1:8080/mcp`; all 10 tool groups enabled; Unity bridge healthy |

**Key gaps:** Night 2, Night 3, Father, Shadow, scheduling, pause/resume, lifecycle, save/progress, settings, records, leaderboard/API, tutorial, tests, Android build, performance and accessibility evidence.

---

## 1. Definition of done

Assignment 2 is done when all of the following are true:

- [ ] All **Must** requirements from report v1.1 are implemented: FR-01–FR-08, FR-10–FR-14.
- [ ] **Should** items FR-09 (comfort) and FR-15 (Practice) are implemented if time allows; otherwise recorded as a documented gap without weakening Must.
- [ ] AT-01–AT-16 applicable subcases pass on the reference device and staging backend, with Pass/Fail/Blocked evidence.
- [ ] A clean checkout builds a signed Android APK from `README.md` (gate: no build = 40/100 cap).
- [ ] iOS configuration is retained but reported as unverified without macOS/Xcode/device.
- [ ] Local save is atomic and survives corruption/process death; no unfinished night is persisted.
- [ ] Guest leaderboard works with HTTPS, idempotent submit, offline queue/cache and deletion; no secrets in repo/logs.
- [ ] Performance targets measured: ≥95% frames ≤16.7 ms, touch p95 ≤100 ms, cold launch ≤5 s, peak encounter memory ≤400 MB on the reference device.
- [ ] Accessibility: 48-dp targets, 4.5:1 text contrast, 200% text scaling where specified, reduced flash/vibration, required-sound limitation disclosed.
- [ ] Asset licences/provenance and AI-assistance declaration are recorded.
- [ ] `CHANGELOG.md` records every deviation from report v1.1 with rationale, test and commit.
- [ ] 6–8 minute demo rehearsed; each member can explain their own code and tests.

---

## 2. Target architecture

### 2.1 Components C1–C8

| ID | Target file(s) | Responsibility | Current source |
|---|---|---|---|
| C1 | `Assets/Scripts/Input/MobileGestureManager.cs` | Contacts, origin region, 48-dp swipe/tap classification, cancellation, one command per gesture; owns flashlight contact | `GameManagerScript.HandleInputs` |
| C2 | `Assets/Scripts/Game/PlayerController.cs`, `Assets/Scripts/Game/Minigames/*.cs` | Phone/eyes state, selected minigame, objectives, cooldown, freeze/resume | `PlayerScript`, parts of `GameManagerScript` |
| C3 | `Assets/Scripts/Game/NightController.cs` | Run phase, active elapsed, one final result, run UUID, ordering guard | `GameManagerScript` state |
| C4 | `Assets/Scripts/Presentation/AudioDirector.cs`, `HUDPresenter.cs` | Enemy soundtrack independent of phone audio; view/feedback; optional haptics | `AudioManagerScript`, visual scripts |
| C5 | `Assets/Scripts/UI/ScreenRouter.cs`, `Assets/Scripts/UI/LifecycleGuard.cs` | S1–S9, pause/preparation, safe areas, OS events | `ButtonScript`, parts of `GameManagerScript` |
| C6 | `Assets/Scripts/Data/LocalStore.cs`, `SaveModels.cs` | Preferences/progress/results/queue, atomic write, backup, schema migration | none |
| C7 | `Assets/Scripts/Game/Threat/ThreatDirector.cs`, `ThreatClock.cs`, `EncounterRunner.cs` | Mother/Father/Shadow clocks, safety, fake departure/recheck, beam, grace | `ParentScript`, parts of `GameManagerScript` |
| C8 | `Assets/Scripts/Data/LeaderboardClient.cs` | Guest registration, submit status, board cache, deletion | none |

### 2.2 Folder layout and assemblies

```
Assets/
  Config/
    GameRules_standard-v4.asset
    NightDefinition_1.asset ... NightDefinition_3.asset
    ThreatProfile_standard-v4.asset
  Scripts/
    Core/          run state machine, scheduler, gesture classifier, result resolver, DTOs
    Input/
    Game/          NightController, PlayerController, Minigames/, Threat/
    Presentation/  AudioDirector, HUD, visuals
    UI/            ScreenRouter, panels, lifecycle
    Data/          LocalStore, SaveModels, LeaderboardClient
  Tests/
    EditMode/      pure logic tests
    PlayMode/      scene/input/freeze/lifecycle tests
```

Assembly definitions:

- `WayOverBedtime.Core.asmdef` — pure C#, no `UnityEngine` references; unit-testable.
- `WayOverBedtime.Game.asmdef` — references Core, Input System, URP.
- `WayOverBedtime.Tests.EditMode.asmdef` — references Core + NUnit.
- `WayOverBedtime.Tests.PlayMode.asmdef` — references Game + Test Framework.

> Refactor rule: move logic out of `GameManagerScript` in small slices; keep the game playable after every commit.

### 2.3 Configuration assets

Use ScriptableObjects instead of hard-coded values:

- `GameRules`: rulesVersion/profileId `standard-v4`, night mapping, grace 4 s, result order.
- `NightDefinition`: night id, minigame id, objective (60/100/50), course id (`lane-v1` for Night 3), unlocked-by.
- `ThreatProfile`: Mother/Father/Shadow lead-in, inspection, fake/recheck, defence/hold, approach lists and tie order.
- `AudioProfile`: phone/minigame clips and enemy motif clips, volumes.
- `UICopy`: labels, error strings, required-sound notice.

Changing any of these values requires a new profile/rules version and a changelog entry.

### 2.4 Scene and screen map

Keep the four scenes and add a persistent UI prefab/panel set:

| Screen | Where |
|---|---|
| S1 Menu, S2 Tutorial, S7 Choose Night, S8 Records, S9 Leaderboard, Settings | `TitleScene` + `UIRoot` panels |
| S3 Bedroom, S4 Pause/Preparation | `GameScene` |
| S5 Victory | `WinScene` |
| S6 Defeat | `DeathScene` |
| Loading/error/empty states | panel in `UIRoot`, never an endless spinner |

`ScreenRouter` owns a simple stack; Back follows the screen hierarchy; Settings returns to its caller.

---

## 3. Six-week delivery plan

Owners: **K** = Khang (C1/C2/C3/C7), **Đ** = Đạt (C6/C8/backend), **H** = Hoàng (C4/C5/UI/build), **All** = shared acceptance and demo.

### Week 0 — baseline and build hygiene (1–2 days)

- [ ] Set bundle ID (e.g. `com.smaicao.wayoverbedtime`), version code, minSdk **26**, targetSdk **35/36**, ARM64, IL2CPP, **landscape**, safe areas (K/H).
- [ ] Switch active build target to Android and produce a baseline APK; record Unity/package versions and SHA-256 (H).
- [ ] Add assembly definitions and empty EditMode/PlayMode test assemblies; confirm Test Runner discovers them (K).
- [ ] Asset licence/provenance audit; remove or replace unknown assets; add `CREDITS.md` (H).
- [ ] Add `README.md` build/run section; confirm clean-checkout build (All).

**Exit:** installable baseline APK + tests run + licence list.

### Week 1 — core logic + Night 1 vertical slice

- [ ] Implement `RunStateMachine` (Menu → Playing → MusicLeadIn → Inspection/FakeDeparture/Recheck/Defence → Paused/Preparation → Victory/Defeat) (K).
- [ ] Implement `RunClock`/active elapsed rules: includes threat phases, excludes loading/pause/preparation (K).
- [ ] Implement `ResultResolver` with order: pause/terminal guard → enemy safety/deadline → minigame collision → minigame win; one commit (K).
- [ ] Implement `GestureClassifier` with dp conversion, 48-dp threshold, origin region, tap vs swipe, cancellation (K).
- [ ] Refactor Night 1 into C1/C2/C3/C7; keep `GameScene` playable (K).
- [ ] Separate enemy soundtrack from phone/minigame audio (H).
- [ ] Add EditMode tests for gesture classification, result order, clock elapsed (K).
- [ ] Add PlayMode tests for phone hide/eyes close freeze and cooldown boundary (K).

**Exit:** Night 1 matches FR-01–FR-06 except full Father/Shadow; AT-01/02/03/04 subset passes.

### Week 2 — Night 2 + input completion

- [ ] Implement `JumpingPanda`: auto-run, obstacle every 2 s (first at 2 s), jump 0.8 s, grounded-only, no queue, hitbox collision, 100 points (K).
- [ ] Implement `LaneRunner` model: 3 lanes, centre start, row every 3 s, blocked lane L/C/R cycle, 50 points, edge taps ignored (K).
- [ ] Complete C1: lane buttons/flashlight consume contacts; two-finger cancel; no swipe-to-tap (K).
- [ ] Build Tutorial and Choose Night panels; teach all controls and enemy responses (H).
- [ ] Add PlayMode tests for jump timing, lane edges, collision/scoring, hidden-phone freeze (K).
- [ ] Profile both minigames on the reference device; remove per-frame allocations (H/All).

**Exit:** all three minigames playable in dev; AT-04 passes; no input conflict.

### Week 3 — threats, audio and one result

- [ ] Implement `ThreatDirector` with independent Mother/Father/Shadow approach lists and `standard-v4` values (K).
- [ ] Implement earliest-due/tie order, other-clock freeze, only-resolved-index advance, 4 s post-encounter grace, no overlap (K).
- [ ] Implement Mother 4 s lead-in + 5 s inspection; Father 4 s + 5 s + 1 s fake departure + immediate 3 s recheck; Shadow 4 s + 6 s defence + 2 s continuous beam (K).
- [ ] Enforce per-frame safety; one unsafe frame = one immediate defeat; beam reset on release/exit/second finger; exact-deadline success (K).
- [ ] Implement enemy motifs and phone-independent audio; normal music only after whole encounter; one scream and 2 s defeat transition (H).
- [ ] Add PlayMode tests for phase boundaries, fake departure, beam progress, result precedence (K).

**Exit:** AT-05/06/11/12 subset passes; Father motif continues through recheck.

### Week 4 — campaign, save, UI and online

- [ ] Implement `LocalStore`: preferences and progress JSON, `.tmp` + `.bak`, atomic replace, schema version, future-schema preservation (Đ).
- [ ] Implement progress: unlocks, best times per night/version, badges, latest 20 results, pending queue (Đ).
- [ ] Implement Settings (music/effects/haptics/reduced flash/reduced vibration) and required-sound notice (H).
- [ ] Implement Records, Leaderboard, guest setup, Pending/Sent/Rejected/delete states (H/Đ).
- [ ] Implement `LifecycleGuard`: background/lock/audio focus → pause, 3 s frozen preparation, restored cue position, fresh contacts (H).
- [ ] Implement FastAPI + PostgreSQL service: guests, runs, leaderboards, delete; Docker Compose; HTTPS staging (Đ).
- [ ] Implement `LeaderboardClient`: 5 s timeout, idempotent runId, offline cache, explicit submit, deletion retry (Đ).
- [ ] Add EditMode tests for save atomicity/corruption and API validation; PlayMode lifecycle tests (Đ/K).

**Exit:** AT-07/08/13/14/15 subset passes; offline play + online submission demo.

### Week 5 — faults, security, accessibility and performance

- [ ] Fault injection: corrupt primary/both files, write failure, timeout, 401/422/429/5xx, duplicate submit, changed payload 409, process death, lost deletion response (Đ/K).
- [ ] Token storage in Android Keystore; no tokens/nicknames in logs; manifest/permission review (Đ/H).
- [ ] Accessibility pass: 48-dp targets, 4.5:1 contrast, 200% text where specified, safe areas, cutouts, reduced effects (H).
- [ ] Performance pass: frame pacing, touch latency, cold launch, memory, thermal state; record raw captures (H/All).
- [ ] Android release build with keystore; clean-checkout install; record APK SHA-256 (H).

**Exit:** AT-09/10/15 complete; performance report; release APK.

### Week 6 — full acceptance, fixes and demo

- [ ] Run AT-01–AT-16 Must suite on the reference device + staging backend; log Pass/Fail/Blocked (All).
- [ ] Fix failures; freeze scope; no new features after the freeze.
- [ ] Write `CHANGELOG.md` against v1.1; contribution record; limitations; iOS gap (All).
- [ ] Rehearse 6–8 min demo: three nights, Father fake/recheck, Shadow, pause/resume, offline/online, failure cases (All).
- [ ] Final clean build, install, submission pack and oral-defence notes (All).

**Exit:** submission-ready APK, evidence pack, demo.

---

## 4. Gameplay work packages

### 4.1 C1 — gestures (`MobileGestureManager`)

- Convert screen pixels to dp with `densityDpi/160` (Android) or the supplied scale; fallback `1920×1080` Canvas scale only if no density is available.
- Swipe up/down: `|Δy| ≥ 48 dp`, start in right half or lower half, one command, never a tap.
- Tap: total travel `<48 dp`, release inside the active phone game, phone out, eyes open, phase Playing or MusicLeadIn.
- Two-finger hold anywhere closes eyes next frame; second contact cancels a single-finger action; after release to one finger, a fresh press is required.
- Lane buttons and Flashlight consume their contacts; they cannot swipe or act in the minigame.
- No queued actions; no action while hidden, eyes closed, suspended, paused or terminal.

**Tests:** 47/48/49 dp at 1×/2×/3×; origin outside region; diagonal 60 dp with vertical <48 dp; second-finger cancel; phone-state repeat; UI-contact isolation.

### 4.2 C2 — Night 1 Fight Panda

- 60 HP, each valid tap −1 HP, cooldown ≥1 s; early taps do not reset cooldown; HP 0 wins once.
- Tap only inside the phone game area, phone out, eyes open, eligible phase.
- Freeze cooldown, hit animation and input while hidden/closed/encounter/pause; restore the same cooldown at resume.
- Reject input during inspections, fake departure/recheck and Shadow defence.

### 4.3 C2 — Night 2 Jumping Panda

- Auto-run fixed course; obstacle crossing every 2 s of minigame time, first at 2 s.
- Jump lasts 0.8 s; safe crossing at 0.4 s; grounded tap only; no queue/double jump.
- Actual hitbox collision loses; each safely passed obstacle scores once; 100 wins.
- Suspension/resume cannot reset an obstacle, award a point or skip a crossing.

### 4.4 C2 — Night 3 Panda Lane Runner

- Three lanes, centre start; left/right tap moves one adjacent lane; outward edge tap ignored.
- `lane-v1`: first row at 3 s, then every 3 s; exactly one blocked lane cycling Left → Centre → Right; two open.
- Current-lane hitbox overlap loses; safely passing scores once; 50 wins; collision precedes the 50th point.
- No jump/slide/power-up/speed increase; retry resets centre/0/first row/new UUID.

### 4.5 C7 — threat director

| Enemy | Lead-in | Encounter | Required response |
|---|---|---|---|
| Mother | 4 s | 5 s inspection | phone hidden + ≥2 fingers every frame |
| Father | 4 s | 5 s inspection + 1 s fake departure + immediate 3 s recheck | hidden + ≥2 fingers through recheck; motif continues; no new lead-in/grace |
| Shadow | 4 s | 6 s defence | hidden + eyes open + continuous Flashlight hold 2 s |

- `standard-v4` approach lists: Mother 12/10/15/11 s (all nights), Father 20/24/18/22 s (nights 2/3), Shadow 14/12/18/16 s (night 3).
- Clocks advance only in Playing with no active threat; other clocks freeze; earliest due wins; ties Mother → Father → Shadow; only the resolved index advances.
- 4 s grace after a whole encounter; Father's fake departure is not an encounter end; no threat overlaps.
- Pause freezes clocks/grace; preparation freezes them; outcome cancels them.
- One unsafe frame triggers one immediate defeat; exact Shadow deadline success is valid; beam progress is earned only in defence.

### 4.6 C3 — result and phase order

Per frame: pause/terminal guard → enemy safety/deadline → minigame collision → minigame win.

- Commit one result once; later callbacks cannot change it.
- Victory: assigned objective complete and safe.
- Defeat causes: Mother, Father, Shadow, Obstacle.
- Active elapsed includes lead-ins, inspections, fake/recheck/defence; excludes loading, pause and preparation.
- Defeat: one scream, optional 1.5 s vibration, scene after 2 s.

### 4.7 C4 — audio

- Separate `enemyMusicSource` from `phone/minigameSource`.
- Enemy source continues when phone hidden or eyes closed; phone source follows phone state.
- Motifs: Mother low repeated; Father unresolved lower through fake/recheck; Shadow rising dissonant.
- Normal music only after whole encounter; never at Father's fake departure.
- Pause saves and restores `AudioSource.time` with the phase; preparation stays frozen.
- Optional haptics never signal threats; unsupported haptics disable the toggle without error.

---

## 5. UI/UX plan

- S1 Menu: Play/Choose Night, Tutorial, Records, Leaderboard, Settings.
- S2 Tutorial: staged swipe, tap, two-finger hold, Mother, Father fake/recheck, Shadow flashlight; skippable; no progress change.
- S3 Bedroom: phone states, HUD objective, Pause, no threat banner/countdown.
- S4 Pause/Settings: freeze, Resume → 3 s preparation, End Night, settings, required-sound copy.
- S5 Victory: cause, saved progress, Replay/Next/Records/optional submit.
- S6 Defeat: cause, Retry, earlier progress retained.
- S7 Choose Night: Completed/Available/Locked with words + button state.
- S8 Records: local bests, badges, latest results, empty state.
- S9 Leaderboard: board, guest setup, Pending/Sent/Rejected, deletion confirmation/retry, offline cache timestamp.
- Loading/error/empty states: every screen must have one; no endless spinner.
- Safe areas: Canvas Scaler 1920×1080, match 0.5; HUD/help use `Screen.safeArea`; gestures use full display.
- Touch targets ≥48 dp; essential text ≥4.5:1; 200% text scaling on menu/settings/guest/records; no colour-only or vibration-only meaning.

---

## 6. Data, save and online API

### 6.1 Local files

- `preferences.json`: schemaVersion 1, music/effect volume [0,1], haptics, reduced flash/vibration, tutorial seen.
- `progress.json`: schemaVersion 1, completed nights, unlocked night, best times per night/version, badge IDs, latest 20 results, pending submissions.
- Each file uses a primary, temporary and last-valid backup; validate temp before atomic replace.
- Result + unlock + badge + pending changes commit together; failed write keeps old file and reports session-only/unsaved values with Retry.
- Corrupt primary → backup + notice; both corrupt → defaults + notice; unknown future schema preserved and session uses defaults.
- No unfinished night is persisted; process death returns to Menu.

### 6.2 Backend (FastAPI + PostgreSQL)

| Route | Contract |
|---|---|
| `POST /v1/guests` | nickname 3–16 ASCII letters/digits/underscore → 201 guestId/nickname/bearerToken |
| `POST /v1/runs` | auth; runId UUID, nightId, rulesVersion/profileId `standard-v4`, Standard victory, elapsedMs, minigameId, objectiveProgress, three counters; 201 accepted; identical retry 200; changed payload/owner 409 |
| `GET /v1/leaderboards` | nightId, rulesVersion, limit 1–20 → top 20 with rank/nickname/elapsedMs/runId; public read |
| `DELETE /v1/guests/me` | auth + deletionId; 204; 24 h hash-only receipt for lost-response retry; campaign stays local |

- Validation: exact night/game/objective mapping; 1/Fight/60, 2/Jump/100, 3/Lane/50; Father/Shadow counters zero where ineligible; 59000 ms minimum only Night 1; 422 codes `RULES_MISMATCH`, `OBJECTIVE_MISMATCH`, `INVALID_COUNTERS`, `INVALID_DURATION`.
- Rate limits: 5 registrations, 10 submissions, 60 reads/min/client; `Retry-After` on 429.
- HTTPS only; 5 s client timeout; no network work on gameplay frames; explicit submit, no background auto-upload.
- One best per guest/night/version; stable ties; pending queue never silently dropped.
- Deletion: confirmed only after acknowledgement; local campaign untouched; lost response retries within receipt window.
- Secrets: bearer token in Android Keystore (iOS Keychain gap reported); never in JSON/logs/screenshots/repo.

---

## 7. Testing and evidence

### 7.1 Automated

- **EditMode:** gesture classification (thresholds, regions, cancellation), threat scheduler (lists, ties, freeze, grace), result precedence, elapsed-time rules, save serialization/atomic decisions, API DTO/validation, guest nickname rules.
- **PlayMode:** phone/eye freeze, cooldown boundaries, jump timing, lane edges/collision, Father phases, Shadow beam reset/deadline, pause/resume cue position, one-result guard.
- Run tests through Unity Test Runner or MCP `run_tests`; block merges on failures.

### 7.2 Manual acceptance

- Execute AT-01–AT-16 subcases on the reference device and staging backend.
- Record: test/subcase, requirement, commit/build SHA, tester/date, device/OS, preconditions, inputs, expected/actual, Pass/Fail/Blocked, evidence path, defect, retest.
- A test passes only when every applicable subcase passes on the recorded build/device.
- iOS: retain configuration, mark all device checks Blocked (no macOS/Xcode/device).

### 7.3 Performance protocol

- Reference device: Xiaomi 14T Pro, Android 16/API 36; disable virtual-memory extension; record density, storage, battery, thermal state.
- Three 10-minute scripts spanning all minigames, Father recheck, Shadow, failure/restart; 50% brightness, battery saver off, same thermal band.
- Report median/p95/worst frame, touch-to-visible p95, cold launch, peak RSS, APK size and battery drain; capture raw traces.

---

## 8. Build and release

- Android: minSdk **26**, targetSdk **35/36**, ARM64, IL2CPP, landscape, bundle ID set, version code increment, release keystore outside repo.
- `README.md`: tool versions, build command, backend env/Docker command, APK path, test command, known gaps.
- Clean-checkout build and install on reference device; record APK SHA-256 and commit.
- iOS: keep settings; no build/device claim without macOS/Xcode.
- Permissions: network only for explicit leaderboard; no camera/microphone/location/contacts; vibration optional.
- Asset credits/licences and AI declaration included in submission.

---

## 9. Risks and cut line

| Risk | Mitigation | Trigger |
|---|---|---|
| Large refactor breaks the prototype | Slice-by-slice moves; keep Night 1 playable; tests at each step | any scene regression |
| Two-finger ergonomics | Week 1/2 reference-phone trial; adjust valid area without changing rule | user cannot hold comfortably |
| Audio/phase desync | One state machine owns phase; audio follows phase; pause saves `AudioSource.time` | motif continues after encounter |
| API hosting unavailable | Docker Compose locally; deploy staging early; local cache/offline fallback | no reachable HTTPS host |
| Time overrun | Must-first: Night 1 + Mother + save + build; then Night 2; Night 3; API; Should last | end of Week 4 |
| Performance on device | Profile Weeks 2 and 5; reduce effects before required behaviour | frame budget miss |
| Unlicensed assets | Week 0 audit; replace before mid-term build | provenance unknown |

**Cut line if time is short:** never cut Night 1, input safety, pause/resume, local save, result order, or the reproducible build. Cut FR-09/FR-15 (Should) and reduce visual polish before cutting Must behaviour.

---

## 10. Immediate next tasks (first 10)

1. [ ] Set bundle ID, minSdk 26, targetSdk 35/36, landscape, ARM64/IL2CPP; switch active target to Android.
2. [ ] Produce baseline APK and record SHA-256 + tool versions.
3. [ ] Add `Core`/`Game`/test assembly definitions and move pure logic.
4. [ ] Add `GameRules`, `NightDefinition`, `ThreatProfile` assets with `standard-v4` values.
5. [ ] Implement and test `GestureClassifier` (47/48/49 dp, origin, cancellation).
6. [ ] Implement and test `ResultResolver` (enemy safety → collision → win; one result).
7. [ ] Refactor Night 1 to C1/C2/C3/C7; keep `GameScene` playable.
8. [ ] Split enemy soundtrack from phone audio; verify hide phone/close eyes.
9. [ ] Implement Night 2 Jumping Panda and its PlayMode tests.
10. [ ] Implement Night 3 Lane Runner + Shadow defence.

---

## Appendix A — AT focus map

| Test | Primary work package |
|---|---|
| AT-01 | Navigation, night defaults, Retry |
| AT-02 | C1 swipe origin/threshold/cancellation |
| AT-03 | C1/C2 two-finger eyes and freeze |
| AT-04 | C2 three minigames, boundaries, no queue |
| AT-05 | C7 Mother/Father safety and fake/recheck |
| AT-06 | C4 motifs, phone-independent audio, defeat sequence |
| AT-07 | Tutorial/settings persistence and corruption |
| AT-08 | C5 lifecycle pause/resume/preparation |
| AT-09 | Comfort settings |
| AT-10 | NFR measurements and device build |
| AT-11 | Campaign mapping/unlocks/retry |
| AT-12 | Threat schedules, grace, Shadow beam |
| AT-13 | Local save atomicity/migration |
| AT-14 | Results/causes/bests/badges/history |
| AT-15 | Guest API/submission/cache/deletion |
| AT-16 | Practice (Should) |

## Appendix B — Change log template

| Date | Requirement | Old behaviour | New behaviour | Reason | Test/evidence | Commit |
|---|---|---|---|---|---|---|
| | | | | | | |
