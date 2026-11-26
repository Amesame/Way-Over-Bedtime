# Assignment 1 — Way Over Bedtime

Report revision **1.2, 26 November 2026** defines three independently selectable nights. No earlier win is required; completion, badges and bests are separate records. Per-night objectives and leaderboard rules remain `standard-v4`.

**Implementation boundary:** Unity and the legacy browser walkthrough still apply sequential unlock checks. This report edit approves the new access policy; it does not implement it. The three minigames, illustrated UI, local storage and guest API already have implementation evidence. See the [development plan](../development-plan.md).

| Night | Minigame | Enemies |
|---|---|---|
| 1 | Fight Panda: reduce 60 HP to zero | Mother |
| 2 | Jumping Panda: pass 100 obstacles | Mother + Father |
| 3 | Panda Lane Runner: pass 50 rows | Mother + Father + Shadow |

Father pretends to leave and immediately rechecks. Music alone signals danger and encounter completion; sound is required. Hiding freezes the minigame, not the enemy soundtrack.

## Report source and build

The current report is maintained in [Aldine](https://aldine.sliderboo.io.vn/p/qeffo354eb). This directory mirrors its HCMUT class, cover, bibliography and LaTeX source. `report.pdf` is the compiled Aldine revision. Avoid replacing the live report with an older local template.

```sh
./build.sh
```

Use pdfLaTeX, latexmk and BibTeX with the class dependencies, including Vietnamese/T5 support, TikZ, natbib and minted. The code style loads minted, so local builds enable shell escape. On Aldine/Overleaf select `report.tex` and pdfLaTeX. The report uses local figures and `refs/reference.bib`. Aldine compiled the current revision successfully with no reported errors or warnings. This workstation's local build is blocked by missing `vntex.sty`; install the Vietnamese language package before building here.

- `sections/00-progress.tex`: dated implementation snapshot and remaining work.
- `sections/`, `diagrams/`: requirements, architecture, UI, data/API, acceptance and credits.
- [Production UI review](../ui-redesign/under-the-covers/quality/evidence/final/review/README.md): current illustrated UI and recorded Editor evidence. Older pixel plates retained in the report are labelled historical concepts.
- [Delivery](../ui-redesign/under-the-covers/delivery/README.md): APK identity and limitations. The delivered APK predates current audio Mix source changes.
- [Artwork](../../artwork/README.md): selected sprites, sources and Unity package.
- [Figma](figma/README.md), [presentation](presentation/README.md) and `prototype/index.html`: earlier design artifacts; their visuals and sequential-access behavior need reconciliation before using them to demonstrate revision 1.2.
- `interviews.md`: five anonymised genre-interview summaries, separate from prototype usability results.
- `CHECKLIST.md`, `CHANGELOG.md`, `SOURCES.md`: remaining submission work, revisions and provenance.

## Evidence limits

Android is the primary target. The Unity client, Android build and deployed API have recorded evidence; this does not complete every acceptance subcase. Physical-device input/audio, accessibility and performance checks, participant usability sessions and iOS Keychain/build verification remain open. Interview dates, recruitment and consent details still need confirmation. Keep actual authorship, licences and the AI declaration accurate.
