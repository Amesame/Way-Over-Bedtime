#!/usr/bin/env python3
"""Author original cubic-path child hands and a clear, layered phone illustration.

Art production only. Does not modify production assets or Unity files.
"""
from base64 import b64encode
from io import BytesIO
import json
from pathlib import Path

import cairosvg
import numpy as np
from PIL import Image, ImageDraw

from openraster_source import save_ora

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "artwork/visual-polish-v2/archive/vector-phone"
SIZE = (1672, 941)
INK = "#282936"
SKIN_INK = "#66545b"


def path(d, fill="none", stroke="none", width=1, extra=""):
    return (f'<path d="{d}" fill="{fill}" stroke="{stroke}" '
            f'stroke-width="{width}" stroke-linecap="round" stroke-linejoin="round" {extra}/>')


def line(d, color=SKIN_INK, width=2.4, opacity=.6):
    return path(d, "none", color, width, f'opacity="{opacity}"')


def texture_data():
    """Quiet, authored pigment field: low-amplitude broad fibers, not hand hatching."""
    rng = np.random.default_rng(1843)
    broad = Image.fromarray(rng.integers(65, 192, (48, 56), dtype=np.uint8)).resize((448, 384), Image.Resampling.BICUBIC)
    fine = Image.fromarray(rng.integers(75, 182, (192, 112), dtype=np.uint8)).resize((448, 384), Image.Resampling.BILINEAR)
    value = .72 * np.asarray(broad).astype(float) + .28 * np.asarray(fine).astype(float)
    rgba = np.empty((384, 448, 4), dtype=np.uint8)
    rgba[:, :, :3] = np.where((value > 128)[:, :, None], 243, 34)
    rgba[:, :, 3] = np.minimum(np.abs(value - 128) * .31, 14).astype(np.uint8)
    stream = BytesIO()
    Image.fromarray(rgba).save(stream, "PNG")
    return b64encode(stream.getvalue()).decode()


LEFT_PALM = "M -12 842 C 5 799 26 754 39 705 C 52 658 56 611 78 574 C 96 544 118 527 144 510 C 163 497 179 483 197 481 C 213 478 228 487 226 502 C 225 516 218 529 217 543 C 216 558 216 573 219 586 C 227 604 223 625 218 641 C 212 657 212 671 208 687 C 209 710 201 730 189 749 C 171 778 149 800 139 832 C 132 855 125 875 111 889 C 65 895 20 875 -12 842 Z"
RIGHT_PALM = "M 1685 844 C 1657 808 1644 765 1630 724 C 1617 686 1617 643 1603 609 C 1587 569 1565 548 1537 528 C 1512 511 1494 494 1474 489 C 1458 486 1445 493 1446 507 C 1448 522 1459 535 1461 547 C 1462 562 1460 577 1455 589 C 1444 607 1453 623 1461 639 C 1468 654 1466 665 1464 680 C 1461 709 1472 737 1489 762 C 1509 791 1536 813 1545 846 L 1560 884 C 1602 895 1655 874 1685 844 Z"
LEFT_THUMB = "M 83 740 C 110 690 158 660 204 645 C 236 633 261 611 286 594 C 300 584 315 579 329 586 C 345 593 353 608 351 623 C 349 643 334 656 316 666 C 290 681 265 703 243 729 C 222 756 201 785 173 800 C 146 814 115 808 99 789 C 88 775 79 755 83 740 Z"
RIGHT_THUMB = "M 1580 747 C 1558 704 1514 672 1476 655 C 1444 642 1413 623 1383 609 C 1355 596 1339 590 1324 590 C 1307 588 1295 597 1292 609 C 1288 627 1298 644 1315 660 C 1334 675 1357 685 1377 699 C 1406 720 1429 745 1451 770 C 1475 796 1503 809 1526 802 C 1552 796 1575 782 1580 759 C 1582 754 1582 750 1580 747 Z"
LEFT_SLEEVE = "M -14 814 C 27 817 65 830 99 850 C 137 872 153 903 163 953 L -14 953 Z"
RIGHT_SLEEVE = "M 1686 814 C 1640 819 1601 834 1570 856 C 1536 880 1519 913 1510 953 L 1686 953 Z"
BEZEL = "M 309 164 H 1352 C 1413 164 1452 204 1452 265 V 656 C 1452 719 1417 758 1352 758 H 309 C 244 758 209 719 209 656 V 265 C 209 202 248 164 309 164 Z M 309 248 V 675 H 1325 V 248 Z"


