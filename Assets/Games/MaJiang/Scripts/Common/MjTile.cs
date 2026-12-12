//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 大众麻将的 34 种牌。每种四张，没有花
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 牌张编号。0–8 万，9–17 条，18–26 筒，27–30 东南西北，31–33 中发白。
    /// 同一种的四张不另编号，牌墙里重复写四次。
    /// </summary>
    public static class MjTile
    {

        /// <summary>万、条、筒、风、箭一共几种。</summary>
        public const int KindCount = 34;

        /// <summary>每种几张。</summary>
        public const int Copies = 4;

        /// <summary>一副牌的张数。</summary>
        public const int WallCount = KindCount * Copies;

        /// <summary>四家。</summary>
        public const int SeatCount = 4;

        /// <summary>闲家起手。</summary>
        public const int HandCount = 13;

        /// <summary>庄家起手。</summary>
        public const int DealerCount = 14;

        /// <summary>一万。</summary>
        public const byte Wan = 0;

        /// <summary>一条。</summary>
        public const byte Tiao = 9;

        /// <summary>一筒。</summary>
        public const byte Tong = 18;

        /// <summary>东。</summary>
        public const byte East = 27;

        /// <summary>南。</summary>
        public const byte South = 28;

        /// <summary>西。</summary>
        public const byte West = 29;

        /// <summary>北。</summary>
        public const byte North = 30;

        /// <summary>中。</summary>
        public const byte Red = 31;

        /// <summary>发。</summary>
        public const byte Green = 32;

        /// <summary>白。</summary>
        public const byte White = 33;

        /// <summary>是万、条、筒里的一张。字牌不是。</summary>
        public static bool IsSuit(byte tile)
        {
            return tile < East;
        }

        /// <summary>数牌的花色：0 万，1 条，2 筒。字牌是 -1。</summary>
        public static int Suit(byte tile)
        {
            if (tile >= East)
            {
                return -1;
            }

            return tile / 9;
        }

        /// <summary>数牌的点数，从 0 起，0 是一。字牌是 -1。</summary>
        public static int Rank(byte tile)
        {
            if (tile >= East)
            {
                return -1;
            }

            return tile % 9;
        }

        /// <summary>风牌。</summary>
        public static bool IsWind(byte tile)
        {
            return tile >= East && tile <= North;
        }

        /// <summary>箭牌。</summary>
        public static bool IsDragon(byte tile)
        {
            return tile >= Red && tile <= White;
        }
    }
}
