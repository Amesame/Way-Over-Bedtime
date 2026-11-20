# Phase A reference-resolution review

The `reference/` directory contains 46 native Unity Play Mode captures at 1280×720, 100% text, standard safe area and normal motion. The capture harness is `PhaseAReferencePreview.cs`. To reproduce, place it in `Assets/Editor` in an isolated checkout, set `WOB_REVIEW_OUTPUT` to a fresh output directory, and call `PhaseAReferencePreview.Run` with the graphical Unity editor. The harness uses a temporary directory for campaign data and guest identity.

- `reference/frames.txt` records the scene, resolution, text scale and safe area for each frame.
- The November 20 layout audit returned zero findings across all 46 states. The eight previous messages are in commit `0a410698`. The recaptured chapter screen has room for its title, and all eight outcomes show the night number, pencil rule and heading above the ledger. The populated chapter capture shows the checkmark on both completed chapters.
- `first-pass/` preserves examples of Help clipping, ranking viewport density, and the earlier terminal composition. The updated captures show the revised layouts and terminal art.
- Guest registration, rankings, submissions and offline feedback use local fixtures. The Title-to-Night-1 transition uses the actual chapter action and scene-loading coroutine. The run did not contact a leaderboard server.
- Native screen captures are stills. Interaction timing and audio delivery remain separate validation work.

### Navigation checks

The capture exercised Home → Nights → Back, chapter lock state before and after loading campaign progress, and entry into Night 1 through the curtain. Seven targeted Play Mode tests passed using the filter below. They exercised the settings and records menus, enlarged chapter pagination, guest validation, modal input blocking, dismissal over an unsaved result, and the Next Night and Retry destinations.

```text
MetaMenuTests;ResultNavigationTests;UiResponsiveTests;UiInteractionTests.ModalBlocksTapsSwipesAndSettingsReturnsToPause
```
