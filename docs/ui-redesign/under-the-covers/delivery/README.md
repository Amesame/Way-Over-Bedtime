# WayOverBedtime Android delivery

The local delivery is `WayOverBedtime/Builds/Android/WayOverBedtime.apk`. The build directory is Git-ignored. From a source checkout, Unity’s `BuildAndroid.VerifyUiRedesign` batch entry point writes the APK there. Install it on a 64-bit ARM Android device running Android 8.0 or later. Open **WayOverBedtime** in landscape with sound on. **Play Night 1** starts the first chapter. **Help** demonstrates the phone gestures and plays the threat motifs. To install over USB, run the command below from the repository root with a connected device.

```sh
adb install -r WayOverBedtime/Builds/Android/WayOverBedtime.apk
```

| Package property | Verified value |
| --- | --- |
| Application ID | `com.smaicao.wayoverbedtime` |
| Version | 1.0 (code 1) |
| Actual APK size | 60,730,338 bytes |
| SHA-256 | `5cff6c5a20b05e83d37b94ea1de2564e0d7196c27ed8cdeea141859ec4f11f32` |
| Player | Unity 6000.3.8f1, IL2CPP, ARM64 |
| Android API | Minimum 26, target 36 |
| Orientation | User landscape, both landscape rotations enabled |
| Signing | APK Signature Scheme v2, Android Debug certificate for local installation |

