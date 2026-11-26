# Landscape verification

The [before-and-after comparison](android-editor-comparison.jpg) pairs five original Android frames with five native Unity Game View frames. Both columns show 1280×576 at 100% text. The Android originals use normal motion. The right column uses a simulated 240 DPI and a 65-pixel left inset. Compare composition and visible controls across columns. The different health, elapsed time and result counts come from different runs. The handset’s reported density, rendering resolution and physical safe area remain unknown.

## What changed for the player

| Player task | Evidence |
| --- | --- |
| Choose a playable night and understand the locks | The three cards show the phone, door and light. The first offers Play, and the later two name their prerequisites. At 200% the single card retains its illustration and description. [Three cards](phone/night-selection-1280x576-inset240-100.jpg) · [Large-text card](phone/night-selection-1280x576-full320-200.jpg) |
| Learn a night and return to Start | The objective and listening instructions share an illustrated spread when they fit. Briefing Help owns the front layer while open. Back returns to the briefing, which accepts the next action. [Night 2 briefing](aspect-reference/Night2Scene-briefing-1280x576-full320-100.jpg) · [Touch route](input/touch.tsv) |
| Learn the gestures and listen again | In the parent lesson, Mother and Father play beside the rule. Back and Next stay in the footer. The finger demonstration and replay controls occupy the teaching region. The last Shadow warning remains available through a swipe at larger type. [Parent lesson](phone/help-threats-1280x576-inset240-100.jpg) · [Last Shadow line](input/576-320-0-large-quiet.jpg) |
| Read the phone while playing | Fight, Jump and Lane show different counters on the bezel. The raised-phone fixture now waits until the authored pose, power and visible surface agree. [Fight](aspect-reference/GameScene-phone-hud-1280x720-full-100.jpg) · [Jump](aspect-reference/Night2Scene-phone-hud-1280x720-full-100.jpg) · [Lane](aspect-reference/Night3Scene-phone-hud-1280x720-full-100.jpg) |
| Understand failure or progression | Mother, Father and Shadow have different room-scale portraits. Obstacle defeat shows the relevant game. Dawn keeps the window and figures visible, with progression and the next action on the left. [Father](outcomes/defeat-2-Father-1280x576-inset240-100.jpg) · [Lane obstacle](outcomes/defeat-3-Obstacle-1280x576-inset240-100.jpg) · [Dawn](outcomes/win-1-None-1280x576-inset240-100.jpg) |
| Check past runs and online states | Chapter rows group progress with its best time. Rankings have column headings. Registration explains what becomes public. A pending submission has its own Retry. [Campaign](phone/campaign-populated-1280x576-inset240-100.jpg) · [Rankings](rankings/rankings-populated-1280x576-inset240-100.jpg) · [Submissions](phone/submissions-populated-1280x576-inset240-100.jpg) |

## Revision twelve evidence

The 1,620 [broad cases](layout/landscape-12.tsv) cover 54 states in ten viewport/inset configurations at 100%, 150% and 200% text. The 324 [phone cases](layout/phone-12.tsv) use the same states and scales in both reported-size reproductions. The 27 [keyboard cases](keyboard/keyboard.tsv) simulate the available form area. Each table has unique keys and empty finding columns. Visual review still found the two enlarged-type issues recorded under Q43–Q44. [Issue inventory](../../../backlog.md)

The [touch trace](input/touch.tsv) records 208 passing observations and four grip measurements. The route queues Input System contacts in successive frames and checks the receiving control, visible destination and follow-up action. The [geometry trace](input/geometry.tsv) records actual pixels, safe rectangles, logical dimensions and scale for sampled states. Directly staged save, keyboard and terminal fixtures provide separate coverage of costly states.

The [package report](package/package-12.txt) identifies the signed revision-twelve Android artifact. The [source parity report](package/source-parity-12.txt) covers all 1,375 production inputs and lists each isolated test addition. The package is a pre-existing build. Q43–Q44 were raised after it was built.

## Final working source and evidence lineage

The 1,375 production files have inventory digest `a71fad7d1ee7b54df7b518ab242a9b67c6a40d3a0209887eac76b3150c95f1a7`. Regenerating the final encounter and result authoring in isolation reproduced all production hashes. The four transferred assets were GameScene, Night2Scene, Night3Scene and ResultShell. The review checkout also contains fourteen editor-only fixture files. The change table compares the exact working bytes with Git base `89a306b`, including pre-existing edits and any checkout line-ending differences. [Inputs](authoring/accepted-final.sha256) · [Transferred assets](authoring/accepted-authored.sha256) · [Working tree relative to Git](authoring/working-delta.tsv)

