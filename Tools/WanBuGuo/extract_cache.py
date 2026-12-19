# -*- coding: utf-8 -*-
"""从《玩不过你啊》缓存抽出关卡、能用的图和音效。"""

from __future__ import annotations

import base64
import hashlib
import json
import os
import shutil
import struct
import sys
import urllib.request
from concurrent.futures import ThreadPoolExecutor, as_completed

from Crypto.Cipher import AES

APPID = "wxc71455137bcc711c"
MAGIC = b"V1MMWX"
SALT = b"saltiest"
IV = b"the iv: 16 bytes"
CDN = (
    "https://cdn.cxgame.net/gameRemoteFile/game012res/"
    "wechatgame-%E9%9B%B7%E6%AD%8C-%E7%8E%A9%E4%B8%8D%E8%BF%87%E4%BD%A0%E5%95%8A/"
    "2026-11-27/2026-11-27-16-08-16/remote"
)
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ART = os.path.join(ROOT, "Art", "WanBuGuo")
UNPACKED = os.path.join(ART, "unpacked")
REMOTE = os.path.join(ART, "remote")
GAME_RES = os.path.join(ROOT, "Assets", "Games", "WanBuGuo", "Resources", "WanBuGuo")
LEVEL_OUT = os.path.join(ROOT, "Assets", "Games", "WanBuGuo", "Resources", "WanBuGuo", "levels.txt")

BASE64_KEYS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/="
BASE64_VALUES = [64] * 123
for _i, _c in enumerate(BASE64_KEYS):
    BASE64_VALUES[ord(_c)] = _i

ART_MAP = {
    "Resource/Images/箭头": "arrow.png",
    "Resource/Images/白点": "dot.png",
    "Resource/Images/白点-01": "dot2.png",
    "Resource/Images/生命": "heart.png",
    "Resource/Images/心-01": "heart_on.png",
    "Resource/Images/心-02": "heart_off.png",
    "Resource/Images/时钟白": "clock.png",
    "Resource/Images/时钟": "clock_dark.png",
    "Resource/Images/浅色按钮": "btn.png",
    "Resource/Images/浅2按钮": "btn2.png",
    "Resource/Images/浅1按钮": "btn1.png",
    "Resource/Images/深色按钮": "btn_dark.png",
    "Resource/Images/设置": "settings.png",
    "Resource/Images/浅1设置": "settings_light.png",
    "Resource/Images/道具_提示": "hint.png",
    "Resource/Images/道具灯泡": "hint_bulb.png",
    "Resource/Images/道具网格": "grid.png",
    "Resource/Images/道具按钮底": "tool_bg.png",
    "Resource/Images/辅助线开": "guide_on.png",
    "Resource/Images/辅助线关": "guide_off.png",
    "Resource/Images/连击": "combo.png",
    "Resource/Images/大箭头": "giant.png",
    "Resource/Images/上板面": "board.png",
    "Resource/Images/问号按钮1": "help.png",
    "Resource/Images/结算_心": "result_heart.png",
    "Resource/Images/结算_钟表": "result_clock.png",
    "Resource/Images/结算_满血通关": "result_perfect.png",
    "Resource/Images/提示示意图": "hint_demo.png",
    "Resource/Images/画线示意图": "guide_demo.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/小箭头身体72x36_1": "body.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/小箭头身体72x36_1深": "body_dark.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/小箭头身体72x36_红": "body_red.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_4": "head.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_4深": "head_dark.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_4 红": "head_red.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_5": "head_b.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/箭头36x36_6": "head_c.png",
    "Prefab/GameZone/GameSnakeZone/PencilSnake/点": "snake_dot.png",
    "Resource/Images/浅色的时间底": "time_bg.png",
    "Resource/Images/玩法界面_蓝道具底": "tool_blue.png",
    "Resource/Images/圈圈": "circle.png",
    "Resource/Images/道具数量底": "count_bg.png",
    "Resource/Images/箭头符号1": "arrow_mark.png",
    "Resource/Images/箭头符号2": "arrow_mark2.png",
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
    "Dialogs/UIGameResultDialog/images/pk胜利_时间底": "result_time_bg.png",
    "Resource/Images/结算_极限踩点": "result_close.png",
    "Dialogs/UIRebornConfirmDialog/images/心": "reborn_heart.png",
    "Dialogs/UIRebornConfirmDialog/images/时间": "reborn_time.png",
    "Resource/Images/放大缩小条的底": "zoom_track.png",
    "Resource/Images/通用放大缩小底": "zoom_bg.png",
    "Resource/Images/加": "zoom_plus.png",
    "Resource/Images/减": "zoom_minus.png",
    "Resource/Images/大小": "zoom_size.png",
    "Resource/Images/大小滑动按钮": "zoom_handle.png",
    "Resource/Images/深色的时间底": "time_bg_dark.png",
    "Resource/Images/深1按钮": "btn_dark1.png",
    "Resource/Images/深2按钮": "btn_dark2.png",
    "Resource/Images/深1设置": "settings_dark.png",
    "Resource/Images/问号按钮2": "help2.png",
    "Prefab/GameZone/GameSnakeZone/烟花/星星": "firework_star.png",
    "Prefab/GameZone/GameSnakeZone/烟花/星星-黄": "firework_star_yellow.png",
    "Resource/Images/光球": "glow_ball.png",
    "Resource/Images/光晕渐变": "glow_fade.png",
}