The APK identified above uses the audio mix from [the illustrated UI release](https://github.com/Amesame/BTL-Mobile/commit/8e87c905d2fa195f82e5dc24d797b36e545e84a7). The current source also offers four independent levels under **Settings → Mix**, available from Home and Pause. The quieter phone track and stronger threat cues are the defaults. [Audio levels](../../../../WayOverBedtime/Assets/UI/Audio/README.md)

The Android SDK verified the signature and ZIP alignment. The ZIP integrity test passed. The player package contains all six scene files, the two typefaces, authored UI resources, illustrated assets and native libraries. The staging APK and delivered file match byte for byte. [Final package verification](../quality/evidence/final/review/package/package-final.txt) · [Build and source parity](../quality/evidence/final/review/package/parity-final.txt)

## Illustrated landscape release

At 1280×576 and normal text, the chapter cards, illustrated briefings and tutorial navigation now use the measured space. Help returns to the briefing that opened it. The final result footer also works at 200% on the tablet. The accepted production inventory includes the enlarged ranking and encounter corrections. [Android-to-Editor comparison](../quality/evidence/final/review/android-editor-comparison.jpg) · [Final review and test evidence](../quality/evidence/final/review/README.md) · [Two critique passes](../quality/evidence/final/review/critique.md)

The final build ran alone in its verification checkout. The systemd user service enforced an aggregate two-CPU quota, while taskset restricted subprocesses to logical processors 2, 4, 6 and 8 at nice 15. Unity, Gradle and IL2CPP each used two-worker limits. The live affinity records and signed package report identify the delivered build. [Worker observations](../quality/evidence/final/review/package/cpu-final.tsv) · [Package and CPU verification](../quality/evidence/final/review/package/parity-final.txt)

## Earlier release evidence

The following captures, timing figures and 1,560-case results document the preceding release. The illustrated landscape review above contains the current source, targeted replacement evidence and latest regression counts.

## Visual and interaction evidence

The responsive layouts preserve Bedroom Pencil headings, Atkinson body copy and paper controls. Wrapped ledger rows grow with their captions. The enlarged chapter page retains its illustration and the result ledger retains its encounter image. The briefing pages include the sound requirement. On non-16:9 screens the illustrated borders fill the space outside the gameplay camera. The camera stays centered on the safe area and the phone continues to use its local glass coordinates.

| Evidence | What to inspect |
| --- | --- |
| [Approved art and shipping Game View](reference-comparison.jpg) | Home, Settings, chapter selection and defeat at standard text size. The approved illustrations are in the left column. |
| [Responsive screen review](responsive-review.jpg) | Enlarged chapter, Help, briefing, guest notice, journal, the three phone games and results. |
| [Native Game View frames](frames/) and [matrix](matrix.tsv) | Each row identifies a presented state, measured pixel dimensions, inset and text scale. The second column records findings. Frames bearing only a state name use 1024×768 at 200%, except the independently observed transition curtain. |
| [Keyboard and registration](keyboard/) | A focused 16-character name, registration action, validation notice and long failure message. The simulated IME reserves the bottom 45% of the screen. |
| [Motion comparison](motion-comparison.jpg) | Normal motion on the left and reduced motion on the right at the same named interaction. [Normal frames and observations](motion-normal/) and [reduced frames and observations](motion-reduced/) |
| [Sampled contrast](contrast-samples.tsv) | Representative glyph/background contrast within named screenshot crops. Values use the 5th and 95th percentile relative sRGB luminance of each local text region. Edge antialiasing, individual texture pixels and physical display characteristics vary. |

All 1,560 matrix rows and 27 simulated keyboard rows passed their checks. The matrix covers 52 states in each of 10 formats at 100%, 150% and 200%. Full-area sizes are 691×389, 1024×768, 1280×720, 1440×720, 1560×720, 1600×720 and 1920×1080. Two additional 1560×720 formats use mirrored 7.5% side insets. The 2400×1080 format simulates 480 DPI. The other nine use 160 DPI. Checks exercise consecutive chapter and briefing pages, the bottom of scrollable content, text ink, hit areas, camera framing and viewport border coverage.

The three night briefings paginate inside the actual TextMeshPro side margins. The enlarged chapter counter sits on its own charcoal slip. The full matrix run exercised the corrected pagination. A second native run on the final prefab repeated 150 rows for both chapter states and the three briefings. The archive uses the second run for those five states. The earlier nine overlap findings remain in the [diagnostic table](baseline/briefing-overlaps.tsv).

The keyboard review checks the live TMP field and the same inset used by the Android layout. Opening the keyboard gives its space to the guest form. Submitting an invalid name ends editing and opens the validation notice. Dismissing the notice restores leaderboard navigation. Registrations, cache data, rankings and submission states in this evidence use local fixtures.

## Motion and performance

The authored page now owns the modal reveal. This removed the extra fade that briefly dimmed the reduced-motion Settings screen. Normal-mode input compresses the paper artwork and restores it on release. The interaction rectangle stays fixed. Normal and reduced routes also exercise slider tap and drag, tabs, persisted motion and flash choices, paused presentation at zero game time, confirmation input ownership, defeat, victory and the live scene curtain. The sampled pages settle at full opacity.

| Editor route | Normal median / p95 | Reduced median / p95 |
| --- | --- | --- |
| Title | 17.7 / 45.2 ms | 17.7 / 24.7 ms |
| Fight Panda phone | 39.4 / 40.9 ms | 42.9 / 48.1 ms |
| Lane Runner phone | 43.0 / 44.4 ms | 48.5 / 53.2 ms |

Each sample contains 60 Game View frames on Xvfb with llvmpipe software rendering. Unity reported 667–816 MiB allocated across these Editor samples. See the per-route observations for the reserved memory and GPU string. The Android frame-time and memory budgets require an instrumented handset run.

## Regression and reproducibility

The final suites passed 65/65 Edit Mode and 37/37 Play Mode tests. The [Edit Mode XML](tests/edit-mode.xml) covers game rules, time and scoring, save compatibility and recovery, guest storage, records, threats and gestures. The [Play Mode XML](tests/play-mode.xml) covers scene wiring, UI and modal navigation, the three minigames, progression, input ownership, lifecycle, audio and leaderboard fixtures. The duplicate-touch test now waits for the phone to finish moving on screen before tapping. It retains its repeated contact ID, eye-state and exact damage assertions. The original failing test and the press/release coordinates are archived together. [Baseline failure and input trace](baseline/)

A prior Play Mode run passed 36 of 37 tests. Seeding a registered guest reproduced the failure while every ancestor of the nickname control stayed active. With an unregistered guest the same assertions passed. Capture and test runs now keep guest data under their isolated campaign directory. The final suites ran in a dedicated Editor preferences namespace with a registered control identity. Its preference value survived the suites and the keyboard run. [Failing suite](baseline/play-guest-failure.xml) · [Controlled reproduction](baseline/guest-fixture-diagnostic.xml)

Runtime and test sources, scenes and prefabs were compared by content across the workspace, the final review and regression checkout, and the Android checkout. Unity Search emitted its existing indexing exception in graphical Editor startup. The compiler also reported the existing `CS0108` warning for `PaperPage.light`. The normal and reduced captures produced no actionable PrimeTween warnings. One test runner exited in Unity's licensing startup before loading the project and was restarted. [Source comparison](source-parity.txt)

For reproduction, copy the two review scripts here and [PhaseAReferencePreview.cs](../phase-a-review/PhaseAReferencePreview.cs) into an isolated copy of the project's `Assets/Editor/`. Set `WOB_REVIEW_OUTPUT` to a fresh directory for each run. Use the graphical Editor with `-executeMethod ProductionReview.Run`, `WOB_REVIEW_FAMILY=all` and `WOB_PROBE` unset. Run `ProductionReview.RunKeyboard` for the form. Run `ProductionMotionReview.Run` once per motion setting with `WOB_REDUCED=0` and `1`. For Android the batch entry point is `BuildAndroid.VerifyUiRedesign`.

## Physical acceptance

ADB listed no connected devices. On the Xiaomi 14T Pro reference device and an API-26 compatibility device, record OS version, density, thermal state and the APK hash. Check both landscape grips and cutouts, illustration brightness, phone and text readability at 100–200%, the native keyboard and TalkBack. Play the Mother, Father and Shadow cues, exercise two-finger closing and sustained flashlight defense, then pause and resume an encounter. Music-dependent threat identification and sustained two-finger input remain accessibility limitations.

The physical performance gates are an interactive cold launch within 5 s, p95 touch-to-visible response within 100 ms, at least 95% of frames within 16.7 ms over the ten-minute encounter run, and peak encounter memory at or below 400 MB. Inspect overdraw, UI rebuilds and post-warm-up allocations with the device profiler.
