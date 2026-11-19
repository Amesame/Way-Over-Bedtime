# First Play Mode review

These diagnostic Game View frames came from the first serialized Home and Settings pass in an isolated Unity 6000.3.8f1 editor checkout. They are not the approval set. The compact Home layout and old Settings control geometry visibly diverge from the approved references. Art layering, styled controls, motion, and responsive and device validation remain open.

See the [approved references](../../../../artwork/under-the-covers/approved/) and [progress](../../../../artwork/under-the-covers/PROGRESS.md).

## Fixed-resolution follow-up

The `1280-*.png` frames show the revised layout in the same isolated Editor, at 1280×720, 100% text, and a simulated 160 dpi. Home now puts Play and the wordmark on the left. The wordmark still needs a larger crop and the utility strip needs its original icon treatment. Settings still needs the approved irregular folio silhouette, selected paper tab, stitched rails, checkbox marks, and control sizing. The same bedroom plate currently serves both views. These are development captures and the approval gate is open.

## Regression evidence

Unity 6000.3.8f1 compiled and serialized both prefabs. Edit Mode passed 65/65. The full Play Mode suite passed 36/37. `StuckDuplicateTouchId_DoesNotToggleEyesAndAllowsAttackTaps` expected Panda's health to fall to 59 and observed 60. The baseline comparison is tracked separately. No Android device was connected.

The same failure reproduced with both original UI prefabs and the original motion component restored in the isolated checkout. See `baseline-touch.xml`.

## Refined vertical slice

These captures supersede the first-pass diagnostics. They are native Game View frames from the reopened local copy of Unity 6000.3.8f1. The approved references are left in the side-by-side images.

| Evidence | Files |
|---|---|
| Main Menu | [Native 1280×720 frame](refined/1280x720-100-home.png) · [Approved vs. runtime](refined/home-reference-and-runtime.jpg) |
| Settings | [Audio](refined/1280x720-100-audio.png) · [Display](refined/1280x720-100-display.png) · [Checked controls](refined/display-checked.png) · [Approved Audio vs. runtime](refined/settings-reference-and-runtime.jpg) |
| Typography | [Game View specimen](refined/unity-font-specimen.png) · [TMP components, materials, rendered glyph fonts and overflow](refined/fonts.txt) |
| Responsive | [16:9](refined/matrix-1280x720.jpg) · [18:9](refined/matrix-1440x720.jpg) · [19.5:9](refined/matrix-1560x720.jpg) · [20:9](refined/matrix-1600x720.jpg) · [4:3](refined/matrix-1024x768.jpg) · [Reduced resolution](refined/matrix-691x389.jpg) · [Mirrored cutouts](refined/matrix-cutouts.jpg) |
| Editability | [Reopened scene](refined/editmode.png) · [Prefab Mode](refined/prefab.png) · [Theme Inspector](refined/inspector.png) |
| Feedback | [PrimeTween Game View frame sequence](refined/prime-tween.mp4) · [Slider and toggle verification](refined/interaction.txt) |

The responsive sheets use Home, Audio and Display in columns and 100%, 150% and 200% text in rows. The 54 normal matrix states, six mirrored 7.5% Canvas safe-area simulations, and checked Display state produced no issues in the runtime layout audit. The 62nd annotated frame is the typography specimen. Capture DPI was simulated at 160. The [capture manifest](refined/frames.txt) records the actual screen size, active scene, text scale, and Canvas safe-area anchors. The recording is a sequence of captured Game View frames at a fixed playback rate and has no sound.

The authored captions use the intended font and its matching material. The captured character-font audit resolved Bedroom Pencil and Atkinson directly with no overflow. Bedroom Pencil's approved glyph contours were retained. The visual difference comes from prescribed font roles, larger display proportions, optical sizes for the compact arrangement, and explicit kerning. The original logo has its transparent margins trimmed, with the lettering and small illustration preserved.

The native preview helper is archived as [SlicePreview.cs](refined/SlicePreview.cs). Run it from an isolated Editor checkout for reproducibility. It creates per-run isolated preferences, renders normal Game View frames, and tests state through the existing views and controls. Device audio, physical touch feel, contrast on an actual phone, and Android performance budgets remain unverified because no physical Android device was connected. Unity MCP was unavailable and the native Editor path supplied runtime evidence.

### Refined regression results

The final import passes the authored-art binding check. Unity reported 65/65 [Edit Mode tests](refined/editmode-tests.xml) and 36/37 [Play Mode tests](refined/playmode-tests.xml) passed. The only failure was the duplicate-touch attack assertion. It previously produced the identical expected 59/actual 60 result with the original UI restored, and the gameplay input code was not changed in this refinement.

The [authoring verification](refined/prefab-persistence.txt) records a serialized Inspector edit in the isolated checkout. The Settings title value and prefab GUID both survived a rerun of the authoring command.

Production files live in `WayOverBedtime/Assets/Artwork/UnderTheCovers/`. The refined pass uses HomeBedroom, CroppedWordmark, HomePlaySlip, HomeNightsSlip, PressedSlip, Moonbeam, three Home tally sprites, RecordsMark, LeaderboardMark, SettingsMark, HelpMark, and SoundMark. Settings uses SettingsBedroom, SettingsBlanket, TornFolio, RadioWaves, MusicMark, EffectsMark, FolioTabPaper, FolioTabCharcoal, TabRule, StitchedRail, StitchedFill, FolioThumb, CheckboxFrame, CheckboxCheck, and ReturnMark. PaperTap is the original shared menu feedback clip.
