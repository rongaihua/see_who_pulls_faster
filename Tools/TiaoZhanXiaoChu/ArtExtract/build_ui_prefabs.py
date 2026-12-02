# -*- coding: utf-8 -*-
"""把加载页、主页、关卡页架子写成 Unity 预制。编辑器占着工程时用这个。"""

import os
import re

ROOT = r"F:\Myself\Projects\see_who_pulls_faster"
ART = os.path.join(ROOT, r"Assets\Games\TiaoZhanXiaoChu\Resources\Tzxc\Art")
OUT = os.path.join(ROOT, r"Assets\Games\TiaoZhanXiaoChu\Resources\Tzxc\UI")
FONT = "50a98491d0b74ec45bec95be66a8d325"
SCRIPT = {
    "LoadingView": "56f55207576ff244483fac4ca030e34d",
    "HomeView": "f221b459dfd08bf4795b813523622498",
    "GameView": "504795037a4823040bbb3301854d8914",
}
IMAGE = "fe87c0e1cc204ed48ad3b37840f39efc"
TEXT = "5f7201a12d95ffc409449d95f23cf332"
BUTTON = "4e29b1a8efbd4b44bb3f3716e73f07ff"
OUTLINE = "e19747de3f5aca642ab2be37e372fb86"
OUTLINE_COLOR = (0.18, 0.1, 0.06, 0.95)


def guid_of(name):
    path = None
    for ext in (".png.meta", ".jpg.meta"):
        candidate = os.path.join(ART, name + ext)
        if os.path.exists(candidate):
            path = candidate
            break
    if path is None:
        raise SystemExit("no meta " + name)
    with open(path, encoding="utf-8") as handle:
        match = re.search(r"^guid: ([0-9a-f]+)", handle.read(), re.M)
    if match is None:
        raise SystemExit("no guid " + name)
    return match.group(1)


class Doc:
    def __init__(self):
        self.parts = []
        self.next_id = 100001

    def nid(self):
        value = self.next_id
        self.next_id += 1
        return value

    def add(self, text):
        self.parts.append(text)

    def text(self):
        return "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n" + "".join(self.parts)


def color(value):
    r, g, b, a = value
    return "{r: %s, g: %s, b: %s, a: %s}" % (r, g, b, a)


def go_header(doc, name, components):
    gid = doc.nid()
    lines = ["--- !u!1 &%s\nGameObject:\n" % gid]
    lines.append("  m_ObjectHideFlags: 0\n")
    lines.append("  m_CorrespondingSourceObject: {fileID: 0}\n")
    lines.append("  m_PrefabInstance: {fileID: 0}\n")
    lines.append("  m_PrefabAsset: {fileID: 0}\n")
    lines.append("  serializedVersion: 6\n")
    lines.append("  m_Component:\n")
    ids = []
    for _ in components:
        ids.append(doc.nid())
    for cid in ids:
        lines.append("  - component: {fileID: %s}\n" % cid)
    lines.append("  m_Layer: 0\n")
    lines.append("  m_Name: %s\n" % name)
    lines.append("  m_TagString: Untagged\n")
    lines.append("  m_Icon: {fileID: 0}\n")
    lines.append("  m_NavMeshLayer: 0\n")
    lines.append("  m_StaticEditorFlags: 0\n")
    lines.append("  m_IsActive: 1\n")
    doc.add("".join(lines))
    return gid, ids


def rect(doc, gid, rid, father, children, amin, amax, pivot, pos, size):
    if children:
        child_lines = "\n" + "\n".join("  - {fileID: %s}" % child for child in children)
    else:
        child_lines = " []"
    doc.add(
        "--- !u!224 &%s\nRectTransform:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}\n"
        "  m_LocalPosition: {x: 0, y: 0, z: 0}\n"
        "  m_LocalScale: {x: 1, y: 1, z: 1}\n"
        "  m_ConstrainProportionsScale: 0\n"
        "  m_Children:%s\n"
        "  m_Father: {fileID: %s}\n"
        "  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}\n"
        "  m_AnchorMin: {x: %s, y: %s}\n"
        "  m_AnchorMax: {x: %s, y: %s}\n"
        "  m_AnchoredPosition: {x: %s, y: %s}\n"
        "  m_SizeDelta: {x: %s, y: %s}\n"
        "  m_Pivot: {x: %s, y: %s}\n"
        % (
            rid, gid, child_lines, father,
            amin[0], amin[1], amax[0], amax[1],
            pos[0], pos[1], size[0], size[1], pivot[0], pivot[1],
        )
    )


