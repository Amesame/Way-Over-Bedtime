# Changelog — Way Over Bedtime specification

Entries record design and report revisions. Current implementation progress and recorded checks are tracked in the [development plan](../development-plan.md).

## Assignment 1 report presentation pass, 26 November 2026

- Reorganised the report around player needs, gameplay, interface design, architecture, data and API, quality requirements and evaluation.
- Removed implementation snapshots, build identities, test-run counts and operational delivery history from the report.
- Included ten illustrated Unity interface figures and clarified the result submission sequence.
- Applied the author's report-writing instructions and preserved the live instruction comment exactly. The compiled report has 36 pages.

## Version 1.2 — free night selection and progress reconciliation — 26 November 2026

- Approved Night 1/2/3 selection from first launch, including offline and legacy/recovered profiles. Completion, badges and bests no longer determine playability. The campaign requires all three distinct wins in any order.
- Updated requirements, use cases, save-data contract, S7/navigation/data diagrams and AT-01/11/13. Kept the per-night `standard-v4` objectives, threats, courses and score-validation rules.
- Updated the current report through Aldine MCP, preserving its HCMUT class, cover and bibliography. Mirrored that authoritative source and compiled PDF locally.
- Reconciled implementation claims with the three Unity night scenes, illustrated Under the Covers UI, local persistence, guest service/client, Android Keystore, current Mix source, recorded tests and delivered APK identity. Earlier pixel plates are labelled historical concepts.
- Explicitly left Unity/browser unlock logic unchanged at the user's request. Free selection is approved design with implementation pending. The existing APK predates current Mix source; handset acceptance, participant sessions and iOS Keychain remain open.

## Pixel UI and presentation update — 9 November 2026

- Kept design 1.1 / standard-v4 rules, interview evidence and the AI declaration unchanged.
- Used black/white pixel characters, grayscale panels, readable monospace text and square controls in the browser, report mockups and slide illustrations.
- Added reproducible screen captures and sprite grid source. Kept reviewer simulation controls outside the game UI; fixed the cached offline board to show its saved entries.
- Added a concrete player situation, technology alternatives/costs and a one-minute prototype route.
- Added one UI slide (23 total), keeping the five-part presentation structure, logo, page numbers and Vietnamese notes. Screenshot plates replace the earlier coloured vector mockups.

## Visual update — 6 November 2026

- Kept design 1.1 and standard-v4 game rules unchanged.
- Changed the report body/headings to a readable sans-serif style, stronger heading colour and clearer section rules; kept game mockup colours separate from document styling.
- Rebuilt slides for projection with white backgrounds, dark text, Carlito type, flat panels without decorative left bars, a five-part numbered roadmap and simpler English.
- Restored the HCMUT logo on every slide, retained page numbers and Vietnamese speaker notes.

## Version 1.1 - simpler Night 3

- Replaced the puzzle with Panda Lane Runner: three lanes, left/right taps, fixed speed and victory after 50 safely passed rows. Night 1/2, enemies and music-only cues are unchanged.
- Removed puzzle-only state/API fields and moved the current leaderboard profile to `standard-v4`. Replaced existing report/slide content without adding sections or slides.

## Version 1.0 - three minigames

- Replaced Panda combat on every night: Night 1 Fight Panda/Mother; Night 2 Jumping Panda/Mother+Father, 100 points; Night 3 Bomb Flags/Mother+Father+Shadow.
- Added Father's fake departure and immediate recheck; defined minigame freeze and per-night result validation under `standard-v3`.
- Replaced visual/haptic threat alerts with music-only lead-ins and full-encounter resolution; removed muted-play equivalence and made sound required.
- Replaced existing report/slides content rather than adding chapters or slides. Removed the earlier external-game reference and source-review inventory; actual asset ownership still requires accurate credits.

## Diagram and numbering fixes

- Separated overlapping diagram labels and sequence messages.
- Used short hyphens in report text and continuous section numbering for delivery and credits.

## Readability and module diagrams

- Shortened explanations and simplified wording while keeping the requirements, planned checks and evidence limits.
- Added campaign, Practice and Shadow flow diagrams. Gameplay and API contracts are unchanged.

## Report concision

- Removed the report reading guide and repetitive explanations of assignment deliverables; retained the technical acceptance and evidence boundaries.

## Interview evidence update

- Replaced the previously generated example responses with anonymised summaries of the five interviews supplied in the spreadsheet; linked the actual responses to design questions and existing requirements.
- Documented conflicting save and control preferences and the absence of interview method, date and mockup-task evidence. No gameplay requirement was changed.

## Research evidence update — 5 November 2026

- Added three traceable public player reviews of another mobile horror game and linked their concerns to existing design decisions and evaluation tasks.
- The reviews are secondary evidence, not interviews, participant studies or validation of this game's mockups; no game requirements were changed.

