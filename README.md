# Way Over Bedtime — Mobile Development

A Unity mobile adaptation of the existing game in `WWWatsun/Way-Over-Bedtime`. It reuses the bedroom, Panda battle, parent checks, visuals and audio, and adds the controls specified in `docs/mobile_game_spec.md`:

- Swipe up/down to retrieve/stash the phone; phone power follows its position.
- Hold two fingers anywhere to close eyes; maintain this while the parent inspects.
- Tap the active virtual phone to attack, with a one-second cooldown.

This repository holds the course documentation and the acceptance baseline. The playable Unity project stays in the reused repository; no game code is duplicated here. The earlier Jump King scaffold is archived on the `archive/jumpking-v0.3` branch and is not part of `main`.

## Documents

- [Assignment 1 LaTeX report](docs/assignment-1/report.tex)
- [Report build instructions and status](docs/assignment-1/README.md)
- [Report change log](docs/assignment-1/CHANGELOG.md)
- [Implementation plan](docs/implementation-plan.md)

[Compiled Assignment 1 report (PDF)](docs/assignment-1/report.pdf), version 0.5. The submission source is packaged as `docs/assignment-1-source.zip`; remaining submission inputs are listed in [CHECKLIST.md](docs/assignment-1/CHECKLIST.md).

## Build the report

Install either Tectonic or a TeX distribution with latexmk, then run:

```sh
./docs/assignment-1/build.sh
```

Alternatively, upload the entire `docs/assignment-1` directory to Overleaf, select `report.tex`, and compile with pdfLaTeX. Preserve all included sections, diagrams and assets.
