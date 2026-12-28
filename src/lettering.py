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


def width(formatted, size=34):
    narrow_step = (size + 1) // 2 - 14
    return sum(narrow_step if ord(c) <= 255 else size - 14 for c in formatted)


def log_width(formatted):
    return sum(3 if ord(c) <= 255 else 18 for c in formatted)


def padding(pixels):
    cells, rem = divmod(max(pixels, 0), CELL)
    return "　" * cells + THIN * round(rem / STEP)


# Some speech is split across IDs for pauses, ruby or other effects.
# Close on the last visible Russian fragment, including final punctuation.
SPEECH_END = {
    (51, 209): 212, (52, 997): 999, (52, 1075): 1077,
    (54, 205): 207, (54, 272): 274, (91, 862): 865, (105, 157): 158,
    (137, 828): 829, (137, 1076): 1077, (137, 1153): 1154,
    (154, 284): 285, (154, 360): 361, (154, 402): 403, (208, 631): 633,
    (254, 217): 219, (266, 86): 88, (278, 883): 886, (278, 918): 921,
    (278, 939): 942, (278, 963): 966, (278, 1028): 1031, (278, 1120): 1123,
    (278, 1166): 1169, (278, 1298): 1301, (278, 1317): 1320, (392, 623): 629,
    (392, 638): 644, (446, 136): 137, (475, 549): 550, (512, 8455): 8457,
    (512, 8459): 8460, (515, 17): 20,
}


def quote_dialogue(rows, kinds):
    # Both fonts map this full cell to the straight ASCII quotation mark.
    # 218:379 is a separator before a date on a photograph.
    for key, text in rows.items():
        if kinds[key] not in ("text", "line") or not text or key == (218, 379):
            continue
        if text.startswith(DIALOGUE) or (key[0] in (198, 388) and text.startswith("—")):
            j, i = key
            end = j, SPEECH_END.get(key, i)
            rows[key] = "＂" + text.removeprefix(DIALOGUE)
            if not rows[end] or rows[end][-1].isspace():
                raise ValueError(f"Проверьте место закрывающей кавычки в реплике {j}:{i}")
            rows[end] += "＂"


# The name box, full-screen captions and the battle log have their own origins.
# Window 0 starts at 7 + 362. Keep its right edge clear of the animated cursor.
LINE_WIDTH = 1228
MONOLOGUE = (41, 157)
SHORT_SHOUTS = {111: 1249, 465: 1415, 466: 185, 467: 185}


def story_line(j, i, text, rows):
    if (j, i) in emphasis:
        s = shout(text)
        size = 47 if SHORT_SHOUTS.get(j) == i else 48
        if max(width(line, size) for line in s.split("\n")) > LINE_WIDTH:
            raise ValueError(f"Реплика {j}:{i} не помещается при увеличенном кегле")
        return s
    if (j, i) == (5, 3547):
        return text.translate(whisper_codes).replace(" ", "　").replace("—", "―")
    # Full-screen narration in window 4. Two sentences resume after a pause.
    if (
        j == 200
        and (i <= 41 or i in (47, 48, 58, 59, 65, 66))
        and i not in (10, 13)
        or j == 483
        and (1608 <= i <= 1634 or i == 1909)
    ):
        s = typeset(text, limit=1310)
        tail = typeset(rows[j, i + 1], limit=1310) if j == 200 and i in (9, 12) else ""
        if "\n" in s + tail:
            raise ValueError(f"Слишком длинная надпись {j}:{i}")
        return padding((1332 - width(s + tail)) // 2) + s
    if (j, i) == MONOLOGUE:
        # The log keeps the same breaks. Its 18/3 cells are wider than
        # the 18/2 cells in the 32 px message, so fit the log first.
        # Use the full cell for г here. Its narrow code would have only
        # 10 px in the message for a 12 px glyph.
        return typeset(text, limit=1195, measure=log_width).replace(cell("г"), "г")
    s = typeset(text)
    if (j, i) == (184, 84):
        return padding(1110 - width(s)) + s
    return s


def reading(text):
    # Ruby uses its own fixed-width grid. Equal margins keep a short
    # reading together over a much longer phrase.
    return "　" * 7 + smalltext(text) + "　" * 7 if text.strip() else text


DIALOGUE = "— "
KEEP_NEXT = set("а и в к о с у я без во до за из ко на не ни об от по со".split())
KEEP_PREV = {"ли", "бы", "же", "—", "–", "-"}


def wrap_line(text, limit, measure):
    formatted = format_story(text)
    if measure(formatted) <= limit:
        return formatted
    # Match the advance of the visible prefix in both the message box and log.
    indent = padding(width(format_story(DIALOGUE))) if text.startswith(DIALOGUE) else ""
    words = text.split()
    sizes = [measure(format_story(word)) for word in words]
    rows = []
    start = 0
    while start < len(words):
        prefix = indent if rows else ""
        used = measure(prefix) - GAP
        end = start
        while end < len(words) and used + GAP + sizes[end] <= limit:
            used += GAP + sizes[end]
            end += 1
        if end == start:
            raise ValueError("Слишком длинное слово в строке «" + text + "»")
        # Only keep a short preposition or particle with its neighbour.
        # Never move a clause just to make the lines equally long.
        if end < len(words) and end > start + 1:
            if words[end - 1].lower() in KEEP_NEXT or words[end] in KEEP_PREV:
                end -= 1
        rows.append(prefix + format_story(" ".join(words[start:end])))
        start = end
    return " \n".join(rows)


def typeset(s, *, limit=LINE_WIDTH, measure=width):
    return " \n".join(wrap_line(part, limit, measure) for part in s.split("\n"))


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
