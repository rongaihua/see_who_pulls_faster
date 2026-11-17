//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-17
// Desc: 金币钱包（纯逻辑，存档由上层读写）
//---------------------------------------------------------------------------------------

using System;

namespace SeeWho.Common
{
    /// <summary>
    /// 金币。第一次通关 +50，重复通关 +10；提示一次 20；看广告（占位）+50。
    /// </summary>
    public sealed class Wallet
    {
        /// <summary>
        /// 提示一次多少金币
        /// </summary>
        public const int HintCost = 20;

        /// <summary>
        /// 第一次通关奖励
        /// </summary>
        public const int FirstClearReward = 50;

        /// <summary>
        /// 重复通关奖励
        /// </summary>
        public const int ReplayReward = 10;

        /// <summary>
        /// 看广告（占位）给多少
        /// </summary>
        public const int AdReward = 50;

        /// <summary>
        /// 当前金币
        /// </summary>
        public int Coins { get; private set; }

        /// <summary>
        /// 造一个钱包
        /// </summary>
        /// <param name="coins">初始金币</param>
        public Wallet(int coins)
        {
            Coins = Math.Max(0, coins);
        }

        /// <summary>
        /// 加金币
        /// </summary>
        /// <param name="amount">加多少</param>
        public void Add(int amount)
        {
            if (amount > 0)
            {
                Coins += amount;
            }
        }

        /// <summary>
        /// 够不够
        /// </summary>
        /// <param name="amount">要花多少</param>
        /// <returns>够返回 true</returns>
        public bool CanAfford(int amount)
        {
            return amount <= 0 || Coins >= amount;
        }

        /// <summary>
        /// 花金币，不够就一点不扣
        /// </summary>
        /// <param name="amount">要花多少</param>
        /// <returns>花成功返回 true</returns>
        public bool TrySpend(int amount)
        {
            if (amount <= 0)
            {
                return true;
            }

            if (Coins < amount)
            {
                return false;
            }

            Coins -= amount;
            return true;
        }

        /// <summary>
        /// 打印成一行
        /// </summary>
        /// <returns>摘要</returns>
        public override string ToString()
        {
            return "金币 " + Coins;
        }
    }
}
