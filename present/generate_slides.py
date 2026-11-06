#!/usr/bin/env python3
"""Generate the 22-slide design deck; optionally export its PDF with LibreOffice."""
from pathlib import Path
import argparse
import shutil
import subprocess

from pptx import Presentation
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_SHAPE, MSO_CONNECTOR
from pptx.enum.text import MSO_ANCHOR, PP_ALIGN
from pptx.util import Inches, Pt
from pptx.oxml.ns import qn
from pptx.oxml.xmlchemy import OxmlElement

ROOT = Path(__file__).resolve().parent
BASENAME = "Way_Over_Bedtime_Assignment1"
FONT = "Carlito"
BG = "FFFFFF"
PANEL = "F0F4F8"
PANEL2 = "DFE8F0"
WHITE = "183047"
PAPER = "FFFFFF"
MUTED = "42566D"
GOLD = "955600"
TEAL = "006A72"
RED = "AA303A"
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


def shape(slide, x, y, w, h, fill=PANEL, line=None, kind=MSO_SHAPE.RECTANGLE):
    item = slide.shapes.add_shape(kind, Inches(x), Inches(y), Inches(w), Inches(h))
    item.fill.solid()
    item.fill.fore_color.rgb = color(fill)
    if line:
        item.line.color.rgb = color(line)
        item.line.width = Pt(1.2)
    else:
        item.line.fill.background()
    style = item._element.find(qn("p:style"))
    if style is not None:
        item._element.remove(style)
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
    style = item._element.find(qn("p:style"))
    if style is not None:
        item._element.remove(style)
    return item


def arrow(slide, x1, y1, x2, y2, fill=TEAL, width=2):
    item=line(slide, x1, y1, x2, y2, fill, width)
    tip=OxmlElement("a:tailEnd")
    tip.set("type", "triangle")
    tip.set("w", "sm")
    tip.set("len", "sm")
    item._element.spPr.ln.append(tip)
    return item


def tag(slide, x, y, label, fill=TEAL, w=2.0):
    shape(slide, x, y, w, .34, fill)
    text(slide, x+.08, y+.015, w-.16, .28, label, 12, PAPER, True)


SECTIONS = [
    ("1. Idea and scope", {"RESEARCH", "PRIORITIES"}),
    ("2. How to play", {"CONTROLS", "CAMPAIGN", "THREATS", "REQUIREMENTS"}),
    ("3. Screens and experience", {"NAVIGATION", "UI DESIGN", "ERROR STATES", "PAUSE + RESUME"}),
    ("4. App design", {"ARCHITECTURE", "SEQUENCE", "DATA", "API CONTRACT", "QUALITY"}),
    ("5. Review and next steps", {"TRACEABILITY", "ACCEPTANCE", "DELIVERY PLAN", "CONCLUSION"}),
]


def base(title, section="DESIGN 1.1"):
    s = prs.slides.add_slide(prs.slide_layouts[6])
    s.background.fill.solid()
    s.background.fill.fore_color.rgb = color(BG)
    n = len(prs.slides)
    section_name = next((name for name, labels in SECTIONS if section in labels), "Assignment 1 · Game design" if section == "DESIGN OVERVIEW" else "Presentation roadmap" if section == "ROADMAP" else "Appendix · Team plan")
    text(s, .6, .24, 10.6, .34, section_name, 15, TEAL, True)
    text(s, .6, .94, 11.2, .78, title, 34, WHITE, True)
    logo = ROOT.parent / "docs/assignment-1/assets/hcmut-logo.png"
    s.shapes.add_picture(str(logo), Inches(12.05), Inches(.23), height=Inches(.75))
    line(s, .6, 6.96, 12.73, 6.96, "D6E0EA", 1)
    text(s, .6, 7.06, 10.8, .24, "Way Over Bedtime  ·  Mobile Application Development  ·  Assignment 1", 10, MUTED)
    text(s, 11.8, 7.01, .9, .32, str(n).zfill(2), 13, TEAL, True, PP_ALIGN.RIGHT)
    return s


def card(s, x, y, w, h, heading, body, accent=TEAL, body_size=22):
    # Flat rectangular panels; no left bar, rounded corners or shadow.
    shape(s, x, y, w, h)
    text(s, x+.24, y+.23, w-.48, .62, heading, 23, accent, True)
    text(s, x+.24, y+.99, w-.48, h-1.05, body, body_size, WHITE)


