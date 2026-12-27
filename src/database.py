"""Replace display strings, preserving row numbers, statistics and ID columns."""

import csv
import struct

from siglus_ssu import dbs

from .lettering import smalltext, typeset
from .paths import RU

src = RU / "database"


def readrows(path):
    typ, data = dbs.dbs_unpack(path.read_bytes())
    assert typ == 1
    d = dbs.parse_dbs(typ, data)
    result = [
        ["#DATANO"] + [str(i) for i, t in d["col_headers"]],
        ["#DATATYPE"] + [chr(t) for i, t in d["col_headers"]],
    ]
    for i, number in enumerate(d["row_calls"]):
        cells = [str(number)]
        for c in range(d["col_cnt"]):
            raw = struct.unpack_from(
                "<I", d["data_blob"], d["data_offset"] + 4 * (i * d["col_cnt"] + c)
            )[0]
            cells.append(dbs._dbs_cell_to_text(typ, d, c, raw))
        result.append(cells)
    return result


def cols(name):
    return [s.split("|") for s in (src / (name + ".txt")).read_text("utf8").splitlines()]


def cells(t):
    return sum(
        1 if ord(c) <= 255 or c in "—–" or 0xFF61 <= ord(c) <= 0xFF9F else 2 for c in smalltext(t)
    )


def wrap(s, width):
    result = []
    for word in s.split():
        if not result or cells(result[-1]) + cells(word) + 1 > width:
            result.append(word)
        else:
            result[-1] += " " + word
    return "".join(t + " " * (width - cells(t)) for t in result).rstrip()


story_columns = {"sfight_shimamon": 15, "sfight_feed": 4, "sfight_capture_spot": 4}


def translate(name, rs):
    if name.startswith("RB_"):
        lines = (src / "tennis.ru").read_text("utf8").splitlines()
        table = dict(s.split("\t") for s in lines)
        assert len(table) == len(lines) == 701 and table.keys() == {r[1] for r in rs if r[3]}
        # Two calls can share the same speech bubble, one per line.
        assert all(t and cells(t) <= 44 for t in table.values())
        for r in rs:
            if r[3]:
                r[3] = smalltext(table[r[1]])
        return
    if name == "music_info":
        for r, data in zip(rs, cols(name), strict=True):
            r[4], r[5] = map(smalltext, data)
        return
    ru = cols(name)
    assert len(ru) == len(rs) - 1 - (name == "sfight_shimamon")
    for r in rs:
        n = int(r[0])
        if name in story_columns:
            assert len(r) == story_columns[name] + 1
            r.append(typeset(ru[n - 1][0]) if n > 0 else "")
        if n < 1:
            continue
        row = ru[n - 1]
        r[1] = smalltext(row[0])
        if name == "sfight_character":
            assert len(row[1]) <= 27, row
            r[10] = smalltext(row[1])
            r[11] = smalltext(
                {"": "", "ShimaKing": "Король острова", "Genbu": "Гэмбу", "???": "???"}[r[11]]
            )
            r[13] = smalltext(wrap(row[1] or row[0], 36))
        elif name == "sfight_shimamon":
            r[14] = smalltext(wrap(row[1], 36))
        elif name in ("sfight_feed", "sfight_capture_spot"):
            r[4] = smalltext(wrap(row[1], 32))
        elif name == "sfight_skill":
            r[11] = smalltext(row[1])


def build(game, local, dst, name):
    f = name + ".dbs.csv"
    orig = readrows(game / "dat" / (name + ".dbs"))
    rows = [row[:] for row in orig]
    translate(name, rows[2:])
    if name in story_columns:
        rows[0].append(str(story_columns[name]))
        rows[1].append("S")
    with (local / f).open("w", encoding="utf-8-sig", newline="") as o:
        csv.writer(o).writerows(rows)
    changed = 0
    for i in range(len(rows)):
        assert len(rows[i]) == len(orig[i]) + (name in story_columns)
        for c, (v, s) in enumerate(zip(rows[i], orig[i])):
            if s != v:
                assert c and i >= 2 and orig[1][c] == "S"
                if name.startswith("RB_"):
                    assert c == 3
                if name == "sfight_map":
                    assert c == 1
                if name == "music_info":
                    assert c in (4, 5)
                changed += 1
    blob = dbs.build_dbs_from_csv(str(local / f), m_type=1)
    # SSU pads the last alignment block with random bytes. Keep that
    # padding deterministic so rebuilding yields the same patch ID.
    kind, data = dbs.dbs_unpack(blob)
    used = struct.unpack_from("<I", data)[0]
    assert 0 <= len(data) - used < 64
    blob = dbs._dbs_pack(kind, data[:used].ljust(len(data), b"\0"))
    (dst / (name + ".dbs")).write_bytes(blob)
    assert readrows(dst / (name + ".dbs")) == rows, name
    print(f"{name} — строк {len(rows) - 2}, изменений {changed}. Проверено {len(blob)} байт.")


def build_all(game, work, stage):
    local = work / "db"
    local.mkdir()
    for f in sorted((game / "dat").glob("*.dbs")):
        build(game, local, stage / "dat", f.stem)
