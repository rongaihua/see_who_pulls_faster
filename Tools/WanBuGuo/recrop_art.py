# -*- coding: utf-8 -*-
"""按 Spine 图集左上角坐标重裁障碍，并补原作界面图和字体。"""

from __future__ import annotations

import json
import os
import shutil
import subprocess

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FOLDER = os.path.join(ROOT, "Art", "WanBuGuo", "unpacked", "subpackages", "Game")
RES = os.path.join(ROOT, "Art", "WanBuGuo", "unpacked", "subpackages", "resources")
ART = os.path.join(ROOT, "Assets", "Games", "WanBuGuo", "Resources", "WanBuGuo", "Art")
FONT = os.path.join(ROOT, "Assets", "Games", "WanBuGuo", "Resources", "WanBuGuo", "Font")

BASE64_KEYS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/="
BASE64_VALUES = [64] * 123
for _i, _c in enumerate(BASE64_KEYS):
    BASE64_VALUES[ord(_c)] = _i


def decode_uuid(base64_text: str) -> str:
    if len(base64_text) != 22:
        return base64_text
    hex_chars = "0123456789abcdef"
    template = [""] * 36
    template[8] = template[13] = template[18] = template[23] = "-"
    indices = [i for i, ch in enumerate(template) if ch != "-"]
    template[0] = base64_text[0]
    template[1] = base64_text[1]
    j = 2
    for i in range(2, 22, 2):
        lhs = BASE64_VALUES[ord(base64_text[i])]
        rhs = BASE64_VALUES[ord(base64_text[i + 1])]
        template[indices[j]] = hex_chars[lhs >> 2]
        j += 1
        template[indices[j]] = hex_chars[((lhs & 3) << 2) | (rhs >> 4)]
        j += 1
        template[indices[j]] = hex_chars[rhs & 0xF]
        j += 1
    return "".join(template)


def find_native(folder: str, uuid: str) -> str | None:
    native = os.path.join(folder, "native", uuid[:2])
    if not os.path.isdir(native):
        return None
    hit = None
    for name in os.listdir(native):
        if name.startswith(uuid) or name.endswith(".ttf"):
            hit = os.path.join(native, name)
            if name.startswith(uuid):
                return hit
    return hit


def native_of(folder: str, cfg: dict, path: str) -> str | None:
    by_name = {info[0]: int(key) for key, info in cfg["paths"].items()}
    index = by_name.get(path)
    if index is None:
        index = by_name.get(path + "/texture")
    if index is None:
        print("missing", path)
        return None
    uuid = decode_uuid(cfg["uuids"][index].split("@")[0])
    native = find_native(folder, uuid)
    if native is None:
        print("native missing", path, uuid)
    return native


def crop(src: str, dest: str, x: int, y: int, w: int, h: int, rotated: bool = False) -> None:
    rotate = "$true" if rotated else "$false"
    script = (
        "Add-Type -AssemblyName System.Drawing; "
        "$img = [System.Drawing.Bitmap]::FromFile('" + src.replace("'", "''") + "'); "
        "$rect = New-Object System.Drawing.Rectangle " + str(x) + ", " + str(y) + ", " + str(w) + ", " + str(h) + "; "
        "$dst = $img.Clone($rect, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb); "
        "if (" + rotate + ") { $dst.RotateFlip([System.Drawing.RotateFlipType]::Rotate270FlipNone) }; "
        "$dst.Save('" + dest.replace("'", "''") + "', [System.Drawing.Imaging.ImageFormat]::Png); "
        "$dst.Dispose(); $img.Dispose();"
    )
    result = subprocess.call(["powershell", "-NoProfile", "-Command", script])
    print("crop", os.path.basename(dest), result, os.path.isfile(dest))


