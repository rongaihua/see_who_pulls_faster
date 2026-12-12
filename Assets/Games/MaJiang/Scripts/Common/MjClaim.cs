//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 吃碰杠能不能成立，以及多家同时要牌时谁生效
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 吃、碰、杠的合法性，和一轮应牌里谁优先。
    /// 吃只能吃上家打出的牌。碰和明杠不限来源，不能要自己刚打的。
    /// 暗杠是手里四张。补杠是已经碰出的刻子再摸到第四张。
    /// 多家同时要时，胡先于碰和明杠，碰和明杠先于吃。同一档取逆时针离出牌者最近的一家。
    /// 这里只判断能不能要、该谁要，不改手牌。
    /// </summary>
    public static class MjClaim
    {

        /// <summary>顺子。</summary>
        public const byte MeldChow = 0;

        /// <summary>碰出的刻子。</summary>
        public const byte MeldPong = 1;

        /// <summary>别人打出的第四张，明杠。</summary>
        public const byte MeldMingKong = 2;

        /// <summary>手里四张，暗杠。</summary>
        public const byte MeldAnKong = 3;

        /// <summary>碰过再补成杠。</summary>
        public const byte MeldBuKong = 4;

        /// <summary>胡。和碰、杠、吃一起排优先。</summary>
        public const byte ActHu = 0;

        /// <summary>碰。</summary>
        public const byte ActPong = 1;

        /// <summary>明杠。</summary>
        public const byte ActMingKong = 2;

        /// <summary>吃。</summary>
        public const byte ActChow = 3;

        /// <summary>下家。出牌的下一家才能吃。</summary>
        public static bool IsNext(int from, int seat)
        {
            if ((uint)from >= MjTile.SeatCount || (uint)seat >= MjTile.SeatCount)
            {
                return false;
            }

            return seat == (from + 1) % MjTile.SeatCount;
        }

        /// <summary>另外三家。自己刚打出的牌不能碰、不能杠。</summary>
        public static bool IsOther(int from, int seat)
        {
            if ((uint)from >= MjTile.SeatCount || (uint)seat >= MjTile.SeatCount)
            {
                return false;
            }

            return seat != from;
        }

        /// <summary>
        /// 下家手里能不能吃这张。能吃时至少有一组。
        /// </summary>
        public static bool CanChow(int from, int seat, byte tile, byte[] hand, int count)
        {
            return IsNext(from, seat) && ListChow(tile, hand, count, null, null) > 0;
        }

        /// <summary>
        /// 写出这张牌能配成的吃法。每组两张是手里的牌，从小到大。
        /// 缓冲可以是 null，这时只返回组数。最多三组。
        /// </summary>
        public static int ListChow(byte tile, byte[] hand, int count, byte[] low, byte[] high)
        {
            if (!MjTile.IsSuit(tile) || hand == null || count < 2)
            {
                return 0;
            }

            var suit = MjTile.Suit(tile);
            var rank = MjTile.Rank(tile);
            var found = 0;
            found = TryChow(suit, rank - 2, rank - 1, hand, count, low, high, found);
            found = TryChow(suit, rank - 1, rank + 1, hand, count, low, high, found);
            found = TryChow(suit, rank + 1, rank + 2, hand, count, low, high, found);
            return found;
        }

        /// <summary>另外一家手里至少两张，可以碰。</summary>
        public static bool CanPong(int from, int seat, byte tile, byte[] hand, int count)
        {
            return IsOther(from, seat) && CountTile(hand, count, tile) >= 2;
        }

        /// <summary>另外一家手里至少三张，可以明杠。</summary>
        public static bool CanMingKong(int from, int seat, byte tile, byte[] hand, int count)
        {
            return IsOther(from, seat) && CountTile(hand, count, tile) >= 3;
        }

        /// <summary>手里四张一样，可以暗杠。</summary>
        public static bool CanAnKong(byte tile, byte[] hand, int count)
        {
            return CountTile(hand, count, tile) >= 4;
        }

        /// <summary>
        /// 已经有这张的碰，手里还有一张，可以补杠。
        /// 明杠、暗杠、吃都不能再补。
        /// </summary>
        public static bool CanBuKong(byte tile, byte[] hand, int handCount, byte[] meldKind, byte[] meldTile, int melds)
        {
            if (CountTile(hand, handCount, tile) < 1 || meldKind == null || meldTile == null || melds < 1)
            {
                return false;
            }

            var n = melds;
            if (n > meldKind.Length)
            {
                n = meldKind.Length;
            }

            if (n > meldTile.Length)
            {
                n = meldTile.Length;
            }

            for (var i = 0; i < n; i++)
            {
                if (meldKind[i] == MeldPong && meldTile[i] == tile)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 一轮应牌里谁生效。返回 claims 里的下标，没有合法的一家就是 -1。
        /// 胡先于碰和明杠，碰和明杠先于吃。同一档里，逆时针离出牌者更近的一家优先。
        /// 自己的申报、以及不是下家的吃，都不算。
        /// </summary>
        public static int Resolve(int from, int[] seats, byte[] acts, int n)
        {
            if ((uint)from >= MjTile.SeatCount || seats == null || acts == null || n < 1)
            {
                return -1;
            }

            if (n > seats.Length)
            {
                n = seats.Length;
            }

            if (n > acts.Length)
            {
                n = acts.Length;
            }

            var best = -1;
            var bestRank = 9;
            var bestDist = 9;
            for (var i = 0; i < n; i++)
            {
                var seat = seats[i];
                if ((uint)seat >= MjTile.SeatCount || seat == from)
                {
                    continue;
                }

                var rank = Rank(acts[i]);
                if (rank > 2)
                {
                    continue;
                }

                if (acts[i] == ActChow && !IsNext(from, seat))
                {
                    continue;
                }

                var dist = (seat - from + MjTile.SeatCount) % MjTile.SeatCount;
                if (rank < bestRank || (rank == bestRank && dist < bestDist))
                {
                    best = i;
                    bestRank = rank;
                    bestDist = dist;
                }
            }

            return best;
        }

        /// <summary>吃的组数、碰杠的张数、以及谁先要到。过了返回 null。</summary>
        public static string Verify()
        {
            var hand = new byte[] { 2, 3, 5, 6 };
            var low = new byte[3];
            var high = new byte[3];
            var found = ListChow(4, hand, 4, low, high);
            if (found != 3 || low[0] != 2 || high[0] != 3 || low[1] != 3 || high[1] != 5 || low[2] != 5 || high[2] != 6)
            {
                return "五万没有配出三组吃";
            }

            var onlyPair = new byte[] { 3, 3 };
            if (ListChow(4, onlyPair, 2, null, null) != 0)
            {
                return "两张一样的牌被当成吃";
            }

            var nine = new byte[] { 6, 7 };
            if (ListChow(8, nine, 2, low, high) != 1 || low[0] != 6 || high[0] != 7)
            {
                return "九万没有只吃七八万";
            }

            var crossed = new byte[] { MjTile.Tiao, (byte)(MjTile.Tiao + 1) };
            if (ListChow(8, crossed, 2, null, null) != 0 || ListChow(MjTile.East, nine, 2, null, null) != 0)
            {
                return "字牌或跨花色也能吃";
            }

            if (!CanChow(0, 1, 4, hand, 4) || CanChow(0, 2, 4, hand, 4) || CanChow(0, 0, 4, hand, 4))
            {
                return "吃没有限定在下家";
            }

            var two = new byte[] { MjTile.East, MjTile.East };
            var three = new byte[] { MjTile.East, MjTile.East, MjTile.East };
            var four = new byte[] { MjTile.East, MjTile.East, MjTile.East, MjTile.East };
            if (CanPong(0, 0, MjTile.East, two, 2) || !CanPong(0, 2, MjTile.East, two, 2) ||
                CanPong(0, 2, MjTile.East, two, 1))
            {
                return "碰的张数或座位不对";
            }

            if (!CanMingKong(0, 2, MjTile.East, three, 3) || CanMingKong(0, 2, MjTile.East, two, 2) ||
                CanMingKong(0, 0, MjTile.East, three, 3))
            {
                return "明杠的张数或座位不对";
            }

            if (!CanPong(0, 2, MjTile.East, three, 3))
            {
                return "有三张时不能改选碰";
            }

            if (!CanAnKong(MjTile.East, four, 4) || CanAnKong(MjTile.East, three, 3))
            {
                return "暗杠不是手里四张";
            }

            var kinds = new byte[] { MeldPong, MeldChow, MeldMingKong };
            var tiles = new byte[] { 4, 4, MjTile.East };
            var one = new byte[] { 4 };
            if (!CanBuKong(4, one, 1, kinds, tiles, 3) || CanBuKong(MjTile.East, one, 1, kinds, tiles, 3) ||
                CanBuKong(4, two, 2, kinds, tiles, 3))
            {
                return "补杠没有认准碰出的刻子";
            }

            if (CanBuKong(4, one, 0, kinds, tiles, 3))
            {
                return "手里没有第四张也能补杠";
            }

            var heldEast = new byte[] { MjTile.East };
            if (CanBuKong(MjTile.East, heldEast, 1, kinds, tiles, 3))
            {
                return "明杠被当成还能补";
            }

            if (Resolve(0, new[] { 3, 1 }, new byte[] { ActHu, ActPong }, 2) != 0)
            {
                return "远处的胡没有压过近处的碰";
            }

            if (Resolve(0, new[] { 2, 1 }, new byte[] { ActPong, ActChow }, 2) != 0)
            {
                return "碰没有压过吃";
            }

            if (Resolve(0, new[] { 3, 1 }, new byte[] { ActPong, ActPong }, 2) != 1)
            {
                return "两家碰时没有取逆时针更近的一家";
            }

            if (Resolve(0, new[] { 2, 1 }, new byte[] { ActMingKong, ActPong }, 2) != 1)
            {
                return "明杠和碰没有按远近分";
            }

            if (Resolve(0, new[] { 3, 2 }, new byte[] { ActHu, ActHu }, 2) != 1)
            {
                return "两家胡时没有截给更近的一家";
            }

            if (Resolve(0, new[] { 2, 0 }, new byte[] { ActChow, ActHu }, 2) != -1)
            {
                return "上家以外的吃或自己的胡也生效了";
            }

            if (Resolve(0, null, null, 0) != -1)
            {
                return "没有人要牌时也选出了一家";
            }

            return null;
        }

        private static int Rank(byte act)
        {
            if (act == ActHu)
            {
                return 0;
            }

            if (act == ActPong || act == ActMingKong)
            {
                return 1;
            }

            if (act == ActChow)
            {
                return 2;
            }

            return 9;
        }

        private static int TryChow(int suit, int lowRank, int highRank, byte[] hand, int count, byte[] low,
            byte[] high, int found)
        {
            if (lowRank < 0 || highRank > 8)
            {
                return found;
            }

            var a = (byte)(suit * 9 + lowRank);
            var b = (byte)(suit * 9 + highRank);
            if (CountTile(hand, count, a) < 1 || CountTile(hand, count, b) < 1)
            {
                return found;
            }

            if (low != null && high != null && found < low.Length && found < high.Length)
            {
                low[found] = a;
                high[found] = b;
            }

            return found + 1;
        }

        private static int CountTile(byte[] hand, int count, byte tile)
        {
            if (hand == null || count < 1)
            {
                return 0;
            }

            if (count > hand.Length)
            {
                count = hand.Length;
            }

            var n = 0;
            for (var i = 0; i < count; i++)
            {
                if (hand[i] == tile)
                {
                    n++;
                }
            }

            return n;
        }
    }
}
