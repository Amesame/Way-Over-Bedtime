#!/usr/bin/env python3
"""Copy only the art-locked PNG selection into Unity; never regenerate artwork."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / 'artwork/visual-polish-v2'
DESTINATION = ROOT / 'WayOverBedtime/Assets/Artwork/VisualPolishV2'


def strings(value):
    if isinstance(value, str):
        yield value
    elif isinstance(value, dict):
        for child in value.values():
            yield from strings(child)
    elif isinstance(value, list):
        for child in value:
            yield from strings(child)


def prepare():
    manifest = json.loads((SOURCE / 'manifests/minigame-polish.json').read_text())
    catalog = {entry['path']: entry for entry in manifest['files']}
    anchors = manifest['integration']['lane_prop_anchors']
    base = json.loads((ROOT / 'docs/visual-polish-v2/asset-manifest.json').read_text())
    base_assets = base['assets']
    if isinstance(base_assets, dict):
        base_assets = list(base_assets.values())
    groups = manifest['integration']['frame_groups']
    entries = []
    for relative in sorted(set(strings(manifest['preferred_assets']))):
        entry = catalog[relative]
        if not relative.endswith('.png'):
            continue
        data = (SOURCE / relative).read_bytes()
        if hashlib.sha256(data).hexdigest() != entry['sha256']:
            raise ValueError(f'Artwork hash mismatch: {relative}')
        target = DESTINATION / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        if not target.exists() or target.read_bytes() != data:
            target.write_bytes(data)
        pivot = [0.5, 0.5]
        for group in groups.values():
            if relative in group['frames']:
                pivot = group['pivot_normalized_bottom_left']
        if relative in anchors:
            pivot = anchors[relative]['pivot_normalized_bottom_left']
        if '/threats-results/poses/' in relative and entry.get('alpha_bbox'):
            left, top, right, bottom = entry['alpha_bbox']
            pivot = [(left + right) / (2 * entry['width']), 1 - bottom / entry['height']]
        # Registered props/cast in the base collection retain their source pivot.
        for original in base_assets:
            if isinstance(original, dict) and 'artwork/visual-polish-v2/' + relative == original.get('output'):
                pivot = original.get('pivot_normalized_bottom_left', pivot)
        entries.append(dict(source=relative,
                            runtime='Assets/Artwork/VisualPolishV2/' + relative,
                            sha256=entry['sha256'], width=entry['width'], height=entry['height'],
                            pivot=dict(x=pivot[0], y=pivot[1])))
    sequences = []
    for name, group in groups.items():
        order = group.get('preferred_playback_order', range(1, len(group['frames']) + 1))
        sequences.append(dict(id=name, paths=[group['frames'][i - 1] for i in order],
                              durations=[group['timing_ms_art_study'][i - 1] / 1000 for i in order]))
    result = dict(version=1, sourceCommit='05977308498254fe3c36816d2563b892dab20ee4',
                  entries=entries, sequences=sequences)
    output = DESTINATION / 'runtime-catalog.json'
    text = json.dumps(result, indent=2) + '\n'
    if not output.exists() or output.read_text() != text:
        output.write_text(text)
    print(f'Verified and prepared {len(entries)} locked exports; {len(sequences)} registered sequences.')


if __name__ == '__main__':
    prepare()
