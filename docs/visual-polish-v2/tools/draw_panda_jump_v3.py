"""Independent hybrid cutout/new-parts Panda motion study. No Unity assets modified."""
from pathlib import Path
from io import BytesIO
import base64, json, math, random, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import cairosvg
from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / 'artwork/visual-polish-v2/animation/jump'
for folder in ('frames','parts','sources','previews','samples'):
    (OUT/folder).mkdir(parents=True, exist_ok=True)
NAVY='#393047'; INK='#292435'; CREAM='#dfbfa6'; COPPER='#a25232'

def pngdata(im):
    b=BytesIO(); im.save(b,'PNG'); return base64.b64encode(b.getvalue()).decode()
def render(svg):
    return Image.open(BytesIO(cairosvg.svg2png(bytestring=svg.encode()))).convert('RGBA')
def doc(body,w=512,h=512):
    return f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{body}</svg>'
def path(d, fill, stroke=INK, sw=4):
    return f'<path d="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}" stroke-linejoin="round" stroke-linecap="round"/>'
# A deliberate alpha mask retains the complete visible original head, not its torso/scarf.
source=Image.open(ROOT/'artwork/visual-polish-v2/assets/base/PandaRun0.png').convert('RGBA')
mask=Image.new('L',source.size); ImageDraw.Draw(mask).polygon([(167,108),(365,108),(394,191),(400,258),(377,279),(329,290),(275,285),(228,273),(201,250),(198,214),(165,211)],fill=255)
head=source.copy(); head.putalpha(Image.fromarray(np.minimum(np.asarray(source.getchannel('A')),np.asarray(mask))))
head=head.crop((165,108,400,291))
head_uri='data:image/png;base64,'+pngdata(head)
# Navy/copper washes are visible source cloth; cream uses restrained authored grain
# without sampling the original belly seam into a repeated letter-like texture.
grain_rng=np.random.default_rng(42)
grain=Image.fromarray(np.uint8(np.clip(grain_rng.normal(128,12,(24,24)),0,255))).resize((97,89),Image.Resampling.BICUBIC)
delta=(np.asarray(grain,dtype=float)-128)*.40+grain_rng.normal(0,1,(89,97))
cream_grain=Image.fromarray(np.uint8(np.clip(np.array([223,191,166])[None,None,:]+delta[:,:,None],0,255))).convert('RGBA')
cloth_swatches={CREAM:pngdata(cream_grain),NAVY:pngdata(source.crop((255,405,279,429)))}
def textured(name,d,fill,seed):
    tile=cloth_swatches[fill]
    # Quiet enlarged cloth wash, not a repeated drawn stitch/grid motif.
    defs=f'<defs><clipPath id="clip-{name}"><path d="{d}"/></clipPath><pattern id="cloth-{name}" width="97" height="89" patternUnits="userSpaceOnUse"><image width="97" height="89" xlink:href="data:image/png;base64,{tile}"/></pattern></defs>'
    return defs+path(d,fill,sw=3)+f'<g clip-path="url(#clip-{name})"><path d="{d}" fill="url(#cloth-{name})" opacity=".74"/></g>'
body_d='M-49 -69 C-77 -57 -88 -20 -83 17 C-81 52 -59 74 -20 77 C19 82 63 62 72 25 C84 -13 64 -56 40 -69 Q-3 -87 -49 -69 Z'
body=textured('body',body_d,CREAM,1)+path('M-49 -55 C-65 -15 -63 30 -39 56 M43 -54 C64 -12 57 34 27 61','none','#9a7b70',1.3)
for y in range(-36,44,15):
    body+=path(f'M-63 {y} l7 2 M54 {y+4} l7 -2','none','#a28578',.9)
