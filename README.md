# Way Over Bedtime — Mobile Development

A mobile horror–stealth game design for the course Assignment 1. The player secretly uses a phone after bedtime, fights a Panda boss and hides from a parent checking the bedroom.

The design uses four actions: swipe up to take out the phone, tap to attack, swipe down to hide it, and hold two fingers to pretend to sleep. Assignment 1 covers game rules, player needs, UI, app structure and planned evaluation. Building and testing the game belong to Assignment 2.

Reference-code and asset acknowledgements are collected in the report's source-credits appendix. The repository currently holds documentation; the earlier Jump King scaffold remains archived on `archive/jumpking-v0.3`.

## Documents

- [Assignment 1 LaTeX report](docs/assignment-1/report.tex)
- [Report build instructions and status](docs/assignment-1/README.md)
- [Presentation (PowerPoint)](present/Assignment1_Way_Over_Bedtime.pptx)
- [Presentation (PDF)](present/Assignment1_Way_Over_Bedtime.pdf)
- [Report change log](docs/assignment-1/CHANGELOG.md)
- [Implementation plan](docs/implementation-plan.md)

[Compiled Assignment 1 report (PDF)](docs/assignment-1/report.pdf), version 0.7. The submission source is packaged as `docs/assignment-1-source.zip`; remaining submission inputs are listed in [CHECKLIST.md](docs/assignment-1/CHECKLIST.md).

## Build the report

Install either Tectonic or a TeX distribution with latexmk, then run:

```sh
./docs/assignment-1/build.sh
```

Alternatively, upload the entire `docs/assignment-1` directory to Overleaf, select `report.tex`, and compile with pdfLaTeX. Preserve all included sections, diagrams and assets.
