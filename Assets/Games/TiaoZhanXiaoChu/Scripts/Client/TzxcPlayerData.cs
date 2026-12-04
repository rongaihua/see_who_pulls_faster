//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》的本地进度：金币、体力、道具、签到和分享
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tzxc.Client
{
    /// <summary>
    /// 玩家进度，存 PlayerPrefs。体力 5 点，每 15 分钟回 1 点。道具是背包，不会每关重置。
    /// </summary>
    public static class TzxcPlayerData
    {
        public const int MaxHearts = 5;
        public const int RecoverSeconds = 900;
        public const int ReviveCost = 900;
        public const int ShareCoins = 200;
        public const string Prefix = "tzxc.";

        public static int Coins = 1700;
        public static int Hearts = MaxHearts;
        public static int MaxLevelIndex;
        public static int Drones = 1;
        public static int Shuffles = 2;
        public static int Vacuums = 4;
        public static int AddSlots = 2;
        public static bool Sound = true;
        public static readonly HashSet<int> Cleared = new HashSet<int>();

        private static int sNextRecoverUnix;
        private static int sShareDay;
        private static int sDailyDay;
        private static int sDailyIndex;
        private static bool sLoaded;

        /// <summary>
        /// 从 PlayerPrefs 读一次。道具没存过就用初始数量。
        /// </summary>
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
            Sound = PlayerPrefs.GetInt(Prefix + "sound", 1) != 0;
            sNextRecoverUnix = PlayerPrefs.GetInt(Prefix + "recover", 0);
            sShareDay = PlayerPrefs.GetInt(Prefix + "shareDay", 0);
            sDailyDay = PlayerPrefs.GetInt(Prefix + "dailyDay", 0);
            sDailyIndex = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "dailyIndex", 0), 0, 6);
            if (PlayerPrefs.GetInt(Prefix + "itemsReady", 0) == 0)
            {
                Drones = 1;
                Shuffles = 2;
                Vacuums = 4;
                AddSlots = 2;
            }
            else
            {
                Drones = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "drone", 0));
                Shuffles = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "shuffle", 0));
                Vacuums = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "vacuum", 0));
                AddSlots = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "addSlot", 0));
            }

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

            ApplyRecover();
            Save();
        }

        /// <summary>
        /// 把当前进度写回 PlayerPrefs。
        /// </summary>
        public static void Save()
        {
            PlayerPrefs.SetInt(Prefix + "coins", Coins);
            PlayerPrefs.SetInt(Prefix + "hearts", Hearts);
            PlayerPrefs.SetInt(Prefix + "maxLevel", MaxLevelIndex);
            PlayerPrefs.SetInt(Prefix + "sound", Sound ? 1 : 0);
            PlayerPrefs.SetInt(Prefix + "recover", sNextRecoverUnix);
            PlayerPrefs.SetInt(Prefix + "shareDay", sShareDay);
            PlayerPrefs.SetInt(Prefix + "dailyDay", sDailyDay);
            PlayerPrefs.SetInt(Prefix + "dailyIndex", sDailyIndex);
            PlayerPrefs.SetInt(Prefix + "itemsReady", 1);
            PlayerPrefs.SetInt(Prefix + "drone", Drones);
            PlayerPrefs.SetInt(Prefix + "shuffle", Shuffles);
            PlayerPrefs.SetInt(Prefix + "vacuum", Vacuums);
            PlayerPrefs.SetInt(Prefix + "addSlot", AddSlots);
            var numbers = new List<int>(Cleared);
            numbers.Sort();
            PlayerPrefs.SetString(Prefix + "cleared", string.Join(",", numbers));
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 距离下一点体力的秒数。满体力或还没开始倒计时返回 0。
        /// </summary>
        public static int SecondsUntilRecover()
        {
            if (Hearts >= MaxHearts || sNextRecoverUnix <= 0)
            {
                return 0;
            }

            var left = sNextRecoverUnix - NowUnix();
            return left > 0 ? left : 0;
        }

        /// <summary>
        /// 按经过的时间把体力补上。有变化才写盘。
        /// </summary>
        public static bool ApplyRecover()
        {
            var now = NowUnix();
            if (Hearts >= MaxHearts)
            {
                if (sNextRecoverUnix == 0)
                {
                    return false;
                }

                sNextRecoverUnix = 0;
                Save();
                return true;
            }

            if (sNextRecoverUnix <= 0)
            {
                sNextRecoverUnix = now + RecoverSeconds;
                Save();
                return true;
            }

            var changed = false;
            while (Hearts < MaxHearts && now >= sNextRecoverUnix)
            {
                Hearts++;
                sNextRecoverUnix += RecoverSeconds;
                changed = true;
            }

            if (Hearts >= MaxHearts)
            {
                sNextRecoverUnix = 0;
                changed = true;
            }

            if (changed)
            {
                Save();
            }

            return changed;
        }

        /// <summary>
        /// 金币够才扣。不够返回 false，余额不动。
        /// </summary>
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

        /// <summary>
        /// 加金币，结果不会低于 0。
        /// </summary>
        public static void AddCoins(int amount)
        {
            Coins = Mathf.Max(0, Coins + amount);
            Save();
        }

        /// <summary>
        /// 扣一点体力。扣完不满时开始 15 分钟倒计时。
        /// </summary>
        public static bool LoseHeart()
        {
            if (Hearts <= 0)
            {
                return false;
            }

            Hearts--;
            if (Hearts < MaxHearts && sNextRecoverUnix <= 0)
            {
                sNextRecoverUnix = NowUnix() + RecoverSeconds;
            }

            Save();
            return true;
        }

        /// <summary>
        /// 加体力，加满就停掉倒计时。
        /// </summary>
        public static void AddHeart(int amount)
        {
            Hearts = Mathf.Clamp(Hearts + amount, 0, MaxHearts);
            if (Hearts >= MaxHearts)
            {
                sNextRecoverUnix = 0;
            }

            Save();
        }

        /// <summary>背包里有无人机才扣一个。</summary>
        public static bool TrySpendDrone()
        {
            return TrySpend(ref Drones);
        }

        /// <summary>背包里有洗牌才扣一个。</summary>
        public static bool TrySpendShuffle()
        {
            return TrySpend(ref Shuffles);
        }

        /// <summary>背包里有吸尘器才扣一个。</summary>
        public static bool TrySpendVacuum()
        {
            return TrySpend(ref Vacuums);
        }

        /// <summary>背包里有加槽才扣一个。</summary>
        public static bool TrySpendAddSlot()
        {
            return TrySpend(ref AddSlots);
        }

        /// <summary>
        /// 商店或签到发道具。数量不会变成负数。
        /// </summary>
        public static void AddItems(int drones, int shuffles, int vacuums, int addSlots)
        {
            Drones = Mathf.Max(0, Drones + drones);
            Shuffles = Mathf.Max(0, Shuffles + shuffles);
            Vacuums = Mathf.Max(0, Vacuums + vacuums);
            AddSlots = Mathf.Max(0, AddSlots + addSlots);
            Save();
        }

        /// <summary>
        /// 每天领一次分享金币。今天领过返回 false。
        /// </summary>
        public static bool TryClaimShare(out int coins)
        {
            coins = 0;
            var today = Today();
            if (sShareDay == today)
            {
                return false;
            }

            sShareDay = today;
            coins = ShareCoins;
            AddCoins(coins);
            return true;
        }

        /// <summary>签到轮到第几天（0 起）</summary>
        public static int DailyIndex => sDailyIndex;

        /// <summary>今天是否已经签到</summary>
        public static bool DailyClaimedToday => sDailyDay == Today();

        /// <summary>
        /// 七天一轮：100 金、200 金、洗牌、无人机、150 金、200 金、吸尘器 + 加槽。今天领过返回 false。
        /// </summary>
        public static bool TryClaimDaily(out string message)
        {
            var today = Today();
            if (sDailyDay == today)
            {
                message = "今天已经签过到了";
                return false;
            }

            sDailyDay = today;
            var index = sDailyIndex;
            sDailyIndex = (index + 1) % 7;
            switch (index)
            {
                case 0:
                    AddCoins(100);
                    message = "签到 +100 金币";
                    break;
                case 1:
                    AddCoins(200);
                    message = "签到 +200 金币";
                    break;
                case 2:
                    AddItems(0, 1, 0, 0);
                    message = "签到 洗牌 +1";
                    break;
                case 3:
                    AddItems(1, 0, 0, 0);
                    message = "签到 无人机 +1";
                    break;
                case 4:
                    AddCoins(150);
                    message = "签到 +150 金币";
                    break;
                case 5:
                    AddCoins(200);
                    message = "签到 +200 金币";
                    break;
                default:
                    AddItems(0, 0, 1, 1);
                    message = "签到 吸尘器 +1，加槽 +1";
                    break;
            }

            return true;
        }

        /// <summary>
        /// 记下通关，并把解锁进度推到下一关。
        /// </summary>
        public static void MarkCleared(int number, int levelIndex)
        {
            Cleared.Add(number);
            if (levelIndex + 1 > MaxLevelIndex)
            {
                MaxLevelIndex = levelIndex + 1;
            }

            Save();
        }

        /// <summary>
        /// 金币、体力、道具和签到都回到初始。
        /// </summary>
        public static void ResetProgress()
        {
            Coins = 1700;
            Hearts = MaxHearts;
            MaxLevelIndex = 0;
            Drones = 1;
            Shuffles = 2;
            Vacuums = 4;
            AddSlots = 2;
            Sound = true;
            sNextRecoverUnix = 0;
            sShareDay = 0;
            sDailyDay = 0;
            sDailyIndex = 0;
            Cleared.Clear();
            Save();
        }

        /// <summary>
        /// 数量大于 0 才减一并写盘。
        /// </summary>
        private static bool TrySpend(ref int count)
        {
            if (count <= 0)
            {
                return false;
            }

            count--;
            Save();
            return true;
        }

        /// <summary>当前 UTC 秒，体力倒计时用。</summary>
        private static int NowUnix()
        {
            return (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        /// <summary>本地日期，形如 20261203，签到和分享按天去重。</summary>
        private static int Today()
        {
            var now = DateTime.Now;
            return now.Year * 10000 + now.Month * 100 + now.Day;
        }
    }
}
