#!/usr/bin/env python3
"""Extract authored VisualPolishV2 assets; run from any directory.

Requires Python 3, Pillow and numpy. Source coordinates and manifest rectangles
are top-left, half-open pixels. This produces art only, never Unity metadata.
"""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / "artwork/visual-polish-v2"
OUTPUT = SOURCE / "assets/base"
MANIFEST = ROOT / "docs/visual-polish-v2/asset-manifest.json"
PREVIEW = ROOT / "docs/visual-polish-v2/verification/artwork-contact.png"
ASSETS = {}
SOURCES = {}


def load(path):
    full = SOURCE / path
    if path not in SOURCES:
        image = Image.open(full)
        SOURCES[path] = {"size": list(image.size), "sha256": hashlib.sha256(full.read_bytes()).hexdigest()}
    return Image.open(full).convert("RGBA")


def clean(image):
    """Discard near-invisible encoded matte; preserve opaque authored colors.

    Encoded red/yellow/blue/magenta matte lies outside the painted palette.
    Never chroma-key the copper scarf, fur, UI or warm light. Restrict
    saturated spill cleanup to the immediate transparent silhouette boundary.
    """
    a = np.array(image)
    a[a[:, :, 3] < 32] = 0
    alpha = Image.fromarray(a[:, :, 3])
    edge = np.array(alpha.filter(ImageFilter.MinFilter(3))) < 32
    rgb = a[:, :, :3].astype(np.int16)
    spill = (rgb.max(2) - rgb.min(2) > 150) & (rgb.max(2) > 220)
    a[edge & spill] = 0
    a[a[:, :, 3] == 0] = 0
    return Image.fromarray(a)


def cast_cutout(image):
    """Connectivity-aware trimap for the opaque revised night lineup.

    Grey backdrop components are separated from silver highlights by measured
    color distance and component area. Enclosed backdrop between legs/hair is
    removed too; small isolated highlight islands remain opaque.
    """
    a = np.array(image).astype(np.float32)
    bg = np.array([216.5, 215.5, 223.0])
    distance = np.max(np.abs(a[:, :, :3] - bg), axis=2)
    candidate = Image.fromarray(np.uint8(distance < 34) * 255).copy()
    # Fill the crop's known background through connected candidate pixels.
    for point in [(0, 0), (image.width - 1, 0), (0, image.height - 1), (image.width - 1, image.height - 1)]:
        if candidate.getpixel(point) == 255:
            ImageDraw.floodfill(candidate, point, 128)
    # Backdrop enclosed by legs or strands is not boundary-connected. Remove
    # substantial same-grey islands, but retain tiny isolated silver details.
    while True:
        pending = np.argwhere(np.array(candidate) == 255)
        if not len(pending):
            break
        py, px = pending[0]
        ImageDraw.floodfill(candidate, (int(px), int(py)), 64)
        component = np.array(candidate) == 64
        replacement = 128 if np.count_nonzero(component) >= 64 else 0
        candidate.paste(replacement, mask=Image.fromarray(np.uint8(component) * 255))
    background = np.array(candidate) == 128
    # Extend just one pixel into the antialiased silhouette, never interior.
    adjacent = np.array(Image.fromarray(np.uint8(background) * 255).filter(ImageFilter.MaxFilter(3))) > 0
    alpha = np.ones(distance.shape, dtype=np.float32)
    alpha[background] = 0
    transition = adjacent & ~background & (distance < 70)
    alpha[transition] = np.clip((distance[transition] - 18) / 52, 0, 1)
    # A subpixel alpha feather removes staircase artifacts from the opaque
    # master while preserving the painted silhouette and interior linework.
    alpha = np.array(Image.fromarray(np.uint8(alpha * 255)).filter(ImageFilter.GaussianBlur(.35))).astype(np.float32) / 255
    nonzero = alpha > 0
    a[:, :, :3][nonzero] = np.clip((a[:, :, :3][nonzero] - (1 - alpha[nonzero, None]) * bg) / alpha[nonzero, None], 0, 255)
    a[:, :, 3] = alpha * 255
    a[~nonzero] = 0
    return Image.fromarray(a.astype(np.uint8))