def make_defs():
    texture = texture_data()
    clips = {"left-palm": LEFT_PALM, "right-palm": RIGHT_PALM,
             "left-thumb": LEFT_THUMB, "right-thumb": RIGHT_THUMB,
             "left-sleeve": LEFT_SLEEVE, "right-sleeve": RIGHT_SLEEVE,
             "bezel": BEZEL}
    clip_attr = 'fill-rule="evenodd" clip-rule="evenodd"'
    clipping = "".join(f'<clipPath id="clip-{name}">{path(d, "white", extra=clip_attr)}</clipPath>' for name, d in clips.items())
    return f'''<defs>
      <linearGradient id="skin-left" gradientUnits="userSpaceOnUse" x1="25" y1="510" x2="290" y2="830"><stop stop-color="#a57769"/><stop offset=".42" stop-color="#c49980"/><stop offset=".76" stop-color="#b58b77"/><stop offset="1" stop-color="#96746d"/></linearGradient>
      <linearGradient id="skin-right" gradientUnits="userSpaceOnUse" x1="1410" y1="540" x2="1665" y2="850"><stop stop-color="#b58c78"/><stop offset=".35" stop-color="#c49b81"/><stop offset=".74" stop-color="#af8373"/><stop offset="1" stop-color="#94726c"/></linearGradient>
      <linearGradient id="nail" x1="0" y1="0" x2=".6" y2="1"><stop stop-color="#d8b49e"/><stop offset=".68" stop-color="#bf9485"/><stop offset="1" stop-color="#ad827c"/></linearGradient>
      <linearGradient id="shell" x1=".08" y1="0" x2=".88" y2="1"><stop stop-color="#45495f"/><stop offset=".38" stop-color="#34394f"/><stop offset=".72" stop-color="#30354b"/><stop offset="1" stop-color="#434256"/></linearGradient>
      <linearGradient id="copper" x1=".15" y1="0" x2=".75" y2="1"><stop stop-color="#cfaa87"/><stop offset=".22" stop-color="#a57a67"/><stop offset=".65" stop-color="#775c58"/><stop offset="1" stop-color="#b48770"/></linearGradient>
      <linearGradient id="cloth" x1="0" y1="0" x2="1" y2=".8"><stop stop-color="#41415a"/><stop offset=".45" stop-color="#30364e"/><stop offset=".8" stop-color="#282f47"/><stop offset="1" stop-color="#42425b"/></linearGradient>
      <pattern id="pigment" patternUnits="userSpaceOnUse" width="448" height="384"><image width="448" height="384" href="data:image/png;base64,{texture}"/></pattern>
      {clipping}
    </defs>'''


def grain(clip, opacity=1):
    return f'<rect width="1672" height="941" fill="url(#pigment)" opacity="{opacity}" clip-path="url(#clip-{clip})"/>'


