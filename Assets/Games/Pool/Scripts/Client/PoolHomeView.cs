//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 台球主页。看胜负，开始一局
//---

using UnityEngine;
using UnityEngine.UI;

namespace Pool.Client
{

    /// <summary>胜负和开局。按钮在打开时搭一次。</summary>
    public sealed class PoolHomeView : MonoBehaviour
    {

        /// <summary>摆标题、战绩、开局和返回。</summary>
        public void Init(PoolEntry entry)
        {
            var font = entry.Font;
            var sprite = entry.Sprite;
            var title = PoolUi.Label(transform, font, "台球", 72);
            PoolUi.Place(title.rectTransform, 0f, 240f, 800f, 80f);
            var score = PoolUi.Label(transform, font, ScoreLine(), 40);
            PoolUi.Place(score.rectTransform, 0f, 140f, 900f, 48f);
            var hint = PoolUi.Label(transform, font, "八球。清完自己的球，再把黑8打进。", 32);
            PoolUi.Place(hint.rectTransform, 0f, 70f, 920f, 44f);

            var go = PoolUi.Button(transform, sprite, font, "开始一局", 40, new Color(0.12f, 0.38f, 0.32f),
                entry.StartMatch);
            PoolUi.Place(go.GetComponent<RectTransform>(), 0f, -60f, 640f, 100f);

            var back = PoolUi.Button(transform, sprite, font, "返回", 40, new Color(0.22f, 0.26f, 0.28f),
                MyGame.HubEntry.OpenHub);
            PoolUi.Place(back.GetComponent<RectTransform>(), 0f, -240f, 360f, 88f);
        }

        private static string ScoreLine()
        {
            var data = PoolSave.Data;
            if (data == null || (data.wins <= 0 && data.losses <= 0))
            {
                return "还没打完过一局";
            }

            return "赢 " + data.wins + " 局，输 " + data.losses + " 局";
        }
    }
}
