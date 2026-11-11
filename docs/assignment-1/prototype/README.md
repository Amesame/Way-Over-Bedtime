# Screen walkthrough - design 1.1

Open `index.html` directly. No install/server is needed. Player controls are in the device; the reviewer panel simulates gestures, time and phase transitions. Original synthesized WebAudio motifs start after interaction, without audio assets. Sound is required; mute has no equivalent visual/haptic threat signal. This is not Unity, a real-time threat scheduler, backend, persistent storage or study. Reload resets state.

## 1. Three minigames

1. Try locked Night 3. Start Night 1, retrieve the phone, tap to hit and advance minigame time by 1 s before the next hit. Fight Panda starts at 60 HP and rejects early taps without queuing. Use **Set objective one action from win**, then hit to unlock Night 2.
2. Night 2 Jumping Panda auto-runs only when reviewer time advances. Tap grounded to start a 0.8 s jump. The first obstacle crosses at simulation time 2 s; others repeat every 2 s. Advance to 1.6 s, jump, then advance 1 s for a safe example. Each fully passed obstacle scores once; illustrative hitbox collision loses, not merely being grounded. At 100 it wins. Near-win places score 99 at time 1.6 s; jump and advance 1 s.
3. Night 3 Panda Lane Runner starts centre. Inside-phone **Tap left/right** moves one adjacent lane per valid press/release with movement under 48 logical CSS pixels (the browser's dp illustration). Outward edge taps do nothing. A second contact or pointer cancellation cancels the tap; movement reaching 48 cancels it even if the finger returns. Targets consume contacts, with no queued action or phone swipe/attack/jump/Flashlight reuse. Keyboard activation also works. Phone up/down 48-dp swipes and eye holds remain reviewer-simulated, not physical-device evidence.
4. All minigames freeze while the phone is hidden, eyes closed, checking/faking/rechecking, defending, paused or preparing. Resume preserves simulation, positions, lane and score. The 4 s music lead-in permits play. Enemy music remains independent of phone/eyes; hidden Playing advances threat/active clocks in the proposed game, but those clocks are not implemented here.

## 2. Fixed authored course

`minigameId=LaneRunner`, `rulesVersion=profileId=standard-v4`, course `lane-v1`. Rows pass at active simulation times 3, 6, 9... s; exactly one lane is blocked, cycling Left/Centre/Right, so two remain open. No random rows, jump, slide, power-ups or speed increase. Each safe row scores 1 once; 50 wins. Initial balance is proposed, not proved easy. Visible obstacles are phone content, never bedroom threat warnings.

Matching same-lane hitboxes must overlap to lose (`Obstacle`); changing lanes far from a crossing is safe. The illustrative runner/row half-heights are 0.16/0.12 and row speed 2 normalized units/s, so a row overlaps during the 0.28 s before it clears. Loss precedes the final safe-row point. Retry resets centre, score 0, course time 0 and first row, with a new run UUID. Near-win places score 49 at 149.6 s in the blocked centre lane: tap right (or left), then advance 1 s. Advancing without changing lane loses. Night 3 illustrative result/record time is 03:12, not a measurement. Previous-version records stay labelled outside the current leaderboard; no legacy upload is modelled.

## 3. Threat and recovery routes

1. Tutorial practice cannot unlock/submit. Mother is eligible all nights; Father only nights 2/3; Shadow only Night 3. Motifs remain Mother's low repeated phrase, Father's unresolved lower harmony and Shadow's rising dissonance. Normal play has a separate melody. Settings Music controls all motifs.
2. Mother practice: listen for the 4 s lead-in; no gameplay warning, countdown, early silhouette or flash. Hide phone and hold two fingers with reviewer controls. **Next encounter phase** manually ends lead-in, then (after the proposed 5 s check) the encounter. Only normal music returns; eyes stay closed, without a safe overlay.
3. Father practice: after the 4 s lead-in, hide and hold through the 5 s check, 1 s fake departure and immediate 3 s recheck. Wait each duration yourself; transitions are manual. The same unresolved music source continues throughout, with no new lead-in or false all-clear. Releasing/showing the phone during any check/fake/recheck loses. Normal music returns only after the whole encounter.
4. Pause during a motif. AudioContext suspension saves playback position. Resume opens frozen 3 s preparation; **Preview end of preparation** resumes that position. Tab/window focus loss also pauses; returning never auto-resumes. Phase/playback diagnostics remain outside gameplay. This is browser audio, not device audio-focus acceptance.
5. Shadow practice: hide phone, keep eyes open, advance lead-in to defence. Press Flashlight and advance beam 0.2 s ten times. Only beam progress appears, never a deadline countdown. Ordinary release resets beam. **Late Shadow interruption** preserves 1.8 s beam/0.2 s remaining. Resume, freshly press Flashlight during preparation, finish preparation and advance beam once.
6. Records/Leaderboard remain optional. Submit offers nickname/offline errors. Offline Pending retries after reconnecting. Save failure blocks submission until Retry. Lost deletion response requires Retry; campaign remains. Token loss promises no recovery. All responses are simulated.

## 4. Integration checks

`index.html?test=1` passed 38 browser screen-model checks for objectives, rendered lane edges, once-only scoring, collision priority, victory, freeze/resume, retry, practice and simulated recovery. Pointer-driven smoke also exercised adjacent lane changes, edge taps, hidden-phone freeze, a 50-point win and collision defeat. These are not Unity, device, accessibility, listening-study or real-service results.

Participant review is pending. Record anonymous task success, assistance, wrong turns and actual comments; do not treat screen assertions as usability findings.

## 5. Pixel UI and a one-minute presentation route

The proposed game uses black/white characters, a dark grayscale background, square panels/buttons and readable monospace text. The report and deck keep their light reading background. `../assets/pixel-sprites.json` stores the original sprite grids; the HTML embeds the same data so it opens without a server. No external pixel font or downloaded character art is required.

1. **0–10 s:** Menu → Choose Night; explain Completed / Available / Locked.
2. **10–20 s:** Start Night 1; use the reviewer **Show / hide phone** action, then tap once.
3. **20–30 s:** Hide the phone; Pause → Resume. End the three-second preparation using the reviewer control below the device.
4. **30–40 s:** Reveal the phone, use **Set objective one action from win**, then land the final hit. Show the saved result.
5. **40–50 s:** Set offline, choose Submit and enter a nickname if prompted. Show Pending and local progress remaining safe.
6. **50–60 s:** Set online → Retry submission. Show Sent; then Menu → Leaderboard.

This is a guided screen demonstration; it does not measure actual timing or call a server. The art-direction sheet is an export view, not a gameplay threat overlay.

Re-export the mockups used by both report and slides:

```sh
python docs/assignment-1/prototype/capture_mockups.py
# Or supply --browser /path/to/chromium
```

The exporter checks sprite-source consistency and captures 24 deterministic 1280×720 views. Export-only loading/deletion illustrations do not exercise real failures. To run the existing screen-model checks, open `index.html?test=1` and inspect the PASS summary.