AUDIO_MAP = {
    "click": "click.mp3",
    "move": "move.mp3",
    "error": "error.mp3",
    "fail": "fail.mp3",
    "win": "win.mp3",
    "get": "get.mp3",
    "combo1": "combo1.mp3",
    "combo2": "combo2.mp3",
    "combo3": "combo3.mp3",
    "combo4": "combo4.mp3",
    "combo5": "combo5.mp3",
    "combo6": "combo6.mp3",
    "combo7": "combo7.mp3",
    "combo8": "combo8.mp3",
    "combo9": "combo9.mp3",
    "背景音乐1": "bgm.mp3",
    "SFX【内部】巨大箭头移动": "giant_move.mp3",
    "SFX【内部】关键一步": "key_move.mp3",
    "SFX【连击】粒子音效": "combo_fx.mp3",
}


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


def decrypt(data: bytes) -> bytes:
    if data[:6] != MAGIC:
        return data
    key = hashlib.pbkdf2_hmac("sha1", APPID.encode(), SALT, 1000, 32)
    head = AES.new(key, AES.MODE_CBC, IV).decrypt(data[6:6 + 1024])
    xor_key = ord(APPID[-2])
    return head[:1023] + bytes(b ^ xor_key for b in data[6 + 1024:])


def parse_entries(blob: bytes):
    if blob[0] != 0xBE:
        raise ValueError("not wxapkg")
    total = len(blob)
    for header_size in (14, 18):
        count = int.from_bytes(blob[header_size - 4:header_size], "big")
        if not (0 < count < 100000):
            continue
        pos = header_size
        entries = []
        ok = True
        for _ in range(count):
            if pos + 4 > total:
                ok = False
                break
            name_len = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            if name_len <= 0 or name_len > 4096 or pos + name_len + 8 > total:
                ok = False
                break
            name = blob[pos:pos + name_len].decode("utf-8", "replace")
            pos += name_len
            offset = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            size = int.from_bytes(blob[pos:pos + 4], "big")
            pos += 4
            if offset + size > total:
                ok = False
                break
            entries.append((name, offset, size))
        if ok and entries:
            return entries
    raise ValueError("cannot parse wxapkg header")


def unpack_all() -> None:
    pkg_dir = os.path.join(ART, "packages", APPID, "17")
    if not os.path.isdir(pkg_dir):
        raise SystemExit("missing packages: " + pkg_dir)
    os.makedirs(UNPACKED, exist_ok=True)
    total = 0
    for name in sorted(os.listdir(pkg_dir)):
        if not name.endswith(".wxapkg"):
            continue
        blob = decrypt(open(os.path.join(pkg_dir, name), "rb").read())
        for rel, offset, size in parse_entries(blob):
            rel = rel.lstrip("/\\")
            if not rel or rel.endswith("/"):
                continue
            target = os.path.join(UNPACKED, rel.replace("/", os.sep))
            os.makedirs(os.path.dirname(target), exist_ok=True)
            with open(target, "wb") as f:
                f.write(blob[offset:offset + size])
            total += 1
    print("unpacked", total)