def palm_left():
    return "".join([
        path(LEFT_PALM, "url(#skin-left)", INK, 6),
        path("M 17 794 C 44 716 60 697 69 646 C 78 600 96 574 120 553 C 137 538 157 526 176 516 C 152 546 137 574 138 608 C 136 641 155 665 172 683 C 188 701 184 729 166 750 C 137 784 117 811 111 850 C 76 841 44 817 17 794 Z", "#d3aa8c", extra='opacity=".27"'),
        path("M 200 528 C 197 555 196 582 202 605 C 207 626 206 645 196 663 C 178 651 170 631 171 609 C 170 577 181 548 200 528 Z", "#8c6b65", extra='opacity=".17"'),
        path("M 191 696 C 186 732 161 758 141 791 C 127 814 122 837 118 860 L 98 852 C 101 811 114 776 139 748 C 155 729 171 713 191 696 Z", "#8b6c67", extra='opacity=".22"'),
        # Curled index and middle fingertips remain behind the phone edge.
        path("M 145 517 C 164 503 186 489 201 493 C 208 495 212 501 212 507", "none", "#e1b99b", 3.0, 'opacity=".44"'),
        line("M 117 549 C 137 539 155 543 166 554", width=2.1, opacity=.42),
        line("M 106 581 C 125 571 143 576 155 588", width=2.3, opacity=.42),
        line("M 91 617 C 109 607 130 611 141 624", width=2.2, opacity=.4),
        line("M 58 747 C 83 743 101 752 111 767", width=2.3, opacity=.4),
        line("M 24 799 C 48 799 69 807 87 821", width=2.5, opacity=.48),
        grain("left-palm", .85),
    ])


def palm_right():
    return "".join([
        path(RIGHT_PALM, "url(#skin-right)", INK, 6),
        path("M 1661 811 C 1631 759 1617 723 1608 674 C 1603 642 1594 613 1577 589 C 1556 559 1529 544 1504 529 C 1520 555 1528 581 1525 604 C 1520 631 1505 650 1503 676 C 1499 705 1520 734 1540 760 C 1560 785 1567 814 1574 848 C 1600 844 1632 828 1661 811 Z", "#d4ac8f", extra='opacity=".25"'),
        path("M 1472 538 C 1474 562 1474 586 1468 606 C 1463 626 1467 646 1480 665 C 1496 651 1502 630 1498 609 C 1495 581 1486 555 1472 538 Z", "#88676a", extra='opacity=".16"'),
        path("M 1477 702 C 1484 740 1514 772 1537 804 C 1550 825 1552 843 1559 863 L 1574 856 C 1571 816 1555 781 1529 752 C 1513 732 1496 716 1477 702 Z", "#86696a", extra='opacity=".22"'),
        line("M 1460 499 C 1472 493 1488 507 1507 520 C 1518 528 1526 538 1530 548", "#e1b99a", 3, .52),
        line("M 1502 553 C 1516 543 1534 548 1550 563", width=2.3, opacity=.43),
        line("M 1519 586 C 1533 578 1555 586 1565 598", width=2.3, opacity=.41),
        line("M 1534 626 C 1552 620 1570 628 1579 639", width=2.2, opacity=.39),
        line("M 1563 774 C 1580 757 1596 756 1610 761", width=2.3, opacity=.4),
        line("M 1588 826 C 1605 811 1627 803 1648 804", width=2.5, opacity=.48),
        grain("right-palm", .85),
    ])


def bezel():
    return "".join([
        path(BEZEL, "url(#shell)", INK, 7, 'fill-rule="evenodd"'),
        # The border is physical trim; the glass remains an empty rectangle.
        path("M 309 170 H 1351 C 1408 170 1446 206 1446 264 V 656 C 1446 716 1413 752 1351 752 H 309 C 249 752 215 716 215 656 V 265 C 215 206 251 170 309 170 Z", "none", "url(#copper)", 5.2),
        line("M 232 271 C 231 220 264 188 314 188 H 1347 C 1385 188 1413 207 1428 239", "#77738a", 2.2, .35),
        path("M 296 235 H 1337 V 688 H 296 Z M 309 248 V 675 H 1325 V 248 Z", "#212634", extra='fill-rule="evenodd"'),
        line("M 300 241 H 1332 V 683", "#606176", 2.2, .64),
        line("M 302 681 V 243", "#151b29", 3, .8),
        line("M 319 698 C 625 701 997 700 1314 698", "#626178", 1.5, .28),
        # Sparse broad pigment/brush passes are restricted to the casing.
        '<g clip-path="url(#clip-bezel)">',
        path("M 220 363 C 358 282 490 201 588 161 L 663 161 C 492 270 352 351 221 427 Z", "#89869b", extra='opacity=".055"'),
        path("M 943 759 C 1083 663 1252 575 1456 467 V 518 C 1271 617 1120 697 1020 759 Z", "#9090a0", extra='opacity=".05"'),
        line("M 270 212 C 492 203 702 210 916 204", "#aca0a0", 1.2, .10),
        line("M 578 735 C 810 729 1068 735 1302 731", "#aaa0a0", 1.1, .13),
        '</g>',
        grain("bezel", .95),
        # Fine wear stops before the screen, never crosses it.
        line("M 263 190 C 273 184 286 181 299 181", "#d4b89c", 1.6, .6),
        line("M 1377 741 C 1388 738 1399 733 1407 725", "#c8997e", 1.5, .53),
    ])


