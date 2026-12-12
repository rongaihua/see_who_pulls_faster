//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 滑过的牌里挑一手。飞机带对优先，其次连对和顺子比长度
//---

namespace DouDiZhu.Common
{

    /// <summary>从划过的几张牌里决定抬起哪一手。</summary>
    public static class DdzSlide
    {

        /// <summary>
        /// 挑一手写进 dest，返回张数。
        /// 有飞机带对就用最长的那组。否则连对的对数不少于顺子张数才用连对，不然用最长的顺子。
        /// 这三种都没有，跟牌时改挑最小的一手能压住的。先出就原样留下划过的牌。
        /// </summary>
        public static int Pick(int[] cards, int count, DdzPattern target, int[] dest)
        {
            if (cards == null || dest == null || count <= 0)
            {
                return 0;
            }

            if (count > 20)
            {
                count = 20;
            }

            var shaped = Structure(cards, count, dest);
            if (shaped > 0)
            {
                return shaped;
            }

            if (target.Kind != 0)
            {
                var moves = new DdzMoves();
                DdzMoves.Collect(cards, count, target, moves);
                if (moves.Count > 0)
                {
                    return moves.Copy(0, dest);
                }
            }

            for (var i = 0; i < count; i++)
            {
                dest[i] = cards[i];
            }

            return count;
        }

        /// <summary>顺子、连对、飞机带对。没有就返回 0。</summary>
        private static int Structure(int[] cards, int count, int[] dest)
        {
            var cnt = new int[DdzCard.Ranks];
            var id = new int[DdzCard.Ranks, 4];
            for (var i = 0; i < count; i++)
            {
                var card = cards[i];
                if (card < 0 || card >= DdzCard.Count)
                {
                    continue;
                }

                var rank = DdzCard.Rank(card);
                if (cnt[rank] >= 4)
                {
                    continue;
                }

                id[rank, cnt[rank]] = card;
                cnt[rank]++;
            }

            var straightStart = -1;
            var straightLen = 0;
            for (var len = 12; len >= 5; len--)
            {
                var found = false;
                for (var start = 0; start + len - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, len, 1))
                    {
                        continue;
                    }

                    straightStart = start;
                    straightLen = len;
                    found = true;
                    break;
                }

                if (found)
                {
                    break;
                }
            }

            var pairStart = -1;
            var pairLen = 0;
            for (var len = 10; len >= 3; len--)
            {
                var found = false;
                for (var start = 0; start + len - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, len, 2))
                    {
                        continue;
                    }

                    pairStart = start;
                    pairLen = len;
                    found = true;
                    break;
                }

                if (found)
                {
                    break;
                }
            }

            var planeStart = -1;
            var planeGroups = 0;
            for (var groups = 4; groups >= 2; groups--)
            {
                var found = false;
                for (var start = 0; start + groups - 1 <= DdzCard.Ace; start++)
                {
                    if (!Has(cnt, start, groups, 3) || OutsidePairs(cnt, start, groups) < groups)
                    {
                        continue;
                    }

                    planeStart = start;
                    planeGroups = groups;
                    found = true;
                    break;
                }

                if (found)
                {
                    break;
                }
            }

            var use = 0;
            if (straightStart >= 0)
            {
                use = 1;
            }

            if (pairStart >= 0 && pairLen >= straightLen)
            {
                use = 2;
            }

            if (planeStart >= 0)
            {
                use = 3;
            }

            if (use == 1)
            {
                for (var k = 0; k < straightLen; k++)
                {
                    dest[k] = id[straightStart + k, 0];
                }

                return straightLen;
            }

            if (use == 2)
            {
                var at = 0;
                for (var k = 0; k < pairLen; k++)
                {
                    dest[at++] = id[pairStart + k, 0];
                    dest[at++] = id[pairStart + k, 1];
                }

                return at;
            }

            if (use != 3)
            {
                return 0;
            }

            var n = 0;
            for (var k = 0; k < planeGroups; k++)
            {
                dest[n++] = id[planeStart + k, 0];
                dest[n++] = id[planeStart + k, 1];
                dest[n++] = id[planeStart + k, 2];
            }

            var taken = 0;
            for (var r = 0; r < DdzCard.Ranks && taken < planeGroups; r++)
            {
                if (r >= planeStart && r < planeStart + planeGroups)
                {
                    continue;
                }

                if (cnt[r] < 2)
                {
                    continue;
                }

                dest[n++] = id[r, 0];
                dest[n++] = id[r, 1];
                taken++;
            }

            return n;
        }

        private static int OutsidePairs(int[] cnt, int start, int groups)
        {
            var n = 0;
            for (var r = 0; r < cnt.Length; r++)
            {
                if (r >= start && r < start + groups)
                {
                    continue;
                }

                if (cnt[r] >= 2)
                {
                    n++;
                }
            }

            return n;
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
    }
}
