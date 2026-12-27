"""Decode only the selected graphic layers and apply the Russian lettering."""

import struct
import subprocess
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

from siglus_ssu import g00


def extract(game, raw, job):
    stem, ids = job
    file = game / "g00" / (stem + ".g00")
    cache = {}
    for i in ids:
        img, _ = g00._decode_g00_main_layer(file, i, cache, True)
        img.save(raw / (stem + f"_cut{i:03}.png"), compress_level=2)
    return stem


def calendar_frames(data):
    # Add two transparent text layers of the existing calendar size.
    w, h, n, start, raw, cuts = g00._type2_unp_and_cuts(data)
    assert (w, h, n, len(cuts)) == (162, 438, 2, 2)
    hdr = struct.pack("<BHHI", 2, w, h * 2, 4)
    blocks = bytearray(struct.pack("<I", 4) + bytes(32))
    for i, (_, a, size) in enumerate(cuts * 2):
        y = i * 219
        hdr += struct.pack("<6i", 0, y, w - 1, y + 218, 0, 0)
        struct.pack_into("<II", blocks, 4 + i * 8, len(blocks), size)
        blocks.extend(raw[a : a + size])
    return hdr + g00.lzss_pack(bytes(blocks), suppress_empty_tail_group=True)


def pack(source, new, out, stem):
    src = (source / (stem + ".g00")).read_bytes()
    if stem.lower() == "__sys_map_day01":
        src = calendar_frames(src)
    images = sorted(new.glob(stem + "_cut???.png"))
    entries = [(img, int(img.stem[-3:]) if src[0] == 2 else None) for img in images]
    report = {}
    if src[0] == 1:
        packed = g00._build_type2_official_g00_from_image(
            images[0], None, lambda path: g00._load_image_bgra(Path(path))
        )
    else:
        packed = g00._apply_updates_to_g00(src, entries, None, report)
    if isinstance(packed, tuple):
        packed = packed[0]
    assert packed[1:5] == src[1:5] and (src[0] == 1 or src[0] == packed[0])
    if src[0] == 2:
        offset = 9 + 24 * struct.unpack_from("<I", src, 5)[0]
        assert packed[:offset] == src[:offset]
    dst = out / (stem + ".g00")
    dst.write_bytes(packed)
    return stem


def build(game, work, stage, cuts, targets, renderer, ru):
    raw = work / "ui"
    new = work / "rendered"
    out = stage / "g00"
    raw.mkdir()
    out.mkdir()
    with ThreadPoolExecutor(5) as pool:
        list(pool.map(lambda job: extract(game, raw, job), cuts.items()))
        subprocess.run([str(renderer), str(ru)], check=True)
        expected = {f"{name}_cut{i:03}".lower() for name in targets for i in cuts[name]}
        expected.update({"__sys_map_day01_cut002", "__sys_map_day01_cut003"})
        generated = {f.stem.lower() for f in new.glob("*.png")}
        if expected != generated:
            raise ValueError(sorted(expected ^ generated))
        list(pool.map(lambda stem: pack(game / "g00", new, out, stem), targets))
    print(f"Графика проверена. Файлов — {len(targets)}, слоёв — {len(generated)}.")
