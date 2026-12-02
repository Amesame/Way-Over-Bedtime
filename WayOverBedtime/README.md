# Way Over Bedtime — Unity project

Unity **6000.3.8f1** (Unity 6.3 LTS), URP 2D, Input System. This branch is the Assignment 2 implementation base; gameplay scope and remaining work are in [the development plan](../docs/development-plan.md).

## Requirements

- Unity 6000.3.8f1.
- Android Build Support with SDK/NDK/OpenJDK (installed through Unity Hub).
- Android device or emulator for installation checks. The project targets Android API 26+, ARM64, IL2CPP and landscape only.

## Build the Android APK

The build script configures the bundle identifier, API level, architecture and orientation before building.

```sh
cd WayOverBedtime
UNITY="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Unity"
DOTNET_PROCESSOR_COUNT=2 "$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -job-worker-count 2 -executeMethod BuildAndroid.VerifyUiRedesign \
  -quit -logFile "$PWD/build.log"
```

Output: `Builds/Android/WayOverBedtime.apk` (ignored by Git). This command limits managed and native compilation parallelism. Current artwork integration and verification are recorded in the [Visual Polish V2 notes](../docs/visual-polish-v2/integration.md).

Build settings written by `Assets/Editor/BuildAndroid.cs`:

| Setting | Value |
|---|---|
| Application identifier | `com.smaicao.wayoverbedtime` |
| Minimum SDK | 26 |
| Target SDK | Auto (highest installed) |
| Architecture | ARM64 |
| Scripting backend | IL2CPP |
| Orientation | Landscape only |

## Tests

Run the suites sequentially against one checkout. The 29 November regression passed 74/74 EditMode and 52/52 PlayMode tests. An additional 26/26 focused UI and online checks passed after the final adjustments, including the new deletion-storage failure case. Run PlayMode in the graphical Editor without batch mode so UI tests have a rendered Game View. Test input waits for layout readiness and checks the actual raycast target before sending pointer events.

```sh
UNITY="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Unity"
mkdir -p TestResults
"$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -runTests -testPlatform EditMode \
  -testResults "$PWD/TestResults/editmode.xml" -logFile "$PWD/TestResults/editmode.log"

DISPLAY=:0 "$UNITY" -projectPath "$PWD" \
  -runTests -testPlatform PlayMode \
  -testResults "$PWD/TestResults/playmode.xml" -logFile "$PWD/TestResults/playmode.log"
```

Close the project's other Editor instance before using these commands. Set `DISPLAY` to the active graphical session. Unity exits after a command-line test run.

### UI acceptance target

UI device acceptance targets **Xiaomi 14T Pro, 2712×1220 landscape at 460 dpi**. Panel layout review also captures **1280×720 (16:9)** and **1280×576 (short landscape)** at 160 dpi. Use **Tools → Way Over Bedtime → Visual Polish V2 → Capture review**, or `VisualPolishV2Review.RunProfile(index, 1f)` with indices 0–2. Each run writes a separate timestamped folder under `docs/visual-polish-v2/integration-evidence/panel-redesign`; modal/result fixtures are presentation evidence, not gameplay completion proof. Safe-area insets on the device remain assumed full until measured on hardware.

For graphical acceptance in the open Editor, use **Tools → Way Over Bedtime → Run PlayMode acceptance**. This uses the normal domain-reload setting and writes `TestResults/android-acceptance-playmode.xml`. The corresponding EditMode command writes its own XML. These results are separate from batch-mode runs, whose UI raycasts need a correctly rendered Game View.

## Open in the editor

Open `WayOverBedtime` from Unity Hub. The current build scenes are `TitleScene`, `GameScene`, `Night2Scene`, `Night3Scene`, `DeathScene` and `WinScene`.

## Current scope

All three night scenes contain their minigames and eligible threats, including Father's recheck and Shadow defence. The illustrated Under the Covers UI provides chapter briefings, Help, Pause, Settings/Mix, Records, Rankings and outcome flows. Local save/recovery, guest submission/cache/deletion and Android Keystore are implemented. Physical-device acceptance and iOS Keychain remain open.

All three nights are available from first launch. Home Play opens the chapter chooser. Completion, bests and the all-three-night campaign badge are independent of access. Existing save files remain readable.

## Artwork

Visual Polish V2 is installed in `Assets/Artwork/VisualPolishV2`. Prepare the locked exports with `python3 docs/visual-polish-v2/tools/prepare_runtime_artwork.py` from the repository root, then run **Tools → Way Over Bedtime → Visual Polish V2 → Build and verify**. Run this final pass after legacy UI generators. [Integration notes and native review workflow](../docs/visual-polish-v2/integration.md)

Briefings offer optional guided Practice. Its short exercises and isolated threat lessons use the same inputs as Standard; Practice cannot award campaign progress or submit scores. All three Standard nights remain freely selectable.

The earlier five artwork batches remain in `Assets/Artwork`. That legacy collection contains 61 sprites and 11 editable UI prefabs, alongside the new Visual Polish V2 collection. Eight replacements in `Hoang` preserve the original GUIDs and sprite local IDs used by existing scenes. Original source drawings and prompts are recorded in the artwork documentation. [Artwork documentation](../artwork/README.md)

Import [the artwork package](../dist/WayOverBedtime-Artwork.unitypackage) through **Assets → Import Package → Custom Package**. Result layouts are in `Assets/Artwork/Prefabs/Results`. The remaining prefabs provide Tutorial, Pause and night-state badges. Connect the Button events to gameplay controllers when using these layouts.

The Unity editor menu **Tools → Way Over Bedtime → Rebuild artwork UI prefabs** regenerates the layouts. `VerifyArtwork.Run` verifies sprite imports and scene references and exports the collection to the path provided by the `WOB_ARTWORK_PACKAGE` environment variable. `ArtworkUiBuilder.BuildAndVerify` performs both steps. The recorded verification used Unity 6000.3.8f1 headless. [Asset catalog](Assets/Artwork/asset-catalog.json)

The polish collection adds four two-pose SpriteRenderer clips in `Assets/Artwork/Animations`, plus room layers and phone-light spill. Attach the clips to the appropriate gameplay Animator states. **Tools → Way Over Bedtime → Rebuild artwork motion clips** regenerates them, and `ArtworkMotionBuilder.BuildAndExport` also verifies and exports the package.
