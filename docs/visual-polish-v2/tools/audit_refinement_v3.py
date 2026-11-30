#!/usr/bin/env python3
"""Validate editable phone/Panda art exports, not aesthetics or gameplay integration."""
import hashlib
import json
import subprocess
from io import BytesIO
from pathlib import Path
from xml.etree import ElementTree as ET
from zipfile import ZIP_STORED, ZipFile

from PIL import Image

ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
REFINEMENT = ART
REPORT = ROOT / "docs/visual-polish-v2/verification/refinement-v3-audit.json"
POSES = ["crouch", "compress", "drive", "rise", "apex", "fall", "reach", "contact", "recoil", "recover"]


def require(value, message):
    if not value:
        raise AssertionError(message)


def image_rgba(path):
    image = Image.open(path)
    image.load()
    require(image.mode == "RGBA", f"Production export is not RGBA: {path}")
    return image


def composite_layers(size, layers):
    composite = Image.new("RGBA", size)
    for image, x, y, opacity in reversed(layers):
        image = image.copy()
        if opacity != 1:
            image.putalpha(image.getchannel("A").point(lambda value: round(value * opacity)))
        composite.alpha_composite(image, (x, y))
    return composite


def validate_ora(path):
    with ZipFile(path) as archive:
        first = archive.infolist()[0]
        require(first.filename == "mimetype" and first.compress_type == ZIP_STORED, f"Invalid ORA header: {path}")
        require(archive.read("mimetype") == b"image/openraster", f"Invalid ORA MIME: {path}")
        root = ET.fromstring(archive.read("stack.xml"))
        size = (int(root.attrib["w"]), int(root.attrib["h"]))
        definitions = root.findall("./stack/layer")
        require(len(definitions) >= 2, f"Not an editable layered art document: {path}")
        names = [layer.attrib["name"] for layer in definitions]
        require(len(names) == len(set(names)), f"Ambiguous ORA layers: {path}")
        visible = []
        for layer in definitions:
            data = archive.read(layer.attrib["src"])
            with Image.open(BytesIO(data)) as decoded:
                decoded.verify()
            if layer.attrib.get("visibility", "visible") == "visible":
                visible.append((Image.open(BytesIO(data)).convert("RGBA"), int(layer.attrib.get("x", 0)),
                                int(layer.attrib.get("y", 0)), float(layer.attrib.get("opacity", 1))))
        rebuilt = composite_layers(size, visible)
        merged = Image.open(BytesIO(archive.read("mergedimage.png"))).convert("RGBA")
        require(rebuilt.size == merged.size and rebuilt.tobytes() == merged.tobytes(), f"ORA visible-layer export mismatch: {path}")
        require(bool(merged.getbbox()), f"Blank ORA default view: {path}")
        return len(definitions)


def validate_svg(path):
    tree = ET.parse(path)
    ids = [element.attrib["id"] for element in tree.iter() if "id" in element.attrib]
    require(len(ids) == len(set(ids)), f"Duplicate SVG ids make editable references ambiguous: {path}")
    for element in tree.iter():
        local = element.tag.rsplit("}", 1)[-1]
        require(local not in {"script", "foreignObject"}, f"Executable SVG content: {path}")
        for key, value in element.attrib.items():
            if key.rsplit("}", 1)[-1] == "href":
                require(value.startswith("data:image/") or value.startswith("#"), f"Non-embedded SVG dependency: {path} -> {value}")
        require(not any(key.lower().startswith("on") for key in element.attrib), f"SVG event handler: {path}")


