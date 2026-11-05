#!/usr/bin/env python3
"""Generate the 26-slide design deck; optionally export its PDF with LibreOffice."""
from pathlib import Path
import argparse
import shutil
import subprocess

from pptx import Presentation
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE, MSO_CONNECTOR
from pptx.enum.text import MSO_ANCHOR, PP_ALIGN
from pptx.util import Inches, Pt

ROOT = Path(__file__).resolve().parent
BASENAME = "Way_Over_Bedtime_Assignment1"
FONT = "Liberation Sans"
BG = "10182A"
PANEL = "1B2941"
PANEL2 = "263951"
WHITE = "F1F5FA"
MUTED = "B7C7D9"
GOLD = "FFC76B"
TEAL = "6FE0CC"
RED = "FF8C94"
INK = "10182A"

# All illustrations are authored DrawingML shapes, not imported artwork.
prs = Presentation()
prs.slide_width = Inches(13.333333)
prs.slide_height = Inches(7.5)
prs.core_properties.title = "Way Over Bedtime - Assignment 1"
prs.core_properties.subject = "Design 1.1 - three minigames and distinct threats"
prs.core_properties.author = "Way Over Bedtime team"
prs.core_properties.keywords = "standard-v4, design only, authored vector illustrations"


def color(value):
    return RGBColor.from_string(value)


def shape(slide, x, y, w, h, fill=PANEL, line=None, kind=MSO_SHAPE.ROUNDED_RECTANGLE):
    item = slide.shapes.add_shape(kind, Inches(x), Inches(y), Inches(w), Inches(h))
    item.fill.solid()
    item.fill.fore_color.rgb = color(fill)
    if line:
        item.line.color.rgb = color(line)
        item.line.width = Pt(1.2)
    else:
        item.line.fill.background()
    return item


def text(slide, x, y, w, h, value, size=22, fill=WHITE, bold=False, align=PP_ALIGN.LEFT):
    box = slide.shapes.add_textbox(Inches(x), Inches(y), Inches(w), Inches(h))
    tf = box.text_frame
    tf.clear()
    tf.word_wrap = True
    tf.margin_left = tf.margin_right = Inches(0.025)
    tf.margin_top = tf.margin_bottom = Inches(0.015)
    for i, line in enumerate(value.split("\n")):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.text = line
        p.alignment = align
        p.font.name = FONT
        p.font.size = Pt(size)
        p.font.bold = bold
        p.font.color.rgb = color(fill)
        p.space_after = Pt(8)
    return box


def line(slide, x1, y1, x2, y2, fill=MUTED, width=2):
    item = slide.shapes.add_connector(MSO_CONNECTOR.STRAIGHT, Inches(x1), Inches(y1), Inches(x2), Inches(y2))
    item.line.color.rgb = color(fill)
    item.line.width = Pt(width)
    return item


def tag(slide, x, y, label, fill=TEAL, w=2.0):
    shape(slide, x, y, w, .34, fill)
    text(slide, x+.08, y+.015, w-.16, .28, label, 12, INK, True)


def base(title, section="DESIGN 1.1"):
    s = prs.slides.add_slide(prs.slide_layouts[6])
    s.background.fill.solid()
    s.background.fill.fore_color.rgb = color(BG)
    n = len(prs.slides)
    text(s, .55, .24, 8.9, .32, "WAY OVER BEDTIME  /  " + section, 12, MUTED, True)
    text(s, 11.6, .25, 1.15, .35, f"{n:02d} / 26", 13, GOLD, True, PP_ALIGN.RIGHT)
    text(s, .55, .91, 12.2, .75, title, 32, WHITE, True)
    line(s, .6, 6.96, 12.73, 6.96, PANEL2, 1)
    text(s, .6, 7.05, 12.1, .24, "Assignment 1 - proposed design, not implemented gameplay or backend", 10, MUTED)
    return s


def card(s, x, y, w, h, heading, body, accent=GOLD, body_size=21):
    shape(s, x, y, w, h)
    shape(s, x, y, .055, h, accent, kind=MSO_SHAPE.RECTANGLE)
    text(s, x+.22, y+.20, w-.44, .55, heading, 24, accent, True)
    text(s, x+.22, y+.92, w-.44, h-1.02, body, body_size)


def footer(s, value):
    text(s, .65, 6.40, 12.0, .42, value, 17, MUTED)


def flow(s, labels, y=2.5):
    width = 11.9 / len(labels)
    for i, label in enumerate(labels):
        x = .7+i*width
        shape(s, x, y, width-.25, 1.08)
        text(s, x+.10, y+.18, width-.45, .75, label, 20, WHITE, True, PP_ALIGN.CENTER)
        if i < len(labels)-1:
            text(s, x+width-.27, y+.35, .28, .5, ">", 24, GOLD, True)


def panda(s, cx, cy, scale=1):
    for dx in (-.28, .28):
        shape(s, cx+dx*scale-.15*scale, cy-.37*scale, .3*scale, .3*scale, INK, kind=MSO_SHAPE.OVAL)
    shape(s, cx-.43*scale, cy-.28*scale, .86*scale, .77*scale, WHITE, kind=MSO_SHAPE.OVAL)
    for dx in (-.18, .18):
        shape(s, cx+dx*scale-.095*scale, cy-.04*scale, .19*scale, .23*scale, INK, kind=MSO_SHAPE.OVAL)
        shape(s, cx+dx*scale-.025*scale, cy+.005*scale, .05*scale, .06*scale, WHITE, kind=MSO_SHAPE.OVAL)
    shape(s, cx-.055*scale, cy+.21*scale, .11*scale, .08*scale, INK, kind=MSO_SHAPE.OVAL)


