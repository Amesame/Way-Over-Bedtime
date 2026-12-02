"""Add restrained hardware to the approved painting, without redrawing it.

Art-only production script. All coordinates are native pixels; the approved
painting is read-only. New hardware has standalone SVG and RGBA sources.
"""
from io import BytesIO
from pathlib import Path
import hashlib
import json
import random
import sys

import cairosvg
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, str(Path(__file__).resolve().parent))
from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / "artwork/visual-polish-v2/phone/source/approved-phone.png"
OUT = ROOT / "artwork/visual-polish-v2/phone/device"
SIZE = (1672, 941)
APERTURE = (311, 250, 1324, 560)


def svg_document(body, defs):
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="1672" height="941" viewBox="0 0 1672 941"><defs>{defs}</defs>{body}</svg>'


def render(body, defs):
    data = cairosvg.svg2png(bytestring=svg_document(body, defs).encode(), output_width=3344, output_height=1882)
    return Image.open(BytesIO(data)).convert("RGBA").resize(SIZE, Image.Resampling.LANCZOS)


def backed(image, color):
    result = Image.new("RGBA", SIZE, color)
    result.alpha_composite(image)
    return result.convert("RGB")


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / "parts").mkdir(exist_ok=True)
    (OUT / "closeups").mkdir(exist_ok=True)
    original = Image.open(SOURCE).convert("RGBA")
    registered = original.copy()
    registered.paste((0, 0, 0, 0), APERTURE)
    registered.save(OUT / "registered-base.png")
    rng = random.Random(27166)
    # Tiny irregular marks only in new hardware. No source repaint or global noise.
    grain = ''.join(f'<path d="M {rng.uniform(0,48):.2f} {rng.uniform(0,48):.2f} l {rng.uniform(1,4):.2f} -1" stroke="{rng.choice(["#d3b79a", "#1b202b", "#718097"])}" stroke-opacity=".13" stroke-width=".6"/>' for _ in range(65))
    defs = f'''
      <linearGradient id="receiver" x1="0" y1="0" x2="1" y2="0"><stop stop-color="#11141e"/><stop offset=".5" stop-color="#222a38"/><stop offset="1" stop-color="#0c101a"/></linearGradient>
      <radialGradient id="lens"><stop stop-color="#2c3c55"/><stop offset=".52" stop-color="#152338"/><stop offset="1" stop-color="#080e18"/></radialGradient>
      <linearGradient id="button" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#8b756c"/><stop offset=".3" stop-color="#b08a70"/><stop offset=".7" stop-color="#65565a"/><stop offset="1" stop-color="#292b38"/></linearGradient>
      <linearGradient id="back" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#7e6660"/><stop offset=".4" stop-color="#4a4149"/><stop offset="1" stop-color="#242633"/></linearGradient>
      <pattern id="grain" width="48" height="48" patternUnits="userSpaceOnUse">{grain}</pattern>
      <clipPath id="receiver-clip"><path d="M263 390 Q267 387 271 390 L272 466 Q271 472 267 472 Q262 472 261.5 467 L261 395 Q261 392 263 390Z"/></clipPath>
      <clipPath id="control-clip"><path d="M575 161 L575 157 Q576 154.5 581 154.5 L619 154.8 Q624 155 624 158 L624 162Z M647 162 L647 157 Q649 154.6 653 154.6 L692 154.7 Q697 155 697 158 L697 162Z M1116 162 L1116 156 Q1117 153 1122 153 L1181 153.4 Q1186 153.5 1186 157 L1186 162Z"/></clipPath>
    '''
    # Portrait receiver rotates vertically on the landscape handset's left bezel.
    # The original right-side physical Home ring is deliberately not drawn over.
    receiver = '''
      <g id="front-camera-and-receiver">
        <path d="M261 390 Q265 386 270 388 Q274 389 274 395 L274 468 Q274 475 267 475 Q260 474 260 468 L259.5 395Z" fill="#151923" opacity=".38"/>
        <path d="M263 389 Q267 386.5 271 390 L272 466 Q271 472 267 472 Q262 472 261.5 467 L261 395 Q261 392 263 389Z" fill="#777478" opacity=".74"/>
        <path d="M264 392 Q267 390 269 393 L269.5 465 Q269 469 267 469 Q264 468.5 264 465Z" fill="url(#receiver)"/>
        <g clip-path="url(#receiver-clip)"><path d="M262 389 L262.5 464" fill="none" stroke="#b3a18d" stroke-opacity=".46" stroke-width=".8"/><path d="M271 396 L271.4 466" stroke="#0d1019" stroke-width="1.1" opacity=".8"/>
    '''
    for y in range(396, 465, 4):
        receiver += f'<path d="M265 {y} l3 .1" stroke="#677080" stroke-opacity=".48" stroke-width=".7"/>'
    receiver += '''<path d="M259 386 H276 V477 H259Z" fill="url(#grain)"/></g>
        <ellipse cx="267" cy="354" rx="7.5" ry="7.7" fill="#121722" opacity=".63"/>
        <ellipse cx="266.7" cy="353.5" rx="6.1" ry="6.3" fill="#77767d" opacity=".82"/>
        <ellipse cx="266.9" cy="353.8" rx="4.9" ry="5.2" fill="url(#lens)"/>
        <path d="M263.6 352 Q264.1 350.4 266 350.3" fill="none" stroke="#8a98a6" stroke-width=".75" opacity=".55"/>
        <ellipse cx="268" cy="356" rx="1.3" ry="1.1" fill="#3c5169" opacity=".6"/>
      </g>'''
    controls = '''
      <g id="outer-shell-controls">
        <path d="M574 163 L574 157 Q575 153 581 153 L620 153.3 Q626 154 626 158 L626 163Z M646 163 L646 157 Q647 153 654 153 L692 153.2 Q699 154 699 158 L699 163Z M1115 163 L1115 156 Q1115 151.7 1122 151.7 L1181 152 Q1188 152 1188 158 L1188 163Z" fill="#272936" opacity=".9"/>
        <path d="M575 161 L575 157 Q576 154.5 581 154.5 L619 154.8 Q624 155 624 158 L624 162Z M647 162 L647 157 Q649 154.6 653 154.6 L692 154.7 Q697 155 697 158 L697 162Z M1116 162 L1116 156 Q1117 153 1122 153 L1181 153.4 Q1186 153.5 1186 157 L1186 162Z" fill="url(#button)"/>
        <path d="M580 155.4 L617 155.7 M654 155.6 L691 155.6 M1123 153.9 L1179 154.3" stroke="#d0ab85" stroke-width=".8" opacity=".65" stroke-linecap="round"/>
        <g clip-path="url(#control-clip)"><path d="M570 150 H1195 V165 H570Z" fill="url(#grain)"/></g>
        <path d="M577 161.5 L623 162 M650 161.7 L696 162 M1119 161.7 L1183 162" stroke="#1b202c" stroke-width="1" opacity=".8"/>
      </g>'''
    rim = '''
      <g id="fine-glass-separation" fill="none" stroke-linecap="round">
        <path d="M314 241.6 L647 241.6 M690 241.7 L982 241.7 M1034 241.8 L1319 241.8 Q1330 241.8 1331 251 L1331 384" stroke="#121725" stroke-width="1.25" opacity=".52"/>
        <path d="M313 239.4 L522 239.4 M569 239.4 L952 239.5 M1041 239.5 L1309 239.5" stroke="#a0a3b4" stroke-width=".7" opacity=".34"/>
        <path d="M304.1 257 L304.1 387 M304.2 414 L304.3 519 M1333 292 L1333 504" stroke="#808b9e" stroke-width=".7" opacity=".29"/>
        <path d="M404 680.3 L718 680.3 M763 680.4 L1190 680.3" stroke="#131925" stroke-width="1" opacity=".28"/>
        <path d="M430 678.5 L635 678.6 M889 678.6 L1136 678.5" stroke="#a0a5b4" stroke-width=".6" opacity=".27"/>
      </g>'''
    underlay = '''
      <g id="shell-back-edge">
        <path d="M348 758.5 Q369 760.8 401 760.8 L1201 760.5 Q1242 760.4 1264 756.8 L1263 761.5 Q1240 765.8 1201 766 L403 766.4 Q371 766.2 348 762.5Z" fill="url(#back)" opacity=".92"/>
        <path d="M405 764.3 L671 764.5 M706 764.5 L1005 764.1 M1043 764.1 L1196 763.9" fill="none" stroke="#9c7e6e" stroke-width=".75" opacity=".49"/>
        <path d="M456 765.6 L747 765.6 M806 765.4 L1159 765.2" fill="none" stroke="#151c2a" stroke-width=".8" opacity=".55"/>
      </g>'''
    bodies = [
        ("front-camera-and-earpiece", "New front camera and vertical portrait earpiece", receiver),
        ("shell-controls", "New restrained outer-shell volume and power controls", controls),
        ("glass-rim", "New fine glass and painted-rim separation accents", rim),
    ]
    layers = []
    records = []
    for name, label, body in bodies:
        image = render(body, defs)
        image.save(OUT / "parts" / f"{name}.png")
        layers.append({"name": label, "image": image})
        records.append({"path": f"parts/{name}.png", "bounds_xyxy_half_open": image.getbbox(), "role": label, "new_or_original": "new hardware overlay only"})
    back = render(underlay, defs)
    back.save(OUT / "shell-back-edge.png")
    (OUT / "device-hardware.svg").write_text(svg_document(underlay + ''.join(body for _, _, body in reversed(bodies)), defs))
    combined = Image.new("RGBA", SIZE)
    for layer in reversed(layers):
        combined.alpha_composite(layer["image"])
    combined.save(OUT / "device-overlays.png")
    rest = back.copy()
    rest.alpha_composite(registered)
    rest.alpha_composite(combined)
    rest.save(OUT / "phone-rest.png")
    save_ora(OUT / "phone-rest.ora", SIZE, layers + [
        {"name": "APPROVED PAINTING — only protected glass aperture registered; hands/casing/Home intact (not a rig)", "image": registered},
        {"name": "New optional shell back-edge underlay", "image": back},
        {"name": "REFERENCE ONLY — exact immutable approved original painting, including aperture alpha debris", "image": original, "visible": False},
    ])
    # At native size, compare exactly the same unchanged hands and painting.
    font = ImageFont.load_default(size=24)
    study = Image.new("RGB", (SIZE[0] * 2, (SIZE[1] + 58) * 2))
    draw = ImageDraw.Draw(study)
    for row, (background, ink, title) in enumerate([("#ded9d2", "#383442", "LIGHT"), ("#202633", "#e0d5c6", "DARK")]):
        y = row * (SIZE[1] + 58)
        draw.rectangle((0, y, study.width, y + 58), fill=background)
        for col, (painting, caption) in enumerate([(registered, "APPROVED ORIGINAL / APERTURE REGISTERED"), (rest, "ORIGINAL + DEVICE HARDWARE ONLY")]):
            study.paste(backed(painting, background), (col * SIZE[0], y + 58))
            draw.text((col * SIZE[0] + 28, y + 16), f"{title} / {caption} / NATIVE 1:1", font=font, fill=ink)
    study.save(OUT / "before-after-device-study.png")
    crops = {
        "left-camera-earpiece": (225, 315, 310, 505),
        "top-controls": (550, 139, 1210, 182),
        "physical-home-original": (1335, 408, 1450, 543),
        "lower-shell-thickness": (340, 738, 1275, 778),
        "upper-glass-separation": (292, 225, 671, 267),
    }
    for name, bounds in crops.items():
        for background_name, background in [("light", "#ded9d2"), ("dark", "#202633")]:
            before = backed(registered, background).crop(bounds)
            after = backed(rest, background).crop(bounds)
            before.save(OUT / "closeups" / f"{name}-before-{background_name}-native.png")
            after.save(OUT / "closeups" / f"{name}-after-{background_name}-native.png")
            # A companion enlarged comparison is explicitly labelled; native crops above are unscaled.
            scale = 3 if before.width < 400 else 2
            width = max(520, before.width * scale * 2)
            board = Image.new("RGB", (width, before.height * scale + 45), background)
            bd = ImageDraw.Draw(board)
            bd.text((10, 10), f"ORIGINAL | HARDWARE DETAIL / {scale}x", font=ImageFont.load_default(size=19), fill="#948b83")
            board.paste(before.resize((before.width * scale, before.height * scale), Image.Resampling.NEAREST), (0, 45))
            board.paste(after.resize((after.width * scale, after.height * scale), Image.Resampling.NEAREST), (before.width * scale, 45))
            board.save(OUT / "closeups" / f"{name}-comparison-{background_name}.png")
    manifest = {
        "canvas": list(SIZE), "registration": {"origin_xy": [0, 0], "scale": 1, "rotation_degrees": 0, "coordinates": "native approved-painting pixels; all RGBA layers full canvas"},
        "source": {"path_relative_to_device": "../source/approved-phone.png", "sha256": hashlib.sha256(SOURCE.read_bytes()).hexdigest(), "status": "immutable approved painting; not cleaned, redrawn, reconstructed, or decomposed"},
        "registered_base": {"filename": "registered-base.png", "only_change": "Clear RGBA to zero inside protected aperture [311,250,1324,560]; every source pixel outside that rectangle stays exact. Raw source stays unchanged.", "reason": "Raw source contains near-transparent alpha debris in the clear gameplay aperture."},
        "overlay_order_top_to_bottom": [entry["path"] for entry in records],
        "underlay_filename": "shell-back-edge.png", "underlay_bounds_xyxy_half_open": back.getbbox(),
        "composition_bottom_to_top": ["shell-back-edge.png", "registered-base.png", "device-overlays.png"],
        "parts": records,
        "protected_aperture_xyxy_half_open": list(APERTURE),
        "native_glass_xyxy_half_open": [309, 248, 1325, 675],
        "scopes": {"new": ["small front lens", "vertical landscape-oriented portrait receiver with restrained mesh", "volume and power cap relief on upper outer shell", "fine broken rim accents outside aperture", "optional narrow lower shell back edge"], "retained_original_exact": ["both complete painted hands and thumbs", "cuffs", "asymmetric original painted bronze/chamfered casing", "physical Home ring and inset", "original surface paint and texture", "source transparency outside explicitly registered protected aperture; raw source exact in hidden reference"], "excluded": ["screen content", "new hand art", "hand recoloring or smoothing", "game buttons", "logos", "LEDs", "glare", "runtime or Unity assets"]},
        "source_files": {"new_hardware": "device-hardware.svg", "layered_resting_source": "phone-rest.ora", "generator": "../../../../docs/visual-polish-v2/tools/detail_original_phone.py"},
        "svg_groups_bottom_to_top": ["shell-back-edge", "fine-glass-separation", "outer-shell-controls", "front-camera-and-receiver"],
        "ora_truth": "One visible approved-painting layer with only protected aperture registration, three separately editable new hardware raster layers, one new shell underlay, and an exact immutable approved-original hidden reference layer. Not a reconstructed hand/phone rig.",
        "preview_truth": "Art-only transparent rest and light/dark native 1:1 before/after studies; no screen content and no runtime changes. Enlarged closeup comparisons explicitly state scale; *-native.png crops are unscaled.",
        "native_closeup_bounds_xyxy_half_open": crops,
    }
    (OUT / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"Produced {OUT.relative_to(ROOT)}: original painting retained as one source layer; small new hardware layers only.")


if __name__ == "__main__":
    main()