limb_d='M-25 -7 C-40 11 -29 51 -10 66 C6 78 29 66 31 48 Q35 15 18 -7 Q-3 -24 -25 -7 Z'
limb=textured('limb',limb_d,NAVY,2)
paw_d='M-27 -16 C-43 -10 -43 9 -31 18 Q-9 25 24 20 Q40 16 33 4 Q29 -7 12 -11 Q-8 -26 -27 -16 Z'
paw=textured('paw',paw_d,NAVY,3)+path('M11 -5 Q17 0 15 8 M24 0 Q29 4 27 10','none','#776377',1.2)
hand_d='M-18 -23 C-37 -14 -37 8 -24 22 C-9 36 19 29 29 12 C38 -5 23 -27 6 -29 Q-8 -31 -18 -23 Z'
hand=textured('hand',hand_d,NAVY,4)+path('M-14 -9 Q-1 -16 12 -7 M-5 13 Q8 18 18 10','none','#776377',1.3)
cloth_swatches[COPPER]=pngdata(source.crop((166,241,191,251)))
scarf=textured('bandanna','M-51 -63 Q-12 -51 39 -61 Q39 -45 21 -28 Q-1 -31 -25 -45 Z',COPPER,5)+path('M-36 -56 Q-9 -48 22 -43 M4 -40 L19 -33','none','#cd8b5a',1.2)
tail=textured('tail-far','M0 0 C-22 -14 -51 -20 -82 -16 Q-71 -7 -61 -1 Q-39 9 -2 10 Z',COPPER,6)+path('M-12 2 Q-38 -5 -62 -8','none','#d29161',1.1)
tail_near=textured('tail-near','M0 0 Q-34 -2 -67 21 Q-80 31 -86 32 Q-57 38 -30 23 Q-7 15 4 7 Z',COPPER,7)+path('M-8 7 Q-34 13 -63 27','none','#d29161',1.1)
head_part=f'<image width="235" height="183" xlink:href="{head_uri}"/>'
parts={'torso-authored':body,'limb-authored':limb,'paw-authored':paw,'hand-authored':hand,'bandanna-authored':scarf,'scarf-tail-authored':tail,'scarf-tail-near-authored':tail_near,'head-original-cutout':head_part}
for name,content in parts.items():
    svg=doc(content if name.startswith('head') else f'<g transform="translate(128 128)">{content}</g>',235 if name.startswith('head') else 256,183 if name.startswith('head') else 256)
    (OUT/'parts'/f'{name}.svg').write_text(svg); render(svg).save(OUT/'parts'/f'{name}.png')

# Continuous curved plush silhouettes follow joint controls without segment connectors.
# No complete source image is warped.
# name, center y, squash, head tilt, back knee/foot, front knee/foot, back/front hands, tail angle
poses=[
('crouch',366,.90,-4, (210,424),(202,461),(289,421),(304,461),(192,344),(332,348),-5),
('compress',384,.77,-9,(201,440),(205,461),(301,439),(311,461),(186,377),(316,380),-16),
('drive',339,1.08,2,(218,406),(188,456),(283,415),(308,461),(196,307),(335,296),6),
('rise',345,1.00,3,(217,390),(211,429),(305,359),(292,420),(214,297),(332,312),18),
('apex',351,.94,0,(221,385),(223,429),(319,343),(314,410),(195,322),(337,331),28),
('fall',347,1.00,-3,(220,410),(240,445),(296,411),(325,438),(183,337),(345,311),17),
('reach',351,1.02,-5,(223,419),(219,461),(298,417),(330,461),(195,342),(345,319),8),
('contact',371,.89,-7,(209,432),(209,461),(303,429),(327,461),(185,355),(344,351),-7),
('recoil',385,.76,-10,(202,438),(203,461),(302,439),(318,461),(198,386),(329,379),-19),
('recover',350,1.00,-2,(220,416),(218,461),(290,416),(304,461),(203,345),(332,342),-3),
]
def group(content,transform): return f'<g transform="{transform}">{content}</g>'
def continuous_limb(name,a,b,c,leg=False):
    a=np.array(a,dtype=float);b=np.array(b,dtype=float);c=np.array(c,dtype=float)
    if leg:c=c+np.array([0,-5])  # Rounded sole, including ink, registers at y=480.
    points=[];normals=[]
    for t in np.linspace(0,1,25):
        center=(1-t)**2*a+2*(1-t)*t*b+t*t*c
        tangent=2*(1-t)*(b-a)+2*t*(c-b)
        tangent=tangent/max(np.linalg.norm(tangent),.01)
        radius=(24+17*math.sqrt(1-t)) if leg else (27*(1-t)+30*t)
        points.append(center);normals.append(np.array([-tangent[1],tangent[0]])*radius)
    left=[v+n for v,n in zip(points,normals)];right=[v-n for v,n in zip(points,normals)]
    # One outside contour includes the foot/paw: there is no outlined ankle cuff.
    d=f'M{left[0][0]:.2f} {left[0][1]:.2f} '
    for q in left[1:]:d+=f'L{q[0]:.2f} {q[1]:.2f} '
    if leg:
        d+=f'Q{c[0]-43} {c[1]+11} {c[0]-25} {c[1]+20} Q{c[0]+3} {c[1]+25} {c[0]+29} {c[1]+19} Q{c[0]+45} {c[1]+10} {c[0]+27} {c[1]-4} Q{c[0]+19} {c[1]-11} {right[-1][0]} {right[-1][1]} '
    else:
        end=c+tangent*38
        d+=f'Q{end[0]} {end[1]} {right[-1][0]} {right[-1][1]} '
    for q in reversed(right[:-1]):d+=f'L{q[0]:.2f} {q[1]:.2f} '
    root_direction=(b-a)/max(np.linalg.norm(b-a),.01)
    rootcap=a-root_direction*(40 if leg else 27)
    d+=f'Q{rootcap[0]} {rootcap[1]} {left[0][0]} {left[0][1]} Z'
    result=textured(name,d,NAVY,8)
    if leg:
        result+=path(f'M{c[0]+17} {c[1]+1} q6 5 3 10','none','#796479',1.1)
    else:
        result+=path(f'M{c[0]-12} {c[1]-5} q12 -7 23 1 M{c[0]-4} {c[1]+14} q10 3 18 -4','none','#796479',1.2)
    return result
