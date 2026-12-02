#!/usr/bin/env python3
"""Produce editable OpenRaster pose sheets, preserving production PNGs.

Dependencies: Pillow and numpy (also used by prepare_artwork.py). No Unity calls.
Complete authored poses are editable layers, not a fabricated skeletal rig.
"""
from __future__ import annotations

import hashlib
import importlib.util
import json
from pathlib import Path

from PIL import Image, ImageDraw
from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
PRODUCTION = ART / "assets/base"
OUTPUT = ART / "sources/characters"
DETAILS = ROOT / "docs/visual-polish-v2/verification/character-details.png"
META = json.loads((ROOT / "docs/visual-polish-v2/asset-manifest.json").read_text())
SPEC = importlib.util.spec_from_file_location("artwork_processor", Path(__file__).with_name("prepare_artwork.py"))
PROCESSOR = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(PROCESSOR)

GROUPS = {
    "RabbitFight": ["RabbitIdle", "RabbitStrike", "RabbitRecovery"],
    "PandaFight": ["PandaFightIdle", "PandaFightHurt", "PandaFightRecovery"],
    "PandaSide": ["PandaRun0", "PandaRun1", "PandaJumpRise", "PandaLanding"],
    "PandaRear": ["PandaLane0", "PandaLane1", "PandaLane2", "PandaLane3"],
    "Mother": ["Mother"], "Father": ["Father"], "Shadow": ["Shadow"],
}
MASTER_CROPS = {
    "RabbitFight": (390, 95, 650, 807), "PandaFight": (0, 350, 335, 807),
    "PandaSide": (0, 350, 335, 807), "PandaRear": (0, 350, 335, 807),
    "Mother": (660, 0, 1035, 807), "Father": (1040, 0, 1510, 807), "Shadow": (1515, 0, 1920, 807),
}




def source_record(path):
    return {"path": str(path.relative_to(ROOT)), "sha256": hashlib.sha256(path.read_bytes()).hexdigest()}


