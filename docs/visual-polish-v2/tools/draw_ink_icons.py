#!/usr/bin/env python3
"""Author the original editable ink icons and render their size-specific proofs.

All icon contours below are original hand-drafted SVG paths, not font glyphs,
emoji, stock icons, or raster tracings. PNGs are rendered from those paths.
"""
from pathlib import Path
import json
import cairosvg
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "artwork/visual-polish-v2/assets/ui/icons"
PROOF = ROOT / "docs/visual-polish-v2/verification/icons-contact.png"
PALETTE = {
    "ink": "#191E30",
    "paper": "#F2E4C9",
    "copper": "#BF875B",
    "copper_light": "#DEB583",
    "slate": "#69768F",
    "deep_indigo": "#33354F",
}


def path(d, fill="paper", stroke="ink", width=4.5, extra=""):
    f = PALETTE.get(fill, fill)
    s = PALETTE.get(stroke, stroke)
    return f'<path d="{d}" fill="{f}" stroke="{s}" stroke-width="{width}" {extra}/>'


def line(d, color="ink", width=2.3, opacity=1):
    return path(d, "none", color, width, f'opacity="{opacity}"')


def hatch(d):
    return line(d, "ink", 1.4, .5)


# The silhouettes are intentionally a little asymmetric. Interior marks are
# subordinate to the boundary and omitted where they would close at 48 pixels.
ICONS = {}
ICONS["play"] = [
    path("M31 15 L40 18 L104 56 Q114 63 104 70 L38 112 L28 108 L30 59 Z"),
    path("M31 16 L45 28 L39 100 L29 108 L30 58 Z", "copper"),
    line("M47 33 L88 59 M46 94 L89 68", "copper", 2.7),
    hatch("M32 81 L38 75 M32 91 L38 85 M56 34 L61 38 M65 40 L70 44"),
]
ICONS["pause"] = [
    path("M24 17 L43 15 L48 22 L45 109 L23 112 L19 105 L22 62 Z"),
    path("M78 18 L100 16 L105 24 L102 111 L79 109 L75 102 L77 61 Z"),
    path("M24 18 L43 16 L39 27 L23 30 Z", "copper", "ink", 2.3),
    path("M79 19 L100 17 L98 29 L78 31 Z", "copper", "ink", 2.3),
    line("M29 37 L28 89 M85 38 L84 88", "copper", 2),
    hatch("M31 99 L39 93 M31 105 L39 99 M85 99 L96 92 M86 105 L96 98"),
]
ICONS["retry"] = [
    path("M102 36 L106 20 L119 60 L82 65 L92 53 C84 38 67 32 51 39 C32 47 26 67 37 84 C48 101 73 103 88 87 L99 99 C77 122 42 117 24 95 C6 72 15 40 40 26 C61 14 88 18 102 36 Z"),
    path("M103 38 L106 21 L119 60 L96 58 L104 51 Z", "copper", "ink", 2.3),
    line("M28 64 C29 49 39 39 51 35 M40 101 C52 108 66 109 79 103", "copper", 2.7),
    hatch("M20 66 L27 62 M20 75 L27 70 M24 84 L30 78 M86 94 L91 98"),
]
ICONS["home"] = [
    path("M29 57 L61 29 L100 58 L98 111 L72 112 L69 82 L51 82 L50 111 L27 109 Z"),
    path("M12 60 L29 42 L29 21 L43 20 L44 31 L61 15 L117 60 L106 69 L62 35 L24 70 Z", "copper"),
    path("M51 83 L69 82 L72 112 L50 111 Z", "deep_indigo", "ink", 2.5),
    path("M79 66 L89 67 L88 80 L78 79 Z", "slate", "ink", 2.3),
    line("M83 67 L83 79 M78 73 L89 73 M35 77 L34 98 M57 90 L57 101", "ink", 1.8),
    hatch("M34 54 L42 49 M39 58 L47 53 M89 100 L95 95 M89 106 L95 101"),
]
ARROW = [
    path("M56 18 L68 24 L66 45 L113 44 L115 72 L67 75 L68 99 L58 109 L10 65 Z"),
    path("M68 46 L111 45 L113 54 L65 56 Z", "copper", "ink", 2),
    line("M24 65 L55 36 M25 67 L54 95", "copper", 2.4),
    hatch("M79 64 L85 58 M87 65 L94 58 M95 65 L102 58 M51 84 L56 79"),
]
ICONS["back"] = ARROW
ICONS["next"] = ['<g transform="translate(128 0) scale(-1 1)">', *ARROW, '</g>']
ICONS["settings"] = [
    path("M53 10 L74 11 L77 25 L88 30 L101 23 L114 40 L104 51 L106 62 L120 69 L113 89 L98 88 L89 97 L88 113 L68 119 L60 105 L48 103 L36 113 L20 99 L27 85 L23 74 L9 68 L14 47 L30 46 L36 35 L32 20 L49 12 Z"),
    path("M56 39 C70 31 90 41 92 57 C98 78 80 94 62 92 C43 91 33 73 38 58 C40 48 46 42 56 39 Z", "copper", "ink", 3),
    path("M57 51 C68 45 81 53 80 65 C80 76 70 81 60 77 C48 73 46 58 57 51 Z", "deep_indigo", "ink", 2.8),
    line("M51 26 L58 25 M92 41 L97 46 M99 78 L105 80 M75 99 L77 105 M35 86 L31 91", "copper", 2.4),
    hatch("M19 58 L28 54 M20 64 L28 60 M43 27 L47 21 M86 103 L88 109"),
]
ICONS["help"] = [
    path("M22 22 C42 11 76 9 100 25 C118 38 121 65 105 82 C91 99 66 100 48 97 L23 114 L26 91 C7 81 5 58 13 39 Z"),
    path("M83 18 L102 27 L107 41 L92 33 Z", "copper", "ink", 2.1),
    path("M43 43 C44 26 65 23 79 31 C95 42 84 56 72 62 L66 68 L64 76 L51 75 C49 62 55 55 67 49 C76 44 74 37 67 36 C60 34 55 39 54 45 Z", "deep_indigo", "ink", 2.1),
    path("M53 84 L65 83 L68 91 L62 98 L52 94 Z", "copper", "ink", 2),
    hatch("M16 57 L22 53 M16 65 L22 61 M90 78 L99 70 M91 85 L103 75"),
]
ICONS["records"] = [
    path("M26 16 L100 12 L108 20 L105 107 L33 116 L21 109 L18 32 Z", "deep_indigo"),
    path("M30 22 L94 18 L100 24 L97 101 L33 108 L27 103 Z", "paper", "ink", 3),
    path("M22 28 L35 23 L34 108 L26 112 L21 106 Z", "copper", "ink", 2.5),
    path("M75 19 L88 19 L86 50 L79 44 L72 51 Z", "copper", "ink", 2),
    line("M46 56 L82 53 M45 67 L87 63 M45 79 L80 76 M44 90 L71 87", "ink", 2.6),
    line("M37 111 L99 105 M39 115 L100 110", "copper_light", 1.8),
    hatch("M27 37 L32 33 M27 45 L32 41 M27 97 L31 93"),
]
ICONS["trophy"] = [
    path("M30 31 C7 17 4 60 27 69 L43 73 L42 60 C20 62 16 38 30 43 Z", "copper", "ink", 3.7),
    path("M98 31 C121 19 124 58 104 68 L87 73 L86 61 C107 60 112 37 98 42 Z", "copper", "ink", 3.7),
    path("M30 20 L99 19 L95 49 C93 68 82 78 69 81 L70 97 L89 104 L89 113 L38 114 L36 104 L56 97 L56 82 C42 78 31 65 30 47 Z"),
    path("M30 21 L99 20 L97 33 L31 34 Z", "copper", "ink", 2.2),
    line("M40 41 C42 60 47 68 57 71 M68 86 L68 96 M44 107 L81 106", "copper", 2.7),
    hatch("M80 57 L88 51 M79 64 L87 58 M76 70 L84 64 M48 107 L54 102"),
]
ICONS["lock"] = [
    path("M28 57 L28 39 C29 4 94 5 99 36 L100 57 L84 57 L83 38 C80 21 48 22 45 39 L45 58 Z"),
    path("M22 53 L102 51 L109 59 L105 110 L22 113 L17 104 L18 62 Z", "copper"),
    path("M27 62 L96 61 L94 102 L27 103 Z", "paper", "ink", 2.5),
    path("M57 73 C66 68 75 76 70 84 L67 88 L69 96 L56 97 L58 87 C50 84 50 77 57 73 Z", "deep_indigo", "ink", 2.1),
    line("M35 48 L35 38 C36 26 44 20 53 18", "copper", 2.3),
    hatch("M84 88 L92 82 M84 95 L92 89 M23 68 L26 65"),
]
ICONS["check"] = [
    path("M12 66 L29 51 L49 72 L99 16 L116 29 L51 111 L38 108 Z"),
    path("M49 73 L101 18 L110 24 L50 96 L22 66 L29 59 Z", "copper_light", "none", 0),
    line("M24 68 L43 90 L50 94 L97 37", "copper", 2.5),
    hatch("M35 85 L39 79 M40 91 L44 85 M94 38 L100 42 M99 32 L105 36"),
]
ICONS["close"] = [
    path("M24 14 L65 48 L98 13 L116 32 L81 65 L115 101 L98 116 L64 82 L29 116 L12 99 L46 64 L12 31 Z"),
    path("M24 15 L64 49 L98 14 L105 21 L64 65 L20 27 Z", "copper", "ink", 2),
    line("M23 99 L54 69 M76 78 L97 100", "copper", 2.5),
    hatch("M30 34 L35 29 M36 40 L41 35 M89 103 L94 97 M95 109 L101 103"),
]
ICONS["music"] = [
    path("M42 29 L103 16 L107 26 L104 90 C100 111 72 115 66 99 C61 85 77 75 91 79 L92 45 L55 54 L53 100 C50 118 18 122 15 104 C12 90 29 82 41 87 Z"),
    path("M43 30 L102 17 L102 31 L43 44 Z", "copper", "ink", 2.3),
    line("M24 100 C29 95 36 94 43 96 M76 94 C80 89 87 87 95 89", "copper", 2.5),
    hatch("M48 32 L54 39 M60 30 L66 37 M73 27 L79 34 M87 23 L92 30"),
]
SPEAKER = [
    path("M15 48 L37 47 L66 23 L72 28 L70 103 L64 107 L36 82 L16 82 L11 75 L12 55 Z"),
    path("M15 49 L35 49 L35 82 L16 81 L12 75 L13 55 Z", "copper", "ink", 2.5),
    line("M43 51 L60 36 M44 79 L60 94", "copper", 2.2),
    hatch("M18 59 L27 54 M18 66 L27 61 M18 73 L27 68"),
]
ICONS["sound"] = [
    *SPEAKER,
    path("M84 39 C100 51 100 78 83 92 L78 84 C90 75 92 58 79 47 Z", "paper", "ink", 2.6),
    path("M101 22 C127 45 127 86 100 109 L94 101 C115 81 117 48 95 30 Z", "copper", "ink", 2.6),
]
ICONS["muted"] = [
    *SPEAKER,
    path("M85 41 L98 55 L110 42 L119 52 L106 65 L119 80 L109 89 L97 75 L84 88 L76 77 L88 64 L76 51 Z", "copper", "ink", 3.4),
    line("M85 51 L109 78", "paper", 2.5),
]
ICONS["eye-open"] = [
    path("M8 66 C27 38 43 28 64 29 C87 29 105 43 121 64 C105 88 85 99 63 98 C40 97 22 86 8 66 Z"),
    path("M52 39 C76 29 94 52 87 74 C82 94 56 99 44 79 C34 63 38 46 52 39 Z", "copper", "ink", 3),
    path("M57 49 C69 42 79 53 77 66 C77 80 63 88 54 78 C46 70 48 56 57 49 Z", "deep_indigo", "ink", 2.2),
    path("M56 51 L64 50 L66 59 L59 64 L53 58 Z", "paper", "none", 0),
    line("M13 60 C29 39 42 30 57 29 M94 86 L103 92 M104 76 L115 81 M21 77 L16 85", "ink", 3),
    hatch("M24 61 L30 56 M27 67 L34 61 M98 61 L105 66"),
]
ICONS["eye-closed"] = [
    path("M10 58 C27 41 45 34 65 35 C87 36 105 45 119 62 C102 80 85 88 65 88 C43 88 25 78 10 58 Z"),
    path("M12 59 C42 76 85 78 116 61 C101 85 80 96 58 90 C38 88 22 76 12 59 Z", "copper", "ink", 2.3),
    line("M13 60 C43 79 85 80 116 62 M26 76 L19 87 M42 84 L38 99 M62 88 L61 105 M82 85 L87 100 M101 77 L110 88", "ink", 4),
    hatch("M31 52 L38 47 M40 49 L47 44 M90 51 L97 56"),
]
PHONE = [
    path("M22 16 L65 13 L73 21 L77 107 L69 116 L27 118 L18 110 L15 27 Z", "copper"),
    path("M26 30 L62 27 L67 96 L28 99 Z", "deep_indigo", "ink", 3),
    line("M31 36 L52 34 M31 42 L42 41", "slate", 2),
    path("M41 105 L51 104 L54 108 L50 113 L42 113 L39 109 Z", "paper", "ink", 1.8),
    line("M33 22 L52 20", "ink", 2.2),
    hatch("M21 65 L25 61 M21 74 L25 70 M65 102 L70 99"),
]
UP = [
    path("M95 15 L119 45 L109 52 L104 45 L106 99 L89 101 L88 46 L80 54 L70 45 Z"),
    path("M95 18 L117 45 L111 48 L95 32 L79 49 L73 45 Z", "copper", "ink", 2),
    hatch("M94 78 L101 73 M94 86 L101 81 M94 94 L101 89"),
]
ICONS["phone-up"] = [*PHONE, *UP]
ICONS["phone-down"] = [*PHONE, '<g transform="translate(0 119) scale(1 -1)">', *UP, '</g>']
ICONS["flashlight"] = [
    path("M54 55 L97 17 L109 20 L117 33 L113 44 L72 84 Z", "copper"),
    path("M66 44 L79 58 L65 76 L51 62 Z", "deep_indigo", "ink", 2.5),
    path("M27 57 L47 50 L74 77 L67 98 L54 106 L19 73 Z", "copper"),
    path("M22 59 C30 54 47 62 57 74 C68 86 71 99 63 105 C55 113 37 103 26 90 C15 77 13 64 22 59 Z"),
    path("M25 68 C30 64 40 70 48 79 C57 89 60 98 56 100 C51 103 39 96 31 87 C23 78 21 71 25 68 Z", "copper_light", "ink", 2.5),
    line("M84 39 L91 47 M91 32 L98 40 M98 26 L105 34 M32 104 L24 115 M16 94 L7 100 M12 80 L4 82", "ink", 2.7),
    hatch("M75 57 L82 61 M81 51 L88 55 M39 67 L47 63"),
]
ICONS["moon"] = [
    path("M76 12 C47 17 37 49 49 72 C60 92 81 98 103 90 C94 109 68 121 45 111 C18 101 7 74 16 49 C25 22 49 9 76 12 Z"),
    path("M76 13 C49 21 39 48 50 71 C61 93 82 98 102 91 L91 103 C66 108 42 92 35 70 C28 45 43 23 59 14 Z", "copper", "ink", 2.2),
    path("M98 20 L103 32 L116 36 L104 42 L101 55 L94 43 L82 40 L94 33 Z", "paper", "ink", 2.4),
    path("M109 65 L113 70 L120 71 L115 76 L114 82 L109 78 L103 77 L107 71 Z", "copper", "ink", 2),
    hatch("M21 63 L27 58 M20 72 L27 67 M24 83 L30 77 M40 101 L46 95 M48 105 L54 99"),
]
ICONS["sun"] = [
    path("M58 6 L70 7 L69 24 L59 24 Z M95 16 L105 25 L93 38 L85 31 Z M108 55 L123 56 L122 68 L107 67 Z M97 88 L109 101 L100 110 L87 97 Z M59 106 L71 106 L70 122 L58 121 Z M19 93 L28 85 L40 95 L27 108 Z M5 55 L23 55 L23 67 L6 69 Z M20 17 L30 12 L41 29 L31 37 Z", "copper", "ink", 3.1),
    path("M49 32 C67 24 88 31 97 48 C107 67 97 89 79 98 C60 107 36 98 28 78 C20 59 31 39 49 32 Z"),
    path("M54 40 C70 33 87 45 89 60 C91 77 78 89 63 90 C46 89 35 73 39 57 C41 48 46 43 54 40 Z", "copper_light", "ink", 2),
    line("M43 62 C43 52 50 44 59 43 M78 82 L84 75", "copper", 2.7),
    hatch("M28 66 L35 61 M30 74 L37 69 M35 84 L41 78 M82 39 L86 35"),
]
ICONS["offline"] = [
    path("M8 42 C39 13 86 13 120 41 L109 54 C82 32 45 30 19 54 Z"),
    path("M28 64 C49 44 81 45 103 63 L92 76 C78 64 54 63 39 77 Z"),
    path("M48 87 C57 78 72 78 81 87 L66 107 Z"),
    path("M18 11 L28 10 L114 109 L105 119 Z", "copper", "ink", 3.7),
    line("M24 18 L104 110", "copper_light", 2.2),
    hatch("M79 27 L85 22 M86 30 L92 25 M85 62 L90 58 M50 91 L55 87"),
]