def pose_layers(p):
    name,cy,sq,tilt,bk,bf,fk,ff,bh,fh,ta=p
    hip=(255,cy+39*sq); shoulder=(256,cy-45*sq)
    layers=[]
    def add(n,s):layers.append((n,s))
    add('far leg — continuous authored plush',continuous_limb('farleg',(hip[0]-25,hip[1]-15),bk,bf,True))
    add('far arm — continuous authored plush',continuous_limb('fararm',(shoulder[0]+25,shoulder[1]+8),(shoulder[0]+59,cy-20),fh))
    add('far scarf tail — textured authored',group(tail,f'translate(224 {cy-68*sq}) rotate({ta})'))
    add('near scarf tail — textured authored',group(tail_near,f'translate(224 {cy-68*sq}) rotate({ta*.72-7})'))
    add('sewn torso — authored',group(body,f'translate(256 {cy}) scale(1 {sq})'))
    add('near thigh and paw — continuous authored plush, in front of belly',continuous_limb('nearleg',(275,hip[1]-16),fk,ff,True))
    add('bandanna seam cover — authored',group(scarf,f'translate(256 {cy}) scale(1 {sq})'))
    add('near arm — continuous authored plush',continuous_limb('neararm',(shoulder[0]-37,shoulder[1]+12),(bh[0]-12,(cy+bh[1])/2),bh))
    # Fixed-size source head. Its bottom overlaps both neck and bandanna.
    hx=281;hy=cy-150*sq
    add('complete visible head — original Run0 masked',group(head_part,f'translate({hx} {hy}) rotate({tilt}) translate(-117.5 -91.5)'))
    return layers
rendered=[]
guide=Image.new('RGBA',(512,512));g=ImageDraw.Draw(guide);g.line((0,480,512,480),fill='#df705b',width=2);g.line((256,0,256,512),fill='#df705b',width=1);g.ellipse((251,475,261,485),outline='red',width=2)
for frame_index,p in enumerate(poses):
    layers=pose_layers(p); svg=doc(''.join(f'<g id="part-{i}" aria-label="{n}">{s}</g>' for i,(n,s) in enumerate(layers)))
    stem=f'{frame_index:02d}-{p[0]}'
    (OUT/'frames'/f'{stem}.svg').write_text(svg)
    im=render(svg); im.save(OUT/'frames'/f'{stem}.png'); rendered.append(im)
    ora=[{'name':n,'image':render(doc(s))} for n,s in reversed(layers)]
    ora.append({'name':'REGISTRATION baseline 480 / anchor 256,480 — hidden','image':guide,'visible':False})
    save_ora(OUT/'sources'/f'{p[0]}.ora',(512,512),ora)
