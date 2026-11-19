# UI redesign implementation and acceptance

Implementation baseline: `10e28470bcbfb007187c0189fc5a11f5c6ae01d6`. Unity 6000.3.8f1, Android, URP/uGUI/TMP. See [baseline.json](baseline.json) for the original serialized script/event inventory and baseline test counts. The saved-scene baseline image is not a runtime capture; the original runtime pause evidence remains in `artwork/reviews/`.

## Delivered

- A shared charcoal/paper theme, static licensed Bitter and Source Sans 3 fonts with TMP SDF atlases and Liberation Sans fallback, panel slice, icon atlas, editable shared controls, and authored page prefabs.
- All six scenes migrated to a single 1280×720 scaler with match 0.5. Full-bleed art is separate from safe-area controls. Menu typography scales from 100–200%; chapter/result/briefing columns reflow and pages scroll. Target metrics use canvas scale and display density.
- Home resumes the highest unlocked chapter. Chapter cards retain configured titles, game names, objectives, threat portraits, status and personal bests.
- Every run starts frozen in Menu with a briefing. First-time guidance and replayable three-page Help include the same music motifs used in gameplay. Pause Settings and Help return to Pause. Resume restores the original encounter phase after three seconds of preparation; interruptions cancel contacts and restart preparation.
- Contact ownership is recorded at gesture begin. Modal input cannot become a game tap or swipe. Preparation accepts restored eye/flashlight holds while blocking minigame commands. Two fingers cancel single-contact actions.
- An explicit phone surface supplies coordinates for all three games. Phone content is masked within its sorting range, counters stay inside the header, HP depletion anchors left, accepted hits use separate strike/hurt sprites, jumps follow the existing model arc, and lane movement eases locally without changing collision rules.
- Normal/Mother/Father/Shadow PCM motifs are exported from the original prototype definitions. The Night 3 flashlight is persistent during play and provides no advance arrival signal. Father/Shadow presentation reflects revealed encounter phases. Closed eyes occlude gameplay while Pause remains accessible.
- Results retain night, cause, time, objective progress, earned badges and save outcome. Next Night, Replay, Retry Same Night, Choose Night and optional Submit have explicit destinations. The existing eight result prefab GUIDs provide themed variants. Failures retain one two-second sequence.
- Save retry reloads current progress and merges the same run ID. Defeats use the existing RunRecord format, recent history retains its 20-record limit, pending submissions survive that limit, and later recovery preserves newer submission state. Unsaved results show Retry Save and require explicit abandonment before leaving. Future-schema primaries and backups are preserved.
- Records and leaderboard use scrollable rows; ranks, names and times use real columns. Guest identity, cached timestamps, optional submissions, all stored pending retries, request states and explicit remote-deletion confirmation have separate views. API payloads, guest storage and deletion receipts retain their contracts.
- Builders regenerate the shared assets and serialized view references. Scene verification checks scaler count, missing scripts, broken references, duplicate phone-light bindings, phone-mask sorting layers and motif assignments. Original character/artwork files and sprite IDs are retained.

## Reproduce

1. Run `Tools → Way Over Bedtime → Redesign → Build all UI and scenes`.
2. Run `Tools → Way Over Bedtime → Redesign → Verify all scenes`, or `VerifyArtwork.Run()` for original sprite/reference checks too.
3. Run the EditMode and PlayMode suites. PlayMode tests use an isolated temporary save directory. Editor-window focus callbacks are suppressed only by the harness; lifecycle tests explicitly invoke the interruption path. API tests use fake transport; no live guest actions are performed.
4. Enter Play Mode, then execute `UiCaptureSuite.Begin()` in the editor. It writes runtime presentation renders to [captures](captures), uses isolated saves and in-memory display fixtures, and makes no network requests. Wait for `UiCaptureSuite.Status == "Complete"` before stopping Play Mode.
5. Build the six enabled scenes for Android with IL2CPP and ARM64. `BuildAndroid.Build()` retains API 26 and both landscape orientations. For memory-limited verification, use `BuildAndroid.VerifyUiRedesign()` to temporarily limit native conversion/compilation to two jobs.

## Navigation matrix

| From | Action | Destination/state |
|---|---|---|
| Home | Play Night N | Highest unlocked night's briefing |
| Home | Choose Night | Chapter cards |
| Briefing | How to Play | Help; returns to briefing |
| Briefing | Start Night | Three-second preparation, then Playing |
| Gameplay | Pause | Paused with original phase retained |
| Pause | Settings / Help | Returns to Pause |
| Pause | Resume | Preparation, then the retained phase |
| Pause | Retry / End Night | Explicit unfinished-run confirmation |
| Night 1/2 victory | Next Night | Following night's briefing |
| Night 3 victory | Primary action | Choose Night |
| Any victory | Replay | Same night's briefing |
| Any defeat | Retry Same Night | Same night's briefing |
| Results | Choose Night | Home with chapter cards open |
| Saved victory | Submit | Home leaderboard/guest flow for that run; no automatic upload |
| Unsaved result | Leave | Explicit leave-without-saving confirmation |

## Evidence and limits

Captures include Home, chapter selection, settings, records, empty/cached leaderboard, all Help pages, all three briefings and phone games, hidden phone, closed eyes, Pause, all eight result variants, unsaved results and abandonment confirmation. Representative page captures cover 1280×720, 1920×1080, 20:9, 19.5:9 with simulated left/right cutouts, 4:3, and 150%/200% menu text.

These are editor camera renders of runtime views, not device screenshots. Captured top-of-page views deliberately crop scrollable content at the viewport boundary; content and actions remain in the scroll hierarchy. They do not prove keyboard behavior, physical target dimensions, native accessibility, frame timing or real orientation changes.

The model timing discrepancy identified by the approved audit remains unchanged: deterministic model collision windows were not replaced with physical hitboxes. The 60 HP/one-second accepted-hit cooldown, 100 obstacles, 50 rows, scheduling and standard-v4 contracts are preserved.

Automated verification passed: 65 EditMode tests, 27 PlayMode tests, 3 final threat checks and 6 final phone checks. All six scenes and original artwork references passed verification, including a fresh room regeneration. The Android ARM64 IL2CPP APK built successfully; its manifest reports minimum API 26 and target API 36. The countdown follow-up was verified in the refreshed runtime captures. See [validation.json](validation.json) for the build hash and detailed status. Android device gates remain **Blocked: no connected device**: Xiaomi 14T Pro ten-minute profiling, API-26 runtime compatibility, 95% frames ≤16.7 ms, p95 touch response ≤100 ms, cold launch ≤5 s, peak memory ≤400 MB, allocation/overdraw traces, speaker motif recognition and mix balance, grip/cutout checks, TalkBack and native keyboard verification. No hardware performance or accessibility pass is claimed.
