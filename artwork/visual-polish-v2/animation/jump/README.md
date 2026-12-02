# Panda jump — independent hybrid art study

Ten authored key-pose designs combine a deliberately masked original visible head with newly drawn torso, continuous plush limbs, paws and bandanna parts. These are not ten independently painted full frames. New anatomy is authored, not recovered from occluded source anatomy. Source identity references, cloth crop origins, layer order and limitations are in `manifest.json`.

- `frames/`: ten transparent 512×512 PNGs and same-stem standalone editable SVGs.
- `sources/`: named-part OpenRaster sources with hidden registration guides.
- `parts/`: reusable standalone SVG/PNG parts.
- `samples/flight-00.png` through `flight-20.png`: **21 interpolated cutout samples, not 21 additional authored drawings**. Samples cover flight only at 25fps, 0.00–0.80 seconds inclusive. Manifest `time_seconds` is flight-relative, `source_time_seconds` is 0.30–1.10 seconds in the full study, and `normalized_time` is 0–1. Each sample remains 512×512 with anchor [256,480] and no baked root trajectory. Optional anticipation and recovery beats are excluded, not proposed input latency.
- `samples/flight-spritesheet.png`: 7 columns × 3 rows, row-major, 512×512 cells; 3584×1536 transparent RGBA. Cells preserve exact sample pixels without compositing.
- `previews/`: labeled contact sheet, onion registration proof, standing revision comparison and interpolated GIF/APNG. Only the larger preview owns the 140px root arc. Its final quarter-second articulates back into the first crouch.

Reproduce artwork with `python3 docs/visual-polish-v2/tools/draw_panda_jump_v3.py`. Per-key SVG paths and the generator retain the editable construction; interpolated PNG samples are exports, not individually layered source paintings. Original head expression is fixed; body gesture carries the motion. Cloth rendering, limb perspective and joins remain visual-evaluation concerns. This is not asserted production-ready, DST parity, or a gameplay timing change. No Unity/runtime integration is included.
