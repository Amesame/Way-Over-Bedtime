"""Extract original painted details from the archived text-free plates."""
import math
import random
import struct
import wave
from pathlib import Path
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageOps

ROOT = Path(__file__).resolve().parents[4]
PLATES = Path(__file__).resolve().parents[1] / 'plates'
ART = ROOT / 'WayOverBedtime/Assets/Artwork'
OUTPUT = ART / 'UnderTheCovers'
home = Image.open(PLATES / 'main-menu.png').convert('RGB')
settings = Image.open(PLATES / 'settings.png').convert('RGB')

def painted(name, plate, bounds, points):
    x, y, _, _ = bounds
    patch = plate.crop(bounds)
    mask = Image.new('L', (patch.width * 3, patch.height * 3))
    ImageDraw.Draw(mask).polygon([((a-x)*3, (b-y)*3) for a,b in points], fill=255)
    patch.putalpha(mask.resize(patch.size, Image.Resampling.LANCZOS))
    patch.save(OUTPUT / (name+'.png'))

def mark(name, plate, bounds, colored=True):
    patch = plate.crop(bounds)
    alpha = patch.convert('L').point(lambda p: max(0,min(255,(p-80)*2)))
    if colored:
        # Keep the pigment consistent across the family and retain stroke grain in alpha.
        patch = Image.new('RGB', patch.size, '#ead1aa')
    patch.putalpha(alpha)
    patch.save(OUTPUT / (name+'.png'))

painted('HomePlaySlip', home, (140,330,680,460),
        [(147,441),(157,404),(163,347),(178,339),(572,334),(604,339),(672,389),(647,449),(601,450),(543,445),(435,450),(280,447),(210,450)])
painted('HomeNightsSlip', home, (186,450,612,562),
        [(196,469),(218,461),(233,459),(360,461),(438,457),(587,460),(606,468),(596,473),(592,512),(579,523),(587,539),(559,548),(469,550),(393,547),(277,552),(245,548),(195,552),(203,535),(193,529),(205,502)])
for name,bounds in {
    'RecordsMark':(199,803,294,904), 'LeaderboardMark':(545,806,631,893),
    'SettingsMark':(955,805,1036,887), 'HelpMark':(1284,807,1362,888),
    'SoundMark':(247,572,311,626), 'HomeTallyLeft':(43,170,145,318),
    'HomeTallyRight':(730,166,815,306), 'HomeTallyLower':(1525,779,1623,900)
}.items():
    mark(name,home,bounds)
for name,bounds in {
    'MusicMark':(381,363,487,466), 'EffectsMark':(358,551,486,658),
    'ReturnMark':(39,823,129,900), 'TabRule':(413,295,1310,309)
}.items():
    mark(name,settings,bounds)
painted('FolioTabPaper',settings,(530,202,865,307),
        [(536,302),(547,275),(554,248),(568,221),(589,212),(803,211),(820,218),(833,232),(845,268),(855,302)])
painted('FolioTabCharcoal',settings,(853,201,1182,307),
        [(856,301),(868,271),(878,239),(888,221),(913,209),(1137,208),(1151,218),(1164,246),(1175,301)])
painted('FolioThumb',settings,(1231,406,1321,502),
        [(1236,494),(1241,459),(1248,430),(1283,413),(1314,431),(1308,451),(1296,481),(1287,487)])
rail = settings.crop((515,425,1234,497))
mask = Image.new('L', rail.size)
ink = ImageDraw.Draw(mask)
ink.rounded_rectangle((3,4,rail.width+36,66),radius=31,fill=255)
extension = ImageOps.mirror(rail.crop((0,0,52,rail.height)))
track = Image.new('RGBA',(rail.width+extension.width,rail.height))
rail.putalpha(mask)
track.paste(rail)
track.paste(extension,(rail.width,0))
# Right end repeats the shape of the left cap.
end_mask = ImageOps.mirror(mask.crop((0,0,extension.width,extension.height)))
alpha=track.getchannel('A')
alpha.paste(end_mask,(rail.width,0))
track.putalpha(alpha)
track.save(OUTPUT / 'StitchedRail.png')
fill = ImageEnhance.Brightness(track.convert('RGB')).enhance(1.45)
fill.putalpha(alpha)
fill.save(OUTPUT / 'StitchedFill.png')

