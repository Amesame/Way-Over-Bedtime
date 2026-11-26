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
"$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -executeMethod BuildAndroid.Build -quit -logFile "$PWD/build.log"
```

Output: `Builds/Android/WayOverBedtime.apk` (ignored by Git).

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

Run the suites sequentially against one checkout. The current 26 November recheck passed 65/65 EditMode and 40/49 PlayMode tests. Nine UI pointer-hit assertions failed at 640×480, both with `-nographics` and with an active llvmpipe graphics device under Xvfb. Their cause remains unresolved; Xvfb alone did not resolve them. The commands below show EditMode and the graphical PlayMode variant:

```sh
UNITY="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Unity"
mkdir -p TestResults
"$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -runTests -testPlatform EditMode \
  -testResults "$PWD/TestResults/editmode.xml" -logFile "$PWD/TestResults/editmode.log"

xvfb-run -a -s "-screen 0 1920x1080x24" \
  "$UNITY" -batchmode -projectPath "$PWD" \
  -runTests -testPlatform PlayMode \
  -testResults "$PWD/TestResults/playmode.xml" -logFile "$PWD/TestResults/playmode.log"
```

## Open in the editor

Open `WayOverBedtime` from Unity Hub. The current build scenes are `TitleScene`, `GameScene`, `Night2Scene`, `Night3Scene`, `DeathScene` and `WinScene`.

## Current scope

All three night scenes contain their minigames and eligible threats, including Father's recheck and Shadow defence. The illustrated Under the Covers UI provides chapter briefings, Help, Pause, Settings/Mix, Records, Rankings and outcome flows. Local save/recovery, guest submission/cache/deletion and Android Keystore are implemented. Physical-device acceptance and iOS Keychain remain open.

Report revision 1.2 approves selecting any night from first launch. **The current Unity selector still gates later nights through `unlockedNight`; that code change is pending.** Completion and best records must remain independent of access when it is implemented. The delivered APK also predates current Mix source changes.

## Artwork

The five artwork batches are installed in `Assets/Artwork`. The collection contains 61 sprites and 11 editable UI prefabs. Eight replacements in `Hoang` preserve the original GUIDs and sprite local IDs used by existing scenes. Original source drawings and prompts are recorded in the artwork documentation. [Artwork documentation](../artwork/README.md)

Import [the artwork package](../dist/WayOverBedtime-Artwork.unitypackage) through **Assets → Import Package → Custom Package**. Result layouts are in `Assets/Artwork/Prefabs/Results`. The remaining prefabs provide Tutorial, Pause and night-state badges. Connect the Button events to gameplay controllers when using these layouts.

The Unity editor menu **Tools → Way Over Bedtime → Rebuild artwork UI prefabs** regenerates the layouts. `VerifyArtwork.Run` verifies sprite imports and scene references and exports the collection to the path provided by the `WOB_ARTWORK_PACKAGE` environment variable. `ArtworkUiBuilder.BuildAndVerify` performs both steps. The recorded verification used Unity 6000.3.8f1 headless. [Asset catalog](Assets/Artwork/asset-catalog.json)

The polish collection adds four two-pose SpriteRenderer clips in `Assets/Artwork/Animations`, plus room layers and phone-light spill. Attach the clips to the appropriate gameplay Animator states. **Tools → Way Over Bedtime → Rebuild artwork motion clips** regenerates them, and `ArtworkMotionBuilder.BuildAndExport` also verifies and exports the package.
