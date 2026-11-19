from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
from urllib.request import urlopen
from html import escape
from fontTools.ttLib import TTFont
from fontTools.pens.boundsPen import BoundsPen

here=Path(__file__).parent
opts=[
('Bedroom Pencil','custom','BedroomPencil-Proof.ttf'),
('Dokdo','dokdo','Dokdo-Regular.ttf'),
('East Sea Dokdo','eastseadokdo','EastSeaDokdo-Regular.ttf'),
('Road Rage','roadrage','RoadRage-Regular.ttf'),
('Amatic SC Bold','amaticsc','AmaticSC-Bold.ttf'),
('Darumadrop One','darumadropone','DarumadropOne-Regular.ttf'),
]
def fetch(item):
 title,slug,name=item
 if slug != 'custom':
  base=f'https://raw.githubusercontent.com/google/fonts/main/ofl/{slug}/'
  for out,src in [(name,name),(slug+'-OFL.txt','OFL.txt')]:
   with urlopen(base+src,timeout=12) as res:
    (here/out).write_bytes(res.read())
  license_header=(here/(slug+'-OFL.txt')).read_text().splitlines()[:5]
  print(title, license_header, flush=True)
 font=TTFont(here/name)
 glyphs=font.getGlyphSet(); pen=BoundsPen(glyphs)
 glyphs[font.getBestCmap()[ord('H')]].draw(pen)
 cap=(pen.bounds[3]-pen.bounds[1])/font['head'].unitsPerEm
 return title,slug,name,100*.68/cap
with ThreadPoolExecutor() as pool:
 assets=list(pool.map(fetch,opts))
room=(Path.cwd()/'WayOverBedtime/Assets/Artwork/Bedroom/bedroom-base-v02.png').as_uri()
paper=(Path.cwd()/'WayOverBedtime/Assets/Artwork/Minigames/fight-arena-v01.png').as_uri()
style=''.join(f'@font-face{{font-family:{slug};src:url({name});size-adjust:{adjust:.2f}%}}' for _,slug,name,adjust in assets)
cards=''.join(f'''<article style="--specimen:{slug}" class="{slug}"><header>{title}<span>{'ORIGINAL GLYPH PROOF' if slug=='custom' else 'UPSTREAM TTF'}</span></header><div class="title">Way Over Bedtime</div><div class="row"><b>Play Night 1</b><em>Settings</em></div><div class="scene"><div>Caught by Mother</div><b>Retry Night</b></div><div class="chapter">Something in the Room</div><div class="digits">0123456789</div></article>''' for title,slug,_,_ in assets)
(here/'index.html').write_text(f'''<!doctype html><meta charset="utf-8"><title>Way Over Bedtime angular lettering specimens</title>
<style>{style}
*{{box-sizing:border-box}}
html{{background:#151b23;color:#f4e9d2;font-family:system-ui}}
body{{margin:0;padding:36px 44px;min-height:1170px;background:linear-gradient(105deg,rgba(17,27,38,.38),rgba(17,27,38,.55)),url("{room}") center/cover}}
h1{{font:56px/1 custom;margin:0 0 10px}} p{{font-size:18px;color:#c9bdab;margin:0 0 24px}}
main{{display:grid;grid-template-columns:repeat(3,1fr);gap:18px}}
article{{background:#252d39;border:1px solid #728391;padding:16px 22px;min-width:0;box-shadow:0 5px 0 #0e131a}}
article.custom{{border-color:#dfc49a}}
header{{font-size:17px;letter-spacing:.02em;color:#a7bbcb;padding-bottom:10px;border-bottom:1px solid #667785;display:flex;justify-content:space-between}}
header span{{font:11px/2.1 system-ui;letter-spacing:.12em;color:#c9bdab}}
.title,.row,.scene,.chapter,.digits{{font-family:var(--specimen);font-weight:normal}}
.title{{font-size:41px;white-space:nowrap;margin:9px 0 7px;line-height:1.25}}
.row{{display:flex;align-items:center;gap:22px;font-size:31px;min-height:58px}}
b,.chapter{{background:linear-gradient(0deg,rgba(222,195,148,.52),rgba(232,214,174,.55)),url("{paper}") 50% 25% / 150% auto;color:#221d1c}}
b{{display:inline-block;font-weight:normal;padding:4px 17px 6px;clip-path:polygon(0 6%,90% 0,100% 20%,98% 96%,43% 100%,1% 91%);white-space:nowrap}}
em{{font-style:normal;color:#f4e9d2;border-bottom:2px solid #a7bbcb;padding:2px 2px 3px}}
.scene{{margin:9px 0 12px;background:#141921;border-left:3px solid #c17662;padding:5px 13px 9px;font-size:36px;line-height:1.22}}
.scene b{{font-size:28px;margin-top:4px}}
.chapter{{font-size:29px;line-height:1.43;padding:2px 13px 4px;white-space:nowrap;clip-path:polygon(1% 2%,99% 0,100% 93%,45% 100%,0 94%)}}
.digits{{font-size:28px;letter-spacing:1px;color:#a7bbcb;margin-top:5px;line-height:1.4}}
footer{{margin:20px 0 0;color:#c9bdab;font-size:18px}}
</style><h1>Under the Covers / Angular lettering</h1><p>Original TTF proof beside five upstream faces, compared at matched cap height on the bedroom palette.</p><main>{cards}</main><footer>Bedroom Pencil glyph proof &nbsp; ABCDEFGHIJKLMNOPQRSTUVWXYZ &nbsp; abcdefghijklmnopqrstuvwxyz &nbsp; 0123456789</footer>'''.replace('<footer>', '<footer style="font-family:custom;font-size:26px">'))