def footer(s, value):
    text(s, .65, 6.40, 12.0, .42, value, 18, MUTED)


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
    shape(s, cx-.43*scale, cy-.28*scale, .86*scale, .77*scale, PAPER, kind=MSO_SHAPE.OVAL)
    for dx in (-.18, .18):
        shape(s, cx+dx*scale-.095*scale, cy-.04*scale, .19*scale, .23*scale, INK, kind=MSO_SHAPE.OVAL)
        shape(s, cx+dx*scale-.025*scale, cy+.005*scale, .05*scale, .06*scale, PAPER, kind=MSO_SHAPE.OVAL)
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
            text(s, bx+.02, y+h-.64, bw-.04, .30, label, 9 if w < 2 else 12, PAPER, True, PP_ALIGN.CENTER)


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


def speaker(s, value):
    s.notes_slide.notes_text_frame.text = value


def grid_table(s, x, y, widths, headings, rows, row_h=.83, font_size=21):
    total=sum(widths)
    shape(s,x,y,total,.55,TEAL)
    pos=x
    for w,h in zip(widths,headings):
        text(s,pos+.14,y+.09,w-.25,.36,h,18,PAPER,True)
        pos+=w
    for i,row in enumerate(rows):
        yy=y+.55+i*row_h
        shape(s,x,yy,total,row_h,PANEL if i%2==0 else "FAFBFC")
        pos=x
        for w,cell in zip(widths,row):
            text(s,pos+.14,yy+.15,w-.28,row_h-.18,cell,font_size,WHITE)
            pos+=w


# 1. Cover
s=base("Three nights. Three different games.","DESIGN OVERVIEW")
text(s,.65,1.96,5.7,1.6,"WAY OVER\nBEDTIME",49,GOLD,True)
text(s,.7,4.04,5.4,1.1,"Play in secret.\nListen before you get caught.",27)
tag(s,.72,5.52,"THREE-NIGHT CAMPAIGN",w=3)
for x,game in [(6.73,"Fight Panda"),(8.76,"Jumping Panda"),(10.79,"Panda Lane Runner")]:phone(s,x,2.07,1.78,3.83,game)
speaker(s, '15 giây. Giới thiệu Way Over Bedtime: lén chơi điện thoại sau giờ ngủ. Ba đêm có ba minigame và ba mối nguy. Đây là bản thiết kế A1, chưa phải game Unity hay backend đã triển khai.')

# 2. Route
s=base("Five parts to follow","ROADMAP")
for i,(head,detail) in enumerate([
("Idea and scope","Players, research and priorities"),
("How to play","Controls, nights and a testable use case"),
("Screens and experience","Mockups, errors and safe Resume"),
("App design","Architecture, data and API"),
("Review and next steps","Traceability, checks and delivery")]):
    y=1.95+i*.86
    text(s,.85,y,.65,.6,str(i+1)+".",30,TEAL,True)
    text(s,1.65,y+.03,5.5,.5,head,27,WHITE,True)
    text(s,7.35,y+.09,5.1,.47,detail,22,MUTED)
speaker(s, '10 giây. Bài nói có năm phần: ý tưởng và phạm vi; cách chơi; màn hình và trải nghiệm; thiết kế app; đánh giá và kế hoạch. Các số phần giúp người nghe biết mình đang ở đâu.')

# 3. Research -> design, not just interview count
s=base("Player feedback shaped these choices","RESEARCH")
text(s,.8,1.87,11.6,.58,"For students and young adults who enjoy mobile suspense.",25,TEAL,True)
grid_table(s,.75,2.65,[4.1,4.05,3.65],["Interview concern","Design choice","Still needs checking"],[
["Missed taps can feel unfair","Clear touch areas + tutorial","Our gestures on a real phone"],
["Losing progress is frustrating","Save completed nights","Is replaying one night acceptable?"],
["Cheap jumpscares can spoil fear","Music cues + reduced effects","Can players recognise the cues?"]],.95,21)
footer(s,"Five face-to-face genre interviews. Shadow and the leaderboard are team ideas, still to be reviewed.")
speaker(s, '30 giây. Năm cuộc phỏng vấn trực tiếp nói về game kinh dị mobile nói chung. Người chơi đề cập việc bấm trượt, mất tiến trình và jumpscare gây khó chịu. Nhóm chọn vùng chạm rõ, tutorial, lưu sau mỗi đêm và tùy chọn giảm hiệu ứng. Những điều này vẫn cần thử trên chính game của nhóm. Shadow và leaderboard là ý tưởng nhóm đề xuất, không phải yêu cầu đã được người dùng xác nhận. Ngày phỏng vấn và cách tuyển người chưa được ghi nhận.')

