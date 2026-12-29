# -*- coding: utf-8 -*-
"""Dump readable strings from IL2CPP metadata and Unity data."""

from __future__ import annotations

import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
META = os.path.join(ROOT, "Art", "LaoHuoGuo", "data", "Il2CppData", "Metadata", "global-metadata.dat")
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "metadata_strings.txt")


def extract(blob: bytes, min_len: int = 4):
    # utf-8 / ascii
    ascii_hits = re.findall(rb"[\x20-\x7e]{%d,}" % min_len, blob)
    # utf-16le ascii-range
    utf16 = re.findall((rb"(?:[\x20-\x7e]\x00){%d,}" % min_len), blob)
    texts = []
    for h in ascii_hits:
        texts.append(h.decode("ascii"))
    for h in utf16:
        texts.append(h.decode("utf-16le"))
    # utf-8 chinese
    for m in re.finditer(rb"(?:[\xE4-\xE9][\x80-\xBF]{2}){2,}", blob):
        try:
            texts.append(m.group().decode("utf-8"))
        except UnicodeDecodeError:
            pass
    return texts


def main() -> int:
    blob = open(META, "rb").read()
    print("meta", len(blob), blob[:16])
    texts = extract(blob, 4)
    # unique preserve order
    seen = set()
    uniq = []
    for t in texts:
        if t not in seen:
            seen.add(t)
            uniq.append(t)
    with open(OUT, "w", encoding="utf-8") as f:
        for t in uniq:
            f.write(t + "\n")
    print("strings", len(uniq), "->", OUT)
    keys = (
        "Level",
        "Order",
        "Plate",
        "Pot",
        "Food",
        "Hotpot",
        "Huo",
        "Dish",
        "Slot",
        "Prop",
        "Item",
        "Guest",
        "Soup",
        "Clear",
        "Refresh",
        "AddPlate",
        "捞",
        "锅",
        "盘",
        "订单",
        "食材",
    )
    print("---- interesting ----")
    for t in uniq:
        if any(k.lower() in t.lower() if k.isascii() else k in t for k in keys):
            if len(t) < 120:
                print(t)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
