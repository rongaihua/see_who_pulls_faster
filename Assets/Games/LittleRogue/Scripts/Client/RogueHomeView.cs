//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢主页：继续没打完的一局、新开、回总入口
//---

using LittleRogue.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LittleRogue.Client
{

    /// <summary>
    /// 主页。进度从存档读。这个界面关掉就销毁。
    /// </summary>
    public sealed class RogueHomeView : MonoBehaviour
    {

        private static readonly Color PlayColor = new Color(0.55f, 0.32f, 0.18f);
        private static readonly Color ContinueColor = new Color(0.30f, 0.48f, 0.34f);
        private static readonly Color ButtonColor = new Color(0.22f, 0.20f, 0.18f);

        /// <summary>由入口搭一次。</summary>
        public void Init(RogueEntry entry)
        {
            var root = (RectTransform)transform;
            Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = RogueSave.Data;

            var title = Label(root, font, "小地牢", 72);
            Place(title.rectTransform, 0f, 620f, 800f, 100f);

            var record = "最深 " + data.best + " 层    通关 " + data.wins + "    死亡 " + data.deaths;
            var line = Label(root, font, record, 36);
            Place(line.rectTransform, 0f, 500f, 900f, 60f);

            var hint = Label(root, font, "十层。相邻四格走动或攻击。死了从头再来。", 30);
            hint.color = new Color(0.85f, 0.80f, 0.72f);
            Place(hint.rectTransform, 0f, 420f, 900f, 50f);

            if (data.run != null)
            {
                var cont = Button(root, sprite, font, "继续  第 " + (data.run.floor + 1) + " 层", 40, ContinueColor,
                    entry.ContinueRun);
                Place(cont.image.rectTransform, 0f, 220f, 720f, 120f);
            }

            var start = Button(root, sprite, font, "新的冒险", 40, PlayColor, entry.StartNew);
            Place(start.image.rectTransform, 0f, data.run != null ? 60f : 160f, 720f, 120f);

            var hub = Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            Place(hub.image.rectTransform, 0f, -640f, 280f, 96f);
        }

        private static Text Label(Transform parent, Font font, string text, int size)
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
            return label;
        }

        private static Button Button(Transform parent, Sprite sprite, Font font, string title, int size, Color color,
            UnityEngine.Events.UnityAction click)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            var label = Label(go.transform, font, title, size);
            label.raycastTarget = false;
            Stretch(label.rectTransform);
            return button;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
