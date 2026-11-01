# Way Over Bedtime — Mobile Development

A Unity mobile adaptation of the existing game in the sibling `Way-Over-Bedtime` repository. Reuse its bedroom, Panda battle, parent checks, visuals and audio, and add the controls specified in `../mobile_game_spec.md`:

- Swipe up/down to retrieve/stash the phone; phone power follows its position.
- Hold two fingers anywhere to close eyes; maintain this while the parent inspects.
- Tap the active virtual phone to attack, with a one-second cooldown.

The mobile implementation remains planned; the destination Unity project is still a scaffold. The report distinguishes existing source gameplay from the mobile work to be implemented.

## Documents

- [Assignment 1 LaTeX report](docs/assignment-1/report.tex)
- [Report build instructions and status](docs/assignment-1/README.md)
- [Implementation plan](docs/implementation-plan.md)

**PDF status:** `docs/assignment-1/report.pdf` still contains the previous platformer report. Rebuild it before viewing or submitting it as the current specification.

## Build the report

Install either Tectonic or a TeX distribution with latexmk, then run:

```sh
./docs/assignment-1/build.sh
```

Alternatively, upload the entire `docs/assignment-1` directory to Overleaf, select `report.tex`, and compile with pdfLaTeX. Preserve all included sections, diagrams and assets.
