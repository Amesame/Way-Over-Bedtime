# Assignment 1 — Way Over Bedtime (Mobile Development)

Version 0.5 is a concise specification of the mobile adaptation of `WWWatsun/Way-Over-Bedtime`, based on `docs/mobile_game_spec.md`, `docs/WayOverBedtimeSpec.pdf` and the course rubric. It preserves the gameplay contract while removing repeated explanations and separating design decisions from detailed acceptance checks.

## Build

From this directory, run the provided script:

```sh
./build.sh
```

It uses `latexmk` when available and falls back to Tectonic; both compile the same source. The equivalent explicit command is `latexmk -pdf -interaction=nonstopmode -halt-on-error report.tex`. For Overleaf, upload the whole directory, select `report.tex` as the main document and use pdfLaTeX. All diagrams, mockups and the logo are local; no BibTeX step is required.

Open `report.pdf` in a viewer that supports internal links. Section 6 is a static navigation prototype: it shows screens and routes but does not execute gestures, timing, audio or persistence.

## Content

- `report.tex` — typography, one-page executive summary, section-level contents and assembly order.
- `sections/01-problem.tex` … `08-delivery.tex` — sections 1–7 and the appendices.
- `diagrams/` — TikZ architecture, use-case, state, sequence, data and navigation figures.
- `assets/hcmut-logo.png` — institutional logo, provenance in `SOURCES.md`.
- `CHECKLIST.md` — outstanding submission, evidence and presentation work.

The repository's `main` branch contains documentation only. The reused game lives in `WWWatsun/Way-Over-Bedtime`; the retired Jump King scaffold is preserved on `archive/jumpking-v0.3`.

The seven numbered sections follow the rubric directly. Read Sections 1–2 for scope and behaviour, Sections 3–5 for engineering decisions, Section 6 for the visual journey, and Section 7 for traceability. The appendices contain delivery and acceptance detail. Lecture concepts are applied where useful rather than repeated as definitions.

## Before submission

- Complete the cover fields: instructor, course/class, team, student names and IDs.
- Confirm every reused asset and script has an author and licence entry; the reuse inventory is in Section 4.2.
- Add only genuine evidence. Device measurements, executed acceptance results and participant studies are currently unperformed and must not be presented otherwise.
- Record individual contributions and keep the AI declaration consistent with the course policy.
- Freeze the agreed baseline and maintain `CHANGELOG.md`; every later design change belongs in the Assignment 2 change log.

## Document state

Version 0.5, 3 November 2026. Android is the primary target, not a verified build. iOS targets remain specified with no installation evidence. All application acceptance tests remain Not run. See [CHANGELOG.md](CHANGELOG.md) for revisions and [CHECKLIST.md](CHECKLIST.md) for unresolved submission inputs.
