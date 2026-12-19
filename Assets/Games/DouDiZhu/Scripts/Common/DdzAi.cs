//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 电脑。叫分看炸弹和大牌。先出不先甩 2 和王，跟牌出最小的一手，炸弹留给残牌
//---

namespace DouDiZhu.Common
{

    /// <summary>替一个座位拿主意。出牌写进调用方的数组。</summary>
    public static class DdzAi
    {

        /// <summary>叫几分。叫不过当前的分就返回 0。</summary>
        public static int ChooseBid(int[] hand, int count, int current)
        {
            var cnt = new int[DdzCard.Ranks];
            for (var i = 0; i < count; i++)
            {
                cnt[DdzCard.Rank(hand[i])]++;
            }

            var bombs = 0;
            for (var r = 0; r <= DdzCard.Two; r++)
            {
                if (cnt[r] == 4)
                {
                    bombs++;
                }
            }

            var strength = bombs * 3;
            if (cnt[13] > 0 && cnt[14] > 0)
            {
                strength += 3;
            }
            else if (cnt[14] > 0)
            {
                strength += 2;
            }
            else if (cnt[13] > 0)
            {
                strength += 1;
            }

            strength += cnt[DdzCard.Two];
            if (cnt[DdzCard.Ace] >= 2)
            {
                strength += 1;
            }

            var want = 0;
            if (strength >= 8 || bombs >= 2)
            {
                want = 3;
            }
            else if (strength >= 5 || bombs >= 1)
            {
                want = 2;
            }
            else if (strength >= 3)
            {
                want = 1;
            }

            if (want <= current)
            {
                return 0;
            }

            return want;
        }

        /// <summary>
        /// 出牌张数。返回 0 就是不出。
        /// 一手能走完就走完。先出时，还有小牌就不动 2 和王。跟牌优先最小的普通牌，对手只剩一两张才炸。
        /// </summary>
        public static int ChoosePlay(int[] hand, int count, DdzPattern target, int oppMin, int[] dest)
        {
            if (count <= 0)
            {
                return 0;
            }

            var lead = target.Kind == 0;
            if (DdzPattern.TryParse(hand, count, out var whole) && (lead || DdzPattern.Beats(whole, target)))
            {
                for (var i = 0; i < count; i++)
                {
                    dest[i] = hand[i];
                }

                return count;
            }

            var moves = new DdzMoves();
            DdzMoves.Collect(hand, count, target, moves);
            var allowBomb = oppMin <= 2;
            var spareControl = lead && HasPlainLead(moves);
            var best = -1;
            var bestKey = 99;
            var bestLen = lead ? -1 : 99;
            var bestBomb = false;
            var probe = new int[20];
            for (var i = 0; i < moves.Count; i++)
            {
                var pat = moves.Pattern(i);
                var len = moves.Length(i);
                var bomb = pat.Kind == DdzPattern.Bomb || pat.Kind == DdzPattern.Rocket;
                if (!lead && bomb && !allowBomb)
                {
                    continue;
                }

                if (spareControl && UsesControl(moves, i, probe))
                {
                    continue;
                }

                if (best >= 0)
                {
                    var worse = bomb && !bestBomb;
                    var better = !bomb && bestBomb;
                    if (worse)
                    {
                        continue;
                    }

                    if (!better)
                    {
                        if (lead)
                        {
                            if (len < bestLen || (len == bestLen && pat.Key >= bestKey))
                            {
                                continue;
                            }
                        }
                        else if (pat.Key > bestKey || (pat.Key == bestKey && len >= bestLen))
                        {
                            continue;
                        }
                    }
                }

                best = i;
                bestKey = pat.Key;
                bestLen = len;
                bestBomb = bomb;
            }

            if (best < 0)
            {
                return 0;
            }

            return moves.Copy(best, dest);
        }

        /// <summary>先出时还有不含 2 和王、也不是炸弹的一手。</summary>
        private static bool HasPlainLead(DdzMoves moves)
        {
            var probe = new int[20];
            for (var i = 0; i < moves.Count; i++)
            {
                var pat = moves.Pattern(i);
                if (pat.Kind == DdzPattern.Bomb || pat.Kind == DdzPattern.Rocket)
                {
                    continue;
                }

                if (!UsesControl(moves, i, probe))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>这一手里有 2 或王。</summary>
        private static bool UsesControl(DdzMoves moves, int index, int[] probe)
        {
            var n = moves.Copy(index, probe);
            for (var i = 0; i < n; i++)
            {
                if (DdzCard.Rank(probe[i]) >= DdzCard.Two)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>超时先出时，打点数最小的一张。跟牌就不出。</summary>
        public static int Timeout(int[] hand, int count, bool lead, int[] dest)
        {
            if (!lead || count <= 0)
            {
                return 0;
            }

            dest[0] = hand[0];
            return 1;
        }
    }
}