def canvas_renderer(doc, gid, cid):
    doc.add(
        "--- !u!222 &%s\nCanvasRenderer:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_CullTransparentMesh: 1\n" % (cid, gid)
    )


def image(doc, gid, cid, sprite, tint, raycast, preserve, filled):
    sprite_ref = "{fileID: 0}" if not sprite else "{fileID: 21300000, guid: %s, type: 3}" % guid_of(sprite)
    doc.add(
        "--- !u!114 &%s\nMonoBehaviour:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_Enabled: 1\n"
        "  m_EditorHideFlags: 0\n"
        "  m_Script: {fileID: 11500000, guid: %s, type: 3}\n"
        "  m_Name: \n"
        "  m_EditorClassIdentifier: \n"
        "  m_Material: {fileID: 0}\n"
        "  m_Color: %s\n"
        "  m_RaycastTarget: %s\n"
        "  m_RaycastPadding: {x: 0, y: 0, z: 0, w: 0}\n"
        "  m_Maskable: 1\n"
        "  m_OnCullStateChanged:\n"
        "    m_PersistentCalls:\n"
        "      m_Calls: []\n"
        "  m_Sprite: %s\n"
        "  m_Type: %s\n"
        "  m_PreserveAspect: %s\n"
        "  m_FillCenter: 1\n"
        "  m_FillMethod: %s\n"
        "  m_FillAmount: %s\n"
        "  m_FillClockwise: 1\n"
        "  m_FillOrigin: 0\n"
        "  m_UseSpriteMesh: 0\n"
        "  m_PixelsPerUnitMultiplier: 1\n"
        % (
            cid, gid, IMAGE, color(tint), 1 if raycast else 0, sprite_ref,
            3 if filled else 0, 1 if preserve else 0,
            0 if filled else 4, 0 if filled else 1,
        )
    )


def button(doc, gid, cid, target):
    doc.add(
        "--- !u!114 &%s\nMonoBehaviour:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_Enabled: 1\n"
        "  m_EditorHideFlags: 0\n"
        "  m_Script: {fileID: 11500000, guid: %s, type: 3}\n"
        "  m_Name: \n"
        "  m_EditorClassIdentifier: \n"
        "  m_Navigation:\n"
        "    m_Mode: 3\n"
        "    m_WrapAround: 0\n"
        "    m_SelectOnUp: {fileID: 0}\n"
        "    m_SelectOnDown: {fileID: 0}\n"
        "    m_SelectOnLeft: {fileID: 0}\n"
        "    m_SelectOnRight: {fileID: 0}\n"
        "  m_Transition: 0\n"
        "  m_Colors:\n"
        "    m_NormalColor: {r: 1, g: 1, b: 1, a: 1}\n"
        "    m_HighlightedColor: {r: 0.9607843, g: 0.9607843, b: 0.9607843, a: 1}\n"
        "    m_PressedColor: {r: 0.78431374, g: 0.78431374, b: 0.78431374, a: 1}\n"
        "    m_SelectedColor: {r: 0.9607843, g: 0.9607843, b: 0.9607843, a: 1}\n"
        "    m_DisabledColor: {r: 0.78431374, g: 0.78431374, b: 0.78431374, a: 0.5019608}\n"
        "    m_ColorMultiplier: 1\n"
        "    m_FadeDuration: 0.1\n"
        "  m_SpriteState:\n"
        "    m_HighlightedSprite: {fileID: 0}\n"
        "    m_PressedSprite: {fileID: 0}\n"
        "    m_SelectedSprite: {fileID: 0}\n"
        "    m_DisabledSprite: {fileID: 0}\n"
        "  m_AnimationTriggers:\n"
        "    m_NormalTrigger: Normal\n"
        "    m_HighlightedTrigger: Highlighted\n"
        "    m_PressedTrigger: Pressed\n"
        "    m_SelectedTrigger: Selected\n"
        "    m_DisabledTrigger: Disabled\n"
        "  m_Interactable: 1\n"
        "  m_TargetGraphic: {fileID: %s}\n"
        "  m_OnClick:\n"
        "    m_PersistentCalls:\n"
        "      m_Calls: []\n" % (cid, gid, BUTTON, target)
    )


