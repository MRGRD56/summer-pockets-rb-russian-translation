"""Typeset save previews and team captions without changing editable strings."""

import struct
import subprocess
import sys
from functools import lru_cache
from pathlib import Path
from tempfile import TemporaryDirectory

from siglus_ssu import dat

from .lettering import (
    CYR,
    MONOLOGUE,
    SHORT_SHOUTS,
    name_codes,
    narrow,
    shout_codes,
    smalltext,
    whisper_codes,
    word_codes,
)
from .paths import ROOT, read_scenes


def source():
    chars = CYR + "".join(chr(v) for v in name_codes.values()) + "".join(narrow.values()) + "―"
    plain = CYR + "".join(chr(v) for v in name_codes) + "".join(narrow) + "—"
    for codes in (shout_codes, whisper_codes, *word_codes):
        chars += "".join(chr(v) for v in codes.values())
        plain += "".join(chr(v) for v in codes)
    chars += "　"
    plain += " "
    return f'''#z00
return
command $ru_preview(property $line : str) : str{{
    property $i
    property $n
    property $c : str
    property $res : str
    property $cut : str
    property $word : str
    property $short : str
    property $src : str
    property $dst : str
    $src = "{chars}"
    $dst = "{smalltext(plain)}"
    $res = ""
    $cut = ""
    $word = ""
    $short = "{smalltext(" а и в во к с со у за на от до по о об из не ни но да я и для что ")}"
    for($i = 0, $i < $line.cnt(), $i += 1){{
        $c = $line.mid($i, 1)
        if($c == " "){{continue}}
        if($c == "·"){{$c = "¤"}}
        if($c == "."){{
            if($line.mid($i, 3) == "..."){{
                $c = "…"
                $i += 2
            }}else{{ $c = "`" }}
        }}
        if($c == "―"){{ $res += " " }}
        $n = $src.search($c)
        if($n >= 0){{$c = $dst.mid($n, 1)}}
        if($c == " "){{
            if($res.right(1) == " "){{continue}}
            if(($res.len() <= 32) && ($short.search(" " + $word + " ") < 0)){{
                $cut = $res
                if($cut.right(1) == ","){{$cut = $cut.left($cut.cnt() - 1)}}
            }}
            $word = ""
        }}else{{ $word += $c }}
        $res += $c
        if($res.len() > 35){{
            if($cut.len() < 12){{$cut = $res.left(30)}}
            return($cut + "…")
        }}
    }}
    return($res)
}}
'''


@lru_cache(maxsize=1)
def helper():
    with TemporaryDirectory(dir=ROOT / ".build") as tmp:
        path = Path(tmp)
        f = path / "text.ss"
        f.write_text(source(), "utf-8-sig")
        # This command compiles only our helper. There is no game config
        # here, so ignore the compiler's missing Gameexe.ini notice.
        proc = subprocess.run(
            [
                sys.executable,
                "-m",
                "siglus_ssu",
                "-c",
                "--charset",
                "utf-8-sig",
                "--serial",
                "--no-os",
                str(path),
                str(path / "text.pck"),
            ],
            capture_output=True,
        )
        if proc.returncode:
            raise RuntimeError((proc.stdout + proc.stderr).decode("utf8", "replace"))
        it = next(read_scenes(path / "text.pck"))
        b = dat.dat_disassembly_bundle(
            it["blob"],
            it["relpath"],
            emit_text=False,
            validated=True,
            pack_context=it["pack_context"],
        )
        return it["blob"], b


def u(*v):
    return struct.pack("<%dI" % len(v), *v)


menus = (282, 288, 297, 298, 322, 328, 329, 332, 333, 334, 335, 344, 353, 364, 366)


