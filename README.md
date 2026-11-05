# Way Over Bedtime - Mobile Development

A mobile horror-stealth game design for Assignment 1. A child secretly plays a different phone minigame each night while avoiding bedroom threats.

| Night | Minigame | Enemies |
|---|---|---|
| 1 | Fight Panda: 60 HP, 1 damage per hit. | Mother |
| 2 | Jumping Panda: 100 obstacles, 1 point each, win at 100. | Mother + Father |
| 3 | Panda Lane Runner: switch lanes, safely pass 50 obstacle rows. | Mother + Father + Shadow |

Swipe up/down to reveal/hide the phone; hold two fingers to pretend to sleep. Music alone signals danger, without threat banners or countdowns; sound is required. Father pretends to leave and rechecks immediately; Shadow requires open eyes and a held flashlight. The campaign works offline, with optional guest-score submission.

Version 1.1 is design only. Unity gameplay, the backend and device acceptance work belong to Assignment 2. The browser walkthrough simulates screen behaviour, not an implemented mobile build.

## Documents

- [Current gameplay specification](docs/mobile_game_spec.md)
- [Report PDF](docs/assignment-1/report.pdf) and [build instructions](docs/assignment-1/README.md)
- [Slides](present/Way_Over_Bedtime_Assignment1.pptx), [viewing PDF](present/Way_Over_Bedtime_Assignment1.pdf), [Vietnamese notes](present/Way_Over_Bedtime_Speaker_Notes_VI.md)
- [Clickable screen walkthrough](docs/assignment-1/prototype/index.html)
- [Change log](docs/assignment-1/CHANGELOG.md), [submission checklist](docs/assignment-1/CHECKLIST.md), [implementation plan](docs/implementation-plan.md)

Build the report with `./docs/assignment-1/build.sh` using XeLaTeX/latexmk or Tectonic and Liberation Serif. The earlier illustrated specification is superseded by the current Markdown and report.
