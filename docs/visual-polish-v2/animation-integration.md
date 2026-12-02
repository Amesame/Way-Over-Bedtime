# Presentation animation wiring

Animation adapter owner is implementing JumpingPandaHost, LaneRunnerHost, FightPandaFeedback plus PandaPresentation.cs. Existing field names/API stay intact. No Animator or second sprite writer should target these renderers.

- JumpingPandaHost: existing panda/obstacle/groundedSprite/airborneSprite and positions unchanged. New optional `Sprite[] runFrames` (ordered contact/passing/contact/passing), `Sprite risingSprite`, `Sprite fallingSprite`, `Sprite landingSprite`, `SpriteRenderer groundShadow`.
- LaneRunnerHost: existing panda/obstacle/pandaFrameA/pandaFrameB/lanePositions unchanged. New optional `Sprite[] runFrames` and `SpriteRenderer groundShadow`.
- FightPandaFeedback: existing public rabbit,panda,idle,strike,normal,hurt,impact unchanged. New public optional `Sprite rabbitRecovery`, `Sprite pandaRecovery`, `Sprite[] rabbitIdleFrames`, `Sprite[] pandaIdleFrames`.

Hosts create runtime parent anchors for panda/rabbit renderers, keeping initial sprite scale/rotation on a visual child. The anchor retains the original object name; the renderer child is named `VisualRoot`. No scene/prefab hierarchy changes are required. Pose crop/pivots MUST share a ground baseline and character scale (bottom-center pivots recommended); adapters maintain the initial foot position during procedural squash/rotation. Motion is small, scaled from renderer height. Reduced Motion removes bob, lean and squash, but keeps state poses and authoritative jump path/lane movement.

Clock advances only in Playing/MusicLeadIn while phone is held and on, eyes > .1, not terminal. No unscaled time or coroutines. Lane transitions complete within 120ms of active simulation and snap to target BEFORE any row Tick that can evaluate a collision.

Please assign optional arrays from the new pose sheets in your builder, retaining legacy fallback poses when slicing is unavailable. This file is the field contract; no host edits needed from builder owner.
