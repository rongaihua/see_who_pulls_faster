//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 主页和牌桌共用的字、按钮、牌面
//---

using MaJiang.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MaJiang.Client
{

    /// <summary>界面小工具。牌面用图，缺图就退回分色的字。</summary>
    public static class MjUi
    {

        public static readonly Color Felt = new Color(0.06f, 0.28f, 0.16f);

        public static readonly Color Paper = new Color(0.96f, 0.93f, 0.86f);

        public static readonly Color Back = new Color(0.1f, 0.42f, 0.28f);

        private static readonly string[] Glyphs = MakeGlyphs();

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
            UnityAction click, bool tick = true)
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
                if (tick)
                {
                    button.onClick.AddListener(MjAudio.Click);
                }

                button.onClick.AddListener(click);
            }

            var label = Label(go.transform, font, title, size);
            label.color = Color.white;
            Stretch(label.rectTransform);
            return button;
        }

        /// <summary>一张头像。图没有就退回色块。turn 为真时加一圈亮边。</summary>
        public static Image Avatar(Transform parent, Sprite fallback, int face, float x, float y, float size, bool turn)
        {
            var frameColor = turn ? new Color(1f, 0.84f, 0.28f) : new Color(0.05f, 0.12f, 0.08f, 0.92f);
            var frame = Block(parent, fallback, frameColor);
            Place(frame.rectTransform, x, y, size + 8f, size + 8f);
            var art = face >= 0 ? MjArt.Avatar(face) : null;
            var image = Block(frame.transform, art != null ? art : fallback,
                art != null ? Color.white : new Color(0.18f, 0.32f, 0.22f));
            image.preserveAspect = art != null;
            Stretch(image.rectTransform);
            image.rectTransform.offsetMin = new Vector2(4f, 4f);
            image.rectTransform.offsetMax = new Vector2(-4f, -4f);
            return image;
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

        /// <summary>一张牌。点下去就是这张的编号。左右两家把 turn 设成 90 或 -90，牌跟着侧过来。</summary>
        public static Button Face(Transform parent, Sprite sprite, Font font, byte tile, float width, float height,
            int size, UnityAction click, float turn = 0f)
        {
            var front = MjArt.Front();
            var mark = MjArt.Face(tile);
            if (mark == null)
            {
                return GlyphFace(parent, sprite, font, tile, width, height, size, click);
            }

            var go = new GameObject("Tile", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var hit = go.GetComponent<Image>();
            hit.sprite = sprite;
            hit.color = new Color(1f, 1f, 1f, 0f);
            hit.raycastTarget = click != null;
            var button = go.AddComponent<Button>();
            button.targetGraphic = hit;
            if (click != null)
            {
                button.onClick.AddListener(click);
            }

            if (front != null)
            {
                var body = Paint(go.transform, front, width, height, turn);
                if (mark != null)
                {
                    var ink = Paint(body, mark, width, height, 0f);
                    Stretch(ink);
                }
            }
            else
            {
                hit.color = Paper;
                Paint(go.transform, mark, width, height, turn);
            }

            Place(hit.rectTransform, 0f, 0f, width, height);
            return button;
        }

        /// <summary>扣着的牌背。没有牌背图就退回绿块。</summary>
        public static Image Hidden(Transform parent, Sprite sprite, float width, float height, float turn = 0f)
        {
            var back = MjArt.Back();
            var root = Block(parent, sprite, new Color(1f, 1f, 1f, 0f));
            Place(root.rectTransform, 0f, 0f, width, height);
            if (back == null)
            {
                root.color = Back;
                return root;
            }

            root.raycastTarget = false;
            Paint(root.transform, back, width, height, turn);
            return root;
        }

        /// <summary>字牌。万条筒分色。</summary>
        private static Button GlyphFace(Transform parent, Sprite sprite, Font font, byte tile, float width, float height,
            int size, UnityAction click)
        {
            var button = Button(parent, sprite, font, Glyph(tile), size, Paper, click, false);
            var label = button.GetComponentInChildren<Text>();
            label.color = Ink(tile);
            Place(button.GetComponent<RectTransform>(), 0f, 0f, width, height);
            return button;
        }

        /// <summary>一张图。侧放时先换成竖的尺寸再转，转完仍占原来的宽和高。</summary>
        private static RectTransform Paint(Transform parent, Sprite art, float width, float height, float turn)
        {
            var go = new GameObject("Art", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = art;
            image.color = Color.white;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var rect = image.rectTransform;
            if (Mathf.Abs(turn) > 0.1f)
            {
                Place(rect, 0f, 0f, height, width);
                rect.localEulerAngles = new Vector3(0f, 0f, turn);
            }
            else
            {
                Place(rect, 0f, 0f, width, height);
            }

            return rect;
        }

        /// <summary>牌面两个字。一万、一条、东。</summary>
        public static string Glyph(byte tile)
        {
            if (tile >= Glyphs.Length)
            {
                return "";
            }

            return Glyphs[tile];
        }

        private static string[] MakeGlyphs()
        {
            var all = new string[MjTile.KindCount];
            var digits = "一二三四五六七八九";
            for (var i = 0; i < 27; i++)
            {
                var suit = i < 9 ? "万" : i < 18 ? "条" : "筒";
                all[i] = digits[i % 9] + suit;
            }

            all[27] = "东";
            all[28] = "南";
            all[29] = "西";
            all[30] = "北";
            all[31] = "中";
            all[32] = "发";
            all[33] = "白";
            return all;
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
