# Assignment 1 presentation — design 1.1

The deck has **22 main slides and one team appendix** (23 total), in simple English with Vietnamese speaker notes. It keeps the white background, dark text, Carlito type, HCMUT logo and page numbers. Game rules remain standard-v4.

- `Way_Over_Bedtime_Assignment1.pptx`: editable slides.
- `Way_Over_Bedtime_Assignment1.pdf`: matching viewing copy.
- `Way_Over_Bedtime_Speaker_Notes_VI.md`: the embedded notes as text.
- `../prototype/index.html`: local interactive screen walkthrough. Slide 12 links to it; if the viewer blocks local links, open the HTML file manually.

## Five parts

1. Idea and scope: research → design choices; Must / Should / Could.
2. How to play: shared controls, a three-night comparison, threats, use case and acceptance examples.
3. Screens and experience: complete flow, mockups, error/retry states and safe Resume.
4. App design: app/backend/database, a submission sequence, Guest–Run data model, API examples and mobile quality goals.
5. Review and next steps: requirement → screen → owner → check, planned usability review and A02 roadmap.

## Rubric coverage

| A1 criterion | Main slide evidence |
|---|---|
| 1.1 Problem / elicitation | 3: five interviews, design responses and remaining questions |
| 1.2 Functional requirements | 4: priorities; 5–8: rules, player tasks and observable pass/fail |
| 1.3 Quality / mobile constraints | 13: interruptions; 18: measurable goals, platform, permissions and limits |
| 1.4 Architecture | 14–15: Unity → FastAPI → PostgreSQL; app layers and submission sequence |
| 1.5 Data / API | 16–17: Guest 1-to-many Run, storage boundaries, endpoints and result examples |
| 1.6 UI / UX | 9–13: navigation, mockups, Pending/Retry and clickable prototype |
| 1.7 Traceability | 19: concrete requirement → screen → app owner → planned check examples |

The slides summarise the report. They do not claim completed usability, Unity, backend or device tests. Interview feedback concerns the genre; Shadow and the leaderboard are team proposals. Example names/scores in mockups are fictional.

## Rebuild

Requires Python 3, `python-pptx`, Carlito and LibreOffice (or the existing ONLYOFFICE fallback):

```sh
python docs/assignment-1/presentation/generate_slides.py --pdf
```

Slide 10 introduces the black/white pixel style and characters; slide 11 shows Choose Night, Result and Leaderboard captures. The one-minute demo route is in slide 12 notes and the prototype README.

Native diagrams, text and pixel characters remain editable. UI screenshots are embedded PNG captures; edit the HTML and rerun `../prototype/capture_mockups.py` before rebuilding the deck. Shared source: `../assets/pixel-sprites.json` and `../assets/mockups/`. The school logo comes from the report's `../assets/hcmut-logo.png`; future external implementation assets still need author/licence review.