def phone(s, x, y, w, h, game):
    shape(s, x, y, w, h, "080E1A", MUTED)
    shape(s, x+.10, y+.13, w-.20, h-.26, PANEL2)
    shape(s, x+w*.35, y+.07, w*.30, .07, MUTED)
    text(s, x+.19, y+.26, w-.38, .42, game, (9 if w < 2 else 14) if game == "Panda Lane Runner" else (12 if w < 2 else 16), WHITE, True, PP_ALIGN.CENTER)
    if game == "Fight Panda":
        text(s, x+.2, y+.88, w-.4, .5, "60 HP", 23, GOLD, True, PP_ALIGN.CENTER)
        panda(s, x+w/2, y+h*.55, min(w*.9, 2.2))
        text(s, x+.15, y+h-.82, w-.3, .55, "TAP TO HIT", 13, TEAL, True, PP_ALIGN.CENTER)
    elif game == "Jumping Panda":
        text(s, x+.15, y+.86, w-.3, .4, "SCORE 42 / 100", 12 if w < 2 else 17, GOLD, True, PP_ALIGN.CENTER)
        floor = y+h*.71
        line(s, x+.23, floor, x+w-.23, floor, TEAL, 2)
        panda(s, x+w*.35, floor-.44, .65)
        shape(s, x+w*.72, floor-.48, .23, .48, GOLD, kind=MSO_SHAPE.RECTANGLE)
        text(s, x+.15, y+h-.82, w-.3, .55, "TAP TO JUMP", 13, TEAL, True, PP_ALIGN.CENTER)
    elif game == "Panda Lane Runner":
        text(s, x+.14, y+.84, w-.28, .4, "SCORE 12 / 50", 12 if w < 2 else 17, GOLD, True, PP_ALIGN.CENTER)
        tx, ty, tw, th = x+.20, y+1.38, w-.40, h-2.30
        lane_w = tw/3
        shape(s, tx, ty, tw, th, PANEL, kind=MSO_SHAPE.RECTANGLE)
        for boundary in (1, 2):
            line(s, tx+boundary*lane_w, ty, tx+boundary*lane_w, ty+th, MUTED, 1)
        for lane, depth in ((2, .05), (1, .33), (0, .61)):
            shape(s, tx+(lane+.20)*lane_w, ty+depth*th, lane_w*.60, th*.12, GOLD, kind=MSO_SHAPE.RECTANGLE)
        panda(s, tx+lane_w*1.5, ty+th*.86, min(lane_w*.75, .55))
        for lane, label in ((0, "LEFT"), (1, "RIGHT")):
            bx, bw = x+.18+lane*(w-.36)/2, (w-.44)/2
            shape(s, bx, y+h-.68, bw, .40, TEAL)
            text(s, bx+.02, y+h-.64, bw-.04, .30, label, 9 if w < 2 else 12, INK, True, PP_ALIGN.CENTER)


def face(s, x, y, who, scale=1):
    if who == "Shadow":
        shape(s, x, y, .86*scale, 1.12*scale, "070B13", TEAL, MSO_SHAPE.OVAL)
        for dx in (.23,.55):
            shape(s, x+dx*scale, y+.4*scale, .09*scale, .09*scale, TEAL, kind=MSO_SHAPE.OVAL)
    else:
        shape(s, x, y, .86*scale, 1.12*scale, "805C68" if who == "Mother" else "526B86", kind=MSO_SHAPE.OVAL)
        shape(s, x+.12*scale, y+.19*scale, .62*scale, .69*scale, "EDBEA1", kind=MSO_SHAPE.OVAL)
        for dx in (.28,.53):
            shape(s, x+dx*scale, y+.45*scale, .055*scale, .07*scale, INK, kind=MSO_SHAPE.OVAL)
        line(s, x+.31*scale, y+.70*scale, x+.54*scale, y+.70*scale, INK, 1.3)


# 01
s = base("Three nights. Three different games.", "DESIGN OVERVIEW")
text(s, .65, 1.96, 5.7, 1.6, "WAY OVER\nBEDTIME", 49, GOLD, True)
text(s, .7, 4.04, 5.4, 1.10, "Mother. Father. Shadow.\nLearn who is really leaving.", 25)
tag(s, .72, 5.52, "STANDARD-V4", w=2.25)
phone(s, 6.73, 2.07, 1.78, 3.83, "Fight Panda")
phone(s, 8.76, 2.07, 1.78, 3.83, "Jumping Panda")
phone(s, 10.79, 2.07, 1.78, 3.83, "Panda Lane Runner")
# 02
s = base("Players and intended experience", "NEEDS")
card(s, .7, 2.05, 3.83, 3.83, "Short suspense", "Students and young adults\nOne room, three nights\nClear goals on a phone")
card(s, 4.75, 2.05, 3.83, 3.83, "Fair danger", "Distinct music motifs\nDifferent enemy responses\nNo impossible overlap", TEAL)
card(s, 8.8, 2.05, 3.83, 3.83, "Interrupted play", "Sound is required\nPause and safe preparation\nOffline campaign")
footer(s, "Player needs are design assumptions to check, not validated personas.")
# 03
s = base("Research informs design, not proof", "RESEARCH")
text(s, .9, 2.04, 2.0, 1.0, "5", 76, GOLD, True)
text(s, .92, 3.14, 2.4, 1.3, "face-to-face\ngenre interviews", 24)
card(s, 3.8, 2.02, 4.22, 3.96, "What was discussed", "Mobile horror habits\nFear, fairness and saving\nNot a test of this game", TEAL)
card(s, 8.25, 2.02, 4.22, 3.96, "What comes next", "Review the three games\nCheck fake-return clarity\nRecord contrary feedback")
footer(s, "Interview dates and recruitment were not recorded. Game usability is still untested.")
# 04
s = base("One shared loop, three objectives", "GAMEPLAY")
flow(s, ["Reveal phone\nPlay minigame", "Hear music\nChoose defence", "Resolve whole\nencounter", "Resume same\nminigame"], 2.25)
card(s, .75, 3.94, 5.75, 1.92, "Finish the night's objective", "60 hits  /  100 safe obstacles  /  50 safe rows", body_size=20)
card(s, 6.75, 3.94, 5.75, 1.92, "Danger wins a simultaneous finish", "Enemy safety or collision loss comes before victory.", TEAL, 20)
footer(s, "Hidden phone, closed eyes or active inspection freezes minigame simulation, not active elapsed time.")
# 05
s = base("Four gestures, three minigames", "CONTROLS")
for x, head, body in [( .75,"SWIPE UP","Reveal the phone"),(3.87,"TAP","Hit / jump / lane"),(6.99,"SWIPE DOWN","Hide the phone"),(10.11,"HOLD 2+","Close your eyes")]:
    card(s,x,2.08,2.48,2.30,head,body,TEAL,20)
