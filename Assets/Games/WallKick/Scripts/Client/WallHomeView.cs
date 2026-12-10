//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 蹬墙主页：继续、选已解锁的关、回总入口
//---

using UnityEngine;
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
            const float gap = 12f;
            const float gridTop = 450f;
            const float gridBottom = -750f;
            var rows = (WallLevels.Count + columns - 1) / columns;
            var cell = (gridTop - gridBottom - (rows - 1) * gap) / rows;
            if (cell > 150f)
            {
                cell = 150f;
            }

            var gridW = columns * cell + (columns - 1) * gap;
            var originY = gridTop;
            for (var i = 0; i < WallLevels.Count; i++)
            {
                var index = i;
                var col = index % columns;
                var row = index / columns;
                var x = -gridW * 0.5f + cell * 0.5f + col * (cell + gap);
                var y = originY - cell * 0.5f - row * (cell + gap);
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
                var button = WallUi.Button(root, sprite, font, label, 40, color, () => entry.StartLevel(index));
                button.interactable = unlocked;
                WallUi.Place(button.image.rectTransform, x, y, cell, cell);
            }

            var hub = WallUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            WallUi.Place(hub.image.rectTransform, 0f, -860f, 280f, 96f);
        }
    }
}
