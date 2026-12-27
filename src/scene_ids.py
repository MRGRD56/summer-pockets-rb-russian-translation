"""Identify scripts without distributing a copy of either source-language table."""

import hashlib
import json
import struct
from functools import lru_cache

from siglus_ssu import dat

from .paths import ROOT, RU, read_scenes
from .scenes import strings
from .versions import pack_header

IDENTITIES = ROOT / "src/scene_ids.tsv"
BLOCK = 32


def digest(data):
    return hashlib.sha256(data).hexdigest()


def japanese(blob):
    """Check for the extra string table retained in the supported edition."""
    h = struct.unpack_from("<33I", blob)
    start = h[0] + 8 * h[4]
    if h[0] != 132 or not start <= h[1] <= len(blob):
        return None
    records = list(struct.iter_unpack("<II", blob[h[0] : start]))
    if max((start + 2 * (p + n) for p, n in records), default=start) != h[1]:
        return None
    return dat.decode_xor_utf16le_strings(blob, records, start, h[1])


def blocks(rows):
    for at in range(0, len(rows), BLOCK):
        yield digest(json.dumps(rows[at : at + BLOCK], ensure_ascii=False).encode("utf8"))


@lru_cache(maxsize=None)
def translation(scene):
    file = RU / "scenes" / f"{scene:03}.tsv"
    if not file.exists():
        return {}
    result = {}
    for line in file.read_text("utf-8-sig").splitlines():
        number, kind, value = line.split("\t")
        result[int(number)] = kind, json.loads(value)
    return result


def protected_hash(scene, blob):
    """Retain the JP source, bytecode, headers, flag tables and untranslated strings.

    Only the secondary strings that the translation explicitly replaces may vary.
    Require a contiguous active string table with the standard two-byte terminator.
    """
    h = struct.unpack_from("<33I", blob)
    end = 0
    for p, n in struct.iter_unpack("<II", blob[h[3] : h[5]]):
        if p != end:
            return None
        end += n
    if blob[h[5] + 2 * end :] != b"\0\0":
        return None
    rows = strings(blob)
    for idx, (kind, value) in translation(scene).items():
        if kind != "raw" and value is not None:
            rows[idx] = None
    return digest(blob[: h[3]] + json.dumps(rows, ensure_ascii=False).encode("utf8"))


def pack_hash(path):
    data = path.read_bytes()
    h = pack_header(data)
    return digest(data[: h[17]]) if h else None


def identities():
    first, *lines = IDENTITIES.read_text("ascii").splitlines()
    return first, [line.split("\t") for line in lines]


def compatible_text(path):
    expected, rows = identities()
    if not expected or pack_hash(path) != expected:
        return False
    for j, (item, row) in enumerate(zip(read_scenes(path), rows, strict=True)):
        if item["scene_no"] != j or protected_hash(j, item["blob"]) != row[3]:
            return False
    return True
