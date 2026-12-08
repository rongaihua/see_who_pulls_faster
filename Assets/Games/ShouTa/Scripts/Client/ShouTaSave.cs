//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 守塔本地进度：最远波次、胜负，以及一波开始前的布局
//---

using System;
using ShouTa.Common;
using UnityEngine;

namespace ShouTa.Client
{

    /// <summary>一波开始前的布局。没有路上的敌人，避免退出再进把同一波怪再杀一次。</summary>
    [Serializable]
    public sealed class ShouTaRun
    {

        /// <summary>下一波的下标，从 0 开始。</summary>
        public int wave;

        /// <summary>这时的金币。</summary>
        public int gold;

        /// <summary>这时的生命。</summary>
        public int lives;

        /// <summary>每一格的建筑。0 是空的。长度是整张图的格子数。</summary>
        public int[] kinds;
    }

    /// <summary>存档。没打完的布局在 run 里，守住或失守就清掉。</summary>
    [Serializable]
    public sealed class ShouTaSaveData
    {

        /// <summary>开始过的最远一波。还没出过怪是 0。</summary>
        public int best;

        /// <summary>守住次数。</summary>
        public int wins;

        /// <summary>失守次数。</summary>
        public int losses;

        /// <summary>停在两波之间的布局。没有就是 null。</summary>
        public ShouTaRun run;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口在打开时读一次，休息或盖塔时写回。
    /// </summary>
    public static class ShouTaSave
    {

        private const string Key = "shouta.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static ShouTaSaveData Data { get; private set; }

        /// <summary>读一次。</summary>
        public static void Load()
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<ShouTaSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new ShouTaSaveData();
            }

            if (Data.best < 0)
            {
                Data.best = 0;
            }

            if (Data.best > LineCatalog.WaveCount)
            {
                Data.best = LineCatalog.WaveCount;
            }

            var run = Data.run;
            if (run == null)
            {
                return;
            }

            if (run.kinds == null || run.kinds.Length != LineMap.CellCount || run.lives <= 0)
            {
                Data.run = null;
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
