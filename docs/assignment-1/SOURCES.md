# HCMUT formatting and logo sources

Revision 1.2, 26 November 2026. The current report mirrors the user-maintained Aldine project: `hcmut-report.cls`, `codespace.sty`, institutional cover and `refs/reference.bib` are preserved. This class uses 12 pt A4, Vietnamese/T5 support and natbib under pdfLaTeX. Earlier layout notes below describe historical revisions, not the current typesetting. Template authorship/licence confirmation remains part of the submission checklist.

## Presentation references

- [HCMUT Report Template by hoang-himself](https://www.overleaf.com/latex/templates/hcmut-report-template/mkwzqtzmkzdj), LPPL 1.3c. The author identifies this as an **unofficial** HCMUT template. Its English institutional cover, faculty heading and academic page layout informed this revision.
- [template_HCMUT by Chìu Tuấn Bình](https://www.overleaf.com/latex/templates/template-hcmut/vwfqjwvrhfxq), CC BY 4.0. Consulted for course-report cover conventions, the small logo beside institutional headers, and course/page footers.

The earlier report's `cover.tex` and preamble implemented those presentation conventions locally. The current report instead uses the class and style already present in the user's Aldine project. This is an HCMUT course-report style, not a claim of compliance with a universal university thesis standard. No Mobile Development-specific mandatory template was supplied. Computer Science and Engineering is the provisional faculty; edit the cover and header if the course uses a different designation.

## University logo

- [HCMUT brand identity page](https://stagging.hcmut.edu.vn/gioi-thieu/nhan-dien-thuong-hieu), on the university's `hcmut.edu.vn` domain.
- Downloaded standard logo: [original PNG](https://stagging.hcmut.edu.vn/assets/logo.png).
- Earlier downloaded copy: `assets/hcmut-logo.png`.
- Current class uses `graphics/hcmut.png`, extracted from the logo embedded in the Aldine PDF. Its rendered pixels and 300-DPI physical scale are preserved; the original remote PNG bytes are not available through the text-only MCP connector.
- Retrieved: 30 October 2026.
- SHA-256: `6a05557ba2c7b709cffbbe6e0daad0ad0b83da27894c1334827b8d546b8fbb67`.

The logo is included unchanged, preserving its proportions and colors, on a white page. Ownership remains with HCMUT; inclusion does not imply endorsement of the game. The university page identifies a standard logo for light backgrounds and a separate white-bordered variant for dark backgrounds.

## Historical layout — version 0.9

Version 0.9 uses A4 with 11 pt Times-style body text, 1.08 leading, 24/22 mm side margins and 27/24 mm top/bottom margins. Heading hierarchy, compact table padding and section-level contents support scanning. Original-size mockups are paired where they fit; the document does not compress whole pages into unreadable thumbnails.

Eight TikZ diagrams cover architecture, use cases, state, data, navigation and three sequences. Linked vector mockups show S1–S6 and secondary states; all are authored illustrations, not screenshots of an implemented mobile application. The institutional format is a presentation choice, not a claim of course-mandated typography.

## Pixel mockup assets — 9 November 2026

The historical pixel mockups replaced the earlier coloured vector plates with captures from the local browser design model. `assets/pixel-sprites.json` contains the authored black/white grid patterns for Panda, Mother, Father and Shadow; `prototype/index.html` embeds the same grids for offline use. `prototype/capture_mockups.py` exports `assets/mockups/*.png`. These are design illustrations, not a deployed Unity game. No third-party character images or decorative pixel-font files are included. The unchanged HCMUT logo keeps its official colours.
