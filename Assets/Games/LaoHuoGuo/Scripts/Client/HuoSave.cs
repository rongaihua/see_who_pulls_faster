//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊本地进度：解锁、音乐和音效
//---

using System;
using UnityEngine;

namespace LaoHuoGuo.Client
{

    /// <summary>存档。只记解锁和声音开关。</summary>
    [Serializable]
    public sealed class HuoSaveData
    {

        /// <summary>可以玩到第几关。1 表示只有第一关。</summary>
        public int unlocked = 1;

        /// <summary>最后一关已经通过是 1。</summary>
        public int finished;

        /// <summary>音乐开着是 1。</summary>
        public int music = 1;

        /// <summary>音效开着是 1。</summary>
        public int sound = 1;
    }

    /// <summary>进度放在 PlayerPrefs。</summary>
    public static class HuoSave
    {

        private const string Key = "laohuoguo.save.v1";

        /// <summary>当前进度。</summary>
        public static HuoSaveData Data { get; private set; }

        /// <summary>读一次。</summary>
        public static void Load(int levelCount)
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            Data = null;
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<HuoSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new HuoSaveData();
            }

            var count = levelCount < 1 ? 1 : levelCount;
            Data.unlocked = Mathf.Clamp(Data.unlocked, 1, count);
            if (Data.finished != 0 && Data.unlocked < count)
            {
                Data.unlocked++;
                Data.finished = 0;
                Save();
                return;
            }

            Data.finished = Data.finished != 0 && Data.unlocked >= count ? 1 : 0;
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

        /// <summary>这一关能不能进。</summary>
        public static bool IsUnlocked(int index)
        {
            return Data != null && index >= 0 && index < Data.unlocked;
        }

        /// <summary>已经通过。</summary>
        public static bool IsCleared(int index, int levelCount)
        {
            if (Data == null || index < 0 || index >= levelCount)
            {
                return false;
            }

            if (index + 1 < Data.unlocked)
            {
                return true;
            }

            return index == levelCount - 1 && Data.finished != 0;
        }

        /// <summary>已经通过几关。</summary>
        public static int ClearedCount(int levelCount)
        {
            if (Data == null)
            {
                return 0;
            }

            return Data.finished != 0 ? levelCount : Data.unlocked - 1;
        }

        /// <summary>继续该进的那一关。</summary>
        public static int ResumeIndex(int levelCount)
        {
            if (Data == null || levelCount < 1)
            {
                return 0;
            }

            if (Data.finished != 0)
            {
                return levelCount - 1;
            }

            return Mathf.Clamp(Data.unlocked - 1, 0, levelCount - 1);
        }

        /// <summary>通过后解锁下一关。</summary>
        public static void MarkWin(int index, int levelCount)
        {
            if (Data == null || index < 0 || index >= levelCount)
            {
                return;
            }

            Data.unlocked = Mathf.Max(Data.unlocked, Mathf.Min(levelCount, index + 2));
            if (index + 1 >= levelCount)
            {
                Data.finished = 1;
            }

            Save();
        }
    }
}
