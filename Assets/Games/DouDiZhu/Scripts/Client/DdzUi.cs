//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 斗地主主页和牌桌共用的文字、按钮
//---

using UnityEngine;
using UnityEngine.UI;

namespace DouDiZhu.Client
{

    /// <summary>界面小工具。只在搭界面时用。</summary>
    public static class DdzUi
    {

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
            UnityEngine.Events.UnityAction click)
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
            Stretch(label.rectTransform);
            return button;
        }

        /// <summary>一张头像。图没有就退回色块。turn 为真时加一圈亮边。</summary>
        public static Image Avatar(Transform parent, Sprite fallback, int face, float x, float y, float size, bool turn)
        {
            var frameColor = turn ? new Color(1f, 0.86f, 0.35f, 1f) : new Color(0.08f, 0.12f, 0.1f, 0.92f);
            var frame = Block(parent, fallback, frameColor);
            Place(frame.rectTransform, x, y, size + 8f, size + 8f);
            var art = face >= 0 ? DdzArt.Avatar(face) : null;
            var image = Block(frame.transform, art != null ? art : fallback,
                art != null ? Color.white : new Color(0.22f, 0.28f, 0.24f, 1f));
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
            image.color = new Color(0.96f, 0.96f, 0.93f, 1f);
            var input = go.GetComponent<InputField>();
            var shown = Label(go.transform, font, "", size);
            shown.color = new Color(0.1f, 0.12f, 0.14f, 1f);
            shown.alignment = TextAnchor.MiddleLeft;
            Stretch(shown.rectTransform);
            shown.rectTransform.offsetMin = new Vector2(24f, 6f);
            shown.rectTransform.offsetMax = new Vector2(-24f, -6f);
            var hold = Label(go.transform, font, hint, size);
            hold.color = new Color(0.45f, 0.48f, 0.5f, 1f);
            hold.alignment = TextAnchor.MiddleLeft;
            Stretch(hold.rectTransform);
            hold.rectTransform.offsetMin = new Vector2(24f, 6f);
            hold.rectTransform.offsetMax = new Vector2(-24f, -6f);
            input.textComponent = shown;
            input.placeholder = hold;
            input.text = text ?? "";
            return input;
        }
    }
}
