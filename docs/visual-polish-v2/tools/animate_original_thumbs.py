"""Art-only, anchored local deformations of the approved painted thumbs.
No device overlays, source cleanup, or runtime assets are produced.
"""
from pathlib import Path
import hashlib
import json
import shutil

import numpy as np
from PIL import Image, ImageDraw, ImageFont
from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / 'artwork/visual-polish-v2/phone/source/approved-phone.png'
OUT = ROOT / 'artwork/visual-polish-v2/phone/thumb-motion'
BEATS = [('rest', 0, 160), ('approach', .18, 70), ('contact', .55, 80),
         ('press', 1, 140), ('release', .72, 80), ('settle', .28, 90), ('rest', 0, 240)]
SIZE = (1672, 941)


def sample_premultiplied(src, xx, yy):
    """Bilinear sampling avoids dark fringes on the painted cutout edge."""
    x0 = np.floor(xx).astype(int)
    y0 = np.floor(yy).astype(int)
    fx = (xx - x0)[..., None]
    fy = (yy - y0)[..., None]
    a = src.astype(np.float64) / 255
    a[..., :3] *= a[..., 3:4]
    val = ((a[y0, x0] * (1-fx) + a[y0, x0+1] * fx) * (1-fy)
           + (a[y0+1, x0] * (1-fx) + a[y0+1, x0+1] * fx) * fy)
    rgb = np.divide(val[..., :3], val[..., 3:4], out=np.zeros_like(val[..., :3]), where=val[..., 3:4] > 0)
    return np.rint(np.concatenate([rgb, val[..., 3:4]], axis=2) * 255).astype('uint8')


