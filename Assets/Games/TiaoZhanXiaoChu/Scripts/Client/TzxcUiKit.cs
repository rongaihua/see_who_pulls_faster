//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》的 uGUI 小工具
//---------------------------------------------------------------------------------------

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

        public static Image Solid(string name, Transform parent, Color color)
        {
            return Image(name, parent, null, color);
        }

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

        public static TextMeshProUGUI OutlinedText(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            return OutlinedText(name, parent, content, size, color, OutlineBrown, anchor);
        }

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

        public static Button TextButton(string name, Transform parent, string caption, Color color, int fontSize,
            UnityAction onClick)
        {
            var button = Button(name, parent, "btn", Color.white, onClick);
            button.image.color = color;
            var label = OutlinedText("Label", button.transform, caption, fontSize, Color.white);
            Stretch(label.rectTransform);
            return button;
        }

        public static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        public static void Center(RectTransform rect, float centerX, float centerY, float width, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(centerX, -centerY);
            rect.sizeDelta = new Vector2(width, height);
        }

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
        /// 原版主页底：浅蓝渐变 + 一张重复小猪纹 RawImage，由材质滚动 UV。
        /// </summary>
        public static void PatternBackground(Transform parent, float width, float height)
        {
            var background = Image("PatternBg", parent, "pattern_bg", Color.white);
            Stretch(background.rectTransform);

            var texture = PatternTexture();
            if (texture == null)
            {
                Debug.LogWarning("[Tzxc] 缺少 pattern_tile_repeat，无法生成滚动底纹");
                return;
            }

            var layerObject = new GameObject("Pattern", typeof(RectTransform), typeof(RawImage));
            var layer = (RectTransform)layerObject.transform;
            layer.SetParent(parent, false);
            Stretch(layer);
            var raw = layerObject.GetComponent<RawImage>();
            raw.raycastTarget = false;
            raw.color = Color.white;
            var scroller = layerObject.AddComponent<TzxcPatternScroller>();
            scroller.Bind(raw, texture);
        }

        private static Texture2D PatternTexture()
        {
            var sprite = Resources.Load<Sprite>("Tzxc/Art/pattern_tile_repeat");
            if (sprite != null)
            {
                return sprite.texture;
            }

            return Resources.Load<Texture2D>("Tzxc/Art/pattern_tile_repeat");
        }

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
        }

        private static bool SameColor(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < 0.004f
                && Mathf.Abs(a.g - b.g) < 0.004f
                && Mathf.Abs(a.b - b.b) < 0.004f
                && Mathf.Abs(a.a - b.a) < 0.004f;
        }

        public static Color PaletteColor(byte[] palette, int index)
        {
            var offset = index * 3;
            if (palette == null || offset + 2 >= palette.Length)
            {
                return Color.magenta;
            }

            return new Color32(palette[offset], palette[offset + 1], palette[offset + 2], 255);
        }

        public static Color Shade(Color color, float factor)
        {
            return new Color(color.r * factor, color.g * factor, color.b * factor, color.a);
        }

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
