//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》的本地进度（金币、体力、解锁到第几关）
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

namespace Tzxc.Client
{
    /// <summary>
    /// 玩家进度，存 PlayerPrefs。体力 5 点，失败扣 1 点。
    /// </summary>
    public static class TzxcPlayerData
    {
        public const int MaxHearts = 5;
        public const string Prefix = "tzxc.";

        public static int Coins = 1700;
        public static int Hearts = MaxHearts;
        public static int MaxLevelIndex;
        public static readonly HashSet<int> Cleared = new HashSet<int>();

        private static bool sLoaded;

        public static void Load()
        {
            if (sLoaded)
            {
                return;
            }

            sLoaded = true;
            Coins = PlayerPrefs.GetInt(Prefix + "coins", 1700);
            Hearts = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "hearts", MaxHearts), 0, MaxHearts);
            MaxLevelIndex = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "maxLevel", 0));
            Cleared.Clear();
            var raw = PlayerPrefs.GetString(Prefix + "cleared", string.Empty);
            if (!string.IsNullOrEmpty(raw))
            {
                foreach (var item in raw.Split(','))
                {
                    if (int.TryParse(item, out var number))
                    {
                        Cleared.Add(number);
                    }
                }
            }
        }

        public static void Save()
        {
            PlayerPrefs.SetInt(Prefix + "coins", Coins);
            PlayerPrefs.SetInt(Prefix + "hearts", Hearts);
            PlayerPrefs.SetInt(Prefix + "maxLevel", MaxLevelIndex);
            var numbers = new List<int>(Cleared);
            numbers.Sort();
            PlayerPrefs.SetString(Prefix + "cleared", string.Join(",", numbers));
            PlayerPrefs.Save();
        }

        public static bool SpendCoins(int amount)
        {
            if (Coins < amount)
            {
                return false;
            }

            Coins -= amount;
            Save();
            return true;
        }

        public static void AddCoins(int amount)
        {
            Coins = Mathf.Max(0, Coins + amount);
            Save();
        }

        public static bool LoseHeart()
        {
            if (Hearts <= 0)
            {
                return false;
            }

            Hearts--;
            Save();
            return true;
        }

        public static void AddHeart(int amount)
        {
            Hearts = Mathf.Clamp(Hearts + amount, 0, MaxHearts);
            Save();
        }

        public static void MarkCleared(int number, int levelIndex)
        {
            Cleared.Add(number);
            if (levelIndex + 1 > MaxLevelIndex)
            {
                MaxLevelIndex = levelIndex + 1;
            }

            Save();
        }

        public static void ResetProgress()
        {
            Coins = 1700;
            Hearts = MaxHearts;
            MaxLevelIndex = 0;
            Cleared.Clear();
            Save();
        }
    }
}
