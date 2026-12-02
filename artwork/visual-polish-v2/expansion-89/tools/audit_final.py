#!/usr/bin/env python3
"""Audit the requested 89-design scope, interaction exports, provenance and reviews."""
from pathlib import Path
from collections import Counter
import hashlib,json
from PIL import Image
import numpy as np

ROOT=Path(__file__).resolve().parents[1]
expected={'panel':12,'button':12,'background':8,'card':9,'control':12,'hud':12,'decor':16,'texture':8}
plan=json.loads((ROOT/'designs.json').read_text())
manifest=json.loads((ROOT/'manifest.json').read_text())
review=json.loads((ROOT/'reviews/visual-review.json').read_text())
states=json.loads((ROOT/'button-state-designs.json').read_text())
state_audit=json.loads((ROOT/'reviews/button-state-audit.json').read_text())
layout=json.loads((ROOT/'layout.json').read_text())
errors=[]
def check(ok,message):
    if not ok:errors.append(message)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
check(len(plan['designs'])==89,'89 original designs required')
check(dict(Counter(e['group'] for e in plan['designs']))==expected,'Original category totals differ from approved scope')
check(len({e['id'] for e in plan['designs']})==89,'Original IDs must be unique')
check(len(list((ROOT/'assets').glob('*.png')))==89,'Production originals count differs')
check(len(list((ROOT/'assets/button-states').glob('*.png')))==48,'48 additional button-state PNGs required')
check(len(list((ROOT/'assets').rglob('*.png')))==137,'137 total production PNGs required')
check(not manifest['summary']['duplicate_original_files'],'Duplicate original design files')
check(not manifest['summary']['technical_flags'],'Original transparency/canvas flags remain')
all_hashes=[]
for spec in plan['designs']:
    p=ROOT/spec['asset_file'];check(p.exists(),spec['id']+' missing image')
    if not p.exists():continue
    digest=sha(p);all_hashes.append(digest)
    with Image.open(p) as im:im.load();check(min(im.size)>=500,spec['id']+' unexpectedly small source')
    check((ROOT/spec['prompt_file']).exists(),spec['id']+' missing prompt')
    receipt=ROOT/'sources'/(spec['id']+'.receipt.json')
    check(receipt.exists(),spec['id']+' missing generation receipt')
    if receipt.exists():
        r=json.loads(receipt.read_text());check(r['id']==spec['id'] and r['tool']=='built-in image_gen',spec['id']+' invalid provenance')
    check(review.get('asset_reviews',{}).get(spec['id'],{}).get('sha256')==digest,spec['id']+' no visual review for current pixels')
    check((ROOT/'reviews'/(spec['group']+'-contact.jpg')).exists(),spec['id']+' missing review proof')
check(len(set(all_hashes))==89,'Original PNG content must be unique')
check(len(states)==48 and state_audit['saved_variants']==48,'State catalog/audit incomplete')
check(not state_audit['review_flags'],'State alignment review flags remain')
state_metrics={v['id']:v for v in state_audit['variants']}
for e in states:
    p=ROOT/e['asset_file'];check(p.exists(),e['id']+' missing PNG')
    if not p.exists():continue
    digest=sha(p);all_hashes.append(digest)
    with Image.open(p) as im:
        im.load();a=np.asarray(im.convert('RGBA'))[:,:,3]
        check(im.size==(e['width'],e['height']),e['id']+' canvas differs')
        check(a.min()==0 and a.max()>100,e['id']+' transparency invalid')
        check(max(a[0].max(),a[-1].max(),a[:,0].max(),a[:,-1].max())<=16,e['id']+' visible edge clipping/background')
    check((ROOT/e['prompt_file']).exists(),e['id']+' missing original prompt')
    receipt=ROOT/'sources/button-states'/(e['id']+'.receipt.json')
    check(receipt.exists(),e['id']+' missing generation receipt')
    if receipt.exists():
        r=json.loads(receipt.read_text());check((ROOT/r['prompt']).exists(),e['id']+' missing selected prompt')
    check(review.get('state_reviews',{}).get(e['id'],{}).get('sha256')==digest,e['id']+' no visual review for current pixels')
    check(state_metrics.get(e['id'],{}).get('sha256')==digest,e['id']+' stale state metrics')
    check(state_metrics.get(e['id'],{}).get('alpha_iou',0)>=.985,e['id']+' silhouette deviates materially')
check(len(set(all_hashes))==137,'Production PNG files should be distinct')
# Directly inspect the holes required by the frame/rail designs.
apertures={**{f'card-{n:02}-'+name:(.5,.42) for n,name in [(1,'chapter-fight'),(2,'chapter-jump'),(3,'chapter-lane'),(4,'portrait'),(5,'tutorial'),(9,'paper-photo')]},'card-08-result':(.25,.5),'control-03-checkbox-frame':(.5,.5),'hud-04-progress-frame':(.5,.5),'hud-06-danger-border':(.5,.5),'hud-08-fight-progress':(.5,.5),'hud-10-jump-progress':(.5,.5),'hud-12-lane-progress':(.5,.5)}
for ident,(u,v) in apertures.items():
    im=Image.open(ROOT/'assets'/(ident+'.png')).convert('RGBA');a=np.asarray(im)[:,:,3]
    x,y=round(u*im.width),round(v*im.height)
    check(int(a[y-3:y+4,x-3:x+4].max())<=16,ident+' expected aperture is opaque')
check(len(layout['items'])==89,'Layout metadata incomplete')
slice_entries=[m for m in layout['items'] if m['layout']=='nine_slice_candidate']
check(len(slice_entries)==15,'Fifteen reviewed slice candidates required')
for m in slice_entries:
    l,b,r,t=m['border_left_bottom_right_top'];w,h=m['canvas']
    check(0<l<w-r<w and 0<t<h-b<h,m['id']+' invalid slice center')
check(review.get('nine_slice',{}).get('reviewed_count')==15,'Slice proofs not reviewed')
for i in range(1,4):
    check((ROOT/'reviews'/f'nine-slice-{i:02}.jpg').exists(),'Missing slice proof')
    check((ROOT/'reviews'/f'button-states-{i:02}.jpg').exists(),'Missing button-state proof')
for name in ['README.md','CATALOG.md','reviews/overview.jpg']:
    check((ROOT/name).exists(),'Missing handoff artifact '+name)
report={'passed':not errors,'requirements':{'original_designs':89,'category_counts':expected,'additional_button_states':48,'production_pngs':137,'original_visual_reviews':len(review.get('asset_reviews',{})),'state_visual_reviews':len(review.get('state_reviews',{})),'frame_apertures_checked':len(apertures),'nine_slice_candidates_reviewed':15},'minimum_state_alpha_iou':min(v.get('alpha_iou',0) for v in state_audit['variants']),'limitations':['Artwork and raster preview verification only; no Unity importer/runtime/device integration performed.','Generated state alpha edges are closely registered, not bit-identical to the base.','Texture swatches are not verified seamless.'],'errors':errors}
(ROOT/'reviews/final-audit.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
raise SystemExit(0 if not errors else 1)
