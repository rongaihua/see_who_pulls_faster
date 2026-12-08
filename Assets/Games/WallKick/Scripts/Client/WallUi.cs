//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 蹬墙的主页和局内共用的文字、按钮摆放
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WallKick.Client
{

    /// <summary>界面小工具。只在搭界面时用，不进每拍。</summary>
    public static class WallUi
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
            var image = Block(parent, sprite, title, color);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            var label = Label(image.transform, font, title, size);
            Stretch(label.rectTransform);
            return button;
        }

        /// <summary>按住才算按住的键。跳、左、右都用这个。</summary>
        public static WallHold Hold(Transform parent, Sprite sprite, Font font, string title, int size, Color color)
        {
            var image = Block(parent, sprite, title, color);
            var hold = image.gameObject.AddComponent<WallHold>();
            var label = Label(image.transform, font, title, size);
            Stretch(label.rectTransform);
            return hold;
        }

        private static Image Block(Transform parent, Sprite sprite, string title, Color color)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            return image;
        }
    }

    /// <summary>
    /// 按住和松开。按下的那一下由对局在真正推进一步时取走，中间没推进的帧不会丢掉。
    /// </summary>
    public sealed class WallHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {

        /// <summary>手指还按着。</summary>
        public bool Held;

        /// <summary>有一次按下还没被对局取走。</summary>
        public bool Pressed;

        /// <summary>按下。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            Held = true;
            Pressed = true;
        }

        /// <summary>松开。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            Held = false;
        }
    }
}
