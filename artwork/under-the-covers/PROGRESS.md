# Under the Covers implementation progress

## Foundation checkpoint

- Archived the approved concept images, style sheet, both type comparisons, font files and notices, proof source, editable composites, and color tokens.
- Created a text-free Home bedroom production plate from the approved composition. It is pending Unity composition review.
- Added opt-in PrimeTween press/release support for controls with a serialized decorative child. The existing controls keep their current presentation until explicitly migrated.
- The original workspace was clean at the start.

## Remaining

- Finalize the font contours and spacing, import TMP assets, and verify on Unity and Android.
- Finish artwork layers and custom component sprites. Author and save the Home and Settings hierarchies, bind the controls, and finish the PrimeTween and interface audio treatments.
- Capture the native Game View, demonstrate editable hierarchies after reopening, run regressions and hardware checks, then request approval for the two-screen slice.

## First serialized slice

- Authored Home and shared Settings in the two existing meta prefabs with separate room, folio, paper and thumb sprites, and the new TMP fonts. The targeted authoring command protects already migrated pages from recreation. Unity batch authoring passed in an isolated checkout.
- Built the original TTF with overlap cleanup and an OpenType kerning table. Verified 86 mapped characters and the requested specimen coverage. Unity generated three static SDF fonts. Phone readability and visual kerning still need review.
- Added a native Game View capture command. Reopened the isolated Unity project and captured Home and both Settings tabs. The first-pass frames are under `docs/ui-redesign/under-the-covers/slice-review/`. The first render exposed compact-screen geometry and artwork differences. A follow-up authoring pass updated normal layout bounds and primary type sizes, pending recapture.
- Continue with production geometry and custom controls, layered atmospheric motion and UI audio. The approval checklist remains open. No other screens were migrated.

- The updated 1280×720 captures and side-by-side comparisons are archived. Edit Mode passed 65/65 and Play Mode passed 36/37. The lone duplicate-touch attack test reproduced with original UI prefabs and motion restored. Android device, animation recording, Inspector evidence and the full responsive matrix remain outstanding.

## Production refinement

- Compared the approved screens directly with the 1280×720 native Unity captures. The first pass had the correct room art but reused bright rectangular borders, placed Settings tabs outside the panel, and switched both screens to the compact layout based on DPI and Canvas scale. The visible font sizes were inconsistent with the approved compositions.
- Rebuilt the two authored page regions without the legacy width and footer drivers. Normal composition now uses normalized safe-area anchors regardless of pixel size. The compact layout uses separate type sizes as a base for the accessibility multiplier and wider text rows.
- Home uses the original trimmed wordmark, isolated irregular Play and Nights slips, original blanket navigation marks, separate sound icon and tally accents. Settings uses its own illustrated bedroom, torn folio, foreground blanket, live stitched sliders with full-size folded handles, paper tabs and drawn check states.
- Added a scoped PrimeTween component for paper press, focus and selection and a page component for entrances, Settings exit and slow moonlight drift. Existing Button actions, slider bindings, settings storage and transition routes were retained. Added a quiet, original title-only paper tap.
- The first refinement showed unresolved text overflow at 200%. The second adjusted the compact type roles. The third enlarged the Sound, tab and slider label bounds and corrected touch separation on the reduced-resolution viewport. See the updated review for the rendered results.

- Rebound the artwork after Unity's switch to full-rectangle single sprites. Verified the final binding in Unity and recaptured the screens. This preserved disconnected pencil strokes in the speaker, sound, and tally artwork.
- Archived 62 native annotated Game View frames as full-size primary evidence and responsive contact sheets. The runtime audit found no issues in the 61 menu/Settings states, and the rendered font log reported no overflow. Verified the slider fill and labels, a real slider pointer tap and drag, persisted Display toggles, and returning to Home. Captured a PrimeTween sequence and the saved Scene, Prefab Mode, and theme Inspector.
- Final regression results were 65/65 Edit Mode and 36/37 Play Mode. The duplicate-touch failure matches the prior unmodified-UI baseline. The local implementation is ready for visual review. Physical Android validation remains open. The next phase remains closed until the user explicitly approves Home and Settings.

## Paused checkpoint — Home and Settings polish and expansion

**Implementation is paused.** Unity 6000.3.8f1 compiled and serialized both authoring passes in an isolated checkout. The resulting scenes, prefabs, theme asset and sprite metadata have been copied into the project. The saved work remains in the working tree. No commit was made. Existing user changes, including `Assets/_Recovery`, were preserved.

