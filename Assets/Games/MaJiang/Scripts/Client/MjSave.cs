//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 大众麻将单机累计。只在一局结束时写入，半局退出不记
//---

using System;
using UnityEngine;

namespace MaJiang.Client
{

    /// <summary>单机累计的胜负和四家分数。</summary>
    [Serializable]
    public sealed class MjSaveData
    {

        /// <summary>你胡的局数。</summary>
        public int wins;

        /// <summary>别人胡的局数。</summary>
        public int losses;

        /// <summary>流局次数。</summary>
        public int draws;

        /// <summary>你的累计分。</summary>
        public int score0;

        /// <summary>下家累计分。</summary>
        public int score1;

        /// <summary>对家累计分。</summary>
        public int score2;

        /// <summary>上家累计分。</summary>
        public int score3;

        /// <summary>局域网里用的名字。</summary>
        public string name;

        /// <summary>自己选的头像，0 到 15。</summary>
        public int face;
    }

    /// <summary>进度放在 PlayerPrefs 的一段 JSON 里。入口打开时读一次。</summary>
    public static class MjSave
    {

        private const string Key = "majiang.save.v1";

        /// <summary>当前进度。Load 之后才有。</summary>
        public static MjSaveData Data { get; private set; }

        /// <summary>读一次。没有就从零开始。</summary>
        public static void Load()
        {
            Data = null;
            var raw = PlayerPrefs.GetString(Key, "");
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<MjSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new MjSaveData();
            }

            Data.face = MjArt.ClampFace(Data.face);
        }

        /// <summary>局域网名字。没有就用「玩家」。</summary>
        public static string Name => Data == null || string.IsNullOrEmpty(Data.name) ? "玩家" : Data.name;

        /// <summary>自己选的头像。没有存档就是第一张。</summary>
        public static int Face => Data == null ? 0 : MjArt.ClampFace(Data.face);

        /// <summary>记下名字。不记半局的分。</summary>
        public static void SetName(string name)
        {
            if (Data == null)
            {
                Data = new MjSaveData();
            }

            Data.name = string.IsNullOrEmpty(name) ? "玩家" : name.Trim();
            if (Data.name.Length > 8)
            {
                Data.name = Data.name.Substring(0, 8);
            }

            Save();
        }

        /// <summary>改头像。超出范围就回到第一张。</summary>
        public static void SetFace(int face)
        {
            if (Data == null)
            {
                Data = new MjSaveData();
            }

            Data.face = MjArt.ClampFace(face);
            Save();
        }

        /// <summary>某一家的累计分。</summary>
        public static int Score(int seat)
        {
            if (Data == null)
            {
                return 0;
            }

            if (seat == 1)
            {
                return Data.score1;
            }

            if (seat == 2)
            {
                return Data.score2;
            }

            if (seat == 3)
            {
                return Data.score3;
            }

            return Data.score0;
        }

        /// <summary>把四家累计分和胜负写回去。</summary>
        public static void Store(int score0, int score1, int score2, int score3, int wins, int losses, int draws)
        {
            if (Data == null)
            {
                return;
            }

            Data.score0 = score0;
            Data.score1 = score1;
            Data.score2 = score2;
            Data.score3 = score3;
            Data.wins = wins;
            Data.losses = losses;
            Data.draws = draws;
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
