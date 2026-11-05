# Way Over Bedtime - Game Specification

Version 1.0, 5 November 2026. Current design baseline; the report adds UI, architecture, API and acceptance detail. Earlier single-minigame illustrations are superseded. Gameplay, backend and device results are not claimed as implemented.

## 1. Campaign

A child secretly plays on a phone after bedtime. Complete the minigame while responding to bedroom threats. Victory unlocks the next night; defeat unlocks nothing. Replay unlocked nights; Retry resets the selected night and run ID.

| Night | Minigame and victory | Enemies |
|---|---|---|
| 1 | Fight Panda: 60 HP, 1 damage per valid tap, at least 1 s between hits; win at 0 HP. | Mother |
| 2 | Jumping Panda: tap to jump over obstacles; each passed obstacle adds exactly 1 point; win at 100. Collision loses the night. | Mother + Father |
| 3 | Bomb Flags: open clue cells and flag all 6 mines on a 6x6 board, with no wrong flags. Opening a mine loses the night. | Mother + Father + Shadow |

## 2. Controls and minigame rules

- Swipe up/down by at least 48 dp to reveal/hide the phone. Swipes start in the right or lower half of the display; a swipe never becomes a tap.
- Hold at least two fingers anywhere to close the eyes. The second contact cancels any single-finger action; start a fresh touch afterwards.
- A released tap with travel below 48 dp acts only inside the selected phone game, while the phone is visible, eyes open and play is running. Other movement is discarded.
- Jumping Panda auto-runs a fixed course: obstacle crossings every 2 s of minigame time, first at 2 s; a jump lasts 0.8 s. Accept jumps only on the ground; no queued or double jumps. Actual hitboxes determine collision. Each obstacle can score once, after passing safely.
- Bomb Flags has visible Open/Flag modes. In Open, tap a covered unflagged cell to reveal its 8-neighbour mine count; zero expands neighbouring safe cells. In Flag, tap a covered cell to toggle its flag. Unflag before opening. Flags are removable; six flags alone do not win.
- Standard board `bomb-v1` is fixed and solvable from clues without guessing. Mines are at row 1 columns 1-5 and row 2 column 1; row 6 column 6 starts open and expands its zero region. The layout is configuration, not a hint shown to the player. Safe cells do not all need to be opened to win.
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

`standard-v3` uses independent repeating approach lists: Mother 12, 10, 15, 11 s on all nights; Father 20, 24, 18, 22 s on nights 2/3; Shadow 14, 12, 18, 16 s on night 3. Timers count down only during Playing with no active threat. Earliest expiry wins; ties choose Mother, then Father, then Shadow. Freeze the other timers; only the resolved enemy advances its index. A new run resets all indices. No new threat starts for 4 s after a whole encounter ends; Father's fake departure is not an encounter end.

Evaluate pause/ended guards, enemy safety/deadlines, minigame failure, then minigame victory. An unsafe frame cannot be bypassed by the final hit, 100th obstacle or final flag. Commit one final result. A threat defeat produces one jumpscare and a defeat screen after 2 s; name Mother, Father, Shadow, Obstacle or Mine as the cause.

## 4. Interruptions and progress

Backgrounding, lock or audio-focus loss freezes every simulation timer, cue playback position and clears contacts. Return to Pause, require Resume and give 3 s of frozen preparation. Resume cue and phase together without replaying or skipping the lead-in. Old contacts cannot become game actions. Shadow retains earned beam progress and remaining defence time but needs a fresh press. OS process death discards an unfinished night.

Elapsed time includes music lead-ins, inspections, false departure/recheck and defence; it excludes loading, pause and preparation. Save completed-night unlocks, best times, badges and results locally with validated JSON and a last-valid backup. Keep the latest 20 visible results and selected pending submissions independently. A failed write reports unsaved progress and offers Retry; never claim it is durable.

The campaign works offline. A guest nickname and explicit Submit action can upload a Standard victory. Rank by active elapsed time within one night and rules version; do not mix `standard-v2` results with `standard-v3`. Retry uses the same run ID. Validate the matching minigame and objective, not a global 60-hit rule. Client-reported results are not cheat-proof. Guest deletion affects remote scores, not campaign progress.

## 5. Scope and delivery

Tutorials teach each minigame, the three music motifs, Father's false departure and Shadow's opposite response. Sound-off and hearing-access limitations are explicit; no visual/haptic threat substitute is promised. Practice is Should and cannot change Standard progress, badges or submissions.

Target Android API 26+, ARM64, landscape; iOS 13+ is specified but unverified. Use Unity/URP 2D, Enhanced Touch, separated game rules/presentation/storage, and HTTPS for the leaderboard. The report defines measurable performance, accessibility and security checks. Email/password accounts, cloud saves, ads, purchases, multiplayer, extra rooms and unfinished-night saves are excluded.
