# Assignment 1 — Figma design workspace

[Open the editable Figma file](https://www.figma.com/design/6YiiDavrcF0oA02xelidKY?node-id=7-46)

[Open the clickable prototype](https://www.figma.com/proto/6YiiDavrcF0oA02xelidKY?node-id=7-46&starting-point-node-id=7%3A46)

Created 10 November 2026 for **Way Over Bedtime**, based on the current design 1.1 / `standard-v4` requirements and Hoang's original illustrations in the sibling `BTL-Mobile-Hoang` checkout.

## Included

- 15 landscape frames at 1280 × 720: Menu, Choose Night, Tutorial, three minigames, Pause, Preparation, Settings, Victory, Defeat, Records, Leaderboard, Guest setup and Pending submission.
- 44 native Figma prototype links, with Main menu as the flow starting point.
- Editable text and layout, 44 instances of three shared button components, monochrome variables and Roboto Mono typography. Roboto Mono substitutes the existing walkthrough's Courier New, which was unavailable in this Figma session.
- All eight original PNG assets imported into the **Hoang / Original artwork** area. Original images retain transparency and proportions; cropping in the composed screens does not modify the source files.
- [Canvas overview](overview.png) and [asset provenance manifest](assets.json), including source filenames, dimensions, alpha bounds and SHA-256 hashes.

This is a hand-drawn visual iteration following Hoang's assets. The existing report, slides and browser walkthrough retain their earlier pixel direction; they have not been rebuilt to match this iteration. Gameplay rules remain based on [the current specification](../../mobile_game_spec.md).

## Demo route

Open the prototype link, or select **Assignment 1 · Night 1 walkthrough** in Figma Present:

1. Main menu → Choose night → Play night 1.
2. Pause → Resume → Preparation → Continue.
3. Click inside the phone screen to open the example Night 1 victory.
4. Submit score → Guest setup → Continue to submit → Pending.
5. Retry submission → example Leaderboard → Menu.

Night 2 is reachable from Choose Night as a visual study. Night 3 is a separate review frame; it remains locked in the example campaign progress. The Defeat and Night 3 frames can be opened directly from the design canvas. Both minigame preview screens return through Night selection.

## Review limits and attribution

Prototype links navigate between static examples. They do not run gameplay, audio motifs, swipes, multi-touch holds, collision, cooldowns, the preparation timer, settings, nickname editing, persistence or a network service. Example scores and saved-state text illustrate proposed UI, not measured results or actual saved data. The demo's Retry link opens an example board without sending anything.

Hoang supplied the original artwork; Codex assisted with the Figma layout, typography, controls and prototype links. The initial 15 screens use the supplied artwork without AI image generation. Night 2/3 reuse the Panda from the supplied illustration; dedicated animation remains future work.

## Current artwork

The completed artwork collection and Unity package are maintained in the repository artwork directory. The Figma screens retain their initial artwork. The asset lab frame `23:50` contains the first bedroom fit check. [Artwork collection](../../../artwork/README.md)

Figma file key: `6YiiDavrcF0oA02xelidKY`. Page: `0:1`. The screen IDs and validation evidence are in [workspace.json](workspace.json).
