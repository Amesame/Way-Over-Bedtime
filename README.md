# Way Over Bedtime

Mobile horror game project for CO3043. Each night combines a phone minigame with bedroom threats. The design baseline is report revision 1.2 / `standard-v4`. All three nights are freely selectable. Home Play opens the chapter chooser; completion and best times are independent of access.

| Night | Phone game | Enemies |
|---|---|---|
| 1 | Fight Panda, 60 HP | Mother |
| 2 | Jumping Panda, 100 obstacles | Mother and Father |
| 3 | Panda Lane Runner, 50 rows | Mother, Father and Shadow |

The Unity project contains all three minigames, bedroom threats, illustrated navigation, Settings/Mix and local Records. The 29 November regression passed 74/74 EditMode and 52/52 PlayMode tests, followed by 26/26 focused UI and online checks after the final adjustments. A rebuilt Android ARM64/IL2CPP APK includes these changes. The guest leaderboard client supports submissions, offline pending items, per-night cached boards and deletion. Android uses Keystore for guest credentials. Physical-device acceptance and iOS Keychain remain open. See the [development plan](docs/development-plan.md) and [Android delivery notes](docs/ui-redesign/under-the-covers/delivery/README.md).

## Project files

| Location | Contents |
|---|---|
| [WayOverBedtime](WayOverBedtime/README.md) | Unity project, build commands and tests |
| [Gameplay specification](docs/mobile_game_spec.md) | Current rules and acceptance baseline |
| [Development plan](docs/development-plan.md) | Implementation status and remaining work |
| [API](api/README.md) | FastAPI/PostgreSQL guest, run, leaderboard and deletion service; deployment and smoke test |
| [Artwork](artwork/README.md) | Selected sources, original drawings, prompts and previews |
| [Assignment 1](docs/assignment-1/README.md) | Report source/PDF, presentation, browser walkthrough and Figma records |
| [Course rubric](docs/mobile_development_grading_rubric.md) | Assignment grading criteria |
| [Course syllabus](docs/references/course-syllabus.pdf) | Supplied CO3043 syllabus |

Import the complete artwork collection through **Assets → Import Package → Custom Package**. The installed version lives in `WayOverBedtime/Assets/Artwork`. [Unity artwork package](dist/WayOverBedtime-Artwork.unitypackage)

The locked Visual Polish V2 artwork is integrated through a repeatable Unity authoring pass, with painted minigames, refreshed navigation and guided Practice. Standard retains `standard-v4` rules. [Integration, rebuild and verification](docs/visual-polish-v2/integration.md)

Build the report with `./docs/assignment-1/build.sh`. Rebuild the presentation with `python docs/assignment-1/presentation/generate_slides.py --pdf`. Unity build and test commands are in the project README. The deployed API health endpoint is `https://wayoverbedtime-api.sliderboo.io.vn/health`.
