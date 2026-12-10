//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇主页。八张图，赢过一张再开下一张
//---

using UnityEngine;
using UnityEngine.UI;
using ZaoYu.Common;

namespace ZaoYu.Client
{

    /// <summary>选图。没打完的那张可以继续或重开。</summary>
    public sealed class ZaoYuHomeView : MonoBehaviour
    {

        private static readonly Color ButtonColor = new Color(0.22f, 0.24f, 0.32f);
        private static readonly Color OpenColor = new Color(0.28f, 0.32f, 0.22f);
        private static readonly Color HeldColor = new Color(0.36f, 0.30f, 0.16f);
        private static readonly Color LockColor = new Color(0.18f, 0.18f, 0.20f);

        /// <summary>把标题和八张图的按钮摆出来。</summary>
        public void Init(ZaoYuEntry entry)
        {
            var root = transform;
            ZaoYuUi.Stretch((RectTransform)root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = ZaoYuSave.Data;
            var wins = data != null ? data.wins : 0;
            var losses = data != null ? data.losses : 0;
            var record = "赢 " + wins + "    输 " + losses;
            var title = ZaoYuUi.Label(root, font, "遭遇", 72);
            ZaoYuUi.Place(title.rectTransform, 0f, 460f, 800f, 90f);
            var line = ZaoYuUi.Label(root, font, record, 32);
            ZaoYuUi.Place(line.rectTransform, 0f, 390f, 1200f, 48f);
            var hint = ZaoYuUi.Label(root, font, "八张小图。枪克骑，丘上的弓打得远。只往前冲，多半会输。", 28);
            ZaoYuUi.Place(hint.rectTransform, 0f, 330f, 1500f, 40f);

            var top = 220f;
            if (data != null && data.run != null)
            {
                var name = ZaoYuMaps.Get(data.run.map).Name;
                var cont = ZaoYuUi.Button(root, sprite, font, "继续  " + name, 32, ButtonColor, entry.ContinueRun);
                ZaoYuUi.Place(cont.image.rectTransform, -280f, top, 520f, 88f);
                var again = ZaoYuUi.Button(root, sprite, font, "重开  " + name, 32, ButtonColor, entry.Restart);
                ZaoYuUi.Place(again.image.rectTransform, 280f, top, 520f, 88f);
                top = 100f;
            }

            for (var i = 0; i < ZaoYuMaps.Count; i++)
            {
                var index = i;
                var map = ZaoYuMaps.Get(i);
                var open = data != null && i < data.unlocked;
                var held = data != null && data.held != null && i < data.held.Length && data.held[i] != 0;
                var label = map.Name;
                if (!open)
                {
                    label = label + "  未开";
                }
                else if (held)
                {
                    label = label + "  已过";
                }

                var color = !open ? LockColor : held ? HeldColor : OpenColor;
                var button = ZaoYuUi.Button(root, sprite, font, label, 30, color, () => entry.StartMap(index));
                if (!open)
                {
                    button.interactable = false;
                }

                var col = i % 2;
                var row = i / 2;
                ZaoYuUi.Place(button.image.rectTransform, col == 0 ? -360f : 360f, top - row * 110f, 640f, 96f);
            }

            var hub = ZaoYuUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            ZaoYuUi.Place(hub.image.rectTransform, 0f, -480f, 280f, 80f);
        }
    }
}
