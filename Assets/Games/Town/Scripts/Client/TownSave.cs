//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营本地进度：开到第几张图，以及没结算完的建筑和库存
//---

using System;
using Town.Common;
using UnityEngine;

namespace Town.Client
{

    /// <summary>没打完的一局。人的位置不记，读回来都在屋里。</summary>
    [Serializable]
    public sealed class TownRun
    {

        /// <summary>哪一张图。下标从 0 开始。</summary>
        public int map;

        /// <summary>已经结算过的月数。</summary>
        public int month;

        /// <summary>这时的钱。</summary>
        public int gold;

        /// <summary>这时的粮。</summary>
        public int food;

        /// <summary>这时的水。</summary>
        public int water;

        /// <summary>这时的货。</summary>
        public int goods;

        /// <summary>这时的木。</summary>
        public int timber;

        /// <summary>这时的泥。</summary>
        public int clay;

        /// <summary>码头已经装出的货。</summary>
        public int trade;

        /// <summary>每一格的建筑。0 是空的。</summary>
        public int[] kinds;

        /// <summary>住房已经挨饿的月数。搬走的户保持到搬走为止。</summary>
        public int[] hunger;

        /// <summary>住房等级。棚是 1，空房是 0。</summary>
        public int[] level;
    }

    /// <summary>存档。没打完的布局在 run 里，守住或没守住就清掉。</summary>
    [Serializable]
    public sealed class TownSaveData
    {

        /// <summary>可以打到第几张。1 表示只有第一张。</summary>
        public int unlocked = 1;

        /// <summary>守住次数。</summary>
        public int wins;

        /// <summary>没守住次数。</summary>
        public int losses;

        /// <summary>这一张已经守住过是 1。</summary>
        public int[] held;

        /// <summary>停在经营中的布局。没有就是 null。</summary>
        public TownRun run;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口在打开时读一次，盖房子或过月时写回。
    /// </summary>
    public static class TownSave
    {

        private const string Key = "town.save.v2";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static TownSaveData Data { get; private set; }

        /// <summary>读一次。没有就从第一张开。</summary>
        public static void Load()
        {
            Data = Read();
            if (Data == null)
            {
                Data = new TownSaveData();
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

            if (Data.unlocked > TownMaps.Count)
            {
                Data.unlocked = TownMaps.Count;
                changed = true;
            }

            if (Data.held == null || Data.held.Length != TownMaps.Count)
            {
                var held = new int[TownMaps.Count];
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

            if (run.map < 0 || run.map >= TownMaps.Count || run.kinds == null || run.hunger == null ||
                run.level == null || run.kinds.Length != TownGame.CellCount ||
                run.hunger.Length != TownGame.CellCount || run.level.Length != TownGame.CellCount)
            {
                Data.run = null;
                changed = true;
            }

            return changed;
        }

        private static TownSaveData Read()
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
                return JsonUtility.FromJson<TownSaveData>(raw);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
