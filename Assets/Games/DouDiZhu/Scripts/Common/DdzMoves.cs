//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 从一手牌里列出能出的牌。提示和电脑都用这一份
//---

namespace DouDiZhu.Common
{

    /// <summary>一手牌里能出的几种走法。满了就不再往里加。</summary>
    public sealed class DdzMoves
    {

        /// <summary>最多收这么多种。</summary>
        public const int Cap = 768;

        private readonly int[] mData = new int[Cap * 20];

        private readonly int[] mLen = new int[Cap];

        private readonly DdzPattern[] mPat = new DdzPattern[Cap];

        /// <summary>当前有几种。</summary>
        public int Count { get; private set; }

        /// <summary>清空。</summary>
        public void Clear()
        {
            Count = 0;
        }

        /// <summary>第 index 种有几张。</summary>
        public int Length(int index)
        {
            return mLen[index];
        }

        /// <summary>第 index 种的牌型。</summary>
        public DdzPattern Pattern(int index)
        {
            return mPat[index];
        }

        /// <summary>把第 index 种抄进 dest。返回张数。</summary>
        public int Copy(int index, int[] dest)
        {
            var n = mLen[index];
            var at = index * 20;
            for (var i = 0; i < n; i++)
            {
                dest[i] = mData[at + i];
            }

            return n;
        }

        /// <summary>
        /// 列出能出的牌。target.Kind 为 0 就是先出，否则只要压得住的。
        /// 同点的牌只取这一档里靠前的几张，花色不影响牌型。
        /// </summary>
        public static void Collect(int[] hand, int handCount, DdzPattern target, DdzMoves into)
        {
            into.Clear();
            var cnt = new int[DdzCard.Ranks];
            var id = new int[DdzCard.Ranks, 4];
            for (var i = 0; i < handCount; i++)
            {
                var rank = DdzCard.Rank(hand[i]);
                if (cnt[rank] >= 4)
                {
                    continue;
                }

                id[rank, cnt[rank]] = hand[i];
                cnt[rank]++;
            }

            var lead = target.Kind == 0;
            var buf = new int[20];
            for (var r = 0; r < DdzCard.Ranks; r++)
            {
                if (cnt[r] >= 1)
                {
                    buf[0] = id[r, 0];
                    Consider(into, buf, 1, lead, target);
                }

                if (cnt[r] >= 2)
                {
                    Take(id, r, 2, buf, 0);
                    Consider(into, buf, 2, lead, target);
                }

                if (cnt[r] >= 3)
                {
                    Take(id, r, 3, buf, 0);
                    Consider(into, buf, 3, lead, target);
                }

                if (cnt[r] >= 4)
                {
                    Take(id, r, 4, buf, 0);
                    Consider(into, buf, 4, lead, target);
                }
            }

            if (cnt[13] > 0 && cnt[14] > 0)
            {
                buf[0] = id[13, 0];
                buf[1] = id[14, 0];
                Consider(into, buf, 2, lead, target);
            }

            Triples(cnt, id, buf, into, lead, target);
            Straights(cnt, id, buf, into, lead, target);
            PairRuns(cnt, id, buf, into, lead, target);
            Planes(cnt, id, buf, into, lead, target);
            Fours(cnt, id, buf, into, lead, target);
        }

        private static void Triples(int[] cnt, int[,] id, int[] buf, DdzMoves into, bool lead, DdzPattern target)
        {
            for (var body = 0; body < DdzCard.Ranks; body++)
            {
                if (cnt[body] < 3)
                {
                    continue;
                }

                for (var kick = 0; kick < DdzCard.Ranks; kick++)
                {
                    if (kick == body || cnt[kick] < 1)
                    {
                        continue;
                    }

                    Take(id, body, 3, buf, 0);
                    buf[3] = id[kick, 0];
                    Consider(into, buf, 4, lead, target);
                    if (cnt[kick] >= 2)
                    {
                        Take(id, kick, 2, buf, 3);
                        Consider(into, buf, 5, lead, target);
                    }
                }
            }
        }

