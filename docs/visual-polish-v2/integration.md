# Visual Polish V2 integration

The integration starts from artwork commit `05977308498254fe3c36816d2563b892dab20ee4` and the art-locked `minigame-polish.json` selection. The source paintings, layered documents and historical studies remain unchanged.

## Rebuild

From the repository root:

```sh
python3 docs/visual-polish-v2/tools/prepare_runtime_artwork.py
```

In Unity 6000.3.8f1, outside Play Mode, run **Tools → Way Over Bedtime → Visual Polish V2 → Build and verify**. Run this final authoring pass after any legacy UI or scene generator. It updates the six production scenes, shared UI prefabs, theme, registered sprite imports and separate artwork atlases. Existing Hoang GUIDs remain intact.

The preparation command verifies source hashes before copying 398 selected PNGs into `Assets/Artwork/VisualPolishV2`. The selection's 399th item is an editable OpenRaster document; it is not runtime content. `runtime-catalog.json` records source paths, hashes, canvases, pivots and frame durations. Runtime presentation uses serialized Unity references, not manifest parsing.

Painted sprites use the URP sprite-unlit material so room illumination does not wash out their authored colors. Android imports use ASTC 6×6 for large paintings and ASTC 4×4 for controls and sensitive edges. Atlas groups separate the interface, phone, bedroom, minigames, menu illustrations, threats, scares and results. Sources, review composites and unreferenced alternatives are not atlas packables.

## Player journeys

- Home has one Choose a night action. All three nights remain freely available.
- Briefings offer Help, Practice and the Standard night. First-time players see Practice first rather than a mandatory Help interruption.
- Standard retains the `standard-v4` objectives, gestures, encounter clocks and audio-only anticipatory cues.
- Practice teaches reveal/hide, two-finger eye closure, then 10 Fight hits or 8 Jump obstacles/Lane rows. It rehearses each threat present in the selected night, using the real encounter timings with automatic scheduling disabled.
- Practice mistakes pause and retry the current exercise. Practice has optional visual coaching, no jumpscare, no campaign result, no badge, no best time and no submission. Lesson completion is an optional preferences field.
- Defeat offers Retry and Practice. Victory recommends the lowest-numbered uncleared night. Save failure and submission eligibility remain explicit.

`RunMode` defaults to Standard. The result store and leaderboard client independently reject Practice results. Existing progress and API payloads retain their schemas.

## Verification

Use **Tools → Way Over Bedtime → Run EditMode acceptance** and **Run PlayMode acceptance**, sequentially. New coverage checks practice progression, ranked storage isolation, rejection before HTTP transport, variable frame timing, registered pivots and the actual Practice button route.

Use **Tools → Way Over Bedtime → Visual Polish V2 → Capture review** for native Game View screenshots with isolated local data. Captures go to `integration-evidence`. The capture tool does not submit scores or alter player campaign files.

The method bodies in `tools/review-layout-profiles.cs.txt` and `tools/review-practice-profiles.cs.txt` can be executed with Unity MCP `execute_code`, outside Play Mode and sequentially. They cover 1280×576 at 320 DPI with a 65-pixel left inset, 1024×768 at 160 DPI, and 691×389 at 160 DPI, each at 100%, 150% and 200% menu text. `layout.tsv` records touch target, screen boundary, text region and overlap checks; screenshots show the compact and enlarged layouts. Reading lists intentionally scroll. Practice captures stage lesson content for visual review; the PlayMode journey tests exercise progression separately.

Enlarged menus use explicit short labels and alternate geometry without automatic font shrinking. Practice lessons use scrollable reading areas and retain a clear footer. Coaching sits below the Pause and Flashlight controls. Decorative motion honors Reduced Motion and the active phone clock.

Recorded verification on 30 November 2026:

| Check | Result | Evidence |
| --- | --- | --- |
| EditMode regression suite | 101 passed, 0 failed | [XML](integration-evidence/editor-editmode.xml) |
| PlayMode regression suite | 56 passed, 0 failed | [XML](integration-evidence/editor-playmode.xml) |
| Affected UI and Practice journeys after layout changes | 22 passed, 0 failed | [XML](integration-evidence/editor-ui-focused.xml) |
| Main layout profiles | 63 cases, 0 defects | [TSV](integration-evidence/profiles/layout.tsv) |
| Practice layout profiles | 36 cases, 0 defects | [TSV](integration-evidence/practice-profiles/layout.tsv) |
| Source artwork integrity | All 635 catalogue hashes unchanged | `minigame-polish.json` |
| Repeat authoring | 0 differences across 33 generated scenes, prefabs and atlases | `BuildAndVerify` run twice |

Native screenshots include [Home](integration-evidence/home.png), [Fight](integration-evidence/night-1-phone.png), [Jump](integration-evidence/night-2-phone.png), [Lane](integration-evidence/night-3-phone.png), [Practice coaching](integration-evidence/practice-profiles/1280x576-200-warmup.png) and [compact enlarged chapters](integration-evidence/profiles/691x389-200-chapters.png).

The final headless ARM64 IL2CPP build succeeded. The APK is `WayOverBedtime/Builds/Android/WayOverBedtime.apk`: 73,695,329 bytes, package `com.smaicao.wayoverbedtime`, minimum API 26 and target API 36. ZIP integrity, ARM64 ELF headers and the APK v2 signature verify successfully. SHA-256: `37c1edf02c734c6e3178531b4e530f274d680cc2fe0affe6818afb4f0b009d68`. Full metadata is in [verification.json](integration-evidence/verification.json). Build output remains ignored by Git.

The first GUI build exceeded the host's memory budget during code generation. The successful retry used the headless command in the project README, with two managed processors, two Unity job workers and two IL2CPP jobs, inside a separate process scope limited to 9 GiB RAM and 4 GiB swap.

Physical-device launch time, frame pacing, touch latency, memory, grip comfort and first-time human usability require a connected Android handset. No handset was attached during implementation; Editor screenshots and test results are not device performance evidence.
