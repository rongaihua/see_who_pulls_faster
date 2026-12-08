//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 守塔主页：继续没打完的布局、新开、回总入口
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
        private static readonly Color ContinueColor = new Color(0.30f, 0.48f, 0.34f);
        private static readonly Color ButtonColor = new Color(0.20f, 0.22f, 0.26f);

        /// <summary>由入口搭一次。</summary>
        public void Init(ShouTaEntry entry)
        {
            var root = (RectTransform)transform;
            ShouTaUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = ShouTaSave.Data;

            var title = ShouTaUi.Label(root, font, "守塔", 72);
            ShouTaUi.Place(title.rectTransform, 0f, 640f, 800f, 100f);

            var record = "最远第 " + data.best + " 波    守住 " + data.wins + "    失守 " + data.losses;
            var line = ShouTaUi.Label(root, font, record, 36);
            ShouTaUi.Place(line.rectTransform, 0f, 520f, 960f, 60f);

            var hint = ShouTaUi.Label(root, font, "十种建筑，二十波。漏掉的敌人扣生命。", 30);
            hint.color = new Color(0.78f, 0.84f, 0.82f);
            ShouTaUi.Place(hint.rectTransform, 0f, 440f, 960f, 50f);

            if (data.run != null)
            {
                var cont = ShouTaUi.Button(root, sprite, font, "继续  第 " + (data.run.wave + 1) + " 波", 40,
                    ContinueColor, entry.ContinueRun);
                ShouTaUi.Place(cont.image.rectTransform, 0f, 240f, 720f, 120f);
            }

            var start = ShouTaUi.Button(root, sprite, font, "重新防守", 40, PlayColor, entry.StartNew);
            ShouTaUi.Place(start.image.rectTransform, 0f, data.run != null ? 80f : 180f, 720f, 120f);

            var hub = ShouTaUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            ShouTaUi.Place(hub.image.rectTransform, 0f, -640f, 280f, 96f);
        }
    }
}
