"""Give the capture messages a copy of the names set in the main dialogue font."""

import struct
from functools import lru_cache

from .paths import read_scenes

# No existing instructions move. Add scene-local string getters after the last line.
# The seven lookups used in print() read the extra display column. Menu lookups
# retain the original column number, including the battle log in window 5.
links = {276: [(414, "shimamon", 1, 15, 3)], 324: [(433, "feed", 2, 4, 2), (438, "spot", 3, 4, 2)]}


def u32(*v):
    return struct.pack("<%dI" % len(v), *v)


@lru_cache(maxsize=1)
def getter(path):
    db = next(it["blob"] for it in read_scenes(path) if it["scene_no"] == 325)
    p = struct.unpack_from("<I", db, 4)[0]
    # Original scene macro returning database[1].get_str($id,12).
    src = db[p + 1712 : p + 1832]
    assert len(src) == 120 and src[:9] == b"\x07" + u32(10, 6)
    assert src[39:43] == u32(1) and src[77:81] == u32(12)
    return src


def capture_names(j, src, path):
    if j not in links:
        return src
    h = list(struct.unpack_from("<33I", src))
    start = [1, 7, 9, 11, 13, 15, 17, 19, 21, 23, 25, 27, 29, 31, 3, 5]
    sec = {i: bytearray(src[h[i] : h[k]]) for i, k in zip(start, start[1:])}
    assert sec[1].pop() == 22
    # Fall through to the original EOF when not called as a function.
    sec[1] += b"\x10" + u32(h[8])
    for command, name, db, column, count in links[j]:
        local = 1575 + h[20]
        p = len(sec[1])

        def lookup(n):
            return b"\x08\x02" + u32(10, 12) + b"\x08\x02" + u32(10, 0x7E000000 + n)

        assert sec[1].count(lookup(command)) == count
        sec[1] = sec[1].replace(lookup(command), lookup(local))
        method = bytearray(getter(path))
        method[5:9] = u32(0)  # existing local argument name
        method[39:43] = u32(db)
        method[77:81] = u32(column)
        sec[1] += method
        sec[11] += u32(local, p)
        h[12] += 1
        sec[19] += u32(p)
        h[20] += 1
        ident = "$$ru_" + name
        sec[21] += u32(len(sec[23]) // 2, len(ident))
        h[22] += 1
        sec[23] += ident.encode("utf-16le")
        h[24] += 1
    sec[7] += u32(len(sec[1]))
    h[8] += 1
    sec[1] += b"\x16"
    h[2] = len(sec[1])
    out = bytearray(src[: h[1]])
    for i in start[:-1]:
        h[i] = len(out)
        out += sec[i]
    h[5] = len(out)
    out += src[struct.unpack_from("<I", src, 20)[0] :]
    struct.pack_into("<33I", out, 0, *h)
    return bytes(out)
