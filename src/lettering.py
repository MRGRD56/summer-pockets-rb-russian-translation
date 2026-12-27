from functools import lru_cache

from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen

from .paths import RU

CYR = "Ёё" + "".join(map(chr, range(0x410, 0x450)))
compact_map = {ord(c): c.encode("cp1251").decode("latin1") for c in CYR}
compact_map.update({ord(c): a for c, a in zip("ЁёЧч", "ﾑﾒ¥¦")})
THIN = "\xa0"
# At size 34 with tracking -14 the body renderer advances by 20 or 3 px.
# The name panel uses 20 or 10 px, irrespective of tracking. Keep its glyphs
# in a separate set so an extra-wide letter never needs a spacer in a name.
CELL = 20
STEP = 3
GAP = 9
extra = {
    c: n
    for n, chars in enumerate(("БВЗКРСУХЧЬЭЯТмдцъы…", "АДИЙЛМНОПФЦЪЫжшщфю—MWwm%@", "ЖЩШЮ"), 1)
    for c in chars
}
narrow = {"Г": "ª", "г": "º", "«": "¡", "»": "¿", "(": "¼", ")": "½"}
name_codes = {ord(c): 0xE100 + i for i, c in enumerate(CYR) if c in extra or c in narrow}
name_codes.update({ord("?"): ord("？"), ord("-"): ord("－"), ord("—"): ord("─")})
# The same name is drawn in the dialogue box and the backlog. A space
# advances by 10 px in the former but just 3 px in the latter.
word_codes = [{ord(c): 0xE300 + 96 * j + i for i, c in enumerate(CYR + "()?—-")} for j in range(3)]
# The script requests 48 px for exclamations and 28 px for one quiet line.
# Regular spacers would then consume 10 or 0 px instead of 3 px.
shout_codes = {ord(c): 0xE180 + i for i, c in enumerate(CYR + "-«»")}
whisper_codes = {ord(c): 0xE200 + i for i, c in enumerate("Кхм…")}
emphasis = set()
for line in (RU / "emphasis.txt").read_text("utf8").splitlines():
    scene, *numbers = map(int, line.split())
    emphasis.update((scene, i) for i in numbers)


def shout(t):
    return t.translate(shout_codes).translate(
        str.maketrans(
            {
                " ": "  ",
                "—": "―",
                "!": "!" + THIN,
                "?": "？",
                ",": "," + THIN,
                "(": "¼" + THIN * 2,
                ")": "½" + THIN * 2,
                ".": "." + THIN,
            }
        )
    )


def typeset_name(s):
    words = s.split(" ")
    return " ".join(
        word.translate(name_codes if i == 0 else word_codes[i - 1]) for i, word in enumerate(words)
    )


def smalltext(text):
    return text.translate(compact_map).replace("«", "¡").replace("»", "¿")


def choice_text(s):
    # A comma or full stop occupies half an em on a button. The spare room
    # on its right already supplies the visual space before the next word.
    for mark in ",.…":
        s = s.replace(mark + " ", mark)
    return smalltext(s.replace("..", "±"))


def width(formatted):
    return sum(STEP if ord(c) <= 255 else CELL for c in formatted)


def padding(pixels):
    cells, rem = divmod(max(pixels, 0), CELL)
    return "　" * cells + THIN * round(rem / STEP)


