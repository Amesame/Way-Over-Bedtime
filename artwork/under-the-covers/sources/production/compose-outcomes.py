"""Compose original in-game Panda sprites on the matching illustrated track."""
from pathlib import Path

from PIL import Image, ImageDraw, ImageEnhance, ImageOps

ROOT = Path(__file__).resolve().parents[4]
ART = ROOT / 'WayOverBedtime/Assets/Artwork'
GAMES = ART / 'Minigames'
OUTPUT = ART / 'UnderTheCovers'

SCENES = {
    'FightClear': ('fight-arena', [('rabbit-idle-v01', (177, 284), 226), ('panda-defeated-v01', (531, 324), 161)]),
    'JumpClear': ('jump-track', [('jump-obstacle-v01', (272, 328), 127), ('panda-airborne-v01', (479, 236), 204)]),
    'LaneClear': ('lane-track', [('lane-obstacle-v01', (550, 259), 112), ('panda-lane-run-v01', (306, 319), 187)]),
    'JumpMiss': ('jump-track', [('jump-obstacle-v01', (488, 312), 161), ('panda-hurt-v01', (324, 269), 185)]),
    'LaneMiss': ('lane-track', [('lane-obstacle-v01', (440, 307), 166), ('panda-lane-run-v01', (383, 357), 171)]),
}

EDGES = [(4,29),(27,21),(61,23),(96,12),(163,15),(250,9),(297,12),(323,5),
         (404,10),(465,7),(525,16),(601,10),(653,14),(683,8),(756,15),(799,11),
         (848,28),(877,24),(895,42),(893,159),(899,231),(891,284),(898,392),
         (888,432),(852,434),(804,447),(729,442),(657,450),(591,441),(525,449),
         (471,442),(392,450),(294,440),(244,449),(191,441),(124,446),(70,439),
         (25,441),(6,424),(10,348),(2,284),(11,204),(6,149),(12,88)]

for name, (track, actors) in SCENES.items():
    paper = ImageOps.fit(Image.open(GAMES / (track+'-v01.png')).convert('RGB'),(900,455))
    if name.endswith('Miss'):
        paper = ImageEnhance.Brightness(paper).enhance(.81)
        paper = Image.blend(paper,Image.new('RGB',paper.size,'#75645b'),.12)
    paper = paper.convert('RGBA')
    for actor, (x,y), height in actors:
        sprite = Image.open(GAMES / (actor+'.png')).convert('RGBA')
        sprite = sprite.crop(sprite.getchannel('A').getbbox())
        sprite.thumbnail((300,height),Image.Resampling.LANCZOS)
        paper.alpha_composite(sprite,(x-sprite.width//2,y-sprite.height//2))
    mask = Image.new('L',(1800,910))
    ImageDraw.Draw(mask).polygon([(x*2,y*2) for x,y in EDGES],fill=255)
    paper.putalpha(mask.resize(paper.size,Image.Resampling.LANCZOS))
    paper.save(OUTPUT / (name+'.png'))