wordmark = Image.open(ART / 'Hoang/Title.png').convert('RGBA')
wordmark = wordmark.crop(wordmark.getchannel('A').getbbox())
wordmark.thumbnail((1280,900),Image.Resampling.LANCZOS)
wordmark.save(OUTPUT / 'CroppedWordmark.png')

# The occluding blanket is a separate layer, so it can cover the folio while
# preserving the original bedroom plate behind it.
room = Image.open(Path(__file__).with_name('settings-bedroom.png')).convert('RGB')
painted('SettingsBlanket',room,(0,567,1672,941),[
    (0,776),(60,764),(141,764),(195,763),(262,794),(350,820),(447,841),
    (566,861),(659,852),(791,813),(920,789),(1071,770),(1185,735),
    (1289,717),(1415,690),(1524,623),(1606,590),(1672,571),(1672,941),(0,941)])
mark('RadioWaves',settings,(194,350,274,465))

for name, points in {
    'CheckboxFrame':[(13,16),(74,13),(78,77),(15,80),(13,16)],
    'CheckboxCheck':[(23,46),(42,64),(75,23)]
}.items():
    shape=Image.new('RGBA',(96,96))
    draw=ImageDraw.Draw(shape)
    draw.line(points,fill='#c7a882',width=5,joint='curve')
    draw.line([(x-1,y+1) for x,y in points],fill='#efdcba',width=3,joint='curve')
    shape.save(OUTPUT / (name+'.png'))

# Quiet 100 ms paper feedback. Fixed seed keeps the authored sound reproducible.

noise = random.Random(33)
filtered = 0
samples = []
for index in range(2205):
    time = index / 22050
    filtered = .68 * filtered + .32 * noise.uniform(-1, 1)
    envelope = min(time * 190, 1) * math.exp(-38 * time)
    samples.append(round(filtered * envelope * 3600))
with wave.open(str(OUTPUT / 'PaperTap.wav'), 'wb') as sound:
    sound.setparams((1, 2, 22050, 0, 'NONE', 'not compressed'))
    sound.writeframes(struct.pack('<' + 'h' * len(samples), *samples))

chapters = Image.open(PLATES / 'night-selection.png').convert('RGB')
for name, bounds in {
    'ChapterPhone': (151,251,541,485),
    'ChapterDoor': (637,249,1045,493),
    'ChapterLight': (1131,267,1539,507),
}.items():
    chapters.crop(bounds).save(OUTPUT / (name+'.png'))

room = Image.open(OUTPUT / 'HomeBedroom.png').convert('RGB')
rake = Image.new('L',room.size)
ImageDraw.Draw(rake).polygon([(921,382),(1139,428),(1050,541),(851,629),(523,688),(625,592)],fill=185)
rake = rake.filter(ImageFilter.GaussianBlur(43))
light = ImageEnhance.Brightness(room).enhance(1.19)
light.putalpha(rake)
light.thumbnail((1000,600),Image.Resampling.LANCZOS)
light.save(OUTPUT / 'WindowRake.png')

stock = chapters.crop((143,503,546,627)).resize((500,500),Image.Resampling.BICUBIC)
mask = Image.new('L',stock.size)
ImageDraw.Draw(mask).polygon([(1,44),(27,14),(91,3),(162,9),(244,4),(332,11),
    (418,5),(483,25),(495,84),(493,172),(499,265),(491,360),(498,437),
    (476,490),(376,497),(263,491),(153,498),(40,490),(8,476),(6,388),(0,228)], fill=255)
stock.putalpha(mask)
stock.save(OUTPUT / 'ChapterPaper.png')

# Result portraits are separately graded for the result lighting. Gameplay art is unchanged.
for threat in ('mother','father','shadow'):
    portrait = Image.open(ART / 'Encounters' / (threat+'-jumpscare-v01.png')).convert('RGBA')
    alpha = portrait.getchannel('A')
    graded = ImageEnhance.Brightness(portrait.convert('RGB')).enhance(1.48)
    graded.putalpha(alpha)
    graded.thumbnail((950,950),Image.Resampling.LANCZOS)
    graded.save(OUTPUT / (threat.title()+'Outcome.png'))
