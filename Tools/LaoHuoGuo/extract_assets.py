# -*- coding: utf-8 -*-
"""Extract text, sprites, textures, audio and fonts from 捞火锅啊 bundles."""

from __future__ import annotations

import os
import sys

import UnityPy

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CACHE = os.path.join(
    ROOT,
    "Art",
    "LaoHuoGuo",
    "local",
    "wx427f355f753d30c9",
    "usr",
    "__GAME_FILE_CACHE",
    "RegularGame",
)
BUNDLES = [
    os.path.join(CACHE, "regular-assets_13dd3bba264023765856b45de7b6446f.bundle"),
    os.path.join(CACHE, "regular-scene_ae1fda23464168bc0a9cef8ce818a870.bundle"),
]
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted")


def safe_name(name: str) -> str:
    bad = '<>:"/\\|?*'
    out = "".join("_" if c in bad else c for c in name).strip()
    return out or "unnamed"


def export_bundle(path: str) -> None:
    tag = os.path.splitext(os.path.basename(path))[0].split("_")[0]
    env = UnityPy.load(path)
    counts = {"TextAsset": 0, "Sprite": 0, "Texture2D": 0, "AudioClip": 0, "Font": 0}
    for obj in env.objects:
        t = obj.type.name
        if t not in counts:
            continue
        try:
            data = obj.read()
        except Exception as e:
            print("read fail", t, obj.path_id, e)
            continue
        name = safe_name(getattr(data, "name", None) or getattr(data, "m_Name", None) or str(obj.path_id))
        folder = os.path.join(OUT, tag, t)
        os.makedirs(folder, exist_ok=True)
        if t == "TextAsset":
            raw = getattr(data, "m_Script", None)
            if raw is None:
                raw = getattr(data, "script", b"")
            if isinstance(raw, str):
                raw = raw.encode("utf-8")
            dest = os.path.join(folder, name + ".txt")
            # keep unique
            if os.path.exists(dest):
                dest = os.path.join(folder, name + "_" + str(obj.path_id) + ".txt")
            with open(dest, "wb") as f:
                f.write(raw if isinstance(raw, (bytes, bytearray)) else bytes(raw))
            counts[t] += 1
        elif t == "Sprite":
            dest = os.path.join(folder, name + ".png")
            if os.path.exists(dest):
                dest = os.path.join(folder, name + "_" + str(obj.path_id) + ".png")
            try:
                data.image.save(dest)
                counts[t] += 1
            except Exception as e:
                print("sprite fail", name, e)
        elif t == "Texture2D":
            dest = os.path.join(folder, name + ".png")
            if os.path.exists(dest):
                dest = os.path.join(folder, name + "_" + str(obj.path_id) + ".png")
            try:
                data.image.save(dest)
                counts[t] += 1
            except Exception as e:
                print("tex fail", name, e)
        elif t == "AudioClip":
            samples = getattr(data, "samples", None) or {}
            if not samples:
                print("audio empty", name)
                continue
            for sample_name, blob in samples.items():
                ext = os.path.splitext(sample_name)[1] or ".wav"
                dest = os.path.join(folder, safe_name(name) + ext)
                with open(dest, "wb") as f:
                    f.write(blob)
                counts[t] += 1
        elif t == "Font":
            raw = getattr(data, "m_FontData", None)
            if raw:
                dest = os.path.join(folder, name + ".ttf")
                with open(dest, "wb") as f:
                    f.write(bytes(raw))
                counts[t] += 1
    print(tag, counts)


def main() -> int:
    os.makedirs(OUT, exist_ok=True)
    for path in BUNDLES:
        print("extract", path, flush=True)
        export_bundle(path)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
