# -*- coding: utf-8 -*-
"""把捞火锅啊缓存里能用的图、字体和声音拷进游戏 Resources。"""

from __future__ import annotations

import os
import shutil

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
SRC_SCENE = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-scene")
SRC_ASSETS = os.path.join(ROOT, "Art", "LaoHuoGuo", "extracted", "regular-assets")
DST = os.path.join(ROOT, "Assets", "Games", "LaoHuoGuo", "Resources", "LaoHuoGuo")

UI_SCENE = [
    "hgzjm_bg1.png",
    "hgzjm_ksan.png",
    "hgzjm_sz_icon.png",
    "hgxc_yxjm_bg.png",
    "hgxc_yxjm_bg1.png",
    "hgxc_yxjm_bg2.png",
    "hgxc_yxjm_bt.png",
    "hgxc_yxjm_ht.png",
    "hgxc_yxjm_hg.png",
    "hgxc_yxjm_hg1.png",
    "hgxc_yxjm_xhg.png",
    "hgxc_yxjm_zmg.png",
    "hgxc_yxjm_dd1.png",
    "hgxc_yxjm_dd2.png",
    "hgxc_yxjm_dd3.png",
    "hgxc_yxjm_dd4.png",
    "hgxc_yxjm_ddwc.png",
    "hgxc_yxjm_kw1.png",
    "hgxc_yxjm_kw2.png",
    "hgxc_yxjm_kw3.png",
    "hgxc_yxjm_jskw_icon.png",
    "hgxc_yxjm_qkkw_icon.png",
    "hgxc_yxjm_cxsj_icon.png",
    "hgxc_yxjm_wcdd_icon.png",
    "hgxc_yxjm_sz_icon.png",
    "hgxc_yxjm_gqdb.png",
    "hgxc_yxjm_gqdb1.png",
    "sztc_db1.png",
    "sbtc_lvan_icon.png",
    "sbtc_laan_icon.png",
    "sltc_pd_icon.png",
    "hgfhtc_db.png",
    "dlyxjm_sl_db.png",
    "0.png",
    "1.png",
    "2.png",
    "3.png",
    "4.png",
    "5.png",
    "6.png",
    "7.png",
    "8.png",
    "9.png",
]

UI_ASSETS = [
    "02_鸳鸯锅_无灶炉_透明.png",
    "hgxc_yxjm_pz1.png",
    "hgxc_yxjm_pz2.png",
    "hgxc_yxjm_pz3.png",
    "hgxc_yxjm_pz4.png",
    "hgxc_yxjm_pz5.png",
    "hgxc_yxjm_cpz1.png",
    "hgxc_yxjm_fpz1.png",
    "GlassCover.png",
    "Lid_Open.png",
    "SteamerBase.png",
    "WinIcon.png",
    "sztc_db1.png",
    "sztc_kgan_icon.png",
    "sztc_g_txt.png",
    "sztc_k_txt.png",
]

AUDIO_MAP = {
    os.path.join(SRC_SCENE, "AudioClip", "bgm.m4a"): "bgm.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "ClickBtn.mp3"): "click.mp3",
    os.path.join(SRC_SCENE, "AudioClip", "ClickFood.mp3"): "food.mp3",
    os.path.join(SRC_SCENE, "AudioClip", "ClickItem.m4a"): "item.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "GoHotPot.m4a"): "pot.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "PlateHit.m4a"): "plate.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "PlateClear.m4a"): "clear.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "NewPlate.mp3"): "newplate.mp3",
    os.path.join(SRC_SCENE, "AudioClip", "GameWin.m4a"): "win.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "GameLose.m4a"): "lose.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "GameDie.m4a"): "die.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "GameRetry.m4a"): "retry.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "CountdownTime.m4a"): "countdown.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "GetNewIcon.m4a"): "unlock.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "Attr2.m4a"): "attr2.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "Attr5.m4a"): "attr5.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "AttrIce.m4a"): "ice.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "conflate1.m4a"): "conflate1.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "conflate2.m4a"): "conflate2.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "conflate3.m4a"): "conflate3.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "01_点击订单对应食材.m4a"): "guide1.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "02_完成订单即可通关.m4a"): "guide2.m4a",
    os.path.join(SRC_SCENE, "AudioClip", "03_点击只剩一个食物的盘子.m4a"): "guide3.m4a",
    os.path.join(SRC_ASSETS, "AudioClip", "boom_boom.m4a"): "boom.m4a",
    os.path.join(SRC_ASSETS, "AudioClip", "boomStep.m4a"): "boomstep.m4a",
}


def copy_file(src: str, dst: str) -> bool:
    if not os.path.isfile(src):
        print("missing", src)
        return False
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copy2(src, dst)
    return True


def main() -> int:
    art = os.path.join(DST, "Art")
    food = os.path.join(DST, "Food")
    audio = os.path.join(DST, "Audio")
    font = os.path.join(DST, "Font")
    os.makedirs(art, exist_ok=True)
    os.makedirs(food, exist_ok=True)
    os.makedirs(audio, exist_ok=True)
    os.makedirs(font, exist_ok=True)

    copied = 0
    for name in UI_SCENE:
        if copy_file(os.path.join(SRC_SCENE, "Sprite", name), os.path.join(art, name)):
            copied += 1
    for name in UI_ASSETS:
        if copy_file(os.path.join(SRC_ASSETS, "Sprite", name), os.path.join(art, name)):
            copied += 1

    food_src = os.path.join(SRC_ASSETS, "Sprite")
    food_n = 0
    for name in os.listdir(food_src):
        if name.startswith("hgsc_") and name.endswith("_icon.png"):
            if copy_file(os.path.join(food_src, name), os.path.join(food, name)):
                food_n += 1

    for src, name in AUDIO_MAP.items():
        if copy_file(src, os.path.join(audio, name)):
            copied += 1
    for i in range(1, 13):
        scene_combo = os.path.join(SRC_SCENE, "AudioClip", f"Combo{i}.mp3")
        if not os.path.isfile(scene_combo):
            scene_combo = os.path.join(SRC_SCENE, "AudioClip", f"Combo{i}.m4a")
        assets_combo = os.path.join(SRC_ASSETS, "AudioClip", f"combo_{i:02d}.m4a")
        if i == 1 and not os.path.isfile(assets_combo):
            assets_combo = os.path.join(SRC_ASSETS, "AudioClip", "combo_01.mp3")
        src = scene_combo if os.path.isfile(scene_combo) else assets_combo
        ext = os.path.splitext(src)[1]
        if copy_file(src, os.path.join(audio, f"combo{i}{ext}")):
            copied += 1

    copy_file(
        os.path.join(SRC_ASSETS, "Font", "hotpot-round-hand-v19.ttf"),
        os.path.join(font, "hotpot-round-hand-v19.ttf"),
    )
    copy_file(
        os.path.join(SRC_ASSETS, "Font", "DouyinSansBold.ttf"),
        os.path.join(font, "DouyinSansBold.ttf"),
    )
    loading = os.path.join(ROOT, "Art", "LaoHuoGuo", "unpacked", "images", "loding_bg.jpg")
    copy_file(loading, os.path.join(art, "loding_bg.jpg"))

    print("ui/audio copies", copied, "food", food_n)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
