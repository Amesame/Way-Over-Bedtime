# Revision 2 design and implementation

This revision replaces the rejected universal scrolling-page architecture. See [the evidence report](report.md) for verification status.

## Root causes

- The first iteration's `Page()` wrapped every page and its actions in a ScrollRect. Headers and Back/primary controls were part of the growing content.
- Flexible button widths and uniform minimum heights provided no screen-specific height budget. `ResponsiveCards` could become an unbounded vertical stack.
- `UiFactory.Fill()` put the same sliced material on backgrounds, viewport surfaces, and controls. Scaling large surfaces exaggerated texture distortion and brown rectangles.
- `UiTouchTarget` changed standalone RectTransforms at runtime, competing with authored layout geometry.
- Full-screen pages could stay visible under other pages. This produced ghost headings and navigation; Pause also retained the gameplay Pause control.
- Heading/subtitle/status roles were concatenated into strings. Typography scaling enlarged those strings without an alternate composition.
- The guest form shared a status label located on the Rankings tab, so registration failures could be invisible.

The baseline Canvas is now one 1280×720 scaler per scene with a 0.5 width/height match. This retains the existing artwork coordinates while supporting different landscape aspect ratios. Full-bleed bedroom art is separate from safe-area controls. A centered frame owns a maximum width of 1120 and 32-unit side margins. `UiContentWidth` is its sole width owner.

## Visual system

The supplied Little Nightmares reference informs the quiet central focal point and restrained navigation. Don't Starve informs the integration of authored illustrations and expressive headings. Existing bedroom, character, minigame, gesture, and icon sprites are retained; neither reference is copied.

| Role | Treatment |
|---|---|
| Primary text | Warm paper `#F0E1C6` |
| Secondary text | Aged paper `#CBB89F` |
| Focus/selection | Lamplight `#D6AE73`, with a visible tab underline |
| Completion | Dawn `#B7C39A` and a check symbol |
| Destructive/error | `#DB9A8D`, explicit wording and confirmation |
| Headings | Bitter Semibold, normally 38 units |
| Body and controls | Source Sans 3, normally 22–28 units |
| Night number | Separate 20-unit kicker |
| Spacing | 4/8/16/24/32-unit rhythm; fixed footer grids use 16 horizontal and 8 vertical gaps |
| Buttons | Quiet text-led secondary controls; low-opacity paper surface for the primary action |
| States | Text/icon for locked, available and cleared; disabled captions remain legible |
| Motion | Unscaled 180 ms entrance, 180/220 ms scene fades, 70/110 ms press/release; reduced-motion preference honored |

Text remains at the selected 100–200% size. At enlarged sizes, the composition changes: chapter and campaign entries paginate, briefing instructions paginate according to measured text height, result artwork gives space to the summary, and Home utilities form two rows. No automatic font shrinking conceals overflow.

## Screen compositions

- **Home:** central illustrated logo, prioritized Play action, Nights route, subdued utility navigation and sound requirement. The bedroom remains the stage.
- **Pause:** one centered title, Resume, compact paired secondary actions, and a distinct End Night confirmation. Gameplay input and the duplicate HUD Pause control are blocked while the modal owns interaction.
- **Chapters:** three illustrated entries at normal size. Each separates night number, title, game, availability, best time and action. Objectives/threat instructions live in briefing. Large type uses one entry at a time.
- **Settings:** Audio and Display tabs with separate labels and values, compact sliders, and On/Off options. Save failures use a readable dialog.
- **Records:** Campaign, History and Badges views. Campaign entries have explicit availability/completion symbols and best times. History alone grows vertically. Badge empty and earned states are separate content.
- **Leaderboard:** Rankings, Your guest and Submissions tabs. Rank/player/time columns and night selection remain structured. Ranking/submission lists scroll inside their regions. Loading and request responses use dialogs; names/times publicity and guest deletion disclosures remain visible.
- **Help:** three topics, gesture art, playable cue examples, fixed navigation; long instructions have a dedicated reading viewport.
- **Briefing:** separate night number/title, objective and bedroom instructions, game illustration and fixed Start/Help actions. Enlarged instructions use measured pagination.
- **Results:** separate night number/title, game/time/save outcome, authored outcome art and fixed actions. All three victories and five defeats use their own content. Save retry and explicit abandonment remain available.
- **Gameplay and preparation:** phone-contained counters and HP/progress, persistent flashlight interaction, readable Pause access, and a three-line preparation prompt: heading, large numeral, short hold instruction. No decorative dot separators.

## Ownership and preservation

`UiScreenComposer` and `UiAdaptiveComposer` serialize layout and component references at authoring time. Runtime coordinators bind behavior to those references. `UiSectionTabs`, `UiEntryPager`, and `UiReadingPages` handle progressive disclosure. `UiInputGate` owns contact/modal routing. `UiLayoutAudit` is editor-only and supplements visual review.

Standard rules, save schema, guest tokens, API payloads, run IDs, music cues and gameplay models retain their contracts. Core gameplay files changed by the earlier approved implementation are retained; this revision focuses on presentation and its flow defects.
