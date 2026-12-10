//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 经营主页：八张图、继续没打完的镇、回总入口
//---

using Town.Common;
using UnityEngine;

namespace Town.Client
{

    /// <summary>主页。选一张已经开放的图，或接着上次的建筑。</summary>
    public sealed class TownHomeView : MonoBehaviour
    {

        private static readonly Color ButtonColor = new Color(0.18f, 0.32f, 0.24f);
        private static readonly Color LockedColor = new Color(0.22f, 0.24f, 0.22f);
        private static readonly Color DoneColor = new Color(0.20f, 0.42f, 0.28f);

        /// <summary>摆主页。入口持有进度。</summary>
        public void Init(TownEntry entry)
        {
            var root = transform;
            TownUi.Stretch((RectTransform)root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = TownSave.Data;
            var held = 0;
            if (data != null && data.held != null)
            {
                for (var i = 0; i < data.held.Length; i++)
                {
                    if (data.held[i] != 0)
                    {
                        held++;
                    }
                }
            }

            var record = "已守住 " + held + " 张";
            if (data != null)
            {
                record = record + "    守住 " + data.wins + "    未成 " + data.losses;
            }

            var title = TownUi.Label(root, font, "经营", 72);
            TownUi.Place(title.rectTransform, 0f, 460f, 800f, 90f);
            var line = TownUi.Label(root, font, record, 32);
            TownUi.Place(line.rectTransform, 0f, 390f, 1200f, 48f);
            var hint = TownUi.Label(root, font, "八张图。人沿路去市场，粮和水要运得到。守住一张再开下一张。", 28);
            TownUi.Place(hint.rectTransform, 0f, 330f, 1400f, 40f);

            var top = 220f;
            if (data != null && data.run != null)
            {
                var map = TownMaps.Get(data.run.map);
                var name = map != null ? map.Name : "这一张";
                var cont = TownUi.Button(root, sprite, font, "继续  " + name, 32, ButtonColor, entry.ContinueRun);
                TownUi.Place(cont.image.rectTransform, -280f, top, 520f, 88f);
                var again = TownUi.Button(root, sprite, font, "重开  " + name, 32, ButtonColor, entry.Restart);
                TownUi.Place(again.image.rectTransform, 280f, top, 520f, 88f);
                top = 100f;
            }

            var unlocked = data != null ? data.unlocked : 1;
            for (var i = 0; i < TownMaps.Count; i++)
            {
                var index = i;
                var map = TownMaps.Get(i);
                var open = i < unlocked;
                var done = data != null && data.held != null && i < data.held.Length && data.held[i] != 0;
                var label = map.Name;
                if (!open)
                {
                    label = label + "  未开";
                }
                else if (done)
                {
                    label = label + "  已过";
                }
                else
                {
                    label = label + "  " + map.GoalPeople + "人";
                }

                var color = !open ? LockedColor : done ? DoneColor : ButtonColor;
                var col = i % 2;
                var row = i / 2;
                UnityEngine.Events.UnityAction openMap = null;
                if (open)
                {
                    openMap = () => entry.StartMap(index);
                }

                var button = TownUi.Button(root, sprite, font, label, 30, color, openMap);
                if (!open)
                {
                    button.interactable = false;
                }

                TownUi.Place(button.image.rectTransform, col == 0 ? -360f : 360f, top - row * 110f, 640f, 96f);
            }

            var hub = TownUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            TownUi.Place(hub.image.rectTransform, 0f, -480f, 280f, 80f);
        }
    }
}
