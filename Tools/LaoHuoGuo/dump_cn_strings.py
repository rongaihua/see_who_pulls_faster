# -*- coding: utf-8 -*-
"""Extract UTF-8 CJK strings from 捞火锅啊 metadata."""

from __future__ import annotations

import os
import re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
META = os.path.join(ROOT, "Art", "LaoHuoGuo", "data", "Il2CppData", "Metadata", "global-metadata.dat")
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "cn_strings.txt")

CJK = re.compile(rb"(?:[\x20-\x7e]|[\xc2-\xf4][\x80-\xbf]+){4,}")


def main() -> int:
    blob = open(META, "rb").read()
    found = []
    seen = set()
    for m in CJK.finditer(blob):
        raw = m.group()
        try:
            text = raw.decode("utf-8")
        except UnicodeDecodeError:
            continue
        if not any("\u4e00" <= ch <= "\u9fff" for ch in text):
            continue
        if text in seen:
            continue
        seen.add(text)
        found.append(text)
    with open(OUT, "w", encoding="utf-8") as f:
        for text in found:
            f.write(text.replace("\n", "\\n") + "\n")
    print("wrote", len(found), OUT)
    keys = ("锅", "灶", "炊", "签", "Cipher", "AES", "Key", "hmac", "HMAC")
    for text in found:
        if any(k in text for k in keys):
            print(text[:200])
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
