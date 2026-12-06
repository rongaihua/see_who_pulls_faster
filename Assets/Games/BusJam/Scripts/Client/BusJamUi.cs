//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 运行时搭 uGUI 的小工具
//---------------------------------------------------------------------------------------

using BusJam.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BusJam.Client
{
    /// <summary>
    /// 不依赖美术资源：圆角图、圆形图在运行时画进图集。
    /// 文字用 Libra 的阿里妈妈方圆体。布局坐标用 1080 宽的参考空间，锚点贴屏幕边。
    /// </summary>
    public static class BusJamUi
    {
        private static Font sFont;

        /// <summary>Libra 的阿里妈妈方圆体。找不到时退回内建字体。</summary>
        public static Font Font
        {
            get
            {
                if (sFont == null)
                {
                    sFont = LoadFont();
                }

                return sFont;
            }
        }

        private static Font LoadFont()
        {
            var set = Resources.Load<BusJamFont>("BusJam/Fonts/BusJamFont");
            if (set != null && set.Font != null)
            {
                return set.Font;
            }

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        /// <summary>建一个空矩形</summary>
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            return rect;
        }

        /// <summary>建一张图</summary>
        public static Image Image(string name, Transform parent, Sprite sprite, Color color, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            image.preserveAspect = false;
            if (sprite != null && sprite.border.sqrMagnitude > 0.01f)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
            }

            return image;
        }

        /// <summary>纯色块</summary>
        public static Image Solid(string name, Transform parent, Color color, bool raycast = false)
        {
            return Image(name, parent, null, color, raycast);
        }

        /// <summary>建一段文字</summary>
        public static Text Text(string name, Transform parent, string content, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.localScale = Vector3.one;
            var text = go.GetComponent<Text>();
            text.font = Font;
            text.fontSize = size;
            text.text = content;
            text.color = color;
            text.alignment = anchor;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        /// <summary>带圆角底和文字的小按钮</summary>
        public static Button Button(string name, Transform parent, string caption, Color color, int fontSize,
            UnityAction onClick)
        {
            var image = Image(name, parent, BusJamArt.Round, color, true);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(1f, 1f, 1f, 0.4f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            var label = Text("Label", image.transform, caption, fontSize, Color.white);
            Stretch(label.rectTransform);
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            return button;
        }

        /// <summary>铺满父节点</summary>
        public static void Stretch(RectTransform rect, float left = 0f, float top = 0f, float right = 0f,
            float bottom = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>按锚点、轴心摆位置。坐标是画布参考坐标。</summary>
        public static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 anchored, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchored;
            rect.sizeDelta = size;
        }

        /// <summary>左上角为原点摆</summary>
        public static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(width, height));
        }

        /// <summary>顶部居中</summary>
        public static void TopCenter(RectTransform rect, float y, float width, float height)
        {
            Place(rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -y),
                new Vector2(width, height));
        }

        /// <summary>底部居中</summary>
        public static void BottomCenter(RectTransform rect, float y, float width, float height)
        {
            Place(rect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, y), new Vector2(width, height));
        }

        /// <summary>屏幕中心（按画布高度算上下偏移）</summary>
        public static void Center(RectTransform rect, float offsetY, float width, float height)
        {
            Place(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, offsetY),
                new Vector2(width, height));
        }

        /// <summary>动态层。每帧重画，单独一张 Canvas，不带动静态层和界面。</summary>
        public const int SortDynamic = 1;

        /// <summary>关卡界面，压在动态层上面。</summary>
        public const int SortHud = 2;

        /// <summary>提示，压在界面上面。</summary>
        public const int SortToast = 3;

        private static Color[] sPalette;

        /// <summary>
        /// 9 种乘客颜色。只在第一次用时解析，绘制和徽章直接查表。
        /// </summary>
        public static Color Palette(int index)
        {
            if (sPalette == null)
            {
                var hex = BusJamConst.ColorHex;
                sPalette = new Color[hex.Length];
                for (var i = 0; i < hex.Length; i++)
                {
                    sPalette[i] = Hex(hex[i]);
                }
            }

            return index >= 0 && index < sPalette.Length ? sPalette[index] : Color.magenta;
        }

        /// <summary>
        /// 给这个物体单独一张 Canvas，排序是父 Canvas 再加上 offset。
        /// 父 Canvas 的 sortingOrder 不是 0（本游戏是 10），所以这里不能写死绝对序号。
        /// </summary>
        public static void SetOverlay(GameObject go, int sortOffset)
        {
            var canvas = go.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = go.AddComponent<Canvas>();
            }

            canvas.overrideSorting = true;
            var parent = go.transform.parent != null ? go.transform.parent.GetComponentInParent<Canvas>() : null;
            if (parent != null)
            {
                canvas.sortingLayerID = parent.sortingLayerID;
                canvas.sortingOrder = parent.sortingOrder + sortOffset;
            }
            else
            {
                canvas.sortingOrder = sortOffset;
            }
        }

        /// <summary>#RRGGBB 转颜色</summary>
        public static Color Hex(string hex)
        {
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var color))
            {
                return color;
            }

            return Color.magenta;
        }
    }
}