text(s, .85, 4.84, 11.7, 1.12, "Swipe threshold: 48 dp. A second finger cancels a single-contact action.\nLeft / Right and Flashlight consume their own contacts.", 23)
footer(s, "Phone out, eyes open; Playing / MusicLeadIn only. No queued taps, double jump or long press.")
# 06
s = base("Night 1 - Fight Panda", "MINIGAME 1")
phone(s, .9, 1.94, 2.73, 4.24, "Fight Panda")
card(s, 4.17, 2.08, 4.03, 3.65, "60 HP to zero", "One valid tap = 1 damage\nAt least 1 s between hits\nVictory at 0 HP", GOLD)
card(s, 8.45, 2.08, 4.03, 3.65, "Mother only", "Phone out, eyes open\nPlaying or MusicLeadIn\nNo hidden-phone damage", TEAL)
footer(s, "Cooldown freezes with the minigame. Victory is committed exactly once.")
# 07
s = base("Night 2 - Jumping Panda", "MINIGAME 2")
phone(s, .9, 1.94, 2.73, 4.24, "Jumping Panda")
card(s, 4.17, 2.08, 4.03, 3.92, "100 safe passes", "Auto-run, fixed course\nObstacle every 2 s\nFirst crossing at t = 2 s\nEach safe pass scores 1", GOLD, 21)
card(s, 8.45, 2.08, 4.03, 3.92, "Tap while grounded", "Jump lasts 0.8 s\nMiddle crossing at 0.4 s\nActual hitboxes decide\nAny collision loses", TEAL, 21)
footer(s, "Mother + Father. No Shadow. Motion, jump and obstacles resume from the frozen state.")
# 08
s = base("Night 3 - Panda Lane Runner", "MINIGAME 3")
phone(s, .9, 1.94, 2.73, 4.24, "Panda Lane Runner")
card(s, 4.17, 2.08, 4.03, 3.92, "3 lanes, 50 safe rows", "lane-v1, fixed speed\nFirst row: 3 s; then every 3 s\nBlocked lane: Left, Centre, Right\nOne blocked; two open per row", GOLD, 19)
card(s, 8.45, 2.08, 4.03, 3.92, "Tap left / right", "One adjacent lane per tap\nEdge taps ignored; no queue\nEach safe row scores 1 once\nHitbox collision: lose", TEAL, 21)
footer(s, "Start centre. Freeze lane, rows, time and score; retry resets. No jump, slide, powerups or speed increase.")
# 09
s = base("Father leaves. Then comes straight back.", "MOTHER + FATHER")
face(s, .8, 2.03, "Mother", .9)
text(s, 1.8, 2.1, 2.1, .5, "MOTHER", 22, GOLD, True)
flow(s, ["4 s music lead-in", "5 s inspection", "Normal music"], 2.83)
face(s, .8, 4.35, "Father", .9)
text(s, 1.8, 4.4, 2.1, .5, "FATHER", 22, TEAL, True)
labels = ["4 s music lead-in", "5 s first check", "1 s fake leave", "3 s recheck"]
for i, label in enumerate(labels):
    x = 4.0+i*2.12
    shape(s, x, 4.32, 1.97, 1.22, PANEL)
    text(s, x+.08, 4.57, 1.81, .8, label, 18, WHITE, True, PP_ALIGN.CENTER)
