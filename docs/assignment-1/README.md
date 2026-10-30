# Assignment 1 — MobileJumpKing

`report.tex` is the main LaTeX source. The seven numbered sections follow the supplied A01 grading rubric. Appendices contain a six-week implementation roadmap, acceptance tests and submission checklist. `../implementation-plan.md` is the concise roadmap.

## Build

From this directory, use either:

```sh
latexmk -pdf -interaction=nonstopmode -halt-on-error report.tex
```

or, with Tectonic installed:

```sh
tectonic report.tex
```

Alternatively, upload this entire directory to Overleaf, select `report.tex` as the main document, and use pdfLaTeX. Diagrams and mockups are drawn with TikZ. The HCMUT logo is bundled in `assets/hcmut-logo.png`; no external downloads or BibTeX steps are needed when compiling. Do not upload only `report.tex`: it imports `cover.tex`, `sections/`, `diagrams/`, `references.tex`, and the bundled `assets/` directory.

Open `report.pdf` in a PDF viewer supporting internal links. Section 6 includes clickable navigation mockups. Gameplay, sliders, and network behavior are illustrative; the PDF does not simulate them.

## Before submitting

- Edit `cover.tex` to replace team, course, instructor and student placeholders; add or remove student rows as needed. Confirm the provisional Computer Science and Engineering faculty heading.
- Review the gameplay scope, numeric targets and API decisions; these are proposed choices.
- Confirm backend requirements with the instructor and identify the actual reference Android device.
- Add real interview/usability evidence. Desk research is cited; no interviews, user results or game-performance measurements have been fabricated.
- Review the AI-assistance declaration and document actual contributions.
- Freeze the agreed version and retain a change log for A02.

The report was prepared from the workspace and primary sources on 28 October 2026. Existing code is a Unity scaffold. The specification and future acceptance tests do not claim that gameplay has been implemented or verified.

## HCMUT format revision

Version 0.2 (30 October 2026) adds the HCMUT logo, institutional cover/header, academic typography, page-count footer, figure/table captions and lists. Diagrams are stored individually under `diagrams/`, with separate routing for each connection and dedicated pages for sequence diagrams. Source attribution and the exact formatting choices are recorded in [SOURCES.md](SOURCES.md). The reference templates are community course-report templates, not a supplied course-specific mandatory format.
