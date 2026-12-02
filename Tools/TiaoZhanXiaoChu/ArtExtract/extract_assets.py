#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从《挑战消除》缓存里挑出做复刻需要的图，并生成 UI 用的衍生图。

用法：
    python extract_assets.py <解包后的 22 目录> <工程 Assets 目录>

解包后的目录指 unpack_wxapkg.py 的输出（extracted/22）。
输出到 <Assets>/Games/TiaoZhanXiaoChu/Resources/Tzxc/Art 和 .../Fonts。
"""

import os
import shutil
import sys

from PIL import Image, ImageDraw, ImageFilter

# 源文件 -> 目标文件名
COPY = {
    r"packages\home\resources\components\home-page\logo-bf4fc.png": "logo.png",
    r"packages\gameplay-walls\resources\ant\ui\walls\wall2-6abf9.png": "wall_00.png",
    r"packages\gameplay-walls\resources\ant\ui\walls\wall3-6050d.png": "wall_01.png",
    r"packages\gameplay-walls\resources\ant\ui\walls\wall4-b030d.png": "wall_02.png",
    r"packages\gameplay-walls\resources\ant\ui\walls\wall5-7680a.png": "wall_03.png",
    r"packages\gameplay-walls\resources\ant\ui\walls\wall6-671fb.png": "wall_04.png",
    r"packages\first-level\resources\components\gameplay-hud\land-e21a8.png": "land.png",
    r"packages\first-level\resources\components\gameplay-hud\hole-7e599.png": "hole.png",
    r"packages\first-level\resources\components\gameplay-hud\icon_js-6f302.png": "icon_unlock.png",
    r"packages\first-level\resources\components\gameplay-hud\btnIconBadge_speed-bb9f6.png": "icon_speed.png",
    r"packages\home\resources\components\home-page\booster_drone_128-97cb9.png": "booster_drone.png",
    r"packages\home\resources\components\home-page\booster_shuffle_128-a1ade.png": "booster_shuffle.png",
    r"packages\home\resources\components\home-page\booster_vacuum_128-ca63e.png": "booster_vacuum.png",
    r"packages\home\resources\components\home-page\booster_addslot_128-f3eea.png": "booster_addslot.png",
    r"packages\shared-core\resources\shared\ui\common\btnIcon_settings-32bf8.png": "icon_settings.png",
    r"packages\shared-core\resources\shared\ui\common\btn_close-d1b58.png": "icon_close.png",
    r"packages\shared-core\resources\shared\ui\common\coin-bar\coin_icon-23049.png": "icon_coin.png",
    r"packages\shared-core\resources\shared\ui\stamina\icon_heart-da896.png": "icon_heart.png",
    r"packages\home\resources\components\home-page\img_bottomDock_b-8668d.png": "dock_home.png",
    r"packages\home\resources\components\home-page\tab_home-f2a37.png": "tab_home.png",
    r"packages\home\resources\components\home-page\tab_collect-b78ef.png": "tab_collect.png",
    r"packages\home\resources\components\home-page\tab_shop-8fa5a.png": "tab_shop.png",
    r"packages\ui-result\resources\components\level-complete-popup\img_titleOriginal-053d7.png": "win_title.png",
    r"packages\ui-result\resources\components\game-over-popup\popup-2d771.png": "gameover_panel.png",
    r"packages\shared-core\resources\shared\ui\common\pattern-background\pattern_tile-3e800.png": "pattern_tile.png",
}

# 带文字的小徽章：裁掉下半部分的字，只留图标，文字在 Unity 里重新写
CROP_TOP = {
    r"packages\home\resources\components\home-page\btn_dailyReward-51144.png": ("icon_daily_badge.png", 140),
    r"packages\home\resources\components\home-page\btn_share-164ff.png": ("icon_share_badge.png", 140),
}


def ensure_dir(path):
    os.makedirs(path, exist_ok=True)


def rounded(draw, box, radius, fill=None, outline=None, width=1):
    draw.rounded_rectangle(box, radius=radius, fill=fill, outline=outline, width=width)


def make_button(path, size=(300, 110), radius=44):
    """灰度高光按钮，Unity 里按 Image.color 染色。"""
    scale = 4
    w, h = size[0] * scale, size[1] * scale
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    r = radius * scale
    # 外框
    rounded(d, (0, 0, w - 1, h - 1), r, fill=(120, 120, 120, 255))
    # 主体（上亮下暗）
    for y in range(6 * scale, h - 6 * scale):
        t = (y - 6 * scale) / max(1, h - 12 * scale)
        v = int(255 - 50 * t)
        d.line([(6 * scale, y), (w - 6 * scale, y)], fill=(v, v, v, 255))
    # 圆角遮盖
    mask = Image.new("L", (w, h), 0)
    ImageDraw.Draw(mask).rounded_rectangle((6 * scale, 6 * scale, w - 6 * scale, h - 6 * scale), radius=r, fill=255)
    body = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    body.paste(im, (0, 0), mask)
    # 顶部高光
    gloss = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    gd = ImageDraw.Draw(gloss)
    rounded(gd, (18 * scale, 12 * scale, w - 18 * scale, int(h * 0.48)), int(r * 0.75),
            fill=(255, 255, 255, 120))
    im = Image.alpha_composite(body, gloss)
    im = im.filter(ImageFilter.GaussianBlur(1))
    im.resize(size, Image.LANCZOS).save(path)


def make_panel(path, size=(720, 560)):
    scale = 2
    w, h = size[0] * scale, size[1] * scale
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # 阴影
    d.rounded_rectangle((10 * scale, 16 * scale, w - 10 * scale, h - 4 * scale), radius=42 * scale,
                        fill=(80, 50, 30, 70))
    d.rounded_rectangle((10 * scale, 8 * scale, w - 10 * scale, h - 12 * scale), radius=42 * scale,
                        fill=(245, 226, 199, 255), outline=(206, 170, 132, 255), width=6 * scale)
    d.rounded_rectangle((26 * scale, 24 * scale, w - 26 * scale, h - 28 * scale), radius=32 * scale,
                        fill=(255, 249, 238, 255))
    im.resize(size, Image.LANCZOS).save(path)


def make_can(path, size=(148, 118)):
    """灰度罐子：白身 + 深色顶沿 + 黑洞，Unity 按颜色染色。"""
    scale = 4
    w, h = size[0] * scale, size[1] * scale
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # 底部投影
    d.ellipse((18 * scale, h - 30 * scale, w - 18 * scale, h - 2 * scale), fill=(90, 60, 40, 70))
    # 罐身（上宽下窄一点）
    d.rounded_rectangle((12 * scale, 24 * scale, w - 12 * scale, h - 12 * scale), radius=38 * scale,
                        fill=(255, 255, 255, 255))
    # 侧面暗部
    d.rounded_rectangle((w - 40 * scale, 34 * scale, w - 14 * scale, h - 18 * scale), radius=28 * scale,
                        fill=(200, 200, 200, 255))
    # 顶部外沿
    d.ellipse((6 * scale, 2 * scale, w - 6 * scale, 64 * scale), fill=(185, 185, 185, 255))
    # 顶面
    d.ellipse((16 * scale, 8 * scale, w - 16 * scale, 56 * scale), fill=(135, 135, 135, 255))
    # 黑洞
    d.ellipse((30 * scale, 15 * scale, w - 30 * scale, 47 * scale), fill=(45, 45, 45, 255))
    # 高光
    d.ellipse((28 * scale, 62 * scale, 52 * scale, 100 * scale), fill=(255, 255, 255, 170))
    im.resize(size, Image.LANCZOS).save(path)


def make_ant(path, size=64):
    scale = 4
    s = size * scale
    im = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    dark = (70, 32, 16, 255)
    body = (170, 92, 46, 255)
    light = (214, 132, 78, 255)
    cx = s // 2

    def ell(cx_, cy_, rx, ry, fill):
        d.ellipse((cx_ - rx, cy_ - ry, cx_ + rx, cy_ + ry), fill=fill)

    # 腿
    for y, dx in [(0.38, 0.34), (0.45, 0.40), (0.52, 0.36)]:
        for sign in (-1, 1):
            x0 = cx + sign * 0.05 * s
            y0 = y * s
            x1 = cx + sign * dx * s
            y1 = (y + 0.05) * s
            x2 = cx + sign * (dx + 0.03) * s
            y2 = (y + 0.18) * s
            d.line((x0, y0, x1, y1), fill=dark, width=3 * scale)
            d.line((x1, y1, x2, y2), fill=dark, width=3 * scale)
    # 触角
    for sign in (-1, 1):
        d.line((cx + sign * 0.05 * s, 0.14 * s, cx + sign * 0.20 * s, 0.03 * s),
               fill=dark, width=3 * scale)
        ell(cx + sign * 0.21 * s, 0.03 * s, 2.5 * scale, 2.5 * scale, dark)
    # 腹、胸、头，中间留缝
    ell(cx, 0.72 * s, 0.22 * s, 0.22 * s, dark)
    ell(cx, 0.72 * s, 0.18 * s, 0.18 * s, body)
    ell(cx - 0.05 * s, 0.67 * s, 0.07 * s, 0.05 * s, light)
    ell(cx, 0.46 * s, 0.13 * s, 0.11 * s, dark)
    ell(cx, 0.46 * s, 0.10 * s, 0.08 * s, body)
    ell(cx, 0.24 * s, 0.15 * s, 0.14 * s, dark)
    ell(cx, 0.24 * s, 0.12 * s, 0.11 * s, body)
    # 眼睛
    for sign in (-1, 1):
        ex = cx + sign * 0.06 * s
        ell(ex, 0.21 * s, 0.045 * s, 0.05 * s, (255, 255, 255, 255))
        ell(ex + sign * 0.01 * s, 0.22 * s, 0.02 * s, 0.026 * s, (25, 15, 10, 255))
    # 嘴
    d.arc((cx - 0.05 * s, 0.26 * s, cx + 0.05 * s, 0.33 * s), 15, 165, fill=dark, width=2 * scale)
    im.resize((size, size), Image.LANCZOS).save(path)


def make_glow(path, size=96):
    s = size * 2
    im = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    for r in range(s // 2, 0, -1):
        a = int(180 * (1 - r / (s / 2)) ** 2)
        ImageDraw.Draw(im).ellipse((s / 2 - r, s / 2 - r, s / 2 + r, s / 2 + r), fill=(255, 255, 255, a))
    im.resize((size, size), Image.LANCZOS).save(path)


def make_dot(path, size=12):
    im = Image.new("RGBA", (size * 2, size * 2), (0, 0, 0, 0))
    ImageDraw.Draw(im).ellipse((1, 1, size * 2 - 1, size * 2 - 1), fill=(255, 255, 255, 255))
    im.resize((size, size), Image.LANCZOS).save(path)


def make_background(path, size, base, tile, tile_alpha=0.55):
    w, h = size
    im = Image.new("RGBA", (w, h), base + (255,))
    try:
        t = Image.open(tile).convert("RGBA")
        a = t.split()[3].point(lambda v: int(v * tile_alpha))
        t.putalpha(a)
        for y in range(0, h, t.height):
            for x in range(0, w, t.width):
                im.alpha_composite(t, (x, y))
    except Exception as exc:
        print("pattern skipped:", exc)
    im.convert("RGB").save(path)


def main() -> int:
    if len(sys.argv) < 3:
        print(__doc__)
        return 1
    src_root, assets_dir = sys.argv[1], sys.argv[2]
    out_art = os.path.join(assets_dir, "Games", "TiaoZhanXiaoChu", "Resources", "Tzxc", "Art")
    out_font = os.path.join(assets_dir, "Games", "TiaoZhanXiaoChu", "Resources", "Tzxc", "Fonts")
    ensure_dir(out_art)
    ensure_dir(out_font)

    for rel, name in COPY.items():
        src = os.path.join(src_root, rel)
        if not os.path.exists(src):
            print("MISS", rel)
            continue
        shutil.copyfile(src, os.path.join(out_art, name))

    for rel, (name, top) in CROP_TOP.items():
        src = os.path.join(src_root, rel)
        if not os.path.exists(src):
            continue
        im = Image.open(src).convert("RGBA")
        im.crop((0, 0, im.width, min(top, im.height))).save(os.path.join(out_art, name))

    tile = os.path.join(out_art, "pattern_tile.png")
    make_background(os.path.join(out_art, "bg_home.png"), (1080, 1920), (254, 209, 156), tile, 0.25)
    make_background(os.path.join(out_art, "bg_game.png"), (1080, 1920), (209, 185, 167), tile, 0.18)
    make_button(os.path.join(out_art, "btn.png"))
    make_panel(os.path.join(out_art, "panel.png"))
    make_can(os.path.join(out_art, "can.png"))
    make_ant(os.path.join(out_art, "ant.png"))
    make_glow(os.path.join(out_art, "glow.png"))
    make_dot(os.path.join(out_art, "dot.png"))

    font_src = os.path.join(src_root, r"resources\font\HYYouYuan-7a8a1.ttf")
    if os.path.exists(font_src):
        shutil.copyfile(font_src, os.path.join(out_font, "HYYouYuan.ttf"))
    else:
        print("MISS font", font_src)

    print("assets ->", out_art)
    return 0


if __name__ == "__main__":
    sys.exit(main())
