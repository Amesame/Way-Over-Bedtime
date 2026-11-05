# Screen walkthrough - design 1.0

Open `index.html` directly. No install/server is needed. Player controls are in the device; the reviewer panel simulates gestures, time and phase transitions. Original synthesized WebAudio motifs start after a button click, without audio assets. Sound is required; mute has no equivalent visual/haptic threat signal. This is not Unity, a real-time threat scheduler, backend, persistent storage or study. Reload resets state.

## 1. Three minigames

1. Try locked Night 3. Start Night 1, reveal the phone, tap to hit and advance minigame time by 1 s before the next hit. Fight Panda starts at 60 HP and rejects early taps without queuing them. Use **Set objective one action from win**, then hit to unlock Night 2.
2. Start Night 2 and reveal the phone. Jumping Panda auto-runs only when reviewer time advances. Tap while grounded to start a 0.8 s jump. The first obstacle crosses the runner at simulation time 2 s; subsequent obstacles repeat every 2 s. For a safe example, advance to 1.6 s, jump, then advance 1 s. Each fully passed obstacle adds one point exactly once; collision loses. The model uses illustrative hitboxes, not an airborne-only rule. At 100 points it wins. The near-win control places score 99 at time 1.6 s; jump, then advance 1 s to finish.
3. Night 3 selects Bomb Flags. Choose Open or Flag explicitly. A flagged cell cannot be opened until unflagged. Flags are removable. Revealing a mine loses; all six mines flagged with no wrong flags wins, even if safe cells remain covered. Try a wrong flag at row 1 column 6, flag all mines, then remove the wrong flag to see the final win. Retry restores the same board.
4. Minigame state freezes while phone hidden, eyes closed, checking/faking/rechecking, defending, paused or preparing. The 4 s music lead-in allows play. Enemy music continues with the phone hidden or eyes closed. Hidden Playing advances threat/active clocks in the proposed game, but this model does not implement those clocks.

## 2. Fixed authored puzzle

`boardId=bomb-v1`, `rulesVersion=profileId=standard-v3`. Mines, one-based: row 1 columns 1-5, row 2 column 1. Zero opening at row 6 column 6 reveals 29 safe cells, including row 2 column 2's clue 4; only row 1 column 6 stays covered among safe cells. Clues count eight neighbors. Row 2 columns 3-6 show 3,3,2,1; row 3 columns 1-2 show 1,1.

No guessing is required: row 2 column 4 forces three mines above; column 5 proves top-right safe. Remaining mine total and neighboring clues force the other three mines. Flags are freely removable. The fixed board and client state do not prove honest play.

## 3. Threat and recovery routes

1. Tutorial offers Mother, Father and Shadow practice without unlocking/submitting. Mother is eligible all nights; Father only nights 2/3; Shadow only Night 3. Distinct authored motifs: Mother's low repeated phrase, Father's unresolved lower harmony, Shadow's rising dissonance. Normal play has a separate melody. Music volume in Settings controls all motifs.
2. For an audible lead-in, click **Tutorial**, then **Mother practice**. Listen for at least 4 s; no gameplay banner, countdown, early enemy silhouette or flash appears. Hide the phone and hold two fingers with reviewer controls; music continues. **Next encounter phase** manually ends lead-in, then (after the proposed 5 s check) ends Mother's encounter. Only normal music returns; eyes remain closed, with no safe-to-open overlay.
3. For Father, use **Father practice** from Tutorial. Listen through the 4 s lead-in, hide the phone, hold two fingers and advance to the 5 s check, then 1 s fake leave, then immediate 3 s recheck, then completion. Wait each duration yourself: no automatic transition is implemented. The same unresolved music source continues across first check/fake leave/recheck; no new lead-in or musical all-clear occurs between them. Releasing/revealing during any check/fake/recheck loses. Normal music returns only after the whole encounter.
4. Pause during a motif. AudioContext suspension saves the exact playback position; Resume opens the frozen 3 s preparation preview, then **Preview end of preparation** resumes from that position. Tab/window focus loss also pauses both model and music; returning does not automatically resume. The reviewer panel reports phase/playback outside the game UI. These steps exercise browser audio only, not engine timing or device audio-focus acceptance.
5. Shadow practice: hide phone, keep eyes open and advance lead-in to defence. Press Flashlight and advance beam 0.2 s ten times. Only beam progress is shown, never a defence countdown. Ordinary release resets beam. **Late Shadow interruption** preserves 1.8 s beam/0.2 s remaining. Resume, freshly press Flashlight during preparation, finish preparation and advance beam once.
6. Records/Leaderboard remain optional. Victory Submit offers nickname and offline errors. Offline Pending retries after reconnection. Save failure blocks submission until Retry. Lost deletion response requires Retry; campaign remains. Token loss promises no recovery. All responses are simulated.

## 4. Integration checks

`index.html?test=1` passed 16 browser screen-model checks: objectives/locks, board opening/clue 4, wrong flags/mine loss, Father return without overlays, preparation, late Shadow completion and simulated network recovery. Browser smoke also exercised Father's continuous WebAudio source across hidden-phone checks, fake departure, pause/preparation and recheck, then return to normal music. These are not listening-study, Unity, device, accessibility or real-service results.

Participant review is still pending. Record anonymous task success, assistance, wrong turns and actual comments; do not treat screen assertions as usability findings.
