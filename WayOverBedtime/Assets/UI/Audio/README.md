Settings → Mix adjusts Phone, Mother, Father and Shadow from 0% to 100%. Moving a slider previews its sound. Music sets the overall level for the room and threat cues. Effects sets the overall level for the phone loop and one-shot effects. Help uses the same threat levels as gameplay.

Phone defaults to 35% of Effects (−9.1 dB). Each threat defaults to 80% of its available level. This retains the previous mix and gives each cue another 1.94 dB at 100%.

Help and gameplay share four original 4-second, mono 22050 Hz PCM loops from `musicBuffer()` in `docs/assignment-1/prototype/index.html`. To reproduce the samples, start with the original 16-bit PCM. Keep Normal at unity. Scale Mother by +8 dB, Father by +3 dB and Shadow by +5 dB and round to the nearest integer. Divide those three results by 0.8 and round again for the distributed clips. At 80% their playback matches the previous levels to within one PCM count.
