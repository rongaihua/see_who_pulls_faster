//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 弹幕本地进度。记开到第几关，没打完的只记这一关开头的残机
//---

using System;
using UnityEngine;
using DanMu.Common;

namespace DanMu.Client
{

    /// <summary>停在某一关开头。弹的位置不抄，继续时这一关重头打。</summary>
    [Serializable]
    public sealed class DanMuRun
    {

        /// <summary>哪一关。</summary>
        public int stage;

        /// <summary>这一关开始时的残机。</summary>
        public int lives;

        /// <summary>带进这一关的分数。</summary>
        public int score;

        /// <summary>带进这一关的擦弹。</summary>
        public int graze;
    }

    /// <summary>存档。分出胜负或通关后，run 清掉。</summary>
    [Serializable]
    public sealed class DanMuSaveData
    {

        /// <summary>可以打到第几关。1 表示只有第一关。</summary>
        public int unlocked = 1;

        /// <summary>过关次数。</summary>
        public int wins;

        /// <summary>失手次数。</summary>
        public int losses;

        /// <summary>这一关已经过了是 1。</summary>
        public int[] cleared;

        /// <summary>这一关擦弹最多一次。</summary>
        public int[] bestGraze;

        /// <summary>停在某一关开头。没有就是 null。</summary>
        public DanMuRun run;
    }

    /// <summary>进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次。</summary>
    public static class DanMuSave
    {

        private const string Key = "danmu.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static DanMuSaveData Data { get; private set; }

        /// <summary>读一次。没有就从第一关开。</summary>
        public static void Load()
        {
            Data = Read();
            if (Data == null)
            {
                Data = new DanMuSaveData();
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

            if (Data.unlocked > DanMuCatalog.StageCount)
            {
                Data.unlocked = DanMuCatalog.StageCount;
                changed = true;
            }

            if (Data.cleared == null || Data.cleared.Length != DanMuCatalog.StageCount)
            {
                Data.cleared = Fit(Data.cleared);
                changed = true;
            }

            if (Data.bestGraze == null || Data.bestGraze.Length != DanMuCatalog.StageCount)
            {
                Data.bestGraze = Fit(Data.bestGraze);
                changed = true;
            }

            var run = Data.run;
            if (run != null && (run.stage < 0 || run.stage >= DanMuCatalog.StageCount || run.lives < 1))
            {
                Data.run = null;
                changed = true;
            }

            return changed;
        }

        private static int[] Fit(int[] source)
        {
            var next = new int[DanMuCatalog.StageCount];
            if (source == null)
            {
                return next;
            }

            var n = source.Length < next.Length ? source.Length : next.Length;
            for (var i = 0; i < n; i++)
            {
                next[i] = source[i];
            }

            return next;
        }

        private static DanMuSaveData Read()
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
                return JsonUtility.FromJson<DanMuSaveData>(raw);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
