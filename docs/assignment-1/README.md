# Assignment 1 - Way Over Bedtime

Version 1.0 defines three minigames in one bedroom. This is a design submission, not a verified Unity build or deployed backend.

| Night | Minigame | Enemies |
|---|---|---|
| 1 | Fight Panda: reduce 60 HP to zero. | Mother |
| 2 | Jumping Panda: pass 100 obstacles for 100 points. | Mother + Father |
| 3 | Bomb Flags: correctly flag all 6 mines on a 6x6 board, with no wrong flags. | Mother + Father + Shadow |

Father pretends to leave and immediately rechecks; Shadow appears only on Night 3. Music alone signals danger and whole-encounter completion, without threat banners or countdowns. Sound is required. Hiding freezes the minigame, not the enemy soundtrack. The baseline is `standard-v3`; old records remain separate.

## Build and view

```sh
./build.sh
```

The script uses XeLaTeX/latexmk or Tectonic. Install Liberation Serif. For Overleaf, upload the directory, select `report.tex` and use XeLaTeX. All report figures are local; no BibTeX step is needed.

- `report.pdf`: consolidated specification with linked vector mockups.
- `sections/`: requirements, quality, architecture/data, UI, traceability, delivery and credits; all sections use numeric numbering.
- `diagrams/`: architecture, state, sequence, campaign, data and navigation figures.
- `prototype/index.html`: local clickable screen walkthrough with simulated gameplay/reviewer events, not Unity or network integration.
- `interviews.md`: five anonymised genre-interview summaries, not mockup findings.
- `CHECKLIST.md`: missing evidence and submission work.
- `CHANGELOG.md`: design revisions; `SOURCES.md`: formatting and logo provenance.

## Evidence limits

Android is the primary target; no device build or measurement is claimed. The API is specified, not deployed. iOS installation, prototype usability sessions and all application acceptance tests remain unperformed. Interview dates, recruitment and consent details still need confirmation. Keep real asset authorship/licences and the AI declaration accurate; removing an earlier reference does not change ownership.
