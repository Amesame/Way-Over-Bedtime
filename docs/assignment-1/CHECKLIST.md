# Submission checklist — version 0.9

## Before the A01 presentation/submission

- [ ] Confirm the course class and team name/number if required; instructor, course code, students and PDF author metadata are populated.
- [ ] Confirm authorship and licence of reused code, sprites, animation and audio; fill the actual credits. Refer to the reuse inventory, not a claim of original authorship.
- [ ] Check the AI declaration against the course's required format and record actual member contributions.
- [ ] Confirm platform commitments: Android is the primary target; iOS support is specified but unverified. Do not describe a target as an executed build.
- [ ] Review the HTTPS guest/leaderboard API and offline recovery design. Assignment 2 must implement and demonstrate the actual service; documentation alone does not establish integration credit.
- [ ] Review the proposed G1–G3 goals, D1–D5 tasks, UI tokens and closed-eye status as design decisions; do not mark planned studies as completed.
- [ ] Rehearse the linked PDF journey: menu → tutorial → playing → warning/hiding → pause → settings → results. These are static designs, not a playable demo.
- [ ] Review the final PDF on the presentation computer and check internal links in its viewer.
- [ ] Confirm the interview date, recruitment method and consent/permission to use anonymised responses; conduct mockup sessions D1–D5. The recorded interviews concern mobile horror games generally, not this design.

## A02 work, not fabricated A01 results

- [ ] Import/adapt the existing game on an implementation branch, preserving author/asset credits.
- [ ] Implement the Must requirements and run every AT-01–AT-16 subcase; record Pass/Fail/Blocked, device, build and evidence.
- [ ] Measure frame timing, latency, startup, memory, layout and accessibility on the Xiaomi 14T Pro; test minimum-platform coverage separately.
- [ ] Record the actual iOS build/install status when hardware is available.
- [ ] Keep implementation changes, defect evidence and each member's contribution history.

## Packaging after any document edit

- [ ] Run `./build.sh`; resolve errors, undefined references and visible layout collisions.
- [ ] Review updated diagram pages and paired mockup pages at readable zoom.
- [ ] Regenerate `../assignment-1-source.zip` without auxiliary build files.
- [ ] Extract the archive to an empty directory and build it independently.
- [ ] Keep the retired scaffold on its archive branch; do not merge it into `main`.

Detailed procedures belong in the report appendices; this checklist tracks missing inputs and delivery work rather than duplicating every test.

## Review follow-up (v0.9)

- [ ] Record actual interview date/recruitment if the team can confirm them.
- [ ] Carry out the planned prototype sessions; store original comments and changes.
- [ ] Review the assigned A02 owners weekly and record actual commits separately.
- [ ] Implement and validate the service and Unity rules; the HTML screen checks do not satisfy game/backend acceptance.