def thumb_left():
    return "".join([
        # The shared canvas-space pigment field matches the palm at the open join.
        path(LEFT_THUMB, "url(#skin-left)"),
        path("M 99 770 C 119 790 145 796 171 782 C 197 769 217 744 241 721 C 268 693 295 678 319 662 C 335 652 347 638 349 624 C 339 645 310 651 286 662 C 256 676 232 698 207 722 C 173 755 141 774 99 770 Z", "#916c67", extra='opacity=".17"'),
        path("M 102 727 C 127 691 165 671 203 657 C 238 644 268 618 292 602 C 302 596 310 592 318 594 C 296 609 289 628 265 645 C 240 663 214 672 193 687 C 167 707 147 733 124 746 C 112 750 105 740 102 727 Z", "#dfb797", extra='opacity=".24"'),
        # Only the silhouette against the device is inked. The thenar root is open.
        line("M 213 642 C 242 629 265 608 286 594 C 300 584 315 579 329 586 C 345 593 353 608 351 623 C 349 643 334 656 316 666 C 290 681 265 703 243 729", INK, 4.8, 1),
        path("M 296 603 C 303 594 313 590 323 593 C 333 597 341 607 340 617 C 339 625 333 632 325 637 C 316 635 308 630 303 623 C 298 616 296 610 296 603 Z", "url(#nail)", "#896b67", 2),
        line("M 302 603 C 308 597 316 596 323 599 C 329 602 334 607 335 612", "#eed0b1", 1.7, .6),
        line("M 303 623 C 308 630 316 635 325 637", "#9a7670", 1.3, .5),
        # A short muted flexion crease, not a contour through the palm.
        line("M 279 633 C 280 640 284 647 289 651", width=1.7, opacity=.37),
        line("M 159 736 C 170 727 180 718 186 709", width=1.6, opacity=.22),
        grain("left-thumb", .62),
    ])


def thumb_right():
    return "".join([
        path(RIGHT_THUMB, "url(#skin-right)"),
        path("M 1565 775 C 1542 795 1514 797 1489 783 C 1463 768 1442 744 1416 722 C 1386 697 1357 683 1333 668 C 1311 654 1297 637 1293 622 C 1306 644 1335 653 1360 666 C 1392 680 1424 700 1453 725 C 1489 758 1522 775 1565 775 Z", "#926b67", extra='opacity=".17"'),
        path("M 1556 727 C 1533 699 1505 681 1471 666 C 1440 651 1408 634 1381 621 C 1350 606 1336 600 1324 601 C 1343 617 1354 634 1383 648 C 1415 664 1444 675 1467 692 C 1493 710 1517 735 1536 745 C 1548 747 1556 739 1556 727 Z", "#dfb697", extra='opacity=".23"'),
        line("M 1448 644 C 1420 628 1402 618 1383 609 C 1355 596 1339 590 1324 590 C 1307 588 1295 597 1292 609 C 1288 627 1298 644 1315 660 C 1334 675 1357 685 1377 699 C 1406 720 1429 745 1443 760", INK, 4.8, 1),
        path("M 1300 608 C 1305 599 1315 597 1324 600 C 1334 603 1344 610 1350 617 C 1347 627 1341 637 1333 642 C 1322 639 1312 632 1306 625 C 1300 619 1298 613 1300 608 Z", "url(#nail)", "#896b67", 2),
        line("M 1306 609 C 1311 604 1318 604 1324 606 C 1332 609 1339 613 1343 618", "#edcdb0", 1.7, .6),
        line("M 1306 625 C 1313 633 1323 639 1333 642", "#9a7670", 1.3, .5),
        line("M 1370 639 C 1367 646 1368 653 1371 658", width=1.7, opacity=.37),
        line("M 1500 747 C 1489 738 1479 728 1473 720", width=1.6, opacity=.22),
        grain("right-thumb", .62),
    ])


