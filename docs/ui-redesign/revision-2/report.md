# WayOverBedtime UI revision 2

The revised UI has passed editor runtime validation and visual review. Android device acceptance remains open. This report supersedes revision 1 and its old validation.json. Build status is recorded in [revision-2 validation](validation.json).

## Screens rebuilt

Home; chapter selection; Pause; restart/end-night confirmations; Audio and Display settings; campaign overview, recent history and achievements; leaderboard rankings, guest registration and submissions; loading/error dialogs; three Help topics with playable music examples; three night briefings; preparation countdown; gameplay HUD/phone counters; three victories and five defeat variants; save failure, future-version save, missing result and discard confirmation.

Essential headers, Back controls and actions stay in fixed regions. Only growing ranking/history/submission lists and long Help instructions scroll. Enlarged chapter entries and briefing instructions paginate.

## Root causes and fixes

| Cause | Correction |
|---|---|
| Every page, including navigation, lived inside one growing ScrollRect | Screen-specific fixed header/body/action regions |
| Flexible controls, unbounded vertical reflow and no height budget | Centered maximum-width composition, compact grids, tabs and pagination |
| Blanket sliced textures stretched across large surfaces | Plain unobtrusive surfaces; existing art keeps its aspect ratio |
| Runtime touch sizing fought authored RectTransforms | Separate hit-region padding and density-aware layout selection |
| Covered pages and HUD controls remained visible | Explicit page ownership and modal input gating |
| Concatenated title/status strings and duplicated headings | Separate night kicker, title, body, values and state labels |
| Registration status belonged to a different tab | Readable loading and response dialogs over the active form |
| Lit phone sprites were overexposed by room lighting | Share the unlit phone material; keep room lighting on the bedroom |
| Large fonts grew without changing composition | Alternate geometry and measured reading pagination, preserving requested font size |

The Canvas uses the existing 1280×720 art coordinate system, a 0.5 width/height match, safe-area controls and a centered 1120-unit maximum frame. [Design specification](design.md).

## Before and after

All linked after images are editor camera renders of actual runtime UI. They are not Android device screenshots.

| Screen | Before (rejected iteration) | After |
|---|---|---|
| Home | [Before](../captures/home-1280x720.png) | [After](../captures/r2-runtime-text100-home-1280x720.png) |
| Pause | [Before](../captures/pause-1280x720.png) | [After](../captures/r2-runtime-text100-pause-1280x720.png) |
| Chapters | [Before](../captures/choose-night-1280x720.png) | [After](../captures/r2-runtime-text100-chapters-1280x720.png) |
| Settings | [Before](../captures/settings-1280x720.png) | [After](../captures/r2-runtime-text100-settings-display-1280x720.png) |
| Records | [Before](../captures/records-1280x720.png) | [After](../captures/r2-runtime-text100-records-returning-1280x720.png) |
| Leaderboard | [Before](../captures/leaderboard-cached-1280x720.png) | [After](../captures/r2-runtime-text100-leaderboard-populated-1280x720.png) |
| Victory | [Before](../captures/result-variant0-1280x720.png) | [After](../captures/r2-runtime-text100-result0-1280x720.png) |
| Jump game lighting | [Before](../captures/r2-before-lighting-night2.png) | [After](../captures/r2-gameplay-night2-1280x720.png) |
| Lane game / flashlight HUD | [Before](../captures/r2-before-lighting-night3.png) | [After](../captures/r2-gameplay-night3-1280x720.png) |
| Countdown | [Before](../captures/preparation-countdown-1280x720.png) | [After](../captures/r2-preparation-countdown-1280x720.png) |
| Help | [Before](../captures/help-page2-1280x720.png) | [After](../captures/r2-runtime-text100-help1-1280x720.png) |

## Validation

- **65/65 EditMode**, **30/30 PlayMode**, and **4/4 final focused modal/result checks** passed.
- **540/540 layout checks** passed: 36 screen/state presentations × five aspect ratios × three text scales.
- **36/36 density checks** passed at 2400×1080, 480 DPI, 100% text, including minimum 48-dp hit regions.
- **30/30 safe-area checks** passed with simulated left/right insets at 1560×720.
- Six scenes, serialized references, original sprite references, phone masks and unlit phone materials passed verification.
- Four transient Game View size mismatches were rerun at the requested dimensions; the initial mismatches remain recorded. The fifteen updated empty-result views were also rerun. See [targeted results](targeted-results.json).