def label(doc, gid, cid, content, size, tint, outline_id, outlined):
    doc.add(
        "--- !u!114 &%s\nMonoBehaviour:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_Enabled: 1\n"
        "  m_EditorHideFlags: 0\n"
        "  m_Script: {fileID: 11500000, guid: %s, type: 3}\n"
        "  m_Name: \n"
        "  m_EditorClassIdentifier: \n"
        "  m_Material: {fileID: 0}\n"
        "  m_Color: %s\n"
        "  m_RaycastTarget: 0\n"
        "  m_RaycastPadding: {x: 0, y: 0, z: 0, w: 0}\n"
        "  m_Maskable: 1\n"
        "  m_OnCullStateChanged:\n"
        "    m_PersistentCalls:\n"
        "      m_Calls: []\n"
        "  m_FontData:\n"
        "    m_Font: {fileID: 12800000, guid: %s, type: 3}\n"
        "    m_FontSize: %s\n"
        "    m_FontStyle: 0\n"
        "    m_BestFit: 0\n"
        "    m_MinSize: 1\n"
        "    m_MaxSize: %s\n"
        "    m_Alignment: 4\n"
        "    m_AlignByGeometry: 0\n"
        "    m_RichText: 0\n"
        "    m_HorizontalOverflow: 1\n"
        "    m_VerticalOverflow: 1\n"
        "    m_LineSpacing: 1\n"
        "  m_Text: \"%s\"\n" % (cid, gid, TEXT, color(tint), FONT, size, size, content)
    )
    if outline_id is not None:
        doc.add(
            "--- !u!114 &%s\nMonoBehaviour:\n"
            "  m_ObjectHideFlags: 0\n"
            "  m_CorrespondingSourceObject: {fileID: 0}\n"
            "  m_PrefabInstance: {fileID: 0}\n"
            "  m_PrefabAsset: {fileID: 0}\n"
            "  m_GameObject: {fileID: %s}\n"
            "  m_Enabled: 1\n"
            "  m_EditorHideFlags: 0\n"
            "  m_Script: {fileID: 11500000, guid: %s, type: 3}\n"
            "  m_Name: \n"
            "  m_EditorClassIdentifier: \n"
            "  m_EffectColor: %s\n"
            "  m_EffectDistance: {x: 2.5, y: -2.5}\n"
            "  m_UseGraphicAlpha: 1\n" % (outline_id, gid, OUTLINE, color(outlined))
        )


def view_script(doc, gid, cid, kind):
    doc.add(
        "--- !u!114 &%s\nMonoBehaviour:\n"
        "  m_ObjectHideFlags: 0\n"
        "  m_CorrespondingSourceObject: {fileID: 0}\n"
        "  m_PrefabInstance: {fileID: 0}\n"
        "  m_PrefabAsset: {fileID: 0}\n"
        "  m_GameObject: {fileID: %s}\n"
        "  m_Enabled: 1\n"
        "  m_EditorHideFlags: 0\n"
        "  m_Script: {fileID: 11500000, guid: %s, type: 3}\n"
        "  m_Name: \n"
        "  m_EditorClassIdentifier: \n" % (cid, gid, SCRIPT[kind])
    )


class Node:
    def __init__(self, name, kind, **data):
        self.name = name
        self.kind = kind
        self.data = data
        self.children = []

    def add(self, child):
        self.children.append(child)
        return child


