//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 蹬墙主页：继续、滑动选关、回总入口
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WallKick.Common;

namespace WallKick.Client
{

    /// <summary>
    /// 主页。进度从存档读，点哪一关由入口把人放到出生点。这个界面关掉就销毁。
    /// </summary>
    public sealed class WallHomeView : MonoBehaviour
    {

        private static readonly Color PlayColor = new Color(0.25f, 0.45f, 0.62f);
        private static readonly Color ClearedColor = new Color(0.28f, 0.42f, 0.36f);
        private static readonly Color CurrentColor = new Color(0.72f, 0.55f, 0.22f);
        private static readonly Color LockedColor = new Color(0.22f, 0.24f, 0.28f);
        private static readonly Color ButtonColor = new Color(0.20f, 0.22f, 0.26f);

        /// <summary>由入口搭一次。</summary>
        public void Init(WallEntry entry)
        {
            var root = (RectTransform)transform;
            WallUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;

            var title = WallUi.Label(root, font, "蹬墙", 72);
            WallUi.Place(title.rectTransform, 0f, 820f, 800f, 90f);

            var done = WallSave.ClearedCount(WallLevels.Count);
            var progress = WallUi.Label(root, font, "已通过 " + done + " / " + WallLevels.Count, 36);
            WallUi.Place(progress.rectTransform, 0f, 730f, 800f, 50f);

            var hint = WallUi.Label(root, font, "贴着墙时再跳一次，就会蹬开。掉下去这一关重来。", 30);
            hint.color = new Color(0.78f, 0.82f, 0.88f);
            WallUi.Place(hint.rectTransform, 0f, 660f, 960f, 44f);

            var resume = WallSave.ResumeIndex(WallLevels.Count);
            var cont = WallUi.Button(root, sprite, font, "继续  第 " + (resume + 1) + " 关", 40, PlayColor,
                () => entry.StartLevel(resume));
            WallUi.Place(cont.image.rectTransform, 0f, 540f, 720f, 100f);

            const int columns = 5;
            const float cell = 150f;
            const float gap = 16f;
            const float gridTop = 470f;
            const float gridBottom = -790f;
            var rowCount = (WallLevels.Count + columns - 1) / columns;
            var gridW = columns * cell + (columns - 1) * gap;
            var gridH = rowCount * cell + (rowCount - 1) * gap;
            var viewH = gridTop - gridBottom;

            var viewportGo = new GameObject("Levels", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image),
                typeof(RectMask2D), typeof(ScrollRect));
            viewportGo.transform.SetParent(root, false);
            var viewport = (RectTransform)viewportGo.transform;
            WallUi.Place(viewport, 0f, (gridTop + gridBottom) * 0.5f, gridW + 80f, viewH);
            var panel = viewportGo.GetComponent<Image>();
            panel.sprite = sprite;
            panel.color = new Color(1f, 1f, 1f, 0f);
            panel.raycastTarget = true;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(viewport, false);
            var content = (RectTransform)contentGo.transform;
            content.anchorMin = new Vector2(0.5f, 1f);
            content.anchorMax = new Vector2(0.5f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(gridW, gridH);

            var scroll = viewportGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = gridH > viewH;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            scroll.inertia = true;

            var stride = cell + gap;
            for (var i = 0; i < WallLevels.Count; i++)
            {
                var index = i;
                var col = index % columns;
                var row = index / columns;
                var x = -gridW * 0.5f + cell * 0.5f + col * stride;
                var y = gridH * 0.5f - cell * 0.5f - row * stride;
                var unlocked = WallSave.IsUnlocked(index);
                var cleared = WallSave.IsCleared(index, WallLevels.Count);
                Color color;
                if (!unlocked)
                {
                    color = LockedColor;
                }
                else if (index == resume)
                {
                    color = CurrentColor;
                }
                else if (cleared)
                {
                    color = ClearedColor;
                }
                else
                {
                    color = PlayColor;
                }

                var label = unlocked ? (index + 1).ToString() : "·";
                var button = WallUi.Button(content, sprite, font, label, 40, color, () => entry.StartLevel(index));
                button.interactable = unlocked;
                WallUi.Place(button.image.rectTransform, x, y, cell, cell);
                if (scroll.vertical)
                {
                    button.gameObject.AddComponent<WallListDrag>().Init(scroll);
                }
            }

            if (scroll.vertical)
            {
                var max = gridH - viewH;
                var target = resume / columns * stride;
                if (target > max)
                {
                    target = max;
                }

                scroll.verticalNormalizedPosition = max > 1f ? 1f - target / max : 1f;
            }

            var hub = WallUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            WallUi.Place(hub.image.rectTransform, 0f, -860f, 280f, 96f);
        }
    }

    /// <summary>
    /// 关卡按钮上的拖动交给这一份列表。点按仍由按钮自己收下。界面关掉时跟按钮一起销毁。
    /// </summary>
    public sealed class WallListDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {

        private ScrollRect mScroll;

        /// <summary>列表在主页搭好时交进来。</summary>
        public void Init(ScrollRect scroll)
        {
            mScroll = scroll;
        }

        /// <summary>开始拖。</summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (mScroll != null)
            {
                mScroll.OnBeginDrag(eventData);
            }
        }

        /// <summary>拖动中。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (mScroll != null)
            {
                mScroll.OnDrag(eventData);
            }
        }

        /// <summary>松手。</summary>
        public void OnEndDrag(PointerEventData eventData)
        {
            if (mScroll != null)
            {
                mScroll.OnEndDrag(eventData);
            }
        }
    }
}
