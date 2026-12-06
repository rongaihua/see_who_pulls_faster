//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 本地进度：解锁到第几关、每关几星、声音开关
//---------------------------------------------------------------------------------------

using System;
using UnityEngine;

namespace BusJam.Client
{
    /// <summary>存档结构。字段名改了要换 key。</summary>
    [Serializable]
    public sealed class BusJamSaveData
    {
        public int unlocked = 1;
        public int last;
        public int sound = 1;
        public int[] stars;
    }

    /// <summary>
    /// 和网页版一样只存解锁进度和星星，不存局内状态。PlayerPrefs 里放一段 JSON。
    /// </summary>
    public static class BusJamSave
    {
        private const string Key = "busjam.save.v1";

        /// <summary>当前存档</summary>
        public static BusJamSaveData Data { get; private set; }

        /// <summary>是否开着声音</summary>
        public static bool Sound
        {
            get { return Data == null || Data.sound != 0; }
        }

        /// <summary>读一次，并保证星星数组长度正确</summary>
        public static void Load(int levelCount)
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<BusJamSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new BusJamSaveData();
            }

            if (Data.stars == null || Data.stars.Length != levelCount)
            {
                var stars = new int[levelCount];
                if (Data.stars != null)
                {
                    Array.Copy(Data.stars, stars, Math.Min(Data.stars.Length, levelCount));
                }

                Data.stars = stars;
            }

            Data.unlocked = Mathf.Clamp(Data.unlocked, 1, Mathf.Max(1, levelCount));
            Data.last = Mathf.Clamp(Data.last, 0, Mathf.Max(0, levelCount - 1));
        }

        /// <summary>写回</summary>
        public static void Save()
        {
            if (Data == null)
            {
                return;
            }

            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        /// <summary>第 index 关几星</summary>
        public static int StarsOf(int index)
        {
            if (Data == null || Data.stars == null || index < 0 || index >= Data.stars.Length)
            {
                return 0;
            }

            return Data.stars[index];
        }

        /// <summary>关卡是否解锁（index 从 0 开始）</summary>
        public static bool IsUnlocked(int index)
        {
            return Data != null && index >= 0 && index < Data.unlocked;
        }

        /// <summary>通关记星，解锁下一关</summary>
        public static void MarkWin(int index, int stars, int levelCount)
        {
            if (Data == null || index < 0 || index >= levelCount)
            {
                return;
            }

            if (Data.stars == null || Data.stars.Length != levelCount)
            {
                var fresh = new int[levelCount];
                Data.stars = fresh;
            }

            Data.stars[index] = Mathf.Max(Data.stars[index], stars);
            Data.unlocked = Mathf.Max(Data.unlocked, Mathf.Min(levelCount, index + 2));
            Data.last = Mathf.Min(levelCount - 1, index + 1);
            Save();
        }

        /// <summary>声音开关</summary>
        public static void SetSound(bool on)
        {
            if (Data == null)
            {
                return;
            }

            Data.sound = on ? 1 : 0;
            Save();
        }

        /// <summary>记下最近玩的关</summary>
        public static void SetLast(int index)
        {
            if (Data == null)
            {
                return;
            }

            Data.last = Mathf.Max(0, index);
            Save();
        }
    }
}
