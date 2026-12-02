#!/usr/bin/env python3
"""Check approved-hand preservation and the delivered phone interaction assets."""
import ast
import hashlib
import json
from pathlib import Path

import numpy as np
from PIL import Image
from audit_refinement_v3 import validate_ora

ROOT = Path(__file__).resolve().parents[3]
BASE = ROOT / 'artwork/visual-polish-v2/phone'
SHA = 'd9d458c1cc677b79cb679f0a90d4b1e05a29feaaef65eb078981f1025be053b5'


def require(condition, message):
    if not condition:
        raise AssertionError(message)


def pixels(path):
    with Image.open(path) as image:
        require(image.size == (1672, 941) and image.mode == 'RGBA', str(path))
        return np.array(image)


def main():
    approved = BASE / 'source/approved-phone.png'
    require(hashlib.sha256(approved.read_bytes()).hexdigest() == SHA, 'Approved source changed')
    require(hashlib.sha256((ROOT / 'artwork/visual-polish-v2/sources/play/phone.png').read_bytes()).hexdigest() == SHA, 'Original master changed')
    original = pixels(approved)
    final = json.loads((BASE / 'final/manifest.json').read_text())
    idle = pixels(BASE / 'final' / final['idle'])
    require(not idle[250:560, 311:1324, 3].any(), 'Protected glass is not transparent')
    # Opaque warm hand pixels, excluding the physical Home ring, must not be recolored.
    y, x = np.mgrid[:941, :1672]
    rgb = original[..., :3].astype(int)
    skin = (original[..., 3] == 255) & (y > 390) & ((x < 405) | (x > 1260))
    skin &= (rgb[..., 0] > rgb[..., 1] + 10) & (rgb[..., 0] > rgb[..., 2] + 15)
    skin &= ((x - 1393) ** 2 + (y - 475) ** 2 > 65 ** 2)
    require(np.array_equal(idle[skin], original[skin]), 'Approved painted hand pixels changed at rest')
    motion = json.loads((BASE / 'thumb-motion/manifest.json').read_text())
    changed_frames = 0
    for side, data in motion['sides'].items():
        require(len(data['frames']) == 7, 'Missing interaction beats')
        mask = np.array(Image.open(BASE / 'thumb-motion' / data['allowed_edit_mask']).convert('L')) > 0
        hashes = []
        for index, record in enumerate(data['frames']):
            path = BASE / 'thumb-motion' / record['png']
            raw = pixels(path)
            require(np.array_equal(raw[~mask], original[~mask]), side + ': changes escaped thumb domain')
            if index in (0, 6):
                require(path.read_bytes() == approved.read_bytes(), side + ': rest is not exact approved source')
            else:
                require(not np.array_equal(raw, original), side + ': missing thumb movement')
                changed_frames += 1
            hashes.append(hashlib.sha256(raw.tobytes()).hexdigest())
            output = pixels(BASE / 'final' / final['sides'][side]['frames'][index]['png'])
            require(np.array_equal(output[~mask], idle[~mask]), side + ': device/opposite hand moved')
            require(not output[250:560, 311:1324, 3].any(), 'Interaction obscures protected glass')
        require(len(set(hashes)) == 6, 'Interaction has duplicate deformations beyond repeated rest')
    archives = list(BASE.rglob('*.ora'))
    layers = sum(validate_ora(path) for path in archives)
    for name in ['detail_original_phone.py', 'animate_original_thumbs.py', 'compose_original_phone.py', 'audit_original_phone.py']:
        path = ROOT / 'docs/visual-polish-v2/tools' / name
        ast.parse(path.read_text(), filename=str(path))
    report = {'result': 'passed', 'approved_source_unchanged': True, 'painted_hand_pixels_preserved_at_rest': True,
              'interaction_frames': 14, 'distinct_deformations': changed_frames, 'rest_endpoints_repeat_intentionally': True,
              'changes_confined_to_local_thumb_masks': True, 'phone_and_opposite_hand_fixed': True,
              'protected_glass_transparent': True, 'editable_ora_documents': len(archives), 'editable_layers': layers,
              'python_sources_syntax': 'passed (4)', 'runtime_integration': False}
    (BASE / 'final/audit.json').write_text(json.dumps(report, indent=2) + '\n')
    print(json.dumps(report, indent=2))


if __name__ == '__main__':
    main()
