# -*- coding: utf-8 -*-
"""解密并解开《捞火锅啊》的 wxapkg（PC 微信 V1MMWX 格式）。"""

from __future__ import annotations

import hashlib
import os

from Crypto.Cipher import AES

APPID = "wx427f355f753d30c9"
MAGIC = b"V1MMWX"
SALT = b"saltiest"
IV = b"the iv: 16 bytes"
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
PKG_DIR = os.path.join(ROOT, "Art", "LaoHuoGuo", "packages", APPID, "10")
OUT_ROOT = os.path.join(ROOT, "Art", "LaoHuoGuo", "unpacked")


def decrypt(data: bytes) -> bytes:
    if data[:6] != MAGIC:
        return data
    key = hashlib.pbkdf2_hmac("sha1", APPID.encode(), SALT, 1000, 32)
    head = AES.new(key, AES.MODE_CBC, IV).decrypt(data[6:6 + 1024])
    xor_key = ord(APPID[-2])
    return head[:1023] + bytes(b ^ xor_key for b in data[6 + 1024:])


def parse_entries(blob: bytes):
    if blob[0] != 0xBE:
        raise ValueError("not wxapkg")
    total = len(blob)
    for header_size in (14, 18):
        count = int.from_bytes(blob[header_size - 4:header_size], "big")
        if not (0 < count < 100000):
            continue
        pos = header_size
        entries = []
        ok = True
        for _ in range(count):
            if pos + 4 > total:
                ok = False
                break
            name_len = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            if name_len <= 0 or name_len > 4096 or pos + name_len + 8 > total:
                ok = False
                break
            name = blob[pos:pos + name_len].decode("utf-8", "replace")
            pos += name_len
            offset = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            size = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            if offset + size > total:
                ok = False
                break
            entries.append((name, offset, size))
        if ok and entries:
            return entries
    raise ValueError("cannot parse wxapkg header")


def main() -> int:
    if not os.path.isdir(PKG_DIR):
        raise SystemExit("missing packages: " + PKG_DIR)
    os.makedirs(OUT_ROOT, exist_ok=True)
    total = 0
    for name in sorted(os.listdir(PKG_DIR)):
        if not name.endswith(".wxapkg"):
            continue
        path = os.path.join(PKG_DIR, name)
        blob = decrypt(open(path, "rb").read())
        print("PKG", name, "decrypted", len(blob), "head", blob[:8])
        entries = parse_entries(blob)
        print("  files", len(entries))
        for rel, offset, size in entries:
            print("   ", rel, size)
            rel2 = rel.lstrip("/\\")
            if not rel2 or rel2.endswith("/"):
                continue
            target = os.path.join(OUT_ROOT, rel2.replace("/", os.sep))
            os.makedirs(os.path.dirname(target), exist_ok=True)
            with open(target, "wb") as f:
                f.write(blob[offset:offset + size])
            total += 1
    print("unpacked", total)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
