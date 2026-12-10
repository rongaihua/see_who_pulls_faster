//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 蹬墙本地进度：解锁到第几关、最后一关有没有到过
//---

using System;
using UnityEngine;

namespace WallKick.Client
{

    /// <summary>存档。只记解锁，不记人在哪。字段名改了要换 key。</summary>
    [Serializable]
    public sealed class WallSaveData
    {

        /// <summary>可以玩到第几关。1 表示只有第 1 关。</summary>
        public int unlocked = 1;

        /// <summary>最后一关已经到过是 1。</summary>
        public int finished;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次，到达终点时写回。
    /// </summary>
    public static class WallSave
    {

        private const string Key = "wallkick.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static WallSaveData Data { get; private set; }

        /// <summary>读一次，并把进度夹进关卡数量里。</summary>
        public static void Load(int levelCount)
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<WallSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new WallSaveData();
            }

            var count = levelCount < 1 ? 1 : levelCount;
            Data.unlocked = Mathf.Clamp(Data.unlocked, 1, count);
            // 已经打完旧的最后一关。关卡变多以后，读档这一拍打开新的下一关。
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

        /// <summary>这一关能不能进。下标从 0 开始。</summary>
        public static bool IsUnlocked(int index)
        {
            return Data != null && index >= 0 && index < Data.unlocked;
        }

        /// <summary>这一关已经到过终点。</summary>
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

        /// <summary>已经到过几关。</summary>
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

        /// <summary>主页「继续」进的那一关。还没通关时是当前解锁的最后一关。</summary>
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

        /// <summary>到了终点就解锁下一关。重玩已经通过的关不会把解锁拉回去。</summary>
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
