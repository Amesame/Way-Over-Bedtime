# Way Over Bedtime — Unity project

Unity **6000.3.8f1** (Unity 6.3 LTS), URP 2D, Input System. This branch is the Assignment 2 implementation base; gameplay scope and remaining work are in the repository root `plan.md`.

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

On a memory-constrained machine, `-executeMethod BuildAndroid.BuildMono` produces a Mono/ARM64 baseline at `Builds/Android/WayOverBedtime-baseline.apk` for device and UI checks. The final release still uses `BuildAndroid.Build` (IL2CPP/ARM64).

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

EditMode and PlayMode tests run headless:

```sh
UNITY="$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Unity"
mkdir -p TestResults
"$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -runTests -testPlatform EditMode \
  -testResults "$PWD/TestResults/editmode.xml" -logFile "$PWD/TestResults/editmode.log"

"$UNITY" -batchmode -nographics -projectPath "$PWD" \
  -runTests -testPlatform PlayMode \
  -testResults "$PWD/TestResults/playmode.xml" -logFile "$PWD/TestResults/playmode.log"
```

## Open in the editor

Open `WayOverBedtime` from Unity Hub. The current build scenes are `TitleScene`, `GameScene`, `DeathScene` and `WinScene`.

## Current scope

Night 1 (Fight Panda + Mother check) is implemented as a prototype. Night 2, Night 3, Father's fake departure/recheck, Shadow/flashlight, progress, records, settings and the leaderboard/API are planned in `plan.md`.
