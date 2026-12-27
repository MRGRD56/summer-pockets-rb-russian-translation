import math
import shutil

from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

from .paths import RU

faces = {"モトヤLマルベリ3等幅": "Torishiro Round", "モトヤLシータ゛3等幅": "Torishiro Sans"}


def build_font(src, family, path):
    f = TTFont(RU / "fonts" / (src + "-SemiBold.ttf"), recalcTimestamp=False)
    nt = f["name"]
    nt.names = [n for n in nt.names if n.nameID not in (1, 2, 3, 4, 6, 16, 17, 18, 21, 22, 25)]
    for idx, txt in {
        1: family,
        2: "Regular",
        3: "SummerRU;1.00;" + family,
        4: family,
        6: family.replace(" ", "-"),
    }.items():
        for loc in (0x409, 0x411, 0x419):
            nt.setName(txt, idx, 3, 1, loc)
        nt.setName(txt, idx, 1, 0, 0)
    os = f["OS/2"]
    os.ulCodePageRange1 |= 1 << 17
    os.usWeightClass = 400
    u = f["head"].unitsPerEm

    def add(c, advance, draw):
        if ord(c) in f.getBestCmap():
            return
        glyph = "uni%04X" % ord(c)
        pen = TTGlyphPen(None)

        def poly(xy):
            coords = [(round(x * u / 1000), round(y * u / 1000)) for x, y in xy]
            pen.moveTo(coords[0])
            for point in coords[1:]:
                pen.lineTo(point)
            pen.closePath()

        draw(poly)
        g = pen.glyph()
        f["glyf"][glyph] = g
        g.recalcBounds(f["glyf"])
        f["hmtx"][glyph] = (round(advance * u / 1000), g.xMin if g.numberOfContours else 0)
        for t in f["cmap"].tables:
            if t.isUnicode() and t.format in (4, 12):
                t.cmap[ord(c)] = glyph

    def star(r):
        return [
            (
                430 + math.sin(i * math.pi / 5) * r * (0.45 if i % 2 else 1),
                345 + math.cos(i * math.pi / 5) * r * (0.45 if i % 2 else 1),
            )
            for i in range(10)
        ]

    add(
        "♪",
        680,
        lambda poly: poly(
            [
                (382, 23),
                (410, 70),
                (410, 601),
                (484, 553),
                (531, 494),
                (555, 428),
                (546, 364),
                (512, 300),
                (557, 318),
                (606, 379),
                (621, 442),
                (606, 514),
                (560, 588),
                (451, 690),
                (394, 761),
                (337, 761),
                (337, 168),
                (270, 191),
                (182, 186),
                (110, 152),
                (62, 103),
                (52, 40),
                (89, -8),
                (161, -31),
                (244, -31),
                (320, -13),
            ]
        ),
    )
    add("★", 860, lambda poly: poly(star(410)))
    add("☆", 860, lambda poly: (poly(star(410)), poly(star(240)[::-1])))
    add("■", 830, lambda poly: poly([(46, -23), (46, 716), (785, 716), (785, -23)]))
    add(
        "♥",
        880,
        lambda poly: poly(
            [
                (440, -28),
                (708, 218),
                (793, 342),
                (817, 454),
                (804, 548),
                (745, 624),
                (655, 670),
                (562, 663),
                (494, 635),
                (440, 571),
                (386, 635),
                (309, 668),
                (220, 670),
                (135, 624),
                (76, 548),
                (63, 454),
                (87, 342),
                (172, 218),
            ]
        ),
    )
    add("　", 1000, lambda poly: None)

    # The manuscript clue is the Japanese form of 呂, two 口 joined by a short stroke.
    def mouth(poly, x1, y1, x2, y2, t):
        poly(
            [
                (x1, y1 - 24),
                (x1, y2),
                (x2, y2),
                (x2, y1 - 24),
                (x2 - t, y1 - 24),
                (x2 - t, y1),
                (x1 + t, y1),
                (x1 + t, y1 - 24),
            ]
        )
        poly([(x1 + t, y1 + t), (x2 - t, y1 + t), (x2 - t, y2 - t), (x1 + t, y2 - t)])

    def ro(poly):
        mouth(poly, 68, 415, 521, 743, 62)
        mouth(poly, 34, -24, 555, 313, 62)
        poly([(211, 313), (294, 415), (375, 415), (288, 313)])

    add("口", 590, lambda poly: mouth(poly, 36, 65, 555, 650, 65))
    add("呂", 590, ro)

    # Two tall sides and a short middle stroke in the family sleeping scene.
    def river(poly):
        poly(
            [
                (16, 5),
                (54, 77),
                (78, 157),
                (92, 258),
                (96, 390),
                (96, 724),
                (167, 724),
                (167, 390),
                (161, 247),
                (144, 137),
                (112, 45),
                (70, -42),
            ]
        )
        poly([(275, 63), (275, 668), (347, 668), (347, 63)])
        poly([(478, -35), (478, 742), (550, 742), (550, -35)])

    add("川", 590, river)
    add("─", 650, lambda poly: poly([(-8, 276), (-8, 333), (658, 333), (658, 276)]))
    add(
        "→",
        860,
        lambda poly: poly(
            [
                (44, 275),
                (44, 345),
                (666, 345),
                (474, 527),
                (527, 578),
                (813, 310),
                (527, 42),
                (474, 93),
                (666, 275),
            ]
        ),
    )
    add(
        "π",
        630,
        lambda poly: poly(
            [
                (21, 437),
                (45, 514),
                (607, 514),
                (590, 437),
                (494, 437),
                (494, 113),
                (514, 79),
                (603, 79),
                (588, 8),
                (498, 0),
                (425, 30),
                (401, 98),
                (401, 437),
                (245, 437),
                (228, 213),
                (156, 0),
                (49, 0),
                (134, 234),
                (151, 437),
            ]
        ),
    )
    from .lettering import prepare

    prepare(f)
    f.save(path)


def write_fonts(out):
    (out / "dat").mkdir(exist_ok=True, parents=True)
    (out / "SummerRU").mkdir(exist_ok=True)
    for (font, name), src, short in zip(faces.items(), ("Nunito", "Manrope"), ("round", "sans")):
        build_font(src, name, out / "dat" / f"ru-{short}.ttf")
        shutil.copyfile(RU / "fonts" / (src + "-OFL.txt"), out / "SummerRU" / (src + "-OFL.txt"))