text(s, 4.02, 5.72, 8.40, .40, "Unresolved motif throughout; normal music only after recheck.", 19, TEAL, True)
footer(s, "Phone hidden + 2+ fingers every frame through first check, fake leave and immediate recheck.")
# 10
s = base("Shadow is different. Only on Night 3.", "SHADOW + SCHEDULING")
face(s, .83, 2.14, "Shadow", 1.6)
card(s, 2.62, 2.10, 4.65, 3.98, "Hide phone. Keep eyes open.", "4 s music lead-in, 6 s defence\nHold Flashlight for 2 continuous s\nOnly defence time earns progress\nRelease during play resets beam", TEAL, 21)
card(s, 7.53, 2.10, 4.95, 3.98, "One active threat", "Mother: all nights\nFather: nights 2 and 3\nShadow: night 3 only\n4 s grace after whole encounter", GOLD, 21)
footer(s, "Fixed clocks, earliest due first. Ties: Mother > Father > Shadow. Other clocks freeze.")
# 11
s = base("Three nights, distinct rules", "CAMPAIGN")
card(s, .75, 2.02, 3.79, 3.98, "01  Fight Panda", "60 HP\nMother\nLearn hiding and holding", GOLD)
card(s, 4.77, 2.02, 3.79, 3.98, "02  Jumping Panda", "100 safe passes\nMother + Father\nDo not trust a fake leave", TEAL)
card(s, 8.79, 2.02, 3.79, 3.98, "03  Lane Runner", "50 safe rows\nMother + Father + Shadow\nSwitch defence correctly", GOLD, 21)
footer(s, "Win to unlock the next night. Standard-v4 separates per-night leaderboards; prior records stay labeled.")
# 12
s = base("A complete route through the screens", "NAVIGATION")
flow(s,["Menu", "Choose Night", "Bedroom", "Result"],2.2)
card(s,.75,3.92,3.79,2.13,"Before play","Tutorial, Records\nLeaderboard, Settings",TEAL,20)
card(s,4.77,3.92,3.79,2.13,"During play","Pause -> preparation\nResume the same state",GOLD,20)
card(s,8.79,3.92,3.79,2.13,"After play","Retry or Next Night\nOptional guest Submit",TEAL,20)
footer(s,"Only unlocked nights are selectable. Guest setup never blocks offline play.")
# 13
s = base("Three authored phone interfaces", "UI DESIGN")
phone(s,1.10,1.91,2.60,4.25,"Fight Panda")
phone(s,5.36,1.91,2.60,4.25,"Jumping Panda")
phone(s,9.62,1.91,2.60,4.25,"Panda Lane Runner")
footer(s,"No threat banners or visual alerts. Runner obstacles are game content, not bedroom threat warnings.")
# 14
s = base("Listen to the music, not a warning overlay", "MUSIC + ACCESSIBILITY")
card(s,.75,2.05,3.79,3.65,"Mother","Low repeated motif\n4 s lead-in, then inspect\nHide phone + hold 2+\nNormal music after success",GOLD,20)
card(s,4.77,2.05,3.79,3.65,"Father","Unresolved lower motif\nFirst check + fake + recheck\nKeep hiding + holding\nNo musical all-clear early",TEAL,20)
card(s,8.79,2.05,3.79,3.65,"Shadow","Rising dissonant motif\n4 s lead-in, then defend\nHide phone, eyes open\nHold Flashlight for 2 s",GOLD,20)
text(s,.85,5.88,11.7,.38,"Deliberate access limits: hearing-dependent threat cues and a two-finger defence. Keep contrast and large targets.",17,MUTED)
footer(s,"Setup / tutorial / settings: Sound on - music cues are required. No equivalent silent mode.")
# 15
s = base("Freeze fairly. Return deliberately.", "PAUSE + RESUME")
flow(s,["Pause / focus loss\nFreeze + clear touch","3 s preparation\nCue and phase frozen","Resume\nSaved cue position"],2.08)
card(s,.78,3.72,5.75,2.37,"Preserve earned state","Keep cooldown, jump, lane, rows and beam.\nExample: 1.8 s earned + 0.2 s after resume.",GOLD,20)
card(s,6.80,3.72,5.75,2.37,"No free progress or new cue","Preparation adds no time, score or music advance.\nFresh Flashlight press can arm, not earn.",TEAL,20)
footer(s,"Resume cue and game phase together: never replay, skip or advance. Active elapsed excludes pause / preparation.")
# 16
s = base("One owner for each decision", "ARCHITECTURE")
items=[(.78,2.05,3.6,1.25,"C1  Input","Contacts and gestures"),(4.62,2.05,3.6,1.25,"C2  Player + minigames","Phone, games + game audio"),(8.46,2.05,3.6,1.25,"C7  ThreatDirector","Enemy phases + music cues"),(.78,4.18,3.6,1.25,"C5  Screens / lifecycle","Pause via C3"),(4.62,4.18,3.6,1.25,"C3  Run + final result","One terminal decision"),(8.46,4.18,3.6,1.25,"C6  Local / C8  API","Save first, submit later")]
for x,y,w,h,head,body in items:
    shape(s,x,y,w,h)
    text(s,x+.12,y+.12,w-.24,.4,head,18,GOLD,True)
    text(s,x+.12,y+.67,w-.24,.4,body,16)
line(s,4.4,2.68,4.60,2.68,TEAL)
line(s,6.42,3.33,6.42,4.12,TEAL)
line(s,10.26,3.33,7.6,4.12,TEAL)
line(s,4.40,4.81,4.60,4.81,TEAL)
line(s,8.24,4.81,8.44,4.81,TEAL)
footer(s,"C4/C7 enemy music ignores hidden phone / closed eyes. Terminal guard -> safety -> game loss -> win.")
# 17
s = base("Save the result, not an unfinished night", "DATA")
card(s,.75,2.04,3.79,3.99,"Persistent local data","Unlocks, settings, badges\nBests by night + version\n20 recent runs\nPending uploads kept apart",GOLD,20)
card(s,4.77,2.04,3.79,3.99,"Final result","night + minigameId\nobjectiveProgress\nrunId + rulesVersion\nThree threat counters",TEAL,20)
card(s,8.79,2.04,3.79,3.99,"Session only","Phone and contacts\nGame state and clocks\nEnemy phase + cue position\nDiscard on app termination",GOLD,20)
footer(s,"rulesVersion = profileId = standard-v4. Course lane-v1 belongs in GameConfig, not the API.")
# 18
s = base("Results explain what happened", "PROGRESS")
card(s,.77,2.06,5.75,3.92,"Victory","Show objective and active time\nNight-specific best and unlock\nFirst Night / Wide Awake badges\nNext Night, Retry or Submit",GOLD,22)
card(s,6.80,2.06,5.75,3.92,"Defeat","Mother / Father / Shadow\nObstacle collision (nights 2 / 3)\nNo unlock or public submission\nRetry starts a fresh night",TEAL,22)
footer(s,"runId prevents repeated rewards. Failed local save shows Retry, never false success.")
# 19
s = base("Quality targets need device evidence", "QUALITY")
for x,big,small in [( .85,"60 FPS","Rendering goal"),(4.95,"<= 100 ms","Touch response p95"),(9.05,"<= 5 s","Cold launch to Menu")]:
    text(s,x,2.22,3.8,.95,big,40,GOLD,True)
    text(s,x,3.22,3.8,.6,small,22)