def monologue_size(h, sec):
    # Keep existing instruction offsets for saves, voice cues and read flags.
    # Two five-byte line markers branch to size(32) and size(), respectively.
    code = sec[1]
    start, end = 13056, 13102
    assert code[start + 32 : end] == b"\x02" + u(20, MONOLOGUE[1]) + b"\x31" + u(69)
    assert code[15313:15332] == b"\x08\x02" + u(10, 16) + b"\x02" + u(10, 48)
    assert code[15472:15482] == b"\x08\x02" + u(10, 16)
    small = code[15313:15328] + u(32) + code[15332:15358]
    reset = code[15472:15504]
    assert code[-1] == 22
    code.pop()
    # Skip the appended commands on fall-through to the original EOF.
    code += b"\x10" + u(h[8] + 4)
    for at, command in ((start, small), (end, reset)):
        line = code[at : at + 5]
        assert line == b"\x01" + u(181)
        sec[7] += u(len(code), at + 5)
        code[at : at + 5] = b"\x10" + u(h[8])
        code += line + command + b"\x10" + u(h[8] + 1)
        h[8] += 2
    sec[7] += u(len(code))
    h[8] += 1
    code.append(22)


def team_layout(j, old):
    def push(v):
        return b"\x02" + u(10, v)

    def op(code):
        return b"\x22" + u(10, 10) + bytes([code])

    def number(at, value, new):
        assert old[at : at + 9] == push(value)
        old[at : at + 9] = push(new)

    if j in (282, 344):
        # The calendar spells out the month one letter at a time.
        # Move the separate number sprites to the left of the month.
        assert old.count(push(1460)) == (29 if j == 282 else 15)
        assert old.count(push(1509)) == (38 if j == 282 else 18)
        if j == 282:
            old[:] = old.replace(push(1460), push(1225), 7).replace(push(1509), push(1274), 7)
        old[:] = old.replace(push(1460), push(1125)).replace(push(1509), push(1174))
        # Trigger the day first, then the month at the second cue.
        # Both scenes use the same pair of timers and the same state machine.
        start = 22892 if j == 282 else 15780
        number(start, 0, 1)
        number(start + 31, 0, 1)
        number(start + 775, 1, 2)
        number(start + 875, 1, 0)
        number(start + 906, 1, 0)
        number(start + 1662, 2, 1)
    if j in (297, 298):
        # Each of the ten slots and the refresh path append k[0,7,1,7,2]
        # (year, separator, month, separator, day). Only swap the displayed fields.
        def field(index):
            return b"\x08" + push(83) + push(1) + push(0xFFFFFFFF) + push(index) + b"\x05"

        assert old.count(field(7)) == 22
        end = 0
        for _ in range(11):
            first = old.index(field(7), end)
            end = old.index(field(7), first + 1)
            step = (end - first) // 2
            assert old[first + step : first + step + 38] == field(1)
            number(first - step + 28, 0, 2)
            number(end + step + 28, 2, 0)
            end += 1
    # Match the digit width used in the rest of the interface.
    wide = b"\x08\x02" + u(10, 39) + b"\x02" + u(10, 12)
    if j in (328, 332, 334, 335):
        assert old.count(wide) == (8 if j == 328 else 1)
        old[:] = old.replace(wide, wide[:-4] + u(1))
    # Day first in all three map calendars. Keep the date values intact.
    if j == 288:
        # Frames 2 and 3 of the calendar hold «июля» and «августа».
        assert old[71046:71055] == b"\x02" + u(20, 115)
        old[71046:71055] = b"\x02" + u(20, 114)
        number(71064, 121, 59)
        number(71073, 145, 54)
        number(71421, 206, 145)
        number(71605, 206, 145)
        return {71236: push(5) + op(2)}
    if j == 366:
        number(9043, 0, 14)
        number(9414, 47, (-6) & 0xFFFFFFFF)
        number(9564, 1, 2)
        number(9895, 8, 61)
    if j == 322:
        # Only the coloured fragments inside the battle log use this palette.
        def color(n):
            return b"\x08" + push(17) + push(n) + b"\x30" + u(1, 1, 10, 0, 0)

        for n, count in enumerate((45, 18, 16, 36, 5), 2):
            assert old.count(color(n)) == count
            old[:] = old.replace(color(n), color(200 + n))
    if j == 333:
        # The ranking list used to crop each name at 12 Japanese letters.
        number(16023, 12, 20)
    if j == 353:
        # Leave space for descenders and diacritics on paired calls.
        number(34410, 30, 40)
        number(34536, 0, 9)
    if j == 364:
        # Keep the longest team and move names clear of the portraits.
        # Shift the baseline and pivot together to retain the animation.
        for size, y, pivot, top, reduced in (
            (7457, 7322, 7671, 112, 36),
            (9126, 8991, 9340, 70, 32),
        ):
            number(size, 42, reduced)
            number(y, top, top + 21 - reduced // 2)
            number(pivot, 21, reduced // 2)
        number(35685, 38, 34)
        number(36050, 33, 35)
    if j == 332:
        # Spread the two counters, and use dark text on the white card.
        number(44536, 254, 342)
        for color in (42658, 43136, 43614, 44151, 44749, 45258):
            number(color, 0, 1)
            number(color + 18, 2, 0)
            number(color + 27, 1, 0)
        # Show DD.MM along the tilt of the badge. Reuse the month
        # drawing calls for its leading zero (the story spans July/August).
        number(37574, 5, 6)
        number(38263, 197, 350)
        number(38272, 79, 51)
        number(38526, 256, 284)
        number(38535, 81, 73)
        number(38874, 284, 185)
        number(38883, 64, 81)
        number(39200, 1, 0)
        number(39428, 334, 234)
        number(39437, 54, 72)
        zero = old[38154:38417]
        assert zero.count(push(1)) == 3
        zero = zero.replace(push(1) + push(132), push(5) + push(132))
        zero = zero.replace(push(1) + push(133), push(5) + push(133))
        zero = zero.replace(push(350) + push(51), push(301) + push(60))
        zero = zero.replace(b"\x08" + push(0x7F00007B) + b"\x05", push(0))
        assert len(zero) == 261 and zero.count(push(5)) == 2
        assert old[38625:38636] == b"\x08" + push(0x7F00007C) + b"\x05"
        return {38417: zero, 38636: push(10) + op(4)}
    if j == 328:
        # x = (width - count * ceil(size / 2)) / 2, for half-width glyphs.
        at = 18722
        assert old[at:18780] == op(3) + op(2) + push(2) + op(4) + push(8) + op(2)
        number(18761, 8, 3)
        return {at: push(1) + op(1) + push(2) + op(4)}
    return {}


def captions(j, src):
    if j in SHORT_SHOUTS:
        # A size(48) and its reset already surround each of these shouts.
        text = b"\x02" + u(20, SHORT_SHOUTS[j]) + b"\x31"
        assert src.count(text) == 1
        at = src.index(text) - 130
        assert src[at - 10 : at + 9] == b"\x08\x02" + u(10, 16) + b"\x02" + u(10, 48)
        return src[: at + 5] + u(47) + src[at + 9 :], []
    if j not in menus and j != MONOLOGUE[0]:
        return src, []
    h = list(struct.unpack_from("<33I", src))
    order = [1, 7, 9, 11, 13, 15, 17, 19, 21, 23, 25, 27, 29, 31, 3, 5]
    sec = {i: bytearray(src[h[i] : h[k]]) for i, k in zip(order, order[1:])}
    old = sec[1]
    if j == MONOLOGUE[0]:
        monologue_size(h, sec)
    edits = team_layout(j, old)
    if j in (297, 298, 329):
        edits = preview_calls(j, src, old, 1575 + h[20])
    for off in sorted(edits, reverse=True):
        old[off:off] = edits[off]
    h[2] = len(old)
    for k in (7, 9, 11, 19):
        for i in range(4 if k == 11 else 0, len(sec[k]), 8 if k == 11 else 4):
            pos = struct.unpack_from("<I", sec[k], i)[0]
            sec[k][i : i + 4] = u(pos + sum(len(v) for at, v in edits.items() if at < pos))
    more = link_preview(h, sec) if j in (297, 298, 329) else []
    out = bytearray(src[: h[1]])
    for i in order[:-1]:
        h[i] = len(out)
        out += sec[i]
    h[5] = len(out)
    struct.pack_into("<33I", out, 0, *h)
    return bytes(out), more


def preview_calls(j, src, old, procedure):
    begin = b"\x08\x02" + u(10, 0x7E000000 + procedure)
    finish = b"\x30" + u(0, 1, 20, 0, 20)
    call = b"\x30" + u(0, 1, 10, 0, 20)
    edits = {}
    if j == 329:
        # Wrap both display calls. The third is the Windows edit control.
        name = b"\x08\x02" + u(10, 0x7E000000 + 343)
        assert old.count(name) == 3
        for a, p in ((10858, 10888), (38870, 38891)):
            assert old[a : a + len(name)] == name and old[p : p + len(call)] == call
            edits[a] = begin
            edits[p + len(call)] = finish
        return edits
    inspection = dat.dat_disassembly_bundle(src, "", emit_text=False, validated=True)
    for r, e in enumerate(inspection["trace"]):
        fn = e.get("_call_name")
        if fn not in (
            "syscom.get_save_message",
            "syscom.get_save_title",
            "syscom.get_save_comment",
        ):
            continue
        p = e["ofs"]
        assert old[p : p + len(call)] == call
        a = next(
            x["ofs"] - 1 for x in reversed(inspection["trace"][r - 22 : r]) if x.get("value") == 63
        )
        assert old[a : a + 10] == b"\x08\x02" + u(10, 63)
        if fn.endswith("comment") and p - a < 60:
            continue
        edits[a] = begin
        edits[p + len(call)] = finish
    assert len(edits) == {297: 96, 298: 52}[j], (j, len(edits))
    return edits


def link_preview(h, sec):
    old = sec[1]
    procedure = 1575 + h[20]
    # Link the small SS command after the menu. Keep the original string IDs.
    data, b = helper()
    a = b["header"]["scn_ofs"]
    cmd = bytearray(data[a : a + b["header"]["scn_size"]])
    for e in b["trace"]:
        p = e["ofs"]
        if e["op"] == "CD_PUSH" and e["form"] == 20:
            cmd[p + 5 : p + 9] = u(h[4] + e["value"])
        if e["op"] == "CD_DEC_PROP":
            idx = struct.unpack_from("<I", cmd, p + 5)[0]
            cmd[p + 5 : p + 9] = u(h[26] + idx)
        if e["op"].startswith("CD_GOTO"):
            cmd[p + 1 : p + 5] = u(h[8] + struct.unpack_from("<I", cmd, p + 1)[0])
    assert old.pop() == 22 and b["meta"]["scn_cmd_list"] == [25]
    start = len(old) - 20
    sec[1] += cmd[20:]
    h[2] = len(sec[1])
    sec[7] += u(*(start + max(20, x) for x in b["label_list"]))
    h[8] += len(b["label_list"])
    sec[11] += u(procedure, start + 25)
    h[12] += 1
    sec[19] += u(start + 25)
    h[20] += 1
    name = "$ru_preview"
    sec[21] += u(len(sec[23]) // 2, len(name))
    h[22] += 1
    sec[23] += name.encode("utf-16le")
    h[24] += 1
    for prop in b["meta"]["call_prop_names"]:
        sec[25] += u(len(sec[27]) // 2, len(prop))
        sec[27] += prop.encode("utf-16le")
        h[26] += 1
        h[28] += 1
    more = b["str_list"]
    sec[3] += bytes(len(more) * 8)
    h[4] += len(more)
    h[6] += len(more)
    return more


def export_menu_commands(packet, scene, blob):
    head = struct.unpack_from("<23I", packet)
    h = struct.unpack_from("<33I", blob)
    for idx, pc in struct.iter_unpack("<II", blob[h[11] : h[13]]):
        if idx < head[8]:
            at = head[7] + 8 * idx
            assert struct.unpack_from("<I", packet, at)[0] == scene
            packet[at + 4 : at + 8] = u(pc)
