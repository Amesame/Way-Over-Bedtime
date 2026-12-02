#!/usr/bin/env python3
"""Inventory original exports and make review thumbnails; never edit production images."""
from pathlib import Path
from collections import Counter
import hashlib
import json
import math
from PIL import Image, ImageDraw, ImageFont
import numpy as np

ROOT = Path(__file__).resolve().parents[1]
PLAN = json.loads((ROOT / 'designs.json').read_text())
FONT = '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf'

def font(size):
    try:
        return ImageFont.truetype(FONT, size)
    except OSError:
        return ImageFont.load_default()

def inventory():
    entries = []
    hashes = {}
    review_path = ROOT / 'reviews/visual-review.json'
    review = json.loads(review_path.read_text()) if review_path.exists() else {}
    for spec in PLAN['designs']:
        item = {k: v for k, v in spec.items() if k != 'prompt'}
        path = ROOT / spec['asset_file']
        item['status'] = 'missing'
        if path.exists():
            with Image.open(path) as source:
                source.load()
                im = source.convert('RGBA')
                a = np.asarray(im.getchannel('A'))
                visible = a > 16
                ys, xs = np.where(visible)
                bounds = [int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1] if len(xs) else None
                digest = hashlib.sha256(path.read_bytes()).hexdigest()
                border = np.concatenate([a[0], a[-1], a[:, 0], a[:, -1]])
                item.update(status='generated_pending_review', width=im.width, height=im.height,
                    mode=source.mode, sha256=digest, bytes=path.stat().st_size,
                    alpha_min=int(a.min()), alpha_max=int(a.max()),
                    transparent_fraction=round(float((a == 0).mean()), 5),
                    substantial_alpha_bounds=bounds, edge_alpha_over_16=int((border > 16).sum()),
                    pivot=[0.5, 0.5], imported_into_unity=False)
                hashes.setdefault(digest, []).append(spec['id'])
                if review.get('asset_reviews', {}).get(spec['id'], {}).get('sha256') == digest:
                    item['status'] = 'visually_reviewed'
                issues = []
                if spec['transparent'] and not (a == 0).any():
                    issues.append('missing_transparency')
                if spec['transparent'] and item['edge_alpha_over_16']:
                    issues.append('visible_pixels_touch_canvas_edge')
                if not spec['transparent'] and int(a.min()) < 250:
                    issues.append('opaque_asset_has_transparency')
                if not bounds:
                    issues.append('empty_image')
                item['technical_flags'] = issues
        receipt = ROOT / 'sources' / (spec['id'] + '.receipt.json')
        item['generation_receipt'] = str(receipt.relative_to(ROOT)) if receipt.exists() else None
        variants = []
        if spec['group'] == 'button':
            for state in ['hover', 'pressed', 'focused', 'disabled']:
                variant = ROOT / 'assets' / 'button-states' / (spec['id'] + '-' + state + '.png')
                v = {'state': state, 'file': str(variant.relative_to(ROOT)), 'exists': variant.exists()}
                if variant.exists():
                    v['sha256'] = hashlib.sha256(variant.read_bytes()).hexdigest()
                    v['canvas'] = list(Image.open(variant).size)
                    v['visually_reviewed'] = review.get('state_reviews', {}).get(variant.stem, {}).get('sha256') == v['sha256']
                    v['generation_receipt'] = 'sources/button-states/' + variant.stem + '.receipt.json'
                variants.append(v)
            item['state_exports'] = variants
        entries.append(item)
    return entries, [ids for ids in hashes.values() if len(ids) > 1]

