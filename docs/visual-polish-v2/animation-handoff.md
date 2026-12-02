# Animation handoff

## Implemented

- `PandaPresentation.cs`: shared active-play gate, optional pose-strip selection, runtime gameplay anchor / visual-child isolation, and interruptible 120ms lane transition. Runtime anchors retain the original object name (`JumpPanda`, `LanePanda`, `Rabbit`, `Panda`); original renderers become their `VisualRoot` children. Existing scene-path existence checks remain valid.
- Jumping Panda: grounded running weight shift, rising/falling pose selection, 0.8s model-driven jump arc, 140ms landing compression/recovery, optional foot shadow. Obstacle crossing now ends at Panda's x at the model's scheduled crossing (previously it ended beyond Panda). No rule changes.
- Lane Runner: run poses with small foot-preserving weight shifts, turn lean, 120ms interrupted/reversed easing. Lane is snapped before any model Tick that can evaluate a row, including last-millisecond lane input. Obstacle perspective scales from 55% to 100% at its collision row.
- Fight Panda: accepted hit immediately selects strike/hurt and impact; contact lasts 160ms, followed by recovery to 400ms. Idle breathing/optional idle strips between accepted hits. Health and one-second cooldown remain entirely in PlayerScript; feedback introduces no delayed damage. Final accepted blow is presented immediately and then frozen by terminal state.
- All three presentations freeze under phone hidden/off, eyes closed, inspection/fake departure/recheck/defence, pause/preparation/menu, and terminal. Resume uses only subsequent active delta, with no wall-clock catch-up. MusicLeadIn continues the same model clock as before.
- Reduced Motion removes procedural bob/lean/squash/recoil while retaining gameplay position and state poses. Reduced Flash suppresses the impact burst.

## Wiring

See [animation-integration.md](animation-integration.md) for the exact optional serialized fields. All original host and Fight feedback fields remain available. Existing fallback sprites work without builder updates; complete new pose strips require builder wiring. Ground-shadow renderers are optional and must be authored under the phone screen, not beneath Panda's moving visual child.

## Verification status

Added `PandaPresentationTests.cs`: active/frozen gate across every NightPhase, closed-eyes/hidden-phone gating, exact 120ms lane completion, freeze/resume without catch-up, collision-boundary snap, interruption/reversal, and stable foot/contact with isolated gameplay anchor. Primary agent owns Unity Editor/test/build execution and runtime image/clip review; these have NOT been run by animation adapter owner. No compile/runtime/aesthetic completion claim is made here.

Recommended runtime captures: jump at 0/.16/.4/.64/.8/.88 seconds; lane reversal at .04 seconds and lane input one frame before a row; fight at accepted frame/.08/.16/.28/.4 seconds. Freeze midway in each action, then restore phone/eyes/phase and verify its pose resumes rather than restarting or jumping forward.

## References and decisions

Read Unity `using-unity`, `craft-game-floors`, and `character-motion` guidance. Applied procedural weight transfer, small squash/recovery, and visual-only transforms; retained the existing 2D sprite approach rather than applying the guide's 3D rig assumptions. Checked Unity 6000.3 [Transform.SetParent](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Transform.SetParent.html) (false preserves local orientation under the newly created identity anchor) and [Time.deltaTime](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Time-deltaTime.html) (scaled time; paused delta is zero). Further runtime visual review remains required against the project's master and DST reference; no numerical aesthetic score is substituted for captures.
