//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 一副牌 54 张。点数 3 到 2，再加大王小王
//---

namespace DouDiZhu.Common
{

    /// <summary>牌面。0 到 51 是花色乘 13 加点数，52 小王，53 大王。</summary>
    public static class DdzCard
    {

        /// <summary>一共 54 张。</summary>
        public const int Count = 54;

        /// <summary>小王。</summary>
        public const int JokerSmall = 52;

        /// <summary>大王。</summary>
        public const int JokerBig = 53;

        /// <summary>点数种数，含两张王。</summary>
        public const int Ranks = 15;

        /// <summary>2 的点数。顺子、连对、飞机都不能带它。</summary>
        public const int Two = 12;

        /// <summary>A 的点数。</summary>
        public const int Ace = 11;

        private static readonly string[] RankText =
        {
            "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A", "2",
        };

        private static readonly string[] SuitText = { "黑", "红", "梅", "方" };

        /// <summary>点数。3 是 0，2 是 12，小王 13，大王 14。</summary>
        public static int Rank(int card)
        {
            if (card >= JokerSmall)
            {
                return card - JokerSmall + 13;
            }

            return card % 13;
        }

        /// <summary>花色。王没有花色，返回 -1。0 黑 1 红 2 梅 3 方。</summary>
        public static int Suit(int card)
        {
            if (card >= JokerSmall)
            {
                return -1;
            }

            return card / 13;
        }

        /// <summary>用点数和花色组一张牌。花色 0 到 3。</summary>
        public static int Make(int rank, int suit)
        {
            return suit * 13 + rank;
        }

        /// <summary>红桃、方片、大王用红色。</summary>
        public static bool IsRed(int card)
        {
            if (card == JokerBig)
            {
                return true;
            }

            if (card >= JokerSmall)
            {
                return false;
            }

            var suit = card / 13;
            return suit == 1 || suit == 3;
        }

        /// <summary>牌面文字，例如「黑A」「小王」。</summary>
        public static string Label(int card)
        {
            var rank = Rank(card);
            if (rank == 13)
            {
                return "小王";
            }

            if (rank == 14)
            {
                return "大王";
            }

            return SuitText[Suit(card)] + RankText[rank];
        }

        /// <summary>只写点数，记牌器用。</summary>
        public static string RankLabel(int rank)
        {
            if (rank == 13)
            {
                return "小";
            }

            if (rank == 14)
            {
                return "大";
            }

            if (rank < 0 || rank >= RankText.Length)
            {
                return "";
            }

            return RankText[rank];
        }

        /// <summary>按点数从小到大，同点再按花色。</summary>
        public static void Sort(int[] cards, int count)
        {
            for (var i = 1; i < count; i++)
            {
                var value = cards[i];
                var j = i - 1;
                while (j >= 0 && After(cards[j], value))
                {
                    cards[j + 1] = cards[j];
                    j--;
                }

                cards[j + 1] = value;
            }
        }

        /// <summary>a 应该排在 b 后面。</summary>
        private static bool After(int a, int b)
        {
            var ra = Rank(a);
            var rb = Rank(b);
            if (ra != rb)
            {
                return ra > rb;
            }

            return a > b;
        }
    }
}
