"""Splice the new string table into existing LZSS streams when possible."""

import struct

from siglus_ssu import native_ops, pck


def compressed_prefix(frame, limit):
    # Return the last complete group of eight tokens before the changed data.
    # The following group can be packed independently with an empty dictionary.
    pos, raw = 8, 0
    while raw < limit:
        group, start = pos, raw
        control = frame[pos]
        pos += 1
        for bit in range(8):
            if control & (1 << bit):
                pos += 1
                raw += 1
            else:
                raw += 2 + (frame[pos] & 15)
                pos += 2
            if raw > limit:
                return group, start
    return pos, raw


def repack(original, data, table):
    frame = bytearray(original)
    native_ops.xor_cycle_inplace(frame, pck.C.EASY_ANGOU_CODE)
    assert pck.looks_like_lzss(frame, packed_size=len(original))
    source = native_ops.lzss_unpack(bytes(frame), require_complete=True)
    if source[:table] != data[:table]:
        table = next(i for i, (a, b) in enumerate(zip(source, data)) if a != b)
    packed, keep = compressed_prefix(frame, table)
    suffix = native_ops.lzss_pack(data[keep:], suppress_empty_tail_group=True)
    result = frame[:packed] + suffix[8:]
    struct.pack_into("<II", result, 0, len(result), len(data))
    native_ops.xor_cycle_inplace(result, pck.C.EASY_ANGOU_CODE)
    assert result[8:packed] == original[8:packed]
    return bytes(result)
