#!/usr/bin/env python3
"""Compare generated state artwork without modifying any production image."""
from pathlib import Path
import hashlib
import json
import numpy as np
from PIL import Image, ImageDraw
from package import ROOT, draw_thumb, font

jobs=json.loads((ROOT/'button-state-designs.json').read_text())
rows=[]
for e in jobs:
    path=ROOT/e['asset_file']
    if not path.exists():
        continue
    base=np.asarray(Image.open(ROOT/e['reference']).convert('RGBA'))
    state=np.asarray(Image.open(path).convert('RGBA'))
    r={'id':e['id'],'base_id':e['base_id'],'state':e['state'],'size':[state.shape[1],state.shape[0]],'same_canvas':state.shape==base.shape,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}
    if r['same_canvas']:
        a,b=base[:,:,3]>16,state[:,:,3]>16
        intersection=int((a&b).sum());union=int((a|b).sum())
        r['alpha_iou']=round(intersection/max(1,union),6)
        r['alpha_exact']=bool(np.array_equal(base[:,:,3],state[:,:,3]))
        r['rgb_mean_difference']=round(float(np.abs(base[:,:,:3].astype(float)-state[:,:,:3].astype(float))[a&b].mean()),3)
        def bounds(m):
            yy,xx=np.where(m)
            return [int(xx.min()),int(yy.min()),int(xx.max())+1,int(yy.max())+1]
        r['base_bounds']=bounds(a);r['state_bounds']=bounds(b)
        r['bounds_max_delta']=max(abs(x-y) for x,y in zip(r['base_bounds'],r['state_bounds']))
    rows.append(r)
report={'expected_variants':48,'saved_variants':len(rows),'variants':rows,'review_flags':[r['id'] for r in rows if not r['same_canvas'] or r.get('alpha_iou',0)<.985]}
(ROOT/'reviews/button-state-audit.json').write_text(json.dumps(report,indent=2)+'\n')
buttons=[e for e in json.loads((ROOT/'designs.json').read_text())['designs'] if e['group']=='button']
for start in range(0,len(buttons),4):
    group=buttons[start:start+4]
    if not any((ROOT/'assets/button-states'/ (e['id']+'-hover.png')).exists() for e in group):continue
    cw,ch=310,255
    board=Image.new('RGB',(5*cw+24,len(group)*ch+76),'#f1e9da');d=ImageDraw.Draw(board)
    d.text((16,12),'BUTTON STATES / ORIGINAL - HOVER - PRESSED - FOCUSED - DISABLED',font=font(18),fill='#252438')
    for j,e in enumerate(group):
        for i,state in enumerate(['normal','hover','pressed','focused','disabled']):
            f=ROOT/e['asset_file'] if state=='normal' else ROOT/'assets/button-states'/(e['id']+'-'+state+'.png')
            x,y=12+i*cw,52+j*ch
            if f.exists():draw_thumb(board,f,(x,y,cw-12,ch-48),True)
            d.text((x+4,y+ch-42),e['id'],font=font(11),fill='#252438')
            d.text((x+4,y+ch-24),state,font=font(12),fill='#252438')
    board.save(ROOT/'reviews'/f'button-states-{start//4+1:02}.jpg',quality=93)
print(json.dumps({'saved':len(rows),'flags':report['review_flags'],'metrics':rows},indent=2))
