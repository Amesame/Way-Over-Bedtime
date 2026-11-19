# Revision 2 handoff — 2026-11-19

The user resumed work on November 19. The implementation, major-screen runtime validation, visual review, and revised Android build are delivered. Full release acceptance is still open for the explicitly unverified items below. No commit was made.

Read [report.md](report.md), [validation.json](validation.json), and [design.md](design.md) first. They supersede revision 1 and its parent validation.json.

## Current results

- 65/65 EditMode tests passed.
- 30/30 PlayMode tests passed after phone material/HUD changes; job `d787d68c08d840efb67729a90ed1662c`.
- 4/4 final focused result/modal tests passed after keyboard interaction/focus restoration changes; job `bd480f55b34543e58c81dd79238a8f01`.
- 540/540 matrix checks passed: 36 screen/state presentations at 1280x720, 1440x720, 1560x720, 1600x720, 1024x768 and 100/150/200% text.
- Four transient Game View size mismatches and fifteen updated empty-result views were retested successfully. Initial mismatches are retained in report rows; `targeted-results.json` records the reruns.
- 36/36 checks passed at 2400x1080 with simulated 480 DPI / 100% text, including padded 48-dp hit targets.
- 30/30 simulated left/right safe-area checks passed at 1560x720.
- Actual rendered captures were inspected for all 36 matrix presentations, representative wide/tablet/enlarged text views, safe-area examples, all three phone games, hidden phone, closed eyes and preparation countdown.
- All six scenes, original artwork references, phone masks, no missing scripts/references, no duplicate light bindings and unlit phone materials passed verification.

APK: `WayOverBedtime/Builds/Android/WayOverBedtime.apk`, 52,120,722 bytes, IL2CPP, ARM64 only, min API 26 / target API 36.
SHA-256: `4b7da1ecb597e96d64f9b4ec74a560628fdbcd9c752dd9870a1658b84b9b40c5`.

The GUI build was killed by a kernel-reported OOM. The fresh bounded batch build succeeded, exit code 0; log `android-build.log`, kernel evidence `android-editor-oom.log`. Compiler arguments were restored; ProjectSettings has no new diff.

## Latest implementation details

- Fixed screen-specific containers replace universal scrolling pages. Only dedicated data/Help reading regions scroll.
- `UiScreenComposer`, `UiAdaptiveComposer`, `UiContentWidth`, `UiAdaptivePage`, `UiEntryPager`, `UiReadingPages`, `UiSectionTabs` author/own normal and enlarged layouts.
- `UiDialogCover` hides covered menu lettering, blocks pointer and keyboard interaction, reference-counts nested dialogs, and restores focus/state. Use explicit Unity `== null`, not `??`, when adding CanvasGroup: editor fake-null wrappers caused a real bug, now fixed and tested.
- Results retain objective progress. Redundant Nights actions are hidden. Missing result has a centered dedicated empty view.
- Night selection has a persistent selected underline. Registration/loading/errors use readable dialogs; public name/time and deletion disclosures are retained.
- Phone artwork shares GameBg's unlit material. Room lighting previously blew Night 2/3 out to white. Scene verification now catches lit phone artwork.
- Flashlight HUD is a dark, readable chip above the phone at top-right. It remains a persistent Night 3 control, with no advance arrival warning.
- Countdown has a heading, large number, and short hold guidance; no dot separator.
- `UiCaptureSuite` now captures the actual Game View size without pretending RT resizing alone tests responsive layout.

## Remaining / genuine limitations

- ADB reports no devices. Physical touch sizing/grip, native keyboard, TalkBack, actual rotation/cutouts, high-density enlarged text, speaker cues, API-26 runtime, performance and memory gates remain unverified. Do not claim hardware acceptance.
- The final two-second terminal-transition overlay was inspected in source but not separately captured live. Do not mark that visual check passed. Its result variants and terminal/routing tests are verified.
- Unity GUI was reopened after the batch build (PID at launch 102020), but the MCP session did not reconnect. The app is open; its asset refresh did not respond to attempted X11 focus/refresh under KDE Wayland. Temporary `UiConnectionRecovery.cs` and its meta were removed. No persistent KWin script was left. Do not repeat broad UI edits just to recover the connection.

If the user wants the remaining Editor check, reconnect MCP / make the Editor responsive, then preview `DefeatPresentation.Show(cause, night)` on an isolated gameplay scene with Help/briefing hidden. This method only changes presentation and does not need a real defeat or saved progress. Capture all five variants, then restore the scene/store. Device validation requires actual hardware.

## Storage safety

One manual material preview accidentally recorded a local defeat. JSON comparison proved the only change was that debug run; original `progress.json` was restored byte-for-byte from its valid backup. Subsequent previews used isolated stores. `LocalStore.EditorRootOverride` MUST be assigned before loading a gameplay scene: existing LocalStore instances retain their constructor directory. No live guest registration, deletion or public submission occurred.

## MCP fallback used this turn

The tool namespace was absent, but the installed local server worked through FastMCP over HTTP while connected. Helper `/tmp/wob_unity_client.py`; Python `/home/sliderboo/.cache/uv/archive-v0/S7f22Vrxdr8FUtyu/bin/python`; endpoint `http://127.0.0.1:8080/mcp`. Other temporary helpers are under `/tmp/wob_*`. Do not assume that server/session is still active.

Preserve the extensive uncommitted first-iteration and revision-2 changes. No subagents were authorized. The approved plan copy is `/mnt/D/bk/mobiledev/approved-plan.md`; the original attachment path is absent.