DESCRIPTIONS = {
    "play": "Folded triangular paper play pointer",
    "pause": "Paired uneven cut-paper pause strips",
    "retry": "Clockwise returning paper arrow with copper head",
    "home": "Crooked toy-bedroom house with chimney and inset doorway",
    "back": "Left cut-paper return arrow with copper fold",
    "next": "Matching right cut-paper advance arrow",
    "settings": "Asymmetric notched gear with copper inset hub",
    "help": "Ragged ivory speech slip with hand-drafted question curl",
    "records": "Bound journal with ruled leaves, stitched spine and bookmark",
    "trophy": "Two-handled cup with copper rim, stem and uneven foot",
    "lock": "Old copper padlock with ivory shackle and cut keyhole",
    "check": "Long hand-cut ivory tick with copper inner facet",
    "close": "Two crossed paper strips, not a text multiplication glyph",
    "music": "Connected hand-drawn musical note pair with copper beam",
    "sound": "Paper speaker with separate near and far sound ribbons",
    "muted": "Matching speaker with copper crossed mute mark",
    "eye-open": "Open ivory eye with copper iris and ink pupil",
    "eye-closed": "Closed paper eyelid with a curved seam and five lashes",
    "phone-up": "Copper-edged portrait phone and separate upward paper arrow",
    "phone-down": "Matching phone with separate downward paper arrow",
    "flashlight": "Diagonal copper flashlight, ribbed grip and ivory lamp aperture",
    "moon": "Asymmetric paper crescent with copper inner rim and two cut stars",
    "sun": "Warm irregular disc with eight detached copper rays",
    "offline": "Three hand-drawn connection bands crossed by a copper slash",
}