# 4. Priorities
s=base("Build the core. Keep the scope clear.","PRIORITIES")
card(s,.75,2.05,3.79,3.95,"Must","Three games + enemy rules\nTutorial and safe Resume\nProgress, records + badges\nGuest leaderboard",TEAL,22)
card(s,4.77,2.05,3.79,3.95,"Should","Practice drills\nReduced flashes\nReduced vibration",GOLD,23)
card(s,8.79,2.05,3.79,3.95,"Could","More nights\nAlternate room art\nPhone skins",TEAL,23)
footer(s,"Outside this version: multiplayer, cloud saves, ads and paid items. Online use is optional for players.")
speaker(s, '25 giây. Must là các tính năng bắt buộc khi triển khai A2: chiến dịch ba đêm, enemy, tutorial, pause an toàn, tiến trình, records, badges và leaderboard. Người chơi vẫn có thể bỏ qua online. Should gồm Practice và giảm hiệu ứng. Could gồm đêm, phòng hoặc skin bổ sung, chưa thuộc nghiệm thu. Không thêm multiplayer, cloud save, ads hay mua hàng. Phạm vi này giúp nhóm tập trung hoàn thiện luồng chính.')

# 5. Shared loop and controls
s=base("Play, listen, hide, then continue","CONTROLS")
flow(s,["Reveal phone\nPlay the game","Hear the music\nChoose a response","Survive the threat\nContinue playing"],2.08)
for x,h,b in [(.75,"Swipe up","Reveal the phone"),(3.87,"Tap","Hit / jump / change lane"),(6.99,"Swipe down","Hide the phone"),(10.11,"Hold 2+ fingers","Close your eyes")]:card(s,x,3.65,2.48,2.3,h,b,TEAL,20)
footer(s,"Hiding freezes the minigame. Enemy music and the run timer continue. A swipe never becomes a tap.")
speaker(s, '25 giây. Người chơi mở điện thoại để chơi, nghe nhạc rồi chọn cách phòng thủ. Cất điện thoại làm minigame đóng băng nhưng không dừng nhạc enemy hay thời gian thành tích. Vuốt lên/xuống, tap và giữ hai ngón là các thao tác dùng chung. Nút đổi làn và đèn pin giữ contact riêng để không vô tình tạo một hành động khác. Report quy định ngưỡng 48 dp và kiểm tra ở nhiều mật độ màn hình.')

# 6. One comparison replaces the three long minigame explanations.
s=base("Three nights at a glance","CAMPAIGN")
for x,num,game,goal,control,enemies in [
(.75,"01","Fight Panda","60 HP to zero","Tap to hit; wait 1 s","Mother"),
(4.77,"02","Jumping Panda","100 safe passes","Tap to jump when grounded","Mother + Father"),
(8.79,"03","Panda Lane Runner","50 safe rows","Tap left / right; three lanes","Mother + Father + Shadow")]:
    shape(s,x,2.02,3.79,4.1)
    text(s,x+.23,2.2,3.3,.55,"Night "+num+" · "+game,22,TEAL,True)
    text(s,x+.23,3.22,3.3,.7,goal,31,GOLD,True)
    text(s,x+.23,4.34,3.3,.9,control,23)
    text(s,x+.23,5.46,3.3,.45,enemies,18,MUTED,True)
footer(s,"Win to unlock the next night. Collisions lose. Standard runs use fixed courses and threat intervals.")
speaker(s, '35 giây. Đêm 1 đánh hết 60 HP, mỗi lần một máu và cách nhau ít nhất một giây. Đêm 2 tap khi chạm đất để nhảy qua 100 chướng ngại, mỗi hai giây có một chướng ngại; va chạm thật quyết định thua. Đêm 3 bắt đầu ở làn giữa, tap trái/phải để đổi một làn, vượt 50 hàng. Mỗi ba giây có một hàng chặn một làn theo chu kỳ trái, giữa, phải. Có thể chơi lại đêm đã mở; chỉ thắng mới mở đêm tiếp theo. Đây là cấu hình thiết kế, chưa được chứng minh cân bằng.')

# 7. Threat responses, with sound limitation visible.
s=base("Hear the threat. Choose the right response.","THREATS")
card(s,.75,2.05,3.79,3.98,"Mother","4 s music cue\n5 s check\nHide + hold two fingers\nWait for normal music",TEAL,22)
card(s,4.77,2.05,3.79,3.98,"Father","4 s cue + 5 s check\n1 s fake leave + 3 s recheck\nKeep hiding and holding\nNo early all-clear",GOLD,21)
card(s,8.79,2.05,3.79,3.98,"Shadow","4 s cue, then 6 s defence\nHide phone, eyes open\nHold Flashlight for 2 s\nLet go: hold resets",TEAL,21)
footer(s,"Sound is required; no visual threat alerts. Enemies never overlap, with four seconds between encounters.")
speaker(s, '35 giây. Mother kiểm tra năm giây sau bốn giây nhạc báo. Father kiểm tra năm giây, giả rời đi một giây rồi quay lại ngay ba giây. Phải cất điện thoại và giữ ít nhất hai ngón xuyên suốt, chờ nhạc bình thường trở lại. Shadow chỉ có ở đêm 3: cất điện thoại, mở mắt và giữ Flashlight đủ hai giây trong cửa sổ phòng thủ sáu giây. Mỗi loại có một nhạc hiệu riêng. Không có banner hay rung báo nguy; sound required là giới hạn tiếp cận được công bố. Enemy không chồng nhau và có bốn giây nghỉ sau cả encounter.')

