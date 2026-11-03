# Assignment 1 — Way Over Bedtime (Mobile Development)

Version 0.4.1 is the consolidated specification for the mobile adaptation of the friend-authored Unity game (`WWWatsun/Way-Over-Bedtime`), built from the supplied `docs/mobile_game_spec.md` and `docs/WayOverBedtimeSpec.pdf`. It replaces the earlier platformer draft and covers the phone-in-hand gesture set, reuse boundary and corrections, Android/iOS targets, architecture, data contracts, UI prototype, traceability and the Assignment 2 acceptance plan.

## Build

From this directory, run the provided script:

```sh
./build.sh
```

It uses `latexmk` when available and falls back to Tectonic; both compile the same source. The equivalent explicit command is `latexmk -pdf -interaction=nonstopmode -halt-on-error report.tex`. For Overleaf, upload the whole directory, select `report.tex` as the main document and use pdfLaTeX. All diagrams, mockups and the logo are local; no BibTeX step is required.

Open `report.pdf` in a viewer that supports internal links. Section 6 is a static navigation prototype: it shows screens and routes but does not execute gestures, timing, audio or persistence.

## Content

- `report.tex` — preamble, document control, executive summary, assembly order.
- `sections/01-problem.tex` … `08-delivery.tex` — sections 1–7 and the appendices.
- `diagrams/` — TikZ architecture, use-case, state, sequence, data and navigation figures.
- `assets/hcmut-logo.png` — institutional logo, provenance in `SOURCES.md`.
- `CHECKLIST.md` — outstanding submission, evidence and presentation work.

The repository's `main` branch contains documentation only. The reused game lives in `WWWatsun/Way-Over-Bedtime`; the retired Jump King scaffold is preserved on `archive/jumpking-v0.3`.

Lecture terminology from the course slides is reflected in the report: the three-layer mapping (Section 4.1), the quality pillars (Section 3.1), impact/effort scope decisions and user stories (Sections 2.3–2.4), and the wireframe/mockup/prototype distinction (Section 6).

## Before submission

- Complete the cover fields: instructor, course/class, team, student names and IDs.
- Confirm every reused asset and script has an author and licence entry; the reuse inventory is in Section 4.3.
- Add only genuine evidence. Device measurements, executed acceptance results and participant studies are currently unperformed and must not be presented otherwise.
- Record individual contributions and keep the AI declaration consistent with the course policy.
- Freeze the agreed baseline and maintain `CHANGELOG.md`; every later design change belongs in the Assignment 2 change log.

## Document state

Version 0.4.1, 1 November 2026. Android is the demonstrated platform; iOS configuration is specified but installation evidence requires macOS/Xcode hardware that the team does not currently have. No acceptance test in the catalogue has been executed. Changes from the inherited draft are listed in [CHANGELOG.md](CHANGELOG.md).
