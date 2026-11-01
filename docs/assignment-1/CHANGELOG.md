# Changelog — Assignment 1 specification

All entries describe changes to the specification and its LaTeX source. The game, backend and acceptance tests remain unimplemented; no entry claims a passing test or a measured result.

## Version 0.3 — 1 November 2026

Submission review. Scope decisions confirmed: the online leaderboard is required, the reference performance device is selected, and the hosting platform is selected.

### Scope and requirements

- Added: online leaderboard promoted to **Must** throughout the document. FR-10 now covers consent, anonymous identity, immutable result submission, per-version top-20 ordering, cache/offline behaviour, bounded retry and player-initiated deletion. FR-11 (mirrored controls, haptics) remains Should; cosmetic skins and a second course remain Could.
- Added: use-case specifications UC-04 (finish a course) and UC-07 (view or submit leaderboard) aligned with atomic completion and idempotent submission.
- Changed: FR-07 defines summit completion as one atomic commit that writes the immutable result, bounded history, course/physics personal best, current-result pointer and clears the active run; a failed commit stays paused with an explicit pending result and cannot enable submission.
- Changed: FR-01 distinguishes Continue (active run, paused), Results (completed run) and replacement (confirmed through S8); New Game commits before entering gameplay.
- Changed: FR-06 states a concrete persistence contract — capture at most every 4 active seconds, durable validated commit within 1 wall-clock second on healthy storage, maximum 5 active seconds of sudden-kill loss, visible warning when the budget is missed, and no reliance on OS exit callbacks.
- Changed: objectives, success conditions and priorities now state the committed product rather than asking whether the leaderboard should be promoted.

### Evidence and problem analysis

- Added: competitor comparison table covering input, commitment, failure, persistence, comparison and presentation, separating cited facts from this project's decisions.
- Added: explicit evidence boundaries — no interviews, surveys or usability sessions were conducted; personas are stated hypotheses; validation is specification-driven through deterministic acceptance clauses.
- Changed: desk-research conclusions no longer promise a planned participant study and no longer describe results that do not exist.
- Removed: six-participant interview/usability protocol, recruitment steps, planned five-of-six success target and the planned elicitation-artefact table.

### Architecture, data and API

- Added: required-service deployment topology — Node.js/Express API, PostgreSQL and an Oracle Cloud Infrastructure Always Free VM (24 GB RAM); health endpoint, migrations and operating instructions are part of the delivery.
- Added: operations, delivery and acknowledgement rules for lost responses, deletion receipts (30-day hash-only tombstone), durable outbox identity binding, cancellation semantics and conflict handling.
- Added: startup candidate-selection rules for primary, backup and temporary files, including precedence of a structurally valid future-schema envelope over older compatible files.
- Added: canonical persistence contract for tutorial flag, active run, completion, history trimming, personal-best tuple and the current-result pointer.
- Changed: sequence diagrams separate warm foreground return from cold launch, add save-failure branches, and show consent, durable enqueue, acknowledgement and deletion flows.
- Changed: state diagram distinguishes completion-pending, durable completion, save failure and recovery states, and no longer assumes `save and exit` always succeeds.
- Changed: data dictionary, JSON example and ERD now agree on `personalBests` placement and keying, settings relationship, remote profile/run cardinality and runtime versus compile-time dependencies.
- Changed: API paths are relative to a host-only HTTPS origin; retry accounting is stated as three total requests with two inter-attempt delays.
- Fixed: `example.invalid` with an embedded `/v1` path, which previously risked duplicated version segments.

### UI and prototype

- Added: linked variants for loading, empty, offline, server-error, pending-upload, unreadable-save, incompatible-save, recovered-backup and write-failure states.
- Added: separate confirmations for new run, save reset, online-profile deletion and leave-without-saving, each returning to its initiating context.
- Added: separate Settings instances for menu and pause origins; explicit review links into Results, ranking states and S9.
- Added: original vector art direction — layered tower, mountains, moon, summit flag and climber — replacing the previous placeholder geometry.
- Changed: prototype copy no longer implies simulated retry, upload, deletion or retry success; review-only links are labelled.
- Removed: shared “Start a new run?” page wrongly standing in for unrelated destructive actions, and the ambiguous Settings return destination.

### Document and delivery

- Added: executive summary, presentation-standard statement, revision record and a completed AI-assistance declaration.
- Added: A01 presentation walkthrough separated from the later A02 application demonstration.
- Changed: reference device recorded as Xiaomi 14T Pro (Dimensity 9300+, 12 GB physical RAM, 512 GB, Android 16/API 36, HyperOS 3.0.303.0.WNNMIXM.C07); measurement protocol records display, storage and thermal state on the day of testing.
- Changed: roadmap includes mandatory backend provisioning from Week 1 and mandatory integration by Week 5; usability-study and participant-session items removed.
- Changed: references corrected to the supplied rubric file and the current assignment wording.
- Changed: cover and document control to Version 0.3, November 2026; HCMUT format and logo provenance retained from 0.2.

## Unresolved external inputs

These are not design decisions and are not presented in the report as settled facts:

- Team, class, instructor and student identifiers remain placeholders in `cover.tex`.
- Member responsibilities and the actual A02 submission date are not recorded.
- Device measurements, staging load results and acceptance-test outcomes do not yet exist; all catalogue entries remain Not run.
- The production domain, TLS certificate and final VM region/shape are supplied at deployment and recorded with the load evidence.
