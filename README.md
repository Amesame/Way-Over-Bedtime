# Way Over Bedtime — Mobile Development

A mobile horror–stealth game design for the course Assignment 1. The player secretly uses a phone after bedtime, fights a Panda boss and survives a three-night campaign against a parent and a Shadow in the wardrobe.

The design uses four actions: swipe up to take out the phone, tap to attack, swipe down to hide it, and hold two fingers to pretend to sleep. Assignment 1 covers game rules, player needs, UI, app structure and planned evaluation. The expanded design adds a flashlight, saved campaign progress, local records/badges and a guest leaderboard with offline recovery. Building and testing the game/backend belong to Assignment 2.

Reference-code and asset acknowledgements are collected in the report's source-credits appendix. The repository currently holds documentation; the earlier Jump King scaffold remains archived on `archive/jumpking-v0.3`.

## Documents

- [Assignment 1 LaTeX report](docs/assignment-1/report.tex)
- [Report build instructions and status](docs/assignment-1/README.md)
- [Presentation (PowerPoint)](present/Way_Over_Bedtime_Assignment1.pptx)
- [Presentation (PDF)](present/Way_Over_Bedtime_Assignment1.pdf)
- [Clickable design walkthrough](docs/assignment-1/prototype/index.html)
- [Report change log](docs/assignment-1/CHANGELOG.md)
- [Implementation plan](docs/implementation-plan.md)

[Compiled Assignment 1 report (PDF)](docs/assignment-1/report.pdf), version 0.9. The submission source is packaged as `docs/assignment-1-source.zip`; remaining submission inputs are listed in [CHECKLIST.md](docs/assignment-1/CHECKLIST.md).

## Build the report

Install a TeX distribution with latexmk and XeLaTeX (plus Liberation Serif), then run:

```sh
./docs/assignment-1/build.sh
```

Alternatively, upload the entire `docs/assignment-1` directory to Overleaf, select `report.tex`, and compile with XeLaTeX (Liberation Serif). Preserve all included sections, diagrams and assets.