### Saved work and evidence

- **Home and Settings polish.** `UnderTheCoversSlice` adds the opaque backing, authored page groups, more icon spacing, narrower large-text slips, corrected wordmark margins, and the window-aligned light layer. Settings puts the foreground under the folio and retains essential control art above both. `PaperPage` holds the outgoing room during both directions of the crossfade, cancels interrupted transitions, and supports a direct reduced-motion swap. `PaperControl` checks the current animated alpha/scale before creating a tween. The sampled sequence emitted no equal-end-value warning and showed no legacy bedroom frame. The [polish review](../../docs/ui-redesign/under-the-covers/polish-review/) contains settled frames, normal and reduced-motion frame sequences, and interaction evidence. The recordings are silent. The polish matrix was taken before a final four-item compact Home text-height correction. The corrected height is saved, but that matrix has not been repeated.
- **Production theme.** `Assets/UI/Resources/UI/UnderTheCoversTheme.asset` owns Bedroom Pencil, Atkinson, the production palette, paper sprites and motion settings. `UiTheme.asset` remains the legacy fallback for unmigrated content. `PaperPage`, `PaperControl`, `PaperChapter` and the production-aware parts of `UiFactory` support authored and dynamic UI. Font files, font sources, original approved plates and new production art remain archived. The original letterforms were preserved in this pass.
- **Expansion authored, visual finishing in progress.** Night Selection now has distinct chapter art and light/coal stock. Records, History, Badges, Leaderboard, Guest and Submissions have production tabs, anchored themed folios and selected spot artwork, but populated data variants and smaller empty/error/loading compositions still need visual finishing. The three briefings, Help, Pause, countdown, confirmations, and HUD have production bindings and styling. HUD art is still limited to controls/type and the captured bedroom HUD states did not show the phone/Flashlight interaction. Help interaction variants, the in-game terminal overlay and the new illustrated scene-loading curtain still need final runtime evidence. ResultShell now has a larger result note and original threat portraits graded separately for outcomes, and the three victories share an illustrated dawn room with night-specific vignettes. The [expansion review](../../docs/ui-redesign/under-the-covers/expansion-review/) preserves 34 native 1280×720 frames. The latest capture run found zero layout-audit issues in those captured states. Its final result frames still need full-size visual sign-off.
- **Affected project files.** Authoring and preservation guards live in `Assets/Editor/{UnderTheCoversSlice,UnderTheCoversExpansion,UiRedesignBuilder}.cs`. Serialized prefabs include `MetaViews`, `GameplayMetaViews`, `Guidance`, `NightBriefing`, `PreparationPanel`, `Confirmation`, `ResultShell` and `Artwork/Prefabs/Pause.prefab`. The three gameplay scenes carry the HUD, briefing and terminal type bindings. `MetaMenuController`, `MetaMenuView`, `RunResultPresenter` and `UiSceneTransition` carry view/state integration. Runtime sprite exports are in `Assets/Artwork/UnderTheCovers/`. The caption, tab and paper animation changes remain presenter-side. Gameplay gesture rules and save/API contracts were not changed.
- **Validation limits.** The latest expansion compiled and entered Play Mode. The last comprehensive run, from the previous slice, passed 65/65 Edit Mode and 36/37 Play Mode. Duplicate-touch attack damage reproduced with the original UI restored. This pass did not rerun the suites or fix that gameplay defect. The isolated virtual-display Editor logged a Unity Search indexing exception while Game View captures continued. Unity MCP and physical Android remained unavailable. APK, profiling and device audio checks are pending.

### Resume here

First open `expansion-review/defeat-1-Mother.png`, `defeat-2-Father.png`, `defeat-3-Shadow.png`, the obstacle and dawn frames at full size. Compare the left note, portrait scale and outcome hierarchy against the archived Defeat concept. Refine ResultShell and capture only the changed outcomes at 1280×720, 100% text, a standard safe area and normal animation. Then finish the data-state artwork, Help sequence, in-game HUD/terminal and loading details at that same reference format. Use the isolated native Game View path if Unity MCP remains unavailable. Leave the comprehensive matrices and delivery checks to the phases below.

### Remaining workflow