# Labeled sheets are inspection artifacts, never source frames.
font=ImageFont.truetype('/usr/share/fonts/google-noto-vf/NotoSans[wght].ttf',19) if Path('/usr/share/fonts/google-noto-vf/NotoSans[wght].ttf').exists() else ImageFont.load_default()
sheet=Image.new('RGB',(1600,720),'#ded9d7');d=ImageDraw.Draw(sheet)
for i,(p,im) in enumerate(zip(poses,rendered)):
    x=(i%5)*320;y=(i//5)*360
    thumb=im.resize((320,320),Image.Resampling.LANCZOS);sheet.paste(thumb,(x,y),thumb)
    d.line((x,y+300,x+319,y+300),fill='#9e8e91');d.text((x+14,y+327),f'{i+1:02d} {p[0]}',font=font,fill='#302839')
sheet.save(OUT/'previews/contact-sheet.png')
comparison=Image.new('RGB',(1536,570),'#ded9d7');cd=ImageDraw.Draw(comparison)
old_path=OUT/'previews/revision-before-standing.png'
old=Image.open(old_path).convert('RGBA')
for i,(label,im) in enumerate([('BEFORE / fuller torso, hidden thigh',old),('REVISED / visible plush thigh',rendered[-1]),('ORIGINAL Run0 / identity reference',source)]):
    comparison.paste(im,(i*512,0),im)
    cd.line((i*512,480,i*512+511,480),fill='#a64738')
    cd.text((i*512+15,520),label,font=font,fill='#302839')
cd.text((15,550),'Same head scale in all three panels; original reference is a running stance, not reconstructed standing anatomy.',font=font,fill='#58495b')
comparison.save(OUT/'previews/standing-old-vs-new.png')
onion=Image.new('RGBA',(1024,590),'#e0dbd8');od=ImageDraw.Draw(onion)
for col,indices in enumerate(([0,1,2,7,8,9],[2,3,4,5,6,7])):
    for index in indices:
        ghost=rendered[index].copy();ghost.putalpha(ghost.getchannel('A').point(lambda a:round(a*.22)));onion.alpha_composite(ghost,(col*512,30))
    od.line((col*512,510,col*512+511,510),fill='#a64738',width=2);od.line((col*512+256,30,col*512+256,530),fill='#a64738',width=1)
    od.text((col*512+22,550),'GROUND beats' if col==0 else 'FLIGHT articulation (no root arc)',font=font,fill='#302839')
onion.convert('RGB').save(OUT/'previews/onion-registration.png')
# Preview-only root trajectory. Takeoff drive t=.30 to contact t=1.10 = .80s.
times=[0,.16,.30,.46,.68,.83,.98,1.10,1.23,1.45]
def interpolated_sprite(t):
    if t>=1.45:
        a=poses[-1];b=poses[0];f=min(1,(t-1.45)/.25)
    else:
        j=max(0,min(8,next((k-1 for k,v in enumerate(times) if v>t),8)))
        f=min(1,max(0,(t-times[j])/(times[j+1]-times[j])));a=poses[j];b=poses[j+1]
    f=f*f*(3-2*f)
    pp=['interpolated']
    for av,bv in zip(a[1:],b[1:]):
        pp.append(tuple(x+(y-x)*f for x,y in zip(av,bv)) if isinstance(av,tuple) else av+(bv-av)*f)
    return render(doc(''.join(s for _,s in pose_layers(pp))))

# These are interpolated transparent samples, NOT additional authored key poses.
# Runtime trajectory is deliberately absent; anticipation/recovery are excluded.
flight_samples=[]
flight_sheet=Image.new('RGBA',(3584,1536))
for i in range(21):
    flight_time=round(i*.04,2);source_time=round(.30+flight_time,2)
    sprite=interpolated_sprite(source_time)
    filename=f'samples/flight-{i:02d}.png'
    sprite.save(OUT/filename)
    flight_sheet.paste(sprite,((i%7)*512,(i//7)*512))
    flight_samples.append({'png':filename,'time_seconds':flight_time,'normalized_time':i/20,'source_time_seconds':source_time,'anchor_pixels':[256,480]})
flight_sheet.save(OUT/'samples/flight-spritesheet.png')
preview=[]
for t in np.arange(0,1.70,.04):
    sprite=interpolated_sprite(t)
    arc=140*math.sin(math.pi*(t-.30)/.80) if .30<t<1.10 else 0
    canvas=Image.new('RGBA',(768,720),'#d8d2d0');draw=ImageDraw.Draw(canvas)
    draw.line((60,640,708,640),fill='#8e7d85',width=2)
    draw.ellipse((275+arc*.10,632,493-arc*.10,650),fill='#b7abb0')
    canvas.alpha_composite(sprite,(128,round(160-arc)))
    label='ANTICIPATION STUDY' if t<.30 else ('FLIGHT — 0.80 seconds' if t<1.10 else 'CONTACT / RECOVERY STUDY')
    draw.text((28,25),'PANDA / hybrid cutout + authored parts',font=font,fill='#302839');draw.text((28,55),label,font=font,fill='#58495b')
    draw.text((28,685),'Independent art study — no runtime integration or gameplay claim',font=font,fill='#58495b')
    preview.append(canvas.convert('RGB'))
preview[0].save(OUT/'previews/jump-study.gif',save_all=True,append_images=preview[1:],duration=40,loop=0,disposal=2)
preview[0].save(OUT/'previews/jump-study.png',save_all=True,append_images=preview[1:],duration=40,loop=0)
manifest={
 'method':'hybrid cutout/new-parts; ten distinct posed silhouettes, not ten independently painted full frames',
 'status':'Articulation study for visual evaluation; not asserted production-ready or DST parity',
 'canvas':[512,512],'anchor':[256,480],'camera':'right-facing side view','raw_root_trajectory':'none; only pose-local compression and articulation',
 'identity_references':['assets/base/PandaRun0.png','assets/base/PandaJumpRise.png','assets/base/PandaLanding.png','sources/masters/cast-night.png'],
 'original_cutout':{'source':'assets/base/PandaRun0.png','piece':'complete visible head including angular ears, eye patch, button nose and face; intentional alpha polygon','crop':[165,108,400,291],'fixed_size':[235,183],'occluded_anatomy_recovery':False},
 'authored_additions':['full rounded torso and sewn belly','continuous bent plush limb/paw silhouettes','rounded hands with sparse curved seams','neck bandanna','two independently layered scarf tails'],
 'layer_order_bottom_to_top':[n for n,_ in pose_layers(poses[0])],
 'source_cloth_swatches':{'source':'assets/base/PandaRun0.png','cream':'authored low-contrast multiscale cloth grain, not a repeated source seam','navy_crop':[255,405,279,429],'copper_crop':[166,241,191,251],'use':'embedded enlarged surface-only cloth wash within authored silhouettes; no anatomy recovery'},
 'poses':[{'name':p[0],'preview_time_seconds':times[i],'parameters':p[1:]} for i,p in enumerate(poses)],
 'frames':[{'name':p[0],'png':f'frames/{i:02d}-{p[0]}.png','svg':f'frames/{i:02d}-{p[0]}.svg','anchor_pixels':[256,480]} for i,p in enumerate(poses)],
 'flight_samples':flight_samples,
 'flight_samples_method':'21 interpolated cutout samples at 25fps from 10 authored key designs, not 21 independently drawn poses; flight-only .00–.80s inclusive, sampled at source .30–1.10s; no root arc or anticipation/recovery',
 'flight_spritesheet':{'png':'samples/flight-spritesheet.png','columns':7,'rows':3,'cell_size':[512,512],'canvas_pixels':[3584,1536],'order':'row-major top-left'},
 'preview':{'canvas':[768,720],'baseline':640,'root_arc_px':140,'takeoff':.30,'contact':1.10,'flight_seconds':.80,'duration_seconds':1.72,'interpolation':'smoothstep joint positions, torso squash, head/tail angles; constant head dimensions; final .25-second articulated settle from recovery into initial crouch','anticipation_recovery':'separate art-study beats, not proposed gameplay delay'},
 'editable_sources':'Per-pose standalone SVG: authored paths plus embedded original head PNG. Per-pose ORA: named raster parts plus hidden registration. Reusable standalone part SVG/PNG assets.',
 'limitations':['Original fixed head expression is retained; body gesture supplies jump expression.','New anatomy is authored; source cloth swatches texture the new silhouettes.','Limb perspective and cutout joins require visual evaluation before any production adoption.']}
(OUT/'manifest.json').write_text(json.dumps(manifest,indent=2))
print(OUT)
