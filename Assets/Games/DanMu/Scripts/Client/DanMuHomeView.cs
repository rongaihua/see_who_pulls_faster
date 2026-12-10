//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 弹幕主页。五关，过一关再开下一关
//---

using UnityEngine;
using UnityEngine.UI;
using DanMu.Common;

namespace DanMu.Client
{

    /// <summary>选关。没打完的那关可以继续。</summary>
    public sealed class DanMuHomeView : MonoBehaviour
    {

        private static readonly Color ButtonColor = new Color(0.16f, 0.22f, 0.32f);
        private static readonly Color OpenColor = new Color(0.20f, 0.32f, 0.38f);
        private static readonly Color HeldColor = new Color(0.36f, 0.28f, 0.16f);
        private static readonly Color LockColor = new Color(0.16f, 0.16f, 0.18f);

        /// <summary>把标题和五关的按钮摆出来。</summary>
        public void Init(DanMuEntry entry)
        {
            var root = transform;
            DanMuUi.Stretch((RectTransform)root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = DanMuSave.Data;
            var wins = data != null ? data.wins : 0;
            var losses = data != null ? data.losses : 0;
            var best = 0;
            if (data != null && data.bestGraze != null)
            {
                for (var i = 0; i < data.bestGraze.Length; i++)
                {
                    best += data.bestGraze[i];
                }
            }

            var title = DanMuUi.Label(root, font, "弹幕", 80);
            DanMuUi.Place(title.rectTransform, 0f, 860f, 800f, 90f);
            var line = DanMuUi.Label(root, font, "过关 " + wins + "    失手 " + losses + "    擦弹 " + best, 32);
            DanMuUi.Place(line.rectTransform, 0f, 760f, 900f, 44f);
            var hint = DanMuUi.Label(root, font, "拖动自机。擦到弹加分，挨打掉残机。站着不动会被打死。", 28);
            DanMuUi.Place(hint.rectTransform, 0f, 680f, 960f, 70f);

            var top = 500f;
            var step = 125f;
            if (data != null && data.run != null)
            {
                var name = DanMuCatalog.Name(data.run.stage);
                var cont = DanMuUi.Button(root, sprite, font, "继续  " + name, 34, ButtonColor, entry.ContinueRun);
                DanMuUi.Place(cont.image.rectTransform, 0f, 560f, 640f, 96f);
                top = 400f;
                step = 120f;
            }

            for (var i = 0; i < DanMuCatalog.StageCount; i++)
            {
                var index = i;
                var open = data != null && i < data.unlocked;
                var held = data != null && data.cleared != null && i < data.cleared.Length && data.cleared[i] != 0;
                var label = DanMuCatalog.Name(i);
                if (!open)
                {
                    label = label + "  未开";
                }
                else if (held)
                {
                    label = label + "  已过";
                }

                var color = !open ? LockColor : held ? HeldColor : OpenColor;
                var button = DanMuUi.Button(root, sprite, font, label, 34, color, () => entry.StartStage(index));
                if (!open)
                {
                    button.interactable = false;
                }

                DanMuUi.Place(button.image.rectTransform, 0f, top - i * step, 640f, 108f);
            }

            var hub = DanMuUi.Button(root, sprite, font, "返回", 36, ButtonColor, MyGame.HubEntry.OpenHub);
            DanMuUi.Place(hub.image.rectTransform, 0f, -860f, 320f, 90f);
        }
    }
}