def load_config(folder: str) -> dict:
    return json.load(open(os.path.join(folder, "config.json"), encoding="utf-8"))


def uuid_of(cfg: dict, index: int) -> str:
    return decode_uuid(cfg["uuids"][index])


def find_native(folder: str, uuid: str) -> str | None:
    native = os.path.join(folder, "native", uuid[:2])
    if not os.path.isdir(native):
        return None
    for name in os.listdir(native):
        if name.startswith(uuid):
            return os.path.join(native, name)
    return None


def find_import(folder: str, uuid: str) -> str | None:
    path = os.path.join(folder, "import", uuid[:2], uuid + ".json")
    if os.path.isfile(path):
        return path
    folder_imp = os.path.join(folder, "import", uuid[:2])
    if os.path.isdir(folder_imp):
        for name in os.listdir(folder_imp):
            if name.startswith(uuid):
                return os.path.join(folder_imp, name)
    return None


def json_asset(path: str):
    data = json.load(open(path, encoding="utf-8"))
    return data[5][0][1], data[5][0][2]


def expand(points, w, h):
    cells = []
    seen = set()
    if len(points) == 1:
        return [points[0]]
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        if x0 != x1 and y0 != y1:
            return None
        dx = 0 if x0 == x1 else (1 if x1 > x0 else -1)
        dy = 0 if y0 == y1 else (1 if y1 > y0 else -1)
        x, y = x0, y0
        guard = 0
        while True:
            if not (0 <= x < w and 0 <= y < h):
                return None
            if (x, y) not in seen:
                seen.add((x, y))
                cells.append((x, y))
            if (x, y) == (x1, y1):
                break
            x += dx
            y += dy
            guard += 1
            if guard > w * h + 2:
                return None
    return cells


