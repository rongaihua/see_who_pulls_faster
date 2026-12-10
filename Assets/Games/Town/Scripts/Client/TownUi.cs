//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 经营主页和局内共用的文字、按钮摆放
//---

using UnityEngine;
using UnityEngine.UI;

namespace Town.Client
{

    /// <summary>界面小工具。只在搭界面时用。</summary>
    public static class TownUi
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

        /// <summary>一块纯色。菱形和方块都走这里。</summary>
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
    }
}
