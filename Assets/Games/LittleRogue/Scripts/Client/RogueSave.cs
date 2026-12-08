//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢本地进度：最深层、通关、死亡，以及没打完的一局
//---

using System;
using LittleRogue.Common;
using UnityEngine;

namespace LittleRogue.Client
{

    /// <summary>存档。没打完的一局在 run 里，死了或通关就清掉。</summary>
    [Serializable]
    public sealed class RogueSaveData
    {

        /// <summary>到达过的最深层。还没玩过是 0。</summary>
        public int best;

        /// <summary>通关次数。</summary>
        public int wins;

        /// <summary>死亡次数。</summary>
        public int deaths;

        /// <summary>没打完的一局。没有就是 null。</summary>
        public RogueRun run;
    }

    /// <summary>
    /// 进度在 PlayerPrefs 的一段 JSON 里。入口打开时读一次，离开或换层时写回。
    /// </summary>
    public static class RogueSave
    {

        private const string Key = "littlerogue.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static RogueSaveData Data { get; private set; }

        /// <summary>读一次。</summary>
        public static void Load()
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<RogueSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new RogueSaveData();
            }

            if (Data.best < 0)
            {
                Data.best = 0;
            }

            if (Data.best > RogueCatalog.Floors)
            {
                Data.best = RogueCatalog.Floors;
            }
        }

        /// <summary>写回。</summary>
        public static void Save()
        {
            if (Data == null)
            {
                return;
            }

            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }
    }
}
