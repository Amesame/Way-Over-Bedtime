# Way Over Bedtime — Development plan

**Updated:** 29 November 2026
**Baseline:** report revision 1.2 / rules `standard-v4` (night access revised; per-night rules unchanged)
**Current branch:** `main`, including the Hoang implementation merged on 11 November 2026.
**Unity:** `6000.3.8f1` (Unity 6.3 LTS), URP 2D, Input System 1.18
**Status:** Three night scenes/minigames, Father/Shadow encounters, illustrated Under the Covers UI, local storage, guest leaderboard/service and Android Keystore are implemented. The rebuilt Android APK includes independent night selection, audio Mix levels and the Android Must fixes below. Physical-device acceptance remains pending.

This plan is the implementation checklist. The [gameplay specification](mobile_game_spec.md) records the approved free-night selection policy and the unchanged per-night rules. Assignment 1 remains a separate academic deliverable.

## Current priorities

| Order | Work | Completion evidence |
|---|---|---|
| 1 | Complete: regression checks for independent night access, completion, encounter cues and active-only cooldown. | Fresh offline 3 → 2 → 1; independent completion; complete Father motif; frozen cooldown. |
| 2 | Complete: verify pending capacity, guest ownership, retry delays, secure identity failures and per-night cache migration. | Automated state and transport fixtures; no accidental cross-guest upload. |
| 3 | Complete: build the Android APK from the verified source. | Signature, ZIP integrity, 16 KiB ZIP alignment, ARM64 and API levels verified. |
| 4 | Install on a phone and perform touch, interruption, audio and performance acceptance. | Physical-device measurements. No device is attached during this implementation session. |

## Implementation — 29 November 2026

Independent nights are implemented. Home Play opens the chooser. Completion, best times and campaign completion are separate from availability. Legacy unlock fields remain readable but do not gate play.

The four-second approach is music-only. The door opens at inspection, and Father's motif continues through false departure and recheck. Fight Panda cooldown advances only during eligible visible-phone play. Shadow hold time is bounded by the remaining defence window.

Online work adds pending ownership, a 20-item active queue limit with explicit removal, Retry-After handling, per-night board caches and guest replacement after 401. Android credential persistence fails closed if Keystore cannot encrypt. Existing saves and the old single-board cache stay readable. Practice, iOS and the unused reduced-flash setting remain outside this Android Must pass.

Verification on 29 November:

- A [Unity MCP route check](ui-redesign/under-the-covers/quality/evidence/android-2026-11-29/night-selection-smoke.json) opened Night 3 → 2 → 1 through the production button callbacks on an isolated empty profile. All transitions reached the correct scene while completion remained empty. This verifies wiring separately from the pointer-input suites.

- [74/74 EditMode tests](ui-redesign/under-the-covers/quality/evidence/android-2026-11-29/editmode.xml) and [52/52 PlayMode tests](ui-redesign/under-the-covers/quality/evidence/android-2026-11-29/playmode.xml) passed with no skipped tests.
- The final [26/26 focused checks](ui-redesign/under-the-covers/quality/evidence/android-2026-11-29/ui-final.xml) passed after UI readiness and deletion-receipt persistence adjustments. These include the new deletion-storage failure case. The full 52-case run predates that additional case.
- UI pointer fixtures wait for stable layout, confirm the first raycast target and send real input events. PlayMode ran in the graphical Editor without batch mode. The earlier nine batch-mode UI failures remain historical evidence, not the current graphical result.
- The Android build succeeded. Actual APK size is 60,003,220 bytes. SHA-256 is `4a78013cdfed1863517d2c99549715abd791a6eb2e4c29ec1d6003830f487a6e`. [Package verification](ui-redesign/under-the-covers/quality/evidence/android-2026-11-29/package-verification.txt) confirms six scenes, ARM64, minimum API 26, target API 36, signature validity and ZIP alignment. Its signing certificate matches the previous local APK.
- ADB lists no attached devices. Touch, audio-focus, installation, Keystore operation and performance acceptance on physical Android hardware remain open.

Historical results from 26 November are retained separately.

## Current progress — 26 November 2026

