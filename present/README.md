# Assignment 1 - design 1.1

1. `Way_Over_Bedtime_Assignment1.pptx`: 26 main English slides and one team appendix. Text, phone screens, characters and diagrams are editable native PowerPoint shapes. Vietnamese speaker notes are embedded.
2. `Way_Over_Bedtime_Assignment1.pdf`: viewing copy exported from the same 27-slide deck.
3. `Way_Over_Bedtime_Speaker_Notes_VI.md`: the same Vietnamese notes as text.
4. `../docs/assignment-1/prototype/index.html`: clickable screen walkthrough, not live gameplay or a backend.

## 1. Design scope

Night 1 is Fight Panda with Mother. Night 2 is Jumping Panda with Mother and Father's fake departure/recheck. Night 3 is Panda Lane Runner with all three enemies: three lanes, 50 safe rows, fixed speed and Left / Right taps. Course `lane-v1` blocks Left, Centre, Right cyclically every 3 s; two lanes stay open. Design 1.1 uses `standard-v4`; older records stay labeled outside the current leaderboard.

Music replaces gameplay warning overlays and threat haptics. Each encounter has a 4 s `MusicLeadIn`: Mother's low repeated motif, Father's unresolved lower motif or Shadow's rising dissonance. Father's motif continues through the 5 s first check, 1 s fake departure and immediate 3 s recheck, with no new cue or early all-clear. Normal music resumes only after the whole encounter succeeds. Hiding the phone affects minigame audio, never enemy music. Pause or audio-focus loss freezes cue position and phase together, including the 3 s preparation; resume continues from that position and a final outcome stops the cue once.

Setup, tutorial and settings state: "Sound on - music cues are required". Music volume controls cue audibility. This is a deliberate hearing-accessibility tradeoff, not equivalent muted-play support; contrast, large controls and layout accessibility remain. Optional hit, phone-move or defeat haptics do not signal threats. Slide 14 teaches motifs instead of showing a gameplay warning; acceptance covers the sound requirement and synchronized cue resume.

This is design documentation. No Unity, server, device-performance or participant-test results are claimed. Five reported face-to-face interviews concerned the genre, not a playtest of this game; dates and recruitment remain unrecorded.

## 2. Reproduce the files

Use Python 3 with `python-pptx` installed:

```sh
python present/generate_slides.py
```

This writes the editable PPTX and both forms of Vietnamese notes. To export the same deck to PDF, install LibreOffice or ONLYOFFICE's `x2t` converter and run:

```sh
python present/generate_slides.py --pdf
```

The exporter prefers `libreoffice`/`soffice` on PATH, then `/opt/onlyoffice/desktopeditors/converter/x2t`. Rendering requires a working installation, including its fonts. The deck uses Carlito on white backgrounds with dark navy text and dark teal/amber accents. Flat panels have no left bars or drop shadows. A roadmap and numbered section headers guide the talk. The PDF is a viewing copy, not the editing source. Count slides using PowerPoint or the PPTX ZIP structure; some text readers omit slides.

## 3. Visual provenance

All deck illustrations are authored vector shapes generated in `generate_slides.py`. The HCMUT logo is loaded from `docs/assignment-1/assets/hcmut-logo.png` and appears at the top right of every slide. All game illustrations remain editable vector shapes. The unused legacy image pointers are removed. Any external assets introduced during implementation still require license review and attribution; they must not be described as team-authored.

## Visual update — 6 November 2026

Five numbered parts: 1. Idea and players; 2. How the game works; 3. Screens and sound; 4. App design; 5. Review and next steps. Game design 1.1 / standard-v4 is unchanged.
