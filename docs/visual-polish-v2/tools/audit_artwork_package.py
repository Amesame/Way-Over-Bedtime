#!/usr/bin/env python3
"""Check consumer-visible artwork files, alpha registration and editable layer archives.

This validates the artwork package, not aesthetic parity, Unity integration or animation quality.
"""
import hashlib
import json
from io import BytesIO
from pathlib import Path
from xml.etree import ElementTree as ET
from zipfile import ZIP_STORED, ZipFile

from PIL import Image

import numpy as np
ROOT = Path(__file__).resolve().parents[3]
ART = ROOT / "artwork/visual-polish-v2"
REPORT = ROOT / "docs/visual-polish-v2/verification/artwork-package-audit.json"


def require(condition, message):
    if not condition:
        raise AssertionError(message)


def rgba(path):
    image = Image.open(path)
    image.load()
    require(image.mode == "RGBA", f"Expected transparent RGBA artwork: {path}")
    return image


def audit():
    manifest = json.loads((ROOT / "docs/visual-polish-v2/asset-manifest.json").read_text())
    source_hashes = {}
    for source, metadata in manifest["sources"].items():
        digest = hashlib.sha256((ART / source).read_bytes()).hexdigest()
        require(digest == metadata["sha256"], f"Source master changed: {source}")
        source_hashes[source] = digest
    for name, metadata in manifest["assets"].items():
        path = ROOT / metadata["output"]
        image = rgba(path)
        alpha = np.array(image.getchannel("A"))
        require(not np.any((alpha > 0) & (alpha < 32)), f"Resampling reintroduced near-invisible matte pixels: {name}")
        require(list(image.size) == metadata["canvas"], f"Incorrect canvas: {name}")
        require(list(image.getbbox()) == metadata["alpha_bounds"], f"Incorrect silhouette bounds: {name}")
        x, y = metadata["pivot_normalized_bottom_left"]
        anchor_x, anchor_y = metadata["anchor_pixels_top_left"]
        require(abs(x * image.width - anchor_x) < .001 and abs((1 - y) * image.height - anchor_y) < .001,
                f"Anchor and pivot disagree: {name}")
        if metadata["baseline"] is not None:
            require(abs(anchor_y - metadata["baseline"]) < .001, f"Foot baseline moved: {name}")
    phone = rgba(ART / "assets/base/Phone.png")
    x0, y0, x1, y1 = manifest["phone"]["unoccluded_glass_rect_pixels"]
    require(not phone.getchannel("A").crop((x0, y0, x1, y1)).getbbox(), "Phone glass contains opaque pixels inside the unobstructed rectangle")
    source_info = json.loads((ART / "manifests/artwork-sources.json").read_text())
    state_count = 0
    for family, metadata in source_info["states"].items():
        folder = ART / "assets/ui/controls" / family
        normal = rgba(folder / "normal.png")
        for state in metadata["states"]:
            image = rgba(folder / f"{state}.png")
            require(list(image.size) == metadata["canvas"], f"Control state changes footprint: {family}/{state}")
            if state != "focused":
                require(image.getchannel("A").tobytes() == normal.getchannel("A").tobytes(),
                        f"Control state changes its physical silhouette: {family}/{state}")
            state_count += 1
    active = rgba(ART / "assets/ui/controls/tab-active/normal.png")
    inactive = rgba(ART / "assets/ui/controls/tab-inactive/normal.png")
    require(active.size == inactive.size, "Selected/unselected tabs have incompatible canvases")
    archives = list(ART.rglob("*.ora"))
    layer_count = 0
    for path in archives:
        with ZipFile(path) as archive:
            first = archive.infolist()[0]
            require(first.filename == "mimetype" and first.compress_type == ZIP_STORED, f"Invalid OpenRaster header: {path}")
            require(archive.read("mimetype") == b"image/openraster", f"Incorrect OpenRaster MIME: {path}")
            tree = ET.fromstring(archive.read("stack.xml"))
            size = (int(tree.attrib["w"]), int(tree.attrib["h"]))
            layers = tree.findall("./stack/layer")
            require(bool(layers), f"No editable layers: {path}")
            require(len({layer.attrib["name"] for layer in layers}) == len(layers), f"Ambiguous layer names: {path}")
            rebuilt = Image.new("RGBA", size)
            for layer in reversed(layers):
                encoded = archive.read(layer.attrib["src"])
                with Image.open(BytesIO(encoded)) as decoded:
                    decoded.verify()
                if layer.attrib["visibility"] != "visible":
                    continue
                image = Image.open(BytesIO(encoded)).convert("RGBA")
                opacity = float(layer.attrib["opacity"])
                if opacity != 1:
                    image.putalpha(image.getchannel("A").point(lambda value: round(value * opacity)))
                rebuilt.alpha_composite(image, (int(layer.attrib["x"]), int(layer.attrib["y"])))
            merged = Image.open(BytesIO(archive.read("mergedimage.png"))).convert("RGBA")
            require(merged.size == size and rebuilt.tobytes() == merged.tobytes(), f"Layer visibility/preview mismatch: {path}")
            require(bool(merged.getbbox()), f"Blank default OpenRaster document: {path}")
            layer_count += len(layers)
    svg_files = list((ART / "assets/ui/icons/svg").glob("*.svg"))
    icon_manifest = json.loads((ART / "assets/ui/icons/manifest.json").read_text())
    require(len(svg_files) == icon_manifest["count"], "Icon manifest and source artwork disagree")
    for path in svg_files:
        tree = ET.parse(path)
        for element in tree.iter():
            local = element.tag.rsplit("}", 1)[-1]
            require(local not in {"script", "image", "foreignObject", "text"}, f"Icon is not standalone vector artwork: {path}")
            require(not any(key.endswith("href") for key in element.attrib), f"External icon reference: {path}")
        for size in icon_manifest["sizes"]:
            image = rgba(ART / "assets/ui/icons" / str(size) / (path.stem + ".png"))
            require(image.size == (size, size), f"Incorrect icon export resolution: {path}")
            alpha = image.getchannel("A")
            require(bool(alpha.getbbox()), f"Blank icon: {path}")
            require(all(alpha.getpixel(point) == 0 for point in [(0, 0), (size - 1, 0), (0, size - 1), (size - 1, size - 1)]),
                    f"Opaque icon background corners: {path}")
    # Proofs deliberately contain labels; every other exported production PNG must decode.
    png_files = [path for folder in ["assets/base", "assets/ui/controls", "sources/scenes", "assets/gameplay-vignettes", "assets/ui/icons"]
                 for path in (ART / folder).rglob("*.png")]
    for path in png_files:
        with Image.open(path) as image:
            image.verify()
    font = ART / "references/typography/Schoolbell-Regular.ttf"
    license_file = ART / "references/typography/Schoolbell-LICENSE.txt"
    require(font.stat().st_size > 0 and license_file.stat().st_size > 0, "Typography source or license missing")
    report = {"result": "passed", "production_pngs": len(manifest["assets"]), "control_state_pngs": state_count,
              "editable_openraster_documents": len(archives), "editable_layers": layer_count,
              "original_vector_icons": len(svg_files), "decoded_export_pngs": len(png_files),
              "source_masters_preserved": source_hashes, "phone_unobstructed_glass_transparent": True,
              "scope": "File formats, actual PNG bounds, anchor/pivot agreement, control silhouettes, layer previews, SVG independence and font/license presence.",
              "not_verified": ["DST aesthetic parity", "GIMP/Krita application round-trip", "Unity integration", "finished cutout rigs", "Android runtime"]}
    REPORT.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    audit()
