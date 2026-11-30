# Way Over Bedtime - Game Specification

Version 1.2, 26 November 2026. The report adds UI, architecture, API and acceptance detail. The three minigames retain `standard-v4` rules. Unity gameplay, the illustrated UI, local storage and the guest API are implemented; device acceptance remains pending. **Unity implements free selection of all three nights. The legacy browser walkthrough remains a historical artifact.** See the [development plan](development-plan.md) for recorded progress.

## 1. Campaign

A child secretly plays on a phone after bedtime. Complete the minigame while responding to bedroom threats. Night 1, Night 2 and Night 3 are all selectable from first launch, including offline. No earlier victory is required. Wins record completion and best times without controlling access; winning Night 3 first does not complete Nights 1/2. The campaign is complete after winning all three distinct nights in any order. Next Night is an optional shortcut; Retry resets the selected night and run ID.

| Night | Minigame and victory | Enemies |
|---|---|---|
| 1 | Fight Panda: 60 HP, 1 damage per valid tap, at least 1 s between hits; win at 0 HP. | Mother |
| 2 | Jumping Panda: tap to jump over obstacles; each passed obstacle adds exactly 1 point; win at 100. Collision loses the night. | Mother + Father |
| 3 | Panda Lane Runner: tap left/right to change lanes; pass 50 obstacle rows for 50 points. Collision loses the night. | Mother + Father + Shadow |

## 2. Controls and minigame rules

- Swipe up/down by at least 48 dp to reveal/hide the phone. Swipes start in the right or lower half of the display; a swipe never becomes a tap.
- Hold at least two fingers anywhere to close the eyes. The second contact cancels any single-finger action; start a fresh touch afterwards.
- A released tap with travel below 48 dp acts only inside the selected phone game, while the phone is visible, eyes open and play is running. Other movement is discarded.
- Jumping Panda auto-runs a fixed course: obstacle crossings every 2 s of minigame time, first at 2 s; a jump lasts 0.8 s. Accept jumps only on the ground; no queued or double jumps. Actual hitboxes determine collision. Each obstacle can score once, after passing safely.
- Panda Lane Runner auto-runs in three lanes and starts in the centre. Inside-phone left/right tap targets move one lane; outward taps at an edge do nothing. No queued movement, jumping, sliding, power-ups or speed increase.
- Fixed course `lane-v1` passes one obstacle row every 3 s of minigame time, first at 3 s. Exactly one lane is blocked, repeating left, centre, right; two lanes stay open. Current-lane hitbox overlap loses; safely passing each row scores 1 once. At 50 points, win. These initial settings need playtesting.
- UI buttons own their contacts and cannot also create a game tap or swipe. Flashlight uses a separate held contact.

Minigame motion, cooldown and input freeze while the phone is hidden, eyes are closed, during inspections/Father's false departure/Shadow defence, pause or preparation. Restore the same state; hiding cannot pass an obstacle or add points. Visible-phone play remains allowed during the music lead-in. Threat clocks and active elapsed time still advance during hidden-phone Playing.

## 3. Bedroom threats

| Enemy | Encounter | Required response |
|---|---|---|
| Mother | 4 s music lead-in, then 5 s inspection. | Phone hidden and at least two fingers held for every inspection frame. |
| Father | 4 s music lead-in, 5 s inspection, 1 s fake departure, then immediate 3 s recheck with no new lead-in. | Keep the phone hidden and two fingers held throughout inspection, false departure and recheck. |
| Shadow | Night 3 only: 4 s music lead-in, then a 6 s defence window. | Phone hidden, eyes open; hold Flashlight continuously for 2 s within defence. |

Music is the only anticipatory cue: no threat banner, countdown, warning flash, vibration pulse or checking/safe text. Mother uses a low repeated motif, Father an unresolved lower motif, and Shadow a rising dissonant motif. Normal music resumes only after the whole encounter. Father always makes one false departure; his motif continues through it and the recheck. The timings are design choices, not measured balance.

Enemy music continues with the phone hidden or eyes closed; only minigame audio follows the phone. Sound is required, stated in setup/tutorial/settings. Silent play has no equivalent threat cue.

Shadow progress begins only in defence, even if the hold starts during the music lead-in. Releasing, leaving the button or adding a second finger resets progress. Completion exactly at the deadline succeeds; an incomplete hold loses. A beam-progress indicator is action feedback, not an arrival warning.

### Scheduling and result order

`standard-v4` uses independent repeating approach lists: Mother 12, 10, 15, 11 s on all nights; Father 20, 24, 18, 22 s on nights 2/3; Shadow 14, 12, 18, 16 s on night 3. Timers count down only during Playing with no active threat. Earliest expiry wins; ties choose Mother, then Father, then Shadow. Freeze the other timers; only the resolved enemy advances its index. A new run resets all indices. No new threat starts for 4 s after a whole encounter ends; Father's fake departure is not an encounter end.

Evaluate pause/ended guards, enemy safety/deadlines, collision, then minigame victory. An unsafe frame cannot be bypassed by the final hit or obstacle point. Commit one final result. A threat defeat produces one jumpscare and a defeat screen after 2 s; name Mother, Father, Shadow or Obstacle as the cause.

## 4. Interruptions and progress

Backgrounding, lock or audio-focus loss freezes every simulation timer, cue playback position and clears contacts. Return to Pause, require Resume and give 3 s of frozen preparation. Resume cue and phase together without replaying or skipping the lead-in. Old contacts cannot become game actions. Shadow retains earned beam progress and remaining defence time but needs a fresh press. OS process death discards an unfinished night.

Elapsed time includes music lead-ins, inspections, false departure/recheck and defence; it excludes loading, pause and preparation. Save completed-night IDs, best times, badges and results locally with validated JSON and a last-valid backup. Keep the latest 20 visible results and selected pending submissions independently. A failed write reports unsaved progress and offers Retry; never claim it is durable.

Fresh, recovered and legacy profiles must allow all three valid night IDs. The legacy `unlockedNight` field may remain readable for compatibility but must not gate access in the revised implementation. Resetting progress must not lock a night.

The campaign works offline. A guest nickname and explicit Submit action can upload a Standard victory. Rank active elapsed time within one night and rules version; older results cannot enter `standard-v4` boards. Retry uses the same run ID. Validate the matching minigame and objective, not a global 60-hit rule. Client-reported results are not cheat-proof. Guest deletion affects remote scores, not campaign progress.

## 5. Scope and delivery

Tutorials teach each minigame, the three music motifs, Father's false departure and Shadow's opposite response. Sound-off and hearing-access limitations are explicit; no visual/haptic threat substitute is promised. Practice is Should and cannot change Standard progress, badges or submissions.

Guided Practice now provides reveal/hide and two-finger lessons, followed by 10 valid Fight hits or 8 Jump obstacles/Lane rows. Automatic threat scheduling is disabled; each threat present that night is rehearsed separately with the Standard encounter timings. Visual coaching defaults on in Practice and can be disabled for the session. Mistakes pause and retry the current lesson without a jumpscare. Completion is recorded only as an optional learning preference, independent of campaign progress, results, badges, best times and submissions. Standard retains its sound requirement and audio-only anticipatory cues.

Target Android API 26+, ARM64, landscape; iOS 13+ is specified but unverified. Use Unity/URP 2D, Enhanced Touch, separated game rules/presentation/storage, and HTTPS for the leaderboard. The report defines measurable performance, accessibility and security checks. Email/password accounts, cloud saves, ads, purchases, multiplayer, extra rooms and unfinished-night saves are excluded.
