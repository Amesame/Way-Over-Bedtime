#!/usr/bin/env python3
"""Remove only fully transparent right/bottom padding; never repaint or resample."""
from pathlib import Path
from PIL import Image
import numpy as np
import hashlib,json

ROOT=Path(__file__).resolve().parents[1]
jobs=json.loads((ROOT/'button-state-designs.json').read_text())
log_path=ROOT/'sources/button-states/canvas-normalization.json'
log=json.loads(log_path.read_text()) if log_path.exists() else []
for e in jobs:
    p=ROOT/e['asset_file']
    if not p.exists():continue
    im=Image.open(p).convert('RGBA');w,h=e['width'],e['height']
    if im.size==(w,h):continue
    if im.width<w or im.height<h or im.width-w>4 or im.height-h>4:
        raise ValueError('Not a tiny transparent-padding mismatch: '+e['id'])
    a=np.asarray(im.getchannel('A'))
    if im.width>w and a[:,w:].max()!=0:raise ValueError('Would remove visible pixels: '+e['id'])
    if im.height>h and a[h:,:].max()!=0:raise ValueError('Would remove visible pixels: '+e['id'])
    before=hashlib.sha256(p.read_bytes()).hexdigest()
    old_size=list(im.size)
    im.crop((0,0,w,h)).save(p)
    log.append({'id':e['id'],'operation':'Remove fully transparent right/bottom padding only; origin and all visible pixel values unchanged. No resizing/resampling.','source_size':old_size,'target_size':[w,h],'raw_source':'sources/button-states/raw/'+p.name,'source_sha256':before,'output_sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
log_path.write_text(json.dumps(log,indent=2)+'\n')
print('Recorded',len(log),'lossless transparent-padding normalizations.')
