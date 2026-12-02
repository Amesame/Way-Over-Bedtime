#!/usr/bin/env python3
"""Combine approved painted hands, device detail layers and local thumb motion.

Artwork exports only; no Unity import or gameplay changes.
"""
import hashlib
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont, ImageOps

from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
BASE = ART / "phone"
OUT = BASE / "final"
SIZE = (1672, 941)
CLEAR = (311, 250, 1324, 560)
GLASS = (309, 248, 1325, 675)


def rgba(path):
    return Image.open(path).convert("RGBA")


def registered(image):
    image = image.copy()
    # Raw reference includes near-invisible matte fragments. Register glass only;
    # approved hand/casing pixels elsewhere are not filtered, graded or repainted.
    ImageDraw.Draw(image).rectangle((CLEAR[0], CLEAR[1], CLEAR[2] - 1, CLEAR[3] - 1), fill=(0, 0, 0, 0))
    return image


def compose(state, overlays, underlay):
    image = Image.new("RGBA", SIZE)
    if underlay is not None:
        image.alpha_composite(underlay)
    image.alpha_composite(registered(state))
    for overlay in reversed(overlays):
        image.alpha_composite(overlay)
    return image


def placed(image, x, y):
    layer = Image.new("RGBA", SIZE)
    layer.alpha_composite(image, (round(x), round(y)))
    return layer


def screen_art():
    stage = rgba(ART / "assets/base/FightArena.png")
    stage = ImageOps.fit(stage, (GLASS[2] - GLASS[0], GLASS[3] - GLASS[1]), Image.Resampling.LANCZOS, centering=(.5, 1))
    plate = placed(stage, GLASS[0], GLASS[1])
    actors = Image.new("RGBA", SIZE)
    for name, x, baseline, scale in [("RabbitIdle", 550, 640, .55), ("PandaFightIdle", 1080, 640, .53)]:
        image = rgba(ART / "assets/base" / (name + ".png"))
        image = image.resize((round(image.width * scale), round(image.height * scale)), Image.Resampling.LANCZOS)
        actors.alpha_composite(image, (round(x - image.width / 2), round(baseline - 560 * scale)))
    plate.alpha_composite(actors)
    return plate


def filled(image, content):
    layer = content.copy()
    layer.alpha_composite(image)
    return layer


def solid(image, color="#20243b"):
    background = Image.new("RGBA", image.size, color)
    background.alpha_composite(image)
    return background.convert("RGB")