def story_line(j, i, text, rows):
    if (j, i) in emphasis:
        s = shout(text)
        if max(sum(34 if ord(c) > 255 else 10 for c in line) for line in s.split("\n")) > 1300:
            raise ValueError(f"Реплика {j}:{i} не помещается при увеличенном кегле")
        return s
    if (j, i) == (5, 3547):
        return text.translate(whisper_codes).replace(" ", "　").replace("—", "―")
    s = typeset(text)
    # Full-screen narration in window 4. Two sentences resume after a pause.
    if (
        j == 200
        and (i <= 41 or i in (47, 48, 58, 59, 65, 66))
        and i not in (10, 13)
        or j == 483
        and (1608 <= i <= 1634 or i == 1909)
    ):
        tail = typeset(rows[j, i + 1]) if j == 200 and i in (9, 12) else ""
        if "\n" in s + tail:
            raise ValueError(f"Слишком длинная надпись {j}:{i}")
        return padding((1332 - width(s + tail)) // 2) + s
    if (j, i) == (184, 84):
        return padding(1110 - width(s)) + s
    return s


def reading(text):
    # Ruby uses its own fixed-width grid. Equal margins keep a short
    # reading together over a much longer phrase.
    return "　" * 7 + smalltext(text) + "　" * 7 if text.strip() else text


preps = set(
    "и а но что или да не ни как без до для из по о об обо в на с у к от со во ко за из-за под над про при для же то это по ли я ты мы он вы её его ну тоже чтобы из-под перед если".split()
)


def lines_of(s, limit=1260):
    if len(s) < 42 or width(format_story(s)) <= limit:
        return [s]
    words = s.split()
    sizes = [width(format_story(w)) for w in words]
    count = len(words)
    if not count:
        return [""]
    if max(sizes) > limit:
        raise ValueError("Слишком длинное слово в строке «" + s + "»")
    # Penalize orphans and avoid ending the row on a short function word.
    numrows = 1
    used = 0
    for w in sizes:
        if used + w > limit:
            numrows += 1
            used = 0
        used += w + GAP
    avg = (sum(sizes) + (count - numrows) * GAP) / numrows
    prev = {0: (0.0, [])}
    for ln in range(numrows):
        opts = {}
        for i, (cost, lines) in prev.items():
            used = -GAP
            for j in range(i, count):
                used += GAP + sizes[j]
                if used > limit:
                    break
                last = ln == numrows - 1
                if last != (j == count - 1):
                    continue
                error = (
                    cost + ((used - avg * (0.85 if last else 1 + 0.15 / (numrows - 1))) / 160) ** 2
                )
                if not last:
                    if words[j].lower() in preps:
                        error += 8
                    if words[j] in ("—", "–", "-") or words[j + 1] in (
                        "ли",
                        "бы",
                        "же",
                        "—",
                        "–",
                        "-",
                    ):
                        error += 20
                    if words[j].endswith((".", ",", "!", "?", "…", ";", ":")):
                        error -= 1.5
                best = opts.get(j + 1)
                if best is None or error < best[0]:
                    opts[j + 1] = error, lines + [" ".join(words[i : j + 1])]
        prev = opts
    return prev[count][1]


def typeset(s):
    rows = [line for part in s.split("\n") for line in lines_of(part)]
    return " \n".join(format_story(line) for line in rows)


@lru_cache(maxsize=256)
def cell(c):
    if c == " ":
        return " " * (GAP // STEP)
    if c in narrow:
        return narrow[c] + THIN * (3 if c in "()" else 4)
    if c in ".,:;!":
        return c + THIN * 2
    if c == "-":
        return c + THIN * 4
    if c == "–":
        c = "—"
    glyph = "―" if c == "—" else chr(ord(c) + 0xFEE0) if "!" <= c <= "~" else c
    n = extra.get(c, 0)
    return THIN * (n // 2) + glyph + THIN * (n - n // 2)


def format_story(text):
    return "".join(map(cell, text))


def prepare(f):
    gs = f.getGlyphSet()
    cmap = f.getBestCmap().copy()
    u = f["head"].unitsPerEm

    def alias(cp, k):
        for table in f["cmap"].tables:
            if table.isUnicode() and table.format in (4, 12):
                table.cmap[cp] = k

    def make(c, cp, maxwidth, adv, left=None):
        if ord(c) not in cmap:
            return
        src = cmap[ord(c)]
        orig = f["glyf"][src]
        w = orig.xMax - orig.xMin
        scale = min(1.0, u * maxwidth / w) if left is None else u * maxwidth / w
        ls = (u * adv - scale * w) * 0.5 if left is None else u * left
        pen = TTGlyphPen(None)
        from fontTools.pens.recordingPen import DecomposingRecordingPen

        unpack = DecomposingRecordingPen(gs)
        gs[src].draw(unpack)
        unpack.replay(TransformPen(pen, (scale, 0, 0, 1, ls - scale * orig.xMin, 0)))
        target = "ru.%04X" % cp
        f["glyf"][target] = pen.glyph()
        f["hmtx"][target] = (round(u * adv), round(ls))
        alias(cp, target)

    for cp, code in shout_codes.items():
        ink = 21 if chr(cp) in "-«»" else 25.6 if chr(cp) in "ГТУКАХЛДхг" else 24.9
        make(chr(cp), code, ink / 48, 34 / 48, (34 - ink) / 96)
    for cp, code in whisper_codes.items():
        make(chr(cp), code, 11.3 / 28, 14 / 28, 1.35 / 28)
    for c in CYR:
        ink = 0.437 if c in "ГгТтУуКАХЛДх" else 0.425
        make(c, ord(compact_map[ord(c)]), ink, 0.50, (0.50 - ink) * 0.5)
    # The save date and time are on a half-em grid. Center the separators
    # independently from the tightly spaced punctuation in the text box.
    for char, code in zip(".·:", "`¤~"):
        make(char, ord(code), 0.16, 0.50)
    # Menu labels give U+2014 only half an em even with a full-width glyph.
    make("—", ord("—"), 0.61, 0.50, -0.055)
    for i, codes in enumerate(word_codes, 1):
        for cp, code in codes.items():
            ink = 9 if chr(cp) in "()" else 16.4
            make(chr(cp), code, ink / 34, CELL / 34, ((CELL - ink) / 2 + 3.6 * i) / 34)
    # Two dots following a question mark share one half-width cell.
    pen = TTGlyphPen(None)
    dot = gs[cmap[ord(".")]]
    for dx in (0, 0.219):
        dot.draw(TransformPen(pen, (1, 0, 0, 1, dx * u, 0)))
    pair = pen.glyph()
    f["glyf"]["ru.dots"] = pair
    pair.recalcBounds(f["glyf"])
    f["hmtx"]["ru.dots"] = (round(0.5 * u), pair.xMin)
    alias(ord("±"), "ru.dots")
    for c in CYR + "—…":
        gap = 4.35 - (0.8 if c in "ГТУКАХЛДхг" else 0.25 if c in "ЗВеёсоС" else 0)
        if ord(c) in name_codes:
            ink = CELL - gap + 0.35
            make(c, name_codes[ord(c)], ink / 34, CELL / 34, (CELL - ink) / 68)
        if c in narrow:
            continue
        n = extra.get(c, 0)
        ink = CELL + STEP * n - gap
        left = gap / 2 - STEP * (n // 2)
        make(c, ord("―" if c == "—" else c), ink / 34, CELL / 34, left / 34)
    for c, code in narrow.items():
        ink = 7.1 if c in "()" else 14.8 if c == "Г" else 12.3
        make(c, ord(code), ink / 34, 0.5, (2 if c in "()" else 1.5) / 34)
    for c in map(chr, range(33, 127)):
        make(c, ord(c) + 0xFEE0, 0.65 if c in extra else 0.475, CELL / 34)
    for c, code in zip("«»", "「」"):
        make(c, ord(code), 0.47, CELL / 34)
    alias(160, cmap[32])
