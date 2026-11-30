# UI artwork direction — production critique

## Scope and evidence

Artwork-only review. This document does not propose a runtime migration, change input rules, or claim that the art is ready for release. The current production masters remain the reference; corrections should refine them rather than start another visual style.

Directly inspected:

- `artwork/visual-polish-v2/sources/masters/ui.png`
- `artwork/visual-polish-v2/sources/masters/home.png`
- `artwork/visual-polish-v2/sources/masters/room.png`
- `artwork/visual-polish-v2/sources/masters/cast-night.png`
- `artwork/visual-polish-v2/sources/illustrations/journal.png`
- `artwork/visual-polish-v2/sources/illustrations/chapters.png`
- `artwork/visual-polish-v2/sources/play/bedroom-dawn.png`
- `docs/visual-polish-v2/verification/artwork-contact.png`
- The existing Home capture at `WayOverBedtime/Captures/VisualPolishV2/continuation-before-home.png`, as evidence of the older visual composition, not a rendering of the new artwork.

The contact sheet demonstrates the available isolated components at overview scale. It is not evidence that all edge pixels, final-size readability, or control-state pairs have passed inspection. No new Unity session, runtime capture, performance measurement, or automated check was performed for this review.

## New original icon artwork

The accompanying `artwork/visual-polish-v2/assets/ui/icons/` collection contains 24 original editable SVG designs, separately rendered transparent 128px and 256px PNG derivatives, `manifest.json`, and `palette.json`. Source paths are authored in `tools/draw_ink_icons.py`; the labeled proof sheet is `verification/icons-contact.png`.

The designs are play, pause, retry, home, back, next, settings, help, records, trophy, lock, check, close, music, sound, muted, eye-open, eye-closed, phone-up, phone-down, flashlight, moon, sun, and offline. No font glyphs, emoji, stock icons, embedded raster images, or baked lettering form the icon artwork. The proof-sheet labels use Schoolbell and are not part of the icons.

The icon family deliberately uses flatter, cleaner vector silhouettes than the painted UI master. Its copper facets, warm paper, uneven contours, and sparse hatching reference that master without pretending to reproduce painted cloth/paper grain. The contact sheet includes actual 48px vector renders on light and dark proof backgrounds. Those compact signs do not replace the full tutorial gesture plates discussed below.

## What should be preserved

The new art has a useful identity: midnight indigo rooms, copper cloth and hardware, a stitched toy cast, angular architectural landmarks, and quieter wall areas. Home's anxious Panda is a much clearer emotional focus than an empty generic horror room. The star curtain, small clock, button nose, copper bandanna, sash window, and narrow door frame are recognizable repeated motifs. Preserve them.

The most successful relationships are:

- Warm ivory against dark toy patches and midnight paper.
- Angular Rabbit ears against Panda's rounder head and body.
- Copper accents used as small punctuation rather than a yellow wash over everything.
- Empty wall regions that allow readable lettering without covering the illustration with another opaque box.
- Dawn changing the light and mood of an established room instead of introducing an unrelated victory location.

Do not replace this identity with copied Don't Starve silhouettes, generic parchment fantasy UI, glossy mobile-game bevels, or photorealistic cloth. The benchmark is deliberate line hierarchy, readable shape design, and expressive staging—not another game's assets.

## Ranked corrections

### 1. Finish the alpha edges before treating the source UI atlas as production art

`sources/masters/ui.png` visibly contains red, yellow, blue, magenta, white, and grey fragments around isolated controls. The conspicuous areas include the upper edge and folded corner of the primary paper, the active tab's outline, the diamond thumb, and the thin copper elements. These are not intentional copper rim lighting: some form detached, blocky shapes beyond the object silhouette.

The isolated artwork contact sheet looks substantially cleaner at its displayed scale. That is encouraging, but it does not establish that the source is clean or that no fringe remains around small marks. Keep the distinction between a flawed master and a cleaned derivative explicit.

Required finish:

- Preserve the actual torn/faceted outline, including its small intentional irregularities.
- Remove detached color islands and matte-colored rectangular remnants outside that outline.
- Retain restrained semi-transparent coverage only where a real painted edge requires it.
- Do not remove colored pixels indiscriminately: copper creases, cloth warmth, and blue rim strokes are part of the art.
- Do not turn edge cleanup into a smooth vector silhouette. The hand-cut perimeter should remain visible.
- Thin rules and tick tips must survive cleanup; they are especially vulnerable to aggressive masks.

