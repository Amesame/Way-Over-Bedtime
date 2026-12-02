# Artwork handoff

Artwork-only package. The user will integrate it later. No runtime code, prefab, scene, model, APK, save, API or audio changes are part of this delivery.

## Expansion 89 — supplementary UI artwork

Open the [89-design overview](expansion-89/reviews/overview.jpg), [usage guide](expansion-89/README.md) and [linked asset catalog](expansion-89/CATALOG.md). This addition contains **89 original designs plus 48 button-state variants: 137 production PNGs**, covering panels, buttons, backgrounds, cards, controls, HUD, decorations and textures in the Visual Polish V2 style.

The [final audit](expansion-89/reviews/final-audit.json) passed; prompts, generation receipts, visual proofs and layout metadata are saved in the bundle. Unity runtime/device integration remains pending. The ART LOCKED section below records the prior minigame delivery; its official selection remains unchanged.

## ART LOCKED

`manifests/minigame-polish.json` is the single official selection. Use its `preferred_assets`, `replacement_map` and `integration` fields; other retained versions are source, study or history, not competing defaults. The artwork scope is closed.

Start integration from the selected PNGs and their stated canvases/pivots. Keep lettering live and lighting/contact layers separate. Preserve full-canvas phone/quilt registration; do not re-center them around cropped alpha.

## Folder map

All paths below start at this artwork folder.

| Folder | Contents |
| --- | --- |
| `assets/` | Base PNG exports, supplemental paintings/poses, UI controls/icons and gameplay vignettes |
| `sources/` | Original master/play/illustration paintings and layered character/scene documents |
| `animation/jump/` | Hybrid jump key poses, reusable parts, editable sources and flight samples |
| `phone/` | Preferred original-painted phone, device details, thumb-motion sources and final exports |
| `reviews/compositions/` | Phone/bedroom composition proofs and their editable review documents |
| `references/` | Concept paintings and typography with its license |
| `manifests/` | Base source/control/composition index |

Keep each self-contained bundle together: its local `raw/`, `source/`, `sources/`, `previews/` and manifests retain their relationships. These folders distinguish source/reference/proof material from preferred exports; no artwork has been deleted or merged.

`manifests/artwork-sources.json` uses paths relative to this artwork root, except its explicitly repository-relative font path. Source-image paths in the base extraction, character and jump manifests also start at this artwork root; package file lists remain local to their manifest.

## Open these first

- **Start with `reviews/minigame-polish/compositions/three-minigames.jpg`** for the latest targeted pass. `three-minigames-in-phone.jpg` shows the original phone framing; `before-after.jpg` compares the actual previous exports.
- `manifests/minigame-polish.json` indexes the locked exports, original generated masters, editable source documents and motion reviews. `assets/minigame-polish/` contains the final matched-scale actors, grounded woodland pieces and natural-timber Lane artwork.
- `reviews/minigame-polish/compositions/` provides GIF/APNG, mode-boundary filmstrips, actual Chromium-sampled playback and phone-size motion. Timings, obstacle scrolling and root travel are artwork staging only.
- Pose groups retain fixed canvases and measured ground anchors. Lane prop anchors use the visible artwork after faint-alpha cleanup, not invisible extraction remnants. Jump paint/rim, contact shadows, lettering and phone remain separate source layers. Curtain mirroring is a declared scenery derivative.
- Previous complete-edition: `reviews/complete-edition/minigames/three-minigames.jpg` and `three-minigames-in-phone.jpg` in that folder retain the earlier three-game compositions unchanged.
- `manifests/complete-edition.json`: complete file/hash catalog. Counts distinguish individual assets, cleaned derivatives, atlases, generated masters, layered sources and review exports; they are not a count of independent paintings.
- `assets/complete-edition/fight/`, `jump-world/` and `lane-world/`: toy-theatre arena, paper woodland/lantern grove and haunted three-lane attic. Each package has its own manifest. Optional obstacle designs do not imply changed gameplay rules.
- `assets/complete-edition/panda-motion/`: preferred painted locomotion keys, expressions and view studies. The side-run exports use one fixed-profile master; mixed-camera studies are retained only as source/review studies.
- `assets/complete-edition/threats-results/`: connected threat acting, expression paintings, three first-person bedroom scares, minigame win/miss compositions and detached secondary-motion hair/fabric/shadow parts.
- `assets/complete-edition/room/`, `tutorial/` and `ui/`: quilt keys, lighting/contact overlays, layered props, corrected contextual lessons, HUD components, name-entry states, badges and paper decorations. These names are relative to `assets/complete-edition/`.
- `sources/complete-edition/` preserves original generated masters and sixty layered OpenRaster documents. `reviews/complete-edition/overview.jpg` indexes visual reviews; motion previews are GIF/APNG/WebP art studies, not runtime captures.
- Do not mix earlier actor/world alternatives into the locked set. The exact preferred frame lists and supporting-art replacements are in the official manifest; all earlier originals remain intact.