# 8. A visible use case and concrete acceptance examples.
s=base("A player task with a clear pass / fail rule","REQUIREMENTS")
shape(s,1.1,2.65,.48,.48,TEAL,kind=MSO_SHAPE.OVAL)
line(s,1.34,3.13,1.34,3.9,TEAL,3);line(s,.9,3.4,1.78,3.4,TEAL,3)
line(s,1.34,3.9,.95,4.5,TEAL,3);line(s,1.34,3.9,1.73,4.5,TEAL,3)
text(s,.7,4.67,1.4,.5,"Player",23,TEAL,True,PP_ALIGN.CENTER)
for y,label in [(2.05,"Choose an unlocked night"),(3.35,"Survive an enemy check"),(4.65,"Review or submit a result")]:
    shape(s,3,y,3.85,.95,PANEL,kind=MSO_SHAPE.OVAL)
    text(s,3.18,y+.19,3.49,.6,label,21,WHITE,True,PP_ALIGN.CENTER)
    line(s,1.82,3.55,2.95,y+.47,"7B8C9F",1.3)
card(s,7.55,2.05,5.0,3.54,"Example: Mother's check","Phone hidden + two fingers\nfor all 5 seconds → survive\n\nAny unsafe frame → defeat",TEAL,23)
footer(s,"Player story: “I want a clear hiding rule so I can understand why I survived or lost.”")
speaker(s, '30 giây. Đây là sơ đồ use case rút gọn: chọn đêm, sống sót kiểm tra và xem hoặc gửi kết quả. Ví dụ UC-03 có điều kiện đầu là Mother đang kiểm tra. Cất điện thoại và giữ hai ngón trong mọi frame của năm giây thì sống sót. Thiếu một điều kiện ở bất kỳ frame nào thì thua ngay một lần. Vì vậy yêu cầu FR-05 có thể kiểm tra bằng AT-05 ở đầu, giữa và cuối cuộc kiểm tra. User story nói rõ lợi ích: người chơi hiểu vì sao mình sống hoặc thua.')

# 9. The full player journey, not just minigame controls.
s=base("The complete player journey","NAVIGATION")
flow(s,["Menu","Choose Night","Bedroom","Result"],2.18)
card(s,.75,3.88,3.79,2.22,"Before play","Tutorial, Records\nLeaderboard and Settings",TEAL,21)
card(s,4.77,3.88,3.79,2.22,"During play","Pause → prepare → Resume\nReturn to the same state",GOLD,21)
card(s,8.79,3.88,3.79,2.22,"After play","Retry or Next Night\nSubmit only if the player chooses",TEAL,20)
footer(s,"Guest setup never blocks offline play. Starting a locked night is rejected.")
speaker(s, '20 giây. Menu dẫn đến chọn đêm, tutorial, records, leaderboard và settings. Bedroom có Pause và Resume qua ba giây chuẩn bị. Kết quả có Retry, Next Night nếu hợp lệ và Submit tùy chọn cho Standard victory. Settings trả về nơi đã mở nó. Guest setup không chặn chơi offline, và game logic cũng phải từ chối một đêm đang khóa.')

# 10. Authored screen mockups, intentionally fictional example values.
s=base("From choosing a night to sharing a result","UI DESIGN")
for x,title in [(.75,"Choose Night"),(4.77,"Night Complete"),(8.79,"Leaderboard")]:
    shape(s,x,2.05,3.79,3.95)
    text(s,x+.22,2.26,3.35,.55,title,24,TEAL,True)
for yy,label in [(3.2,"Night 1 · Completed"),(4.05,"Night 2 · Available"),(4.9,"Night 3 · Locked")]:
    shape(s,.99,yy,3.31,.6,PAPER)
    text(s,1.12,yy+.12,3.04,.4,label,20)