text(s,.93,4.43,11.55,1.30,"48 dp swipe threshold at 1x, 2x and 3x density\nLarge targets, contrast and text scaling to 200%\nMeasure on the reference device in Assignment 2",23)
footer(s,"Targets, not measurements. Music volume affects cue audibility; silent play is not an accessibility equivalent.")
# 20
s = base("Online competition stays optional", "GUEST + OFFLINE")
card(s,.77,2.07,5.75,3.99,"Submit a Standard victory","Nickname and explicit consent\nPer-night, per-version leaderboard\nNo email or password\nA guest token cannot be emailed back",GOLD,22)
card(s,6.80,2.07,5.75,3.99,"Keep playing offline","Local campaign remains available\nCached board is clearly labeled\nFailed upload stays Pending\nRetry the same runId",TEAL,22)
footer(s,"Deleting a guest does not erase local campaign progress. Losing a token loses proof of old public identity.")
# 21
s = base("Validate the right game, not 60 global hits", "API CONTRACT")
flow(s,["C6 local save", "C8 HTTPS request", "Validate + deduplicate"],2.13)
card(s,.78,3.74,5.75,2.36,"Victory payload must match","Night 1: FightPanda / 60\nNight 2: JumpingPanda / 100\nNight 3: LaneRunner / 50",GOLD,19)
card(s,6.80,3.74,5.75,2.36,"Version and identity matter","standard-v4 + matching night\n59 s minimum: Night 1 only\nOne runId, one stored result",TEAL,19)
footer(s,"Client results do not prove honest play. Deletion retry receipts expire after 24 h and cannot submit scores.")
# 22
s = base("Review screens before building gameplay", "CLICKABLE WALKTHROUGH")
flow(s,["Select 1 / 2 / 3", "Inspect game UI", "Trigger danger", "Review result"],2.15)
card(s,.78,3.81,5.75,2.22,"Key review scenarios","Father fake leave: keep holding\nNight 3: switch to flashlight defence\nPause late in defence; resume fairly",GOLD,20)
card(s,6.80,3.81,5.75,2.22,"Recovery scenarios","Nickname validation and consent\nOffline Pending -> retry same run\nGuest deletion with lost response",TEAL,20)
footer(s,"docs/assignment-1/prototype/index.html - screen simulation only, no live gameplay or backend.")
# 23
s = base("Evaluate clarity, then test the implementation", "ACCEPTANCE")
card(s,.75,2.05,3.79,3.98,"5 planned reviewers","Explain the three objectives\nRecognize music motifs\nExplain Father's full loop\nUnderstand safe Resume",GOLD,21)
card(s,4.77,2.05,3.79,3.98,"Reuse key test IDs","AT04: three minigames\nAT05: whole parent encounters\nAT11: mapping / unlocks\nAT12: Shadow + scheduling",TEAL,20)
card(s,8.79,2.05,3.79,3.98,"Record real evidence","AT06 / AT10: cue + resume\nSound-required access limits\nNo phone-hide cue muting\nLoss before simultaneous win",GOLD,20)
footer(s,"Target: 4 of 5 explain rules and recovery. Planned reviews are not completed user studies.")
# 24
s = base("Assignment 2 - six relative weeks", "DELIVERY PLAN")
rows=[("01","Project setup, authored assets and installable APK"),("02","Gestures, Fight / Jump / Runner rules and boundary cases"),("03","Mother, Father's fake return, Shadow and scheduling"),("04","Lifecycle, saved progress, guest API and retries"),("05","Comfort, accessibility and device performance"),("06","Full acceptance, clean build and demo evidence")]
for i,(week,body) in enumerate(rows):
    y=1.95+i*.68
    tag(s,.85,y,"WEEK "+week,w=1.42,fill=TEAL if i%2 else GOLD)
    text(s,2.55,y-.015,9.7,.52,body,23)
footer(s,"Relative to the start of Assignment 2, not a claimed course deadline. Status must be Pass, Fail or Blocked.")
# 25
s = base("Play three games. Hear three threats.", "CONCLUSION")
text(s,.86,2.14,11.6,1.42,"Fight Panda. Jump precisely. Change lanes.\nMother checks. Father returns. Shadow waits.",34,GOLD,True)
card(s,.82,4.10,5.73,1.87,"Fair rules, shared controls","Music-led suspense and safe interruption recovery",TEAL,20)
card(s,6.82,4.10,5.73,1.87,"Design now, evidence next","Implement, measure and review in Assignment 2",GOLD,20)
footer(s,"Q&A - campaign, controls, threat rules, data or evaluation")
# 26
s = base("Team plan and visual provenance", "APPENDIX")
card(s,.75,2.03,3.79,3.18,"Duy Khang","2352475\nInput and three minigames\nMother / Father / Shadow\nCross-review API fairness",GOLD,20)
card(s,4.77,2.03,3.79,3.18,"Thanh Dat","2352237\nProgress and result data\nAPI and offline recovery\nCross-review UI errors",TEAL,20)
card(s,8.79,2.03,3.79,3.18,"Minh Hoang","2352359\nScreens and tutorial\nMobile build integration\nCross-review lifecycle",GOLD,20)
text(s,.86,5.49,11.7,.78,"All share device tests, fixes and demo. Planned work, not completed contributions.\nDeck art: team-authored editable vectors. Any future external assets require license review.",18,MUTED)

