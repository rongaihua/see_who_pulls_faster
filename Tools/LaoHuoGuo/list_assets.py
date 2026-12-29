# -*- coding: utf-8 -*-
"""List Unity objects in 捞火锅啊 data and bundles."""

from __future__ import annotations

import os
import sys

import UnityPy

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
PATHS = [
    os.path.join(ROOT, "Art", "LaoHuoGuo", "data", "data.tj3d"),
    os.path.join(
        ROOT,
        "Art",
        "LaoHuoGuo",
        "local",
        "wx427f355f753d30c9",
        "usr",
        "__GAME_FILE_CACHE",
        "RegularGame",
        "regular-assets_13dd3bba264023765856b45de7b6446f.bundle",
    ),
    os.path.join(
        ROOT,
        "Art",
        "LaoHuoGuo",
        "local",
        "wx427f355f753d30c9",
        "usr",
        "__GAME_FILE_CACHE",
        "RegularGame",
        "regular-scene_ae1fda23464168bc0a9cef8ce818a870.bundle",
    ),
]


def list_one(path: str) -> None:
    print("====", path, "size", os.path.getsize(path), flush=True)
    env = UnityPy.load(path)
    counts = {}
    named = []
    for obj in env.objects:
        t = obj.type.name
        counts[t] = counts.get(t, 0) + 1
        name = None
        try:
            data = obj.read()
            name = getattr(data, "name", None) or getattr(data, "m_Name", None)
        except Exception as e:
            name = "ERR " + type(e).__name__ + " " + str(e)[:60]
        if name:
            named.append((t, str(name)))
    for k in sorted(counts):
        print(" ", k, counts[k], flush=True)
    print(" named", len(named), flush=True)
    for t, name in named:
        print("  ", t, name, flush=True)


def main() -> int:
    targets = sys.argv[1:] or PATHS
    for path in targets:
        try:
            list_one(path)
        except Exception as e:
            print("FAIL", path, type(e).__name__, e, flush=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
