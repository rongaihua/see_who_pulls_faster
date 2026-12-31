//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 斗地主本地胜负。局域网那一桌不记进这里
//---

using System;
using UnityEngine;

namespace DouDiZhu.Client
{

    /// <summary>单机累计。名字三边都用。</summary>
    [Serializable]
    public sealed class DdzSaveData
    {

        /// <summary>赢的局数。</summary>
        public int wins;

        /// <summary>输的局数。</summary>
        public int losses;

        /// <summary>累计得分，可负。</summary>
        public int score;

        /// <summary>桌上显示的名字。</summary>
        public string name = "玩家";

        /// <summary>自己选的头像，0 到 15。</summary>
        public int face;
    }

    /// <summary>进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次。</summary>
    public static class DdzSave
    {

        private const string Key = "doudizhu.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static DdzSaveData Data { get; private set; }

        /// <summary>读一次。没有就从零开始。</summary>
        public static void Load()
        {
            Data = null;
            var raw = PlayerPrefs.GetString(Key, "");
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<DdzSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new DdzSaveData();
            }

            if (string.IsNullOrEmpty(Data.name))
            {
                Data.name = "玩家";
            }

            Data.face = DdzArt.ClampFace(Data.face);
        }

        /// <summary>自己选的头像。没有存档就是第一张。</summary>
        public static int Face => Data == null ? 0 : DdzArt.ClampFace(Data.face);

        /// <summary>记下这一局。赢了加胜场，分数照实累加。</summary>
        public static void Add(bool won, int delta)
        {
            if (Data == null)
            {
                return;
            }

            if (won)
            {
                Data.wins++;
            }
            else
            {
                Data.losses++;
            }

            Data.score += delta;
            Save();
        }

        /// <summary>改名字。空的就还叫玩家，最长八个字。</summary>
        public static void SetName(string name)
        {
            if (Data == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                name = "玩家";
            }

            name = name.Trim();
            if (name.Length > 8)
            {
                name = name.Substring(0, 8);
            }

            if (name.Length == 0)
            {
                name = "玩家";
            }

            Data.name = name;
            Save();
        }

        /// <summary>改头像。超出范围就回到第一张。</summary>
        public static void SetFace(int face)
        {
            if (Data == null)
            {
                return;
            }

            Data.face = DdzArt.ClampFace(face);
            Save();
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
