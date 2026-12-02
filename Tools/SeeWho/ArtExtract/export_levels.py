#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把缓存里的原作关卡数据导成工程能读的 JSON。

用法：
    python export_levels.py <zs_game_config.json> <工程 Assets 目录> [起始 id] [结束 id]

原作的关卡结构（levelNCXHCfg）：
    queue  : 这一关所有乘客的颜色（按颜色分组排列）
    bus    : 分波的车队，每个元素是 "颜色_数字" 或 "颜色_数字_特殊类型"，
             数字 / 10 就是这辆车能装几个人（100 -> 10 人，200 -> 20 人）
    road   : 跑道 id，对应 roadNCXHCfg 里的一条环线

跑道的结构（roadNCXHCfg）：
    gate           : 40x40 的跑道格（原作 y 向下）
    loop_path_root : 车沿跑道开的折线，坐标是归一化过的（大体在 -4..4 之间）

导出的盘面固定 20x20：原作 40x40 两格并一格，格子大小 39px 时小人看得清。
跑道画在盘面里面：roadCells 是跑道路面，roadPath 是车的行驶路线；
人都铺在非跑道格里（从盘底往上铺满），车沿 roadPath 边开边拉。
"""

import hashlib
import json
import math
import os
import random
import struct
import sys

# 盘面格数：原作 40x40 并成 20x20
GATE_SIZE = 20
# 原作 gate 的边长
SOURCE_SIZE = 40
# 我们的调色板支持 9 色（第 9 色是棕色），配置里所有关卡的队列最多就是 9 色
MAX_COLORS = 9


def largest_remap(counts):
    """颜色编号压缩成 0..n-1，保持顺序。"""
    colors = sorted(counts)
    return {c: i for i, c in enumerate(colors)}


def parse_bus(entry):
    """把 "颜色_数字[_特殊]" 拆成 (颜色, 容量)。"""
    parts = entry.split("_")
    color = int(parts[0])
    capacity = max(1, int(parts[1]) // 10)
    return color, capacity


def gate_cells(road_cfg):
    """原作 40x40 的 gate 并成 20x20，并把 y 翻成“y=0 在最下面”。"""
    cells = set()
    for point in road_cfg.get("gate") or []:
        x = int(point[0]) // 2
        y = int(point[1]) // 2
        x = max(0, min(GATE_SIZE - 1, x))
        y = max(0, min(GATE_SIZE - 1, GATE_SIZE - 1 - y))
        cells.add((x, y))
    return cells


def gate_bounds(cells):
    xs = [p[0] for p in cells]
    ys = [p[1] for p in cells]
    return min(xs), min(ys), max(xs), max(ys)


def road_path(road_cfg, gate):
    """把原作的 loop_path_root 映射到 gate 的范围内，得到盘面里的行车折线。

    原作坐标大体是 x:-4..4、y:-4.5..4.5，y 向下；gate 是 20x20 的格子坐标、y 向上。
    两边都按自己的包围盒拉满，路的口子（折线两端）就会落在盘面最下面那排。
    """
    raw = road_cfg.get("loop_path_root") or []
    points = [(float(p[0]), float(p[1])) for p in raw if len(p) >= 2]
    if len(points) < 3 or not gate:
        return []

    gx0, gy0, gx1, gy1 = gate_bounds(gate)
    # 左右各留一格：路贴着盘边的话，车会有一半压在盘框外面
    gx0 = max(1, gx0)
    gx1 = min(GATE_SIZE - 2, gx1)
    px = [p[0] for p in points]
    py = [p[1] for p in points]
    px0, px1 = min(px), max(px)
    py0, py1 = min(py), max(py)
    if px1 - px0 < 1e-6 or py1 - py0 < 1e-6:
        return []

    result = []
    for x, y in points:
        nx = (x - px0) / (px1 - px0)
        ny = (py1 - y) / (py1 - py0)
        result.append((
            round(nx * (gx1 - gx0) + gx0, 3),
            round(ny * (gy1 - gy0) + gy0, 3),
        ))
    return result


def rasterize(points, size):
    """把折线铺成格子，保证 4 邻接（斜着走的时候补一个拐角格）。"""
    cells = []
    seen = set()

    def add(cell):
        if cell not in seen and 0 <= cell[0] < size and 0 <= cell[1] < size:
            seen.add(cell)
            cells.append(cell)

    previous = None
    for i in range(len(points) - 1):
        ax, ay = points[i]
        bx, by = points[i + 1]
        length = math.hypot(bx - ax, by - ay)
        steps = max(1, int(math.ceil(length / 0.1)))
        for k in range(steps + 1):
            t = k / steps
            x = ax + (bx - ax) * t
            y = ay + (by - ay) * t
            cell = (int(math.floor(x + 0.5)), int(math.floor(y + 0.5)))
            if previous is not None and cell != previous:
                if cell[0] != previous[0] and cell[1] != previous[1]:
                    # 斜向跨格：补一个拐角，免得路面只靠角点相连
                    add((previous[0], cell[1]))
            add(cell)
            previous = cell

    return cells


def offset_path(points, offset):
    """把折线沿法线平移 offset 格（用来铺两条车道的路面）。"""
    result = []
    for index, (x, y) in enumerate(points):
        if index == 0:
            ax, ay = points[0]
            bx, by = points[1]
        elif index == len(points) - 1:
            ax, ay = points[index - 1]
            bx, by = points[index]
        else:
            ax, ay = points[index - 1]
            bx, by = points[index + 1]

        dx = bx - ax
        dy = by - ay
        length = math.hypot(dx, dy)
        if length < 1e-6:
            result.append((x, y))
            continue

        # 左法线；正 offset 在前进方向左边
        nx = -dy / length
        ny = dx / length
        result.append((x + nx * offset, y + ny * offset))

    return result


def fill_blobs(cells, counts, rng):
    """把颜色铺成色块：随机挑种子，然后往四邻的空格长。

    cells 是这一关能站人的格子（已经去掉跑道），数量正好等于人数。
    """
    order = list(cells)
    rng.shuffle(order)
    open_cells = set(cells)
    colors = {}
    left = dict(counts)
    total_left = sum(left.values())

    while total_left > 0 and open_cells:
        # 按剩余数量加权挑颜色
        roll = rng.randrange(total_left)
        color = None
        for c, n in left.items():
            if n <= 0:
                continue
            roll -= n
            if roll < 0:
                color = c
                break
        if color is None:
            break

        seed = None
        while order and seed is None:
            candidate = order.pop()
            if candidate in open_cells:
                seed = candidate
        if seed is None:
            break

        target = min(left[color], rng.randint(6, 24))
        open_cells.discard(seed)
        colors[seed] = color
        left[color] -= 1
        total_left -= 1
        placed = 1

        frontier = [seed]
        while placed < target and frontier:
            index = rng.randrange(len(frontier))
            cell = frontier[index]
            x, y = cell
            neighbors = [(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)]
            grown = False
            for neighbor in neighbors:
                if neighbor not in open_cells:
                    continue
                open_cells.discard(neighbor)
                colors[neighbor] = color
                left[color] -= 1
                total_left -= 1
                placed += 1
                frontier.append(neighbor)
                grown = True
                if placed >= target:
                    break
            if not grown:
                frontier.pop(index)

    # 色块长不动时，剩下的颜色随便填空
    leftover = [c for c, n in left.items() for _ in range(max(0, n)) if n > 0]
    if leftover and open_cells:
        rest = list(open_cells)
        rng.shuffle(rest)
        rng.shuffle(leftover)
        for cell, color in zip(rest, leftover):
            colors[cell] = color
            open_cells.discard(cell)

    return colors


def build_level(level_id, level, roads):
    colors = [int(c) for c in level["queue"]]
    if not colors:
        return None

    counts = {}
    for c in colors:
        counts[c] = counts.get(c, 0) + 1

    if len(counts) > MAX_COLORS:
        return None

    mapping = largest_remap(counts)

    # 车队决定了每种颜色一共要拉多少人
    deck = []
    demand = {}
    for wave in level["bus"]:
        for entry in wave:
            color, capacity = parse_bus(entry)
            if color not in mapping:
                continue
            deck.append({"color": int(mapping[color]), "capacity": int(capacity)})
            demand[mapping[color]] = demand.get(mapping[color], 0) + capacity

    if not deck:
        return None

    road_id = int(level.get("road") or 0)
    road_cfg = roads.get(str(road_id)) or {}
    gate = gate_cells(road_cfg)
    path = road_path(road_cfg, gate)
    # 路面两条车道：中心线左右各 0.5 格，并起来就是 2 格宽的路；
    # 两条车道在 Unity 里也是按 ±0.5 格跑的，所以路和车仍然对得上
    if path:
        road_cells = set(rasterize(offset_path(path, 0.5), GATE_SIZE))
        road_cells |= set(rasterize(offset_path(path, -0.5), GATE_SIZE))
    else:
        road_cells = set(gate)

    free = [(x, y) for y in range(GATE_SIZE) for x in range(GATE_SIZE)
            if (x, y) not in road_cells]
    capacity = len(free)

    total = sum(demand.values())
    initial_count = min(total, capacity)

    # 人从盘底往上铺：先铺最下面几排，按列也是从下往上
    occupied = []
    remaining = initial_count
    for y in range(GATE_SIZE):
        for x in range(GATE_SIZE):
            if remaining <= 0:
                break
            if (x, y) in road_cells:
                continue
            occupied.append((x, y))
            remaining -= 1
        if remaining <= 0:
            break

    # 每种颜色铺多少人：按需求量的比例分，零头往需求大的颜色上补
    order = sorted(demand, key=lambda c: -demand[c])
    initial_counts = {c: 0 for c in order}
    left = initial_count
    for c in order:
        n = int(demand[c] * initial_count / total) if total else 0
        initial_counts[c] = n
        left -= n

    index = 0
    while left > 0 and order:
        initial_counts[order[index % len(order)]] += 1
        left -= 1
        index += 1

    refill = []
    for c in order:
        for _ in range(max(0, demand[c] - initial_counts[c])):
            refill.append(int(c))

    rng = random.Random(level_id * 7919)
    painted = fill_blobs(occupied, initial_counts, rng)

    cells = [-1] * (GATE_SIZE * GATE_SIZE)
    for (x, y), color in painted.items():
        cells[y * GATE_SIZE + x] = int(color)

    road_mask = [0] * (GATE_SIZE * GATE_SIZE)
    for (x, y) in road_cells:
        road_mask[y * GATE_SIZE + x] = 1

    color_count = 1
    for value in cells:
        if value + 1 > color_count:
            color_count = value + 1
    for card in deck:
        if card["color"] + 1 > color_count:
            color_count = card["color"] + 1

    return {
        "id": int(level_id),
        "road": road_id,
        "width": GATE_SIZE,
        "height": GATE_SIZE,
        "colorCount": color_count,
        "columns": 4,
        "visible": 3,
        "roadSize": GATE_SIZE,
        "cells": cells,
        "roadCells": road_mask,
        "roadPath": [{"x": round(x, 3), "y": round(y, 3)} for x, y in path],
        "refill": refill,
        "deck": deck,
    }


def ensure_meta(path):
    """给导出的资源补一个 Unity 的 .meta，省得等编辑器导入时再生成。

    GUID 用文件名算，同一份资源在别的机器上导出来也是同一个 GUID。
    """
    meta_path = path + ".meta"
    if os.path.exists(meta_path):
        return

    guid = hashlib.md5(("seewho/" + os.path.basename(path)).encode("utf-8")).hexdigest()
    text = (
        "fileFormatVersion: 2\n"
        "guid: " + guid + "\n"
        "TextScriptImporter:\n"
        "  externalObjects: {}\n"
        "  userData:\n"
        "  assetBundleName:\n"
        "  assetBundleVariant:\n"
    )
    with open(meta_path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(text)


def pack_level(data):
    """把一关按二进制打包（全部小端）。

    结构：
        u8  width / height / colorCount / columns / visible / roadSize
        u16 deckCount / refillCount / pathCount / roadId
        i8  cells[width*height]          -1 表示空
        u8  roadCells[width*height]      1 表示跑道
        u8  deck[deckCount*2]            颜色 + 容量
        u8  refill[refillCount]          颜色
        u16 roadPath[pathCount*2]        x、y 都放大 100 倍（格坐标）
    """
    cells = bytes(value & 0xFF for value in data["cells"])
    road = bytes(data["roadCells"])
    deck = b"".join(struct.pack("<BB", card["color"], card["capacity"]) for card in data["deck"])
    refill = bytes(data["refill"])
    path = b"".join(
        struct.pack("<HH",
                    max(0, int(round(point["x"] * 100))),
                    max(0, int(round(point["y"] * 100))))
        for point in data["roadPath"])

    head = struct.pack(
        "<BBBBBBHHHH",
        data["width"], data["height"], data["colorCount"], data["columns"], data["visible"],
        data["roadSize"], len(data["deck"]), len(refill), len(data["roadPath"]), data["road"])

    return head + cells + road + deck + refill + path


def write_pack(items, path):
    """写成一个带索引的二进制包：文件头 + (id, offset, length) 索引 + 各关数据。"""
    offset = 12 + 12 * len(items)
    index = []
    payloads = []

    for data in items:
        payload = pack_level(data)
        index.append((data["id"], offset, len(payload)))
        payloads.append(payload)
        offset += len(payload)

    with open(path, "wb") as handle:
        handle.write(struct.pack("<4sBBHI", b"SWLV", 1, 0, 0, len(items)))
        for level_id, start, length in index:
            handle.write(struct.pack("<III", level_id, start, length))
        for payload in payloads:
            handle.write(payload)

    ensure_meta(path)
    return offset


def describe(data):
    """把某一关画成 ASCII，人用颜色号、跑道用 # 表示。"""
    size = data["height"]
    print("level %d：%dx%d，跑道 %d 格，剩余 %d 人" % (
        data["id"], data["width"], data["height"],
        sum(data["roadCells"]), sum(1 for value in data["cells"] if value >= 0)))
    print("    " + "".join(str(x % 10) for x in range(size)))
    for y in range(size - 1, -1, -1):
        line = []
        for x in range(size):
            index = y * size + x
            if data["roadCells"][index]:
                line.append("#")
            elif data["cells"][index] >= 0:
                line.append(str(data["cells"][index]))
            else:
                line.append(".")
        print("%2d  %s" % (y, "".join(line)))


