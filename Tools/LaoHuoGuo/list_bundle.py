# -*- coding: utf-8 -*-
"""List named objects in one Unity bundle."""

from __future__ import annotations

import sys
from collections import Counter

import UnityPy


def main() -> int:
    path = sys.argv[1]
    print("load", path, flush=True)
    env = UnityPy.load(path)
    print("objects", len(env.objects), flush=True)
    counts = Counter(o.type.name for o in env.objects)
    for k, v in sorted(counts.items()):
        print(" ", k, v, flush=True)
    print("---- named ----", flush=True)
    for obj in env.objects:
        name = None
        try:
            data = obj.read()
            name = getattr(data, "name", None) or getattr(data, "m_Name", None)
        except Exception as e:
            print(" ERR", obj.type.name, obj.path_id, type(e).__name__, str(e)[:80], flush=True)
            continue
        if name:
            print(" ", obj.type.name, name, flush=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