def backdrop(im, color='#65737b'):
    bg = Image.new('RGBA', im.size, color)
    bg.alpha_composite(im)
    return bg.convert('RGB')


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    source = Image.open(SOURCE).convert('RGBA')
    original = np.array(source)
    manifest = {'source': str(SOURCE.relative_to(ROOT)), 'source_sha256': hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
                'size': SIZE, 'registration': 'Full native canvas; origin (0,0); no trimming or scaling.',
                'art_only': True, 'new_painted_frame_claim': False,
                'timing_note': 'Seven beats, five deformations of the same painting; identical rest endpoints intentionally repeat.',
                'method': 'Inverse smooth local displacement, premultiplied bilinear sampling. Root/casing/opposite hand excluded. Mild pad flattening and anchored joint bend; no new anatomy.',
                'retouch': 'Only newly exposed 1–5px edge strips inside the glass receive transparent glass sampled from the source. No bezel reconstruction or broad hand repaint. The existing lower painted pad rim receives at most 5% extra contact shade, never an opaque mark on clear glass.',
                'protected_glass': [311, 250, 1324, 560], 'sides': {}}
    for side, cx in [('left', 345), ('right', 1251)]:
        folder = OUT / side
        folder.mkdir(exist_ok=True)
        # Compact support stays above the lower bezel and away from Home ring.
        box = (cx-60, 560, cx+61, 674)
        x0,y0,x1,y1 = box
        yy,xx = np.mgrid[y0:y1, x0:x1].astype(float)
        q = ((xx-cx)/55)**2 + ((yy-614)/56)**2
        weight = np.maximum(0, 1-q)**2
        # Root is anchored on the casing side, not dragged with the pad.
        root = np.clip((xx-300)/28, 0, 1) if side == 'left' else np.clip((1339-xx)/28, 0, 1)
        root = root*root*(3-2*root)
        weight *= root
        # Do not touch the phone: only glass or clearly painted skin can move.
        local = original[y0:y1,x0:x1]
        skin = (local[...,0].astype(float) > local[...,2]*1.10) & (local[...,0].astype(float) > local[...,1]*1.03)
        glass = (xx >= 311) & (xx < 1324)
        domain = (weight > .0001) & (glass | skin)
        weight *= domain
        dx = (1.15 if side == 'left' else -1.15) * weight
        dy = (4.15 - .035*(yy-614)) * weight
        allowed = np.zeros(original.shape[:2], dtype='uint8')
        allowed[y0:y1,x0:x1] = domain.astype('uint8')*255
        Image.fromarray(allowed).save(folder/'allowed-edit-mask.png')
        frames=[]
        entries=[]
        for index,(name,pressure,duration) in enumerate(BEATS):
            filename=f'{index:02d}-{name}.png'
            result=original.copy()
            if pressure:
                warped=sample_premultiplied(original, xx-dx*pressure, yy-dy*pressure)
                # Understated contact shade on the already-painted lower pad rim,
                # not on the phone or the transparent gameplay opening.
                alpha = warped[...,3]
                below = np.concatenate([alpha[2:], alpha[-2:]], axis=0)
                contact = domain & (alpha > 180) & (below < 90) & (yy > 625)
                warped[contact,:3] = np.rint(warped[contact,:3] * (1-.05*pressure)).astype('uint8')
                region=result[y0:y1,x0:x1]
                region[domain]=warped[domain]
                Image.fromarray(result).save(folder/filename)
            else:
                # Preserve original bytes, including irrelevant hidden RGB/debris.
                shutil.copyfile(SOURCE, folder/filename)
            frame=Image.fromarray(result)
            frames.append(frame)
            entries.append({'name':name, 'png':str((folder/filename).relative_to(OUT)), 'pressure':pressure, 'duration_ms':duration})
            if pressure:
                # Clearing only the declared local domain allows genuine transparent
                # exposed-glass repairs; a src-over thumb alone cannot erase old edges.
                base=original.copy()
                base[allowed>0]=0
                patch=result[y0:y1,x0:x1].copy()
                patch[~domain]=0
                patch_im=Image.fromarray(patch)
                patch_im.save(folder/f'{index:02d}-{name}-motion-and-glass-repair.png')
                guide=Image.new('RGBA',SIZE)
                guide.putalpha(Image.fromarray(allowed).point(lambda v:80 if v else 0))
                save_ora(folder/f'{index:02d}-{name}-editable.ora', SIZE, [
                    {'name':'Allowed local domain (guide)', 'image':guide,'visible':False},
                    {'name':f'{name}: painted thumb deformation + limited exposed-glass repair', 'image':patch_im,'x':x0,'y':y0},
                    {'name':'Approved painting — local motion domain cut out', 'image':Image.fromarray(base)},
                    {'name':'Approved original reference — unchanged', 'image':source,'visible':False}])
        crop=(cx-90,545,cx+90,710)
        macro=[backdrop(f.crop(crop)).resize((540,495),Image.Resampling.NEAREST) for f in frames]
        proofs=[]
        for f,m in zip(frames,macro):
            canvas=Image.new('RGB',(836,966),'#65737b')
            canvas.paste(backdrop(f).resize((836,471),Image.Resampling.LANCZOS),(0,0))
            canvas.paste(m,(148,471))
            proofs.append(canvas)
        proofs[0].save(OUT/f'{side}-preview.gif',save_all=True,append_images=proofs[1:],duration=[b[2] for b in BEATS],loop=0,disposal=2)
        sheet=Image.new('RGB',(540*4,535*2),'#65737b')
        draw=ImageDraw.Draw(sheet)
        for i,m in enumerate(macro):
            pos=((i%4)*540,(i//4)*535)
            sheet.paste(m,pos)
            draw.text((pos[0]+12,pos[1]+501),f'{i:02d} {BEATS[i][0]}   pressure {BEATS[i][1]}',fill='white')
        sheet.save(OUT/f'{side}-comparison.png')
        manifest['sides'][side]={'frames':entries,'allowed_edit_mask':str((folder/'allowed-edit-mask.png').relative_to(OUT)),
                                 'local_layer_registration':list(box),'tip_max_displacement_px':float(np.max(np.hypot(dx,dy))),
                                 'direction':'down toward glass, with slight inward bend',
                                 'preview':f'{side}-preview.gif','comparison':f'{side}-comparison.png',
                                 'editable_sources':[str(p.relative_to(OUT)) for p in sorted(folder.glob('*.ora'))],
                                 'parts':[str(p.relative_to(OUT)) for p in sorted(folder.glob('*repair.png'))]}
    (OUT/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')


if __name__ == '__main__':
    main()
