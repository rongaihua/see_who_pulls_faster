//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 牌型。同牌型同长度比点数，炸弹压普通牌，王炸压炸弹
//---

namespace DouDiZhu.Common
{

    /// <summary>一手牌的牌型。Kind 为 0 表示还没有上一手，谁先出都行。</summary>
    public struct DdzPattern
    {

        /// <summary>单张。</summary>
        public const int Single = 1;

        /// <summary>对子。</summary>
        public const int Pair = 2;

        /// <summary>三张。</summary>
        public const int Triple = 3;

        /// <summary>三带一。</summary>
        public const int TripleOne = 4;

        /// <summary>三带一对。</summary>
        public const int TriplePair = 5;

        /// <summary>顺子，至少五张。</summary>
        public const int Straight = 6;

        /// <summary>连对，至少三对。</summary>
        public const int PairRun = 7;

        /// <summary>飞机，不带翅膀。</summary>
        public const int Plane = 8;

        /// <summary>飞机带单。</summary>
        public const int PlaneSingle = 9;

        /// <summary>飞机带对。</summary>
        public const int PlanePair = 10;

        /// <summary>四带两张单。</summary>
        public const int FourTwo = 11;

        /// <summary>四带两对。</summary>
        public const int FourPairs = 12;

        /// <summary>炸弹。</summary>
        public const int Bomb = 13;

        /// <summary>王炸。</summary>
        public const int Rocket = 14;

        /// <summary>哪一种。0 表示没有。</summary>
        public int Kind;

        /// <summary>用来比大小的点数。</summary>
        public int Key;

        /// <summary>顺子张数、连对的对子数、飞机的三张组数。其余牌型是 0。</summary>
        public int Length;

        /// <summary>认这几张牌。认不出就是 false。</summary>
        public static bool TryParse(int[] cards, int count, out DdzPattern pattern)
        {
            pattern = default;
            if (cards == null || count < 1 || count > 20)
            {
                return false;
            }

            var cnt = new int[DdzCard.Ranks];
            var used = new bool[DdzCard.Count];
            for (var i = 0; i < count; i++)
            {
                var card = cards[i];
                if (card < 0 || card >= DdzCard.Count || used[card])
                {
                    return false;
                }

                used[card] = true;
                cnt[DdzCard.Rank(card)]++;
            }

            if (count == 2 && cnt[13] == 1 && cnt[14] == 1)
            {
                pattern = Of(Rocket, 16, 0);
                return true;
            }

            if (count == 4 && RankOf(cnt, 4) >= 0)
            {
                pattern = Of(Bomb, RankOf(cnt, 4), 0);
                return true;
            }

            if (count == 1)
            {
                pattern = Of(Single, DdzCard.Rank(cards[0]), 0);
                return true;
            }

            if (count == 2 && RankOf(cnt, 2) >= 0)
            {
                pattern = Of(Pair, RankOf(cnt, 2), 0);
                return true;
            }

            if (count == 3 && RankOf(cnt, 3) >= 0)
            {
                pattern = Of(Triple, RankOf(cnt, 3), 0);
                return true;
            }

            if (count == 4 && RankOf(cnt, 3) >= 0 && RanksWith(cnt, 1) == 1)
            {
                pattern = Of(TripleOne, RankOf(cnt, 3), 0);
                return true;
            }

            if (count == 5 && RankOf(cnt, 3) >= 0 && RankOf(cnt, 2) >= 0)
            {
                pattern = Of(TriplePair, RankOf(cnt, 3), 0);
                return true;
            }

            if (TryStraight(cnt, count, out pattern))
            {
                return true;
            }

            if (TryPairRun(cnt, count, out pattern))
            {
                return true;
            }

            if (TryFour(cnt, count, out pattern))
            {
                return true;
            }

            return TryPlane(cnt, count, out pattern);
        }

        /// <summary>后一手压得住前一手。前一手 Kind 为 0 时，任何合法牌型都可以先出。</summary>
        public static bool Beats(DdzPattern next, DdzPattern prev)
        {
            if (next.Kind == 0)
            {
                return false;
            }

            if (prev.Kind == 0)
            {
                return true;
            }

            if (next.Kind == Rocket)
            {
                return prev.Kind != Rocket;
            }

            if (prev.Kind == Rocket)
            {
                return false;
            }

            if (next.Kind == Bomb)
            {
                if (prev.Kind != Bomb)
                {
                    return true;
                }

                return next.Key > prev.Key;
            }

            if (prev.Kind == Bomb)
            {
                return false;
            }

            if (next.Kind != prev.Kind || next.Length != prev.Length)
            {
                return false;
            }

            return next.Key > prev.Key;
        }

        /// <summary>牌型名字，界面上写上一手。</summary>
        public static string NameOf(int kind)
        {
            switch (kind)
            {
                case Single: return "单张";
                case Pair: return "对子";
                case Triple: return "三张";
                case TripleOne: return "三带一";
                case TriplePair: return "三带一对";
                case Straight: return "顺子";
                case PairRun: return "连对";
                case Plane: return "飞机";
                case PlaneSingle: return "飞机带单";
                case PlanePair: return "飞机带对";
                case FourTwo: return "四带二";
                case FourPairs: return "四带两对";
                case Bomb: return "炸弹";
                case Rocket: return "王炸";
                default: return "";
            }
        }

        private static DdzPattern Of(int kind, int key, int length)
        {
            return new DdzPattern { Kind = kind, Key = key, Length = length };
        }