Visual review covered all 36 matrix states, then refined Home subtitle ownership, dialog occlusion, duplicate result actions, empty-state balance, and phone-game lighting. The gameplay captures confirm the three games, hidden phone, closed eyes and preparation countdown. See the overview sheets: [1](gallery-1.jpg), [2](gallery-2.jpg), [3](gallery-3.jpg).

`UiResolutionAudit.BeginAll()` changes the actual Game View dimensions, loads isolated preferences at 100/150/200%, navigates real views and captures them after layout settles. Its in-memory fixtures cover new/returning progress, empty/populated rankings, registered/unregistered guests, loading/error responses, eight outcomes, unsaved/future-version results and discard confirmations. No live guest requests are sent.

`UiLayoutAudit` checks control bounds and padded hit regions, unexpected interaction overlap, text height, actual text-ink overlap and text outside the screen. Covered modal layers and intentional scroll regions are excluded. It supplements visual inspection; it does not judge artwork composition or prove every interaction is reachable.

| Aspect | Actual Game View |
|---|---|
| 16:9 | 1280×720 |
| 18:9 | 1440×720 |
| 19.5:9 | 1560×720 |
| 20:9 | 1600×720 |
| 4:3 | 1024×768 |

The separate density simulation uses 2400×1080 at 480 DPI and 100% text, including a 48-dp target check. It does not replace physical measurement.

## Modified components

- Authoring: `Assets/Editor/UiRedesignBuilder.cs`, `UiScreenComposer.cs`, `UiAdaptiveComposer.cs`; existing scene/artwork builders preserve regenerated references.
- Runtime layout and controls: `Assets/Scripts/UI/UiRoot.cs`, `UiFactory.cs`, `UiContentWidth.cs`, `UiAdaptivePage.cs`, `UiEntryPager.cs`, `UiReadingPages.cs`, `UiSectionTabs.cs`, `UiCampaignEntry.cs`, `UiText.cs`, `UiTouchTarget.cs`, `UiButtonState.cs`, `UiMotion.cs`.
- Flow/presentation: `MetaMenuController.cs`, `GameUiBinder.cs`, `NightBriefingPresenter.cs`, `RunResultPresenter.cs`, `UiDialog.cs`, `UiDialogCover.cs`, `UiPreparationView.cs`, HUD presenters and serialized view components.
- Generated assets: shared prefabs/theme/fonts/icons under `Assets/UI`, Pause/Tutorial/result prefabs under `Assets/Artwork/Prefabs`, and all six scenes under `Assets/Scenes`.
- Development verification: `UiLayoutAudit.cs`, `UiResolutionAudit.cs`, `UiAuditCapture.cs`, `UiCaptureSuite.cs`, `UiSceneVerifier.cs`, `UiResponsiveTests.cs`, updated menu/result tests.

Core-rule/save/API changes already present from the approved first implementation are retained. This revision does not replace Standard rule models, save schema, leaderboard payloads or guest-token storage.

## Remaining limits

No Android device is connected. Physical touch sizing, native keyboard, TalkBack, real cutouts/orientation and grip, speaker cue recognition, API-26 runtime compatibility, frame timing, touch latency, cold launch, memory and overdraw still require hardware acceptance. High-density enlarged text needs explicit device validation; the standard aspect/text matrix alone does not certify it.

The final visual pass did not separately capture the two-second terminal transition overlay; its shared composition was inspected in source. Result screens and terminal/routing behavior passed the checks described above.

Live registration, deletion and public submission were not performed. Existing data/API regression tests and presentation fixtures preserve the contracts without changing a real account.

A new [Android APK](../../../WayOverBedtime/Builds/Android/WayOverBedtime.apk) built successfully with IL2CPP and ARM64. It is 52,120,722 bytes, min SDK 26 / target SDK 36. SHA-256: `4b7da1ecb597e96d64f9b4ec74a560628fdbcd9c752dd9870a1658b84b9b40c5`. The GUI build hit a kernel-reported OOM; a fresh batch build with two native jobs succeeded. Temporary compiler arguments were restored. A successful build does not satisfy the hardware gates above.

The Editor was reopened after the batch build, but its MCP session did not reconnect. Temporary connection-recovery sources were removed. No source commit or external publication was made.

## Data preservation during verification

One manual material preview accidentally saved a local defeat. JSON comparison proved that debug record was the only change; the original progress was restored byte-for-byte from the valid backup. Subsequent previews and automated suites used isolated storage. Set `LocalStore.EditorRootOverride` **before loading a gameplay scene**: store instances retain the directory chosen at construction.
