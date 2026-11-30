# Phone and Panda motion refinement

Scope: independent artwork only. No Unity scene/prefab/runtime changes or public release.

## Fixed references

- `artwork/visual-polish-v2/sources/masters/cast-night.png`, `assets/base/PandaRun0.png`, `assets/base/PandaJumpRise.png`, `assets/base/PandaLanding.png`: character identity, palette and pose construction.
- `assets/base/Phone.png`, `sources/masters/room.png`: phone glass, grip framing, indigo/copper materials and bedroom light.
- Klei's [2D Animation at Klei Entertainment](https://www.gdcvault.com/play/1020543/2D-Animation-at-Klei), Jeff Agala and Aaron Bouthillier, GDC 2014: its published overview describes character design, symbol-based animation, reuse and responsive implementation. Apply the reusable-parts principle; do not claim to reproduce Klei's proprietary pipeline or achieve its quality by matching frame counts.

## Phone / hands

Redraw the hand construction rather than sharpening the original faceted painting. Use child-scale palms, soft rounded knuckles, simpler nail/crease detail, restrained skin shadows and clear grip contact. Keep larger outer contours and quieter inner marks. Left/right fingers, palms, thumbs, sleeves, contact shadows and bezel must remain separable. The unobstructed glass `[311,250,1324,560]` stays transparent on the unchanged 1672×941 canvas.

## Panda jump

Author reusable body/limb/scarf parts, preserving the original head identity where useful. Design ten distinct key poses: crouch, compress, drive, rise, apex, fall, reach, contact, recoil, recover. A pose assembled from newly authored parts and a source head is described as hybrid cutout artwork, not a separately painted complete frame. Do not invent extra frames by scaling the unchanged complete character.

Raw poses share a 512×512 canvas and virtual ground/root anchor `(256,480)`. They do not contain a baked root jump arc. Preview motion may interpolate articulated parts and add an explicitly separate root trajectory on a larger canvas. Takeoff-to-contact remains 0.8 seconds; anticipation/recovery are separate art-study beats and must not become input latency when integrated later.

## Review and validation

Inspect silhouette, head/body proportion, limb overlap, foot load, scarf follow-through, grip anatomy, light/dark alpha edges and small-size readability. A smooth preview cannot excuse weak key poses. Compare new phone artwork against the original and room, and preview jump both in place and with a ground/trajectory guide. Label all compositions and clips as art studies, not runtime.

After the last art-generator edit, check PNG decoding, unchanged source hashes, stable frame dimensions/anchors, actual distinct frame content, transparent phone glass, standalone SVGs, source layer reconstruction and ORA merged-preview agreement. Review visible output before accepting a batch. No numerical self-score establishes DST parity.
