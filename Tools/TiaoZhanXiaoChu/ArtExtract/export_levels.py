#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把《挑战消除》的关卡 JSON 导成一个二进制包，供 Unity 运行时读取。

用法：
    python export_levels.py <解包后的 22 目录> <缓存 local 目录> <工程 Assets 目录>

包格式（小端）：
    magic  "TZXC"
    ver    u8
    paletteCount u8, paletteCount * RGB
    levelCount u16
    level:
      id u16, w u8, h u8
      cells w*h  (颜色索引 0..47，255 = 空)
      colCount u8
      col: boxCount u8
        box: color u8, capacity u8, flags u8, linkGroup u8
"""

import glob
import json
import os
import struct
import sys

PALETTE_FALLBACK = {
    11: (128, 128, 128), 16: (128, 128, 128), 41: (128, 128, 128), 45: (128, 128, 128),
}


def load_levels(packages_root, cache_root):
    levels = {}
    sources = [
        os.path.join(packages_root, r"packages\first-level\resources\ant\levels\*.json"),
        os.path.join(packages_root, r"packages\ant-level-fallback-01-25\resources\ant\fallback\levels\*.json"),
        os.path.join(packages_root, r"packages\ant-level-fallback-26-50\resources\ant\fallback\levels\*.json"),
        os.path.join(cache_root, r"usr\layaCache\0\*.json"),
        os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(cache_root))), "remote_levels", "*.json"),
    ]
    for pattern in sources:
        for path in glob.glob(pattern):
            try:
                d = json.load(open(path, encoding="utf-8"))
            except Exception:
                continue
            if not isinstance(d, dict) or "data" not in d or "levelNumber" not in d:
                continue
            # 后读的（缓存里的线上关卡）覆盖前面的 fallback
            levels[int(d["levelNumber"])] = d
    return levels


def load_palette(path):
    palette = dict(PALETTE_FALLBACK)
    if os.path.exists(path):
        raw = json.load(open(path, encoding="utf-8"))
        for key, value in raw.items():
            palette[int(key)] = tuple(value["rgb"])
    else:
        print("WARN palette.json not found:", path)
    return [palette.get(i, (128, 128, 128)) for i in range(48)]


def reference_index(reference):
    # "b_<column>_<row>"
    parts = reference.split("_")
    return int(parts[1]), int(parts[2])


def build_level(record):
    data = record["data"]
    width = int(data["grid"]["x"])
    height = int(data["grid"]["y"])
    cells = [255] * (width * height)
    for x, column in enumerate(data["itemColumns"]):
        for y, item in enumerate(column["items"]):
            color = int(item["color"])
            if color >= 0:
                cells[y * width + x] = color

    hidden = set()
    for item in data.get("hiddens", []):
        hidden.add(reference_index(item["reference"]))

    link_groups = {}
    for item in data.get("linkeds", []):
        group = int(float(item["groupID"]))
        link_groups[reference_index(item["reference"])] = group

    columns = []
    for column in data["boxColumns"]:
        boxes = []
        for box in column["boxes"]:
            boxes.append((int(box["color"]), int(box["capacity"]), int(box.get("kind", "normal") == "normal")))
        columns.append(boxes)

    # 校验容量和砖块数
    total_capacity = sum(cap for column in columns for (_c, cap, _n) in column)
    total_bricks = sum(1 for c in cells if c != 255)
    if total_capacity != total_bricks:
        print("WARN level %d capacity %d != bricks %d" % (record["levelNumber"], total_capacity, total_bricks))

    return {
        "id": int(record["levelNumber"]),
        "w": width,
        "h": height,
        "cells": cells,
        "columns": columns,
        "hidden": hidden,
        "linkGroups": link_groups,
    }


def write_pack(levels, palette, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    out = bytearray()
    out += b"TZXC"
    out += struct.pack("<B", 1)
    out += struct.pack("<B", len(palette))
    for r, g, b in palette:
        out += bytes((r, g, b))
    out += struct.pack("<H", len(levels))
    for level in levels:
        out += struct.pack("<HBB", level["id"], level["w"], level["h"])
        out += bytes(level["cells"])
        out += struct.pack("<B", len(level["columns"]))
        for column_index, column in enumerate(level["columns"]):
            out += struct.pack("<B", len(column))
            for row_index, (color, capacity, normal) in enumerate(column):
                flags = 0 if normal else 2
                if (column_index, row_index) in level["hidden"]:
                    flags |= 1
                group = level["linkGroups"].get((column_index, row_index), 0)
                out += bytes((color & 0xFF, capacity & 0xFF, flags, group & 0xFF))
    open(path, "wb").write(out)
    return len(out)


def main():
    if len(sys.argv) < 4:
        print(__doc__)
        return 1
    packages_root, cache_root, assets_dir = sys.argv[1], sys.argv[2], sys.argv[3]
    palette = load_palette(os.path.join(os.path.dirname(os.path.abspath(__file__)), "palette.json"))
    levels = load_levels(packages_root, cache_root)
    built = [build_level(levels[n]) for n in sorted(levels)]
    out_path = os.path.join(assets_dir, "Games", "TiaoZhanXiaoChu", "Res", "Levels.bytes")
    size = write_pack(built, palette, out_path)
    # 构建时 Resources 里的副本负责兜底（Res/ 走 ResMgr，打包后读不到）
    res_path = os.path.join(assets_dir, "Games", "TiaoZhanXiaoChu", "Resources", "Tzxc", "Levels.bytes")
    write_pack(built, palette, res_path)
    print("levels %d -> %s + %s (%.1f KB)" % (len(built), out_path, res_path, size / 1024.0))
    return 0


if __name__ == "__main__":
    sys.exit(main())