def audit():
    source = json.loads((ROOT / "docs/visual-polish-v2/asset-manifest.json").read_text())
    for name, info in source["sources"].items():
        require(hashlib.sha256((ART / name).read_bytes()).hexdigest() == info["sha256"], f"Original master changed: {name}")
    phone_root = REFINEMENT / "archive/vector-phone"
    phone = image_rgba(phone_root / "phone.png")
    require(phone.size == (1672, 941), "Phone canvas changed")
    require(not phone.getchannel("A").crop((311, 250, 1324, 560)).getbbox(), "New hands/bezel obstruct the reserved transparent glass")
    require(phone.tobytes() != image_rgba(ART / "assets/base/Phone.png").tobytes(), "Phone export is the unchanged original")
    phone_manifest = json.loads((phone_root / "manifest.json").read_text())
    layers = phone_manifest["layers_top_to_bottom"]
    require(len(layers) >= 6, "Phone grip does not have independently editable anatomy/occlusion parts")
    parts = []
    for relative in layers:
        part = image_rgba(phone_root / relative)
        require(part.size == phone.size, f"Incompatible phone part registration: {relative}")
        parts.append((part, 0, 0, 1))
    reconstructed = composite_layers(phone.size, parts)
    require(reconstructed.tobytes() == phone.tobytes(), "Phone PNG cannot be reconstructed from its delivered parts")
    jump_root = REFINEMENT / "animation/jump"
    jump_manifest = json.loads((jump_root / "manifest.json").read_text())
    frames = jump_manifest["frames"]
    require(len(frames) == len(POSES), "Missing requested jump key poses")
    preview = jump_manifest["preview"]
    require(abs(preview["contact"] - preview["takeoff"] - .8) < .000001, "Jump study changes the requested 0.8-second flight")
    content = []
    for index, (record, name) in enumerate(zip(frames, POSES)):
        require(record["name"] == name, f"Incorrect jump narrative order: {record['name']}")
        require(record["anchor_pixels"] == [256, 480], f"Jump registration moved: {name}")
        png = jump_root / record["png"]
        svg = jump_root / record["svg"]
        require(png.stem == f"{index:02d}-{name}" and svg.stem == png.stem, f"Ambiguous source/frame correspondence: {name}")
        frame = image_rgba(png)
        require(frame.size == (512, 512), f"Inconsistent jump canvas: {name}")
        bounds = frame.getbbox()
        require(bounds and bounds[0] > 0 and bounds[1] > 0 and bounds[2] < 512 and bounds[3] < 512, f"Cropped jump silhouette: {name}")
        content.append(hashlib.sha256(frame.tobytes()).hexdigest())
        validate_svg(svg)
    require(len(set(content)) == len(content), "Duplicate jump frames presented as distinct poses")
    samples = jump_manifest["flight_samples"]
    require(len(samples) == 21, "Missing 25fps flight-only cutout renders")
    sheet_info = jump_manifest["flight_spritesheet"]
    require(sheet_info["cell_size"] == [512, 512] and sheet_info["columns"] == 7 and sheet_info["rows"] == 3,
            "Flight spritesheet cannot be sliced into the delivered canonical cells")
    sheet = image_rgba(jump_root / sheet_info["png"])
    require(sheet.size == (3584, 1536), "Incorrect flight spritesheet dimensions")
    sample_hashes = []
    for index, sample in enumerate(samples):
        require(abs(sample["time_seconds"] - index / 25) < .000001, "Flight samples skip or duplicate a time")
        require(abs(sample["normalized_time"] - index / 20) < .000001, "Flight normalized timing is inconsistent")
        require(abs(sample["source_time_seconds"] - preview["takeoff"] - index / 25) < .000001,
                "Anticipation or recovery leaked into the flight-only sequence")
        require(sample["anchor_pixels"] == [256, 480], "Flight sample registration changed")
        frame = image_rgba(jump_root / sample["png"])
        require(frame.size == (512, 512), "Flight sample canvas changed")
        x, y = index % 7 * 512, index // 7 * 512
        require(sheet.crop((x, y, x + 512, y + 512)).tobytes() == frame.tobytes(),
                f"Spritesheet cell differs from the individual flight export: {index}")
        sample_hashes.append(hashlib.sha256(frame.tobytes()).hexdigest())
    require(len(set(sample_hashes)) == 21, "Duplicated samples masquerade as additional motion")
    pngs = [path for folder in (phone_root, jump_root, REFINEMENT / "reviews/compositions") for path in folder.rglob("*.png")]
    for path in pngs:
        with Image.open(path) as image:
            image.verify()
    svgs = [path for folder in (phone_root, jump_root, REFINEMENT / "reviews/compositions") for path in folder.rglob("*.svg")]
    for path in svgs:
        validate_svg(path)
    archives = [path for folder in (phone_root, jump_root, REFINEMENT / "reviews/compositions") for path in folder.rglob("*.ora")]
    require(len(archives) >= 2, "Missing layered phone/jump sources")
    layer_count = sum(validate_ora(path) for path in archives)
    motion = []
    for path in jump_root.rglob("*.gif"):
        with Image.open(path) as image:
            count = image.n_frames
            require(count >= 10, f"Motion preview lacks the requested poses: {path}")
            duration = 0
            for index in range(count):
                image.seek(index)
                duration += image.info.get("duration", 0)
                image.load()
        motion.append({"path": str(path.relative_to(ROOT)), "frames": count, "duration_ms": duration})
    for path in jump_root.rglob("*.mp4"):
        data = json.loads(subprocess.check_output(["ffprobe", "-v", "error", "-select_streams", "v:0", "-show_entries",
                    "stream=width,height,nb_frames,r_frame_rate,duration", "-of", "json", str(path)], text=True))
        require(bool(data["streams"]), f"Undecodable motion preview: {path}")
        motion.append({"path": str(path.relative_to(ROOT)), **data["streams"][0]})
    require(bool(motion), "Missing inspectable jump animation preview")
    report = {"result": "passed", "phone_layers": len(layers), "distinct_jump_keyposes": len(content),
              "decoded_pngs": len(pngs), "standalone_svgs": len(svgs), "editable_ora_documents": len(archives),
              "editable_layers": layer_count, "motion_previews": motion,
              "baked_interpolated_flight_samples": len(samples), "flight_seconds": .8, "sample_rate_fps": 25,
              "spritesheet_pixels": list(sheet.size),
              "source_masters_preserved": True, "phone_glass_transparent": True,
              "phone_parts_reconstruct_export": True, "jump_anchor_pixels": [256, 480],
              "not_claimed": ["DST aesthetic parity", "independently painted full animation frames", "Unity runtime integration", "GIMP/Krita round-trip"]}
    REPORT.parent.mkdir(parents=True, exist_ok=True)
    REPORT.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    audit()