1. **Phase A — Reference-resolution production.** Use 1280×720, 16:9 landscape, 100% text, standard safe area and normal animation. Work one family at a time. Run compilation and targeted checks for the affected screen only. Capture and inspect that family at the reference resolution. Retain the existing safe-area, accessibility and adaptive layout architecture. The approved art direction, detail and motion expectations still apply.
2. **Phase B — Responsive and accessibility batch.** Once the major screens meet the visual standard at the reference resolution, batch alternative aspect ratios and resolutions, 150% and 200% text, mirrored landscape cutouts and device readability. Correct layout and layering without dropping features or reducing the artistic standard. Record physical-phone availability explicitly.
3. **Phase C — Final regression and delivery.** Run the full Edit Mode and Play Mode suites, investigate the duplicate-touch failure with an isolated baseline, profile on supported hardware when available, validate motion and audio, finish visual review, build the APK, and document external validation limits.

Do not automatically resume after this checkpoint.

## Paused checkpoint — Phase A production refinement

Implementation is paused at the user's request. The previous saved checkpoint is on GitHub `main` at `b6f97f3f`. This checkpoint records the Phase A refinement described below. The user's `Assets/_Recovery` files remain outside the checkpoint. The earlier Phase A, B and C workflow above still applies.

### Saved implementation

- Night Selection uses expanded chapter illustrations, colder torn stock for locked chapters, a visible title hierarchy and illustrated Back navigation. Progression and chapter actions are still bound to existing data.
- Records, History, Badges, Rankings and Submissions use a ruled, editable `PaperLedgerRow` prefab, custom list scrollbars and illustrated badge stamps. Local fixtures exercised empty and populated lists, pending and rejected uploads, and both guest states. Existing guest and submission requests are unchanged.
- Help shows both phone swipe directions, uses distinct music example labels and retains the three instructional pages. Briefing copy and panels were adjusted after reviewing all three nights. The revised Night 3 briefing and Shadow Help copy fit at the reference size.
- All three phone HUDs now use textured paper stock with their existing live counters. The existing Night 3 flashlight control and hold behavior were retained. The terminal views use the authored room and the relevant threat portrait or obstacle vignette. Scene navigation uses the serialized `SceneCurtain` prefab with unscaled PrimeTween fades. Modal covers now conceal a themed page's content while keeping its room visible.
- ResultShell uses illuminated victory art, enlarged defeat portraits and an editable result ledger. Five new Panda illustrations depict the fight, jump and lane outcomes using existing game artwork. The exports and their reproducible Pillow scripts are saved in `Assets/Artwork/UnderTheCovers` and `sources/production`.
- Unity authored and saved `MetaViews`, `Guidance`, `NightBriefing`, `ResultShell`, `PaperLedgerRow`, `SceneCurtain` and all three gameplay scenes. The scoped menu commands live in `Assets/Editor/UnderTheCoversExpansion.cs`. Runtime changes are in `MetaMenuController` and the related presenters and paper UI components under `Assets/Scripts/UI`. Home, Settings and the approved references were carried forward.

### Evidence and remaining work

- The [Phase A review](../../docs/ui-redesign/under-the-covers/phase-a-review/) preserves 45 native Unity 6000.3.8f1 Game View captures at 1280×720, text scale 100%, standard safe area and normal motion. The run entered all three nights and verified that the real Title-to-Night-1 action completed through the new scene curtain. The first iteration and its detected layout issues are archived alongside the updated frames.
- The latest layout audit reports eight messages for two underlying geometry issues. Night Selection's heading needs a taller title region. The result heading and night number need more clearance on the three threat defeats and three victories. Phase A remains open.
- Compilation and targeted Play Mode captures succeeded. The virtual-display Editor still logged the pre-existing Unity Search indexing exception. No comprehensive suites, physical Android validation, live leaderboard API calls, audio recording or new motion recording were performed. The previous 65/65 Edit Mode and 36/37 Play Mode baseline remains the only full regression result. The duplicate-touch attack failure is still open.

### Resume here

At 1280×720 and 100% text, adjust the normal Night Selection title bounds in `UnderTheCoversExpansion.Chapters`, then separate the night number from the result heading in `UnderTheCoversExpansion.Result`. Run only **Author chapter cards** and **Author run outcomes** for those changes. Recapture Night Selection and the six affected outcomes, inspect the full-size files against the archived references, and confirm the two layout findings are cleared. Then finish the remaining reference-resolution visual review and targeted menu/navigation smoke tests before Phase B. Resume only on the user's instruction.
