# -*- coding: utf-8 -*-
"""Dump IL2CPP v32 string literals from 捞火锅啊 metadata."""

from __future__ import annotations

import os
import struct

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
META = os.path.join(ROOT, "Art", "LaoHuoGuo", "data", "Il2CppData", "Metadata", "global-metadata.dat")
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "string_literals.txt")


def main() -> int:
    blob = open(META, "rb").read()
    magic, version = struct.unpack_from("<II", blob, 0)
    if magic != 0xFAB11BAF:
        raise SystemExit("bad magic")
    lit_off, lit_size, data_off, data_size = struct.unpack_from("<IIII", blob, 8)
    print("version", version, "literals", lit_off, lit_size, "data", data_off, data_size)
    count = lit_size // 8
    lines = []
    for i in range(count):
        length, index = struct.unpack_from("<II", blob, lit_off + i * 8)
        start = data_off + index
        raw = blob[start : start + length]
        try:
            text = raw.decode("utf-8")
        except UnicodeDecodeError:
            text = raw.decode("utf-8", "replace")
        lines.append(text)
    with open(OUT, "w", encoding="utf-8") as f:
        for text in lines:
            f.write(text.replace("\r", "\\r").replace("\n", "\\n") + "\n")
    print("wrote", len(lines), OUT)
    keys = ("锅", "灶", "炊", "Cipher", "AES", "Key", "Food", "Level", "Plate", "Order")
    print("---- interesting ----")
    for text in lines:
        if any(k in text for k in keys) and len(text) < 160:
            print(text)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