def emit(doc, node, father):
    if node.kind == "root":
        gid, ids = go_header(doc, node.name, ["rect", "script"])
        child_rects = [emit(doc, child, ids[0]) for child in node.children]
        amin, amax, pivot, pos, size = node.data["rect"]
        rect(doc, gid, ids[0], father, child_rects, amin, amax, pivot, pos, size)
        view_script(doc, gid, ids[1], node.name)
        return ids[0]
    if node.kind == "empty":
        gid, ids = go_header(doc, node.name, ["rect"])
        child_rects = [emit(doc, child, ids[0]) for child in node.children]
        amin, amax, pivot, pos, size = node.data["rect"]
        rect(doc, gid, ids[0], father, child_rects, amin, amax, pivot, pos, size)
        return ids[0]
    if node.kind == "image":
        comps = ["rect", "canvas", "image"]
        if node.data.get("button"):
            comps.append("button")
        gid, ids = go_header(doc, node.name, comps)
        child_rects = [emit(doc, child, ids[0]) for child in node.children]
        amin, amax, pivot, pos, size = node.data["rect"]
        rect(doc, gid, ids[0], father, child_rects, amin, amax, pivot, pos, size)
        canvas_renderer(doc, gid, ids[1])
        image(
            doc, gid, ids[2], node.data.get("sprite"), node.data["color"],
            node.data.get("raycast", False), node.data.get("preserve", False),
            node.data.get("filled", False),
        )
        if node.data.get("button"):
            button(doc, gid, ids[3], ids[2])
        return ids[0]
    if node.kind == "text":
        outlined = node.data.get("outline")
        comps = ["rect", "canvas", "text"]
        if outlined:
            comps.append("outline")
        gid, ids = go_header(doc, node.name, comps)
        amin, amax, pivot, pos, size = node.data["rect"]
        rect(doc, gid, ids[0], father, [], amin, amax, pivot, pos, size)
        canvas_renderer(doc, gid, ids[1])
        label(
            doc, gid, ids[2], node.data["text"], node.data["size"], node.data["color"],
            ids[3] if outlined else None, outlined,
        )
        return ids[0]
    raise SystemExit(node.kind)


WHITE = (1, 1, 1, 1)


def top_left(x, y, w, h):
    return ((0, 1), (0, 1), (0, 1), (x, -y), (w, h))


def center(x, y, w, h):
    return ((0, 1), (0, 1), (0.5, 0.5), (x, -y), (w, h))


def sheet(bottom):
    edge = 0 if bottom else 1
    return ((0.5, edge), (0.5, edge), (0.5, edge), (0, 0), (1080, 1920))


def stretch():
    return ((0, 0), (1, 1), (0.5, 0.5), (0, 0), (0, 0))


def full():
    return ((0, 0), (1, 1), (0.5, 0.5), (0, 0), (0, 0))


def stage():
    return ((0.5, 0.5), (0.5, 0.5), (0.5, 0.5), (0, 0), (1080, 1920))


def picture(name, sprite, placed, color=WHITE, raycast=False, button=False, preserve=False, filled=False):
    return Node(name, "image", sprite=sprite, rect=placed, color=color,
                raycast=raycast, button=button, preserve=preserve, filled=filled)


def words(name, content, size, placed, outline=OUTLINE_COLOR):
    return Node(name, "text", rect=placed, text=content, size=size, color=WHITE, outline=outline)


def build_loading():
    root = Node("LoadingView", "root", rect=full())
    root.add(picture("Background", "loading_bg", center(540, 960, 720, 1440)))
    body = root.add(Node("Stage", "empty", rect=stage()))
    body.add(picture("Slogan", "loading_slogan", center(540, 349, 675, 439), preserve=True))
    body.add(picture("Track", "loading_bar_track", center(540, 1657, 786, 66)))
    body.add(picture("Fill", "loading_bar", center(540, 1657, 786, 66), filled=True))
    body.add(words("Percent", "0%", 38, center(540, 1657, 200, 66), (36 / 255, 40 / 255, 59 / 255, 1)))
    return root


