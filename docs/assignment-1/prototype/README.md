# Screen walkthrough — design v0.9

Open `index.html` directly in a browser. No install or server is required. Use the buttons in the device panel as proposed player controls; the separate reviewer controls simulate events. This is a design prototype, not Unity gameplay, gesture/timing performance, a backend or a user study. Reload resets all demo state.

Suggested review:

1. Try locked Night 3; start Night 1 and preview victory. Verify Night 2 unlocks.
2. Open Records and Leaderboard from Menu without playing.
3. Review parent warning/closed eyes and Shadow defence. Use Ordinary release to inspect reset copy.
4. Choose Late Shadow interruption, Resume, Flashlight during preparation, end preparation, then advance the beam by 0.2 s. The preserved 1.8 s progress can finish with 0.2 s left.
5. From victory choose Submit. Try an invalid nickname and a valid one. Set offline, submit to see Pending, reconnect and Retry.
6. Preview save failure; retry saving before submission.
7. Simulate a lost deletion response; Retry confirms deletion while the local campaign stays.
8. Preview token loss; check that the screen does not promise recovery of an old guest.

`index.html?test=1` runs eight automated checks of this mock screen model: locked-night rejection, next-night unlock, frozen preparation, late-interruption survival, ordinary-release reset, offline Pending, retry acknowledgement state and deletion retry preserving campaign. These passed in a local headless Chromium run on 5 November 2026. They do not execute a database, network request, native accessibility adapter or physical touch.

Participant review is still pending. Use anonymous labels and record task success, assistance, wrong turns and actual comments rather than treating automated checks as usability findings.
