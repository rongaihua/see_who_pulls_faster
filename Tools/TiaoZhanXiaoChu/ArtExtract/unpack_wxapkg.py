#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""解密并解开《挑战消除》的 wxapkg（PC 微信 V1MMWX 格式）。"""

import hashlib
import os
import sys

from Crypto.Cipher import AES

APPID = "wx5ec96ed7ce300187"
MAGIC = b"V1MMWX"
SALT = b"saltiest"
IV = b"the iv: 16 bytes"


def decrypt(data: bytes) -> bytes:
    if data[:6] != MAGIC:
        return data
    key = hashlib.pbkdf2_hmac("sha1", APPID.encode(), SALT, 1000, 32)
    head = AES.new(key, AES.MODE_CBC, IV).decrypt(data[6:6 + 1024])
    xor_key = ord(APPID[-2])
    # 原文前 1023 字节走 AES（第 1024 字节是 PKCS7 填充），其余按字节 XOR
    return head[:1023] + bytes(b ^ xor_key for b in data[6 + 1024:])


def parse_entries(blob: bytes):
    """返回 (entries, header_size)。兼容 14 字节标准头和 18 字节分包头。"""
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
            return entries, header_size
    raise ValueError("cannot parse wxapkg header")


def unpack(path: str, out_root: str) -> int:
    blob = decrypt(open(path, "rb").read())
    entries, header_size = parse_entries(blob)
    count = 0
    for name, offset, size in entries:
        rel = name.lstrip("/\\")
        if not rel or rel.endswith("/"):
            continue
        target = os.path.join(out_root, rel.replace("/", os.sep))
        os.makedirs(os.path.dirname(target), exist_ok=True)
        with open(target, "wb") as f:
            f.write(blob[offset:offset + size])
        count += 1
    return count


def main() -> int:
    if len(sys.argv) < 3:
        print(__doc__)
        print("用法: python unpack_wxapkg.py <packages 目录> <输出目录>")
        return 1
    packages_dir, out_root = sys.argv[1], sys.argv[2]
    total = 0
    for dirpath, _dirnames, filenames in os.walk(packages_dir):
        for filename in sorted(filenames):
            if not filename.endswith(".wxapkg"):
                continue
            path = os.path.join(dirpath, filename)
            rel_dir = os.path.relpath(dirpath, packages_dir)
            out_dir = os.path.join(out_root, rel_dir)
            try:
                n = unpack(path, out_dir)
                print("%-70s %3d files" % (os.path.relpath(path, packages_dir), n))
                total += n
            except Exception as exc:
                print("FAIL %s: %s" % (os.path.relpath(path, packages_dir), exc))
    print("共解出 %d 个文件 -> %s" % (total, out_root))
    return 0


if __name__ == "__main__":
    sys.exit(main())
