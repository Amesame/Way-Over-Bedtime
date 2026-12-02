#!/usr/bin/env python3
"""Art-only staging of refined phone and Panda key poses. Never imports into Unity."""
import json
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont, ImageOps

from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
BASE = ART
OUT = BASE / "reviews/compositions"
GLASS = (309, 248, 1325, 675)
CANVAS = (1672, 941)


def source(name):
    return Image.open(ART / "assets/base" / (name + ".png")).convert("RGBA")


def full_layer(image, x=0, y=0):
    result = Image.new("RGBA", CANVAS)
    result.alpha_composite(image, (round(x), round(y)))
    return result


def phone_study(frame_record, phase):
    refined = Image.open(BASE / "archive/vector-phone/phone.png").convert("RGBA")
    backdrop = ImageOps.fit(source("JumpTrack"), (GLASS[2] - GLASS[0], GLASS[3] - GLASS[1]),
                            Image.Resampling.LANCZOS, centering=(.5, 1))
    plate = full_layer(backdrop, GLASS[0], GLASS[1])
    panda = Image.open(BASE / "animation/jump" / frame_record["png"]).convert("RGBA")
    scale = .55
    panda = panda.resize((round(panda.width * scale), round(panda.height * scale)), Image.Resampling.LANCZOS)
    root_x, floor = 620, 643
    arc = 4 * phase * (1 - phase) * 120
    actor = full_layer(panda, root_x - 256 * scale, floor - 480 * scale - arc)
    log = source("ObstacleLog")
    log.thumbnail((180, 90), Image.Resampling.LANCZOS)
    obstacle = full_layer(log, 1000 - phase * 760 - log.width / 2, floor - log.height)
    shadow = Image.new("RGBA", CANVAS)
    d = ImageDraw.Draw(shadow)
    radius = round(62 * (1 - arc / 300))
    d.ellipse((root_x - radius, floor - 9, root_x + radius, floor + 7), fill=(25, 26, 40, round(80 - arc * .3)))
    # Keep illustration content inside measured glass before foreground thumb occlusion.
    clip = Image.new("L", CANVAS)
    ImageDraw.Draw(clip).rectangle((GLASS[0], GLASS[1], GLASS[2] - 1, GLASS[3] - 1), fill=255)
    for layer in (actor, obstacle, shadow):
        alpha = Image.composite(layer.getchannel("A"), Image.new("L", CANVAS), clip)
        layer.putalpha(alpha)
    layers = [{"name": "REFINED PHONE — flat review reference; editable parts in archive/vector-phone/phone.ora", "image": refined},
              {"name": "PANDA — " + frame_record["name"] + "; preview root arc only", "image": actor},
              {"name": "OBSTACLE — preview staging, not simulation timing", "image": obstacle},
              {"name": "CONTACT SHADOW — art-study placement", "image": shadow},
              {"name": "GAME PLATE — uniform aspect-fill crop", "image": plate}]
    return save_ora(OUT / ("phone-jump-" + frame_record["name"] + ".ora"), CANVAS, layers)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((BASE / "animation/jump/manifest.json").read_text())
    frames = {record["name"]: record for record in manifest["frames"]}
    samples = [("drive", 0), ("rise", .23), ("apex", .5), ("reach", .88), ("contact", 1)]
    contact = Image.new("RGB", (1600, 960), "#1c192d")
    font = ImageFont.truetype(str(ART / "references/typography/Schoolbell-Regular.ttf"), 25)
    draw = ImageDraw.Draw(contact)
    draw.text((22, 12), "Refined phone + Panda jump / ART STUDY — not Unity runtime", font=font, fill="#f4e9d2")
    room = source("Room")
    quilt = source("Quilt")
    quilt = quilt.resize((CANVAS[0], round(quilt.height * CANVAS[0] / quilt.width)), Image.Resampling.LANCZOS)
    quilt = full_layer(quilt, 0, CANVAS[1] - quilt.height)
    records = []
    for index, (name, phase) in enumerate(samples):
        phone = phone_study(frames[name], phase)
        phone.save(OUT / ("phone-jump-" + name + ".png"), optimize=True)
        view = phone.resize((1505, 847), Image.Resampling.LANCZOS)
        layers = [{"name": "PHONE / JUMP composition — separate sources under archive/vector-phone/ and animation/jump/", "image": full_layer(view, 84, 135)},
                  {"name": "QUILT — existing fixed foreground", "image": quilt},
                  {"name": "ROOM — existing fixed master", "image": room}]
        merged = save_ora(OUT / ("bedroom-jump-" + name + ".ora"), CANVAS, layers)
        merged.save(OUT / ("bedroom-jump-" + name + ".png"), optimize=True)
        x, y = (index % 2) * 800, 52 + (index // 2) * 300
        thumbnail = merged.resize((780, 439), Image.Resampling.LANCZOS)
        # Phone-scale proof crops the full room consistently rather than stretching its aspect.
        thumbnail = ImageOps.fit(thumbnail, (780, 255), Image.Resampling.LANCZOS, centering=(.5, .68))
        contact.paste(thumbnail, (x + 10, y))
        draw.text((x + 22, y + 258), name + " / root arc belongs only to this preview", font=font, fill="#f4e9d2")
        records.append({"pose": name, "flight_fraction": phase, "root_y_pixels": 643 - 4 * phase * (1 - phase) * 120})
    draw.text((822, 720), "Source PNG poses keep one fixed anchor.", font=font, fill="#f4e9d2")
    draw.text((822, 756), "Arc and obstacle here are art staging only.", font=font, fill="#d0b99a")
    draw.text((822, 792), "No gameplay timing or scene was modified.", font=font, fill="#d0b99a")
    contact.save(OUT / "combined-review.png", optimize=True)
    (OUT / "manifest.json").write_text(json.dumps({"kind": "art-only composition", "samples": records,
        "glass_pixels_ltrb": list(GLASS), "room_and_quilt": "unchanged production masters",
        "raw_character_frame_root_trajectory": "none; this review adds an explicit separate arc"}, indent=2) + "\n")
    print("Produced five combined phone/Panda art studies and editable review layers; no runtime changes.")


if __name__ == "__main__":
    main()
