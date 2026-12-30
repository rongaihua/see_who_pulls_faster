//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 《挑战消除》的 uGUI 小工具
//---

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 建界面用的小工具：取图、建文字、按钮、摆位置。
    /// </summary>
    public static class TzxcUi
    {
        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static TMP_FontAsset sFont;
        private static readonly Material[] sOutlines = new Material[8];
        private static int sOutlineCount;
        private static int sAssetOutlineCount;
        private static bool sOutlinesLoaded;

        public static readonly Color Green = new Color(0.37f, 0.79f, 0.24f);
        public static readonly Color Blue = new Color(0.31f, 0.55f, 0.96f);
        public static readonly Color Orange = new Color(1f, 0.62f, 0.26f);
        public static readonly Color Red = new Color(0.94f, 0.36f, 0.36f);
        public static readonly Color Cream = new Color(1f, 0.97f, 0.91f);
        public static readonly Color Dark = new Color(0.29f, 0.18f, 0.11f);
        public static readonly Color Beige = new Color(0.82f, 0.72f, 0.63f);
        public static readonly Color OutlineBrown = new Color(0.18f, 0.1f, 0.06f, 0.95f);
        public static readonly Color OutlineSub = new Color(0.706f, 0.322f, 0.227f, 1f);
        public static readonly Color OutlineLoading = new Color(36f / 255f, 40f / 255f, 59f / 255f, 1f);
        public static readonly Color OutlineInk = new Color(0.12f, 0.08f, 0.14f, 0.9f);
        public static readonly Color OutlinePaper = new Color(1f, 0.97f, 0.9f, 0.9f);
        public const float OutlineWidth = 0.2f;

        public static TMP_FontAsset Font
        {
            get
            {
                if (sFont == null)
                {
                    var set = Resources.Load<TzxcFont>("Tzxc/Fonts/TzxcFont");
                    sFont = set != null ? set.Font : null;
                    if (sFont == null)
                    {
                        Debug.LogWarning("[Tzxc] 缺少 Libra 字体");
                    }
                }

                return sFont;
            }
        }

        /// <summary>
        /// 按名字从 Resources/Tzxc/Art 取图，取过的留下。缺图打一条警告。
        /// </summary>
        public static Sprite Sprite(string name)
        {
            if (Sprites.TryGetValue(name, out var sprite))
            {
                return sprite;
            }

            sprite = Resources.Load<Sprite>("Tzxc/Art/" + name);
            if (sprite == null)
            {
                Debug.LogWarning("[Tzxc] 缺资源：" + name);
            }

            Sprites[name] = sprite;
            return sprite;
        }

        /// <summary>
        /// 建一个空的矩形节点。
        /// </summary>
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        /// <summary>
        /// 1080×1920 的一层。贴在舞台顶或底，高屏时顶层不动、底层跟着底边走。
        /// </summary>
        public static RectTransform Sheet(string name, Transform parent, bool bottom)
        {
            var rect = Rect(name, parent);
            var edge = bottom ? 0f : 1f;
            rect.anchorMin = new Vector2(0.5f, edge);
            rect.anchorMax = new Vector2(0.5f, edge);
            rect.pivot = new Vector2(0.5f, edge);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(1080f, 1920f);
            return rect;
        }

        /// <summary>
        /// 按名字深度查找。预制接线用，找不到返回空。
        /// </summary>
        public static Transform FindNamed(Transform root, string name)
        {
            if (root == null)
            {
                return null;
            }

            if (root.name == name)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindNamed(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        /// <summary>
        /// 清掉旧监听再绑。需要点击音时先播再执行。
        /// </summary>
        public static void BindClick(Button button, UnityAction action, bool playClick)
        {
            if (button == null || action == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                if (playClick)
                {
                    TzxcAudio.PlayClick();
                }

                action();
            });
        }

        /// <summary>
        /// 带图的 Image。图有九宫边就切成 Sliced，默认不接射线。
        /// </summary>
        public static Image Image(string name, Transform parent, string sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            var spriteAsset = sprite == null ? null : Sprite(sprite);
            image.sprite = spriteAsset;
            image.color = color;
            image.raycastTarget = false;
            image.preserveAspect = false;
            if (spriteAsset != null && spriteAsset.border.sqrMagnitude > 0.01f)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
            }

            return image;
        }

        /// <summary>
        /// 不带图的纯色块。
        /// </summary>
        public static Image Solid(string name, Transform parent, Color color)
        {
            return Image(name, parent, null, color);
        }

        /// <summary>
        /// 普通文字，不描边。不换行，超出直接画出。
        /// </summary>
        public static TextMeshProUGUI Text(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = Font;
            text.fontSize = size;
            text.text = content;
            text.color = color;
            text.alignment = ToAlign(anchor);
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.richText = false;
            return text;
        }

        /// <summary>
        /// 带默认棕色描边的文字。
        /// </summary>
        public static TextMeshProUGUI OutlinedText(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            return OutlinedText(name, parent, content, size, color, OutlineBrown, anchor);
        }

        /// <summary>
        /// 指定描边色的文字。描边材质按颜色共用。
        /// </summary>
        public static TextMeshProUGUI OutlinedText(string name, Transform parent, string content, int size, Color color,
            Color outline, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var text = Text(name, parent, content, size, color, anchor);
            text.extraPadding = true;
            SetOutline(text, outline);
            return text;
        }

        /// <summary>
        /// 换一份已经做好的描边材质。同一种颜色共用一张，不给每个字各做一份。
        /// </summary>
        public static void SetOutline(TextMeshProUGUI text, Color outline)
        {
            if (text == null)
            {
                return;
            }

            var material = OutlineMaterial(outline);
            if (material != null && text.fontSharedMaterial != material)
            {
                text.fontSharedMaterial = material;
            }
        }

        /// <summary>
        /// 图片按钮，点击自带音效。没有过渡动画。
        /// </summary>
        public static Button Button(string name, Transform parent, string sprite, Color color, UnityAction onClick)
        {
            var image = Image(name, parent, sprite, color);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            if (onClick != null)
            {
                button.onClick.AddListener(() =>
                {
                    TzxcAudio.PlayClick();
                    onClick();
                });
            }

            return button;
        }

        /// <summary>
        /// 底图是 btn、上面铺一行描边文字的按钮。
        /// </summary>
        public static Button TextButton(string name, Transform parent, string caption, Color color, int fontSize,
            UnityAction onClick)
        {
            var button = Button(name, parent, "btn", Color.white, onClick);
            button.image.color = color;
            var label = OutlinedText("Label", button.transform, caption, fontSize, Color.white);
            Stretch(label.rectTransform);
            return button;
        }

        /// <summary>
        /// 以父节点左上为原点摆位置，y 向下为正。
        /// </summary>
        public static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>
        /// 以父节点左上为参考，用中心点摆位置，y 向下为正。
        /// </summary>
        public static void Center(RectTransform rect, float centerX, float centerY, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(centerX, -centerY);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>
        /// 拉满父节点，四边可以留空。
        /// </summary>
        public static void Stretch(RectTransform rect, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>
        /// 按比例铺满画布，多出来的边裁掉，不拉变形。
        /// </summary>
        public static void Cover(RectTransform rect, Sprite sprite, float canvasW, float canvasH)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            var width = 720f;
            var height = 1440f;
            if (sprite != null && sprite.rect.height > 1f)
            {
                width = sprite.rect.width;
                height = sprite.rect.height;
            }

            var scale = Mathf.Max(canvasW / width, canvasH / height);
            rect.sizeDelta = new Vector2(width * scale, height * scale);
        }

        /// <summary>
        /// 浅蓝渐变垫底，上面再铺一层滚动图案。图案由滚动组件自己抽。
        /// </summary>
        public static void PatternBackground(Transform parent, float width, float height)
        {
            var background = Image("PatternBg", parent, "pattern_bg", Color.white);
            Stretch(background.rectTransform);
            PatternLayer(parent);
        }

        /// <summary>
        /// 只铺滚动图案，不盖渐变。加载页用它叠在原画上面。
        /// </summary>
        public static void PatternLayer(Transform parent)
        {
            var layerObject = new GameObject("Pattern", typeof(RectTransform), typeof(RawImage));
            var layer = (RectTransform)layerObject.transform;
            layer.SetParent(parent, false);
            Stretch(layer);
            var raw = layerObject.GetComponent<RawImage>();
            raw.raycastTarget = false;
            raw.color = Color.white;
            layerObject.AddComponent<TzxcPatternScroller>();
        }

        /// <summary>
        /// Unity 的 TextAnchor 换成 TMP 对齐。
        /// </summary>
        private static TextAlignmentOptions ToAlign(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
                case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
                case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
                case TextAnchor.MiddleLeft: return TextAlignmentOptions.MidlineLeft;
                case TextAnchor.MiddleRight: return TextAlignmentOptions.MidlineRight;
                case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
                case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
                case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
                default: return TextAlignmentOptions.Center;
            }
        }

        /// <summary>
        /// 同色描边共用一张材质。没有就按字体材质克隆一份，槽满了退回字体原材质。
        /// </summary>
        private static Material OutlineMaterial(Color outline)
        {
            LoadOutlines();
            for (var i = 0; i < sOutlineCount; i++)
            {
                var material = sOutlines[i];
                if (material != null && material.HasProperty(ShaderUtilities.ID_OutlineWidth)
                    && material.GetFloat(ShaderUtilities.ID_OutlineWidth) >= 0.05f
                    && SameColor(material.GetColor(ShaderUtilities.ID_OutlineColor), outline))
                {
                    return material;
                }
            }

            if (Font == null || Font.material == null || sOutlineCount >= sOutlines.Length)
            {
                return Font != null ? Font.material : null;
            }

            var created = new Material(Font.material);
            created.name = "Tzxc Outline Runtime";
            created.SetFloat(ShaderUtilities.ID_OutlineWidth, OutlineWidth);
            created.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            created.EnableKeyword(ShaderUtilities.Keyword_Outline);
            sOutlines[sOutlineCount++] = created;
            return created;
        }

        /// <summary>
        /// 入口销毁时还掉运行时描边材质。Resources 里的材质只丢掉引用，不 Destroy。
        /// </summary>
        public static void ReleaseRuntime()
        {
            for (var i = sAssetOutlineCount; i < sOutlineCount; i++)
            {
                var material = sOutlines[i];
                sOutlines[i] = null;
                if (material == null)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Object.Destroy(material);
                }
                else
                {
                    Object.DestroyImmediate(material);
                }
            }

            for (var i = 0; i < sAssetOutlineCount; i++)
            {
                sOutlines[i] = null;
            }

            sOutlineCount = 0;
            sAssetOutlineCount = 0;
            sOutlinesLoaded = false;
            sFont = null;
            Sprites.Clear();
        }

        /// <summary>
        /// 先把 Resources 里做好的描边材质收进来。运行时新建的排在后面，销毁时只删后面这些。
        /// </summary>
        private static void LoadOutlines()
        {
            if (sOutlinesLoaded)
            {
                return;
            }

            sOutlinesLoaded = true;
            var loaded = Resources.LoadAll<Material>("Tzxc/Fonts/TzxcFont");
            for (var i = 0; i < loaded.Length && sOutlineCount < sOutlines.Length; i++)
            {
                sOutlines[sOutlineCount++] = loaded[i];
            }

            sAssetOutlineCount = sOutlineCount;
        }

        /// <summary>
        /// 描边色比较，留一点误差，避免同色再建一张材质。
        /// </summary>
        private static bool SameColor(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < 0.004f
                && Mathf.Abs(a.g - b.g) < 0.004f
                && Mathf.Abs(a.b - b.b) < 0.004f
                && Mathf.Abs(a.a - b.a) < 0.004f;
        }

        /// <summary>
        /// 调色板按下标取 RGB。越界给品红，方便发现错色。
        /// </summary>
        public static Color PaletteColor(byte[] palette, int index)
        {
            var offset = index * 3;
            if (palette == null || offset + 2 >= palette.Length)
            {
                return Color.magenta;
            }

            return new Color32(palette[offset], palette[offset + 1], palette[offset + 2], 255);
        }

        /// <summary>
        /// 按系数压暗或提亮，透明度不动。
        /// </summary>
        public static Color Shade(Color color, float factor)
        {
            return new Color(color.r * factor, color.g * factor, color.b * factor, color.a);
        }

        /// <summary>
        /// 拆掉全部子节点。编辑器里立刻拆。
        /// </summary>
        public static void Clear(Transform transform)
        {
            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Object.Destroy(child);
                }
                else
                {
                    Object.DestroyImmediate(child);
                }
            }
        }
    }
}