- `assets/supplemental/overview.jpg`: review board for the artwork-only continuation. `assets/supplemental/manifest.json` indexes 67 individual raster assets, preserved source sheets, previews and two layered OpenRaster documents.
- `assets/supplemental/tutorial/`: five new painted input diagrams: swipe up, swipe down, tap, two-finger hold and flashlight hold. These are opaque illustrations of touch input, not runtime screenshots.
- `assets/supplemental/results/`: five new defeat/miss paintings. `assets/supplemental/acting/` adds eight threat acting drawings and two expression crops; `assets/supplemental/motion/` adds thirteen minigame pose drawings.
- `assets/supplemental/ui/individual/`: sixteen empty-state, badge, tally, loading/sync and name-entry assets. Loading/sync are static artwork; labels remain separate.
- `assets/supplemental/effects/`: isolated torch, separate beam/glow, room base without the baked moonbeam, separate moonlight and contact shadows. Open `room-lighting.ora` or `flashlight-lighting.ora` to edit the layers. Use the new moonlight with its unlit base, not over the already-lit original Room.
- `assets/supplemental/cards/`: six newly composed narrative card variants, portrait 2:3 and landscape 3:2. They are not replacements for the gameplay-identifying vignettes.
- Continuation cutouts use extracted alpha; fine hair/lace edges may retain slight matte fringe. New pose drawings have minor proportion variation and are not verified seamless animation loops. Beam/shadow layers are native raster effect artwork, not generated paintings. No runtime integration or code changes accompany this addition.

- `phone/`: corrective phone direction preserving the original painted hands/casing. The v3 vector phone was rejected in user review; do not treat it as the preferred master.
- `animation/jump/README.md`: ten hybrid Panda jump key poses, twenty-one baked 25fps flight samples and editable sources. This is the hybrid art study, not the newly painted supplemental hop sequence. The rejected vector phone is not included in this folder.

- `sources/scenes/bedroom-fight-composition.ora`: room, quilt and phone composition as separate layers. Its phone is an art reference composite; the separately editable phone/actors live in `sources/scenes/phone-fight.ora`.
- `sources/scenes/phone-jump.ora` and `sources/scenes/phone-lane.ora`: original phone silhouette above individually movable character/obstacle layers and an aspect-fill stage plate. These are mockups, not game screenshots.
- `sources/characters/`: seven native-pixel character documents; seventeen actual pose layers in total. Registration, onion-skin, identity and action references are hidden by default. Export the native pose area indicated in `manifest.json`, not the whole reference board.
- `assets/ui/controls/`: native-resolution normal/hover/pressed/focused/disabled PNGs and layered documents. Primary pressed uses the same folded-paper silhouette, not the unrelated depressed-paper crop from the original atlas.
- `assets/ui/icons/svg/`: twenty-four original editable vector icons. `assets/ui/icons/128/` and `assets/ui/icons/256/` are independent rasterizations. The icon art is intentionally flatter than the painted plates; its palette and line hierarchy are documented in `assets/ui/icons/manifest.json`.
- `assets/gameplay-vignettes/`: three square gameplay-identifying compositions, each with separate source layers. These compose actual existing character drawings; they are not newly painted pose sequences.

## Individual assets

`assets/base/` contains fifty isolated PNGs, including room/Home/Dawn/Journal plates, narrative chapter illustrations, paper controls, phone/quilt, character poses, revised nightmare threats, three door states, window, clock and log obstacle. Original source paintings remain intact under `sources/masters/`, `sources/play/`, `sources/illustrations/` and `references/concepts/`.

The `ChapterFight/Jump/Lane` production names are retained extraction names, but those source paintings depict phone/quilt, doorway and flashlight narrative vignettes—not the three minigame actions. Use `assets/gameplay-vignettes/` when the picture must identify the minigame.

Control lettering is not baked into production images. `assets/ui/controls/lettering-proofs/` has Schoolbell rendered on a separate raster reference layer for spacing inspection. Actual in-game text should remain live text. The TTF and license are included under `references/typography/`.

## Coordinates and resolution