text(s,5.0,3.2,3.3,1.65,"Night 2 unlocked\nNew best: 02:14\nFirst Night badge earned",22)
shape(s,5.0,5.12,3.3,.58,TEAL);text(s,5.1,5.22,3.1,.35,"Next Night / Submit",20,PAPER,True,PP_ALIGN.CENTER)
text(s,9.02,3.2,3.3,1.5,"1. MoonRabbit   01:42\n2. NightOwl      02:08",21)
text(s,9.02,4.9,3.3,.9,"Offline · saved board\nLast updated 20:10",20,GOLD,True)
footer(s,"Example screen content, not real scores. Labels and recovery actions stay consistent.")
speaker(s, '25 giây. Ba mockup minh họa những màn hình ngoài gameplay. Choose Night phân biệt Completed, Available và Locked. Victory nêu thành tích, mở đêm và hành động tiếp theo. Leaderboard khi offline phải có nhãn và giờ cache, tránh làm người chơi tưởng đang xem dữ liệu mới. Tên và thời gian trên hình là dữ liệu ví dụ, không phải kết quả thật. Các màn hình là shape có thể sửa trong PowerPoint.')

# 11. Error states and prototype access.
s=base("A local victory stays safe when sending fails","ERROR STATES")
card(s,.75,2.05,3.79,3.92,"1. Saved locally","Victory and unlock saved\nThe player chooses Submit\nGuest form checks nickname",TEAL,22)
card(s,4.77,2.05,3.79,3.92,"2. Connection lost","Show Pending, not Sent\nKeep the same run ID\nOffer Retry or Back",GOLD,22)
card(s,8.79,2.05,3.79,3.92,"3. Retry safely","Send that same result\nServer saves it only once\nShow Sent after confirmation",TEAL,22)
box=text(s,.75,6.35,5.5,.46,"Open interactive screen prototype",20,TEAL,True)
box.text_frame.paragraphs[0].runs[0].hyperlink.address="../docs/assignment-1/prototype/index.html"
text(s,6.6,6.4,6,.38,"Loading, empty, invalid and failed states are included.",17,MUTED)
speaker(s, '30 giây. Lưu kết quả và tiến trình local trước khi gửi online. Nếu mất mạng, hiển thị Pending thay vì Sent và giữ nguyên run ID để Retry. Server có thể đã lưu dù response bị mất; gửi lại cùng ID phải trả bản đã nhận thay vì tạo trùng. Prototype có form nickname, lỗi, trạng thái chờ và xóa guest mất response. Bấm liên kết để mở walkthrough nếu máy trình chiếu cho phép. Đây là mô phỏng màn hình, chưa chứng minh Unity hay API hoạt động thật.')

# 12. Mobile lifecycle, including late Shadow return.
s=base("Pause safely. Return when ready.","PAUSE + RESUME")
flow(s,["Interruption\nFreeze game + music","3 s to prepare\nNo progress advances","Resume\nContinue saved state"],2.08)
card(s,.78,3.78,5.75,2.32,"Keep what was already earned","Example: 1.8 s of beam held\nResume needs only the final 0.2 s",TEAL,22)
card(s,6.8,3.78,5.75,2.32,"Require a fresh touch","Clear old contacts\nA new press can arm during preparation",GOLD,21)
footer(s,"Phone calls, lock and audio-focus loss pause the night. Closing the app loses only the unfinished night.")
speaker(s, '25 giây. Cuộc gọi, khóa máy hoặc mất audio focus làm timer, nhạc, minigame và tiến trình đèn đóng băng. Xóa contact cũ rồi cho ba giây đặt tay. Nếu đã giữ đèn 1,8 giây và còn 0,2 giây, một press mới có thể tiếp tục phần còn thiếu sau Resume. Trong preparation không cộng tiến trình. Thả tay trong gameplay bình thường vẫn reset. A2 phải kiểm tra việc này trên thiết bị, đặc biệt audio focus và contact thật.')

# 13. Overall and in-app architecture with justified choices.
s=base("The app, service and database have separate jobs","ARCHITECTURE")
flow(s,["Unity app\n2D game + mobile UI","FastAPI service\nHTTPS / JSON","PostgreSQL\nGuests + winning runs"],2.05)
text(s,.85,3.52,11.6,.5,"Inside the app",23,TEAL,True)
card(s,.75,4.13,3.79,1.87,"Screens","Show state; send player actions",TEAL,20)
card(s,4.77,4.13,3.79,1.87,"Game rules","Judge threats and set one result",GOLD,20)
card(s,8.79,4.13,3.79,1.87,"Data access","Save locally; call the service",TEAL,20)
footer(s,"Unity fits the 2D game. A small API handles scores. The game never waits for the network.")
speaker(s, '35 giây. Kiến trúc tổng thể gồm Unity app, FastAPI qua HTTPS/JSON và PostgreSQL. Unity phù hợp scene và animation 2D cùng build mobile. API nhỏ phục vụ leaderboard; cơ sở dữ liệu giữ guest và run. Trong app tách UI, game rules và data. C7 sở hữu enemy và lịch; C3 là nơi duy nhất chốt kết quả; C6 lưu; C8 gọi mạng. UI không tự ghi chiến thắng. Lõi C# tách scene để dễ kiểm thử, và game loop không đợi server.')

