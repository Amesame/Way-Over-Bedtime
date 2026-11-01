# Submission checklist — Assignment 1

Status of version 0.4. Items are ordered by blocking risk. Nothing below is marked complete unless it exists in the repository.

## A. Blocking before submitting

- [ ] Fill the cover in `cover.tex`: instructor, course/class, team, student names and IDs. The PDF metadata author also says "details pending".
- [ ] Record authorship and licence for every reused asset and script in the Section 4.3 inventory; the source project names a friend as author and the team must not claim that work.
- [ ] Confirm the course's AI-declaration format and align the report declaration with it.
- [ ] Decide and record the iOS position: configuration is specified, but no macOS/Xcode or device is available, so no build or installation evidence exists.
- [ ] Build once from a clean checkout using `./docs/assignment-1/build.sh` and keep the resulting `report.pdf`.
- [ ] Verify that page count, table of contents, list of figures and list of tables match the final PDF after any text edit.

## B. Evidence that cannot be written in advance

- [ ] Measure the reference device (Xiaomi 14T Pro): frame timing, gesture latency, cold start, memory, battery, rotation and safe areas — AT-10.
- [ ] Execute AT-01 to AT-09 on a physical phone and record pass, fail or blocked per subcase with build and device.
- [ ] Capture screenshots or recordings for each executed test; store them with the evidence sheet.
- [ ] Optional: observe two or three classmates using the tutorial and record only genuine observations. The report currently claims no participant study; if one is run, add it and revise that statement.
- [ ] Record the Assignment 2 contribution of each member and keep the change log per iteration.

## C. Report polish

- [x] Figures: labels no longer sit on frame lines (architecture, state machine, data model).
- [x] Mockups: eyes-closed state redesigned; all copy sits inside the canvas and safe-area guide.
- [x] Lecture alignment: three-layer architecture mapping, quality pillars, impact/effort table, user stories, fidelity table.
- [ ] Proofread for leftover terminology from the earlier concept: search for "leaderboard", "platformer", "course", "jump".
- [ ] Check every figure and table is referenced in the text before it appears.
- [ ] Review the four "blocked" statements (iOS, measurements, user study, attribution) — each must stay true at submission time.
- [ ] If gameplay screenshots become available, add one to Section 6 and caption it as the built game, not as the layout mockup.

## D. Repository hygiene

- [ ] Commit the pending `MobileJumpKing/` Unity-settings changes separately, or revert them if unintended.
- [ ] Do not commit `docs/slide/` (lecture PDFs and a 96 MB archive); it is ignored.
- [ ] Keep the old concept on `archive/jumpking-v0.3`; do not merge it into `main`.
- [ ] After changing any `.tex`, regenerate `docs/assignment-1-source.zip` and rebuild `report.pdf`.
- [ ] Confirm `git lfs` is installed for anyone cloning, because the PDF and source archive are LFS objects.

## E. Presentation (6–8 minutes)

- [ ] Rehearse the A01 walkthrough: problem and genre decision, required scope and reuse boundary, one requirement traced end to end, static screens, roadmap and open evidence.
- [ ] Prepare answers for: why no leaderboard, why two-finger eye closure, what happens when the app is backgrounded during inspection, what is reused versus newly written.
- [ ] Keep the A02 demo separate; do not present mockups as executed gameplay.
