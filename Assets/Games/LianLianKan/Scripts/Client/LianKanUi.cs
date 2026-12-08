//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看运行时界面的色块和文字。不持有局面，也不持有贴图
//---

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LianLianKan.Client
{

    /// <summary>
    /// 主页和局内共用的摆法。贴图和字体由入口持有，这里每次用调用方传进来的那一份。
    /// </summary>
    public static class LianKanUi
    {

        /// <summary>铺满父节点。</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>一块纯色。</summary>
        public static Image Panel(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.rectTransform.localScale = Vector3.one;
            return image;
        }

        /// <summary>一张保持比例的图。贴图由调用方持有。</summary>
        public static Image Icon(string name, Transform parent, Sprite sprite, Color color)
        {
            var image = Panel(name, parent, sprite, color);
            image.preserveAspect = true;
            return image;
        }

        /// <summary>一行字。</summary>
        public static Text Label(string name, Transform parent, Font font, string text, int size, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.alignment = align;
            label.color = Color.white;
            label.text = text;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        /// <summary>色块按钮，文字铺在上面，不挡点击。</summary>
        public static Button Button(string name, Transform parent, Sprite sprite, Font font, string title, int size,
            Color color, UnityAction click, Color labelColor)
        {
            var image = Panel(name, parent, sprite, color);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            var label = Label("Label", image.transform, font, title, size, TextAnchor.MiddleCenter);
            label.color = labelColor;
            label.raycastTarget = false;
            Stretch(label.rectTransform);
            return button;
        }
    }
}