def build_sheet(name, poses):
    # Work area at native production size, followed by full-resolution reference
    # areas. Large document canvas does NOT enlarge or resample character art.
    origin = (32, 32)
    document_size = (3200, 1200)
    first = Image.open(PRODUCTION / f"{poses[0]}.png").convert("RGBA")
    reference_source = META["assets"][poses[0]]["source"]
    raster_layers, layers = [], []

    def group(title, visible=True):
        return title, visible

    def layer(parent, title, image, xy=(0, 0), visible=True, opacity=1.0, role="pose"):
        title = f"{parent[0]} / {title}"
        visible = visible and parent[1]
        raster_layers.append({"name": title, "image": image, "x": xy[0], "y": xy[1],
                              "visible": visible, "opacity": opacity})
        layers.append({"name": title, "role": role, "index_top_to_bottom": len(layers),
                       "offset": list(xy), "size": list(image.size), "visible": visible,
                       "opacity": opacity, "alpha_bounds": list(image.getbbox()) if image.getbbox() else None})

    guides = group("Registration guides - toggle for native canvas and ground", False)
    guide = Image.new("RGBA", first.size)
    draw = ImageDraw.Draw(guide)
    ground = META["assets"][poses[0]]["baseline"]
    if ground is None:
        ground = first.height - 8
    draw.rectangle((0, 0, first.width-1, first.height-1), outline=(100, 210, 250, 150), width=1)
    draw.line((0, ground, first.width-1, ground), fill=(255, 190, 60, 200), width=1)
    draw.line((first.width//2, 0, first.width//2, first.height-1), fill=(100, 210, 250, 110), width=1)
    draw.ellipse((first.width//2-4, ground-4, first.width//2+4, ground+4), outline=(255, 190, 60, 220))
    layer(guides, "Native pose canvas / centerline / authored ground", guide, origin, role="registration-guide")

    full = group("Complete authored poses - one visible, alternatives hidden")
    for index, pose in enumerate(poses):
        image = Image.open(PRODUCTION / f"{pose}.png").convert("RGBA")
        layer(full, pose, image, origin, index == 0)
    onion = group("Onion skin alignment - transparent alternatives", False)
    for pose in poses[1:]:
        layer(onion, f"Onion skin - {pose}", Image.open(PRODUCTION / f"{pose}.png").convert("RGBA"), origin, True, .22, "onion-skin")
    # A single-pose nightmare identity has no invented alternative. Its guide
    # group remains useful without adding a duplicate named animation frame.
    masters = group("Master identity reference - native revised cast crop", False)
    master = Image.open(ART / "sources/masters/cast-night.png").convert("RGBA").crop(MASTER_CROPS[name])
    layer(masters, "Revised cast-night identity / original opaque grey reference", master, (640, 32), role="master-identity-reference")
    actions = group("Action reference - complete original source, unmodified", False)
    action = Image.open(ART / reference_source).convert("RGBA")
    layer(actions, f"Original {reference_source}", action, (1120, 32), role="action-reference")
    destination = OUTPUT / f"{name}.ora"
    save_ora(destination, document_size, raster_layers)
    return {"file": destination.name, "document_size": list(document_size), "pose_area_origin": list(origin),
            "native_pose_canvas": list(first.size), "ground_y_local": ground,
            "anchor_local": [first.width/2, ground], "anchor_document": [origin[0]+first.width/2, origin[1]+ground],
            "master_reference_crop": list(MASTER_CROPS[name]), "layers": layers,
            "poses": {pose: {**META["assets"][pose], "production": source_record(PRODUCTION / f"{pose}.png")} for pose in poses},
            "limitations": ["Whole poses are editable raster layers; no complete cutout rig or occluded anatomy reconstructed.",
                            "References are retained at native source resolution. Toggle their named layers to compare beside the pose area.",
                            "Default merged view contains only the first authored pose; guides, onion skins and references are hidden."]}


# Actual contours in original source pixels; detail crops are reference views,
# not isolated limbs. No back-of-head, rear arm or hidden anatomy is fabricated.
DETAIL_CROPS = [
    ("Rabbit / ear ink and fur", "sources/play/fight-poses.png", (150, 0, 380, 190)),
    ("Rabbit / eyes and muzzle", "sources/play/fight-poses.png", (170, 175, 345, 300)),
    ("Rabbit / gloves and fingers", "sources/play/fight-poses.png", (175, 250, 340, 365)),
    ("Rabbit / planted feet", "sources/play/fight-poses.png", (105, 425, 380, 505)),
    ("Panda / ears eyes and muzzle", "sources/play/fight-poses.png", (130, 575, 380, 790)),
    ("Panda / fist contour", "sources/play/fight-poses.png", (105, 780, 245, 900)),
    ("Panda / feet and seams", "sources/play/fight-poses.png", (130, 900, 375, 990)),
    ("Side / face and nose", "sources/play/run-poses.png", (160, 70, 360, 245)),
    ("Rear / ears seam scarf", "sources/play/run-poses.png", (115, 485, 330, 690)),
    ("Mother / eyes hair contour", "sources/masters/cast-night.png", (830, 15, 1010, 230)),
    ("Mother / finger contour", "sources/masters/cast-night.png", (790, 420, 925, 600)),
    ("Father / eyes teeth hair", "sources/masters/cast-night.png", (1310, 15, 1510, 220)),
    ("Father / long fingers", "sources/masters/cast-night.png", (1080, 440, 1260, 650)),
    ("Shadow / eyes ear silhouette", "sources/masters/cast-night.png", (1690, 20, 1910, 250)),
    ("Shadow / claw contour", "sources/masters/cast-night.png", (1580, 410, 1760, 600)),
]


def detail_preview():
    # Exact 2x nearest-neighbour magnification exposes pixels rather than
    # manufacturing high-frequency detail with AI or a smoothing resampler.
    row_height, panel_width = 510, 600
    sheet = Image.new("RGB", (panel_width * 2, row_height * len(DETAIL_CROPS)), "#22212c")
    draw = ImageDraw.Draw(sheet)
    records = []
    for row, (name, source, box) in enumerate(DETAIL_CROPS):
        original = Image.open(ART / source).convert("RGBA").crop(box)
        if source == "sources/masters/cast-night.png":
            identity = name.split(" / ", 1)[0]
            info = META["assets"][identity]
            left, top = info["source_silhouette_bounds"][:2]
            px, py = info["placement"]
            # Inspect the fixed production alpha, not a differently matted
            # recrop. These identities are all native scale=1.
            local = (box[0]-left+px, box[1]-top+py, box[2]-left+px, box[3]-top+py)
            cutout = Image.open(PRODUCTION / f"{identity}.png").convert("RGBA").crop(local)
        else:
            cutout = PROCESSOR.clean(original)
        zoom = cutout.resize((cutout.width * 2, cutout.height * 2), Image.Resampling.NEAREST)
        for col, color in enumerate(["#e9e3d7", "#191b2c"]):
            x, y = col * panel_width, row * row_height
            draw.rectangle((x, y+30, x+panel_width-1, y+row_height-1), fill=color)
            draw.text((x+10, y+9), f"{name} | 2x native | {'light' if col == 0 else 'dark'}", fill="white")
            sheet.paste(zoom, (x + (panel_width-zoom.width)//2, y+40), zoom)
        records.append({"name": name, "source": source, "crop": list(box), "zoom": 2,
                        "resampling": "nearest-neighbour; detail reference only, never a rig part",
                        "alpha_bounds_native": list(cutout.getbbox()) if cutout.getbbox() else None})
    DETAILS.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(DETAILS, optimize=True)
    return {"path": str(DETAILS.relative_to(ROOT)), "size": list(sheet.size), "views": records}


def main():
    OUTPUT.mkdir(parents=True, exist_ok=True)
    sheets = {name: build_sheet(name, poses) for name, poses in GROUPS.items()}
    manifest = {"schema": 1, "generator": str(Path(__file__).relative_to(ROOT)),
                "format": "OpenRaster, named editable raster layers arranged by role; native pixels",
                "coordinates": "Top-left pixel coordinates; original production PNGs are never modified.",
                "source_resolution": "No source or production layer is upsampled. Only the explicitly labelled detail preview is displayed at exact 2x.",
                "limitations": META["warnings"] + ["No limb/head cutout exports: overlapping contours do not supply complete independent anatomy.",
                                                   "Nightmare parents each have one source pose, not a fabricated action sequence.",
                                                   "Original opaque cast master retains grey background as a reference; editable production pose uses processed transparency."],
                "source_masters": [source_record(ART / source) for source in sorted({META["assets"][names[0]]["source"] for names in GROUPS.values()})],
                "sheets": sheets, "detail_preview": detail_preview()}
    (OUTPUT / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"Produced {len(sheets)} OpenRaster sheets; {sum(len(v) for v in GROUPS.values())} actual pose layers.")
    print(f"Preview: {manifest['detail_preview']['size']}")


if __name__ == "__main__":
    main()