def emit(name, source, crop=None, *, trim=True, padding=4, scale=1.0,
         canvas=None, ground=None, source_ground=None, source_anchor=None, warnings=None, matte=False):
    original = load(source)
    crop = crop or (0, 0, *original.size)
    image = original.crop(crop)
    image = cast_cutout(image) if matte else clean(image)
    bounds = image.getbbox()
    if not bounds:
        raise ValueError(f"Empty extraction: {name}")
    # Absolute source-space silhouette after edge cleanup.
    absolute = [bounds[0] + crop[0], bounds[1] + crop[1], bounds[2] + crop[0], bounds[3] + crop[1]]
    if trim:
        image = image.crop(bounds)
    else:
        bounds = (0, 0, image.width, image.height)
    if scale != 1:
        image = image.resize((round(image.width * scale), round(image.height * scale)), Image.Resampling.LANCZOS)
    if canvas:
        target = Image.new("RGBA", canvas)
        x = (canvas[0] - image.width) // 2
        if source_anchor is not None:
            x = round(canvas[0] / 2 - (source_anchor - absolute[0]) * scale)
        baseline = source_ground if source_ground is not None else absolute[3]
        y = round(ground - (baseline - absolute[1]) * scale)
        target.alpha_composite(image, (x, y))
        image = target
        offset = [x, y]
    elif trim:
        target = Image.new("RGBA", (image.width + 2 * padding, image.height + 2 * padding))
        target.alpha_composite(image, (padding, padding))
        image = target
        offset = [padding, padding]
    else:
        offset = [0, 0]
    if ground is None and name == "ObstacleLog":
        ground = image.height - padding
    image = clean(image)  # Resampling can reintroduce low-alpha saturated matte pixels.
    image.save(OUTPUT / f"{name}.png", optimize=True)
    ASSETS[name] = {"source": source, "crop": list(crop), "source_silhouette_bounds": absolute,
                    "scale": scale, "canvas": list(image.size), "placement": offset,
                    "baseline": ground, "source_baseline": source_ground,
                    "source_anchor_x": source_anchor,
                    "output": str((OUTPUT / f"{name}.png").relative_to(ROOT)),
                    "anchor_pixels_top_left": [image.width / 2, ground if ground is not None else (image.height - padding if matte else image.height / 2)],
                    "pivot_normalized_bottom_left": [.5, 1 - ground / image.height if ground is not None else (padding / image.height if matte else .5)],
                    "alpha_bounds": list(image.getbbox()), "warnings": warnings or []}