## Version 0.9 — 5 November 2026

Design-review fixes; AI/source disclosure left unchanged at the user's request.

- Preserved earned Shadow beam progress and remaining time on pause; added the late-interruption boundary case and fresh arming during preparation.
- Replaced random Standard approach intervals with published cyclic profiles (`standard-v2`); changed input distance to 48 logical dp with density tests.
- Aligned C3/C7 ownership, component and sequence diagrams, result save and network ordering.
- Added guest loss limits, 24-hour deletion retry receipts, JSON examples, database constraints and a concrete service/release plan.
- Added a browser screen walkthrough, guest/pending/deletion PDF plates, updated Menu links, internal design-review records and accessibility limits. Screen checks are not Unity/device/backend tests or participant findings.
- Recorded the user's confirmation of face-to-face interviews; dates and recruitment remain unrecorded. Allocated future work evenly to the three named members with cross-review.

## Version 0.8 — 5 November 2026

Approved design expansion, with no implementation or device-test claims.

- Three nights, an unlock/replay flow, Shadow/flashlight defence and a threat scheduler with no overlapping attacks.
- Completed-night progress, history/bests and two defined badges; no unfinished-night/cloud save.
- A real guest leaderboard service design: HTTPS API, relational model, stable run IDs, explicit submission, offline cache/queue, secure token storage and remote deletion. Basic validation is not presented as complete anti-cheat.
- Practice is Should; further timed badges and content stay Could.
- Updated components C6–C8, state/navigation/data diagrams, screen plates S7–S9, contracts, quality/privacy scope, traceability and AT-11–AT-16. All tests remain planned.
- Existing interview evidence is preserved; the new design still requires user review, balance and device validation.

## Version 0.7 — 4 November 2026

- Rewrote the executive summary around the team's mobile game design and A01 deliverables.
- Moved the existing-game source disclosure, code-review notes, asset inventory and AI declaration to a dedicated credits appendix; retained original-source attribution rather than claiming reference code/art as newly authored.
- Replaced source-correction discussion in the player-needs section with a player need → design decision table.
- Rewrote functional requirements in simpler English and shorter paragraphs, preserving health, timing, gesture and safety rules.
- Simplified architecture explanations, section titles and recurring technical wording. No new user-study or device results are claimed.

## Version 0.6 — 4 November 2026

Design-stage alignment with the supplied Chapter 1/2 and full lecture decks. This revision does not require or claim an implemented game or executed user/device tests.

- Distinguished A01 design-review deliverables from A02 APK, measurements and executed acceptance evidence.
- Added product goals G1–G3 and proposed formative thresholds, three quality pillars, research questions, interaction alternatives and a hypothesis-based SWOT; no competitor or participant findings are fabricated.
- Added impact–effort reasoning and five user stories linked to existing requirements/use cases.
- Added an authored low-fidelity bedroom wireframe, fidelity boundaries, information hierarchy, UI tokens, component states and an implementation handoff.
- Added a five-person formative evaluation plan, tasks D1–D5, a heuristic-review checklist and a design-revision record. Touch tasks remain pending a suitable prototype.
- Clarified the muted/haptics-off inspection design: retain a minimal checking/safe-completion text overlay while room/phone visuals remain blacked out. Removed debug contact/timer annotations from the safe-eye mockup; aligned FR-03/06/07, NFR-06 and AT-06b. Encounter timings, health and gesture rules are unchanged.
- Added local lecture references, design traceability and an A01 document-review checklist. No claim is made that an offline internal API satisfies remote-backend grading criteria.

## Version 0.5 — 3 November 2026

Editorial consolidation; gameplay scope and acceptance identifiers retained.

- Replaced multi-page document-control prose with a concise executive summary and reading guide.
- Removed separate figure/table lists and restricted contents to major sections.
- Consolidated repeated scope, lecture terminology, disclaimer and revision-history material.
- Separated normative requirements from detailed acceptance procedures.
- Grouped related mockups and shortened their captions without reducing the original drawing scale.
- Retuned body typography, heading spacing, table padding and page breaks for readable A4 output.
- Updated the submission checklist to distinguish A01 inputs from A02 implementation evidence.
- Removed duplicated SWOT/impact–effort summaries, separate user-story prose, the repeated rubric-location table and the redundant JSON example; retained the requirement IDs, data schema and acceptance boundaries.
- Redrew sequence message lanes, separated state-transition labels and simplified navigation to primary routes with explicit return rules in the caption.
- Verified the compiled PDF at 30 physical pages (previously 57), with 79 valid links and no overfull/underfull layout warnings. The installed TeX distribution still reports a package/kernel release-date warning; compilation succeeds.

## Version 0.4.1 — 1 November 2026