def draw_thumb(target, path, box, transparent):
    x, y, w, h = box
    tile = Image.new('RGBA', (w, h), '#ddd3c0')
    d = ImageDraw.Draw(tile)
    if transparent:
        d.rectangle((w//2, 0, w, h), fill='#252438')
    im = Image.open(path).convert('RGBA')
    if transparent:
        a = np.asarray(im.getchannel('A'))
        yy, xx = np.where(a > 16)
        if len(xx):
            im = im.crop((max(0,int(xx.min())-6),max(0,int(yy.min())-6),min(im.width,int(xx.max())+7),min(im.height,int(yy.max())+7)))
    im.thumbnail((w-24, h-24), Image.Resampling.LANCZOS)
    tile.alpha_composite(im, ((w-im.width)//2,(h-im.height)//2))
    target.paste(tile.convert('RGB'), (x,y))

def contact_sheets(entries):
    review = ROOT / 'reviews'
    review.mkdir(exist_ok=True)
    for group in PLAN['groups']:
        rows = [e for e in entries if e['group'] == group and e['status'] != 'missing']
        if not rows:
            continue
        cols = 3 if group == 'background' else 4
        cw, ch = (410, 300) if group == 'background' else (310, 260)
        board = Image.new('RGB', (cols*cw+24, math.ceil(len(rows)/cols)*ch+70), '#f1e9da')
        d = ImageDraw.Draw(board)
        d.text((16,12), f'WAY OVER BEDTIME / EXPANSION 89 / {group.upper()} ({len(rows)}/{PLAN["groups"][group]})', font=font(19), fill='#252438')
        for i, e in enumerate(rows):
            x, y = 12+(i%cols)*cw, 56+(i//cols)*ch
            draw_thumb(board, ROOT/e['asset_file'], (x,y,cw-12,ch-58), e['transparent'])
            d.text((x+4,y+ch-50),e['id'],font=font(12),fill='#252438')
            d.text((x+4,y+ch-29),f'{e["width"]} x {e["height"]} / '+ ('RGBA cutout' if e['transparent'] else 'opaque'),font=font(11),fill='#55505c')
        board.save(review / (group+'-contact.jpg'),quality=92)
    existing = [e for e in entries if e['status'] != 'missing']
    if existing:
        cols, cw, ch = 8, 200, 175
        board=Image.new('RGB',(cols*cw+24,math.ceil(len(existing)/cols)*ch+60),'#f1e9da')
        d=ImageDraw.Draw(board)
        d.text((16,12),f'WAY OVER BEDTIME / EXPANSION / {len(existing)} OF 89 ORIGINAL DESIGNS',font=font(20),fill='#252438')
        for i,e in enumerate(existing):
            x,y=12+(i%cols)*cw,48+(i//cols)*ch
            draw_thumb(board,ROOT/e['asset_file'],(x,y,cw-10,ch-32),e['transparent'])
            d.text((x+3,y+ch-26),e['id'],font=font(9),fill='#252438')
        board.save(review/'overview.jpg',quality=90)

def main():
    entries, duplicates = inventory()
    generated = [e for e in entries if e['status'] != 'missing']
    flags = {e['id']: e['technical_flags'] for e in generated if e['technical_flags']}
    summary = {'design_target':89,'generated_designs':len(generated),
        'missing_designs':[e['id'] for e in entries if e['status']=='missing'],
        'generated_by_group':dict(Counter(e['group'] for e in generated)),
        'duplicate_original_files':duplicates,'technical_flags':flags,
        'button_variant_target':48,'button_variants_saved':sum(v['exists'] for e in entries for v in e.get('state_exports',[])),
        'visual_review_complete':len(generated)==89 and all(e['status']=='visually_reviewed' for e in generated),
        'button_variants_reviewed':sum(v.get('visually_reviewed',False) for e in entries for v in e.get('state_exports',[])),
        'runtime_integration':False}
    (ROOT/'manifest.json').write_text(json.dumps({'schema':1,'tool':'built-in image_gen','model':None,'summary':summary,'assets':entries},ensure_ascii=False,indent=2)+'\n')
    contact_sheets(entries)
    print(json.dumps(summary,ensure_ascii=False,indent=2))

if __name__=='__main__':
    main()
