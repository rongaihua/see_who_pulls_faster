//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 竞速主页和赛中共用的文字、按钮摆放
//---

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Race.Client
{

    /// <summary>界面小工具。只在搭界面时用。</summary>
    public static class RaceUi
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

        /// <summary>一块不接射线的色块。</summary>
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

    /// <summary>按住和松开。界面拆掉时这个组件一起没了，不会再改方向。</summary>
    public sealed class RaceHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {

        private Action<bool> mHold;
        private bool mDown;

        /// <summary>按住时回调 true，松开时回调 false。</summary>
        public void Init(Action<bool> hold)
        {
            mHold = hold;
        }

        /// <summary>按下。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            mDown = true;
            if (mHold != null)
            {
                mHold(true);
            }
        }

        /// <summary>松开。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        /// <summary>手指滑出按钮，也算松开。</summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void Release()
        {
            if (!mDown)
            {
                return;
            }

            mDown = false;
            if (mHold != null)
            {
                mHold(false);
            }
        }
    }

    /// <summary>主页上的一条赛道。点下去交给入口开这场。</summary>
    public sealed class RacePick : MonoBehaviour
    {

        private RaceEntry mEntry;
        private int mIndex;

        /// <summary>记住是哪一条。主页搭一次。</summary>
        public void Init(RaceEntry entry, int index)
        {
            mEntry = entry;
            mIndex = index;
        }

        /// <summary>开始这一条。</summary>
        public void Click()
        {
            if (mEntry != null)
            {
                mEntry.StartRace(mIndex);
            }
        }
    }
}