def contact_shadows():
    return "".join([
        # Deliberate nested shadows, no unbounded blur spilling over the glass.
        path("M 212 644 C 241 630 265 609 288 595 C 307 582 329 582 343 597 C 356 611 356 634 342 650 C 322 670 289 686 264 711 L 237 743 C 225 711 217 676 212 644 Z", "#141b2a", extra='opacity=".23"'),
        path("M 220 651 C 250 636 278 612 299 602 C 320 593 337 601 342 617 C 345 633 330 648 309 658 C 279 675 254 697 235 724 Z", "#141a28", extra='opacity=".27"'),
        path("M 1448 648 C 1423 635 1402 622 1382 613 C 1353 599 1336 591 1322 594 C 1302 593 1289 606 1289 621 C 1290 641 1307 657 1328 671 C 1377 701 1415 730 1447 771 Z", "#141b2a", extra='opacity=".23"'),
        path("M 1446 660 C 1418 643 1385 630 1354 613 C 1330 599 1307 604 1300 618 C 1297 633 1312 647 1335 659 C 1374 683 1412 714 1445 750 Z", "#141a28", extra='opacity=".27"'),
        # Pressure at phone's outside edges sits above the rear fingers.
        line("M 213 488 V 633", "#1c2030", 6, .36),
        line("M 1448 495 V 641", "#1c2030", 6, .36),
    ])


def sleeves():
    pieces = [path(LEFT_SLEEVE, "url(#cloth)", INK, 6),
              path(RIGHT_SLEEVE, "url(#cloth)", INK, 6)]
    pieces += [
        # Cuff lips curve across the wrist, rather than a straight cutout band.
        path("M -5 819 C 34 823 70 836 99 854 C 119 866 132 882 140 899 L 151 927 C 136 896 113 874 84 861 C 55 847 24 838 -5 835 Z", "#555166", "#222b41", 2.5),
        path("M 1677 819 C 1638 825 1602 838 1573 860 C 1554 874 1541 891 1532 912 L 1524 938 C 1535 908 1556 884 1586 866 C 1615 848 1646 839 1677 835 Z", "#555166", "#222b41", 2.5),
        line("M 0 829 C 38 835 71 847 99 865 C 118 878 132 897 140 915", "#b58f78", 1.8, .75),
        line("M 1672 829 C 1637 836 1604 849 1576 870 C 1558 884 1544 902 1536 923", "#b58f78", 1.8, .75),
        # Broad cloth folds: low contrast and visibly hand-shaped.
        path("M 34 855 C 38 885 50 914 72 941 L 96 941 C 70 909 56 885 50 862 Z", "#55516b", extra='opacity=".35"'),
        path("M 113 900 C 108 915 111 928 118 944 H 135 C 127 925 122 913 113 900 Z", "#1b263f", extra='opacity=".45"'),
        path("M 1628 854 C 1625 887 1610 919 1589 944 H 1567 C 1592 910 1607 883 1611 862 Z", "#55516b", extra='opacity=".35"'),
        path("M 1544 917 C 1551 921 1557 931 1559 944 H 1540 Z", "#1b263f", extra='opacity=".45"'),
        line("M 10 853 C 15 884 27 915 40 941", "#737087", 1.2, .30),
        line("M 65 878 C 74 904 84 920 98 938", "#79718a", 1.3, .25),
        line("M 1657 852 C 1654 889 1642 921 1632 941", "#737087", 1.2, .3),
        line("M 1600 884 C 1592 908 1582 925 1571 938", "#79718a", 1.3, .25),
        grain("left-sleeve", 1.15), grain("right-sleeve", 1.15),
    ]
    # Short separated cuff stitches are cloth construction, not random texture.
    for d in ("M 14 831 L 24 834", "M 43 840 L 53 844", "M 72 851 L 81 856", "M 98 868 L 106 875", "M 119 890 L 124 899", "M 1657 833 L 1647 836", "M 1628 843 L 1618 847", "M 1598 856 L 1589 862", "M 1572 875 L 1565 883", "M 1553 898 L 1548 907"):
        pieces.append(line(d, "#ceb099", 2.4, .65))
    return "".join(pieces)