### 2. Redraw matching states as the same object

The current primary and depressed button are not simply two states of the same piece of paper. The primary is pale, flatter, and has a folded upper-right corner. The depressed button has a more continuous bevel-like rim and lacks that same distinctive folded silhouette. Switching between them would read as replacing the object rather than pressing it.

The secondary also has a different rim language: blue layered edges with clipped corners rather than the primary's torn/folded paper. Some hierarchy difference is useful; a different material family is not.

For each state pair, lock:

- Outer dimensions and silhouette.
- Position, length, and direction of the corner fold.
- Label-safe rectangle.
- Perimeter ink weight.
- Dominant material and grain direction.
- Apparent light direction.

Depression should be expressed with a tighter interior shadow, slightly compressed fold, and restrained value shift. It should not add a new border design or shift the paper's corners.

### 3. Improve the chapter illustrations' gameplay meaning

The current three chapter panels show a phone under the quilt, an ajar door, and a flashlight. These are coherent night-story illustrations, but they do not distinguish Fight Panda, Jumping Panda, and Lane Runner. A player could reasonably interpret them as phone, door, and flashlight chapters rather than three different games.

Keep these originals as narrative chapter art. For gameplay-identifying cards, author three distinct square compositions:

1. Rabbit and Panda facing one another, with a clear strike silhouette and visible separation between their faces and hands.
2. Panda in a readable side-view jump, with one obstacle below the arc and a clear landing surface.
3. Panda from behind on a visibly three-lane path, with simple lane separation and one recognizable obstacle arrangement.

Use the existing character masters. Do not paste an unrelated cute Panda into the phone. Do not fill each card with several storyboard moments. A single strong pose and one environmental cue should identify each game at thumbnail size.

### 4. Reduce texture competition inside controls

The control master contains diagonal pencil-like grain, faceted planes, outer ink rims, inner rims, stitching, and sometimes folds. At large source scale this is attractive; in small controls those layers compete with Schoolbell's irregular strokes.

Keep richer texture at the perimeter and folds. The middle reading surface should have a narrower value range and fewer high-contrast diagonal marks. A primary action must still read as a broad light shape when viewed small. A secondary action must still read as a broad dark-blue shape, not a collection of little beveled edges.

### 5. Treat room continuity as an art requirement

Home and Dawn share a right-side window/door arrangement. Room and Journal use a left window and right doorway. The prompt describes Home as another camera, so this need not be an error. Nevertheless, the repeated landmarks must plausibly belong to one room rather than look like independent generations.

Preserve the same sash proportions, star-curtain fabric, door panel construction, copper handle, furniture construction, and underlying wood grain language. A camera change can change framing and apparent scale; it should not change the prop design.

## Shared control family

### Palette and material hierarchy

Use blue-black ink for the structural outline, indigo/slate for dark stock, warm ivory for primary reading surfaces, and copper for a small emphasis. Suggested directional swatches—not sampled measurements of the present files:

| Role | Direction |
| --- | --- |
| Deep outline | `#171F2C` |
| Dark folio | `#28263F` |
| Moonlit stock | `#626F8E` |
| Warm paper | `#F3E5CC` |
| Copper accent | `#B98051` |
| Muted light detail | `#BAC0CC` |

Do not make the copper accent as bright as the main ivory reading surface. Do not use pure black for all texture: it can make a purple panel look dirty instead of deep. Avoid pure white chips around edges unless they are intentional light, not a leftover matte.

For text-bearing stock, the quiet center matters more than the rim. Plan for dark ink lettering on primary paper and ivory lettering on secondary paper. The primary depressed state must still support dark lettering; the secondary depressed state must still support ivory. A single medium-value pressed sprite is not automatically appropriate for both.

### Asset-by-asset art requirements

