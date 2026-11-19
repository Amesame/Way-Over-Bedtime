# WayOverBedtime UI redesign

The current implementation and evidence are documented in [revision 2](revision-2/report.md). That report supersedes the rejected [first iteration](revision-1.md) and its `validation.json`.

The shared generators now author fixed screen regions, centered content, tabs, and enlarged-text variants. Essential navigation stays outside scrolling regions. Growing records, ranking lists, submissions, and long Help instructions have dedicated content viewports.

Rebuild with `UiRedesignBuilder.BuildAll()` outside Play Mode. Verify the six scenes with `UiSceneVerifier.Verify()`. In Play Mode, run `UiResolutionAudit.BeginAll()` for actual Game View resolution checks at 100%, 150%, and 200% text. Reports go to `revision-2/layout-results-*.json`; runtime camera renders go to `captures/r2-runtime-text*.png`.

These editor checks do not certify Android physical sizing, keyboard behavior, accessibility, grip, audio recognition, or performance. Hardware acceptance requires a connected device.
