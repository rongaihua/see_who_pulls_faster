//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇本地进度：开到第几张，以及没打完的兵
//---

using System;
using UnityEngine;
using ZaoYu.Common;

namespace ZaoYu.Client
{

    /// <summary>没打完的一局。下标和开局一致，阵亡的生命是 0。</summary>
    [Serializable]
    public sealed class ZaoYuRun
    {

        /// <summary>哪一张。</summary>
        public int map;

        /// <summary>第几回合。</summary>
        public int turn;

        /// <summary>轮到谁。</summary>
        public int side;

        /// <summary>兵种。</summary>
        public int[] kind;

        /// <summary>哪一方。</summary>
        public int[] team;

        /// <summary>横坐标。</summary>
        public int[] x;

        /// <summary>纵坐标。</summary>
        public int[] y;

        /// <summary>生命。</summary>
        public int[] hp;

        /// <summary>这一回合已经打完是 1。</summary>
        public int[] acted;

        /// <summary>这一回合已经走过是 1。</summary>
        public int[] moved;

        /// <summary>这一回合走过几格。</summary>
        public int[] steps;
    }

    /// <summary>存档。没打完的兵在 run 里，分出胜负就清掉。</summary>
    [Serializable]
    public sealed class ZaoYuSaveData
    {

        /// <summary>可以打到第几张。1 表示只有第一张。</summary>
        public int unlocked = 1;

        /// <summary>赢的次数。</summary>
        public int wins;

        /// <summary>输的次数。</summary>
        public int losses;

        /// <summary>这一张已经赢过是 1。</summary>
        public int[] held;

        /// <summary>停在半路的一局。没有就是 null。</summary>
        public ZaoYuRun run;
    }

    /// <summary>进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次，动完一支或结束回合时写回。</summary>
    public static class ZaoYuSave
    {

        private const string Key = "zaoyu.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static ZaoYuSaveData Data { get; private set; }

        /// <summary>读一次。没有就从第一张开。</summary>
        public static void Load()
        {
            Data = Read();
            if (Data == null)
            {
                Data = new ZaoYuSaveData();
            }

            if (Normalize())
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

        private static bool Normalize()
        {
            var changed = false;
            if (Data.unlocked < 1)
            {
                Data.unlocked = 1;
                changed = true;
            }

            if (Data.unlocked > ZaoYuMaps.Count)
            {
                Data.unlocked = ZaoYuMaps.Count;
                changed = true;
            }

            if (Data.held == null || Data.held.Length != ZaoYuMaps.Count)
            {
                var held = new int[ZaoYuMaps.Count];
                if (Data.held != null)
                {
                    var n = Data.held.Length < held.Length ? Data.held.Length : held.Length;
                    for (var i = 0; i < n; i++)
                    {
                        held[i] = Data.held[i];
                    }
                }

                Data.held = held;
                changed = true;
            }

            var run = Data.run;
            if (run == null)
            {
                return changed;
            }

            if (run.map < 0 || run.map >= ZaoYuMaps.Count || !Fit(run))
            {
                Data.run = null;
                changed = true;
            }

            return changed;
        }

        private static bool Fit(ZaoYuRun run)
        {
            var count = ZaoYuMaps.Get(run.map).Count;
            return run.kind != null && run.team != null && run.x != null && run.y != null && run.hp != null &&
                   run.acted != null && run.moved != null && run.steps != null && run.kind.Length == count &&
                   run.team.Length == count && run.x.Length == count && run.y.Length == count &&
                   run.hp.Length == count && run.acted.Length == count && run.moved.Length == count &&
                   run.steps.Length == count;
        }

        private static ZaoYuSaveData Read()
        {
            if (!PlayerPrefs.HasKey(Key))
            {
                return null;
            }

            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(raw))
            {
                return null;
            }

            try
            {
                return JsonUtility.FromJson<ZaoYuSaveData>(raw);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
