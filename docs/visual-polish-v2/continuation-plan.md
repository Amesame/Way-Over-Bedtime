# Artwork-only production plan

Historical artwork handoff. The later request to implement the artwork and UX authorizes the runtime integration documented in [integration.md](integration.md); the constraints below describe the earlier artwork-only phase.

The preserved full objective is [goal-objective.md](goal-objective.md). The user's later direction takes priority: concentrate on detailed, coherent artwork; the user will integrate it into the game. Do not modify runtime code, prefabs, scenes or gameplay rules.

## Art target

Use the fixed concept A / production masters: indigo night, restrained copper, warm ivory, stitched toys, angular room landmarks and purposeful ink contours. Don't Starve Together is a quality benchmark for silhouette, expression, line hierarchy and movement, not a source of shipping artwork or a claim of achieved parity.

## Production

1. Preserve the original objective and source masters. Export outside Unity: `artwork/visual-polish-v2/`.
2. Clean the source alpha/matte, isolate individual controls/props and normalize actual character poses at fixed scale and ground anchors. Record actual frames, native resolutions and missing drawings.
3. Build editable character sheets with registration, onion-skin and reference layers; do not invent hidden anatomy or call complete-pose sheets finished cutout rigs.
4. Refine native paper controls: quiet reading surfaces, identical silhouettes across interaction states, clear focus strokes, separate slider parts and Schoolbell spacing proofs.
5. Draw an original editable ink icon family with small-size previews. Keep its line hierarchy and palette coherent with the masters.
6. Supply layered bedroom/phone composition studies and gameplay-identifying vignettes using the actual cast. Label these as art mockups, never runtime captures.
7. Validate PNG transparency/dimensions/anchors and OpenRaster layers/previews; visually review light/dark edges, small silhouettes and control states. Record remaining art defects.

## Constraints and honest limits

- No game integration, APK rebuild, commit, push or public release.
- Source sheets contain two side-run drawings, four rear-run drawings, one airborne drawing and one landing drawing. Distinct descent, richer run cycles and complete replacement gesture illustrations still require additional drawings.
- Unity image providers are not configured; GIMP MCP is unavailable. Do not claim newly generated full paintings or GIMP round-trip verification.
- Keep original masters intact. Cleaned derivatives, new vector icons, interaction-state treatments and composed studies are separately identified in manifests.
- Android performance and visual/runtime acceptance remain outside this artwork-only handoff.