| Accepted evidence | Applicability |
| --- | --- |
| [Broad cases with source revision](layout/latest-all-18.tsv) and [phone cases with source revision](layout/latest-phone-18.tsv) | Each key appears once. Of 1,620 broad keys, 1,110 use the revision-twelve sweep, 30 use the populated ranking from sixteen, 330 use settled outcomes from seventeen and 150 use terminal captions from eighteen. The corresponding counts for the 324 phone keys are 222, 6, 66 and 30. All finding columns are empty. |
| [Production path differences](authoring/applicability.txt) | Since twelve the ranking renderer changed its rank column and timestamp order. The Pause and confirmation prefabs gained an empty short-layout array. The remaining differences concern terminal and result authoring and their serialized outputs. The keyboard field, gesture mapping, minigames, threat clocks, save code, input module and network transport retain their tested production inputs. |
| [Five campaign scenarios](tests/encounters-13.xml) and [run outcomes](input/campaign-13.txt) | At normal encounter speed, Night 1 recorded 60 hits, Night 2 recorded 100 obstacles and Night 3 recorded 50 rows. Father’s recheck and failed Shadow defence reached their distinct results. These runs precede the final caption/ledger changes. |
| [Phone controls](input/phone-17-touch.tsv) and [enlarged tablet controls](input/tablet-17-touch.tsv) | 211 passing phone-route assertions, four slider-grip measurements and 20 passing tablet-route assertions. Scene eighteen changes only the terminal caption compared to this interaction revision. |
| [Normal motion](motion-normal-18/) and [reduced motion](motion-reduced-18/) | Forty native frames per setting, including Home, page and curtain transitions, pauses, confirmations, all five terminal states, defeat and dawn. Settings opens its stored tab in each run. |
| [Final Edit Mode](tests/final-EditMode-18.xml) and [Play Mode](tests/final-PlayMode-18.xml) | All 65 Edit Mode and 47 Play Mode production tests passed on the final authored source. |
| [Two successive critiques](critique.md) | The first addresses visible composition at player size. The second addresses task continuity, input, temporal states and the distinction between simulated and physical acceptance. |

## Delivery APK

The staged APK and delivered file matched byte for byte at 60,730,338 bytes, SHA-256 `5cff6c5a20b05e83d37b94ea1de2564e0d7196c27ed8cdeea141859ec4f11f32`. The SDK verified the v2 signature, ZIP integrity, alignment, landscape launch activity, Android API 26–36 manifest settings, all six named scenes, both fonts, UI resources and ARM64 Unity/IL2CPP libraries. The working, imported and post-build inventories match the accepted source. [Package report](package/package-final.txt) · [Source comparison](package/parity-final.txt) · [Live worker affinity](package/cpu-final.tsv)

## Physical acceptance

The original device photographs establish the earlier behavior. ADB listed zero devices during this review. Revised handset input, audio recognition, native IME, accessibility services, performance and upgrade behavior require an APK run on hardware. Use a copy of representative progress for upgrade testing.

- Capture Home → first Help → briefing → Start, and chapters → briefing Help → Back → Start in both landscape grips. Record the APK hash, Unity-reported screen, safe area, Canvas scale, DPI, text scale and motion setting alongside the frame. Repeat the music controls and Night 3 flashlight with real fingers.
- Check nickname editing with the native IME, dismissal and reopening, system Back, TalkBack focus/order/activation, lock/unlock, interruption during Father’s recheck, audio focus, speaker/headphone recognition and Resume.
- Carry out five cold launches, 30 gestures and 20 game actions. The project targets an interactive Home within 5 seconds and p95 touch response within 100 ms. In three ten-minute encounter trials after warm-up, collect frame and memory traces with thermal state. Targets are at least 95% of frames within 16.7 ms, no non-transition frame over 100 ms and peak encounter memory at or below 400 MB. [Assignment measurement protocol](../../../../../../assignment-1/sections/03-quality.tex)


## Current source recheck — 26 November 2026

Source checkpoint: [`dd98ce4c`](https://github.com/Amesame/BTL-Mobile/commit/dd98ce4c6bf354a7592fee853bc464494584c410), including persistent Phone/Mother/Father/Shadow Mix controls and the two added SoundMix tests. No gameplay, test, prefab, scene or audio content was changed during this report-update task; source/asset hashes were compared before and after verification.

| Run | Result | Evidence |
|---|---|---|
| Unity 6000.3.8f1 EditMode, batch, no graphics | 65 passed / 65 | [XML](tests/current-20261126-EditMode.xml) |
| PlayMode, batch, no graphics | 40 passed / 49; 9 failed | [XML](tests/current-20261126-PlayMode-nullgraphics.xml) |
| PlayMode, batch, Xvfb 1920×1080×24, llvmpipe graphics enabled | 40 passed / 49; the same 9 failed | [XML](tests/current-20261126-PlayMode-xvfb.xml) |

The nine failures are UI raycast assertions in GuidancePointerTests (3), LedgerJourneyTests (2), SoundMixTests (1) and UiResponsiveTests (3). They report empty pointer-hit lists while Unity reports a 640×480 Game View. Enabling graphics alone did not resolve them. Their cause remains unresolved; these runs do not establish a full current PlayMode pass. The historical accepted results above remain tied to their earlier revisions. Gameplay or harness fixes were deferred because the user requested a report update without code implementation.

The report now approves independent access to all three nights, but the existing selector still applies `unlockedNight`. No new APK was built and no physical-device acceptance or participant study was performed. The API/database read-only health endpoint returned OK on 26 November; the earlier write smoke suite was not rerun.
