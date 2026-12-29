# -*- coding: utf-8 -*-
"""把缓存里还能用的对局、主页、结算、设置图补进 Resources。广告、排行、分享、游戏圈不收。"""

from __future__ import annotations

import os
import shutil

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SCENE = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-scene", "Sprite")
ASSETS = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-assets", "Sprite")
DST = os.path.join(ROOT, "Assets", "Games", "LaoHuoGuo", "Resources", "LaoHuoGuo", "Art")

SKIP_PREFIX = (
    "gxgg_",
    "hgphb_",
    "hgxc_yxqtc_",
    "hgzjm_ph",
    "hgzjm_yxq",
    "hgzjm_tj",
    "hgzjm_sd",
    "hgzjm_zy",
    "hgzjm_lx",
    "hgzjm_jb",
    "sltc_fx",
    "sltc_gxgg",
    "share",
    "test",
    "powerBg",
    "InputFieldBackground",
)

SKIP_EXACT = {
    "hgxc_yxjm_gg_icon.png",
    "hgfhtc_gg_icon.png",
    "hgfhtc_mffh_txt.png",
    "hgdjtc_mfhd_txt.png",
}


def skip(name: str) -> bool:
    if name in SKIP_EXACT:
        return True
    lower = name.lower()
    for prefix in SKIP_PREFIX:
        if name.startswith(prefix) or lower.startswith(prefix.lower()):
            return True
    if "gg_icon" in name or name.endswith("_gg.png"):
        return True
    return False


def copy_dir(src: str) -> int:
    n = 0
    if not os.path.isdir(src):
        return 0
    for name in os.listdir(src):
        if not name.lower().endswith(".png"):
            continue
        if name.startswith("hgsc_"):
            continue
        if skip(name):
            continue
        if " " in name or name.count("_-") or name[-20:-4].replace("-", "").isdigit() and "_-" in name:
            # 抽出时带哈希后缀的重复图不收
            if "_-" in name or name.endswith(".png") and any(ch.isdigit() for ch in name) and "_-" in name:
                pass
        if "_-" in name:
            continue
        src_path = os.path.join(src, name)
        dst_path = os.path.join(DST, name)
        if os.path.isfile(dst_path):
            continue
        shutil.copy2(src_path, dst_path)
        n += 1
    return n


def main() -> int:
    os.makedirs(DST, exist_ok=True)
    a = copy_dir(SCENE)
    b = copy_dir(ASSETS)
    print("added", a + b, "scene", a, "assets", b)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
