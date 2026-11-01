# Way Over Bedtime mobile implementation plan

Use the Assignment 1 report as the proposed acceptance baseline and `../../mobile_game_spec.md` as the supplied mobile gameplay specification. Reuse the sibling game's Unity implementation and record its authorship separately from the team's mobile contributions. This six-week schedule is relative to kickoff; work below is planned, not completed.

## Scope

Unity C# and URP 2D; landscape Android/iOS; one bedroom encounter; 60-health Panda battle with one-second cooldown; swipe phone controls; two-finger eye closure; parent checks after 10–15 seconds, a four-second warning and five-second inspection; tutorial, menus/results, settings, sensory feedback and lifecycle handling. Core play is offline. There is no tower, charged jumping, leaderboard or mid-night save.

## Milestones

- [ ] Week 1: review A01, complete cover and attribution, collect user evidence, resolve the rubric's backend-integration expectations, select Android/iOS hardware and pin Unity/packages. Build and install an initial APK.
- [ ] Week 2: implement Enhanced Touch gesture tracking, inclusive 80-pixel swipe threshold, origin-region gating, multi-touch priority and cancellation. Run AT-02/03 on hardware.
- [ ] Week 3: integrate reused battle/parent presentation; unify holding and power state; correct health-bar normalization; remove the extra inspection delay; guard terminal transitions. Run AT-01/04/05/06 and produce a mid-term build.
- [ ] Week 4: implement haptic patterns, safe-area HUD, tutorial, persistent preferences and interruption/resume handling. Run AT-07/08.
- [ ] Week 5: validate supported platforms, muted play, comfort settings and real-user tutorial comprehension; measure the report's NFRs. Run AT-09/10 and resolve defects.
- [ ] Week 6: execute all Must acceptance cases, verify clean-checkout builds, prepare APK and iOS build status, actual test evidence, change log, attribution, contribution record and demonstration.

## Open decisions

Confirm team members/deadlines, test devices, macOS/Xcode availability and whether the instructor accepts the offline scope for the rubric's backend criterion. Log changes against FR/NFR/UC/AT IDs before freezing version 1.0. Do not claim mobile implementation or test completion based on the existing desktop game alone.