def main() -> int:
    os.makedirs(ART, exist_ok=True)
    os.makedirs(FONT, exist_ok=True)
    cfg = json.load(open(os.path.join(FOLDER, "config.json"), encoding="utf-8"))
    block = native_of(FOLDER, cfg, "Resource/Spine/阻碍方块/skeleton/texture")
    hole = native_of(FOLDER, cfg, "Resource/Spine/黑洞/skeleton/texture")
    pipe = native_of(FOLDER, cfg, "Resource/Spine/水管/skeleton/texture")
    portal = native_of(FOLDER, cfg, "Resource/Spine/新机制_传送门/skeleton/texture")
    crop(block, os.path.join(ART, "block.png"), 2, 2, 80, 80)
    crop(block, os.path.join(ART, "block_glow.png"), 84, 2, 80, 80)
    crop(block, os.path.join(ART, "block_red.png"), 166, 2, 80, 80)
    crop(hole, os.path.join(ART, "hole.png"), 313, 48, 88, 88)
    crop(hole, os.path.join(ART, "hole_0.png"), 403, 73, 67, 63)
    crop(hole, os.path.join(ART, "hole_1.png"), 224, 38, 87, 98)
    crop(hole, os.path.join(ART, "hole_2.png"), 313, 48, 88, 88)
    crop(hole, os.path.join(ART, "hole_3.png"), 132, 38, 90, 98)
    crop(hole, os.path.join(ART, "hole_glow.png"), 2, 7, 128, 129)
    crop(pipe, os.path.join(ART, "pipe.png"), 2, 59, 106, 84)
    crop(pipe, os.path.join(ART, "pipe_l.png"), 68, 2, 55, 55)
    crop(pipe, os.path.join(ART, "pipe_u.png"), 2, 7, 64, 50)
    crop(portal, os.path.join(ART, "portal.png"), 158, 103, 26, 36)
    crop(portal, os.path.join(ART, "portal_b.png"), 2, 5, 36, 26, True)
    crop(portal, os.path.join(ART, "portal_glow.png"), 2, 33, 42, 52)
    crop(portal, os.path.join(ART, "portal_b_glow.png"), 2, 87, 42, 52)
    crop(portal, os.path.join(ART, "portal_frame.png"), 126, 57, 30, 40)

    extra = {
        "Resource/Images/浅色的时间底": "time_bg.png",
        "Resource/Images/玩法界面_蓝道具底": "tool_blue.png",
        "Resource/Images/圈圈": "circle.png",
        "Resource/Images/道具数量底": "count_bg.png",
        "Resource/Images/箭头符号1": "arrow_mark.png",
        "Resource/Images/箭头符号2": "arrow_mark2.png",
        "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_5": "head_b.png",
        "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_6": "head_c.png",
        "Dialogs/UIGameResultDialog/images/结算底": "result_bg.png",
        "Dialogs/UIGameResultDialog/images/胜利奖杯": "result_trophy.png",
        "Dialogs/UIGameResultDialog/images/胜利奖杯2": "result_trophy2.png",
        "Dialogs/UIGameResultDialog/images/奖杯光": "result_trophy_glow.png",
        "Dialogs/UIGameResultDialog/images/星星": "result_star.png",
        "Dialogs/UIGameResultDialog/images/灰星星": "result_star_off.png",
        "Dialogs/UIGameResultDialog/images/新纪录": "result_record.png",
        "Dialogs/UIGameResultDialog/images/正确率": "result_accuracy.png",
        "Dialogs/UIGameResultDialog/images/碰撞次数": "result_crash.png",
        "Dialogs/UIGameResultDialog/images/提示次数": "result_hint.png",
        "Dialogs/UIGameResultDialog/images/物品底大": "result_item_bg.png",
        "Dialogs/UIGameResultDialog/撒花/撒花": "result_confetti.png",
        "Dialogs/UIGameResultDialog/images/点赞1": "result_like1.png",
        "Dialogs/UIGameResultDialog/images/点赞2": "result_like2.png",
        "Resource/Images/结算_极限踩点": "result_close.png",
        "Dialogs/UIRebornConfirmDialog/images/心": "reborn_heart.png",
        "Dialogs/UIRebornConfirmDialog/images/时间": "reborn_time.png",
        "Resource/Images/通用放大缩小底": "zoom_bg.png",
        "Resource/Images/加": "zoom_plus.png",
        "Resource/Images/减": "zoom_minus.png",
        "Resource/Images/大小": "zoom_size.png",
        "Resource/Images/大小滑动按钮": "zoom_handle.png",
        "Resource/Images/深色的时间底": "time_bg_dark.png",
        "Resource/Images/深1按钮": "btn_dark1.png",
        "Resource/Images/问号按钮1": "help.png",
        "Resource/Images/问号按钮2": "help2.png",
        "Prefab/GameZone/GameSnakeZone/烟花/星星": "firework_star.png",
        "Prefab/GameZone/GameSnakeZone/烟花/星星-黄": "firework_star_yellow.png",
        "Resource/Images/光球": "glow_ball.png",
        "Resource/Images/上板面": "board.png",
    }
    for src, dest in extra.items():
        native = native_of(FOLDER, cfg, src)
        if native:
            shutil.copy2(native, os.path.join(ART, dest))
            print("copy", dest)

    rcfg = json.load(open(os.path.join(RES, "config.json"), encoding="utf-8"))
    font = native_of(RES, rcfg, "Fonts/Game012")
    if font and os.path.isdir(font):
        for name in os.listdir(font):
            if name.endswith(".ttf"):
                font = os.path.join(font, name)
                break
    if font and os.path.isfile(font):
        shutil.copy2(font, os.path.join(FONT, "Game012.ttf"))
        print("font", font)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
