//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 主页和牌桌共用的字、按钮、牌面
//---

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaJiang.Client
{

    /// <summary>界面小工具。牌面是字，万条筒分色。</summary>
    public static class MjUi
    {

        public static readonly Color Felt = new Color(0.06f, 0.28f, 0.16f);

        public static readonly Color Paper = new Color(0.96f, 0.93f, 0.86f);

        public static readonly Color Back = new Color(0.1f, 0.42f, 0.28f);

        /// <summary>铺满父节点。</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>按中心点摆一个矩形。</summary>
        public static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>一块纯色。</summary>
        public static Image Block(Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject("Block", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>一行居中的字。</summary>
        public static Text Label(Transform parent, Font font, string text, int size)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = text;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>点一下就触发的按钮。</summary>
        public static Button Button(Transform parent, Sprite sprite, Font font, string title, int size, Color color,
            UnityAction click)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            if (click != null)
            {
                button.onClick.AddListener(click);
            }

            var label = Label(go.transform, font, title, size);
            label.color = Color.white;
            Stretch(label.rectTransform);
            return button;
        }

        /// <summary>一行输入。字是深色，底是浅色。</summary>
        public static InputField Field(Transform parent, Sprite sprite, Font font, string text, string hint, int size)
        {
            var go = new GameObject("Field", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = Paper;
            var input = go.GetComponent<InputField>();
            var shown = Label(go.transform, font, "", size);
            shown.color = new Color(0.12f, 0.14f, 0.16f);
            shown.alignment = TextAnchor.MiddleLeft;
            Stretch(shown.rectTransform);
            shown.rectTransform.offsetMin = new Vector2(24f, 6f);
            shown.rectTransform.offsetMax = new Vector2(-24f, -6f);
            var hold = Label(go.transform, font, hint, size);
            hold.color = new Color(0.45f, 0.48f, 0.5f);
            hold.alignment = TextAnchor.MiddleLeft;
            Stretch(hold.rectTransform);
            hold.rectTransform.offsetMin = new Vector2(24f, 6f);
            hold.rectTransform.offsetMax = new Vector2(-24f, -6f);
            input.textComponent = shown;
            input.placeholder = hold;
            input.text = text ?? "";
            return input;
        }

        /// <summary>一张字牌。点下去就是这张的编号。</summary>
        public static Button Face(Transform parent, Sprite sprite, Font font, byte tile, float width, float height,
            int size, UnityAction click)
        {
            var button = Button(parent, sprite, font, Glyph(tile), size, Paper, click);
            var label = button.GetComponentInChildren<Text>();
            label.color = Ink(tile);
            Place(button.GetComponent<RectTransform>(), 0f, 0f, width, height);
            return button;
        }

        /// <summary>扣着的牌背。</summary>
        public static Image Hidden(Transform parent, Sprite sprite, float width, float height)
        {
            var image = Block(parent, sprite, Back);
            Place(image.rectTransform, 0f, 0f, width, height);
            return image;
        }

        /// <summary>牌面两个字。一万、一条、东。</summary>
        public static string Glyph(byte tile)
        {
            if (tile < 27)
            {
                var digit = "一二三四五六七八九"[tile % 9];
                var suit = tile < 9 ? "万" : tile < 18 ? "条" : "筒";
                return digit + suit;
            }

            if (tile == 27)
            {
                return "东";
            }

            if (tile == 28)
            {
                return "南";
            }

            if (tile == 29)
            {
                return "西";
            }

            if (tile == 30)
            {
                return "北";
            }

            if (tile == 31)
            {
                return "中";
            }

            if (tile == 32)
            {
                return "发";
            }

            return "白";
        }

        /// <summary>万和中偏红，条和发偏绿，筒偏蓝，风是黑字。</summary>
        public static Color Ink(byte tile)
        {
            if (tile < 9 || tile == 31)
            {
                return new Color(0.72f, 0.14f, 0.12f);
            }

            if ((tile >= 9 && tile < 18) || tile == 32)
            {
                return new Color(0.1f, 0.42f, 0.24f);
            }

            if (tile < 27 || tile == 33)
            {
                return new Color(0.12f, 0.26f, 0.58f);
            }

            return new Color(0.12f, 0.12f, 0.12f);
        }
    }
}
