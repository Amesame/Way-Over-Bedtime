"""Print chapter illustrations on irregular discs cut from the production paper stock."""
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageOps

ART = Path(__file__).resolve().parents[4] / 'WayOverBedtime/Assets/Artwork/UnderTheCovers'
SIZE = 288
OUTLINE = [(144,9),(166,13),(183,11),(209,24),(225,37),(238,41),(245,58),
           (263,77),(265,97),(277,118),(274,141),(279,165),(266,183),(260,204),
           (246,221),(233,227),(220,247),(195,256),(179,267),(157,267),(134,277),
           (114,271),(95,267),(78,258),(60,248),(46,228),(30,214),(24,194),
           (12,170),(15,146),(9,126),(18,105),(25,81),(45,65),(52,46),(75,32),
           (96,21),(118,19)]
STAMPS = {
    'FirstNightStamp': ('ChapterPhone', (.49,.50)),
    'WideAwakeStamp': ('ChapterLight', (.62,.50)),
}

chapter_stock = Image.open(ART / 'ChapterPaper.png').convert('RGBA')
stock = chapter_stock.convert('RGB')
charcoal = ImageOps.colorize(ImageOps.grayscale(stock), '#151b24', '#778490')
charcoal.putalpha(chapter_stock.getchannel('A'))
charcoal.save(ART / 'ChapterCharcoal.png')
paper = ImageOps.fit(stock.crop((stock.width*.20,stock.height*.19,stock.width*.82,stock.height*.79)), (SIZE,SIZE))
outline = Image.new('L',(SIZE*2,SIZE*2))
ImageDraw.Draw(outline).polygon([(x*2,y*2) for x,y in OUTLINE], fill=255)
outline = outline.resize((SIZE,SIZE),Image.Resampling.LANCZOS)

for name, (chapter, center) in STAMPS.items():
    print_art = ImageOps.fit(Image.open(ART / (chapter+'.png')).convert('RGB'),(214,214),centering=center)
    ink = ImageEnhance.Contrast(ImageOps.grayscale(print_art)).enhance(1.18)
    ink = ImageOps.colorize(ink,'#212026','#e5bb87')
    shape = Image.new('L',(214,214))
    draw = ImageDraw.Draw(shape)
    draw.ellipse((0,0,213,213),fill=255)
    stamp = paper.copy()
    stamp.paste(ink,(37,37),shape)
    rim = ImageDraw.Draw(stamp)
    rim.line(OUTLINE+[OUTLINE[0]],fill='#674f3c',width=3,joint='curve')
    stamp.putalpha(outline)
    stamp.save(ART / (name+'.png'))
