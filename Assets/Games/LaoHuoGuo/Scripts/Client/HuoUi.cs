//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊界面上的字和按钮
//---

using UnityEngine;
using UnityEngine.UI;

namespace LaoHuoGuo.Client
{

    /// <summary>搭界面用的小工具。</summary>
    public static class HuoUi
    {

        /// <summary>铺满父节点。</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>按中心摆一个矩形。</summary>
        public static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }

        /// <summary>一行字。</summary>
        public static Text Label(Transform parent, Font font, string text, int size)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.22f, 0.12f, 0.08f);
            label.text = text;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>一张图。</summary>
        public static Image Picture(Transform parent, Sprite sprite, Color color)
        {
            return Picture(parent, sprite, color, true);
        }

        /// <summary>一张图。背景要铺满时关掉等比。</summary>
        public static Image Picture(Transform parent, Sprite sprite, Color color, bool preserveAspect)
        {
            var go = new GameObject("Pic", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            image.preserveAspect = preserveAspect;
            return image;
        }

        /// <summary>点一下的按钮。有图就用图，没有就用色块。</summary>
        public static Button Button(Transform parent, Sprite sprite, Font font, string title, int size, Color color,
            UnityEngine.Events.UnityAction click)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = Image.Type.Simple;
            image.preserveAspect = sprite != null;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            if (!string.IsNullOrEmpty(title))
            {
                var label = Label(go.transform, font, title, size);
                Stretch(label.rectTransform);
            }

            return button;
        }
    }
}