Layout and guidance pass after review of the rendered PDF and the course slides.

### Fixed

- Architecture figure: removed redundant labels that crossed the device-boundary line, moved the remaining interface labels off the component edges, and stopped arrows from starting inside component boxes.
- Data model: save and load annotations moved into a single legend; arrows now start and end outside the entity boxes; the backup relationship label no longer overlaps the primary file.
- State machine: `start` label no longer touches the Playing box; `5 s safe`, `any unsafe frame`, `parent leaves` and the terminal-latch note were repositioned; pause and resume arrows stop at the box borders.
- Eyes-closed mockup rebuilt: contact rings, safe-frame chip, inspection status, remaining time and the audio/haptic/visual cue strip now sit inside the safe-area guide; no copy is clipped.
- All diagrams now place inline with their section text, removing the half-empty float pages.
- Spacing after the new tables corrected.

### Added

- Idea-initiation table (problem, users, category, unique selling point, MVP boundary).
- Positioning assessment table (strengths, weaknesses, opportunities, threats) labelled as a reasoned assessment.
- Impact/effort scope table and six user stories linked to requirements and acceptance tests.
- Quality-pillar table (user experience, security and privacy, product goals).
- Three-layer architecture mapping to presentation, business logic and data.
- Wireframe/mockup/prototype fidelity table.
- `CHECKLIST.md` with the remaining submission, evidence, hygiene and presentation work.

## Version 0.4 — 1 November 2026

Rebuild of the mobile adaptation after the project switched from the platformer concept to the existing *Way Over Bedtime* game. The ranking and backend scope was removed for genre and product reasons.

### Added

- Executive summary, expanded document control and a professional AI-assistance declaration.
- Earlier source-review notes were included at this stage; they are removed from the current baseline, which now defines its own three-minigame contract.
- Genre and scope rationale: no accounts, remote data or leaderboards, because ranking rewards exposing the phone during inspection, interrupts suspense and requires personal-data handling the product does not need.
- Eight authored TikZ figures replacing the stacked text boxes: layered component architecture, use-case diagram with actors and a system boundary, night state machine, data model, navigation graph, and three sequence diagrams (attack, inspection, lifecycle).
- Fourteen linked vector mockups for S1–S6 and their secondary states (loading failure, warning, unsafe and safe inspection, pause preparation, settings failure, jumpscare, defeat) sharing one bedroom art macro.
- Architecture: six named components with boundaries, reuse inventory with per-item decisions and a technology tradeoff table.
- Data section: entity constraints, preference file example, component interface contracts with rejection reasons, and a failure-handling matrix.
- Acceptance catalogue rewritten with lettered subcases covering boundary values (79/80/81 px), cooldown edges (0.99/1.00 s), per-frame inspection evaluation, terminal-latch checks and lifecycle cases.
- Roadmap with responsibility areas, exit evidence and a risk table; submission checklist and separate A01/A02 demonstration scripts.
- Reference device (Xiaomi 14T Pro, Dimensity 9300+, 12 GB + 6 GB virtual RAM, 512 GB, Android 16/API 36) and measurement protocol.
- Recorded decisions CH-001–CH-008.

### Changed

- Report title, cover, PDF metadata and headings now describe the stealth microgame rather than the platformer.
- Functional requirements rewritten as FR-01–FR-09 with explicit rejection rules, idempotence, precedence and terminal behaviour.
- Configuration baseline centralises health, cooldown, parent interval, warning, inspection, defeat delay, swipe threshold and resume preparation.
- Use cases UC-01–UC-05 rewritten to match the gesture set, safety condition and lifecycle.
- Quality requirements reworked into measurable targets with verification methods and named coverage gaps (iOS hardware unavailable).
- Traceability matrix rebuilt: every FR maps to origin, use case, screens, components and test; every NFR maps to components and verification.
- Roadmap and risk table replace the previous week-by-week task list; early milestones now produce partial evidence only for named subcases.
- README, `SOURCES.md` and `docs/development-plan.md` rewritten for the new product and build state.

### Removed

- Online leaderboard, anonymous profiles, ranking API, PostgreSQL service, outbox, deletion and all related architecture, data, UI and acceptance content.
- Mid-night save, snapshot generations, backup recovery of a live run, save-recovery screen and its failure states.
- Course, platform, jump, fall, checkpoint and result-history requirements from the earlier concept.
- Interview plan and the six-participant usability protocol; no study is conducted or claimed.
- Draft language that deferred decisions to an unperformed instructor consultation or asked the reader to promote scope.

## Unresolved external inputs

- Cover fields: instructor, class, team, student names and student IDs.
- Authorship and licence confirmation for each reused asset and script.
- macOS/Xcode hardware and an iOS device for installation evidence.
- Device measurements, executed acceptance results and any optional participant feedback.
