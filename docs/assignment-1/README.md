# Assignment 1: Way Over Bedtime

This report describes the game concept, player needs, functional requirements, interface, architecture, data and API design, quality targets and evaluation plan. It is the product specification for Assignment 1 and a source for the team's presentation.

The report defines three independently selectable nights. Completion and personal bests are separate from access. Night 1 uses Fight Panda, Night 2 uses Jumping Panda and Night 3 uses Panda Lane Runner. The game shares bedroom threats, listening cues and phone gestures across these challenges.

## Report

- [Aldine project](https://aldine.sliderboo.io.vn/p/qeffo354eb): editable report with the institutional template.
- [Compiled PDF](report.pdf): 36 pages with ten illustrated Unity interface figures.
- `report.tex`: document structure, cover fields and the author's hidden writing-instruction comment. Preserve that comment in future revisions.
- `sections/`: product analysis, gameplay, interface, architecture, data, quality and evaluation.
- `diagrams/`: use cases, navigation, component relationships, encounter states and interaction sequences.
- `assets/interface/`: figures used in the report and their source list.
- `refs/reference.bib`: cited research and course material.

Build history, APK identity, test-run output and implementation status belong in the [development plan](../development-plan.md) and delivery documentation. They are separate from the report's product explanation and quality targets. The Unity night-access change remains implementation work.

## Build

```sh
./build.sh
```

Use pdfLaTeX, latexmk and BibTeX with the HCMUT class dependencies, including Vietnamese/T5 support, TikZ, natbib and minted. The build script enables shell escape for the code style. On Aldine or Overleaf, select `report.tex` and pdfLaTeX. This workstation needs the Vietnamese language package providing `vntex.sty` for a local build. The PDF in this directory is compiled in Aldine.

The interface PDF figures preserve the original JPEG image data in text-compatible PDF containers. They require no image-generation or conversion step during compilation.

## Related materials

- [Presentation](presentation/README.md), [Figma records](figma/README.md) and the browser walkthrough are separate artifacts. Their content should be checked against the report before presentation.
- [Artwork](../../artwork/README.md) contains game illustrations and provenance.
- `interviews.md` contains the anonymised genre-interview summaries.
- `CHECKLIST.md`, `CHANGELOG.md` and `SOURCES.md` contain submission tasks, design history and source attribution.