def make_review(original, corrected, states, motions):
    directory = OUT / "previews"
    directory.mkdir(exist_ok=True)
    font = ImageFont.truetype(str(ART / "references/typography/Schoolbell-Regular.ttf"), 25)
    content = screen_art()
    source_filled = filled(original, content)
    corrected_filled = filled(corrected, content)
    board = Image.new("RGB", (1672, 1000), "#20243b")
    draw = ImageDraw.Draw(board)
    for index, (label, image) in enumerate([
        ("APPROVED original hands + original device", source_filled),
        ("SAME painted hands + refined device details", corrected_filled),
    ]):
        reduced = solid(image).resize((836, 471), Image.Resampling.LANCZOS)
        board.paste(reduced, (index * 836, 55))
        draw.text((index * 836 + 15, 15), label, font=font, fill="#f4e9d2")
    room = rgba(ART / "assets/base/Room.png")
    quilt = rgba(ART / "assets/base/Quilt.png")
    quilt = quilt.resize((SIZE[0], round(quilt.height * SIZE[0] / quilt.width)), Image.Resampling.LANCZOS)
    room.alpha_composite(quilt, (0, SIZE[1] - quilt.height))
    phone_in_room = corrected_filled.resize((1505, 847), Image.Resampling.LANCZOS)
    room.alpha_composite(phone_in_room, (84, 135))
    room.convert("RGB").save(directory / "room-game-art-study.png", optimize=True)
    room_small = room.convert("RGB").resize((836, 471), Image.Resampling.LANCZOS)
    board.paste(room_small, (418, 529))
    draw.text((15, 548), "ART ONLY", font=font, fill="#f4e9d2")
    draw.text((15, 586), "No runtime", font=font, fill="#d0b99a")
    board.save(directory / "approved-vs-device-refined.png", optimize=True)
    corrected_filled.convert("RGB").save(directory / "phone-with-game-art.png", optimize=True)
    crop_boxes = {"left": (140, 510, 420, 770), "right": (1235, 510, 1515, 770)}
    for side in ("left", "right"):
        macro_frames = []
        normal_frames = []
        durations = []
        for record, image in zip(motions[side]["frames"], states[side]):
            proof = solid(filled(image, content))
            crop = proof.crop(crop_boxes[side]).resize((560, 520), Image.Resampling.LANCZOS)
            canvas = Image.new("RGB", (560, 570), "#20243b")
            canvas.paste(crop, (0, 45))
            ImageDraw.Draw(canvas).text((12, 10), side + " thumb / " + record["name"], font=font, fill="#f4e9d2")
            macro_frames.append(canvas)
            normal_frames.append(proof.resize((836, 471), Image.Resampling.LANCZOS))
            durations.append(record["duration_ms"])
        macro_frames[0].save(directory / f"{side}-press-macro.gif", save_all=True, append_images=macro_frames[1:],
                            duration=durations, loop=0, disposal=2)
        normal_frames[0].save(directory / f"{side}-press-full.gif", save_all=True, append_images=normal_frames[1:],
                             duration=durations, loop=0, disposal=2)
        sheet = Image.new("RGB", (1400, 650), "#20243b")
        d = ImageDraw.Draw(sheet)
        for index, (record, image) in enumerate(zip(motions[side]["frames"], states[side])):
            thumb = solid(filled(image, content)).crop(crop_boxes[side]).resize((280, 260), Image.Resampling.LANCZOS)
            x, y = index % 4 * 350, index // 4 * 325
            sheet.paste(thumb, (x + 35, y + 40))
            d.text((x + 14, y + 9), f"{index:02d} " + record["name"], font=font, fill="#f4e9d2")
        sheet.save(directory / f"{side}-press-contact.png", optimize=True)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    original = rgba(BASE / "source/approved-phone.png")
    device_root = BASE / "device"
    device = json.loads((device_root / "manifest.json").read_text())
    motion = json.loads((BASE / "thumb-motion/manifest.json").read_text())
    overlay_paths = device["overlay_order_top_to_bottom"]
    overlays = [rgba(device_root / path) for path in overlay_paths]
    underlay = rgba(device_root / device["underlay_filename"])
    rest = compose(original, overlays, underlay)
    rest.save(OUT / "phone-idle.png", optimize=True)
    registered(original).save(OUT / "registered-approved-base.png", optimize=True)
    layers = [{"name": "DEVICE DETAIL — " + path, "image": image} for path, image in zip(overlay_paths, overlays)]
    layers.append({"name": "APPROVED PAINTING — protected glass registration only; hands unchanged", "image": registered(original)})
    if underlay is not None:
        layers.append({"name": "SHELL BACK EDGE — beneath original painting", "image": underlay})
    layers.append({"name": "REFERENCE — exact approved source, hidden", "image": original, "visible": False})
    save_ora(OUT / "phone-source.ora", SIZE, layers)
    frames = {"left": [], "right": []}
    final_manifest = {"approved_source_sha256": hashlib.sha256((BASE / "source/approved-phone.png").read_bytes()).hexdigest(),
        "canvas": list(SIZE), "idle": "phone-idle.png", "registered_glass_pixels_ltrb": list(CLEAR),
        "scope": "original painted hands retained; device details and local thumb interaction only", "sides": {}}
    for side, data in motion["sides"].items():
        (OUT / side).mkdir(exist_ok=True)
        records = []
        for index, record in enumerate(data["frames"]):
            image = compose(rgba(BASE / "thumb-motion" / record["png"]), overlays, underlay)
            path = f"{side}/{index:02d}-" + record["name"] + ".png"
            image.save(OUT / path, optimize=True)
            frames[side].append(image)
            records.append({**record, "png": path})
        final_manifest["sides"][side] = {"frames": records, "allowed_edit_mask": "../thumb-motion/" + data["allowed_edit_mask"]}
    make_review(original, rest, frames, motion["sides"])
    (OUT / "manifest.json").write_text(json.dumps(final_manifest, indent=2) + "\n")
    print("Created approved-painted phone with device details and independent subtle left/right thumb sequences; no Unity changes.")


if __name__ == "__main__":
    main()
