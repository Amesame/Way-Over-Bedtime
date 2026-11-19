"""Build Bedroom Pencil from the original outline proof, with cleaned joins and spacing."""
from pathlib import Path
import argparse

from fontTools.feaLib.builder import addOpenTypeFeaturesFromString
from fontTools.ttLib import TTFont
from fontTools.ttLib.removeOverlaps import removeOverlaps

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("output", type=Path)
args = parser.parse_args()
source = Path(__file__).with_name("BedroomPencil-Proof.ttf")

font = TTFont(source, recalcTimestamp=False)
removeOverlaps(font)
cmap = font.getBestCmap()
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
    4: "Bedroom Pencil Regular", 5: "Version 1.000", 6: "BedroomPencil-Regular",
}.items():
    names.setName(value, name_id, 3, 1, 0x409)
    names.setName(value, name_id, 1, 0, 0)
args.output.parent.mkdir(parents=True, exist_ok=True)
font.save(args.output)
