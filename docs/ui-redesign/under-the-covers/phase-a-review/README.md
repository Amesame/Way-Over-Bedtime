# Phase A reference-resolution review

The `reference/` directory contains 45 native Unity Play Mode captures at 1280×720, 100% text, standard safe area and normal motion. The capture harness is `PhaseAReferencePreview.cs`. To reproduce, place it in `Assets/Editor` in an isolated checkout, set `WOB_REVIEW_OUTPUT`, and call `PhaseAReferencePreview.Run` with the graphical Unity editor. It uses temporary save data and restores the editor's guest preference when the capture finishes.

- `reference/frames.txt` records the scene, resolution, text scale and safe area for each frame.
- `reference/layout.txt` records eight messages. Two report the same Night Selection title height issue, once while the loading curtain covers the outgoing screen. Six report overlapping night-number and title text on results.
- `first-pass/` preserves examples of Help clipping, ranking viewport density, and the earlier terminal composition. The updated captures show the revised layouts and terminal art.
- Guest registration, rankings, submissions and offline feedback use local fixtures. The Title-to-Night-1 transition uses the actual chapter action and scene-loading coroutine. The run did not contact a leaderboard server.
- Native screen captures are stills. Interaction timing and audio delivery remain separate validation work.
