//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔本地进度：开到第几张图、每张图的波次，以及一波开始前的布局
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

        /// <summary>哪一张图。下标从 0 开始。</summary>
        public int map;

        /// <summary>下一波的下标，从 0 开始。</summary>
        public int wave;

        /// <summary>这时的金币。</summary>
        public int gold;

        /// <summary>这时的生命。</summary>
        public int lives;

        /// <summary>每一格的建筑。0 是空的。长度是这一张图的格子数。</summary>
        public int[] kinds;
    }

    /// <summary>存档。没打完的布局在 run 里，守住或失守就清掉。</summary>
    [Serializable]
    public sealed class ShouTaSaveData
    {

        /// <summary>可以打到第几张。1 表示只有第一张。</summary>
        public int unlocked = 1;

        /// <summary>守住次数。同一张再守一次也算。</summary>
        public int wins;

        /// <summary>失守次数。</summary>
        public int losses;

        /// <summary>每张图开始过的最远一波。还没出过怪是 0。</summary>
        public int[] far;

        /// <summary>这一张已经守住过是 1。</summary>
        public int[] held;

        /// <summary>停在两波之间的布局。没有就是 null。</summary>
        public ShouTaRun run;
    }

    /// <summary>旧存档。只有一张图时的字段。</summary>
    [Serializable]
    public sealed class ShouTaSaveV1
    {

        /// <summary>开始过的最远一波。</summary>
        public int best;

        /// <summary>守住次数。</summary>
        public int wins;

        /// <summary>失守次数。</summary>
        public int losses;

        /// <summary>没打完的布局。</summary>
        public ShouTaRun run;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口在打开时读一次，休息或盖塔时写回。
    /// </summary>
    public static class ShouTaSave
    {

        private const string Key = "shouta.save.v2";
        private const string KeyV1 = "shouta.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static ShouTaSaveData Data { get; private set; }

        /// <summary>读一次。没有新档时，把旧的一张图进度挪过来。</summary>
        public static void Load()
        {
            Data = Read(Key);
            var migrated = false;
            if (Data == null)
            {
                Data = Migrate(ReadV1());
                migrated = Data != null;
            }

            if (Data == null)
            {
                Data = new ShouTaSaveData();
            }

            if (Normalize() || migrated)
            {
                Save();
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

        private static ShouTaSaveData Migrate(ShouTaSaveV1 old)
        {
            if (old == null)
            {
                return null;
            }

            var data = new ShouTaSaveData();
            data.wins = old.wins;
            data.losses = old.losses;
            data.unlocked = old.wins > 0 ? 2 : 1;
            data.far = new int[LineMaps.Count];
            data.held = new int[LineMaps.Count];
            if (old.best > 0)
            {
                data.far[0] = old.best;
            }

            if (old.wins > 0)
            {
                data.held[0] = 1;
                data.far[0] = LineCatalog.WaveCount;
            }

            if (old.run != null)
            {
                data.run = old.run;
                data.run.map = 0;
            }

            return data;
        }

        private static bool Normalize()
        {
            var changed = false;
            var count = LineMaps.Count;
            if (Data.unlocked < 1)
            {
                Data.unlocked = 1;
                changed = true;
            }

            if (Data.unlocked > count)
            {
                Data.unlocked = count;
                changed = true;
            }

            if (Data.far == null || Data.far.Length != count)
            {
                Data.far = Fit(Data.far, count);
                changed = true;
            }

            if (Data.held == null || Data.held.Length != count)
            {
                Data.held = Fit(Data.held, count);
                changed = true;
            }

            for (var i = 0; i < count; i++)
            {
                if (Data.far[i] < 0)
                {
                    Data.far[i] = 0;
                    changed = true;
                }

                if (Data.far[i] > LineCatalog.WaveCount)
                {
                    Data.far[i] = LineCatalog.WaveCount;
                    changed = true;
                }

                var held = Data.held[i] != 0 ? 1 : 0;
                if (Data.held[i] != held)
                {
                    Data.held[i] = held;
                    changed = true;
                }
            }

            var need = 1;
            for (var i = 0; i < count; i++)
            {
                if (Data.held[i] == 0)
                {
                    break;
                }

                need = i + 2;
            }

            if (need > count)
            {
                need = count;
            }

            if (Data.unlocked < need)
            {
                Data.unlocked = need;
                changed = true;
            }

            var run = Data.run;
            if (run == null)
            {
                return changed;
            }

            var map = LineMaps.Get(run.map);
            var bad = run.map < 0 || run.map >= count || run.kinds == null || run.kinds.Length != map.CellCount;
            bad = bad || run.lives <= 0 || run.wave < 0 || run.wave >= LineCatalog.WaveCount;
            if (bad)
            {
                Data.run = null;
                return true;
            }

            if (Data.unlocked <= run.map)
            {
                Data.unlocked = run.map + 1;
                changed = true;
            }

            return changed;
        }

        private static int[] Fit(int[] source, int count)
        {
            var next = new int[count];
            if (source == null)
            {
                return next;
            }

            var n = source.Length < count ? source.Length : count;
            for (var i = 0; i < n; i++)
            {
                next[i] = source[i];
            }

            return next;
        }

        private static ShouTaSaveData Read(string key)
        {
            var raw = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<ShouTaSaveData>(raw);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static ShouTaSaveV1 ReadV1()
        {
            var raw = PlayerPrefs.GetString(KeyV1, string.Empty);
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<ShouTaSaveV1>(raw);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
