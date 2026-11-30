#!/usr/bin/env python3
"""Author native-resolution UI states and editable art-only scene compositions.

No Unity import, screenshot claim, generated poses or baked-in player text.
"""
import json
from pathlib import Path

from openraster_source import save_ora
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter, ImageFont, ImageOps

ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
PRODUCTION = ART / "assets/base"
OUTPUT = ART / "assets/ui/controls"
LAYERED = ART / "sources/scenes"
PROOF = ROOT / "docs/visual-polish-v2/verification"
CREAM = (244, 233, 210, 255)
COPPER = (187, 133, 92, 255)
INK = (27, 24, 44, 255)
MANIFEST = {"states": {}, "compositions": {}, "limitations": [
    "State art derives from the fixed raster UI master at native resolution, not newly painted higher-resolution art.",
    "OpenRaster compositions are artwork previews, not Unity runtime or gameplay acceptance evidence.",
    "Flat background plates remain flat artwork; hidden prop-reference layers do not claim reconstructed background under objects.",
    "In-game lettering remains live Schoolbell; production PNGs do not contain UI labels.",
]}


def art(name):
    return Image.open(PRODUCTION / (name + ".png")).convert("RGBA")


def centered(image, size):
    result = Image.new("RGBA", size)
    result.alpha_composite(image, ((size[0] - image.width) // 2, (size[1] - image.height) // 2))
    return result


def tone(image, brightness=1, saturation=1):
    alpha = image.getchannel("A")
    rgb = ImageEnhance.Color(image.convert("RGB")).enhance(saturation)
    rgb = ImageEnhance.Brightness(rgb).enhance(brightness).convert("RGBA")
    rgb.putalpha(alpha)
    return rgb


def quiet_reading_surface(image):
    """Reduce high-frequency grain only in the label well; retain the painted rim."""
    w, h = image.size
    mask = Image.new("L", image.size)
    ImageDraw.Draw(mask).rounded_rectangle((round(w * .15), round(h * .27), round(w * .85), round(h * .75)),
                                          radius=max(3, h // 9), fill=95)
    mask = mask.filter(ImageFilter.GaussianBlur(max(2, h // 14)))
    softened = image.filter(ImageFilter.GaussianBlur(1.4))
    result = Image.composite(softened, image, mask)
    result.putalpha(image.getchannel("A"))
    return result


def focus_marks(size, inset=8):
    layer = Image.new("RGBA", size)
    draw = ImageDraw.Draw(layer)
    w, h = size
    # Four deliberate nib strokes, not an opaque focus box over the reading surface.
    for points in [[(inset + 22, inset), (inset + 3, inset + 1), (inset, inset + 18)],
                   [(w - inset - 24, inset), (w - inset - 3, inset + 2), (w - inset, inset + 20)],
                   [(inset, h - inset - 22), (inset + 2, h - inset - 3), (inset + 25, h - inset)],
                   [(w - inset - 25, h - inset), (w - inset - 3, h - inset - 2), (w - inset, h - inset - 21)]]:
        draw.line(points, fill=COPPER, width=3, joint="curve")
        draw.line([(x + 1, y - 2) for x, y in points], fill=(244, 233, 210, 170), width=1)
    return layer


def state_family(name, base, text_color=CREAM, size=None):
    original = base.copy()
    if name in {"primary", "secondary", "tab-active", "tab-inactive", "panel"}:
        base = quiet_reading_surface(base)
    size = size or (base.width + 24, base.height + 24)
    normal = centered(base, size)
    states = {"normal": normal, "hover": tone(normal, 1.055),
              "pressed": tone(normal, .9 if text_color == INK else .82, .95),
              "focused": Image.alpha_composite(normal, focus_marks(size)),
              "disabled": tone(normal, .70, .22)}
    directory = OUTPUT / name
    directory.mkdir(parents=True, exist_ok=True)
    for state, image in states.items():
        image.save(directory / f"{state}.png", optimize=True)
    # Transparent annotations are separate hidden editable layers, never burned into PNG states.
    guides = Image.new("RGBA", size)
    d = ImageDraw.Draw(guides)
    inset = [round(size[0] * .12), round(size[1] * .22), round(size[0] * .88), round(size[1] * .78)]
    d.rectangle(inset, outline=(97, 195, 208, 190), width=1)
    layers = [{"name": "GUIDE — safe text area (hide for export)", "image": guides, "visible": False}]
    layers += [{"name": state.upper() + " — complete authored state", "image": image, "visible": state == "normal"}
               for state, image in states.items()]
    layers.append({"name": "SOURCE — original master crop (hidden)", "image": centered(original, size), "visible": False})
    save_ora(directory / f"{name}.ora", size, layers)
    MANIFEST["states"][name] = {"canvas": list(size), "states": list(states), "text_inset_ltrb": inset,
        "suggested_text_srgb": list(text_color[:3]), "focus_marks_separate_from_text": True,
        "source": "sources/masters/ui.png"}
    return states


def controls():
    OUTPUT.mkdir(parents=True, exist_ok=True)
    families = {}
    # Pressed state keeps the identical fold/silhouette. UiPressed from the old atlas is a different object.
    families["primary"] = state_family("primary", art("UiPrimary"), text_color=INK)
    families["secondary"] = state_family("secondary", art("UiSecondary"))
    tab_size = (max(art("UiTabActive").width, art("UiTabInactive").width) + 24,
                max(art("UiTabActive").height, art("UiTabInactive").height) + 24)
    families["tab-active"] = state_family("tab-active", art("UiTabActive"), text_color=INK, size=tab_size)
    families["tab-inactive"] = state_family("tab-inactive", art("UiTabInactive"), size=tab_size)
    families["panel"] = state_family("panel", art("UiPanel"))
    frame = art("UiCheckbox")
    tick = art("UiCheck")
    checked = frame.copy()
    checked.alpha_composite(tick, ((frame.width - tick.width) // 2, (frame.height - tick.height) // 2))
    families["checkbox-off"] = state_family("checkbox-off", frame)
    families["checkbox-on"] = state_family("checkbox-on", checked)
    # Each rail/fill/thumb remains separate. Combined examples are previews only.
    rail = art("UiSliderRail")
    fill = art("UiSliderFill")
    thumb = art("UiSliderThumb")
    slider_size = (rail.width + 24, rail.height + 42)
    track = centered(rail, slider_size)
    slider_dir = OUTPUT / "slider"
    slider_dir.mkdir(exist_ok=True)
    for percent in (0, 25, 50, 75, 100):
        layers = [{"name": "THUMB — independent, move horizontally", "image": Image.new("RGBA", slider_size)},
                  {"name": "FILL — separate original art", "image": Image.new("RGBA", slider_size)},
                  {"name": "RAIL — original stitched art", "image": track}]
        x0, x1 = 22, slider_size[0] - 22
        width = round((x1 - x0) * percent / 100)
        if width:
            fitted = fill.resize((x1 - x0, max(12, rail.height // 3)), Image.Resampling.LANCZOS)
            layers[1]["image"].alpha_composite(fitted.crop((0, 0, width, fitted.height)), (x0, (slider_size[1] - fitted.height) // 2))
        handle = thumb.copy()
        handle.thumbnail((48, 62), Image.Resampling.LANCZOS)
        layers[0]["image"].alpha_composite(handle, (x0 + width - handle.width // 2, (slider_size[1] - handle.height) // 2))
        merged = save_ora(slider_dir / f"preview-{percent}.ora", slider_size, layers)
        merged.save(slider_dir / f"preview-{percent}.png", optimize=True)
    MANIFEST["slider"] = {"rail": "assets/base/UiSliderRail.png", "fill": "assets/base/UiSliderFill.png", "thumb": "assets/base/UiSliderThumb.png",
        "preview_values_percent": [0, 25, 50, 75, 100], "note": "Preview ORAs demonstrate layering only; do not use a combined preview as an interactive slider."}
    # Inspection sheet retains native-size states and clear comparison spacing.
    width, cell_w, cell_h = 1800, 360, 290
    sheet = Image.new("RGB", (width, len(families) * cell_h), "#1c192d")
    draw = ImageDraw.Draw(sheet)
    for row, (name, states) in enumerate(families.items()):
        for col, (state, image) in enumerate(states.items()):
            x, y = col * cell_w, row * cell_h
            draw.text((x + 14, y + 10), f"{name} / {state}", fill="#f4e9d2")
            image = image.copy()
            image.thumbnail((cell_w - 20, cell_h - 50), Image.Resampling.LANCZOS)
            sheet.paste(image, (x + (cell_w - image.width) // 2, y + 30 + (cell_h - 50 - image.height) // 2), image)
    PROOF.mkdir(parents=True, exist_ok=True)
    sheet.save(PROOF / "paper-states-contact.png", optimize=True)


def room_sources():
    LAYERED.mkdir(parents=True, exist_ok=True)
    room = art("Room")
    size = room.size
    # The native flat plate is preserved. The reference prop layers start hidden.
    layers = []
    for name, pos in [("RoomWindow", (25, 80)), ("BedsideClock", (180, 465)),
                      ("DoorClosed", (1150, 95)), ("DoorAjar", (1150, 95)), ("DoorOpen", (1150, 95))]:
        layers.append({"name": "PROP REFERENCE — " + name + " (hidden, independent)", "image": art(name),
                       "x": pos[0], "y": pos[1], "visible": False})
    guide = Image.new("RGBA", size)
    d = ImageDraw.Draw(guide)
    d.rectangle((75, 58, size[0] - 75, size[1] - 58), outline=(97, 195, 208, 190), width=2)
    d.rectangle((510, 120, 1130, 550), outline=(187, 133, 92, 150), width=2)
    layers.insert(0, {"name": "GUIDE — safe content / quiet wall (hidden)", "image": guide, "visible": False})
    layers.append({"name": "ROOM — original fixed master, native resolution", "image": room})
    save_ora(LAYERED / "bedroom-master.ora", size, layers)
    for name in ("Home", "Journal", "Dawn"):
        plate = art(name)
        save_ora(LAYERED / (name.lower() + "-master.ora"), plate.size,
                 [{"name": name.upper() + " — preserved native plate", "image": plate},
                  {"name": "ROOM identity reference (hidden)", "image": room, "visible": False}])
    # Phone's original alpha aperture remains untouched; game content sits beneath the silhouette.
    phone = art("Phone")
    glass = (309, 248, 1325, 675)
    glass_size = (glass[2] - glass[0], glass[3] - glass[1])
    for name, track, actors in [
        ("fight", "FightArena", [("RabbitIdle", 550, 618, 385), ("PandaFightIdle", 1100, 618, 362)]),
        ("jump", "JumpTrack", [("PandaRun0", 555, 615, 255), ("ObstacleLog", 1100, 615, 105)]),
        ("lane", "LaneTrack", [("PandaLane0", 815, 625, 260), ("ObstacleLog", 1045, 525, 82)])]:
        actor_layers = []
        for actor_name, x, baseline, canvas_height in actors:
            image = art(actor_name)
            factor = canvas_height / image.height
            image = image.resize((round(image.width * factor), canvas_height), Image.Resampling.LANCZOS)
            padding = 16 / 576 if actor_name.startswith("Rabbit") or actor_name.startswith("PandaFight") else 32 / 512 if actor_name.startswith("Panda") else 4 / art(actor_name).height
            actor_layers.append({"name": "ACTOR — " + actor_name + " (independent)", "image": image,
                "x": round(x - image.width / 2), "y": round(baseline - image.height * (1 - padding))})
        stage = ImageOps.fit(art(track), glass_size, Image.Resampling.LANCZOS, centering=(.5, 1))
        guide = Image.new("RGBA", phone.size)
        ImageDraw.Draw(guide).rectangle(glass, outline=(97, 195, 208, 220), width=2)
        layers = [{"name": "GUIDE — glass bounds (hidden)", "image": guide, "visible": False},
                  {"name": "PHONE + HANDS — original silhouette; transparent glass", "image": phone}]
        layers.extend(actor_layers)
        layers.append({"name": "GAME PLATE — aspect-fill crop, no stretch", "image": stage, "x": glass[0], "y": glass[1]})
        merged = save_ora(LAYERED / ("phone-" + name + ".ora"), phone.size, layers)
        merged.save(LAYERED / ("phone-" + name + "-preview.png"), optimize=True)
        # Art-only room composition: no counters, controls or claims of gameplay.
        phone_layer = merged.resize((1505, 847), Image.Resampling.LANCZOS)
        quilt = art("Quilt")
        quilt = quilt.resize((size[0], round(quilt.height * size[0] / quilt.width)), Image.Resampling.LANCZOS)
        composed = save_ora(LAYERED / ("bedroom-" + name + "-composition.ora"), size,
            [{"name": "PHONE ART COMPOSITION — reference only, editable separately", "image": phone_layer, "x": 84, "y": 135},
             {"name": "QUILT — separate foreground", "image": quilt, "y": size[1] - quilt.height},
             {"name": "ROOM — fixed native master", "image": room}])
        composed.save(PROOF / ("art-composition-" + name + ".png"), optimize=True)
        MANIFEST["compositions"][name] = {"phone_source": "sources/scenes/phone-" + name + ".ora",
            "scene_source": "sources/scenes/bedroom-" + name + "-composition.ora", "kind": "art-only mockup, NOT runtime",
            "glass_pixels_ltrb": list(glass), "game_plate_fit": "uniform scale and center crop, bottom aligned"}


def lettering_proofs():
    font_path = ART / "references/typography/Schoolbell-Regular.ttf"
    labels = ["Choose a night", "Leaderboard", "Reduced Motion", "Submit victory (optional)"]
    sheet = Image.new("RGB", (1200, 240 * len(labels)), "#1c192d")
    draw = ImageDraw.Draw(sheet)
    directory = OUTPUT / "lettering-proofs"
    directory.mkdir(exist_ok=True)
    for index, label in enumerate(labels):
        # Proof enlarges the blank stock for layout inspection, not as a new high-resolution painting.
        for col, family in enumerate(("primary", "secondary")):
            stock = Image.open(OUTPUT / family / "normal.png").convert("RGBA")
            stock = stock.resize((560, 210), Image.Resampling.LANCZOS)
            text = Image.new("RGBA", stock.size)
            font = ImageFont.truetype(str(font_path), 43 if len(label) < 18 else 32)
            ink = INK if family == "primary" else CREAM
            ImageDraw.Draw(text).text((280, 105), label, font=font, fill=ink, anchor="mm")
            merged = save_ora(directory / f"{index + 1}-{family}.ora", stock.size,
                [{"name": "SCHOOLBELL spacing proof — hide for asset export", "image": text},
                 {"name": "PAPER — preview resize of native stock", "image": stock}])
            sheet.paste(merged, (20 + col * 600, 20 + index * 240), merged)
            draw.text((28 + col * 600, 222 + index * 240), f"{family} / separate Schoolbell layer", fill="#f4e9d2")
    sheet.save(PROOF / "schoolbell-paper-proofs.png", optimize=True)
    MANIFEST["lettering_proofs"] = {"font": str(font_path.relative_to(ROOT)), "labels": labels,
        "text_is_separate_layer": True, "kind": "layout proof only, not exported control imagery"}


def gameplay_vignettes():
    directory = ART / "assets/gameplay-vignettes"
    directory.mkdir(parents=True, exist_ok=True)
    specs = [
        ("fight", "FightArena", [("RabbitStrike", 154, 450, 430), ("PandaFightHurt", 374, 450, 325)]),
        ("jump", "JumpTrack", [("PandaJumpRise", 235, 380, 350), ("ObstacleLog", 323, 465, 114)]),
        ("lane", "LaneTrack", [("PandaLane1", 250, 470, 288), ("ObstacleLog", 377, 363, 85)]),
    ]
    thumbs = Image.new("RGB", (1536, 568), "#1c192d")
    draw = ImageDraw.Draw(thumbs)
    for index, (name, stage_name, actors) in enumerate(specs):
        stage = ImageOps.fit(art(stage_name), (512, 512), Image.Resampling.LANCZOS, centering=(.5, 1))
        layers = []
        for actor_name, x, baseline, height in actors:
            source = art(actor_name)
            image = source.resize((round(source.width * height / source.height), height), Image.Resampling.LANCZOS)
            padding = 16 / 576 if actor_name.startswith("Rabbit") or actor_name.startswith("PandaFight") else 32 / 512 if actor_name.startswith("Panda") else 4 / source.height
            layers.append({"name": "ACTION — " + actor_name, "image": image,
                "x": round(x - image.width / 2), "y": round(baseline - image.height * (1 - padding))})
        layers.append({"name": "STAGE — aspect-fill crop of original panorama", "image": stage})
        merged = save_ora(directory / (name + ".ora"), (512, 512), layers)
        merged.save(directory / (name + ".png"), optimize=True)
        thumbs.paste(merged, (index * 512, 32), merged)
        draw.text((index * 512 + 12, 550), name + " / artwork composition, not runtime", fill="#f4e9d2")
    thumbs.save(PROOF / "gameplay-vignettes-contact.png", optimize=True)
    MANIFEST["gameplay_vignettes"] = {"size": [512, 512], "names": [item[0] for item in specs],
        "kind": "new compositions of actual source poses, not new character drawings", "source_character_resolution_preserved": True}


if __name__ == "__main__":
    controls()
    room_sources()
    lettering_proofs()
    gameplay_vignettes()
    (ART / "manifests").mkdir(parents=True, exist_ok=True)
    (ART / "manifests/artwork-sources.json").write_text(json.dumps(MANIFEST, indent=2) + "\n")
    print("Created native paper state families, separate slider parts, layered master sources and three art-only scene compositions.")