def svg_document(defs, groups):
    return ('<svg xmlns="http://www.w3.org/2000/svg" xmlns:inkscape="http://www.inkscape.org/namespaces/inkscape" '
            'width="1672" height="941" viewBox="0 0 1672 941">'
            '<title>WayOverBedtime — child hands holding clear phone, refinement three</title>'
            '<desc>Original cubic-path anatomy; independently drawn left and right grips. Clear glass, no UI. Pigment is embedded procedural texture, no production image is embedded.</desc>'
            + defs + ''.join(f'<g id="{name}" aria-label="{name}">{body}</g>' for name, body in groups) + '</svg>')


def render_part(defs, name, body):
    data = cairosvg.svg2png(bytestring=svg_document(defs, [(name, body)]).encode(), output_width=3344, output_height=1882)
    image = Image.open(BytesIO(data)).convert("RGBA").resize(SIZE, Image.Resampling.LANCZOS)
    # Exact half-open registration windows, including suppression of resampling bleed.
    if name == "bezel":
        image.paste((0, 0, 0, 0), (309, 248, 1325, 675))
    image.paste((0, 0, 0, 0), (311, 250, 1324, 560))
    return image


def on_solid(image, color):
    bg = Image.new("RGBA", image.size, color)
    bg.alpha_composite(image)
    return bg.convert("RGB")


