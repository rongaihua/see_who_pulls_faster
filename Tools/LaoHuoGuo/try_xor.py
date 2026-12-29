# -*- coding: utf-8 -*-
"""Try non-AES transforms on 捞火锅啊 FoodData payloads."""

from __future__ import annotations

import base64
import hashlib
import json
import os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-assets", "TextAsset", "FoodData.txt")
MARKER = "§灶签·7§"
FOOTER = "__锅签_714c__"


def payload_of(obj: dict) -> bytes:
    text = obj["__锅芯__"].replace(MARKER, "")
    pad = (-len(text)) % 4
    return base64.b64decode(text + ("=" * pad))


def show(label: str, data: bytes, n: int) -> None:
    head = data[: max(n, 48)]
    printable = sum(32 <= c < 127 or c in (9, 10, 13) for c in head[:n])
    if printable >= max(8, n // 2) or head[:1] in (b"{", b"[", b'"'):
        print(label, "printable", printable, "/", n, head[:n])


def xor_rep(data: bytes, key: bytes) -> bytes:
    return bytes(data[i] ^ key[i % len(key)] for i in range(len(data)))


def main() -> int:
    doc = json.loads(open(SRC, encoding="utf-8").read())
    recs = [(k, v) for k, v in doc.items() if k != FOOTER and "__不入锅__" not in v]
    recs.sort(key=lambda kv: kv[1]["__炊序__"])
    key, obj = recs[0]
    blob = payload_of(obj)
    n = obj["__炊序__"]
    print("id", key, "n", n, "len", len(blob))
    print("raw head", blob[:32])
    keys = [
        ("id", bytes.fromhex(key)),
        ("id_ascii", key.encode()),
        ("sha_id", hashlib.sha256(key.encode()).digest()),
        ("sha_idb", hashlib.sha256(bytes.fromhex(key)).digest()),
        ("k1", bytes.fromhex("6068e3ae0628c0e36d72f1567980f8ca34e99d50783a8c5c")),
        ("k2", bytes.fromhex("a92c0ab8b29b84ea6bbe2d2ea957be876c45463ec6109ce9")),
        ("k0", bytes.fromhex("3a99aa6ab2c6935c780fec2e4dfacbc784743c3e576157e8")),
        ("marker", MARKER.encode()),
        ("footer_i", base64.b64decode(doc[FOOTER]["i"])),
    ]
    show("raw", blob, n)
    for name, k in keys:
        pt = xor_rep(blob, k)
        show("xor " + name, pt, n)
        show("xor_n " + name, pt[:n], n)
    # subtract
    for name, k in keys:
        pt = bytes((blob[i] - k[i % len(k)]) & 0xFF for i in range(len(blob)))
        show("sub " + name, pt, n)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