| Component | Current visual concern | Required art treatment |
| --- | --- | --- |
| `UiPanel` | Attractive folio, but relatively square and heavily textured; thick corner/rim details can dominate a broad reading surface. | Keep a restrained copper keyline and an uninterrupted quiet center. Supply genuinely wide and tall authored proportions where needed; do not assume the square painting can be stretched indefinitely. |
| `UiPrimary` | Strong warm hierarchy, but the upper-right fold takes useful visual space and the source has conspicuous edge contamination. | Clean the silhouette; keep the fold outside the lettering well; flatten grain under the label. Keep pale paper warm rather than white. |
| `UiSecondary` | Legible blue stock, but the layered bevel is more manufactured than the primary's paper. | Bring the rim toward the same cut-paper/ink language. Keep the blue center consistently dark enough for ivory lettering. |
| `UiPressed` | Different silhouette/material treatment from the primary; darker central values could weaken ink lettering. | Author the actual depressed version of the primary. Preserve the fold, corner positions, and quiet text area. A separate matching dark-secondary pressed artwork is still needed. |
| `UiTabActive` | The raised top tab is clear, but cream texture and edge dirt compete at small scale. | Preserve the index-tab silhouette and a broad quiet cream body. The selected shape should be recognizable without relying only on hue. |
| `UiTabInactive` | Same family as the dark folio, but a very dark tab can merge into a dark room/panel. | Give the outer contour a controlled moonlit edge. Do not compensate with a bright white halo. Match the active tab's footprint. |
| `UiSliderRail` | The stitched border is distinctive but visually heavy; the central groove is not as clear as the decoration. | Emphasize the actual rail silhouette first, stitching second. Keep stitch count/density coherent at small sizes. |
| `UiSliderFill` | A warm textured strip; much thinner than the illustrated rail. | Make its intended thickness and relationship to the groove unambiguous. Its ends should look like the same material system, not a separate wood shaving. |
| `UiSliderThumb` | The tall diamond has strong folded volume and could be mistaken for a collectible gem. | Keep the diamond as the tactile grip, but simplify the facets and make its horizontal center unmistakable. Avoid bright pointed fringes. |
| `UiCheckbox` | Deep purple frame has substantial inward bevel; the hole itself can disappear over a dark background. | Provide a clear empty interior and a restrained edge; preserve a square silhouette. Empty must be recognizably unchecked rather than merely unfinished. |
| `UiCheck` | The original atlas shows a tick baked into a second box; a separate isolated tick is the useful component. | Export only the hand-inked ivory mark, with no duplicate frame, dark rectangular patch, or extra shadow. Both tips and the elbow must stay crisp. |
| `UiRule` | Copper rule is useful, but very thin tips and bright fringes are vulnerable at small scale. | Keep a deliberate irregular contour and consistent central thickness. No fake underline lettering or ornamental noise. |

### State artwork still needed

The present sheet is not a complete control-state family. Missing state art is an art deliverable, not a reason to reinterpret one unrelated crop as another state.

- **Primary:** normal and genuinely matching depressed paper; a separate focus/selection stroke; a restrained disabled treatment that retains the object silhouette.
- **Secondary:** normal and a matching dark depressed paper. Preserve light-lettering contrast in both.
- **Tabs:** selected and unselected forms with exactly aligned outer dimensions. Selected must read through silhouette/value as well as color.
- **Sliders:** coherent rail, fill, and thumb; a focused/held thumb treatment that does not resemble a new object or change its apparent center.
- **Checkboxes:** empty frame and isolated checked mark, with focus clearly distinct from checked. The tick should not be used to mean keyboard focus.
- **Rules and accents:** use one family of thin ink/copper marks. Do not add several competing ornamental underlines.

A focused control may use the separate ink stroke instead of a second fully painted background. This is a state-art choice, not a request for additional effects or animation systems.

## Screen-specific art direction

### Home

**Preserve:** the quiet left wall; anxious Panda glancing toward the door; small partly hidden phone; star curtain; copper accents on the quilt; dark lower band.

**Refine:**

- Panda's head, button nose, eye patches, seam, ears, and bandanna should match `cast-night.png`, not just resemble a generic stitched Panda.
- The phone should remain a secondary story detail. Its tiny bright corner must not outshine Panda's eyes.
- Keep the left wall quiet after all corrective painting. Do not “finish” the negative space with floating props, hidden faces, tally marks, or extra wallpaper pattern.
- The quilt ridge is already an effective foreground silhouette. Keep the broad dark bottom band free from scattered star motifs and high-contrast seams.
- Strong pencil texture near the top-left corner should fall away toward the intended title area, not form a visible dark/light patch behind individual letters.