def main():
    if len(sys.argv) < 3:
        print(__doc__)
        return 1

    config_path = sys.argv[1]
    assets_dir = sys.argv[2]
    start = int(sys.argv[3]) if len(sys.argv) > 3 else 1001
    end = int(sys.argv[4]) if len(sys.argv) > 4 else 3000

    with open(config_path, encoding="utf-8") as handle:
        config = json.load(handle)

    levels = config["levelNCXHCfg"]
    roads = config.get("roadNCXHCfg", {})
    out_dir = os.path.join(assets_dir, "Games", "SeeWho", "Res")
    os.makedirs(out_dir, exist_ok=True)

    items = []
    skipped = 0
    missing_road = 0
    for level_id in range(start, end + 1):
        level = levels.get(str(level_id))
        if not level:
            continue
        data = build_level(level_id, level, roads)
        if data is None:
            skipped += 1
            continue
        items.append(data)
        if sum(data["roadCells"]) == 0:
            missing_road += 1

    pack_path = os.path.join(out_dir, "Levels.bytes")
    size = write_pack(items, pack_path)
    print("导出 %d 关到 %s（%.1f MB），跳过 %d 关（颜色超过 %d 种或数据不全），没跑到跑道的 %d 关" % (
        len(items), pack_path, size / (1024.0 * 1024.0), skipped, MAX_COLORS, missing_road))

    for sample in (1001, 1005, 1022, 1100):
        if start <= sample <= end:
            for data in items:
                if data["id"] == sample:
                    describe(data)
                    break
    return 0


if __name__ == "__main__":
    sys.exit(main())