def previews(composite):
    preview = OUT / "previews"
    preview.mkdir(exist_ok=True)
    before = Image.open(ROOT / "artwork/visual-polish-v2/assets/base/Phone.png").convert("RGBA")
    # Art only: no title, annotation, grid, or simulated runtime controls.
    pair = Image.new("RGB", (1280, 721), "#e4dece")
    pair.paste(on_solid(before, "#e4dece").resize((640, 360), Image.Resampling.LANCZOS), (0, 0))
    pair.paste(on_solid(composite, "#e4dece").resize((640, 360), Image.Resampling.LANCZOS), (640, 0))
    pair.paste(on_solid(before, "#22283b").resize((640, 360), Image.Resampling.LANCZOS), (0, 361))
    pair.paste(on_solid(composite, "#22283b").resize((640, 360), Image.Resampling.LANCZOS), (640, 361))
    pair.save(preview / "before-after-1280.png")
    native = Image.new("RGB", (3344, 941))
    native.paste(on_solid(composite, "#e4dece"), (0, 0))
    native.paste(on_solid(composite, "#22283b"), (1672, 0))
    native.save(preview / "native-size-light-dark.png")
    for name, bounds in (("left-anatomy-contact", (20, 466, 393, 886)), ("right-anatomy-contact", (1232, 472, 1652, 886))):
        crop = composite.crop(bounds)
        w, h = crop.size
        board = Image.new("RGB", (w * 2, h))
        board.paste(on_solid(crop, "#e4dece"), (0, 0))
        board.paste(on_solid(crop, "#22283b"), (w, 0))
        board.save(preview / f"{name}-light-dark.png")
    room = Image.open(ROOT / "artwork/visual-polish-v2/assets/base/Room.png").convert("RGBA")
    room.alpha_composite(composite)
    room.save(preview / "room-composite-mockup.png")


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / "parts").mkdir(exist_ok=True)
    (OUT / "layer-svg").mkdir(exist_ok=True)
    defs = make_defs()
    # Painter's order, bottom to top: fingers wrap behind casing, thumbs in front.
    groups = [
        ("left-palm-back-fingers", palm_left()),
        ("right-palm-back-fingers", palm_right()),
        ("bezel", bezel()),
        ("contact-shadows", contact_shadows()),
        ("left-thumb", thumb_left()),
        ("right-thumb", thumb_right()),
        ("sleeves", sleeves()),
    ]
    (OUT / "phone.svg").write_text(svg_document(defs, groups))
    layers_bottom_up = []
    for name, body in groups:
        (OUT / "layer-svg" / f"{name}.svg").write_text(svg_document(defs, [(name, body)]))
        image = render_part(defs, name, body)
        image.save(OUT / "parts" / f"{name}.png")
        layers_bottom_up.append({"name": name, "image": image})
    composite = save_ora(OUT / "phone.ora", SIZE, list(reversed(layers_bottom_up)))
    composite.save(OUT / "phone.png")
    previews(composite)
    manifest = {
        "title": "Child hands / clear phone — original refinement v3",
        "canvas": list(SIZE),
        "glass_aperture_half_open": [309, 248, 1325, 675],
        "protected_clear_region_half_open": [311, 250, 1324, 560],
        "authorship": {
            "new_drawing": "All hand, nail, crease, cuff, casing, rim and contact-shadow geometry is newly authored cubic SVG paths; left/right anatomy is independent, not mirrored.",
            "new_texture": "Deterministic low-amplitude pigment field authored in this script, embedded in each standalone SVG. No production texture or hand pixels reused.",
            "references_only": ["artwork/visual-polish-v2/assets/base/Phone.png", "artwork/visual-polish-v2/sources/masters/room.png"],
            "preview_only_reuse": "Original production Phone.png appears only at left in before/after. Original production Room.png is background only in room-composite-mockup.png.",
        },
        "layers_top_to_bottom": [f"parts/{item['name']}.png" for item in reversed(layers_bottom_up)],
        "reconstruction": "All seven parts are full-canvas RGBA PNGs at (0,0), normal source-over, opacity 1. Composite and ORA mergedimage use the same source-over stack. No background or hidden helper layers. SVGs are editable geometry sources; PNG layer renders use 2x supersampling and exact aperture alpha registration.",
        "previews": {
            "before-after-1280.png": "Left original / right redrawn. Upper row warm light background; lower row navy background. Art only. Each view fit to 640 px width.",
            "native-size-light-dark.png": "Left light / right dark, each view exactly 1672x941; no scaling.",
            "left-anatomy-contact-light-dark.png": "Native-size left-grip crop, light then dark.",
            "right-anatomy-contact-light-dark.png": "Native-size right-grip crop, light then dark.",
            "room-composite-mockup.png": "Art-direction mockup only, not runtime proof or Unity integration.",
        },
        "warnings": [
            "The deliberately simple rear-finger curls are partly hidden by the phone; this is a two-dimensional authored grip, not a rigged anatomical model.",
            "Clear aperture is rectangular as in the original. Thumb pads and their bounded contact shadows intentionally occupy only the lower corners.",
            "The screen is transparent, not filled with a screenshot or fake glass; room is visible through it in the mockup.",
            "Subtle gradients are authored skin/cloth pigment planes, not generated painting. No claim of DST parity.",
            "No Unity import, code, prefab, scene, APK, production master replacement, commit or push is performed.",
        ],
    }
    (OUT / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n")
    print(f"Authored phone SVG, seven editable layer sources/PNG parts, ORA, composite and five preview boards in {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