NOTES = [
"25 giây. Way Over Bedtime là thiết kế game mobile ba đêm trong một phòng. Mỗi đêm có một minigame riêng: Fight Panda, Jumping Panda và Panda Lane Runner. Mẹ có từ đêm 1, bố có từ đêm 2 và Shadow chỉ có ở đêm 3. Đây là thiết kế Assignment 1 phiên bản 1.1, không phải gameplay hay backend đã chạy. Hình trong slide là vector tự tạo, chỉnh sửa được.",
"25 giây. Nhóm hướng tới sinh viên và người trẻ muốn một lượt chơi hồi hộp ngắn trên điện thoại. Mục tiêu là luật dễ hiểu, motif nhạc phân biệt được và quay lại an toàn khi bị gián đoạn. Âm thanh là bắt buộc; không có tín hiệu hình hoặc rung tương đương để chơi tắt âm. Đây là giả định thiết kế, chưa phải persona đã được xác thực.",
"25 giây. Người dùng xác nhận năm cuộc hỏi đáp trực tiếp về game kinh dị nói chung. Nội dung về thói quen, nỗi sợ, công bằng và lưu tiến trình giúp định hướng thiết kế. Chưa ghi nhận ngày và cách tuyển người; chưa ai được tính là đã thử game này. Bước tiếp theo là kiểm tra ba mục tiêu, luật bố quay lại và khả năng hiểu Resume, đồng thời ghi cả ý kiến trái chiều.",
"30 giây. Vòng lặp chung là lấy điện thoại chơi minigame, nghe motif nhạc, chọn phòng thủ, giải quyết toàn bộ encounter rồi tiếp tục trạng thái cũ. MusicLeadIn dài bốn giây và vẫn cho phép chơi minigame. An toàn và điều kiện thua được xét trước chiến thắng. Giấu điện thoại, nhắm mắt hoặc bị kiểm tra làm dừng mô phỏng minigame nhưng không dừng thời gian thành tích hay nhạc enemy. Không có banner, chớp hình, rung hoặc nhãn đếm ngược báo nguy.",
"30 giây. Vuốt lên hoặc xuống đạt 48 dp để lấy hoặc giấu điện thoại. Chạm đúng vùng để đánh, nhảy hoặc đổi làn. Giữ ít nhất hai ngón để nhắm mắt và hủy thao tác một ngón. Nút Left / Right và Flashlight chiếm contact riêng, không phát thêm swipe, đánh, nhảy hay đèn. Runner nhận press/release dưới 48 dp, mỗi chạm đổi một làn liền kề; chạm ra ngoài ở biên bị bỏ qua. Input chỉ khi phone mở, mắt mở và Playing hoặc MusicLeadIn.",
"25 giây. Đêm 1 là Fight Panda và chỉ có mẹ. Panda có 60 HP. Mỗi chạm hợp lệ gây 1 sát thương, cách nhau ít nhất một giây; chạm sớm không xếp hàng. Chỉ đánh khi điện thoại mở và mắt mở. Cooldown dừng cùng minigame, không thể gây sát thương lúc đang giấu điện thoại. HP về 0 mới thắng và kết quả chỉ được chốt một lần.",
"35 giây. Đêm 2 là Jumping Panda, có mẹ và bố nhưng không có Shadow. Panda tự chạy trên đường cố định. Người chơi chỉ nhảy khi đang chạm đất, không có nhảy đôi hoặc hàng đợi. Mỗi cú nhảy dài 0,8 giây, vị trí vượt chướng ngại an toàn ở giữa khoảng 0,4 giây; va chạm dùng hitbox thực tế, không chỉ kiểm tra đang trên không. Chướng ngại đầu đi qua lúc hai giây và lặp mỗi hai giây mô phỏng. Mỗi lần vượt an toàn chỉ cộng một điểm; đủ 100 thì thắng, va chạm bất kỳ thì thua. Khi tạm dừng minigame, cả vị trí chạy, nhảy và chướng ngại đều giữ nguyên.",
"35 giây. Đêm 3 là Panda Lane Runner: tự chạy tốc độ cố định, ba làn, bắt đầu giữa. Course lane-v1 có 50 hàng: hàng đầu qua lúc 3 giây mô phỏng, sau đó mỗi 3 giây. Mỗi hàng chặn đúng một làn theo chu kỳ trái, giữa, phải; luôn hai làn trống. Left / Right đổi một làn mỗi chạm, không xếp hàng, nhảy, trượt, powerup hay tăng tốc. Mỗi hàng an toàn cộng 1 đúng một lần; 50 điểm thắng. Hitbox cùng làn chồng nhau thì thua Obstacle; đổi làn xa điểm giao không gây thua. Thua được xét trước điểm cuối. Giấu phone, nhắm mắt, check/fake/recheck, Shadow defence, pause/preparation giữ nguyên làn, hàng, thời gian course và điểm. Retry về giữa, điểm 0, hàng đầu, UUID mới. Cân bằng mới đề xuất, chưa chứng minh dễ.",
"40 giây. Mẹ có motif thấp lặp lại, dẫn nhạc bốn giây rồi kiểm tra năm giây. Bố có motif thấp hơn, chưa giải quyết: bốn giây dẫn nhạc, kiểm tra đầu năm giây, giả rời một giây rồi kiểm tra lại ngay ba giây. Motif của bố tiếp tục xuyên suốt lần đầu, giả rời và recheck; không có cue, grace hay âm báo an toàn mới trước recheck. Điện thoại phải giấu và ít nhất hai ngón giữ liên tục mọi frame trong cả ba giai đoạn kiểm tra. Nhạc bình thường chỉ trở lại khi toàn bộ encounter thành công. Đây là timing thiết kế, chưa có thử nghiệm cân bằng.",
"40 giây. Shadow chỉ ở đêm 3, dùng motif nghịch âm đi lên. Sau bốn giây dẫn nhạc là sáu giây defence: giấu điện thoại, mở mắt và giữ Flashlight đủ hai giây liên tục trong defence. Đặt tay từ lead-in chưa được cộng tiến trình. Thả tay trong gameplay hoặc thêm ngón làm tiến trình về 0. Nhạc bình thường chỉ trở lại sau thành công toàn bộ encounter. Clock mẹ lặp 12,10,15,11 giây; bố 20,24,18,22; Shadow 14,12,18,16. Chỉ chạy clock hợp lệ khi Playing không có threat; hạn sớm nhất thắng, hòa thì mẹ trước bố trước Shadow. Clock khác đóng băng; enemy vừa xong chỉ tăng chỉ số của nó. Grace bốn giây bắt đầu sau toàn bộ encounter, với bố là sau recheck.",
"30 giây. Ba đêm có mục tiêu riêng. Đêm 1 thắng ở 60 sát thương và chỉ gặp mẹ. Đêm 2 thắng ở 100 chướng ngại vượt an toàn, gặp mẹ và bố. Đêm 3 thắng ở 50 hàng an toàn, gặp cả ba enemy. Thắng mới mở đêm kế tiếp; có thể chơi lại đêm đã mở. Mỗi đêm và rules version có leaderboard riêng. Bản 1.1 dùng standard-v4; record cũ giữ nhãn, không vào bảng hiện tại.",
"25 giây. Menu dẫn tới chọn đêm, tutorial, records, leaderboard và settings. Setup, tutorial và settings nêu Sound on - music cues are required. Music slider ảnh hưởng trực tiếp khả năng nghe cue. Chỉ đêm đã mở mới vào được. Bedroom có Pause và ba giây chuẩn bị. Kết quả có Retry, Next Night khi hợp lệ và Submit tùy chọn cho Standard victory. Tạo guest không chặn chiến dịch offline.",
"30 giây. Ba hình là vector tự tạo, không dùng ảnh hoặc tài sản ngoài. Phone là vùng tương tác: Fight có HP, Jump có điểm, Runner có ba làn, chướng ngại, điểm và Left / Right. Chướng ngại Runner là nội dung minigame, không báo nguy phòng ngủ. Không thêm cảnh báo, nhãn an toàn, bóng báo trước hoặc countdown gameplay. Cửa, tủ và enemy có thể hiện trong encounter thực tế; beam chỉ là tiến trình phòng thủ, không báo enemy đến.",
"35 giây. Mẹ dùng motif thấp lặp lại, bố dùng motif thấp hơn chưa giải quyết, Shadow dùng motif nghịch âm đi lên. Không hứa bốn nhịp bước chân đếm được. Người chơi suy ra nguy hiểm và lúc kết thúc bằng nhạc; không có chữ yêu cầu giữ tay trong fake leave hay nhãn safe khi mở mắt. Nhạc bố không giải quyết ở lần kiểm tra đầu hoặc giả rời. Âm thanh bắt buộc là đánh đổi accessibility có chủ đích, không hỗ trợ tắt âm tương đương. Vẫn giữ tương phản, nút lớn và bố cục rõ; hai ngón là giới hạn khác. Rung tùy chọn chỉ cho hit hợp lệ, chuyển điện thoại hoặc defeat, không báo nguy.",
"35 giây. Pause hoặc mất audio focus đóng băng cue cùng phase, mọi clock, minigame và beam rồi xóa contact. Runner giữ làn, vị trí hàng, course elapsed và điểm. Ba giây chuẩn bị không cộng điểm, thời gian hay beam. Resume từ đúng cue đã lưu, không phát lại, bỏ qua hoặc chạy trước phase. Beam 1,8 giây cần thêm 0,2 giây sau press mới. Sau preparation, clock chạy dù tay chưa đúng. Active elapsed gồm lead-in, check, fake, recheck và defence; loại loading, pause, preparation. App đóng thì về Menu, lượt chưa xong bắt đầu lại.",
"35 giây. C1 giải mã input; C2 sở hữu phone, ba minigame và chỉ âm thanh minigame. C7 sở hữu enemy phase và lịch; C4 trình bày nhạc enemy theo C7. Giấu phone hoặc nhắm mắt không tắt soundtrack enemy. C3 chốt một final result, C5 gửi lifecycle qua C3. Terminal outcome dừng cue đúng một lần; sau đó C6 lưu, C8 submit nếu được yêu cầu. Thứ tự là terminal guard, an toàn và deadline enemy, thua do va chạm, rồi mới thắng minigame. Không có hai kết quả trong một frame.",
"30 giây. Local JSON và backup giữ settings, đêm đã mở, best, badge và 20 lượt gần nhất. Pending upload giữ riêng. Session giữ phone, contact, trạng thái minigame, clock và phase; không save giữa lượt. Final result dùng night, minigameId, objectiveProgress và motherSurvivals, fatherSurvivals, shadowDefences; enemy vắng mặt có bộ đếm 0. Tiến trình FightPanda 0..60, JumpingPanda 0..100, LaneRunner 0..50. rulesVersion = profileId = standard-v4; tài liệu 1.1. Course lane-v1 nằm trong GameConfig, không thêm trường API.",
"30 giây. Kết quả thắng nói rõ mục tiêu, active elapsed, best và unlock. First Night dành cho thắng đêm 1, Wide Awake cho thắng đêm 3, không thêm speed badge chưa cân bằng. Thua phân biệt Mother, Father, Shadow hoặc Obstacle; Obstacle dùng ở đêm 2 và 3. Thua không mở khóa hoặc gửi leaderboard. runId tránh thưởng lặp, save lỗi hiện Retry. Practice không mở đêm, đổi thành tích Standard hoặc submit.",
"25 giây. Mục tiêu là 60 FPS, touch p95 không quá 100 mili giây và cold launch vào Menu không quá năm giây, chưa có kết quả thiết bị. Kiểm tra gesture 47,48,49 dp ở ba mật độ, target lớn, tương phản, chữ menu hoặc form 200% và screen reader native. Cần đo thoải mái khi giữ hai ngón. Nhạc bắt buộc và slider nhạc quyết định cue có nghe được không; không tuyên bố người tắt âm hoặc không nghe được vẫn chơi tương đương. Đây là giới hạn tiếp cận cần công bố, không phải test silent thành công.",
"30 giây. Leaderboard là tùy chọn sau Standard victory, cần nickname và consent. Không có email hoặc password, nên mất token không có recovery qua email và không chứng minh được sở hữu điểm công khai cũ. Local campaign vẫn chơi được. Khi offline, dùng cache có nhãn và giữ lượt Pending để retry cùng runId. Xóa guest không xóa tiến trình campaign local; tạo guest mới phải báo rõ giới hạn này.",
"35 giây. C6 lưu trước rồi C8 gửi HTTPS. Validation đối chiếu night và minigame: FightPanda với objectiveProgress 60, JumpingPanda với 100, LaneRunner với 50. rulesVersion và profileId đều standard-v4. Mốc tối thiểu 59 giây chỉ cho đêm 1. Server kiểm tra metadata, không chứng minh client trung thực. Retry cùng runId trả kết quả đã nhận, không chèn trùng. Receipt xóa guest chỉ retry DELETE trong 24 giờ, không submit. Đây là contract thiết kế, chưa có server thật.",
"30 giây. Mở docs/assignment-1/prototype/index.html để review điều hướng và trạng thái. Chọn từng đêm xem phone UI, rồi dùng điều khiển reviewer mô phỏng mẹ, cả vòng bố giả rời và Shadow chỉ ở đêm 3. Review quy tắc motif, không dùng caption báo nguy làm cơ chế chơi. Kiểm tra pause cuối defence, nickname, Pending, retry và xóa guest mất response. Prototype là mô phỏng màn hình, không thực thi gameplay Unity hoặc backend thật; nút reviewer không phải nút gameplay.",
"35 giây. Dự kiến năm reviewer, mục tiêu ít nhất bốn người giải thích đúng mục tiêu, motif nhạc, cả vòng bố và recovery; chưa phải nghiên cứu hoàn thành. Giữ AT04 ba minigame, AT05 mẹ và bố, AT11 mapping và unlock, AT12 Shadow và lịch. AT06 và AT10 phải kiểm tra giới hạn bắt buộc âm thanh, nhạc enemy không tắt khi giấu phone, pause hoặc mất focus giữ đúng vị trí cue cùng phase và resume không phát lại hoặc nhảy cue. Không có mục tiêu thành công khi tắt âm. Khi triển khai ghi evidence gesture, hitbox, freeze và loss-before-win; không suy prototype thành test gameplay hay API.",
"30 giây. Sáu tuần tính tương đối từ lúc bắt đầu Assignment 2. Tuần một setup và quyền sử dụng assets. Tuần hai triển khai input cùng ba minigame. Tuần ba ghép mẹ, fake return của bố, Shadow và lịch. Tuần bốn làm lifecycle, lưu, API và retry. Tuần năm đo comfort, accessibility và performance trên máy tham chiếu. Tuần sáu chạy acceptance, clean build và demo. Mọi bằng chứng phải ghi Pass, Fail hoặc Blocked, không biến kế hoạch thành kết quả đã chạy.",
"20 giây. Điểm chính là ba mục tiêu khác nhau nhưng dùng chung điều khiển điện thoại và nhắm mắt. Mẹ kiểm tra trực tiếp, bố giả rời đi để kiểm tra lại, Shadow chỉ ở đêm 3 và buộc dùng đèn khi mở mắt. Assignment 1 chốt thiết kế và contract; Assignment 2 mới triển khai, cân bằng, đo và thu evidence. Online không chặn trải nghiệm offline. Mời câu hỏi về game, enemy, data và evaluation.",
"25 giây, chỉ mở khi cần. Nguyễn Duy Khang 2352475 phụ trách input, ba minigame và luật enemy. Nguyễn Thành Đạt 2352237 phụ trách progress, result, API và offline recovery. Trương Phước Minh Hoàng 2352359 phụ trách UI, tutorial và tích hợp mobile. Cả ba cùng review chéo, kiểm tra thiết bị, sửa lỗi và demo. Đây là phân công A2 dự kiến, không phải công việc đã hoàn thành. Art trong deck là vector tự tạo, có thể chỉnh từng shape; tài sản ngoài nếu dùng về sau vẫn phải kiểm tra giấy phép, không nhận là của nhóm."
]


