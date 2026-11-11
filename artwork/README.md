# Way Over Bedtime artwork

The collection contains 61 Unity sprites, four paired-pose animation clips and 11 editable UI prefabs. Hoang supplied the original character designs. The selected artwork develops their charcoal, ink and warm paper palette.

- Import the single Unity package through **Assets → Import Package → Custom Package**. [Download package](../dist/WayOverBedtime-Artwork.unitypackage)
- Inspect the eight redrawn originals. Rabbit uses the glove-punch pose and Panda sits after the bout. [Redrawn collection](batch-04/reviews/hoang-redraws.png)
- Browse the runtime file mapping, source paths, hashes and preserved GUIDs. [Unity catalog](../WayOverBedtime/Assets/Artwork/asset-catalog.json)

## Sources and previews

| Collection | Source files | Review |
|---|---|---|
| Bedroom and encounter base | [Selected PNGs](approved/), [prompts](prompts/), [manifest](manifest.json) | [Interactive composition](reviews/index.html) |
| Encounter variants | [PNG/SVG](batch-02/approved/), [prompts](batch-02/prompts/), [manifest](batch-02/manifest.json) | [Interactive review](batch-02/reviews/index.html), [storyboard](batch-02/reviews/storyboard.png) |
| Rabbit, Panda and tracks | [PNG/SVG](batch-03/approved/), [prompts](batch-03/prompts/), [manifest](batch-03/manifest.json) | [Interactive review](batch-03/reviews/index.html), [storyboard](batch-03/reviews/storyboard.png) |
| Redraws, eyelids and UI | [PNG/SVG](batch-04/approved/), [prompts](batch-04/prompts/), [manifest](batch-04/manifest.json) | [Results and gestures](batch-04/reviews/index.html), [result overview](batch-04/reviews/results.png) |
| Room layers and motion | [PNG/SVG](batch-05/approved/), [prompts](batch-05/prompts/), [manifest](batch-05/manifest.json) | [Interactive A/B review](batch-05/reviews/index.html), [room comparison](batch-05/reviews/comparison.png) |

Original drawings are kept once in `references/hoang`. Reference-view exports are in `references/style`. Historical experiments and per-batch archives remain available from commit `fae755dc` in Git history.

## Unity layout

`Assets/Artwork/Hoang` contains the eight replacements with the GUIDs and sprite local IDs used by existing scenes. `Bedroom`, `Encounters` and `Minigames` contain the selected game art. `Tutorial`, `UI` and `Overlays` contain PNG exports of the editable SVGs.

`Prefabs/Results` contains three victory layouts, Mother/Father/Shadow defeats and two obstacle-defeat layouts. Tutorial, Pause and NightStateBadges are in `Prefabs`. Text, Image and Button components are editable. Connect Button events to gameplay controllers when using the prefabs.

The editor menu **Tools → Way Over Bedtime → Rebuild artwork UI prefabs** regenerates the layouts. `ArtworkUiBuilder.BuildAndVerify` also verifies imports and exports a package to `WOB_ARTWORK_PACKAGE`.

```sh
WOB_ARTWORK_PACKAGE="$PWD/dist/WayOverBedtime-Artwork.unitypackage" \
  "$HOME/Unity/Hub/Editor-Android/6000.3.8f1/Editor/Unity" \
  -batchmode -nographics -projectPath "$PWD/WayOverBedtime" \
  -executeMethod ArtworkUiBuilder.BuildAndVerify -quit -logFile /tmp/wob-artwork.log
```

## Provenance and verification

Raster redraws use the built-in `image_gen` tool with the saved prompts and references. The tool supplies no model identifier, so manifests retain `model: null`. Cursors, icons and eyelids use native SVG paths. Compatibility compositions and PNG vector exports are rendered through Chromium.

Unity 6000.3.8f1 headless imported all 61 sprites, verified seven existing scene references, created the 11 prefabs and exported the package. HTML previews provide static composition review. Device behaviour and Button wiring are implementation tasks in the development plan. [Development plan](../docs/development-plan.md)

The Assignment 1 Figma design and its provenance records are maintained with the submission. [Figma records](../docs/assignment-1/figma/README.md)

## Room layers and motion

The polish set adds a foreground blanket, half-open curtains, a stool/jumper/slippers cluster and a separate phone-light spill. The light layer is shown while the phone is visible and lit. The room preview records placement on a 1280 × 720 canvas. [Review the additions](batch-05/reviews/index.html)

Four SpriteRenderer clips are installed in `Assets/Artwork/Animations`. MotherIdle and FatherIdle use 3.2 s and 3.6 s loops. PandaSideRun and PandaRearRun use 0.42 s loops. Each uses the original pose and a new B pose. The imported pair bounds and pivots were checked in Unity. Attach the clips to the relevant gameplay Animator states.

The editor menu **Tools → Way Over Bedtime → Rebuild artwork motion clips** regenerates them. `ArtworkMotionBuilder.BuildAndExport` rebuilds the clips, verifies sprite imports and exports to `WOB_ARTWORK_PACKAGE`. Seven new PNGs use the built-in image generation tool. The light spill is an editable SVG with a PNG export. Prompts and source references are in the batch manifest.

## Unity integration captures — 11 November

The first integrated Night 1 composition uses the installed room layers and editable prefabs in `GameScene`:

- [Room composition](reviews/night1-unity-room.png) — base, curtain, bedside props, blanket and Mother idle.
- [Phone revealed](reviews/night1-unity-phone.png) — lit phone screen with the room behind it.
- [Pause overlay](reviews/night1-unity-pause.png) — instanced Pause prefab with HUD pause action.
- [Tutorial overlay](reviews/night1-unity-tutorial.png) — instanced Tutorial prefab with gesture cards.

These are editor/play-mode captures, not device acceptance results. The room builder and UI binder are under `WayOverBedtime/Assets/Editor`.

## Next integration work

The current collection covers the planned three-night visuals. The immediate work is to place the room layers, bind phone-light visibility, attach the four clips to gameplay Animator states and connect the UI Button events. Review that integrated build on the reference device. Additional frames can then target a visible transition issue, such as Rabbit wind-up/recovery or Panda landing. [Ordered implementation tasks](../docs/development-plan.md)
