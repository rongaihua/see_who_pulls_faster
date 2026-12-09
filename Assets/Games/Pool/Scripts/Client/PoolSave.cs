//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 台球胜负。只在一局结束时写，不记台上的球
//---

using System;
using UnityEngine;

namespace Pool.Client
{

    /// <summary>赢过几局、输过几局。</summary>
    [Serializable]
    public sealed class PoolSaveData
    {

        /// <summary>你赢的局数。</summary>
        public int wins;

        /// <summary>你输的局数。</summary>
        public int losses;
    }

    /// <summary>进度在 PlayerPrefs 的一段 JSON 里。入口打开时读一次。</summary>
    public static class PoolSave
    {

        private const string Key = "pool.save.v1";

        /// <summary>当前胜负。Load 之后才有。</summary>
        public static PoolSaveData Data { get; private set; }

        /// <summary>读一次。坏掉的档按零开始。</summary>
        public static void Load()
        {
            var raw = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                try
                {
                    Data = JsonUtility.FromJson<PoolSaveData>(raw);
                }
                catch (Exception)
                {
                    Data = null;
                }
            }

            if (Data == null)
            {
                Data = new PoolSaveData();
            }

            if (Data.wins < 0)
            {
                Data.wins = 0;
            }

            if (Data.losses < 0)
            {
                Data.losses = 0;
            }
        }

        /// <summary>这一局分出了胜负。</summary>
        public static void Mark(bool youWon)
        {
            var data = Data;
            if (data == null)
            {
                return;
            }

            if (youWon)
            {
                data.wins++;
            }
            else
            {
                data.losses++;
            }

            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }
    }
}
