"""Build the preview font from original hand-drawn stroke coordinates."""
from math import hypot
from pathlib import Path
import random
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen

# Uppercase, lowercase, digits, then punctuation. Points are in an 80-unit
# sketch grid, with individually drawn bowls, joins and off-baseline terminals.
drawings = {
'A': '4,78 24,5 32,2 52,80 / 12,52 43,48',
'B': '7,80 9,4 33,3 46,11 43,27 17,38 / 16,38 40,35 51,48 47,66 34,76 7,80',
'C': '50,13 38,3 20,8 8,26 6,57 15,75 34,80 52,66',
'D': '8,79 10,4 25,4 46,17 54,42 48,62 29,76 8,79',
'E': '48,6 12,5 8,79 50,75 / 11,40 40,36',
'F': '8,80 10,5 49,4 / 11,39 40,35',
'G': '52,13 39,4 17,10 7,30 7,59 20,77 43,77 53,61 53,45 32,46',
'H': '8,5 5,79 / 53,2 49,78 / 10,43 50,37',
'I': '14,4 13,77',
'J': '47,3 43,64 31,79 15,78 7,60',
'K': '11,3 6,78 / 52,1 12,44 51,78',
'L': '10,4 6,78 46,75',
'M': '5,78 11,5 20,9 34,53 54,2 63,8 66,78',
'N': '7,79 11,4 17,5 49,77 55,2',
'O': '35,2 17,7 7,29 8,55 19,76 37,81 52,64 57,37 51,14 35,2',
'P': '7,79 10,5 36,3 49,12 49,28 36,42 11,44',
'Q': '34,3 14,11 7,35 9,57 21,76 40,78 52,60 56,34 49,12 34,3 / 33,57 59,86',
'R': '8,79 11,4 34,2 47,12 46,28 33,40 11,42 / 26,41 52,79',
'S': '49,11 35,4 17,6 8,20 13,34 37,43 48,55 43,72 25,80 7,69',
'T': '3,7 54,1 / 30,5 25,80',
'U': '9,4 7,50 14,72 31,79 47,69 52,46 54,3',
'V': '5,5 24,79 32,75 55,2',
'W': '4,5 16,77 22,78 37,23 47,76 54,78 70,1',
'X': '6,3 51,80 / 54,5 5,77',
'Y': '5,3 28,39 51,2 / 28,37 24,80',
'Z': '7,7 52,3 6,78 53,75',
'a': '37,34 23,31 10,42 6,63 14,78 31,77 41,64 / 40,34 38,79',
'b': '9,3 7,80 / 8,46 25,33 37,35 45,49 43,66 31,78 10,78',
'c': '40,38 29,32 15,35 7,51 7,67 19,79 36,74',
'd': '42,3 39,80 / 40,38 24,31 12,37 6,55 7,70 17,80 31,74 39,63',
'e': '8,54 39,48 36,38 24,31 13,38 7,52 8,69 21,78 37,73',
'f': '13,81 17,22 21,7 33,1 43,7 / 5,40 36,36',
'g': '39,35 24,32 12,41 6,56 11,71 24,74 37,62 / 39,33 37,81 31,99 17,103 7,95',
'h': '9,4 7,79 / 9,52 23,34 34,31 41,42 40,79',
'i': '12,35 10,78 / 13,15 15,11',
'j': '18,34 16,86 11,99 3,101 / 19,14 20,10',
'k': '9,4 7,79 / 38,31 8,57 40,79',
'l': '12,3 9,64 13,78 21,77',
'm': '7,33 6,79 / 7,51 20,33 29,34 34,46 32,79 / 34,48 47,32 56,36 59,49 58,78',
'n': '8,33 7,79 / 8,52 24,33 34,31 41,43 39,79',
'o': '27,32 14,34 7,47 6,66 19,79 33,77 43,64 43,47 37,36 27,32',
'p': '8,33 7,101 / 9,46 25,31 38,35 45,47 43,65 30,78 8,76',
'q': '39,35 24,30 11,39 6,57 10,72 22,78 37,69 / 40,34 39,101',
'r': '8,35 7,78 / 9,52 23,34 36,33',
's': '38,38 27,32 14,34 8,44 19,53 35,58 37,67 26,78 15,78 7,72',
't': '17,16 13,63 16,76 25,79 34,73 / 6,39 35,35',
'u': '8,33 7,60 12,75 25,78 39,62 / 41,33 39,79',
'v': '6,34 20,78 28,75 42,31',
'w': '5,35 14,77 21,77 31,43 40,78 48,74 59,31',
'x': '7,32 39,79 / 41,33 6,78',
'y': '5,34 20,72 28,73 / 40,31 22,88 13,103 5,101',
'z': '7,36 37,32 6,78 40,76',
'0': '29,5 14,9 7,29 6,55 16,76 30,79 43,66 48,42 44,17 29,5',
'1': '7,24 23,8 20,79 / 8,79 36,77',
'2': '6,19 18,6 34,6 45,16 43,30 31,44 8,75 47,77',
'3': '8,13 23,6 39,9 45,21 36,35 20,39 38,45 46,55 42,68 30,79 11,74',
'4': '31,5 6,53 47,52 / 38,18 35,78',
'5': '44,7 13,9 10,41 27,36 42,44 47,58 39,71 24,79 7,72',
'6': '43,12 32,6 17,15 8,35 8,63 18,77 34,79 46,67 45,50 35,39 21,39 9,50',
'7': '6,10 47,6 29,41 17,79 / 13,44 40,42',
'8': '24,6 11,14 11,26 22,37 41,45 46,61 39,75 23,79 9,69 7,54 17,42 40,28 43,15 34,7 24,6',
'9': '45,33 38,14 22,6 9,15 7,35 19,46 34,45 45,33 43,58 29,75 16,79',
'.': '10,77 12,74', ',': '13,75 8,87', ':': '11,76 13,73 / 12,47 14,44',
';': '14,75 9,87 / 12,47 14,44', '!': '13,7 11,56 / 11,77 13,74',
'?': '6,18 15,8 30,8 38,16 37,28 22,39 18,54 / 17,77 19,74',
'-': '6,51 27,47', '–': '6,51 37,47', '—': '6,51 57,47',
'/': '4,83 27,6', "'": '11,7 8,24', '’': '11,7 8,24',
'"': '10,7 7,24 / 24,7 21,23', '“': '10,7 7,24 / 24,7 21,23', '”': '10,7 7,24 / 24,7 21,23',
'(': '22,4 10,20 6,44 10,68 20,84', ')': '7,4 17,20 21,44 18,68 7,84',
'&': '52,76 18,44 12,28 13,13 23,6 36,12 36,26 28,36 9,50 8,67 21,78 35,74 50,52',
'+': '7,51 37,48 / 23,33 22,67', '…': '8,77 10,75 / 23,77 25,74 / 38,77 40,74',
'_': '5,83 36,82', '%': '8,78 49,6 / 15,10 6,17 6,31 14,36 23,28 22,15 15,10 / 43,49 35,56 34,69 41,77 51,70 51,57 43,49',
}

