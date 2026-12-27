"""Read the supported game manifest. Inspect only the files needed by the patch."""

import hashlib
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TABLE = ROOT / "src/resources.tsv"


def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def pack_header(data):
    h = struct.unpack_from("<23I", data)
    if h[0] != 92 or h[18] != 517 or h[19] != h[17] + 8 * h[18] or h[21]:
        return None
    end = h[19]
    for offset, length in struct.iter_unpack("<II", data[h[17] : h[19]]):
        if h[19] + offset != end or not length:
            return None
        end += length
    return h if end == len(data) else None


def decoded_hash(path):
    """Fingerprint losslessly repacked resources. Preserve structure and all game data."""
    from siglus_ssu import GEI, dbs, native_ops, pck

    data = path.read_bytes()
    if path.name == "Scene.pck":
        h = pack_header(data)
        if not h:
            return None
        # All pack metadata except compressed offsets and sizes must match.
        digest = hashlib.sha256(data[: h[17]])
        for offset, length in struct.iter_unpack("<II", data[h[17] : h[19]]):
            at = h[19] + offset
            raw = pck._decode_scene_blob(data[at : at + length], {}, None)
            digest.update(struct.pack("<I", len(raw)))
            digest.update(raw)
        return digest.hexdigest()
    if path.name == "Gameexe.dat":
        _, ini = GEI.read_gameexe_dat(str(path), data)
        raw = ini.encode("utf8")
    elif path.suffix == ".dbs":
        kind, payload = dbs.dbs_unpack(data)
        size = struct.unpack_from("<I", payload)[0]
        if kind != 1 or not 0 <= len(payload) - size < 64:
            return None
        raw = payload[:size]
    elif path.suffix == ".g00" and data[0] in (0, 1, 2):
        n = 9 + 24 * struct.unpack_from("<I", data, 5)[0] if data[0] == 2 else 5
        packed, size = struct.unpack_from("<II", data, n)
        if packed != len(data) - n or size > 128 * 1024 * 1024:
            return None
        layer = (
            native_ops.lzss_unpack(data[n:], require_complete=True)
            if data[0]
            else native_ops.lzss32_unpack(data[n:])
        )
        if len(layer) != size:
            return None
        raw = data[:n] + layer
    else:
        return None
    return hashlib.sha256(raw).hexdigest()


def resources():
    for line in TABLE.read_text("utf8").splitlines():
        yield line.split("\t")


def original(game, rel):
    # A previous installer preserves originals, including reg.ini if it existed.
    if (game / "SummerRU/version.txt").is_file() and (game / "SummerRU/original" / rel).is_file():
        return game / "SummerRU/original" / rel
    return game / rel


def inspect_file(path, expected, decoded, repacked, adapt_text=False):
    if path.name == "reg.ini" and not path.exists():
        return "optional", None
    if not path.is_file():
        return "missing", None
    actual = sha(path)
    if actual == expected:
        return "match", actual
    if (repacked or adapt_text) and decoded != "-":
        try:
            if decoded_hash(path) == decoded:
                return "repacked", actual
            if adapt_text and path.name == "Scene.pck":
                from .scene_ids import compatible_text

                if compatible_text(path):
                    return "alternate-text", actual
        except (
            ValueError,
            KeyError,
            IndexError,
            TypeError,
            struct.error,
            RuntimeError,
            OSError,
            AssertionError,
        ):
            return "invalid", actual
    return "different", actual
