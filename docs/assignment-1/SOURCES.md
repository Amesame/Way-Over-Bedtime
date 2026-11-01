# HCMUT formatting and logo sources

Revision: 0.4, 1 November 2026. Formatting references and logo provenance are inherited from version 0.2.

## Presentation references

- [HCMUT Report Template by hoang-himself](https://www.overleaf.com/latex/templates/hcmut-report-template/mkwzqtzmkzdj), LPPL 1.3c. The author identifies this as an **unofficial** HCMUT template. Its English institutional cover, faculty heading and academic page layout informed this revision.
- [template_HCMUT by Chìu Tuấn Bình](https://www.overleaf.com/latex/templates/template-hcmut/vwfqjwvrhfxq), CC BY 4.0. Consulted for course-report cover conventions, the small logo beside institutional headers, and course/page footers.

The report's `cover.tex` and preamble are original implementations of those presentation conventions; no third-party class or template source was copied. This is an HCMUT course-report style, not a claim of compliance with a universal university thesis standard. No Mobile Development-specific mandatory template was supplied. Computer Science and Engineering is the provisional faculty; edit the cover and header if the course uses a different designation.

## University logo

- [HCMUT brand identity page](https://stagging.hcmut.edu.vn/gioi-thieu/nhan-dien-thuong-hieu), on the university's `hcmut.edu.vn` domain.
- Downloaded standard logo: [original PNG](https://stagging.hcmut.edu.vn/assets/logo.png).
- Local copy: `assets/hcmut-logo.png`.
- Retrieved: 30 October 2026.
- SHA-256: `6a05557ba2c7b709cffbbe6e0daad0ad0b83da27894c1334827b8d546b8fbb67`.

The logo is included unchanged, preserving its proportions and colors, on a white page. Ownership remains with HCMUT; inclusion does not imply endorsement of the game. The university page identifies a standard logo for light backgrounds and a separate white-bordered variant for dark backgrounds.

## Layout choices in this revision

A4; 12 pt Times-style body type; 1.15 line spacing; 25 mm left / 21 mm right margins; 30 mm top / 25 mm bottom margins; university/faculty header and page-count footer. These are explicit layout choices inspired by course-report examples, not an assertion that these exact measurements are an official requirement.

Version 0.4 replaces the inherited diagram set with six authored TikZ figures: layered architecture, use cases, night state machine, game data, navigation and three sequences (attack, inspection, lifecycle). Section 6 contains linked vector mockups for S1--S6 with secondary states. All artwork is original vector geometry authored for this report; the bedroom, character and audio assets belong to the reused Unity project and are credited separately.
