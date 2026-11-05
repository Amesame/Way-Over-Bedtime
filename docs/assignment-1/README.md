# Assignment 1 — Way Over Bedtime (Mobile Development)

Version 0.9 presents the team's mobile game design in plain English, based on the supplied specification, course slides and rubric. Source-code and asset credits are collected in a separate appendix. Assignment 1 covers design; implementation and device checks belong to Assignment 2.

## Build

From this directory, run the provided script:

```sh
./build.sh
```

It prefers `latexmk -xelatex` with Liberation Serif, so Vietnamese names render without the T5 pdfLaTeX language pack. The explicit command is `latexmk -xelatex -interaction=nonstopmode -halt-on-error report.tex`. A fully equipped pdfLaTeX installation can also compile the conditional preamble. For Overleaf, upload the whole directory, select `report.tex` as the main document and use XeLaTeX with Liberation Serif. All diagrams, mockups and the logo are local; no BibTeX step is required.

Open `report.pdf` in a viewer that supports internal links. Section 6 is a static navigation prototype: it shows screens and routes but does not execute gestures, timing, audio or persistence.

## Content

- `report.tex` — typography, one-page executive summary, section-level contents and assembly order.
- `sections/01-problem.tex` … `09-credits.tex` — numbered report sections, including delivery, acceptance and credits.
- `diagrams/` — TikZ architecture, use-case, state, sequence, data, navigation and expanded-module flow figures.
- `assets/hcmut-logo.png` — institutional logo, provenance in `SOURCES.md`.
- `interviews.md` — anonymised summaries of the five participant responses provided in the interview spreadsheet.
- `CHECKLIST.md` — outstanding submission, evidence and presentation work.

The repository's `main` branch contains documentation only. The reused game lives in `WWWatsun/Way-Over-Bedtime`; the retired Jump King scaffold is preserved on `archive/jumpking-v0.3`.

The first seven sections follow the rubric directly. Read Sections 1–2 for scope and behaviour, Sections 3–5 for engineering decisions, Section 6 for the visual journey, and Section 7 for traceability. Sections 8–11 contain delivery, acceptance, submission and source-credit detail. Lecture concepts are applied where useful rather than repeated as definitions.

## Before submission

- Complete the cover fields: instructor, course/class, team, student names and IDs.
- Confirm every reused asset and script has an author and licence entry; the source-credit inventory is in Section 11.
- Add only genuine evidence. Five interviews cover mobile horror games generally; mockup sessions, device measurements and executed acceptance results remain unperformed.
- Record individual contributions and keep the AI declaration consistent with the course policy.
- Freeze the agreed baseline and maintain `CHANGELOG.md`; every later design change belongs in the Assignment 2 change log.

## Document state

Version 0.9, 5 November 2026. Android is the primary target, not a verified build. The leaderboard backend is specified, not deployed. iOS targets remain specified with no installation evidence. All application acceptance tests remain Not run. See [CHANGELOG.md](CHANGELOG.md) for revisions and [CHECKLIST.md](CHECKLIST.md) for unresolved submission inputs.

## Design revision 0.6

The report connects the course design process to product goals, research questions, an interaction-alternative assessment and hypothesis-based SWOT, impact–effort prioritisation, user stories, a low-fidelity wireframe, UI tokens/component states, and a planned formative/heuristic review.

The player-needs section also includes a small, sourced review of public feedback on another mobile horror game. This is secondary evidence, not interviews or feedback on our mockups.

`sections/06-design-method.tex` and `sections/06-design-evaluation.tex` are included by the UI section. The eye-closure mockup now specifies a minimal checking/safe-completion status for muted play with haptics off; FR-03/06/07, NFR-06 and AT-06b follow that clarification.

## Readability revision 0.7

The summary, player needs, game behavior and architecture now use shorter explanations. Source acknowledgements and supporting code notes are in `sections/09-credits.tex`. The core game rules are unchanged.

## Design expansion 0.8

Approved scope: three nights, parent and Shadow threats, flashlight, completed-night saves, local records/badges and an optional-to-use online guest leaderboard. Practice is Should. `02-expanded-game.tex` defines gameplay; `05-data-api.tex` defines local/remote contracts; `06-campaign-ui.tex` adds linked screen designs. AT-11–AT-16 cover the expanded scope. This is A01 design, not implemented gameplay or backend.

The build script prefers XeLaTeX to render Vietnamese names without requiring the pdfLaTeX T5 language package. Install Liberation Serif and a TeX distribution with latexmk/XeLaTeX.

## Review revision 0.9

Open `prototype/index.html` for the local screen walkthrough. It covers menu/night selection, two threat responses, a fair Shadow return, guest form errors, Pending/Retry and deletion response loss. It is simulated UI with no live gameplay/network. The PDF includes matching guest/recovery plates. Source `09-credits.tex` is unchanged.

Standard runs use the published `standard-v2` schedule and 48-dp input threshold. API examples, database checks and deployment/team plans are in the report. Face-to-face interviews are confirmed; date/recruitment and participant prototype results remain unrecorded.
