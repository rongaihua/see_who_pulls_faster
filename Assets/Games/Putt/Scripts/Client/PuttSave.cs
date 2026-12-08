//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 推杆记分卡。只记每洞杆数和解开到哪一洞，不记球的位置
//---

using System;
using Putt.Common;
using UnityEngine;

namespace Putt.Client
{

    /// <summary>十八洞的杆数。0 表示这一洞还没打完。</summary>
    [Serializable]
    public sealed class PuttSaveData
    {

        /// <summary>可以打的洞数。1 是只有第一洞。</summary>
        public int unlocked;

        /// <summary>每一洞的最少杆数。0 是还没完成。长度是洞数。</summary>
        public int[] strokes;
    }

    /// <summary>
    /// 进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次，打完一洞写回。
    /// </summary>
    public static class PuttSave
    {

        private const string Key = "putt.save.v1";

        /// <summary>当前记分卡。Load 之后才有。</summary>
        public static PuttSaveData Data { get; private set; }

        /// <summary>读一次。坏掉的档按第一洞重来。</summary>
        public static void Load()
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<PuttSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new PuttSaveData();
            }

            if (Data.unlocked < 1)
            {
                Data.unlocked = 1;
            }

            if (Data.unlocked > PuttHoles.Count)
            {
                Data.unlocked = PuttHoles.Count;
            }

            var strokes = Data.strokes;
            var fresh = new int[PuttHoles.Count];
            if (strokes != null)
            {
                var n = strokes.Length < fresh.Length ? strokes.Length : fresh.Length;
                for (var i = 0; i < n; i++)
                {
                    var value = strokes[i];
                    if (value < 0)
                    {
                        value = 0;
                    }
                    else if (value > PuttHoles.StrokeCap)
                    {
                        value = PuttHoles.StrokeCap;
                    }

                    fresh[i] = value;
                }
            }

            Data.strokes = fresh;
        }

        /// <summary>这一洞打完了。杆数只降不升，解开的洞不往回关。</summary>
        public static void Mark(int index, int strokes)
        {
            var data = Data;
            if (data == null || index < 0 || index >= PuttHoles.Count)
            {
                return;
            }

            if (strokes < 1)
            {
                strokes = 1;
            }
            else if (strokes > PuttHoles.StrokeCap)
            {
                strokes = PuttHoles.StrokeCap;
            }

            var had = data.strokes[index];
            if (had <= 0 || strokes < had)
            {
                data.strokes[index] = strokes;
            }

            var open = index + 2;
            if (open > PuttHoles.Count)
            {
                open = PuttHoles.Count;
            }

            if (open > data.unlocked)
            {
                data.unlocked = open;
            }

            Save();
        }

        /// <summary>第一个还没打完、并且已经解开的洞。都打完了返回 -1。</summary>
        public static int Frontier()
        {
            var data = Data;
            if (data == null)
            {
                return 0;
            }

            var n = data.unlocked;
            var strokes = data.strokes;
            for (var i = 0; i < n; i++)
            {
                if (strokes[i] <= 0)
                {
                    return i;
                }
            }

            return -1;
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
