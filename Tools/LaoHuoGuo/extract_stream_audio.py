# -*- coding: utf-8 -*-
"""Pull streamed AudioClip bytes out of the scene bundle resource."""

from __future__ import annotations

import os

import UnityPy

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
BUNDLE = os.path.join(
    ROOT,
    "Art",
    "LaoHuoGuo",
    "local",
    "wx427f355f753d30c9",
    "usr",
    "__GAME_FILE_CACHE",
    "RegularGame",
    "regular-scene_ae1fda23464168bc0a9cef8ce818a870.bundle",
)
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-scene", "AudioClip")


def main() -> int:
    os.makedirs(OUT, exist_ok=True)
    env = UnityPy.load(BUNDLE)
    resource = None
    bundle = next(iter(env.files.values()))
    for name, inner in bundle.files.items():
        if name.endswith(".resource"):
            resource = inner
            break
    if resource is None:
        raise SystemExit("no resource")
    blob = resource.read() if hasattr(resource, "read") else bytes(resource.view)
    if hasattr(resource, "bytes"):
        blob = resource.bytes
    # EndianBinaryReader
    if not isinstance(blob, (bytes, bytearray)):
        resource.Position = 0
        blob = resource.read_bytes(resource.Length)
    print("resource", len(blob))
    for obj in env.objects:
        if obj.type.name != "AudioClip":
            continue
        data = obj.read()
        samples = data.samples or {}
        if samples:
            continue
        res = data.m_Resource
        chunk = blob[res.m_Offset : res.m_Offset + res.m_Size]
        ext = ".m4a" if chunk[4:8] == b"ftyp" else ".bin"
        dest = os.path.join(OUT, data.m_Name + ext)
        with open(dest, "wb") as f:
            f.write(chunk)
        print("wrote", data.m_Name, len(chunk), ext, chunk[:12])
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
