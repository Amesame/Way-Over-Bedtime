"""Minimal OpenRaster export for artwork sources; layers are ordered top to bottom."""
from io import BytesIO
from pathlib import Path
from xml.etree.ElementTree import Element, SubElement, tostring
from zipfile import ZipFile, ZIP_DEFLATED, ZIP_STORED

from PIL import Image


def png_bytes(image):
    stream = BytesIO()
    image.save(stream, "PNG")
    return stream.getvalue()


def save_ora(path, size, layers):
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    merged = Image.new("RGBA", size)
    for layer in reversed(layers):
        if not layer.get("visible", True):
            continue
        image = layer["image"].convert("RGBA").copy()
        opacity = layer.get("opacity", 1.0)
        if opacity != 1:
            image.putalpha(image.getchannel("A").point(lambda value: round(value * opacity)))
        merged.alpha_composite(image, (layer.get("x", 0), layer.get("y", 0)))
    root = Element("image", {"version": "0.0.1", "w": str(size[0]), "h": str(size[1]), "name": path.stem})
    stack = SubElement(root, "stack")
    with ZipFile(path, "w", compression=ZIP_DEFLATED) as archive:
        archive.writestr("mimetype", "image/openraster", compress_type=ZIP_STORED)
        for index, layer in enumerate(layers):
            member = f"data/layer{index:03d}.png"
            image = layer["image"].convert("RGBA")
            SubElement(stack, "layer", {"name": layer["name"], "src": member,
                "opacity": str(layer.get("opacity", 1.0)), "visibility": "visible" if layer.get("visible", True) else "hidden",
                "composite-op": "svg:src-over", "x": str(layer.get("x", 0)), "y": str(layer.get("y", 0))})
            archive.writestr(member, png_bytes(image))
        archive.writestr("stack.xml", tostring(root, encoding="utf-8", xml_declaration=True))
        archive.writestr("mergedimage.png", png_bytes(merged))
        thumbnail = merged.copy()
        thumbnail.thumbnail((256, 256), Image.Resampling.LANCZOS)
        archive.writestr("Thumbnails/thumbnail.png", png_bytes(thumbnail))
    return merged
