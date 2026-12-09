//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 竞速主页。看成绩，选一条已经开放的赛道
//---

using Race.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Race.Client
{

    /// <summary>成绩和选赛道。按钮在打开时搭一次。</summary>
    public sealed class RaceHomeView : MonoBehaviour
    {

        /// <summary>摆标题、战绩、八条赛道和返回。</summary>
        public void Init(RaceEntry entry)
        {
            RaceArt.Load();
            var font = entry.Font;
            var sprite = entry.Sprite;
            var grass = RaceArt.Grass;
            var ground = RaceUi.Block(transform, grass != null ? grass : sprite,
                grass != null ? Color.white : new Color(0.18f, 0.42f, 0.2f));
            if (grass != null)
            {
                ground.type = Image.Type.Tiled;
            }

            RaceUi.Stretch(ground.rectTransform);
            var title = RaceUi.Label(transform, font, "竞速", 72);
            RaceUi.Place(title.rectTransform, 0f, 420f, 800f, 72f);
            var score = RaceUi.Label(transform, font, ScoreLine(), 36);
            RaceUi.Place(score.rectTransform, 0f, 350f, 900f, 44f);

            var data = RaceSave.Data;
            var openCount = data == null ? 1 : data.unlocked;
            for (var i = 0; i < RaceTracks.Count; i++)
            {
                var open = i < openCount;
                var color = open ? new Color(0.55f, 0.16f, 0.13f) : new Color(0.24f, 0.25f, 0.27f);
                var button = RaceUi.Button(transform, sprite, font, TrackLine(i, open), 34, color, null);
                var col = i % 2;
                var row = i / 2;
                RaceUi.Place(button.GetComponent<RectTransform>(), col == 0 ? -400f : 400f, 180f - row * 120f, 640f, 100f);
                if (!open)
                {
                    button.interactable = false;
                    continue;
                }

                var pick = button.gameObject.AddComponent<RacePick>();
                pick.Init(entry, i);
                button.onClick.AddListener(pick.Click);
            }

            var back = RaceUi.Button(transform, sprite, font, "返回", 36, new Color(0.22f, 0.26f, 0.28f),
                MyGame.HubEntry.OpenHub);
            RaceUi.Place(back.GetComponent<RectTransform>(), 0f, -420f, 360f, 80f);
        }

        private static string ScoreLine()
        {
            var data = RaceSave.Data;
            if (data == null || (data.wins <= 0 && data.losses <= 0))
            {
                return "还没跑完过一场";
            }

            return "第一 " + data.wins + " 场，其余 " + data.losses + " 场";
        }

        private static string TrackLine(int index, bool open)
        {
            var track = RaceTracks.Get(index);
            if (!open)
            {
                return track.Name + "  未解锁";
            }

            var data = RaceSave.Data;
            if (data == null || data.best == null || index >= data.best.Length || data.best[index] <= 0f)
            {
                return track.Name;
            }

            return track.Name + "  " + data.best[index].ToString("0.0") + " 秒";
        }
    }
}
