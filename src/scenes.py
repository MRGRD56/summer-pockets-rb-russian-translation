"""Translate by stable string ID without exporting the game or its scenario."""

import collections
import hashlib
import json
import struct

from fontTools.ttLib import TTFont
from siglus_ssu import common, dat, pck

from .capture_text import capture_names
from .lettering import (
    LINE_WIDTH,
    MONOLOGUE,
    choice_text,
    log_width,
    quote_dialogue,
    reading,
    smalltext,
    story_line,
    typeset,
    typeset_name,
    width,
)
from .paths import RU, read_scenes
from .repack import repack
from .save_text import captions, export_menu_commands, menus


def effects():
    def card(stem):
        return [
            s.replace("|", " ")
            for s in (RU / "graphics" / ("ef_" + stem + ".txt")).read_text("utf8").splitlines()
        ]

    out = {}
    cards = card("character08")
    for j, ids in [(240, range(9)), (8, [3396, 3397, 3402, 3403, 3404, 3409, 3410])]:
        for i, s in zip(ids, cards):
            out[j, i] = s
    for k, j, ids in [
        (1, 130, [1719] + list(range(1725, 1752, 2))),
        (2, 119, [9, 10, 12, 13, 15, 16, 18, 19, *range(21, 29)]),
        (3, 130, [*range(1387, 1418, 2), 1438]),
        (4, 105, range(497, 508)),
    ]:
        for i, s in zip(ids, card("font_ao0" + str(k)), strict=True):
            if j == 130:
                out[j, i - 1] = "Ао"
            out[j, i] = "— " + s if k in (1, 4) else "(" + s + ")" if s != "……" else s
    return out


def strings(blob):
    h = struct.unpack_from("<33I", blob)
    assert h[0] == 132 and h[4] == h[6] and h[3] + 8 * h[4] == h[5]
    return dat.decode_xor_utf16le_strings(
        blob, struct.iter_unpack("<II", blob[h[3] : h[5]]), h[5], len(blob)
    )


def build(game, stage, *, quotes=False, target=None):
    """Keep the text editable. Reject accidental row removals or changed IDs."""
    src = game / "Scene.pck"
    glyphs = set.intersection(
        *(set(TTFont(p).getBestCmap()) for p in (stage / "dat").glob("ru-*.ttf"))
    )
    glyphs.add(10)
    structure = hashlib.sha256()
    formats = {
        "choice": choice_text,
        "name": typeset_name,
        "line": typeset,
        "raw": str,
        "ruby": reading,
        "small": smalltext,
        "battle": smalltext,
    }
    fixed = effects()
    rows = {}
    kinds = {}
    for path in sorted((RU / "scenes").glob("*.tsv")):
        j = int(path.stem)
        for line in path.read_text("utf-8-sig").splitlines():
            idx, kind, field = line.split("\t")
            key = j, int(idx)
            structure.update(f"{j}/{int(idx)}/{kind}\n".encode())
            text = json.loads(field)
            if text is None:
                # Cards use the same source as the art. Retain the game's
                # technical variable labels in the three diagnostic scripts.
                if key in fixed:
                    text = fixed.pop(key)
                elif j not in (281, 308, 516):
                    raise ValueError(key)
            elif not isinstance(text, str) or "\0" in text or "\t" in text:
                raise ValueError(f"Некорректный текст {j}:{idx}")
            if kind == "choice" and (not text or len(text) > 41):
                raise ValueError(f"Длина варианта выбора {j}:{idx}")
            rows[key] = text
            kinds[key] = kind
    if (
        structure.hexdigest() != "6a3a458f1c078356d62b3eb594cf2207feaab2950e45666f7288fd31d2e92410"
        or fixed
    ):
        raise ValueError("Изменились номера, типы или порядок строк в ru/scenes")
    if quotes:
        quote_dialogue(rows, kinds)
    output = {}
    for item in read_scenes(src):
        j = item["scene_no"]
        for i, old in enumerate(strings(item["blob"])):
            key = j, i
            if key not in rows:
                if j in (297, 298) and old in ("/", ":"):
                    output[key] = "`" if old == "/" else "~"
                continue
            mode = kinds.pop(key)
            value = rows[key] if rows[key] is not None else old
            if mode == "text":
                value = story_line(j, i, value, rows)
                lines = value.split("\n")
                size = 32 if key == MONOLOGUE else 34
                # Allow for the separator just before a forced line break.
                limit = 1316 if j in (200, 483) else LINE_WIDTH + 6
                if len(lines) > 4 or max(width(line, size) for line in lines) > limit:
                    raise ValueError(f"Реплика {j}:{i} не помещается в окно")
                if j not in (200, 483) and max(map(log_width, lines)) > 1200:
                    raise ValueError(f"Реплика {j}:{i} заходит на полосу прокрутки журнала")
            elif value:
                value = formats[mode](value)
            missing = set(map(ord, value)) - glyphs
            if missing:
                raise ValueError(f"Для {j}:{i} нет глифов {missing}")
            if value != old:
                output[key] = value
    assert not kinds
    pack(src, target or stage / "Scene.pck", output)