For locked actors and Lane props, use `integration.frame_groups` and `integration.lane_prop_anchors` in the official manifest. For retained base exports, `../../docs/visual-polish-v2/asset-manifest.json` records native canvas, crop, alpha bounds, anchor and normalized bottom-left pivot. Do not use padded image edges as foot anchors.

- Fight pose canvases: 512×576, ground y=560 in top-left coordinates.
- Side-run/jump/landing canvases: 512×512, ground y=480.
- Rear-run canvases: 384×512, ground y=480.
- Door canvases: 448×528, frame anchor x=224 and floor y=512.
- Nightmare cast cutouts have eight pixels of trim padding.
- Phone retains the original 1672×941 canvas. Measured glass is `[309,248,1325,675]`, top-left half-open pixels. Thumbs overlap the lower corners. The unobstructed rectangle `[311,250,1324,560]` was checked to be transparent.

The 100 PPU value is a reference for eventual integration, not an importer setting already applied to the game. Do not stretch panorama plates into square cards or a differently shaped phone aperture. Composition documents use uniform scaling and cropping. Preview enlargements are not higher-resolution paintings.

## What was actually checked

Final scoped audit output: `reviews/minigame-polish/art-lock-audit.json`. It covers catalog hashes, preferred exports, decoded animation frames, source-layer/merged-preview agreement, references, registered poses, transparent phone glass and preservation of previous packages/raw masters. Actual browser playback samples are indexed by `reviews/minigame-polish/compositions/browser-playback-review.json`; these are art-viewer captures, not Android/game captures.


The base-package check, before the v3 additions, passed with `python3 docs/visual-polish-v2/tools/audit_artwork_package.py`: fifty production PNGs, thirty-five control-state PNGs, forty editable OpenRaster documents with 174 layers, twenty-four vector icons, and 144 decoded exported PNGs. It checks source hashes, real alpha bounds, post-resampling matte cutoff, anchor/pivot agreement, stable control silhouettes, transparent phone glass, OpenRaster visible-layer/merged-preview agreement, standalone SVGs and typography/license presence.

All six new Python tools passed syntax parsing. New visual proofs are under `../../docs/visual-polish-v2/verification/`: `art-composition-*.png`, `gameplay-vignettes-contact.png`, `paper-states-contact.png`, `schoolbell-paper-proofs.png`, `icons-contact.png`, and `character-details.png`.

The historical v3 audit covered seven vector-phone parts, ten distinct key designs, twenty-one interpolated flight PNGs and exact spritesheet cells. The vector-phone files are no longer present; this is not a current-package verification claim. The retained jump GIF/APNG and 25fps MP4 are under `animation/jump/previews/`; all are art studies, not runtime evidence.

## Delivery boundaries

The complete-edition expansion covers the artwork recommendations: shared identity references, connected actor keys, secondary-motion parts, three redesigned minigame worlds, obstacles/FX/HUD, first-person scares, composed results, quilt/room detail, contextual tutorials, UI states and cohesive decorations.

- Full-pose paintings and detached secondary-motion designs are editable artwork, not a fully reconstructed hidden-anatomy limb rig.
- New Rabbit poses retain complete ear tips. Legacy source paintings with clipped tips remain preserved; cleanup derivatives cannot recover missing source pixels.
- Matte-extracted alpha and hand-painted microtexture can retain small edge/detail differences. Native-size contact sheets, onion proofs and animation previews expose the actual output.
- The richer lantern-grove option is a flat painting with separately framed forest/path crops. The original paper-woodland package also supplies separately painted depth plates and edgeblended scrolling strips; these are different source methods.
- Animation durations and in-phone arrangements are art-review proposals. No gameplay timing, runtime integration, Android compression, device performance or Don’t Starve Together quality parity is claimed.
- HUD lettering in composition proofs is an independently editable layer; reusable controls remain text-free.
- The locked artwork is ready for integration, not a claim about Android compression, device performance or runtime behavior. No additional drawing batch is planned.

## Historical package generators

From the repository root, with Python, Pillow, numpy and CairoSVG installed:

```sh
python3 docs/visual-polish-v2/tools/prepare_artwork.py
python3 docs/visual-polish-v2/tools/prepare_artwork_sources.py
python3 docs/visual-polish-v2/tools/prepare_character_sources.py
python3 docs/visual-polish-v2/tools/draw_ink_icons.py
python3 docs/visual-polish-v2/tools/audit_artwork_package.py
```

Generators overwrite their own exported artwork; preserve any manual edits to those exports separately before regenerating. Original source masters are read-only inputs.

These commands rebuild historical exports, not the final locked corrections. Do not regenerate over the official set. Use the selected exported files and their actual layered sources for integration.
