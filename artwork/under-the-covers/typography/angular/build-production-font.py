"""Build Bedroom Pencil from the original outline proof, with cleaned joins and spacing."""
from pathlib import Path
import argparse

from fontTools.feaLib.builder import addOpenTypeFeaturesFromString
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont
from fontTools.ttLib.removeOverlaps import removeOverlaps

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("output", type=Path)
args = parser.parse_args()
source = Path(__file__).with_name("BedroomPencil-Proof.ttf")

font = TTFont(source, recalcTimestamp=False)
removeOverlaps(font)
cmap = font.getBestCmap()
# On the small cue slips the proof's ellipsis falls below one pixel of ink per dot.
# Cut three distinct pencil marks and give the opening quote its own inward turn.
def cut_mark(character, contours, advance):
    glyph_name = f"uni{ord(character):04X}"
    pen = TTGlyphPen(None)
    for contour in contours:
        pen.moveTo(contour[0])
        for point in contour[1:]:
            pen.lineTo(point)
        pen.closePath()
    if glyph_name not in font.getGlyphOrder():
        font.setGlyphOrder([*font.getGlyphOrder(), glyph_name])
    font["glyf"][glyph_name] = pen.glyph()
    font["hmtx"][glyph_name] = (advance, min(x for contour in contours for x, _ in contour))
    for table in font["cmap"].tables:
        if table.isUnicode():
            table.cmap[ord(character)] = glyph_name


cut_mark("‘", [[(94, 618), (55, 596), (21, 544), (19, 490),
                (53, 468), (96, 485), (91, 523), (62, 535), (72, 565), (107, 603)]], 144)
pebbles = [
    [(20, 43), (36, 87), (81, 98), (109, 70), (104, 26), (66, 7), (27, 12)],
    [(166, 50), (184, 91), (228, 96), (257, 63), (245, 22), (204, 8), (170, 17)],
    [(311, 41), (330, 88), (379, 95), (404, 59), (390, 22), (350, 5), (318, 15)],
]
cut_mark("…", pebbles, 443)
adjustments = {
    "AV": -36, "AW": -30, "AY": -34, "FA": -30, "LT": -26,
    "PA": -22, "TA": -36, "To": -32, "Te": -26, "Va": -26,
    "Wa": -24, "Yo": -30, "Re": -10, "ry": -10,
}
rules = "\n".join(
    f"pos {cmap[ord(pair[0])]} {cmap[ord(pair[1])]} {amount};"
    for pair, amount in adjustments.items()
)
addOpenTypeFeaturesFromString(font, f"feature kern {{\n{rules}\n}} kern;")
names = font["name"]
for name_id, value in {
    1: "Bedroom Pencil", 2: "Regular", 3: "WayOverBedtime.BedroomPencil.Regular",
    4: "Bedroom Pencil Regular", 5: "Version 1.001", 6: "BedroomPencil-Regular",
}.items():
    names.setName(value, name_id, 3, 1, 0x409)
    names.setName(value, name_id, 1, 0, 0)
args.output.parent.mkdir(parents=True, exist_ok=True)
font.save(args.output)
