//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看本地进度：解锁到第几关、是否通关、当前主题
//---

using System;
using UnityEngine;

namespace LianLianKan.Client
{

    /// <summary>存档。只记进度，不记牌面。字段名改了要换 key。</summary>
    [Serializable]
    public sealed class LianKanSaveData
    {

        /// <summary>可以玩到第几关。1 表示只有第 1 关。继续从这里进，不另记最近一关。</summary>
        public int unlocked = 1;

        /// <summary>最后一关已经消完是 1。</summary>
        public int finished;

        /// <summary>主题目录名。空表示用默认主题。</summary>
        public string theme;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口在打开时读一次，通关和换关时写回。
    /// </summary>
    public static class LianKanSave
    {

        private const string Key = "lianliankan.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static LianKanSaveData Data { get; private set; }

        /// <summary>读一次，并把进度夹进关卡数量里。</summary>
        public static void Load(int levelCount)
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<LianKanSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new LianKanSaveData();
            }

            var count = levelCount < 1 ? 1 : levelCount;
            Data.unlocked = Mathf.Clamp(Data.unlocked, 1, count);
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

        /// <summary>这一关能不能进。下标从 0 开始。</summary>
        public static bool IsUnlocked(int index)
        {
            return Data != null && index >= 0 && index < Data.unlocked;
        }

        /// <summary>这一关已经消完过。</summary>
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

        /// <summary>已经消完几关。</summary>
        public static int ClearedCount(int levelCount)
        {
            if (Data == null)
            {
                return 0;
            }

            if (Data.finished != 0)
            {
                return levelCount;
            }

            return Data.unlocked - 1;
        }

        /// <summary>主页「继续」进的那一关。还没通关时是当前解锁的最后一关，通关后是最后一关。</summary>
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

            var index = Data.unlocked - 1;
            if (index >= levelCount)
            {
                return levelCount - 1;
            }

            return index;
        }

        /// <summary>通关就解锁下一关。重玩已经通过的关不会把解锁进度拉回去。</summary>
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

        /// <summary>记下主题目录名。</summary>
        public static void SetTheme(string id)
        {
            if (Data == null || string.IsNullOrEmpty(id))
            {
                return;
            }

            Data.theme = id;
            Save();
        }
    }
}