def outline(char, source):
    pen = TTGlyphPen(None)
    rng = random.Random(ord(char))
    baseline = rng.choice([-1.3, -.5, 0, .6, 1.1])
    center = 80 if char.isupper() or char.isdigit() else 55
    widest = 0
    leftmost = 100
    contours = []
    for stroke_no, stroke in enumerate(source.split(' / ')):
        pts = [tuple(map(float, pair.split(','))) for pair in stroke.split()]
        for i, ((ax, ay), (bx, by)) in enumerate(zip(pts, pts[1:])):
            dx, dy = bx-ax, by-ay
            length = hypot(dx,dy)
            ux,uy=dx/length,dy/length
            nx,ny=-uy,ux
            # Broad downstrokes and a lighter diagonal entry from a dry chisel.
            width=(8.3 if center==80 else 7.1) + abs(uy)*4.1 + rng.uniform(-1.9,1.9)
            if length < 7:
                width *= .68
            if i==0 and length>12:
                ax-=ux*2
                ay-=uy*2
            if i<len(pts)-2:
                bx+=ux*2.7
                by+=uy*2.7
            def edge(t, offset):
                return (ax+(bx-ax)*t+nx*offset, ay+(by-ay)*t+ny*offset+baseline)
            if i < len(pts)-2:
                end = width*.44
            else:
                end = width*rng.uniform(.17,.34)
            start = width*(.43 if i else rng.uniform(.28,.56))
            mid = width*.56
            notch = rng.uniform(.43,.73)
            polygon = [edge(0,-start),edge(.23, -mid),edge(notch-.04,-mid),
                       edge(notch,-mid*.49),edge(notch+.04,-mid),edge(.83,-mid*.75),
                       edge(1,-end),edge(.97,end),edge(.78,mid*.91),edge(.67,mid*.99),edge(.62,mid*.71),edge(.55,mid*.95),edge(.37,mid),
                       edge(.12, width*.49),edge(0,start)]
            widest = max(widest, *(p[0] for p in polygon))
            leftmost = min(leftmost, *(p[0] for p in polygon))
            contours.append(polygon)
    for polygon in contours:
        points = [(round((x-leftmost+2.35)*8),round((80-y)*8)) for x,y in polygon]
        pen.moveTo(points[0])
        for point in points[1:]:
            pen.lineTo(point)
        pen.closePath()
    return pen.glyph(), round((widest-leftmost+7.6)*8), 19

glyphs={'.notdef': TTGlyphPen(None).glyph(), 'space': TTGlyphPen(None).glyph()}
metrics={'.notdef': (480,0),'space': (185,0)}
cmap={32:'space',160:'space'}
for char, source in drawings.items():
    name=f'uni{ord(char):04X}'
    glyph, advance, lsb = outline(char,source)
    glyphs[name]=glyph
    metrics[name]=(advance,lsb)
    cmap[ord(char)]=name
font=FontBuilder(1000,isTTF=True)
font.setupGlyphOrder(list(glyphs))
font.setupCharacterMap(cmap)
font.setupGlyf(glyphs)
font.setupHorizontalMetrics(metrics)
font.setupHorizontalHeader(ascent=790,descent=-225)
font.setupNameTable({'familyName':'Bedroom Pencil Proof','styleName':'Regular','uniqueFontIdentifier':'WayOverBedtime.BedroomPencil.Proof1','fullName':'Bedroom Pencil Proof','psName':'BedroomPencilProof','version':'Version 0.100'})
font.setupOS2(sTypoAscender=790,sTypoDescender=-225,usWinAscent=820,usWinDescent=245,sCapHeight=620,sxHeight=390)
font.setupPost()
font.font["head"].created = 3877918001
font.font["head"].modified = 3877918001
font.font.recalcTimestamp = False
font.save(Path(__file__).with_name('BedroomPencil-Proof.ttf'))
