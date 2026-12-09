//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 竞速成绩。只在一场跑完或超时时写，不记车的位置
//---

using System;
using Race.Common;
using UnityEngine;

namespace Race.Client
{

    /// <summary>赢过几场、输过几场，每条赛道的最好成绩，以及开放到第几条。</summary>
    [Serializable]
    public sealed class RaceSaveData
    {

        /// <summary>你拿第一的场数。</summary>
        public int wins;

        /// <summary>没拿第一，或超时的场数。</summary>
        public int losses;

        /// <summary>已经开放的赛道条数。从 1 开始。</summary>
        public int unlocked;

        /// <summary>每条赛道的最好成绩，秒。0 表示还没跑完过。</summary>
        public float[] best;
    }

    /// <summary>进度在 PlayerPrefs 的一段 JSON 里。入口打开时读一次。</summary>
    public static class RaceSave
    {

        private const string Key = "race.save.v1";

        /// <summary>当前成绩。Load 之后才有。</summary>
        public static RaceSaveData Data { get; private set; }

        /// <summary>读一次。坏掉的档按第一条赛道、零成绩开始。</summary>
        public static void Load()
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<RaceSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new RaceSaveData();
            }

            if (Data.wins < 0)
            {
                Data.wins = 0;
            }

            if (Data.losses < 0)
            {
                Data.losses = 0;
            }

            if (Data.unlocked < 1)
            {
                Data.unlocked = 1;
            }
            else if (Data.unlocked > RaceTracks.Count)
            {
                Data.unlocked = RaceTracks.Count;
            }

            var best = Data.best;
            if (best == null || best.Length != RaceTracks.Count)
            {
                var next = new float[RaceTracks.Count];
                if (best != null)
                {
                    var n = best.Length < next.Length ? best.Length : next.Length;
                    for (var i = 0; i < n; i++)
                    {
                        next[i] = best[i];
                    }
                }

                Data.best = next;
            }
        }

        /// <summary>
        /// 这一场结束了。跑完才记成绩并开放下一条，超时只记一场失利。
        /// </summary>
        public static void Mark(int track, int place, float time, bool finished)
        {
            var data = Data;
            if (data == null || track < 0 || track >= RaceTracks.Count)
            {
                return;
            }

            if (finished)
            {
                if (place == 1)
                {
                    data.wins++;
                }
                else
                {
                    data.losses++;
                }

                if (data.best[track] <= 0f || time < data.best[track])
                {
                    data.best[track] = time;
                }

                if (data.unlocked == track + 1 && data.unlocked < RaceTracks.Count)
                {
                    data.unlocked++;
                }
            }
            else
            {
                data.losses++;
            }

            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}