# 14. A readable sequence, not just component names.
s=base("What happens after a winning run?","SEQUENCE")
xs=[1.9,5.0,8.1,11.2]
for x,label in zip(xs,["Run controller","Local store","API client","Service + DB"]):
    shape(s,x-1.2,1.95,2.4,.62,TEAL)
    text(s,x-1.1,2.09,2.2,.37,label,19,PAPER,True,PP_ALIGN.CENTER)
    line(s,x,2.75,x,5.8,"BAC8D5",1)
for y,left,right,label in [(3.12,0,1,"1. Save result + unlock"),(3.92,1,2,"2. Save Pending; then send"),(4.72,2,3,"3. Validate and insert once")]:
    arrow(s,xs[left],y,xs[right],y,TEAL,2)
    text(s,(xs[left]+xs[right])/2-1.7,y-.52,3.4,.42,label,18,WHITE,True,PP_ALIGN.CENTER)
arrow(s,xs[3],5.55,xs[1],5.55,GOLD,2)
text(s,6.7,5.73,5.7,.37,"4. Confirm, then mark Sent",19,GOLD,True,PP_ALIGN.CENTER)
footer(s,"If the reply is lost, Retry sends the same run ID. The database does not insert a second run.")
speaker(s, '30 giây. Sequence chính là C3 chốt một kết quả, C6 lưu result/unlock/badge cùng nhau. Người chơi chọn Submit thì lưu Pending trước, C8 mới gửi. Backend kiểm tra và ghi trong transaction với run ID duy nhất. Nhận acknowledgement mới đánh dấu Sent. Response mất thì giữ Pending; Retry dùng cùng ID và payload. Response về muộn không được mở Victory hoặc cấp badge lần nữa. Đây là luồng thiết kế cần nghiệm thu bằng backend thật ở A2.')

# 15. Small ERD plus local storage boundary.
s=base("One guest can have many completed runs","DATA")
card(s,.75,2.05,4.25,3.1,"Guest","guestId · primary key\nnickname\ntokenHash · private",TEAL,23)
card(s,7.3,2.05,5.25,3.1,"Run","runId · primary key\nguestId · link to Guest\nNight, game, progress and time",GOLD,23)
arrow(s,5.06,3.35,7.24,3.35,TEAL,2)
text(s,5.1,2.76,2.1,.45,"1 → many",23,TEAL,True,PP_ALIGN.CENTER)
text(s,.85,5.48,11.6,.72,"On the phone: settings, unlocks, best times, badges and pending runs.\nDuring play only: current game, fingers, timers and enemy state.",22)
footer(s,"Keep guest secrets in secure storage. Only selected Standard victories are sent online.")
speaker(s, '30 giây. ERD gọn có Guest với khóa chính guestId và Run với khóa chính runId, khóa ngoại guestId. Một guest có nhiều run. Run ghi đêm, minigame, tiến trình mục tiêu, thời gian và phiên bản luật. Token hash là riêng tư. Trên máy, JSON và backup giữ settings, tiến trình, best, badge, lịch sử và queue. Session chưa hoàn thành chỉ ở RAM. Guest token của client dùng secure storage. Board lấy best theo guest, đêm và phiên bản; không trộn luật cũ với standard-v4.')

# 16. Endpoint and result examples, kept deliberately small.
s=base("A small API with clear requests and replies","API CONTRACT")
text(s,.85,1.93,6.2,.5,"Operations",24,TEAL,True)
for i,(route,meaning) in enumerate([
("POST /v1/guests","Create a nickname guest"),
("POST /v1/runs","Submit a Standard victory"),
("GET /v1/leaderboards","Read the board for one night"),
("DELETE /v1/guests/me","Delete that guest and public runs")]):
    y=2.68+i*.78
    text(s,.85,y,6.0,.35,route,21,WHITE,True)
    text(s,.85,y+.37,6,.34,meaning,18,MUTED)
