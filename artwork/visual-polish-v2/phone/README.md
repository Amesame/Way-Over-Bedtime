# Approved painted phone — final artwork

The user's approved original hands/paint are retained. The rejected vector phone is not used. No Unity integration or runtime changes.

## Use these exports

- `final/phone-idle.png`: transparent resting phone, native1672×941.
- `final/left/` and `final/right/`: seven press/release beats per side. Rest endpoints intentionally repeat; this is local deformation of the approved painting, not fourteen newly painted poses.
- `final/phone-source.ora`: original painting and separately editable device details.
- `final/previews/phone-with-game-art.png`: filled-screen artwork study, not runtime.
- `final/previews/left-press-macro.gif`, `right-press-macro.gif`: enlarged thumb motion.
- `final/previews/left-press-full.gif`, `right-press-full.gif`: normal-phone interaction previews.
- `device/`: camera/earpiece, shell controls, rim accents, back-edge layers and hardware SVG.
- `thumb-motion/`: local motion masks, repair patches and per-state editable sources.

The exact approved input is preserved under `source/approved-phone.png`. Only protected-screen alpha registration is cleaned; the painted hands are not redrawn or globally filtered. Device shape/material and physical Home ring remain from the original painting. Thumb-tip displacement is approximately4.4 nativepixels; the other hand and phone stay fixed. Transparent screen content is intentionally supplied separately from the phone template.

## Verification

`python3 docs/visual-polish-v2/tools/audit_original_phone.py` passed after the last code change: source hash unchanged, original painted hand pixels preserved at rest,14 full-frame interaction exports/10 distinct local deformations, changes confined to per-thumb masks, opposite hand/device fixed, protected glass transparent,12 valid OpenRaster documents/52 layers and syntax checks for4 scripts. Report: `final/audit.json`.

Reproduce with `detail_original_phone.py`, `animate_original_thumbs.py`, `compose_original_phone.py` in `docs/visual-polish-v2/tools/`, then run the audit. Generators overwrite their own derived exports; keep manual edits separately.