**Lettering boundary:** no logo, title, button copy, or pseudo-writing belongs in the Home PNG. The actual title is Schoolbell, not a replacement painted wordmark. A composition proof may show Schoolbell on a separate editable layer; the delivered background stays text-free.

### Room and Settings setting

**Preserve:** left sash window, right dark doorway, central open wall, subdued floor, and slender nightstand.

**Refine:**

- The central wall should stay quiet in both color and contour. The large diagonal shadow shapes must not accidentally suggest a person or threat.
- The moonlight patch on the floor should connect convincingly to the sash geometry; it should not look like an independent bright decoration.
- The dark doorway should have depth through value and limited edge light, not a flat opaque pasted rectangle with a bright rim.
- Nightstand feet and floor contact need a restrained shared contact shadow. Avoid the cut-out/sticker effect that comes from bright fringes under wood legs.
- A reading-panel illustration should not introduce extra glowing props merely to fill blank space. The room is context; controls and lettering remain the foreground.

The artwork should not imply a new danger condition through an extra silhouette, animated-looking shadow, or inconsistent door glow. Preserve established story cues.

### Records and Rankings / Journal

**Preserve:** the physical journal as a thematic anchor; the left-side table grouping; empty central wall; cool window light.

**Refine:**

- The book, loose slips, lace, and drawer currently make a dense high-detail corner. Keep it in that corner; do not repeat the same density behind the reading area.
- The journal's metal clasp and page edges can carry small copper accents. Avoid bright highlights large enough to compete with primary controls.
- Dark reading-panel stock should belong to the journal's indigo cover material, while still offering a simpler interior than the cover illustration.
- A blank/empty-state spot illustration should be a deliberately drawn stamp, small notebook, or quiet ink motif—not a reused full gameplay character with unrelated emotional meaning.
- Decorative notebook lines should remain understated and must not resemble fake scores or fabricated records.

No numbers, names, leaderboard rows, badges with tiny text, or sample entries should be baked into these images.

### Dawn and results setting

Dawn successfully echoes Home's room camera without the Panda. The warm sash light and copper quilt ridge communicate morning clearly.

- Keep the cool wall mass. Making the entire frame gold would erase the game's ink palette and reduce the change of mood to a color filter.
- The right window/door/clock arrangement should continue to match Home. Pay attention to the door's panels, handle position, curtain tie, and nightstand proportions.
- Warm foreground edges should remain selective. Do not add a bright outline to every quilt bump or character foot.
- Any result character illustration must share the room's light direction and contact plane. A thick cream outline around a dark figure is not a substitute for coherent light.
- Victory and defeat require different expressions/poses, not an unchanged neutral character placed on a different background.
- Threats must retain their revised unsettling identity. Do not reuse a friendly parent pose as a frightening defeat image.

### Chapter panels

The current square crops are cleanly separated and share palette/material. Their white vertical sheet gutters belong only to the source sheet, not to an individual panel.

For each card, preserve a dominant readable shape, a quiet edge, and a controlled light focus. Avoid squeezing full-room perspective and tiny characters into one thumbnail. A square vignette should not be stretched into a wide room strip.

If the existing story illustrations remain part of the art set, identify them truthfully as phone/quilt, door, and flashlight vignettes. Do not relabel them as gameplay illustrations merely because there are three of them.

## Typography as an artwork constraint

All player-facing lettering is Schoolbell. The artwork must make space for its actual irregular letterforms rather than assume a compact geometric sans-serif.

- Reserve a quiet label well inside every text-bearing object; folds, stitches, and rim shadows stay outside it.
- Include representative long copy in separate proof layers: “Choose a night”, “Leaderboard”, “Reduced Motion”, and “Submit victory (optional)”. These are spacing proofs, not letters to bake into the control PNG.
- Check both ascenders and descenders against the paper's inner silhouette. A label that only fits across the width can still collide with a folded edge or border below.
- Use one clear primary-light/secondary-dark relationship. Changing lettering color to rescue arbitrary medium-value stock should not become the normal art workflow.
- Dark-ink-on-ivory and ivory-on-blue text proofs should meet a minimum 4.5:1 contrast target at the actual reading surface. This is a target, not a measured result of the present assets.
- More text needs more quiet surface, not finer decorative grain or a thinner outline around the letters.

The older Home capture visibly shows “Choose a night” overflowing its paper. This is not proof that the new paper is too narrow, but it is a concrete warning against approving control art only with short “Play” labels.