def decode_level(obj: dict):
    raw = base64.b64decode(obj["cd"])
    if not raw or raw[0] not in (1, 2):
        raise ValueError("bad version")
    w, h, n = struct.unpack_from("<HHH", raw, 1)
    pos = 7
    snakes = []
    for _ in range(n):
        length = raw[pos]
        pos += 1
        pts = []
        for _i in range(length):
            if raw[0] == 1:
                idx = raw[pos]
                pos += 1
            else:
                idx = struct.unpack_from("<H", raw, pos)[0]
                pos += 2
            pts.append((idx % w, idx // w))
        snakes.append(pts)
    extra = {k: obj[k] for k in obj if k != "cd"}
    return w, h, snakes, extra, len(raw) - pos


def unit(a, b):
    dx = a[0] - b[0]
    dy = a[1] - b[1]
    if dx == 0 and dy == 0:
        return 0, 0
    if abs(dx) >= abs(dy) and dx != 0:
        return (1 if dx > 0 else -1), 0
    return 0, (1 if dy > 0 else -1)


def solve(w, h, snakes) -> str:
    bodies = []
    faces = []
    occ_check = {}
    for i, pts in enumerate(snakes):
        cells = expand(pts, w, h)
        if cells is None or len(pts) < 2:
            return "bad-path"
        for c in cells:
            if c in occ_check:
                return "overlap"
            occ_check[c] = i
        bodies.append(cells)
        faces.append(unit(pts[0], pts[1]))
        if faces[-1] == (0, 0):
            return "bad-face"
    alive = set(range(len(bodies)))
    while alive:
        occ = {}
        for i in alive:
            for c in bodies[i]:
                occ[c] = i
        moved = None
        for i in alive:
            x, y = bodies[i][0]
            dx, dy = faces[i]
            x += dx
            y += dy
            clear = True
            while 0 <= x < w and 0 <= y < h:
                if (x, y) in occ:
                    clear = False
                    break
                x += dx
                y += dy
            if clear:
                moved = i
                break
        if moved is None:
            return "stuck"
        alive.remove(moved)
    return "ok"


def download(url: str, dest: str) -> bool:
    if os.path.isfile(dest) and os.path.getsize(dest) > 0:
        return True
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    try:
        with urllib.request.urlopen(url, timeout=30) as resp:
            data = resp.read()
        with open(dest, "wb") as f:
            f.write(data)
        return True
    except Exception as exc:
        print("download fail", url, exc)
        return False


def download_remote_levels() -> None:
    jobs = []
    for pack in ("LevelConfigs7", "LevelConfigs8", "LevelConfigs9"):
        cfg_path = os.path.join(REMOTE, pack, "config.json")
        if not os.path.isfile(cfg_path):
            download(CDN + "/" + pack + "/config.json", cfg_path)
        cfg = load_config(os.path.join(REMOTE, pack))
        for key, info in cfg["paths"].items():
            uuid = uuid_of(cfg, int(key))
            dest = os.path.join(REMOTE, pack, "import", uuid[:2], uuid + ".json")
            url = CDN + "/" + pack + "/import/" + uuid[:2] + "/" + uuid + ".json"
            jobs.append((url, dest, info[0]))
    ok = 0
    with ThreadPoolExecutor(max_workers=16) as pool:
        futs = {pool.submit(download, url, dest): name for url, dest, name in jobs}
        for fut in as_completed(futs):
            if fut.result():
                ok += 1
    print("remote levels", ok, "/", len(jobs))


def collect_local_levels() -> dict:
    folder = os.path.join(UNPACKED, "subpackages", "Game")
    cfg = load_config(folder)
    levels = {}
    for key, info in cfg["paths"].items():
        name = info[0]
        if not name.startswith("Levels/"):
            continue
        uuid = uuid_of(cfg, int(key))
        path = find_import(folder, uuid)
        if path is None:
            print("missing local", name)
            continue
        levels[name.split("/", 1)[1]] = path
    return levels


def collect_remote_levels() -> dict:
    levels = {}
    for pack in ("LevelConfigs7", "LevelConfigs8", "LevelConfigs9"):
        folder = os.path.join(REMOTE, pack)
        cfg = load_config(folder)
        for key, info in cfg["paths"].items():
            name = info[0]
            uuid = uuid_of(cfg, int(key))
            path = os.path.join(folder, "import", uuid[:2], uuid + ".json")
            if os.path.isfile(path):
                levels[name.split("/", 1)[1]] = path
    return levels


def read_table(table_name: str):
    folder = os.path.join(UNPACKED, "subpackages", "Json")
    cfg = load_config(folder)
    for key, info in cfg["paths"].items():
        if info[0] == "DataTable/" + table_name:
            uuid = uuid_of(cfg, int(key))
            path = find_import(folder, uuid)
            return json_asset(path)[1]
    raise SystemExit("missing table " + table_name)


def extract_art() -> None:
    os.makedirs(os.path.join(GAME_RES, "Art"), exist_ok=True)
    folder = os.path.join(UNPACKED, "subpackages", "Game")
    cfg = load_config(folder)
    by_name = {}
    for key, info in cfg["paths"].items():
        by_name[info[0]] = int(key)
    copied = 0
    for src_name, dest_name in ART_MAP.items():
        index = by_name.get(src_name)
        if index is None:
            index = by_name.get(src_name + "/texture")
        if index is None:
            print("art missing path", src_name)
            continue
        uuid = uuid_of(cfg, index)
        native = find_native(folder, uuid)
        if native is None:
            # spriteFrame / image may point at a texture uuid via import json
            imp = find_import(folder, uuid)
            if imp:
                try:
                    data = json.load(open(imp, encoding="utf-8"))
                    text = json.dumps(data)
                except Exception:
                    text = ""
            print("art missing native", src_name, uuid)
            continue
        ext = os.path.splitext(native)[1] or ".png"
        dest = os.path.join(GAME_RES, "Art", os.path.splitext(dest_name)[0] + ext)
        shutil.copy2(native, dest)
        copied += 1
    # logo
    res_folder = os.path.join(UNPACKED, "subpackages", "resources")
    if os.path.isdir(res_folder):
        rcfg = load_config(res_folder)
        for key, info in rcfg["paths"].items():
            if info[0] in ("SpriteFrame/UIMain/logo", "SpriteFrame/UIMain/logo/texture"):
                uuid = uuid_of(rcfg, int(key))
                native = find_native(res_folder, uuid)
                if native:
                    shutil.copy2(native, os.path.join(GAME_RES, "Art", "logo" + os.path.splitext(native)[1]))
                    copied += 1
                    break
    copied += crop_obstacles(folder, cfg)
    print("art copied", copied)


def crop_obstacles(folder: str, cfg: dict) -> int:
    """从原作 Spine 图集裁出木桩、黑洞、管道和传送门。"""
    # Spine 图集 xy 从左上角起。System.Drawing 也是左上角，不要再按底边换算。
    crops = (
        ("Resource/Spine/阻碍方块/skeleton/texture", "block.png", 2, 2, 80, 80, False),
        ("Resource/Spine/阻碍方块/skeleton/texture", "block_glow.png", 84, 2, 80, 80, False),
        ("Resource/Spine/阻碍方块/skeleton/texture", "block_red.png", 166, 2, 80, 80, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole.png", 313, 48, 88, 88, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole_0.png", 403, 73, 67, 63, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole_1.png", 224, 38, 87, 98, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole_2.png", 313, 48, 88, 88, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole_3.png", 132, 38, 90, 98, False),
        ("Resource/Spine/黑洞/skeleton/texture", "hole_glow.png", 2, 7, 128, 129, False),
        ("Resource/Spine/水管/skeleton/texture", "pipe.png", 2, 59, 106, 84, False),
        ("Resource/Spine/水管/skeleton/texture", "pipe_l.png", 68, 2, 55, 55, False),
        ("Resource/Spine/水管/skeleton/texture", "pipe_u.png", 2, 7, 64, 50, False),
        ("Resource/Spine/新机制_传送门/skeleton/texture", "portal.png", 158, 103, 26, 36, False),
        ("Resource/Spine/新机制_传送门/skeleton/texture", "portal_b.png", 2, 5, 36, 26, True),
        ("Resource/Spine/新机制_传送门/skeleton/texture", "portal_glow.png", 2, 33, 42, 52, False),
        ("Resource/Spine/新机制_传送门/skeleton/texture", "portal_b_glow.png", 2, 87, 42, 52, False),
        ("Resource/Spine/新机制_传送门/skeleton/texture", "portal_frame.png", 126, 57, 30, 40, False),
    )
    by_name = {info[0]: int(key) for key, info in cfg["paths"].items()}
    copied = 0
    for src_name, dest_name, x, y, w, h, rotated in crops:
        index = by_name.get(src_name)
        if index is None:
            print("art missing path", src_name)
            continue
        raw = cfg["uuids"][index]
        uuid = decode_uuid(raw.split("@")[0])
        native = find_native(folder, uuid)
        if native is None:
            print("art missing native", src_name, uuid)
            continue
        dest = os.path.join(GAME_RES, "Art", dest_name)
        if crop_png(native, dest, x, y, w, h, rotated):
            copied += 1
        else:
            print("art crop failed", dest_name)
    return copied


def crop_png(src: str, dest: str, x: int, y: int, w: int, h: int, rotated: bool) -> bool:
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
    result = os.system('powershell -NoProfile -Command "' + script.replace('"', '\\"') + '"')
    return result == 0 and os.path.isfile(dest)


def extract_audio() -> None:
    os.makedirs(os.path.join(GAME_RES, "Audio"), exist_ok=True)
    folder = os.path.join(UNPACKED, "subpackages", "Music")
    cfg = load_config(folder)
    by_name = {info[0]: int(key) for key, info in cfg["paths"].items()}
    copied = 0
    for src_name, dest_name in AUDIO_MAP.items():
        index = by_name.get(src_name)
        if index is None:
            print("audio missing", src_name)
            continue
        uuid = uuid_of(cfg, index)
        native = find_native(folder, uuid)
        if native is None:
            print("audio native missing", src_name, uuid)
            continue
        ext = os.path.splitext(native)[1] or ".mp3"
        dest = os.path.join(GAME_RES, "Audio", os.path.splitext(dest_name)[0] + ext)
        shutil.copy2(native, dest)
        copied += 1
    print("audio copied", copied)


def pack_levels() -> None:
    local = collect_local_levels()
    remote = collect_remote_levels()
    files = {}
    files.update(local)
    files.update(remote)
    print("level files", len(files), "local", len(local), "remote", len(remote))

    decoded = {}
    extras = {}
    bad = []
    for lid, path in files.items():
        try:
            _name, obj = json_asset(path)
            w, h, snakes, extra, remain = decode_level(obj)
            if remain != 0:
                bad.append((lid, "remain " + str(remain)))
                continue
            status = solve(w, h, snakes)
            decoded[lid] = (w, h, snakes, extra, status)
            for k, v in extra.items():
                extras.setdefault(k, 0)
                extras[k] += 1
                if v not in (None, [], {}, "", 0):
                    extras[k + "!"] = extras.get(k + "!", 0) + 1
        except Exception as exc:
            bad.append((lid, str(exc)))
    print("decoded", len(decoded), "bad", len(bad))
    if bad[:8]:
        print("bad sample", bad[:8])
    print("extra keys", extras)
    stuck = [lid for lid, item in decoded.items() if item[4] != "ok"]
    print("unsolved", len(stuck), stuck[:12])

    main = read_table("MainStage")
    print("MainStage type", type(main).__name__)
    rows = main
    if isinstance(main, dict):
        for key in ("list", "data", "rows", "MainStage"):
            if key in main and isinstance(main[key], list):
                rows = main[key]
                break
        else:
            # maybe id -> row
            if all(isinstance(v, dict) for v in main.values()):
                rows = list(main.values())
            else:
                print("MainStage keys", list(main)[:20])
                rows = []
    print("MainStage rows", len(rows) if isinstance(rows, list) else type(rows))
    if isinstance(rows, list) and rows:
        print("MainStage sample", json.dumps(rows[0], ensure_ascii=False)[:500])
        print("MainStage sample2", json.dumps(rows[1], ensure_ascii=False)[:500] if len(rows) > 1 else "")

    param = read_table("Parameter")
    print("Parameter", json.dumps(param, ensure_ascii=False)[:800])

    os.makedirs(os.path.dirname(LEVEL_OUT), exist_ok=True)
    playable = 0
    missing = 0
    missing_packs = {}
    lines = ["# stage levelId width height hard time hearts"]
    if isinstance(rows, list):
        for row in rows:
            if not isinstance(row, list) or len(row) < 8:
                continue
            stage = int(row[1])
            lid = str(row[2])
            time_limit = int(row[6] or 0)
            hard = 1 if row[10] == 1 else 0
            pack = row[7]
            if lid not in decoded:
                missing += 1
                missing_packs[pack] = missing_packs.get(pack, 0) + 1
                continue
            w, h, snakes, extra, status = decoded[lid]
            lines.append("L %d %s %d %d %d %d 3" % (stage, lid, w, h, hard, time_limit))
            for item in extra.get("blocks") or []:
                if isinstance(item, list) and len(item) >= 2:
                    lines.append("K %d %d" % (int(item[0]), int(item[1])))
            for idx in extra.get("bhs") or []:
                lines.append("H %d" % int(idx))
            for idx in extra.get("b") or []:
                lines.append("G %d" % int(idx))
            for item in extra.get("p") or []:
                if isinstance(item, dict):
                    cells = " ".join(str(int(v)) for v in (item.get("p") or []))
                    lines.append("P %d %s" % (int(item.get("c") or 1), cells))
            for pair in extra.get("pg") or []:
                if isinstance(pair, list) and len(pair) >= 2:
                    lines.append("T %d %d" % (int(pair[0]), int(pair[1])))
            colors = extra.get("ac")
            if isinstance(colors, dict) and colors.get("d"):
                lines.append("A %d" % int(colors.get("d") or 0))
            for pts in snakes:
                lines.append("S " + " ".join("%d,%d" % (x, y) for x, y in pts))
            playable += 1
    with open(LEVEL_OUT, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")
    print("packed", playable, "missing stages", missing, missing_packs, "file", LEVEL_OUT)


def main() -> int:
    if not os.path.isdir(os.path.join(UNPACKED, "subpackages", "Game")):
        unpack_all()
    else:
        print("unpacked already")
    download_remote_levels()
    extract_art()
    extract_audio()
    pack_levels()
    return 0


if __name__ == "__main__":
    sys.exit(main())
