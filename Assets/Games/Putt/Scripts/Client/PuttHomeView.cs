//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 推杆记分卡。继续没打完的洞，点已解开的洞重打
//---

using Putt.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Putt.Client
{

    /// <summary>十八洞的入口。按钮在打开时搭一次。</summary>
    public sealed class PuttHomeView : MonoBehaviour
    {

        private static readonly float[] Cols = { -320f, -160f, 0f, 160f, 320f };

        /// <summary>摆标题、继续、洞号和返回。</summary>
        public void Init(PuttEntry entry)
        {
            var font = entry.Font;
            var sprite = entry.Sprite;
            var title = PuttUi.Label(transform, font, "推杆", 72);
            PuttUi.Place(title.rectTransform, 0f, 840f, 800f, 90f);
            var score = PuttUi.Label(transform, font, ScoreLine(), 36);
            PuttUi.Place(score.rectTransform, 0f, 740f, 900f, 56f);

            var frontier = PuttSave.Frontier();
            var continueTitle = frontier >= 0 ? "继续第 " + (frontier + 1) + " 洞" : "再打第一洞";
            var openAt = frontier >= 0 ? frontier : 0;
            var go = PuttUi.Button(transform, sprite, font, continueTitle, 40, new Color(0.16f, 0.46f, 0.24f),
                () => entry.OpenHole(openAt));
            PuttUi.Place(go.GetComponent<RectTransform>(), 0f, 620f, 760f, 120f);

            var data = PuttSave.Data;
            var unlocked = data != null ? data.unlocked : 1;
            var strokes = data != null ? data.strokes : null;
            for (var i = 0; i < PuttHoles.Count; i++)
            {
                var col = i % 5;
                var row = i / 5;
                var done = strokes != null && strokes[i] > 0;
                var open = i < unlocked;
                var caption = (i + 1).ToString();
                if (done)
                {
                    caption = (i + 1) + " · " + strokes[i];
                }

                Color color;
                if (!open)
                {
                    color = new Color(0.22f, 0.24f, 0.22f);
                }
                else if (done)
                {
                    color = new Color(0.15f, 0.36f, 0.42f);
                }
                else
                {
                    color = new Color(0.18f, 0.42f, 0.26f);
                }

                var index = i;
                var button = PuttUi.Button(transform, sprite, font, caption, 32, color,
                    open ? () => entry.OpenHole(index) : (UnityEngine.Events.UnityAction)null);
                button.interactable = open;
                PuttUi.Place(button.GetComponent<RectTransform>(), Cols[col], 440f - row * 150f, 150f, 120f);
            }

            var back = PuttUi.Button(transform, sprite, font, "返回", 40, new Color(0.22f, 0.26f, 0.28f),
                MyGame.HubEntry.OpenHub);
            PuttUi.Place(back.GetComponent<RectTransform>(), 0f, -800f, 420f, 110f);
        }

        private static string ScoreLine()
        {
            var data = PuttSave.Data;
            if (data == null || data.strokes == null)
            {
                return "还没打完过一洞";
            }

            var done = 0;
            var strokes = 0;
            var par = 0;
            for (var i = 0; i < PuttHoles.Count; i++)
            {
                var taken = data.strokes[i];
                if (taken <= 0)
                {
                    continue;
                }

                done++;
                strokes += taken;
                par += PuttHoles.Get(i).Par;
            }

            if (done <= 0)
            {
                return "还没打完过一洞";
            }

            return "完成 " + done + " 洞，" + strokes + " 杆 / 标准 " + par;
        }
    }
}