## Tutorial illustration requirements

There are no distinct new tutorial gesture illustrations in the inspected UI/chapter sheets. A phone, doorway, or flashlight still life is not evidence of a swipe, two-contact hold, or held flashlight action. Do not create three alleged gesture assets by recropping one illustration.

A proper new tutorial set should be authored from the same room, phone, hands, and toy masters:

1. **Phone gesture illustration:** recognizable phone orientation and aperture, clear hand contact, with distinct raise/lower gesture information where both actions are being shown. Keep the motion path visually separate from character silhouettes.
2. **Two-contact illustration:** two clearly separated fingertips and two contact marks. Do not draw one hand with ambiguous extra fingers, or a generic closed-eye Panda as the only explanation of a two-contact action.
3. **Flashlight-hold illustration:** the correct flashlight identity, one unmistakable held contact, and a restrained beam that does not obscure the point of contact. It must not imply repeated tapping when the intended gesture is a hold.

Each plate needs a clear focal gesture, consistent phone scale, matching light direction, and a quiet margin. Hands must have deliberate anatomy and a readable silhouette. Contact rings, path strokes, and gesture arrows should be individually authored graphic elements, not characters substituted from a text font. Do not add gesture instructions that do not exist in the game's controls.

Until those illustrations actually exist, the honest art handoff is that the new family has no replacement gesture plates. Preserve that distinction rather than promising a completed tutorial set.

## Art production briefs

These are focused correction briefs for the existing artwork, not a new style exploration.

### UI master correction

> Refine only the supplied original gothic bedtime UI atlas. Preserve its midnight indigo, warm ivory, muted slate, and copper palette, hand-cut silhouettes, and restrained ink texture. Remove all detached colored matte debris and rectangular white/grey remnants. Redraw normal/depressed button pairs as the same physical objects, with identical outer footprints and the same upper-right paper fold. Keep primary centers light for dark lettering and secondary centers dark for ivory lettering. Simplify diagonal grain inside all label wells. Preserve separate blank panel, tabs, rail, fill, diamond thumb, empty checkbox, isolated ivory tick, and copper rule. No words, pseudo-writing, watermarks, added controls, glow halos, or new symbols.

### Gameplay chapter illustrations

> Using the supplied cast-night, room, and quilt masters, author three separate square gameplay-identifying vignettes in one consistent original ink-and-cut-paper language. Fight: lanky waistcoated Rabbit opposing the stitched Panda, with a readable strike silhouette. Jump: the same Panda side-on over one recognizable obstacle, with a clear landing plane. Lane: the same Panda from behind on a clearly three-lane path. Preserve character proportions, bandanna, seams, nose, ear construction, and controlled copper accents. Each vignette has one focal action and readable thumbnail values. No text, letters, score marks, UI controls, montage, extra characters, or copied franchise designs.

### Tutorial illustration correction

> Use the supplied phone, room, hands, and toy masters. Depict only the requested actual gesture in each separate plate. Keep phone geometry, hand anatomy, lighting, scale, and outline weight consistent. Make each contact unmistakable and leave the surrounding reading margin visually quiet. Draw only the specified number of hands, fingertips, contacts, and motion paths. No lettering, extra gesture suggestions, ornamental arrows, baked labels, or unrelated threats. A still-life flashlight or phone alone is not a gesture illustration.

## Artwork handoff criteria

- Each control and state is a real authored image, identified by what the source actually depicts.
- Matching states share their intended silhouette and label-safe area.
- No lettering is baked into background/control imagery; Schoolbell proof text is separate.
- No red/yellow/blue/white extraction debris, detached matte islands, or rectangular background patches remain around transparent art.
- Fine rule ends, tick tips, folds, stitches, and essential outlines survive the final-size view.
- A control remains readable as a shape before adding its label.
- Foreground figures retain the approved cast identity and do not require a glowing outline to separate from the room.
- Source sheets, isolated images, and visual proofs are distinguishable; a contact sheet is not a substitute for the individual deliverables.
- A missing gesture, state, or action pose is reported as missing, never filled with an unrelated crop or an invented duplicate frame.
- Review the actual isolated art on both light and dark backgrounds and at small reading size. Do not declare visual parity with the benchmark from a source-size sheet or a numerical self-score.
