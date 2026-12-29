# -*- coding: utf-8 -*-
"""Try decrypting 捞火锅啊 FoodData with recovered key fragments."""

from __future__ import annotations

import base64
import hashlib
import hmac
import json
import os
import zlib

from Crypto.Cipher import AES
from Crypto.Util.Padding import unpad

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-assets", "TextAsset", "FoodData.txt")
MARKER = "§灶签·7§"
FOOTER = "__锅签_714c__"
PARTS = [
    bytes.fromhex("3a99aa6ab2c6935c780fec2e4dfacbc784743c3e576157e8"),
    bytes.fromhex("6068e3ae0628c0e36d72f1567980f8ca34e99d50783a8c5c"),
    bytes.fromhex("a92c0ab8b29b84ea6bbe2d2ea957be876c45463ec6109ce9"),
]


def payload_of(obj: dict) -> bytes:
    text = obj["__锅芯__"].replace(MARKER, "")
    pad = (-len(text)) % 4
    return base64.b64decode(text + ("=" * pad))


def looks_plain(data: bytes) -> str | None:
    for candidate in (data,):
        try:
            text = candidate.decode("utf-8")
        except UnicodeDecodeError:
            text = None
        if text and (text[:1] in "{[\"0123456789tfn-" or "id" in text[:40].lower()):
            return text[:200]
        try:
            inflated = zlib.decompress(candidate)
            return "zlib:" + inflated[:200].decode("utf-8", "replace")
        except Exception:
            pass
        try:
            inflated = zlib.decompress(candidate, -15)
            return "rawdeflate:" + inflated[:200].decode("utf-8", "replace")
        except Exception:
            pass
    return None


def try_aes(key: bytes, iv: bytes, blob: bytes) -> bytes | None:
    if len(key) not in (16, 24, 32) or len(iv) != 16 or len(blob) % 16:
        return None
    try:
        pt = AES.new(key, AES.MODE_CBC, iv).decrypt(blob)
        return unpad(pt, 16)
    except Exception:
        return None


def main() -> int:
    doc = json.loads(open(SRC, encoding="utf-8").read())
    footer = doc[FOOTER]
    iv = base64.b64decode(footer["i"])
    print("iv", iv.hex(), "n", footer["n"], "h", footer["h"])
    records = [(k, v) for k, v in doc.items() if k != FOOTER]
    print("records", len(records), "decoy", sum(1 for _, v in records if "__不入锅__" in v))
    sample_key, sample = next((k, v) for k, v in records if "__不入锅__" not in v)
    blob = payload_of(sample)
    print("sample", sample_key, "cipher", len(blob), "order", sample["__炊序__"])

    keys = []
    concat = b"".join(PARTS)
    keys.append(("concat32", concat[:32]))
    keys.append(("concat16", concat[:16]))
    keys.append(("sha256concat", hashlib.sha256(concat).digest()))
    keys.append(("md5concat", hashlib.md5(concat).digest()))
    keys.append(("sha256hex", hashlib.sha256(concat.hex().encode()).digest()))
    for i, part in enumerate(PARTS):
        keys.append((f"part{i}16", part[:16]))
        keys.append((f"part{i}sha", hashlib.sha256(part).digest()))
        keys.append((f"part{i}md5", hashlib.md5(part).digest()))
        keys.append((f"part{i}hex16", part.hex()[:16].encode()))
        keys.append((f"part{i}hex32", part.hex()[:32].encode()))
    x = bytearray(24)
    for part in PARTS:
        for i, b in enumerate(part):
            x[i] ^= b
    keys.append(("xor24", bytes(x)))
    keys.append(("xor16", bytes(x[:16])))
    keys.append(("xor_sha", hashlib.sha256(bytes(x)).digest()))
    keys.append(("p0p1", PARTS[0][:16] + PARTS[1][:16]))
    keys.append(("p1p2", PARTS[1][:16] + PARTS[2][:16]))
    keys.append(("p0p2", PARTS[0][:16] + PARTS[2][:16]))
    keys.append(("hmac_p0", hmac.new(PARTS[0], b"FoodData", hashlib.sha256).digest()))
    keys.append(("hmac_all", hmac.new(concat, b"FoodData", hashlib.sha256).digest()))
    keys.append(("pbkdf2", hashlib.pbkdf2_hmac("sha1", concat, b"saltiest", 1000, 32)))
    keys.append(("sha256_marker", hashlib.sha256(MARKER.encode()).digest()))
    keys.append(("utf8_part0", PARTS[0].hex().encode()[:32]))

    hits = 0
    for name, key in keys:
        pt = try_aes(key, iv, blob)
        if pt is None:
            # maybe not padded / extra header
            if len(key) in (16, 24, 32) and len(blob) % 16 == 0:
                raw = AES.new(key, AES.MODE_CBC, iv).decrypt(blob)
                hint = looks_plain(raw)
                if hint:
                    print("RAW HIT", name, hint)
                    hits += 1
            continue
        hint = looks_plain(pt)
        print("UNPAD", name, pt[:80], hint)
        if hint:
            hits += 1
    print("hits", hits)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