shape(s,7.45,2.0,5.0,4.03)
text(s,7.68,2.2,4.54,.5,"Example: submit Night 3",23,TEAL,True)
text(s,7.68,3.03,4.54,1.3,"nightId: 3\nminigameId: LaneRunner\nobjectiveProgress: 50",21)
text(s,7.68,4.64,4.54,1.08,"201 → accepted\n200 → same run already saved\n422 → invalid result",20,GOLD,True)
footer(s,"Requests use HTTPS and guest authentication where required. Timeouts keep Pending and offer Retry.")
speaker(s, '35 giây. Có bốn endpoint: tạo guest, gửi run, đọc board và xóa guest. Ví dụ trên slide chỉ lấy các trường dễ thấy của Night 3, không phải toàn bộ JSON. Payload thật còn có runId, mode, outcome, phiên bản, thời gian và ba counter. 201 là nhận mới, 200 là cùng run đã có, 422 là dữ liệu không hợp lệ. 401 yêu cầu kiểm tra guest; 409 là xung đột; 429 giới hạn tần suất; timeout và 5xx giữ Pending. Minimum 59 giây chỉ dùng cho đêm 1. Metadata không chứng minh client trung thực hoàn toàn.')

# 17. Measurable quality and real mobile constraints.
s=base("Mobile goals we can check later","QUALITY")
for x,big,label in [(.85,"60 FPS","Smooth rendering"),(4.95,"≤100 ms","Touch response p95"),(9.05,"≤5 s","Cold launch to Menu")]:
    text(s,x,2.1,3.7,.8,big,40,GOLD,True)
    text(s,x,3.06,3.7,.55,label,23)
text(s,.85,4.1,11.6,1.7,"Android API 26+; landscape; 16:9 and 20:9 layouts\n48-dp touch targets, readable contrast and text up to 200%\nHTTPS and secure tokens; no camera, microphone or location access",23)
footer(s,"Targets, not measurements. iOS is specified but unverified. Music is required, so silent play is unsupported.")
speaker(s, '25 giây. Mục tiêu là 60 FPS, p95 touch dưới 100 mili giây và cold launch vào Menu dưới năm giây. Android tối thiểu API 26, landscape và hai tỷ lệ màn hình. Vùng chạm 48 dp, tương phản rõ và menu/form phóng chữ 200%. Dùng HTTPS và secure token, không xin camera, microphone hay location. iOS mới là mục tiêu chưa có bằng chứng cài đặt. Âm thanh và giữ hai ngón là giới hạn tiếp cận cần công bố. Các số trên slide đều là mục tiêu, chưa đo.')

# 18. Traceability as concrete examples, not a wall of IDs.
s=base("Each requirement has a design and a check","TRACEABILITY")
grid_table(s,.75,2.05,[2.7,2.4,2.7,4.0],["Requirement","Screen","App owner","Planned check"],[
["Unlock the next night","Choose Night\nResult","Run controller\nLocal store","Win → next unlocks\nDefeat → no unlock"],
["Repel Shadow","Bedroom\nPause","Input + threat rules","Hold 1.99 s → not enough\nHold 2.00 s → success"],
["Submit a run once","Result\nLeaderboard","Local store\nAPI + database","Lose reply, Retry same ID\n→ one remote record"]],1.12,20)
footer(s,"These examples link player needs to screens, component responsibilities and acceptance tests.")
speaker(s, '30 giây. Bảng này cho thấy mỗi yêu cầu có thiết kế và cách kiểm tra. Unlock nối FR-10, UC-06, S7/S5, C2/C3/C5/C6 và AT-11. Shadow nối FR-11, UC-07, S3/S4, C1/C3/C4/C7 và AT-12. Submit nối FR-14, UC-08, S5/S9, C5/C6/C8/backend và AT-15. Các mã đầy đủ ở report; slide dùng tên dễ hiểu. Mốc giữ đèn chỉ có ý nghĩa khi phone hidden, mắt mở và trong cửa sổ defence hợp lệ. Các test vẫn chưa chạy trên Unity hoặc backend.')

# 19. Planned evaluation and honest evidence boundary.
s=base("Can new players follow the design?","ACCEPTANCE")
card(s,.75,2.05,3.79,3.98,"Review with 5 people","Start an unlocked night\nExplain each enemy response\nUnderstand Resume\nExplain Pending vs Sent",TEAL,22)
card(s,4.77,2.05,3.79,3.98,"Record what happens","Success or help needed\nWrong turns and confusion\nWhat the player expected\nWhat we changed afterwards",GOLD,22)
card(s,8.79,2.05,3.79,3.98,"Test in Assignment 2","Real touches and audio focus\nMinigame collisions + timing\nFile and network failures\nBuild and device performance",TEAL,22)
footer(s,"Aim for 4 of 5 to explain key rules. User review and device tests are still planned.")
speaker(s, '25 giây. Năm người dự kiến review prototype khác năm người đã phỏng vấn về thể loại. Mục tiêu bốn trên năm hiểu luật là tiêu chí dự kiến, chưa phải kết quả. Ghi họ làm độc lập hay cần giúp, đi nhầm ở đâu, mong đợi gì và nhóm sửa thế nào. Các assertion đã chạy trong prototype chỉ kiểm tra screen model, không thay thế usability, Unity hay API tests. Những bài kiểm tra thiết bị và hiệu năng thuộc A2.')