def update_dat(b, new):
    h = struct.unpack_from("<33I", b)
    assert h[3] == h[31] + 4 * h[32] and h[5] == h[3] + len(new) * 8
    block = bytearray(b[: h[5]])
    for i, s in enumerate(new):
        raw = s.encode("utf-16le")
        assert b"\x00" not in s.encode("utf8")
        struct.pack_into("<II", block, h[3] + 8 * i, (len(block) - h[5]) // 2, len(raw) // 2)
        block.extend(common.xor_scene_string(raw, i))
    return bytes(block) + b"\0\0"


def pack(src, path, output):
    original = src.read_bytes()
    h = struct.unpack_from("<23I", original)
    assert h[21] == 0 and h[18] == 517 and h[19] == h[17] + h[18] * 8
    data = bytearray(original[: h[19]])
    changed = collections.defaultdict(dict)
    for (j, i), t in output.items():
        changed[j][i] = t
    count = 0
    for j in range(h[18]):
        off, n = struct.unpack_from("<II", original, h[17] + j * 8)
        block = original[h[19] + off : h[19] + off + n]
        if j in changed or j in menus:
            old = pck._decode_scene_blob(block, {}, None)
            b, extra = captions(j, capture_names(j, old, src))
            fresh = [changed[j].get(i, s) for i, s in enumerate(strings(old))] + extra
            rb = update_dat(b, fresh)
            if j in menus:
                export_menu_commands(data, j, rb)
            block = repack(block, rb, struct.unpack_from("<I", rb, 12)[0])
            assert pck._decode_scene_blob(block, {}, None) == rb
            count += 1
        struct.pack_into("<II", data, h[17] + j * 8, len(data) - h[19], len(block))
        data.extend(block)
    path.write_bytes(data)
    print(
        f"Обновлено сцен — {count}, записей — {len(output)}. Размер архива — {len(data)} байт.",
        flush=True,
    )
    for item, orig in zip(read_scenes(path), read_scenes(src), strict=True):
        j = item["scene_no"]
        b = item["blob"]
        h = struct.unpack_from("<33I", b)
        expected, more = captions(j, capture_names(j, orig["blob"], src))
        if j in menus:
            exported = item["pack_context"]["inc_command_defs"]
            for idx, pc in struct.iter_unpack("<II", b[h[11] : h[13]]):
                if idx < len(exported):
                    assert exported[idx]["offset"] == pc and exported[idx]["scn_no"] == j
        assert item["scene_name"] == orig["scene_name"] and b[: h[3]] == expected[: h[3]]
        ss = dat.decode_xor_utf16le_strings(
            b, struct.iter_unpack("<II", b[h[3] : h[5]]), h[5], len(b)
        )
        assert ss == [changed[j].get(i, s) for i, s in enumerate(strings(orig["blob"]))] + more, j
    print("Код сцен, имена, флаги и строки проверены.", flush=True)