def build_home():
    root = Node("HomeView", "root", rect=full())
    body = root.add(Node("Stage", "empty", rect=stage()))
    top = body.add(Node("Top", "empty", rect=sheet(False)))
    bottom = body.add(Node("Bottom", "empty", rect=sheet(True)))
    top.add(picture("TopBar", "land", top_left(20, 24, 1040, 104), (1, 0.92, 0.8, 0.68)))
    top.add(picture("Settings", "icon_settings", top_left(40, 38, 84, 84), raycast=True, button=True))
    top.add(picture("HeartIcon", "icon_heart", top_left(190, 44, 78, 78)))
    top.add(words("HeartText", "5", 42, top_left(272, 42, 90, 80)))
    top.add(words("HeartFull", "已满", 26, top_left(342, 52, 100, 60)))
    top.add(picture("CoinIcon", "icon_coin", top_left(548, 44, 78, 78)))
    top.add(words("CoinText", "1700", 42, top_left(630, 42, 300, 80)))
    top.add(picture("Logo", "logo", center(540, 740, 680, 640)))
    bottom.add(picture("ShareBadge", "btn_share", center(114, 1308, 168, 203), raycast=True, button=True))
    bottom.add(picture("DailyBadge", "btn_daily", center(974, 1307, 168, 203), raycast=True, button=True))
    bottom.add(picture("Start", "btn_start", center(540, 1425, 544, 284), raycast=True, button=True))
    bottom.add(words("Sub", "第 1 关", 36, center(540, 1595, 400, 56)))
    bottom.add(picture("Dock", "dock_home", top_left(0, 1689, 1080, 231)))
    for name, sprite, x, y, size, caption in (
        ("Collect", "tab_collect", 180, 1798, 96, "图鉴"),
        ("Home", "tab_home_on", 540, 1760, 160, "主页"),
        ("Shop", "tab_shop", 900, 1798, 96, "商店"),
    ):
        tab = bottom.add(picture(name, sprite, center(x, y, size, size), raycast=True, button=True))
        tab.add(words("Label", caption, 24, center(size * 0.5, size - 8, 140, 40)))
    return root


def build_game():
    root = Node("GameView", "root", rect=full())
    body = root.add(Node("Stage", "empty", rect=stage()))
    top = body.add(Node("Top", "empty", rect=sheet(False)))
    boxes = body.add(Node("Boxes", "empty", rect=stretch()))
    ants = body.add(Node("Ants", "empty", rect=stretch()))
    fx = body.add(Node("Fx", "empty", rect=stretch()))
    bottom = body.add(Node("Bottom", "empty", rect=sheet(True)))
    front = body.add(Node("Front", "empty", rect=sheet(False)))
    del boxes, ants, fx
    top.add(picture("Hole", "hole", center(542, 1240, 138, 118)))
    slot_x = (198, 370, 542, 714, 886, 198, 370, 714, 886)
    for index, x in enumerate(slot_x):
        y = 1370 if index < 5 else 1240
        top.add(picture("Slot" + str(index), "land", center(x, y, 138, 118),
                        (1, 0.95, 0.86, 1), raycast=True, button=True))
    bottom.add(picture("Dock", None, top_left(0, 1712, 1080, 208), (0.82, 0.72, 0.63, 1)))
    bottom.add(picture("Line", None, top_left(0, 1712, 1080, 5), (0.68, 0.57, 0.47, 1)))
    boosters = (
        (0, 222, "booster_drone", "无人机"),
        (1, 429, "icon_speed", "加速"),
        (2, 640, "booster_shuffle", "洗牌"),
        (3, 854, "booster_vacuum", "吸尘器"),
    )
    for index, x, sprite, caption in boosters:
        booster = bottom.add(picture("Booster" + str(index), "dot", center(x, 1804, 158, 158),
                                     (1, 0.94, 0.83, 1), raycast=True, button=True))
        booster.add(picture("Icon", sprite, center(79, 58, 92, 92)))
        booster.add(words("Label", caption, 28, center(79, 124, 140, 40)))
        booster.add(words("Count", "", 28, center(126, 28, 48, 36)))
    front.add(picture("LevelBar", "land", top_left(35, 281, 254, 69), (0.23, 0.16, 0.12, 0.9)))
    front.add(words("LevelText", "关卡", 42, top_left(35, 281, 254, 69)))
    front.add(picture("Settings", "icon_settings", center(86, 202, 101, 101), raycast=True, button=True))
    return root


def write(name, node):
    doc = Doc()
    emit(doc, node, 0)
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, name + ".prefab")
    with open(path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(doc.text())
    print(path)


def main():
    write("LoadingView", build_loading())
    write("HomeView", build_home())
    write("GameView", build_game())


if __name__ == "__main__":
    main()
