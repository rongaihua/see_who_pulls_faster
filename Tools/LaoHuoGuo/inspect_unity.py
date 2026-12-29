# -*- coding: utf-8 -*-
"""Inspect Tuanjie web data and Unity bundles for 捞火锅啊."""

from __future__ import annotations

import os
import struct
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CACHE = os.path.join(
    ROOT,
    "Art",
    "LaoHuoGuo",
    "local",
    "wx427f355f753d30c9",
    "usr",
    "__GAME_FILE_CACHE",
)
DATA = os.path.join(CACHE, "1e77100a5b3d8976.webgl.data.unityweb.bin")
ASSETS = os.path.join(CACHE, "RegularGame", "regular-assets_13dd3bba264023765856b45de7b6446f.bundle")
SCENE = os.path.join(CACHE, "RegularGame", "regular-scene_ae1fda23464168bc0a9cef8ce818a870.bundle")
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted")


def dump_header(path: str) -> None:
    data = open(path, "rb").read(256)
    print("FILE", path, "size", os.path.getsize(path))
    print("HEAD", data[:64])
    print("HEX", data[:64].hex())


def try_parse_tuanjie(path: str) -> None:
    blob = open(path, "rb").read()
    magic = b"TuanjieWebData1.0\x00"
    if not blob.startswith(magic) and not blob.startswith(b"UnityWebData1.0\x00"):
        print("unknown magic", blob[:32])
        return
    # UnityWebData1.0: magic, then header size uint32, then entries
    # After magic (16 or 18 bytes?) dump next ints
    print("magic ok, first 80 bytes:")
    print(blob[:80])
    # try UnityWebData layout: after null-terminated magic
    z = blob.find(b"\x00")
    pos = z + 1
    header_size = struct.unpack_from("<I", blob, pos)[0]
    print("after magic pos", pos, "u32", header_size)
    pos2 = pos + 4
    print("next u32s", [struct.unpack_from("<I", blob, pos2 + i * 4)[0] for i in range(8)])


def list_unity(path: str) -> None:
    import UnityPy

    env = UnityPy.load(path)
    counts = {}
    names = []
    for obj in env.objects:
        t = obj.type.name
        counts[t] = counts.get(t, 0) + 1
        try:
            data = obj.read()
            name = getattr(data, "name", None) or getattr(data, "m_Name", None)
        except Exception as e:
            name = "ERR:" + str(e)[:80]
        if name:
            names.append((t, name, obj.path_id))
    print("====", os.path.basename(path), "====")
    for k in sorted(counts):
        print(" ", k, counts[k])
    print(" named", len(names))
    for t, name, pid in names[:400]:
        print("  ", t, name, pid)
    if len(names) > 400:
        print("  ...", len(names) - 400, "more")


def main() -> int:
    dump_header(DATA)
    try_parse_tuanjie(DATA)
    dump_header(ASSETS)
    dump_header(SCENE)
    for p in (DATA, ASSETS, SCENE):
        try:
            list_unity(p)
        except Exception as e:
            print("UnityPy failed", p, type(e), e)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
