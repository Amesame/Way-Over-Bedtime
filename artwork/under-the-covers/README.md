# Under the Covers

The approved design reference consists of the four concepts and style sheet in [approved](approved/). The runtime UI uses separate illustration layers, serialized uGUI controls, and editable TextMeshPro lettering. Preserve the reference compositions and the original game wordmark.

Use the exact color roles in [palette.json](palette.json). Coal and moonlight establish depth. Raised charcoal supports reading. Warm folded paper identifies the main action. Window mullions, blanket folds, and pencil marks carry the visual identity throughout the game. Use original Bedroom Pencil for major labels and Atkinson Hyperlegible Next for instructions and data.

The two typography studies, upstream license notices, and the reproducible display proof are under [typography](typography/). Regenerate the proof with Python and fontTools 4.62.1 by running `python artwork/under-the-covers/typography/angular/draw-font.py`. The comparison HTML can be opened locally. To recreate the editable concept pages, run `python artwork/under-the-covers/sources/concepts.py` and open the resulting HTML files. The layered plates were produced with the built-in image tool from the approved artwork. See [production sources](sources/production/) for new clean artwork.

Build Home and Settings first. Keep static UI in saved scenes and prefabs with serialized references. Use PrimeTween for visual motion. Capture the native Unity Game View and review both screens against the approved images before expanding the redesign. See [progress](PROGRESS.md).

## Runtime font build

Install the pinned dependencies from `typography/angular/requirements.txt`. Regenerate the proof first, then run `python artwork/under-the-covers/typography/angular/build-production-font.py WayOverBedtime/Assets/UI/Fonts/BedroomPencil-Regular.ttf`. In Unity, **Tools → Way Over Bedtime → Under the Covers → Prepare font assets** creates missing SDF assets. After changing Bedroom Pencil, **Rebuild Bedroom Pencil atlas** regenerates glyphs and kerning in place. The font, texture and shared material keep their serialized IDs. The separate **Author Home and Settings** command wires missing migrated views while preserving an already authored page.

## First production paint prompts

- Home bedroom. Preserve the approved right-hand moonlit window, diagonal rake, door, blanket, clock, and phone edge. Reconstruct the charcoal wall and foreground beneath all UI. Keep the left area and lower strip quiet for separately authored controls. No lettering or interface objects.
- Control sheet. Match the approved folded paper and graphite materials. Isolate the primary and compressed slips, dark secondary slip, selected tab, folded diamond thumb, and charcoal folio. Keep broad alpha gutters and text-free interiors.

## Refined vertical-slice assets

`sources/production/extract-controls.py` uses Pillow to isolate reusable original artwork from the archived text-free concept plates. It trims the original wordmark, masks the paper slips and tabs, derives the slider rail and fill, and exports the illustrated icons, pencil marks, checkboxes and foreground layer. The Home and Settings controls use these as individual sprites. Their labels and input regions are authored separately in the two meta prefabs.

The Settings room, torn folio, and Home moonbeam were generated as separate assets using the approved designs as references. The Settings room brief called for a curtained window on the left, bedside radio, right pillow and foreground charcoal blanket, with the whole folio and every UI element removed. The folio brief called for a clean irregular charcoal paper cutout with a thin warm edge and empty interior. The moonbeam brief called for a transparent, diagonal painterly light layer with no room scenery. The original generated PNG masters are in `sources/production/`.

The 100 ms original paper tap was made from deterministically seeded, low-pass noise with a short attack and decay envelope. It is routed through the player's Effects preference on Home and title Settings. Settings reached during a run uses the same view without decorative audio.