def produce():
    OUTPUT.mkdir(parents=True, exist_ok=True)
    for name, source in [("Home", "sources/masters/home.png"), ("Room", "sources/masters/room.png"),
                         ("Dawn", "sources/play/bedroom-dawn.png"), ("Journal", "sources/illustrations/journal.png"),
                         ("Quilt", "sources/play/quilt.png"), ("Phone", "sources/play/phone.png")]:
        emit(name, source, trim=False)
    for i, name in enumerate(["ChapterFight", "ChapterJump", "ChapterLane"]):
        emit(name, "sources/illustrations/chapters.png", (724 * i, 0, 724 * (i + 1), 724), trim=False)
    # Authored worlds have seams at y=341 and 682, not separate illustrations.
    for name, box in [("FightArena", (0, 0, 1536, 341)), ("JumpTrack", (0, 341, 1536, 682)),
                      ("LaneTrack", (0, 682, 1536, 1024))]:
        emit(name, "sources/play/play-worlds.png", box, trim=False)
    ui = {
        "UiPanel": (30, 105, 375, 375), "UiPrimary": (380, 160, 720, 320),
        "UiSecondary": (730, 160, 1070, 320), "UiPressed": (1080, 160, 1425, 320),
        "UiTabActive": (30, 475, 375, 640), "UiTabInactive": (380, 475, 720, 640),
        "UiSliderRail": (730, 505, 1075, 615), "UiSliderFill": (1085, 530, 1420, 590),
        "UiSliderThumb": (100, 765, 295, 980), "UiCheckbox": (440, 765, 660, 985),
        "UiRule": (1080, 850, 1420, 895),
    }
    for name, box in ui.items():
        emit(name, "sources/masters/ui.png", box)
    # Extract only the authored tick, not the second checkbox behind it.
    image = clean(load("sources/masters/ui.png").crop((820, 805, 970, 940)))
    a = np.array(image)
    tick = (a[:, :, 0] > 155) & (a[:, :, 1] > 120) & (a[:, :, 2] > 85)
    a[~tick] = 0
    image = Image.fromarray(a)
    bounds = image.getbbox()
    target = Image.new("RGBA", (bounds[2] - bounds[0] + 8, bounds[3] - bounds[1] + 8))
    target.alpha_composite(image.crop(bounds), (4, 4))
    target.save(OUTPUT / "UiCheck.png", optimize=True)
    ASSETS["UiCheck"] = {"source": "sources/masters/ui.png", "crop": [820, 805, 970, 940],
                          "source_silhouette_bounds": [bounds[0]+820, bounds[1]+805, bounds[2]+820, bounds[3]+805],
                          "scale": 1, "canvas": list(target.size), "placement": [4, 4], "baseline": None,
                          "source_baseline": None, "alpha_bounds": list(target.getbbox()), "warnings": [],
                          "output": str((OUTPUT / "UiCheck.png").relative_to(ROOT)),
                          "anchor_pixels_top_left": [target.width / 2, target.height / 2],
                          "pivot_normalized_bottom_left": [.5, .5],
                          "extraction": "Authored pale tick separated from dark purple checked-button stock by ink color."}
    for row, names, scale in [(0, ["RabbitIdle", "RabbitStrike", "RabbitRecovery"], .92),
                              (1, ["PandaFightIdle", "PandaFightHurt", "PandaFightRecovery"], 1.0)]:
        for col, name in enumerate(names):
            box = (col * 512, row * 540, (col + 1) * 512, 540 if row == 0 else 1024)
            emit(name, "sources/play/fight-poses.png", box, scale=scale, canvas=(512, 576), ground=560,
                 source_ground=496 if row == 0 else 982,
                 warnings=["Rabbit ears touch original source top edge; no missing pixels fabricated."] if row == 0 and col != 1 else [])
    # Two actual side-run frames, one airborne pose, one landing. The lower row
    # has four distinct rear-run drawings. Never pad strips with duplicates.
    for col, name in enumerate(["PandaRun0", "PandaRun1", "PandaJumpRise", "PandaLanding"]):
        emit(name, "sources/play/run-poses.png", (col * 443, 0, (col + 1) * 443 if col < 3 else 1774, 443),
             canvas=(512, 512), ground=480, source_ground=410,
             warnings=["Only one airborne source pose; no separate descent drawing."] if col == 2 else [])
    for col in range(4):
        emit(f"PandaLane{col}", "sources/play/run-poses.png", (col * 443, 443, (col + 1) * 443 if col < 3 else 1774, 887),
             canvas=(384, 512), ground=480, source_ground=850)
    for name, box in [("DoorClosed", (90, 0, 480, 520)), ("DoorAjar", (570, 0, 950, 520)),
                      ("DoorOpen", (1030, 0, 1450, 520)), ("RoomWindow", (50, 520, 490, 1024)),
                      ("BedsideClock", (580, 540, 940, 1024)), ("ObstacleLog", (990, 640, 1536, 970))]:
        if name.startswith("Door"):
            anchor = {"DoorClosed": 284, "DoorAjar": 764, "DoorOpen": 1256}[name]
            emit(name, "sources/illustrations/room-props.png", box, canvas=(448, 528),
                 ground=512, source_ground=500, source_anchor=anchor)
        else:
            emit(name, "sources/illustrations/room-props.png", box)
    # Night identities are deliberately NOT sourced from the friendly threat
    # sheet. Separate crop windows avoid any neighbouring lineup character.
    for name, box in [("Mother", (660, 0, 1035, 807)), ("Father", (1040, 0, 1510, 807)),
                      ("Shadow", (1515, 0, 1920, 807))]:
        emit(name, "sources/masters/cast-night.png", box, matte=True, padding=8,
             warnings=["Extracted from opaque grey night lineup using measured-grey connected components and subpixel alpha feather; includes authored ground shadow."])
    for col, name in enumerate(["ShadowIdle", "ShadowStalk", "ShadowStrike"]):
        emit(name, "sources/illustrations/threat-poses.png", (col * 423, 820, (col + 1) * 423, 1240),
             canvas=(448, 448), ground=432, source_ground=1220,
             warnings=["Authored alternate shadow pose; not used for Mother/Father identity."])
    manifest = {
        "schema": 2, "generator": "docs/visual-polish-v2/tools/prepare_artwork.py",
        "output_directory": str(OUTPUT.relative_to(ROOT)),
        "coordinates": "top-left half-open pixels; normalized coordinates divide by original source dimensions",
        "pixels_per_unit_reference": 100, "character_pivot": "per-asset authored baseline; see pivot_normalized_bottom_left", "other_pivot": "center",
        "processing": {"low_alpha_cutoff": 32, "colored_edge_spill": "saturation span >150, max channel >220, only immediately adjacent to transparency",
                       "normalization": "One constant scale per character/view group, fixed source baseline, shared output canvas; airborne displacement retained.",
                       "requirements": ["Python 3", "Pillow", "numpy"]},
        "frame_counts": {"side_run": 2, "side_airborne": 1, "side_landing": 1, "rear_run": 4},
        "warnings": ["No PandaRun2, PandaRun3 or PandaJumpFall: source does not contain those distinct drawings.",
                     "Friendly Mother/Father threat-poses omitted: revised cast-night identities take precedence.",
                     "No tutorial gesture artwork in source UI sheet.",
                     "Source Rabbit ear tips already touch sheet top; extraction cannot restore unprovided content."],
        "phone": {"source_size": [1672, 941], "glass_rect_pixels": [309, 248, 1325, 675],
                  "glass_rect_normalized_ltrb": [309/1672, 248/941, 1325/1672, 675/941],
                  "glass_rect_unity_xywh": [309/1672, (941-675)/941, (1325-309)/1672, (675-248)/941],
                  "unoccluded_glass_rect_pixels": [311, 250, 1324, 560],
                  "note": "Full original geometry preserved; thumb silhouettes intentionally overlap lower glass. Glass remains transparent; no fill or reshape.",
                  "silhouette_bounds": ASSETS["Phone"]["alpha_bounds"]},
        "sources": SOURCES, "assets": ASSETS,
    }
    MANIFEST.write_text(json.dumps(manifest, indent=2) + "\n")
    contact_sheet()
    print(f"Produced {len(ASSETS)} assets; side run=2, airborne=1, landing=1, rear run=4")
    print("Phone:", json.dumps(manifest["phone"]))
    for name, info in ASSETS.items():
        print(name, "size=", info["canvas"], "alpha_bounds=", info["alpha_bounds"])