        /// <summary>第一个恰好有 need 张的点数。没有就是 -1。</summary>
        private static int RankOf(int[] cnt, int need)
        {
            for (var r = 0; r < cnt.Length; r++)
            {
                if (cnt[r] == need)
                {
                    return r;
                }
            }

            return -1;
        }

        /// <summary>有几档点数恰好是 need 张。</summary>
        private static int RanksWith(int[] cnt, int need)
        {
            var n = 0;
            for (var r = 0; r < cnt.Length; r++)
            {
                if (cnt[r] == need)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>五张以上连续单牌，到 A 为止，不含 2 和王。</summary>
        private static bool TryStraight(int[] cnt, int count, out DdzPattern pattern)
        {
            pattern = default;
            if (count < 5 || UsedAbove(cnt, DdzCard.Ace))
            {
                return false;
            }

            if (!OneRun(cnt, 1, 5, DdzCard.Ace, out var high, out var len) || len != count)
            {
                return false;
            }

            pattern = Of(Straight, high, len);
            return true;
        }

        /// <summary>至少三对连续，不含 2 和王。</summary>
        private static bool TryPairRun(int[] cnt, int count, out DdzPattern pattern)
        {
            pattern = default;
            if (count < 6 || count % 2 != 0 || UsedAbove(cnt, DdzCard.Ace))
            {
                return false;
            }

            if (!OneRun(cnt, 2, 3, DdzCard.Ace, out var high, out var len) || len * 2 != count)
            {
                return false;
            }

            pattern = Of(PairRun, high, len);
            return true;
        }

        /// <summary>四带两张单，或四带两对。两张单不能凑成一对。</summary>
        private static bool TryFour(int[] cnt, int count, out DdzPattern pattern)
        {
            pattern = default;
            var four = -1;
            for (var r = 0; r <= DdzCard.Two; r++)
            {
                if (cnt[r] != 4)
                {
                    continue;
                }

                if (four >= 0)
                {
                    return false;
                }

                four = r;
            }

            if (four < 0)
            {
                return false;
            }

            if (count == 6)
            {
                var singles = 0;
                for (var r = 0; r < cnt.Length; r++)
                {
                    if (r == four || cnt[r] == 0)
                    {
                        continue;
                    }

                    if (cnt[r] != 1)
                    {
                        return false;
                    }

                    singles++;
                }

                if (singles != 2)
                {
                    return false;
                }

                pattern = Of(FourTwo, four, 0);
                return true;
            }

            if (count == 8)
            {
                var pairs = 0;
                for (var r = 0; r < cnt.Length; r++)
                {
                    if (r == four || cnt[r] == 0)
                    {
                        continue;
                    }

                    if (cnt[r] != 2)
                    {
                        return false;
                    }

                    pairs++;
                }

                if (pairs != 2)
                {
                    return false;
                }

                pattern = Of(FourPairs, four, 0);
                return true;
            }

            return false;
        }

        /// <summary>连续三张。翅膀数量要和组数一样：不带、带单，或带对。</summary>
        private static bool TryPlane(int[] cnt, int count, out DdzPattern pattern)
        {
            pattern = default;
            if (!OneRun(cnt, 3, 2, DdzCard.Ace, out var high, out var groups))
            {
                return false;
            }

            var extra = count - groups * 3;
            if (extra == 0)
            {
                pattern = Of(Plane, high, groups);
                return true;
            }

            if (extra == groups)
            {
                pattern = Of(PlaneSingle, high, groups);
                return true;
            }

            if (extra == groups * 2 && ExtraPairs(cnt, high, groups))
            {
                pattern = Of(PlanePair, high, groups);
                return true;
            }

            return false;
        }

        /// <summary>飞机身子以外，恰好 groups 个对子。</summary>
        private static bool ExtraPairs(int[] cnt, int high, int groups)
        {
            var low = high - groups + 1;
            var pairs = 0;
            for (var r = 0; r < cnt.Length; r++)
            {
                if (r >= low && r <= high)
                {
                    if (cnt[r] != 3)
                    {
                        return false;
                    }

                    continue;
                }

                if (cnt[r] == 0)
                {
                    continue;
                }

                if (cnt[r] != 2)
                {
                    return false;
                }

                pairs++;
            }

            return pairs == groups;
        }

        /// <summary>比 max 大的点数还有没有牌。</summary>
        private static bool UsedAbove(int[] cnt, int max)
        {
            for (var r = max + 1; r < cnt.Length; r++)
            {
                if (cnt[r] > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>0 到 max 里，恰好 need 张的点数要连成一段，而且只有这一段。</summary>
        private static bool OneRun(int[] cnt, int need, int minLen, int maxRank, out int high, out int len)
        {
            high = 0;
            len = 0;
            var blocks = 0;
            var start = -1;
            var foundLen = 0;
            var foundHigh = 0;
            for (var r = 0; r <= maxRank; r++)
            {
                if (cnt[r] == need)
                {
                    if (start < 0)
                    {
                        start = r;
                    }
                }
                else if (start >= 0)
                {
                    blocks++;
                    foundLen = r - start;
                    foundHigh = r - 1;
                    start = -1;
                }
            }

            if (start >= 0)
            {
                blocks++;
                foundLen = maxRank - start + 1;
                foundHigh = maxRank;
            }

            if (blocks != 1 || foundLen < minLen)
            {
                return false;
            }

            len = foundLen;
            high = foundHigh;
            return true;
        }
    }
}
