//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 四面子一将、七对、十三幺
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 胡牌牌型。手里的牌已经含和张；已经成立的吃碰杠每组算一个面子，不在手里。
    /// 七对里四张一样算两对。十三幺必须门清。
    /// </summary>
    public static class MjWin
    {

        private static readonly byte[] Orphans =
        {
            MjTile.Wan, 8, MjTile.Tiao, 17, MjTile.Tong, 26,
            MjTile.East, MjTile.South, MjTile.West, MjTile.North,
            MjTile.Red, MjTile.Green, MjTile.White,
        };

        /// <summary>三种牌型里有一种能胡。</summary>
        public static bool IsWin(byte[] hand, int count, int melds)
        {
            return IsThirteen(hand, count, melds) || IsSevenPairs(hand, count, melds) > 0 ||
                   IsStandard(hand, count, melds);
        }

        /// <summary>
        /// 四面子一对将。melds 是已经摆出来的面子数。
        /// </summary>
        public static bool IsStandard(byte[] hand, int count, int melds)
        {
            var counts = new int[MjTile.KindCount];
            if (!Fill(hand, count, counts))
            {
                return false;
            }

            return IsStandard(counts, count, melds);
        }

        /// <summary>用已经数好的张数判四面子一对将。会改这份数组。</summary>
        public static bool IsStandard(int[] counts, int count, int melds)
        {
            if (counts == null)
            {
                return false;
            }

            var sets = 4 - melds;
            if (sets < 0 || count != sets * 3 + 2)
            {
                return false;
            }

            if (sets == 0)
            {
                var pairs = 0;
                for (var i = 0; i < counts.Length; i++)
                {
                    if (counts[i] == 0)
                    {
                        continue;
                    }

                    if (counts[i] != 2)
                    {
                        return false;
                    }

                    pairs++;
                }

                return pairs == 1;
            }

            for (var i = 0; i < counts.Length; i++)
            {
                if (counts[i] < 2)
                {
                    continue;
                }

                counts[i] -= 2;
                if (Sets(counts, sets))
                {
                    return true;
                }

                counts[i] += 2;
            }

            return false;
        }

        /// <summary>
        /// 七对。0 不是，1 普通，2 豪华，3 双豪华，4 三豪华。有副露就不是。
        /// </summary>
        public static int IsSevenPairs(byte[] hand, int count, int melds)
        {
            if (melds != 0 || count != MjTile.DealerCount)
            {
                return 0;
            }

            var counts = new int[MjTile.KindCount];
            if (!Fill(hand, count, counts))
            {
                return 0;
            }

            var pairs = 0;
            var quads = 0;
            for (var i = 0; i < counts.Length; i++)
            {
                if (counts[i] == 0)
                {
                    continue;
                }

                if ((counts[i] & 1) != 0)
                {
                    return 0;
                }

                pairs += counts[i] / 2;
                if (counts[i] == 4)
                {
                    quads++;
                }
            }

            if (pairs != 7 || quads > 3)
            {
                return 0;
            }

            return quads + 1;
        }

        /// <summary>十三幺。必须没有副露。</summary>
        public static bool IsThirteen(byte[] hand, int count, int melds)
        {
            if (melds != 0 || count != MjTile.DealerCount)
            {
                return false;
            }

            var counts = new int[MjTile.KindCount];
            if (!Fill(hand, count, counts))
            {
                return false;
            }

            var pair = 0;
            for (var i = 0; i < Orphans.Length; i++)
            {
                var n = counts[Orphans[i]];
                if (n < 1 || n > 2)
                {
                    return false;
                }

                if (n == 2)
                {
                    pair++;
                }

                counts[Orphans[i]] = 0;
            }

            if (pair != 1)
            {
                return false;
            }

            for (var i = 0; i < counts.Length; i++)
            {
                if (counts[i] != 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool Fill(byte[] hand, int count, int[] counts)
        {
            if (hand == null || count < 0 || count > hand.Length)
            {
                return false;
            }

            for (var i = 0; i < count; i++)
            {
                if (hand[i] >= MjTile.KindCount)
                {
                    return false;
                }

                counts[hand[i]]++;
            }

            return true;
        }

        private static bool Sets(int[] counts, int need)
        {
            if (need == 0)
            {
                for (var i = 0; i < counts.Length; i++)
                {
                    if (counts[i] != 0)
                    {
                        return false;
                    }
                }

                return true;
            }

            var tile = 0;
            while (tile < counts.Length && counts[tile] == 0)
            {
                tile++;
            }

            if (tile == counts.Length)
            {
                return false;
            }

            if (counts[tile] >= 3)
            {
                counts[tile] -= 3;
                if (Sets(counts, need - 1))
                {
                    return true;
                }

                counts[tile] += 3;
            }

            if (MjTile.IsSuit((byte)tile) && MjTile.Rank((byte)tile) <= 6 && counts[tile] > 0 &&
                counts[tile + 1] > 0 && counts[tile + 2] > 0)
            {
                counts[tile]--;
                counts[tile + 1]--;
                counts[tile + 2]--;
                if (Sets(counts, need - 1))
                {
                    return true;
                }

                counts[tile]++;
                counts[tile + 1]++;
                counts[tile + 2]++;
            }

            return false;
        }
    }
}
