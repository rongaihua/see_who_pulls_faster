//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》的 uGUI 小工具
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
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
        private static Font sFont;

        public static readonly Color Green = new Color(0.37f, 0.79f, 0.24f);
        public static readonly Color Blue = new Color(0.31f, 0.55f, 0.96f);
        public static readonly Color Orange = new Color(1f, 0.62f, 0.26f);
        public static readonly Color Red = new Color(0.94f, 0.36f, 0.36f);
        public static readonly Color Cream = new Color(1f, 0.97f, 0.91f);
        public static readonly Color Dark = new Color(0.29f, 0.18f, 0.11f);
        public static readonly Color Beige = new Color(0.82f, 0.72f, 0.63f);

        public static Font Font
        {
            get
            {
                if (sFont == null)
                {
                    sFont = Resources.Load<Font>("Tzxc/Fonts/HYYouYuan");
                    if (sFont == null)
                    {
                        sFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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
            image.sprite = sprite == null ? null : Sprite(sprite);
            image.color = color;
            image.raycastTarget = false;
            image.preserveAspect = false;
            return image;
        }

        public static Image Solid(string name, Transform parent, Color color)
        {
            return Image(name, parent, null, color);
        }

        public static Text Text(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = Font;
            text.fontSize = size;
            text.text = content;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            text.supportRichText = false;
            return text;
        }

        public static Text OutlinedText(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var text = Text(name, parent, content, size, color, anchor);
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.18f, 0.1f, 0.06f, 0.95f);
            outline.effectDistance = new Vector2(2.5f, -2.5f);
            outline.useGraphicAlpha = true;
            return text;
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