- [x] Report revised through [Aldine MCP](https://aldine.sliderboo.io.vn/p/qeffo354eb), preserving the HCMUT template and distinguishing approved requirements from shipped behavior.
- [x] Three minigames, Father recheck and Shadow defence are in Unity; accepted Editor evidence includes full objectives and distinct defeat flows.
- [x] Illustrated UI, chapter briefings, Help, Pause, Settings, Records and online states are implemented. Review covers simulated viewport/inset and text-scale cases; it does not establish physical-device acceptance.
- [x] Local persistence/recovery, guest submission/cache/deletion, live FastAPI/PostgreSQL service and Android Keystore are implemented. Read-only API/database health check returned OK on 26 November.
- [x] Current source adds persistent Phone/Mother/Father/Shadow levels, previews and Help/gameplay consistency. Existing focused evidence records 10/10 Mix tests on 21 November.
- [x] Current source recheck: 65/65 EditMode passes on 26 November. PlayMode passed 40/49 with nine UI pointer-hit assertion failures at 640×480. The same nine failures reproduced with Xvfb graphics enabled; cause unresolved. Code was left unchanged during this report task.
- [x] Delivered APK: 60,730,338 bytes, SHA-256 `5cff6c5a20b05e83d37b94ea1de2564e0d7196c27ed8cdeea141859ec4f11f32`. It predates current Mix work; no APK was rebuilt for this report edit.
- [ ] Implement independent night access; Unity and the historical browser walkthrough still gate by prior wins.
- [ ] Rebuild the APK; complete handset acceptance, performance measurements and participant sessions. iOS Keychain remains open.

[Accepted illustrated UI evidence](ui-redesign/under-the-covers/quality/evidence/final/review/README.md) · [Delivery and artifact identity](ui-redesign/under-the-covers/delivery/README.md)

## Artwork status

- [x] Batches 1–4 cover the room, all enemy states, standalone Rabbit/Panda poses, tracks, obstacles, eyelids, gestures, icons and result layouts.
- [x] Batch 5 adds the blanket, curtain, stool/jumper/slippers, phone-light spill and four B poses.
- [x] Unity import and package verification cover 61 sprites, 11 prefabs and four loop clips. The four A/B pairs have matching imported bounds and pivots; seven legacy scene references resolve.
- [x] Source files, prompts, hashes and review pages are centralized under artwork; one import package is under dist.
- [x] Place the room layers, bind the light and UI Button events, and assign the parent idle clip in gameplay.
- [ ] Review the running game on a device and record concrete visual defects before requesting more artwork.

The static collection is sufficient for the planned three-night implementation. Further image generation is optional and should address a visible issue from the integrated game. Possible small follow-ups are Rabbit wind-up/recovery, a Panda landing pose or one in-between frame where an A/B loop visibly pops. Use editable UI or shader/particle settings for simple indicators and effects. [Artwork inventory and previews](../artwork/README.md)

## Progress log — 2026-11-11

- [x] Merged the Hoang implementation into main and preserved the retired Jump King tip with an archive tag.
- [x] Consolidated development and artwork documentation, removed obsolete batch archives and reference copies, and updated moved links.
- [x] Completed Batch 5 and verified the Unity bundle with 61 sprites, 11 prefabs, four A/B clips and seven legacy scene sprite references.
- [x] Verified the offline artwork previews, independent slow/fast A/B playback and 38 browser screen-model assertions.
- [x] Rebuilt the current Assignment 1 report after the path cleanup. Its visual synchronization with the selected artwork remains in the current priorities.

Implementation progress (11 November):

- [x] Composed the Night 1 room in `GameScene` from the installed base, curtain, props, blanket and light layers; assigned MotherIdle to the parent Idle state.
- [x] Phone light is gated by the visible/lit phone; room, phone, pause and tutorial captures are under `artwork/reviews/night1-unity-*.png`.
- [x] Instanced and bound the Pause, Tutorial and result artwork prefabs; added the HUD pause action.
- [x] Jumping Panda and Lane Runner rule models with EditMode tests.
- [x] standard-v4 threat scheduler, Mother/Father encounter phases and grace; Shadow hold scaffolding.
- [x] Atomic local save store with backup/future-schema handling, victory progress save and focus/background pause.
- [x] Night2Scene and Night3Scene built from the composed scene; Jumping Panda and Lane Runner hosts/views are wired and Shadow has a flashlight button/HUD.
- [x] PlayMode tap tests route Night 1 taps into Fight Panda, Night 2 into Jumping Panda and Night 3 into lane changes; hidden-phone/eyes/cooldown and host-freeze cases pass.
- [x] PlayMode Father fake-departure/recheck and Shadow flashlight-beam tests pass; the expanded client/UI suite reaches 20 PlayMode tests.
- [x] Fixed `HandleTap` screen-to-world depth so taps are tested against the phone plane instead of the camera near plane.
- [x] Title Settings and Records overlays load and save music/effects preferences through LocalStore; Choose Night lists Cleared/Available/Locked and loads the selected scene; required-sound notice added.
- [x] Settings also opens from gameplay, freezes the run/audio and resumes it on Back; a PlayMode test covers pause/resume.
- [x] Night 3 lane-edge taps are rejected in PlayMode without leaving the current lane.
- [x] Deployed the FastAPI + PostgreSQL guest/run/leaderboard/deletion service at `https://wayoverbedtime-api.sliderboo.io.vn` behind Caddy HTTPS; public smoke tests cover valid/invalid submissions, idempotency, best-per-guest boards, deletion and receipt retry.
- [x] Added the Unity `LeaderboardClient`, runtime title panel (guest/nickname, Night board, submit last victory, cached offline board, delete confirmation/retry), stable runId and victory payload with enemy counters; live register/submit/board/delete test passed in Unity.
- [x] Added 5 client unit/PlayMode tests, panel coverage, a LocalStore round-trip for last victory/pending submissions/board cache and a guest-session storage test; 55 EditMode and 20 PlayMode tests pass.
- [x] Added an Android Keystore AES/GCM AAR for the guest token; the editor/desktop path remains app-private preferences and iOS Keychain is still a gap.
- [ ] Device playthrough checks for Nights 2/3 remain; the Unity guest submission UI is implemented and live-tested against the deployed API.
- [x] Integrated Android APK rebuilt with Night 2/3, Choose Night, settings, the leaderboard client/UI and Android Keystore: 48 MB, package `com.smaicao.wayoverbedtime`, minSdk 26, ARM64/IL2CPP, SHA-256 `feb1faef18c62e880b03e798b333bdd4ba0f327db15232cada812e35d739f8ac`. Device install remains pending because no adb device is attached.

## Progress log — 2026-11-10

- [x] C1 `MobileGestureManager`, C3 `NightController`, C7 `ThreatDirector` extracted from `GameManagerScript`; scene rewired.
- [x] Enemy soundtrack and phone audio use separate `AudioSource`s.
- [x] Core asmdef + EditMode tests: 20/20 passed.
- [x] PlayMode scene/audio tests: 2/2 passed.
- [x] Bundle ID `com.smaicao.wayoverbedtime`, minSdk 26, landscape-only, ARM64/IL2CPP build script.
- [x] Android Build Support installed through Unity Hub.
- [x] Baseline APK: IL2CPP/ARM64 build succeeded (`Builds/Android/WayOverBedtime.apk`, 41 MB). Device install/run pending (no adb device).

---

## 0. Current implementation

The current snapshot is recorded above. Earlier November 10–11 progress entries preserve their original test counts and APK hashes; those artifacts are historical.

| Area | Current source / limitation |
|---|---|
| Scenes and gameplay | TitleScene, GameScene, Night2Scene, Night3Scene, DeathScene, WinScene; all three minigames, threat scheduler and Father/Shadow handlers |
| UI | Under the Covers illustrated navigation, briefings, Help, Pause, Settings, Records, Rankings and outcomes; older pixel mockups are historical |
| Audio | Separate phone/threat sources; four persistent Mix levels and slider previews in current source |
| Data and API | Atomic local store/recovery, results, guest UI/client and deployed service; Android Keystore implemented, iOS Keychain pending |
| Night access | All three nights are playable immediately; completion is tracked separately. |
| Verification | Dated test XML and review captures linked above; physical-device and participant acceptance remain separate work |
| Artwork | 61 original collection sprites, four A/B clips and 11 UI prefabs, plus later production UI; no additional generation needed before device review |

The root README links to build instructions, selected artwork and Assignment 1 source. [Project index](../README.md)

---

## 1. Definition of done

Assignment 2 is done when all of the following are true:

- [ ] All **Must** requirements from report v1.2 are implemented: FR-01–FR-08, FR-10–FR-14.
- [ ] **Should** items FR-09 (comfort) and FR-15 (Practice) are implemented if time allows; otherwise recorded as a documented gap without weakening Must.
- [ ] AT-01–AT-16 applicable subcases pass on the reference device and staging backend, with Pass/Fail/Blocked evidence.
- [ ] A clean checkout builds a signed Android APK from `README.md` (gate: no build = 40/100 cap).
- [ ] iOS configuration is retained but reported as unverified without macOS/Xcode/device.
- [ ] Local save is atomic and survives corruption/process death; no unfinished night is persisted.
- [ ] Guest leaderboard works with HTTPS, idempotent submit, offline queue/cache and deletion; no secrets in repo/logs.
- [ ] Performance targets measured: ≥95% frames ≤16.7 ms, touch p95 ≤100 ms, cold launch ≤5 s, peak encounter memory ≤400 MB on the reference device.
- [ ] Accessibility: 48-dp targets, 4.5:1 text contrast, 200% text scaling where specified, reduced flash/vibration, required-sound limitation disclosed.
- [ ] Asset licences/provenance and AI-assistance declaration are recorded.
- [ ] `CHANGELOG.md` records every deviation from report v1.2 with rationale, test and commit.
- [ ] 6–8 minute demo rehearsed; each member can explain their own code and tests.

---

## 2. Target architecture

### 2.1 Components C1–C8

| ID | Target file(s) | Responsibility | Current source |
|---|---|---|---|
| C1 | `Assets/Scripts/Input/MobileGestureManager.cs` | Contacts, origin region, 48-dp swipe/tap classification, cancellation, one command per gesture; owns flashlight contact | `MobileGestureManager` |
| C2 | `Assets/Scripts/Game/PlayerController.cs`, `Assets/Scripts/Game/Minigames/*.cs` | Phone/eyes state, selected minigame, objectives, cooldown, freeze/resume | `PlayerScript`, `NightController` |
| C3 | `Assets/Scripts/Game/NightController.cs` | Run phase, active elapsed, one final result, run UUID, ordering guard | `NightController` |
| C4 | `Assets/Scripts/Presentation/AudioDirector.cs`, `HUDPresenter.cs` | Enemy soundtrack independent of phone audio; view/feedback; optional haptics | `AudioManagerScript`, visual scripts |
| C5 | `Assets/Scripts/UI/ScreenRouter.cs`, `Assets/Scripts/UI/LifecycleGuard.cs` | S1–S9, pause/preparation, safe areas, OS events | `ButtonScript`, `NightController` |
| C6 | `Assets/Scripts/Data/LocalStore.cs`, `SaveModels.cs` | Preferences/progress/results/queue, atomic write, backup, schema migration | `LocalStore` and data models |
| C7 | `Assets/Scripts/Game/Threat/ThreatDirector.cs`, `ThreatClock.cs`, `EncounterRunner.cs` | Mother/Father/Shadow clocks, safety, fake departure/recheck, beam, grace | `ParentScript`, `NightController` |
| C8 | `Assets/Scripts/Data/LeaderboardClient.cs` | Guest registration, submit status, board cache, deletion | `LeaderboardClient`, `UnityApiTransport` |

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

> Extend the extracted input, night and threat components in small steps, keeping GameScene playable between changes.

### 2.3 Configuration assets

Use ScriptableObjects instead of hard-coded values:

- `GameRules`: rulesVersion/profileId `standard-v4`, night mapping, grace 4 s, result order.
- `NightDefinition`: night id, minigame id, objective (60/100/50), course id (`lane-v1` for Night 3); no completion prerequisite for access.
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

- [x] BuildAndroid configures `com.smaicao.wayoverbedtime`, minSdk **26**, highest installed target SDK, ARM64/IL2CPP and landscape (K/H).
- [ ] Verify safe areas and record the SDK used by the integrated device build (K/H).
- [x] Baseline Android APK build recorded on 10 November with Unity 6000.3.8f1 (H).
- [x] Build the integrated revision and record APK SHA-256; install on the reference device is pending because no adb device is attached (H).
- [x] Core/Game and EditMode/PlayMode assembly definitions are present; baseline test discovery and results were recorded on 10 November (K).
- [ ] Asset licence/provenance audit; remove or replace unknown assets; add `CREDITS.md` (H).
- [x] Unity README contains build and test commands (All).
- [ ] Verify the integrated build from a clean checkout (All).

**Exit:** installable baseline APK + tests run + licence list.

> The week-by-week checklist below is the original implementation breakdown. Completed-system entries and earlier acceptance gaps should be read alongside the dated current snapshot above; they are not a fresh acceptance result.

### Week 1 — core logic + Night 1 vertical slice

- [ ] Implement `RunStateMachine` (Menu → Playing → MusicLeadIn → Inspection/FakeDeparture/Recheck/Defence → Paused/Preparation → Victory/Defeat) (K).
- [x] RunClock accumulates elapsed time when the owning phase marks it as counting; core tests cover its basic rules (K).
- [ ] Verify elapsed-time accounting across all future threat and lifecycle phases (K).
- [x] ResultResolver and its priority tests are present; NightController owns the terminal result (K).
- [x] GestureClassifier includes dp conversion, 48-dp threshold, origin and tap/swipe classification with core tests (K).
- [ ] Complete device checks for contact cancellation and lifecycle input reset (K).
- [x] Night 1 is split into the input, player, night and threat components (K).
- [x] Enemy and phone audio use separate AudioSources (H).
- [x] EditMode tests cover gesture classification, result order and clock elapsed; the 10 November baseline records 20 passes (K).
- [x] Add PlayMode tests for phone hide/eyes close freeze and cooldown boundary (K).

**Exit:** Night 1 matches FR-01–FR-06 except full Father/Shadow; AT-01/02/03/04 subset passes.

### Week 2 — Night 2 + input completion

- [x] Implement `JumpingPanda`: auto-run, obstacle every 2 s (first at 2 s), jump 0.8 s, grounded-only, no queue, hitbox collision, 100 points. Rule model, EditMode tests, scene host and PlayMode tap/freeze tests are present (K).
- [x] Implement `LaneRunner` model: 3 lanes, centre start, row every 3 s, blocked lane L/C/R cycle, 50 points, edge taps ignored. Rule model, EditMode tests, scene host and PlayMode tap/freeze tests are present (K).
- [ ] Complete C1: lane buttons/flashlight consume contacts; two-finger cancel; no swipe-to-tap (K).
- [x] Wire the Tutorial prefab and Night 1 HUD pause; the result prefabs are instanced and bound. The runtime Choose Night panel lists Cleared/Available/Locked and loads the selected scene (H).
- [x] Add PlayMode host-freeze and lane-edge rejection tests; jump timing and collision/scoring remain covered by EditMode rule tests, with full PlayMode playthrough pending (K).
- [ ] Profile both minigames on the reference device; remove per-frame allocations (H/All).

**Exit:** all three minigames playable in dev; AT-04 passes; no input conflict.

### Week 3 — threats, audio and one result

- [x] Implement `ThreatDirector` with independent Mother/Father/Shadow approach lists and `standard-v4` values (K).
- [x] Implement earliest-due/tie order, other-clock freeze, only-resolved-index advance, 4 s post-encounter grace, no overlap (K).
- [x] Implement Mother 4 s lead-in + 5 s inspection; Father 4 s + 5 s + 1 s fake departure + immediate 3 s recheck. Shadow defence and the flashlight hold control are implemented; PlayMode phase/beam tests pass, device verification remains (K).
- [x] Enforce per-frame safety for Mother and Father; one unsafe frame gives one immediate defeat. Shadow beam reset/deadline is implemented; end-to-end verification remains (K).
- [ ] Implement enemy motifs and phone-independent audio; normal music only after whole encounter; one scream and 2 s defeat transition (H).
- [x] Add PlayMode tests for Father fake departure/recheck and Shadow beam survival; phase/result precedence remain covered by scheduler and result unit tests (K).

**Exit:** AT-05/06/11/12 subset passes; Father motif continues through recheck.

### Week 4 — campaign, save, UI and online

- [x] Implement `LocalStore`: preferences and progress JSON, `.tmp` + `.bak`, atomic replace, schema version, future-schema preservation (Đ).
- [x] Implement progress storage: unlocks, best times per night/version, badges and latest 20 results; victory saves them atomically; the Records overlay renders them (Đ). Pending submission queue remains.
- [x] Implement a Settings overlay on the title and pause screens with persisted music/effects volumes, immediate audio application, gameplay pause/resume and the required-sound notice; haptics and reduced flash/vibration remain (H).
- [x] Implement the local Records overlay; Leaderboard, guest setup and Pending/Sent/Rejected/delete states remain (H/Đ).
- [x] Implement `LifecycleGuard`: background/lock/focus loss pauses the run, audio and board; returning requires the Resume action. The 3 s preparation and cue-position restore remain (H).
- [x] Implement FastAPI + PostgreSQL service: guests, runs, leaderboards, delete; Docker Compose; HTTPS staging is live at `wayoverbedtime-api.sliderboo.io.vn` with a passed smoke test (Đ).
- [x] Implement the Unity `LeaderboardClient`/`UnityApiTransport` (5 s timeout), the title Leaderboard panel (guest setup, board, submit, delete, cached board) and the stable runId/pending/cache fields and Android Keystore token storage; iOS Keychain remains a gap (Đ).
- [x] Add EditMode tests for save atomicity/corruption and records formatting, plus PlayMode lifecycle/menu/input tests (Đ/K). API validation tests remain.

**Exit:** AT-07/08/13/14/15 subset passes; offline play + online submission demo.

### Week 5 — faults, security, accessibility and performance

- [ ] Fault injection: corrupt primary/both files, write failure, timeout, 401/422/429/5xx, duplicate submit, changed payload 409, process death, lost deletion response (Đ/K).
- [x] Add Android Keystore AES/GCM storage for the guest token; no tokens/nicknames in logs. The iOS Keychain remains a documented gap (Đ/H).
- [ ] Accessibility pass: 48-dp targets, 4.5:1 contrast, 200% text where specified, safe areas, cutouts, reduced effects (H).
- [ ] Performance pass: frame pacing, touch latency, cold launch, memory, thermal state; record raw captures (H/All).
- [ ] Android release build with keystore; clean-checkout install; record APK SHA-256 (H).

**Exit:** AT-09/10/15 complete; performance report; release APK.

### Week 6 — full acceptance, fixes and demo

- [ ] Run AT-01–AT-16 Must suite on the reference device + staging backend; log Pass/Fail/Blocked (All).
- [ ] Fix failures; freeze scope; no new features after the freeze.
- [ ] Write `CHANGELOG.md` against v1.2; contribution record; limitations; iOS gap (All).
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
- `progress.json`: schemaVersion 1, completed nights, legacy unlocked-night field (read compatibility only; no access gate), best times per night/version, badge IDs, latest 20 results, pending submissions.
- Each file uses a primary, temporary and last-valid backup; validate temp before atomic replace.
- Result + completion + badge + pending changes commit together; failed write keeps old file and reports session-only/unsaved values with Retry.
- Corrupt primary → backup + notice; both corrupt → defaults + notice; unknown future schema preserved and session uses defaults.
- No unfinished night is persisted; process death returns to Menu.

### 6.2 Backend (FastAPI + PostgreSQL)

**Deployment (11 November 2026):** live at `https://wayoverbedtime-api.sliderboo.io.vn` behind the existing Caddy instance. PostgreSQL is a private Compose service with a persistent volume and no published port; the API container joins `caddy_default`. `.env` secrets stay on the VPS. The public smoke script in `api/smoke_test.py` passed registration, Night 1/2/3 submissions, idempotent retry, 409 conflicts, validation errors, best-per-guest boards, deletion and the receipt retry.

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

## 10. Next implementation tasks

1. [x] Compose the Night 1 room and phone using the installed layers, bind the light to phone power/visibility, and assign MotherIdle.
2. [x] Connect Tutorial, Pause and result-prefab Button events to the existing controllers.
3. [ ] Capture the integrated visual style and synchronize the A1 walkthrough, Figma, report and slides.
4. [ ] Build/install on the reference phone and record gesture, layout and audio checks.
5. [x] Add GameRules, NightDefinition and ThreatProfile assets for standard-v4.
6. [x] Implement Jumping Panda and Lane Runner rule models with scoring/collision tests; Night 2/3 scenes and hosts are wired; PlayMode tap routing passes, device playthrough pending.
7. [x] Complete Father recheck and Shadow defence logic plus the flashlight control; PlayMode state/beam tests pass; flashlight input is wired, device verification pending.
8. [x] Add campaign persistence and lifecycle recovery, Settings/Records overlays and the Choose Night panel; guest submission remains.
9. [x] Deploy the guest leaderboard FastAPI/PostgreSQL backend with HTTPS, PostgreSQL persistence and end-to-end smoke coverage.
10. [ ] Add the Unity guest leaderboard client/UI, offline cache, explicit submit and deletion retry.

Asset generation follow-ups come from the device review. The existing eight result layouts, enemy variants, tracks, gestures and UI art are ready to reuse.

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
| AT-11 | Campaign mapping/free selection/completion/retry |
| AT-12 | Threat schedules, grace, Shadow beam |
| AT-13 | Local save atomicity/migration |
| AT-14 | Results/causes/bests/badges/history |
| AT-15 | Guest API/submission/cache/deletion |
| AT-16 | Practice (Should) |

## Appendix B — Change log template

| Date | Requirement | Old behaviour | New behaviour | Reason | Test/evidence | Commit |
|---|---|---|---|---|---|---|
| | | | | | | |