def svg(name, paths):
    return f'''<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 128 128">
  <title>{DESCRIPTIONS[name]}</title>
  <desc>Original Way Over Bedtime vector icon. Editable paths; no fonts, raster images, or panel background.</desc>
  <g id="{name}-ink-art" stroke-linecap="round" stroke-linejoin="round">
    {chr(10).join(paths)}
  </g>
</svg>
'''


def make_contact():
    cols, cell_w, cell_h, head = 6, 240, 273, 90
    sheet = Image.new("RGB", (cols * cell_w, 4 * cell_h + head + 20), PALETTE["ink"])
    draw = ImageDraw.Draw(sheet)
    font_path = ROOT / "WayOverBedtime/Assets/UI/Fonts/Schoolbell-Regular.ttf"
    title_font = ImageFont.truetype(str(font_path), 34)
    label_font = ImageFont.truetype(str(font_path), 23)
    small_font = ImageFont.truetype(str(font_path), 16)
    draw.text((24, 13), "INK ICONS — original editable vector artwork", font=title_font, fill=PALETTE["paper"])
    draw.text((26, 56), "128px artwork proofs   /   48px light + dark silhouette proofs   /   transparent PNG corners", font=small_font, fill=PALETTE["copper_light"])
    for index, name in enumerate(ICONS):
        x, y = (index % cols) * cell_w, head + (index // cols) * cell_h
        draw.rounded_rectangle((x + 8, y + 5, x + cell_w - 8, y + cell_h - 6), radius=10, fill="#292D43", outline="#4C5067", width=1)
        draw.text((x + 18, y + 12), name, font=label_font, fill=PALETTE["paper"])
        # Checkerboard is documentation only; no backing is in the SVG or PNG.
        for yy in range(128):
            for xx in range(128):
                if (xx // 12 + yy // 12) % 2 == 0:
                    sheet.putpixel((x + 56 + xx, y + 47 + yy), (53, 58, 80))
        icon = Image.open(OUT / "128" / f"{name}.png").convert("RGBA")
        sheet.paste(icon, (x + 56, y + 47), icon)
        proof = cairosvg.svg2png(url=str(OUT / "svg" / f"{name}.svg"), output_width=48, output_height=48)
        import io
        small = Image.open(io.BytesIO(proof)).convert("RGBA")
        for px, background in ((x + 43, PALETTE["paper"]), (x + 145, PALETTE["ink"])):
            draw.rounded_rectangle((px - 6, y + 189, px + 54, y + 249), radius=5, fill=background)
            sheet.paste(small, (px, y + 195), small)
        draw.text((x + 43, y + 250), "48 light", font=small_font, fill=PALETTE["copper_light"])
        draw.text((x + 144, y + 250), "48 dark", font=small_font, fill=PALETTE["copper_light"])
    PROOF.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(PROOF)


def main():
    for folder in ("svg", "128", "256"):
        (OUT / folder).mkdir(parents=True, exist_ok=True)
    items = []
    for name, paths in ICONS.items():
        source = OUT / "svg" / f"{name}.svg"
        source.write_text(svg(name, paths), encoding="utf-8")
        for size in (128, 256):
            cairosvg.svg2png(url=str(source), write_to=str(OUT / str(size) / f"{name}.png"), output_width=size, output_height=size)
        items.append({"id": name, "description": DESCRIPTIONS[name], "svg": f"svg/{name}.svg", "png128": f"128/{name}.png", "png256": f"256/{name}.png", "viewBox": [0, 0, 128, 128]})
    (OUT / "palette.json").write_text(json.dumps({"colors": PALETTE, "outline_width": 4.5, "interior_width": "2.0–3.0", "hatch_width": 1.4, "units": "128-unit SVG viewBox", "background": "transparent"}, indent=2) + "\n")
    (OUT / "manifest.json").write_text(json.dumps({
        "collection": "Way Over Bedtime / original ink icon family",
        "count": len(items),
        "authorship": "Original manually drafted SVG path artwork; no stock, emoji, font glyphs or raster tracing.",
        "style_reference": "../../../sources/masters/ui.png",
        "style_difference": "Deliberately flatter, cleaner vector silhouettes than the painted UI master. Copper facets and sparse hand-drafted hatching echo its material; no simulated painted grain or glossy bevels.",
        "sizes": [128, 256],
        "rendering": "Each PNG size rendered independently from SVG with CairoSVG, never enlarged from a raster source.",
        "text": "No visible text in icons; contact-sheet labels are separate proof annotations.",
        "palette": "palette.json",
        "source_generator": "../../../../../docs/visual-polish-v2/tools/draw_ink_icons.py",
        "items": items,
    }, indent=2) + "\n")
    make_contact()
    print(f"Authored {len(items)} SVGs, {len(items) * 2} PNG derivatives, palette, manifest and {PROOF.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