        private static void Straights(int[] cnt, int[,] id, int[] buf, DdzMoves into, bool lead, DdzPattern target)
        {
            for (var len = 5; len <= 12; len++)
            {
                for (var start = 0; start + len - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, len, 1))
                    {
                        continue;
                    }

                    for (var k = 0; k < len; k++)
                    {
                        buf[k] = id[start + k, 0];
                    }

                    Consider(into, buf, len, lead, target);
                }
            }
        }

        private static void PairRuns(int[] cnt, int[,] id, int[] buf, DdzMoves into, bool lead, DdzPattern target)
        {
            for (var pairs = 3; pairs <= 10; pairs++)
            {
                for (var start = 0; start + pairs - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, pairs, 2))
                    {
                        continue;
                    }

                    for (var k = 0; k < pairs; k++)
                    {
                        Take(id, start + k, 2, buf, k * 2);
                    }

                    Consider(into, buf, pairs * 2, lead, target);
                }
            }
        }

        private static void Planes(int[] cnt, int[,] id, int[] buf, DdzMoves into, bool lead, DdzPattern target)
        {
            for (var groups = 2; groups <= 6; groups++)
            {
                for (var start = 0; start + groups - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, groups, 3))
                    {
                        continue;
                    }

                    for (var k = 0; k < groups; k++)
                    {
                        Take(id, start + k, 3, buf, k * 3);
                    }

                    var body = groups * 3;
                    Consider(into, buf, body, lead, target);
                    WingSingles(cnt, id, buf, body, start, groups, into, lead, target);
                    WingPairs(cnt, id, buf, body, start, groups, into, lead, target);
                }
            }
        }

        /// <summary>翅膀取点数最小的几张。玩家要别的翅膀，自己点牌再出。</summary>
        private static void WingSingles(int[] cnt, int[,] id, int[] buf, int body, int start, int groups,
            DdzMoves into, bool lead, DdzPattern target)
        {
            var wing = new int[20];
            var n = 0;
            for (var r = 0; r < DdzCard.Ranks && n < wing.Length; r++)
            {
                if (r >= start && r < start + groups)
                {
                    continue;
                }

                for (var k = 0; k < cnt[r] && n < wing.Length; k++)
                {
                    wing[n++] = id[r, k];
                }
            }

            if (n < groups)
            {
                return;
            }

            for (var i = 0; i < groups; i++)
            {
                buf[body + i] = wing[i];
            }

            Consider(into, buf, body + groups, lead, target);
        }

        private static void WingPairs(int[] cnt, int[,] id, int[] buf, int body, int start, int groups,
            DdzMoves into, bool lead, DdzPattern target)
        {
            var ranks = new int[DdzCard.Ranks];
            var n = 0;
            for (var r = 0; r < DdzCard.Ranks; r++)
            {
                if (r >= start && r < start + groups)
                {
                    continue;
                }

                if (cnt[r] >= 2)
                {
                    ranks[n++] = r;
                }
            }

            if (n < groups)
            {
                return;
            }

            var at = body;
            for (var i = 0; i < groups; i++)
            {
                Take(id, ranks[i], 2, buf, at);
                at += 2;
            }

            Consider(into, buf, at, lead, target);
        }

        private static void Fours(int[] cnt, int[,] id, int[] buf, DdzMoves into, bool lead, DdzPattern target)
        {
            for (var r = 0; r <= DdzCard.Two; r++)
            {
                if (cnt[r] < 4)
                {
                    continue;
                }

                var singles = new int[DdzCard.Ranks];
                var sn = 0;
                var pairs = new int[DdzCard.Ranks];
                var pn = 0;
                for (var o = 0; o < DdzCard.Ranks; o++)
                {
                    if (o == r)
                    {
                        continue;
                    }

                    if (cnt[o] >= 1)
                    {
                        singles[sn++] = o;
                    }

                    if (cnt[o] >= 2)
                    {
                        pairs[pn++] = o;
                    }
                }

                for (var i = 0; i < sn; i++)
                {
                    for (var j = i + 1; j < sn; j++)
                    {
                        Take(id, r, 4, buf, 0);
                        buf[4] = id[singles[i], 0];
                        buf[5] = id[singles[j], 0];
                        Consider(into, buf, 6, lead, target);
                    }
                }

                for (var i = 0; i < pn; i++)
                {
                    for (var j = i + 1; j < pn; j++)
                    {
                        Take(id, r, 4, buf, 0);
                        Take(id, pairs[i], 2, buf, 4);
                        Take(id, pairs[j], 2, buf, 6);
                        Consider(into, buf, 8, lead, target);
                    }
                }
            }
        }

        private static bool Has(int[] cnt, int start, int len, int need)
        {
            for (var k = 0; k < len; k++)
            {
                if (cnt[start + k] < need)
                {
                    return false;
                }
            }

            return true;
        }

        private static void Take(int[,] id, int rank, int n, int[] buf, int at)
        {
            for (var i = 0; i < n; i++)
            {
                buf[at + i] = id[rank, i];
            }
        }

        private static void Consider(DdzMoves into, int[] buf, int n, bool lead, DdzPattern target)
        {
            if (into.Count >= Cap)
            {
                return;
            }

            if (!DdzPattern.TryParse(buf, n, out var pat))
            {
                return;
            }

            if (!lead && !DdzPattern.Beats(pat, target))
            {
                return;
            }

            var at = into.Count * 20;
            for (var i = 0; i < n; i++)
            {
                into.mData[at + i] = buf[i];
            }

            into.mLen[into.Count] = n;
            into.mPat[into.Count] = pat;
            into.Count++;
        }

        /// <summary>
        /// 跟牌提示的下一档。prev 小于 0 时从最小的普通牌开始，炸弹和王炸排在后面。
        /// 到头就回到最小的那档。
        /// </summary>
        public int NextFollow(int prev)
        {
            if (Count <= 0)
            {
                return -1;
            }

            var first = 0;
            for (var i = 1; i < Count; i++)
            {
                if (FollowBefore(i, first))
                {
                    first = i;
                }
            }

            if (prev < 0 || prev >= Count)
            {
                return first;
            }

            var next = -1;
            for (var i = 0; i < Count; i++)
            {
                if (!FollowBefore(prev, i))
                {
                    continue;
                }

                if (next < 0 || FollowBefore(i, next))
                {
                    next = i;
                }
            }

            return next >= 0 ? next : first;
        }

        /// <summary>a 应该比 b 更早提示。普通牌按点数从小到大，炸弹其次，王炸最后。</summary>
        private bool FollowBefore(int a, int b)
        {
            var bombA = BombOrder(mPat[a]);
            var bombB = BombOrder(mPat[b]);
            if (bombA != bombB)
            {
                return bombA < bombB;
            }

            if (mPat[a].Key != mPat[b].Key)
            {
                return mPat[a].Key < mPat[b].Key;
            }

            if (mLen[a] != mLen[b])
            {
                return mLen[a] < mLen[b];
            }

            return a < b;
        }

        private static int BombOrder(DdzPattern pat)
        {
            if (pat.Kind == DdzPattern.Rocket)
            {
                return 2;
            }

            if (pat.Kind == DdzPattern.Bomb)
            {
                return 1;
            }

            return 0;
        }
    }
}
