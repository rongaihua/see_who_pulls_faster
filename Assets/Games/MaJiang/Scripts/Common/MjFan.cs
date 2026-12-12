//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 番相加。互斥在合计时收掉，点炮和自摸按总番付钱
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 番种和合计。四面子一将带平胡；七对和十三幺不带平胡。
    /// 清一色、混一色、字一色只留最高。七对一档只留最高，并且不加碰碰胡。
    /// 大三元不含小三元，大四喜不含小四喜。十三幺只再加自摸。
    /// 底分 1，一家所付是底分乘总番。
    /// </summary>
    public static class MjFan
    {

        public const int Base = 1;

        public const int Ping = 1 << 0;

        public const int Duan = 1 << 1;

        public const int Closed = 1 << 2;

        public const int Self = 1 << 3;

        public const int Blossom = 1 << 4;

        public const int Rob = 1 << 5;

        public const int Bottom = 1 << 6;

        public const int Pung = 1 << 7;

        public const int Mixed = 1 << 8;

        public const int AllOut = 1 << 9;

        public const int Seven = 1 << 10;

        public const int Pure = 1 << 11;

        public const int Small3 = 1 << 12;

        public const int Dragon = 1 << 13;

        public const int Seven1 = 1 << 14;

        public const int Honor = 1 << 15;

        public const int Big3 = 1 << 16;

        public const int Small4 = 1 << 17;

        public const int Seven2 = 1 << 18;

        public const int Big4 = 1 << 19;

        public const int Seven3 = 1 << 20;

        public const int Thirteen = 1 << 21;

        /// <summary>自摸。</summary>
        public const int WaySelf = 1;

        /// <summary>杠上开花。调用方同时带上自摸。</summary>
        public const int WayBlossom = 2;

        /// <summary>抢杠。</summary>
        public const int WayRob = 4;

        /// <summary>海底。</summary>
        public const int WayBottom = 8;

        /// <summary>
        /// 合计番。互斥在这里收，不在摆番的时候收。
        /// </summary>
        public static int Total(int mask)
        {
            if ((mask & Thirteen) != 0)
            {
                var thirteen = 32;
                if ((mask & Self) != 0)
                {
                    thirteen += 1;
                }

                return thirteen;
            }

            var total = 0;
            if ((mask & Seven3) != 0)
            {
                total += 32;
            }
            else if ((mask & Seven2) != 0)
            {
                total += 16;
            }
            else if ((mask & Seven1) != 0)
            {
                total += 8;
            }
            else if ((mask & Seven) != 0)
            {
                total += 4;
            }

            var pairs = total > 0 && (mask & (Seven | Seven1 | Seven2 | Seven3)) != 0;
            if ((mask & Honor) != 0)
            {
                total += 8;
            }
            else if ((mask & Pure) != 0)
            {
                total += 4;
            }
            else if ((mask & Mixed) != 0)
            {
                total += 2;
            }

            if ((mask & Big3) != 0)
            {
                total += 8;
            }
            else if ((mask & Small3) != 0)
            {
                total += 4;
            }

            if ((mask & Big4) != 0)
            {
                total += 16;
            }
            else if ((mask & Small4) != 0)
            {
                total += 8;
            }

            if (!pairs)
            {
                if ((mask & Ping) != 0)
                {
                    total += 1;
                }

                if ((mask & Pung) != 0)
                {
                    total += 2;
                }

                if ((mask & Dragon) != 0)
                {
                    total += 4;
                }

                if ((mask & AllOut) != 0)
                {
                    total += 2;
                }
            }

            if ((mask & Duan) != 0)
            {
                total += 1;
            }

            if ((mask & Closed) != 0)
            {
                total += 1;
            }

            if ((mask & Self) != 0)
            {
                total += 1;
            }

            if ((mask & Blossom) != 0)
            {
                total += 1;
            }

            if ((mask & Rob) != 0)
            {
                total += 1;
            }

            if ((mask & Bottom) != 0)
            {
                total += 1;
            }

            return total;
        }

        /// <summary>一家要付的分。底分乘总番。</summary>
        public static int Points(int mask)
        {
            return Total(mask) * Base;
        }

        /// <summary>
        /// 给已经胡了的牌算番。meld 从 meldAt 起，共 melds 组。吃的牌是顺子最小的一张。
        /// way 用 WaySelf、WayBlossom、WayRob、WayBottom。
        /// </summary>
        public static int Evaluate(byte[] hand, int count, byte[] meldKind, byte[] meldTile, int meldAt, int melds,
            int way)
        {
            var closed = new int[MjTile.KindCount];
            if (hand == null || count < 0 || count > hand.Length)
            {
                return 0;
            }

            for (var i = 0; i < count; i++)
            {
                if (hand[i] >= MjTile.KindCount)
                {
                    return 0;
                }

                closed[hand[i]]++;
            }

            if (MjWin.IsThirteen(hand, count, melds))
            {
                var thirteen = Thirteen;
                if ((way & WaySelf) != 0)
                {
                    thirteen |= Self;
                }

                return thirteen;
            }

            var seven = MjWin.IsSevenPairs(hand, count, melds);
            if (seven > 0)
            {
                var mask = SevenMask(seven) | Closed;
                AddWays(ref mask, way);
                AddSuit(ref mask, closed, meldKind, meldTile, meldAt, melds);
                return mask;
            }

            var probe = new int[MjTile.KindCount];
            for (var i = 0; i < probe.Length; i++)
            {
                probe[i] = closed[i];
            }

            if (!MjWin.IsStandard(probe, count, melds))
            {
                return 0;
            }

            var standard = Ping;
            if (AllPungs(closed, meldKind, meldAt, melds))
            {
                standard |= Pung;
            }

            if (IsDragon(closed, count, meldKind, meldTile, meldAt, melds))
            {
                standard |= Dragon;
            }

            if (IsAllOut(hand, count, meldKind, meldAt, melds, way))
            {
                standard |= AllOut;
            }

            if (IsClosed(meldKind, meldAt, melds))
            {
                standard |= Closed;
            }

            AddWays(ref standard, way);
            AddSuit(ref standard, closed, meldKind, meldTile, meldAt, melds);
            AddHonors(ref standard, closed, meldKind, meldTile, meldAt, melds);
            return standard;
        }

        private static int SevenMask(int kind)
        {
            if (kind == 4)
            {
                return Seven3;
            }

            if (kind == 3)
            {
                return Seven2;
            }

            if (kind == 2)
            {
                return Seven1;
            }

            return Seven;
        }

        private static void AddWays(ref int mask, int way)
        {
            if ((way & WaySelf) != 0)
            {
                mask |= Self;
            }

            if ((way & WayBlossom) != 0)
            {
                mask |= Blossom;
            }

            if ((way & WayRob) != 0)
            {
                mask |= Rob;
            }

            if ((way & WayBottom) != 0)
            {
                mask |= Bottom;
            }
        }

        private static void AddSuit(ref int mask, int[] closed, byte[] meldKind, byte[] meldTile, int meldAt, int melds)
        {
            var full = new int[MjTile.KindCount];
            for (var i = 0; i < full.Length; i++)
            {
                full[i] = closed[i];
            }

            AddMelds(full, meldKind, meldTile, meldAt, melds);
            var suits = 0;
            var honors = 0;
            var terminal = false;
            for (var tile = 0; tile < full.Length; tile++)
            {
                if (full[tile] == 0)
                {
                    continue;
                }

                if (!MjTile.IsSuit((byte)tile))
                {
                    honors += full[tile];
                    terminal = true;
                    continue;
                }

                var suitBit = 1 << MjTile.Suit((byte)tile);
                suits |= suitBit;
                var rank = MjTile.Rank((byte)tile);
                if (rank == 0 || rank == 8)
                {
                    terminal = true;
                }
            }

            var suitCount = 0;
            for (var bit = suits; bit != 0; bit >>= 1)
            {
                suitCount += bit & 1;
            }

            if (honors > 0 && suitCount == 0)
            {
                mask |= Honor;
            }
            else if (honors == 0 && suitCount == 1)
            {
                mask |= Pure;
            }
            else if (honors > 0 && suitCount == 1)
            {
                mask |= Mixed;
            }

            if (!terminal && honors == 0)
            {
                mask |= Duan;
            }
        }

        private static void AddHonors(ref int mask, int[] closed, byte[] meldKind, byte[] meldTile, int meldAt,
            int melds)
        {
            var dragons = 0;
            var dragonPair = 0;
            for (var tile = MjTile.Red; tile <= MjTile.White; tile++)
            {
                var set = SetOf((byte)tile, closed, meldKind, meldTile, meldAt, melds);
                if (set >= 3)
                {
                    dragons++;
                }
                else if (set == 2)
                {
                    dragonPair++;
                }
            }

            if (dragons == 3)
            {
                mask |= Big3;
            }
            else if (dragons == 2 && dragonPair == 1)
            {
                mask |= Small3;
            }

            var winds = 0;
            var windPair = 0;
            for (var tile = MjTile.East; tile <= MjTile.North; tile++)
            {
                var set = SetOf((byte)tile, closed, meldKind, meldTile, meldAt, melds);
                if (set >= 3)
                {
                    winds++;
                }
                else if (set == 2)
                {
                    windPair++;
                }
            }

            if (winds == 4)
            {
                mask |= Big4;
            }
            else if (winds == 3 && windPair == 1)
            {
                mask |= Small4;
            }
        }

        private static int SetOf(byte tile, int[] closed, byte[] meldKind, byte[] meldTile, int meldAt, int melds)
        {
            if (meldKind != null && meldTile != null)
            {
                var n = melds;
                if (meldAt < 0)
                {
                    return closed[tile];
                }

                for (var i = 0; i < n; i++)
                {
                    var kind = meldKind[meldAt + i];
                    if (meldTile[meldAt + i] != tile)
                    {
                        continue;
                    }

                    if (kind == MjClaim.MeldPong)
                    {
                        return 3;
                    }

                    if (kind == MjClaim.MeldMingKong || kind == MjClaim.MeldAnKong || kind == MjClaim.MeldBuKong)
                    {
                        return 4;
                    }
                }
            }

            return closed[tile];
        }

        private static bool AllPungs(int[] closed, byte[] meldKind, int meldAt, int melds)
        {
            if (meldKind != null)
            {
                for (var i = 0; i < melds; i++)
                {
                    if (meldKind[meldAt + i] == MjClaim.MeldChow)
                    {
                        return false;
                    }
                }
            }

            var pairs = 0;
            for (var i = 0; i < closed.Length; i++)
            {
                if (closed[i] == 0)
                {
                    continue;
                }

                if (closed[i] == 2)
                {
                    pairs++;
                }
                else if (closed[i] != 3)
                {
                    return false;
                }
            }

            return pairs == 1;
        }

        private static bool IsAllOut(byte[] hand, int count, byte[] meldKind, int meldAt, int melds, int way)
        {
            if ((way & WaySelf) != 0 || melds != 4 || count != 2 || hand[0] != hand[1])
            {
                return false;
            }

            if (meldKind == null)
            {
                return false;
            }

            for (var i = 0; i < melds; i++)
            {
                if (meldKind[meldAt + i] == MjClaim.MeldAnKong)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsClosed(byte[] meldKind, int meldAt, int melds)
        {
            if (melds == 0 || meldKind == null)
            {
                return true;
            }

            for (var i = 0; i < melds; i++)
            {
                var kind = meldKind[meldAt + i];
                if (kind != MjClaim.MeldAnKong)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsDragon(int[] closed, int count, byte[] meldKind, byte[] meldTile, int meldAt, int melds)
        {
            for (var suit = 0; suit < 3; suit++)
            {
                var work = new int[MjTile.KindCount];
                for (var i = 0; i < work.Length; i++)
                {
                    work[i] = closed[i];
                }

                var extra = 0;
                var ok = true;
                for (var segment = 0; segment < 9; segment += 3)
                {
                    var low = (byte)(suit * 9 + segment);
                    if (HasChow(meldKind, meldTile, meldAt, melds, low))
                    {
                        continue;
                    }

                    for (var step = 0; step < 3; step++)
                    {
                        if (work[low + step] < 1)
                        {
                            ok = false;
                            break;
                        }

                        work[low + step]--;
                    }

                    extra++;
                    if (!ok)
                    {
                        break;
                    }
                }

                if (!ok)
                {
                    continue;
                }

                if (MjWin.IsStandard(work, count - extra * 3, melds + extra))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasChow(byte[] meldKind, byte[] meldTile, int meldAt, int melds, byte low)
        {
            if (meldKind == null || meldTile == null)
            {
                return false;
            }

            for (var i = 0; i < melds; i++)
            {
                if (meldKind[meldAt + i] == MjClaim.MeldChow && meldTile[meldAt + i] == low)
                {
                    return true;
                }
            }

            return false;
        }

        private static void AddMelds(int[] counts, byte[] meldKind, byte[] meldTile, int meldAt, int melds)
        {
            if (meldKind == null || meldTile == null || melds < 1)
            {
                return;
            }

            for (var i = 0; i < melds; i++)
            {
                var kind = meldKind[meldAt + i];
                var tile = meldTile[meldAt + i];
                if (kind == MjClaim.MeldChow)
                {
                    counts[tile]++;
                    counts[tile + 1]++;
                    counts[tile + 2]++;
                }
                else if (kind == MjClaim.MeldPong)
                {
                    counts[tile] += 3;
                }
                else
                {
                    counts[tile] += 4;
                }
            }
        }
    }
}