def contact_sheet():
    cell_w, cell_h, columns = 280, 220, 5
    rows = (len(ASSETS) + columns - 1) // columns
    sheet = Image.new("RGB", (columns * cell_w, rows * cell_h), "#242335")
    draw = ImageDraw.Draw(sheet)
    for i, (name, info) in enumerate(ASSETS.items()):
        x, y = (i % columns) * cell_w, (i // columns) * cell_h
        # Checkerboard exposes transparent-edge contamination on light/dark.
        for yy in range(y + 25, y + cell_h - 18, 12):
            for xx in range(x + 4, x + cell_w - 4, 12):
                color = "#8e9098" if ((xx-x)//12 + (yy-y)//12) % 2 else "#626474"
                draw.rectangle((xx, yy, min(xx+11, x+cell_w-5), min(yy+11, y+cell_h-19)), fill=color)
        image = Image.open(OUTPUT / f"{name}.png").convert("RGBA")
        image.thumbnail((cell_w - 16, cell_h - 52), Image.Resampling.LANCZOS)
        sheet.paste(image, (x + (cell_w-image.width)//2, y + 27 + (cell_h-52-image.height)//2), image)
        draw.text((x + 6, y + 6), name, fill="white")
        draw.text((x + 6, y + cell_h - 16), f"{info['canvas'][0]}x{info['canvas'][1]}  alpha {info['alpha_bounds']}", fill="#e4d6b6")
    PREVIEW.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(PREVIEW, optimize=True)


if __name__ == "__main__":
    produce()
