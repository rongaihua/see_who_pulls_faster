//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔主页：八张图、继续没打完的布局、回总入口
//---

using ShouTa.Common;
using UnityEngine;

namespace ShouTa.Client
{

    /// <summary>
    /// 主页。进度从存档读。这个界面关掉就销毁。
    /// </summary>
    public sealed class ShouTaHomeView : MonoBehaviour
    {

        private static readonly Color PlayColor = new Color(0.18f, 0.42f, 0.40f);
        private static readonly Color HeldColor = new Color(0.22f, 0.36f, 0.30f);
        private static readonly Color ContinueColor = new Color(0.30f, 0.48f, 0.34f);
        private static readonly Color LockedColor = new Color(0.16f, 0.17f, 0.19f);
        private static readonly Color ButtonColor = new Color(0.20f, 0.22f, 0.26f);

        /// <summary>由入口搭一次。</summary>
        public void Init(ShouTaEntry entry)
        {
            var root = (RectTransform)transform;
            ShouTaUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = ShouTaSave.Data;
            var held = 0;
            if (data.held != null)
            {
                for (var i = 0; i < data.held.Length && i < LineMaps.Count; i++)
                {
                    if (data.held[i] != 0)
                    {
                        held++;
                    }
                }
            }

            var title = ShouTaUi.Label(root, font, "守塔", 72);
            ShouTaUi.Place(title.rectTransform, 0f, 860f, 800f, 90f);

            var record = "守住 " + held + " / " + LineMaps.Count + " 张    胜利 " + data.wins + "    失守 " + data.losses;
            var line = ShouTaUi.Label(root, font, record, 32);
            ShouTaUi.Place(line.rectTransform, 0f, 770f, 1000f, 52f);

            var hint = ShouTaUi.Label(root, font, "每张二十波。守住一张再开下一张。", 28);
            hint.color = new Color(0.78f, 0.84f, 0.82f);
            ShouTaUi.Place(hint.rectTransform, 0f, 710f, 1000f, 44f);

            var top = 600f;
            if (data.run != null)
            {
                var map = LineMaps.Get(data.run.map);
                var cont = ShouTaUi.Button(root, sprite, font,
                    "继续  " + map.Name + "  第 " + (data.run.wave + 1) + " 波", 36, ContinueColor, entry.ContinueRun);
                ShouTaUi.Place(cont.image.rectTransform, 0f, top, 860f, 96f);
                top -= 112f;
                var again = ShouTaUi.Button(root, sprite, font, "重开  " + map.Name, 32, ButtonColor, entry.Restart);
                ShouTaUi.Place(again.image.rectTransform, 0f, top, 860f, 84f);
                top -= 110f;
            }

            var step = data.run != null ? 118f : 136f;
            var height = data.run != null ? 108f : 124f;
            for (var i = 0; i < LineMaps.Count; i++)
            {
                var index = i;
                var open = i < data.unlocked;
                var map = LineMaps.Get(i);
                var label = map.Name;
                if (open && data.held != null && i < data.held.Length && data.held[i] != 0)
                {
                    label = map.Name + "  已守住";
                }

                var color = open ? PlayColor : LockedColor;
                if (open && data.held != null && i < data.held.Length && data.held[i] != 0)
                {
                    color = HeldColor;
                }

                var col = i % 2;
                var row = i / 2;
                var button = ShouTaUi.Button(root, sprite, font, label, 32, color, () => entry.StartMap(index));
                button.interactable = open;
                var x = col == 0 ? -230f : 230f;
                var y = top - row * step;
                ShouTaUi.Place(button.image.rectTransform, x, y, 440f, height);
            }

            var hub = ShouTaUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            ShouTaUi.Place(hub.image.rectTransform, 0f, -880f, 280f, 88f);
        }
    }
}