# 20. Roadmap, keeping commitments realistic.
s=base("Build in steps, then demonstrate the evidence","DELIVERY PLAN")
rows=[("01","Set up Unity, a test service and an installable Android APK"),
("02","Build and test the shared controls and three minigames"),
("03","Add Mother, Father, Shadow and fair scheduling"),
("04","Connect progress, guest API, offline cache and retries"),
("05","Check access limits, security and device performance"),
("06","Run full acceptance, rebuild cleanly and rehearse the demo")]
for i,(week,body) in enumerate(rows):
    y=1.95+i*.68;tag(s,.85,y,"WEEK "+week,w=1.42,fill=TEAL if i%2 else GOLD);text(s,2.55,y-.015,9.7,.52,body,22)
footer(s,"Six weeks relative to the start of Assignment 2. Scope changes must be recorded.")
speaker(s, '20 giây. Kế hoạch sáu tuần bắt đầu từ Assignment 2. Sớm có APK và service nhỏ để phát hiện vấn đề build. Sau đó làm controls, ba game, enemy, dữ liệu và online recovery. Cuối cùng đo thiết bị, nghiệm thu Must, dựng từ checkout sạch và tập demo. Mọi thay đổi luật phải ghi lý do và kiểm tra liên quan. Công việc chia ba người và có review chéo.')

# 21. Closing.
s=base("A clear game design, ready for review","CONCLUSION")
text(s,.85,2.04,11.6,1.4,"Three games. Shared controls. Distinct threats.\nClear screens, saved progress and a small online service.",32,GOLD,True)
card(s,.82,4.1,5.73,1.87,"Design decisions are connected","Needs → rules → screens → app owners",TEAL,22)
card(s,6.82,4.1,5.73,1.87,"Next: collect real evidence","Review, build, test and improve",GOLD,22)
footer(s,"Questions about the experience, design choices or planned checks?")
speaker(s, '15 giây. Bài thiết kế liên kết nhu cầu với luật chơi, màn hình, kiến trúc và kiểm tra. Game có ba mục tiêu khác nhau nhưng dùng chung điều khiển, cùng một căn phòng và các quy tắc phòng thủ rõ ràng. A1 chốt thiết kế; A2 triển khai và thu bằng chứng. Mời câu hỏi về trải nghiệm, lựa chọn kỹ thuật hoặc cách kiểm tra.')

# 22. Team appendix.
s=base("Who will do what?","APPENDIX")
card(s,.75,2.03,3.79,3.65,"Duy Khang","2352475\nControls and three games\nEnemy rules and results\nReview score fairness",TEAL,22)
card(s,4.77,2.03,3.79,3.65,"Thanh Dat","2352237\nProgress and result data\nAPI and offline recovery\nReview screen errors",GOLD,22)
card(s,8.79,2.03,3.79,3.65,"Minh Hoang","2352359\nScreens and tutorial\nMobile build integration\nReview pause and Resume",TEAL,22)
footer(s,"All share device tests, bug fixes and the demo. This is planned work, not completed contributions.")
speaker(s, 'Chỉ mở khi cần. Khang phụ trách input, ba game, kết quả và enemy. Đạt phụ trách dữ liệu, API và offline recovery. Hoàng phụ trách UI, tutorial và tích hợp mobile. Cả ba review chéo, cùng đo thiết bị, sửa lỗi và demo. Đây là phân công A2 dự kiến, không phải đóng góp đã hoàn thành. Tài sản ngoài nếu sử dụng thực tế vẫn cần ghi tác giả và giấy phép. Logo HCMUT có nguồn riêng; minh họa game trong deck là vector có thể chỉnh sửa.')


def generate():
    pptx_path=ROOT/(BASENAME+".pptx")
    prs.save(pptx_path)
    lines=["# Ghi chú thuyết trình — thiết kế 1.1", "", "21 slide chính + 1 phụ lục. Năm phần, nội dung thiết kế bám rubric A1; luật standard-v4 không đổi.", ""]
    for i,s in enumerate(prs.slides,1):
        lines.extend([f"## Slide {i:02d}","",s.notes_slide.notes_text_frame.text,""])
    (ROOT/"Way_Over_Bedtime_Speaker_Notes_VI.md").write_text("\n".join(lines),encoding="utf-8")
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
