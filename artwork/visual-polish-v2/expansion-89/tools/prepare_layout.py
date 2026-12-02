#!/usr/bin/env python3
"""Write layout metadata and render nine-slice proofs without editing asset PNGs."""
from pathlib import Path
import json
from PIL import Image, ImageDraw
from package import ROOT, font

catalog=json.loads((ROOT/'manifest.json').read_text())['assets']
slice_ids={'panel-01-cream-paper','panel-02-torn-paper','panel-04-indigo-journal','panel-05-stitched-fabric','panel-06-old-timber','panel-08-settings-ledger','panel-10-notice-slip','button-01-long-paper','button-02-short-paper','button-03-square-icon','button-05-folded-primary','button-06-fabric-secondary','button-07-copper-warning','card-06-statistics','control-11-button-tray'}
layouts=[]
for e in catalog:
    if e['status']=='missing':continue
    w,h=e['width'],e['height'];x0,y0,x1,y1=e['substantial_alpha_bounds']
    vw,vh=x1-x0,y1-y0
    m={'id':e['id'],'asset':e['asset_file'],'canvas':[w,h],'pivot_normalized':[.5,.5],'layout':'preserve_aspect','substantial_alpha_bounds_top_left':[x0,y0,x1,y1]}
    if e['id'] in slice_ids:
        # Keep folded corners, stitching and transparent canvas padding outside the stretch center.
        bx=round(vw*.24);by=round(vh*.28)
        left=x0+bx;right=w-x1+bx;top=y0+by;bottom=h-y1+by
        m.update(layout='nine_slice_candidate',border_left_bottom_right_top=[left,bottom,right,top],
            stretch_center_top_left=[left,top,w-right,h-bottom],
            validation='Raster nine-slice proof inspected; importer setup and device review remain integration work.')
    if e['group'] in ['panel','button'] or e['id'] in ['card-06-statistics','card-07-personal-record']:
        m['suggested_text_rect_top_left']=[round(x0+.2*vw),round(y0+.25*vh),round(x1-.2*vw),round(y1-.25*vh)]
    if e['group']=='background':m['layout']='uniform_scale_and_crop'
    if e['group']=='texture':m['layout']='overlay_preserve_aspect' if e['transparent'] else 'material_swatch_not_verified_seamless'
    layouts.append(m)
(ROOT/'layout.json').write_text(json.dumps({'coordinate_system':'Pixels, top-left origin except the explicitly ordered Unity-style border. Bounds are half-open. These are artwork placement recommendations, not an installed importer configuration.','normal_states':'The base button PNG is normal. Interaction variants keep the original full canvas; do not trim states independently.','items':layouts},indent=2)+'\n')

def sliced(src,border,size):
    l,b,r,t=border;tw,th=size
    sx=[0,l,src.width-r,src.width];sy=[0,t,src.height-b,src.height]
    dx=[0,l,tw-r,tw];dy=[0,t,th-b,th]
    out=Image.new('RGBA',size)
    for row in range(3):
        for col in range(3):
            crop=src.crop((sx[col],sy[row],sx[col+1],sy[row+1]))
            target=(dx[col+1]-dx[col],dy[row+1]-dy[row])
            crop=crop.resize(target,Image.Resampling.LANCZOS)
            out.alpha_composite(crop,(dx[col],dy[row]))
    return out

selected=[m for m in layouts if m['id'] in slice_ids]
for start in range(0,len(selected),5):
    group=selected[start:start+5];cw,ch=430,230
    board=Image.new('RGB',(cw*3+24,len(group)*ch+70),'#f1e9da');d=ImageDraw.Draw(board)
    d.text((16,12),'NINE-SLICE ART PROOF / ORIGINAL - WIDER CENTER - TALLER CENTER',font=font(18),fill='#252438')
    for row,m in enumerate(group):
        src=Image.open(ROOT/m['asset']).convert('RGBA')
        versions=[src,sliced(src,m['border_left_bottom_right_top'],(round(src.width*1.5),src.height)),sliced(src,m['border_left_bottom_right_top'],(src.width,round(src.height*1.35)))]
        for col,im in enumerate(versions):
            x,y=12+col*cw,52+row*ch
            tile=Image.new('RGBA',(cw-12,ch-38),'#252438')
            im.thumbnail((cw-32,ch-58),Image.Resampling.LANCZOS)
            tile.alpha_composite(im,((tile.width-im.width)//2,(tile.height-im.height)//2))
            board.paste(tile.convert('RGB'),(x,y))
            d.text((x+4,y+ch-30),m['id'],font=font(12),fill='#252438')
    board.save(ROOT/'reviews'/f'nine-slice-{start//5+1:02}.jpg',quality=92)
print('Wrote layout metadata for',len(layouts),'designs and',len(selected),'nine-slice candidates.')
