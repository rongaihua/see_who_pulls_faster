# -*- coding: utf-8 -*-
"""Retry 捞火锅啊 config decrypt without PKCS7 assumption."""

from __future__ import annotations

import base64
import hashlib
import json
import os
import zlib

from Crypto.Cipher import AES

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-assets", "TextAsset", "FoodData.txt")
MARKER = "§灶签·7§"
FOOTER = "__锅签_714c__"
PARTS_HEX = [
    "3a99aa6ab2c6935c780fec2e4dfacbc784743c3e576157e8",
    "6068e3ae0628c0e36d72f1567980f8ca34e99d50783a8c5c",
    "a92c0ab8b29b84ea6bbe2d2ea957be876c45463ec6109ce9",
]
PARTS = [bytes.fromhex(x) for x in PARTS_HEX]


def payload_of(obj: dict) -> bytes:
    text = obj["__锅芯__"].replace(MARKER, "")
    pad = (-len(text)) % 4
    return base64.b64decode(text + ("=" * pad))


def score(data: bytes) -> str | None:
    sample = data[:80]
    if sample.startswith(b"{") or sample.startswith(b"[") or sample.startswith(b'"'):
        try:
            return data.split(b"\x00", 1)[0][:180].decode("utf-8")
        except UnicodeDecodeError:
            return None
    for wbits in (zlib.MAX_WBITS, -15, zlib.MAX_WBITS | 16):
        try:
            out = zlib.decompress(data, wbits)
            if out[:1] in (b"{", b"[", b'"'):
                return "z:" + out[:180].decode("utf-8", "replace")
        except Exception:
            pass
    # take prefix without padding zeros
    trimmed = data.rstrip(b"\x00")
    if trimmed[:1] in (b"{", b"[") :
        try:
            return trimmed[:180].decode("utf-8")
        except UnicodeDecodeError:
            return None
    return None


def keys():
    concat = b"".join(PARTS)
    out = []
    out.append(("sha256concat", hashlib.sha256(concat).digest()))
    out.append(("sha256hex", hashlib.sha256("".join(PARTS_HEX).encode()).digest()))
    out.append(("md5concat", hashlib.md5(concat).digest()))
    out.append(("p0_16", PARTS[0][:16]))
    out.append(("p1_16", PARTS[1][:16]))
    out.append(("p2_16", PARTS[2][:16]))
    out.append(("p0p1", PARTS[0][:16] + PARTS[1][:16]))
    out.append(("hex0_32", PARTS_HEX[0][:32].encode()))
    out.append(("hex1_32", PARTS_HEX[1][:32].encode()))
    out.append(("hex2_32", PARTS_HEX[2][:32].encode()))
    out.append(("hex0_16", PARTS_HEX[0][:16].encode()))
    out.append(("marker_sha", hashlib.sha256(MARKER.encode()).digest()))
    out.append(("sha_p0", hashlib.sha256(PARTS[0]).digest()))
    out.append(("sha_p1", hashlib.sha256(PARTS[1]).digest()))
    out.append(("sha_p2", hashlib.sha256(PARTS[2]).digest()))
    x = bytes(a ^ b ^ c for a, b, c in zip(PARTS[0], PARTS[1], PARTS[2]))
    out.append(("xor16", x[:16]))
    out.append(("xor_sha", hashlib.sha256(x).digest()))
    # utf8 of hex as 24-char? skip
    out.append(("part0_24_sha", hashlib.sha256(PARTS_HEX[0].encode()).digest()))
    return out


def main() -> int:
    doc = json.loads(open(SRC, encoding="utf-8").read())
    footer = doc[FOOTER]
    iv = base64.b64decode(footer["i"])
    recs = [(k, v) for k, v in doc.items() if k != FOOTER and "__不入锅__" not in v]
    recs.sort(key=lambda kv: kv[1]["__炊序__"])
    key, obj = recs[0]
    blob = payload_of(obj)
    n = obj["__炊序__"]
    print("sample", key, "plainlen?", n, "cipher", len(blob), "iv", iv.hex())

    hits = 0
    for name, k in keys():
        if len(k) not in (16, 24, 32):
            continue
        trials = []
        if len(blob) % 16 == 0:
            trials.append(("cbc_iv", AES.new(k, AES.MODE_CBC, iv).decrypt(blob)))
            trials.append(("ecb", AES.new(k, AES.MODE_ECB).decrypt(blob)))
            if len(blob) > 16:
                trials.append(("cbc_head", AES.new(k, AES.MODE_CBC, blob[:16]).decrypt(blob[16:])))
        for tname, pt in trials:
            hint = score(pt) or score(pt[:n]) or score(pt[:n] + b"\x00")
            if hint:
                print("HIT", name, tname, hint)
                hits += 1
            else:
                # print a couple of near misses for sha keys
                if name.startswith("sha") and tname == "cbc_iv":
                    print("miss", name, pt[:24])
    print("hits", hits)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
