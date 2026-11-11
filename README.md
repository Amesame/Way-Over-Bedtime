# Way Over Bedtime

Mobile horror game project for CO3043. Each night combines a phone minigame with bedroom threats. The design baseline is version 1.1 / `standard-v4`.

| Night | Phone game | Enemies |
|---|---|---|
| 1 | Fight Panda, 60 HP | Mother |
| 2 | Jumping Panda, 100 obstacles | Mother and Father |
| 3 | Panda Lane Runner, 50 rows | Mother, Father and Shadow |

The Unity project contains the Night 1–3 scenes, minigame rules, local progress, title/pause settings and local Records. The merged baseline includes Android IL2CPP build tooling and 53 EditMode/15 PlayMode tests. The guest leaderboard FastAPI/PostgreSQL service is deployed at `https://wayoverbedtime-api.sliderboo.io.vn`; the Unity guest/leaderboard/submit/delete UI is implemented; device acceptance and Android Keystore token storage remain tracked in the development plan.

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

Build the report with `./docs/assignment-1/build.sh`. Rebuild the presentation with `python docs/assignment-1/presentation/generate_slides.py --pdf`. Unity build and test commands are in the project README. The deployed API health endpoint is `https://wayoverbedtime-api.sliderboo.io.vn/health`.