def generate():
    for slide, note in zip(prs.slides, NOTES):
        slide.notes_slide.notes_text_frame.text = note
    pptx_path = ROOT / (BASENAME + ".pptx")
    prs.save(pptx_path)
    lines = ["# Ghi chú thuyết trình - thiết kế 1.1", "", "25 slide chính và 1 phụ lục. Khớp deck standard-v4; thiết kế, không phải gameplay hoặc backend đã triển khai.", ""]
    for i, note in enumerate(NOTES, 1):
        lines.extend([f"## Slide {i:02d}", "", note, ""])
    (ROOT / "Way_Over_Bedtime_Speaker_Notes_VI.md").write_text("\n".join(lines), encoding="utf-8")
    return pptx_path


def export_pdf(pptx_path):
    executable = shutil.which("libreoffice") or shutil.which("soffice")
    if executable:
        subprocess.run([executable, "-env:UserInstallation=file:///tmp/way-over-bedtime-lo", "--headless", "--convert-to", "pdf:impress_pdf_Export", "--outdir", str(ROOT), str(pptx_path)], check=True)
        return
    converter = Path("/opt/onlyoffice/desktopeditors/converter/x2t")
    if converter.is_file():
        subprocess.run([str(converter), str(pptx_path), str(pptx_path.with_suffix(".pdf"))], check=True)
        return
    raise SystemExit("LibreOffice or ONLYOFFICE x2t is required for --pdf. PPTX and notes were generated.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pdf", action="store_true", help="Also render the generated PPTX to PDF with LibreOffice or ONLYOFFICE")
    args = parser.parse_args()
    result = generate()
    if args.pdf:
        export_pdf(result)
    print(f"Generated {result.name} and matching Vietnamese speaker notes.")
