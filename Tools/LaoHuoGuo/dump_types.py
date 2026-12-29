# -*- coding: utf-8 -*-
"""Dump Tuanjie metadata v32 types, fields, methods for 捞火锅啊."""

from __future__ import annotations

import os
import struct

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
META = os.path.join(ROOT, "Art", "LaoHuoGuo", "data", "Il2CppData", "Metadata", "global-metadata.dat")
OUT = os.path.join(ROOT, "Art", "LaoHuoGuo", "types_dump.txt")

STR_OFF, STR_SIZE = 643379, 1587163
FIELDS_OFF, FIELD_SIZE, FIELD_COUNT = 6983615, 10, 61567
METHODS_OFF, METHOD_SIZE, METHOD_COUNT = 2612890, 29, 88175
TYPES_OFF, TYPE_SIZE, TYPE_COUNT = 8225167, 68, 11640
DEFAULTS_OFF, DEFAULT_SIZE = 5192905, 8
DEFAULT_DATA_OFF = 5375512
DEFAULT_COUNT = 182600 // 8


def main() -> int:
    blob = open(META, "rb").read()

    def get_str(idx: int) -> str:
        if idx < 0 or idx >= STR_SIZE:
            return ""
        end = blob.find(b"\x00", STR_OFF + idx, STR_OFF + STR_SIZE)
        if end < 0:
            return ""
        return blob[STR_OFF + idx : end].decode("utf-8", "replace")

    def field_name(i: int) -> str:
        name = struct.unpack_from("<i", blob, FIELDS_OFF + i * FIELD_SIZE)[0]
        return get_str(name)

    def method_name(i: int) -> str:
        name = struct.unpack_from("<i", blob, METHODS_OFF + i * METHOD_SIZE)[0]
        return get_str(name)

    types = []
    for i in range(TYPE_COUNT):
        off = TYPES_OFF + i * TYPE_SIZE
        name, ns = struct.unpack_from("<ii", blob, off)
        types.append((i, get_str(ns), get_str(name), blob[off : off + TYPE_SIZE]))

    want = {
        "ConfigCipher",
        "ConfigDialect",
        "ConfigDocument",
        "FoodData",
        "FoodDataJsonData",
        "FoodGroupData",
        "LevelConfigData",
        "LevelData",
        "LevelDataJsonData",
        "LevelDifficultyData",
        "LevelLinkData",
        "LevelUnLockData",
        "OrderWeightData",
        "CollectionData",
        "GameFlowController",
        "Hole",
        "HotPot",
        "Plate",
        "Item",
    }

    lines = []
    for i, ns, name, raw in types:
        if name not in want and not (ns == "Game.Configuration"):
            continue
        lines.append(f"TYPE {i} {ns}.{name}" if ns else f"TYPE {i} {name}")
        lines.append("  raw " + raw.hex())
        # packed: try interpreting later u32s as field/method starts if in range
        u32s = [struct.unpack_from("<I", raw, o)[0] for o in range(0, 68, 4)]
        u16s = [struct.unpack_from("<H", raw, o)[0] for o in range(0, 68, 2)]
        lines.append("  u32 " + " ".join(str(v) for v in u32s))
        lines.append("  u16 " + " ".join(str(v) for v in u16s))

    # brute: for ConfigCipher, scan field/method tables for KeyPart / nearby names
    lines.append("---- field names matching cipher/config ----")
    for i in range(FIELD_COUNT):
        n = field_name(i)
        if n in ("KeyPart", "MaxBytes", "Project", "Marker", "Payload", "Skip", "foodId", "spriteName"):
            rec = blob[FIELDS_OFF + i * FIELD_SIZE : FIELDS_OFF + (i + 1) * FIELD_SIZE]
            lines.append(f"  field {i} {n} {rec.hex()}")

    lines.append("---- ConfigCipher methods by scanning declaring? dump nearby method names around 15512 ----")
    for start in (15512, 0x3C98):
        lines.append(f"  methods from {start}")
        for i in range(start, min(start + 12, METHOD_COUNT)):
            lines.append(f"    {i} {method_name(i)}")

    # dump FoodData fields by scanning names after locating foodId cluster
    lines.append("---- consecutive fields around foodId ----")
    for i in range(FIELD_COUNT):
        if field_name(i) == "foodId":
            for j in range(max(0, i - 2), min(FIELD_COUNT, i + 20)):
                lines.append(f"  {j} {field_name(j)}")
            break

    text = "\n".join(lines) + "\n"
    open(OUT, "w", encoding="utf-8").write(text)
    print(text)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
