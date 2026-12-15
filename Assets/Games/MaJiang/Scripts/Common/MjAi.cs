//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 电脑。能胡就胡，听牌不拆，暗杠不破坏听牌才杠。只看自己的牌
//---

using System;
using MyGame;

namespace MaJiang.Common
{

    /// <summary>
    /// 替一个座位拿主意。不读别的座位的手牌。
    /// 出牌先扔孤张字牌，再扔边张，再扔多余张。
    /// </summary>
    public static class MjAi
    {

        /// <summary>出牌和听牌判断复用。只在主线程上用。</summary>
        private static readonly byte[] Hand = new byte[MjTile.DealerCount];

        private static readonly byte[] Kinds = new byte[4];

        private static readonly byte[] MeldTiles = new byte[4];

        private static readonly int[] Counts = new int[MjTile.KindCount];

        private static readonly byte[] Built = new byte[MjTile.DealerCount];

        /// <summary>
        /// 该它动时给出动作。吃的 tile 是顺子最小的一张，弃牌和杠是那张牌。
        /// 现在不该它动就是 false。
        /// </summary>
        public static bool Choose(MjTable table, int seat, out byte act, out byte tile)
        {
            act = MjTable.ActPass;
            tile = 0;
            if (table == null || !table.Needs(seat))
            {
                return false;
            }

            var count = CopyHand(table, seat, Hand);
            var melds = CopyMelds(table, seat, Kinds, MeldTiles);
            if (table.Phase == MjTable.PhasePlay)
            {
                if (table.CanSelfHu(seat))
                {
                    act = MjClaim.ActHu;
                    return true;
                }

                return ChoosePlay(Hand, count, Kinds, MeldTiles, melds, out act, out tile);
            }

            if (table.Phase == MjTable.PhaseCall || table.Phase == MjTable.PhaseRob)
            {
                return ChooseCall(table, seat, Hand, count, Kinds, MeldTiles, melds, out act, out tile);
            }

            return false;
        }

        /// <summary>四家都按电脑打到结束。某步不合法就停。</summary>
        public static bool PlayOut(MjTable table)
        {
            var guard = 0;
            while (table != null && table.Phase != MjTable.PhaseOver && guard < 1200)
            {
                guard++;
                var seat = table.Phase == MjTable.PhasePlay ? table.Turn : NextNeed(table);
                if (seat < 0)
                {
                    return false;
                }

                byte act;
                byte tile;
                if (!Choose(table, seat, out act, out tile) || !table.Apply(seat, act, tile))
                {
                    return false;
                }
            }

            return table != null && table.Phase == MjTable.PhaseOver;
        }

        /// <summary>能胡、听牌不拆、孤张字牌、打完且分数相抵。过了返回 null。</summary>
        public static string Verify()
        {
            var ready = new byte[] { 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25, 32 };
            if (ChooseDiscard(ready, 14, null, null, 0) != 32)
            {
                return "听牌把要等的牌拆了";
            }

            var loose = new byte[] { 0, 1, 2, 3, 4, 5, 9, 10, 11, 18, 19, 25, 27, 32 };
            if (ChooseDiscard(loose, 14, null, null, 0) != 32)
            {
                return "没有先打孤张字牌";
            }

            var keep = new byte[] { 0, 0, 0, 0, 1, 1, 2, 2, 3, 3, 9, 9, 18, 32 };
            byte act;
            byte tile;
            if (!ChoosePlay(keep, 14, null, null, 0, out act, out tile) || act != MjTable.ActDiscard || tile != 32)
            {
                return "暗杠把听牌杠没了";
            }

            string reason;
            if ((reason = Expect(ReadyWall(0), 2, MjClaim.ActHu, 0)) != null)
            {
                return reason;
            }

            if ((reason = Expect(ChowWall(), 1, MjTable.ActPass, 0)) != null)
            {
                return reason;
            }

            var sum = new int[MjTile.SeatCount];
            for (var seed = 1; seed <= 20; seed++)
            {
                var table = new MjTable();
                if (!table.Begin(new RandomIndexRng(new Random(seed))) || !PlayOut(table))
                {
                    return "第 " + seed + " 局没打完";
                }

                var total = 0;
                for (var seat = 0; seat < MjTile.SeatCount; seat++)
                {
                    total += table.Score(seat);
                    sum[seat] += table.Score(seat);
                }

                if (total != 0 || (!table.DrawGame && table.Winner < 0))
                {
                    return "第 " + seed + " 局分数没对上";
                }
            }

            return null;
        }

        private static bool ChoosePlay(byte[] hand, int count, byte[] kinds, byte[] meldTiles, int melds,
            out byte act, out byte tile)
        {
            act = MjTable.ActDiscard;
            tile = 0;
            if (count < 1)
            {
                return false;
            }

            Fill(hand, count, Counts);
            var listening = KeepsTenpai(Counts, kinds, meldTiles, melds);
            byte kong;
            if (FindAnKong(Counts, kinds, meldTiles, melds, listening, out kong))
            {
                act = MjTable.ActAnKong;
                tile = kong;
                return true;
            }

            if (FindBuKong(Counts, kinds, meldTiles, melds, listening, out kong))
            {
                act = MjTable.ActBuKong;
                tile = kong;
                return true;
            }

            tile = ChooseDiscard(hand, count, kinds, meldTiles, melds);
            return true;
        }

        private static bool ChooseCall(MjTable table, int seat, byte[] hand, int count, byte[] kinds,
            byte[] meldTiles, int melds, out byte act, out byte tile)
        {
            act = MjTable.ActPass;
            tile = 0;
            var pending = table.Pending;
            if (!table.HuBlocked(seat, pending) && WinsWith(hand, count, pending, melds))
            {
                act = MjClaim.ActHu;
                return true;
            }

            if (table.Phase == MjTable.PhaseRob)
            {
                return true;
            }

            Fill(hand, count, Counts);
            var tenpai = IsTenpai(Counts, kinds, meldTiles, melds);
            if (!tenpai && MjClaim.CanMingKong(table.Turn, seat, pending, hand, count))
            {
                act = MjClaim.ActMingKong;
                tile = pending;
                return true;
            }

            if (!tenpai && !table.PongBlocked(seat, pending) &&
                MjClaim.CanPong(table.Turn, seat, pending, hand, count))
            {
                act = MjClaim.ActPong;
                return true;
            }

            if (!tenpai && TryChow(table.Turn, seat, pending, Counts, kinds, meldTiles, melds, out tile))
            {
                act = MjClaim.ActChow;
                return true;
            }

            return true;
        }

        private static byte ChooseDiscard(byte[] hand, int count, byte[] kinds, byte[] meldTiles, int melds)
        {
            Fill(hand, count, Counts);
            var readyTile = -1;
            var readyScore = -1;
            var anyTile = -1;
            var anyScore = -1;
            for (var tile = 0; tile < Counts.Length; tile++)
            {
                if (Counts[tile] < 1)
                {
                    continue;
                }

                var score = ThrowScore(Counts, (byte)tile);
                if (score > anyScore || (score == anyScore && tile > anyTile))
                {
                    anyScore = score;
                    anyTile = tile;
                }

                Counts[tile]--;
                var ready = IsTenpai(Counts, kinds, meldTiles, melds);
                Counts[tile]++;
                if (!ready)
                {
                    continue;
                }

                if (score > readyScore || (score == readyScore && tile > readyTile))
                {
                    readyScore = score;
                    readyTile = tile;
                }
            }

            if (readyTile >= 0)
            {
                return (byte)readyTile;
            }

            return anyTile < 0 ? hand[count - 1] : (byte)anyTile;
        }

        private static bool FindAnKong(int[] counts, byte[] kinds, byte[] meldTiles, int melds, bool listening,
            out byte tile)
        {
            for (var i = 0; i < counts.Length; i++)
            {
                if (counts[i] < 4)
                {
                    continue;
                }

                counts[i] -= 4;
                var after = IsTenpai(counts, kinds, meldTiles, melds + 1);
                counts[i] += 4;
                if (listening && !after)
                {
                    continue;
                }

                tile = (byte)i;
                return true;
            }

            tile = 0;
            return false;
        }

        private static bool FindBuKong(int[] counts, byte[] kinds, byte[] meldTiles, int melds, bool listening,
            out byte tile)
        {
            tile = 0;
            if (kinds == null)
            {
                return false;
            }

            for (var i = 0; i < melds; i++)
            {
                if (kinds[i] != MjClaim.MeldPong || counts[meldTiles[i]] < 1)
                {
                    continue;
                }

                var candidate = meldTiles[i];
                counts[candidate]--;
                var after = IsTenpai(counts, kinds, meldTiles, melds);
                counts[candidate]++;
                if (listening && !after)
                {
                    continue;
                }

                tile = candidate;
                return true;
            }

            return false;
        }

        private static bool TryChow(int from, int seat, byte pending, int[] counts, byte[] kinds, byte[] meldTiles,
            int melds, out byte low)
        {
            low = 0;
            if (!MjClaim.IsNext(from, seat) || !MjTile.IsSuit(pending))
            {
                return false;
            }

            var rank = MjTile.Rank(pending);
            var best = -1;
            var bestScore = -1;
            var bestReady = false;
            for (var start = rank - 2; start <= rank; start++)
            {
                if (start < 0 || start > 6)
                {
                    continue;
                }

                var a = (byte)(pending - rank + start);
                var b = (byte)(a + 1);
                var c = (byte)(a + 2);
                if (a != pending && counts[a] < 1)
                {
                    continue;
                }

                if (b != pending && counts[b] < 1)
                {
                    continue;
                }

                if (c != pending && counts[c] < 1)
                {
                    continue;
                }

                if (a != pending)
                {
                    counts[a]--;
                }

                if (b != pending)
                {
                    counts[b]--;
                }

                if (c != pending)
                {
                    counts[c]--;
                }

                var ready = IsTenpai(counts, kinds, meldTiles, melds + 1);
                var score = 0;
                if (a != pending)
                {
                    score += ThrowScore(counts, a) + 1;
                    counts[a]++;
                }

                if (b != pending)
                {
                    score += ThrowScore(counts, b) + 1;
                    counts[b]++;
                }

                if (c != pending)
                {
                    score += ThrowScore(counts, c) + 1;
                    counts[c]++;
                }

                if (best >= 0 && ready == bestReady && score <= bestScore)
                {
                    continue;
                }

                if (best >= 0 && !ready && bestReady)
                {
                    continue;
                }

                best = a;
                bestScore = score;
                bestReady = ready;
            }

            if (best < 0)
            {
                return false;
            }

            low = (byte)best;
            return true;
        }

        private static int ThrowScore(int[] counts, byte tile)
        {
            var n = counts[tile];
            if (!MjTile.IsSuit(tile))
            {
                if (n <= 1)
                {
                    return 300;
                }

                if (n >= 3)
                {
                    return 140;
                }

                return 30;
            }

            if (n <= 1 && (MjTile.Rank(tile) == 0 || MjTile.Rank(tile) == 8))
            {
                return 200;
            }

            if (n <= 1 && !Neighbor(counts, tile))
            {
                return 160;
            }

            if (n >= 3)
            {
                return 140;
            }

            return 20;
        }

        private static bool Neighbor(int[] counts, byte tile)
        {
            var rank = MjTile.Rank(tile);
            if (rank > 0 && counts[tile - 1] > 0)
            {
                return true;
            }

            return rank < 8 && counts[tile + 1] > 0;
        }

        private static bool KeepsTenpai(int[] counts, byte[] kinds, byte[] meldTiles, int melds)
        {
            for (var tile = 0; tile < counts.Length; tile++)
            {
                if (counts[tile] < 1)
                {
                    continue;
                }

                counts[tile]--;
                var ready = IsTenpai(counts, kinds, meldTiles, melds);
                counts[tile]++;
                if (ready)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsTenpai(int[] counts, byte[] kinds, byte[] meldTiles, int melds)
        {
            for (var tile = 0; tile < counts.Length; tile++)
            {
                if (counts[tile] + MeldCopies(kinds, meldTiles, melds, (byte)tile) >= MjTile.Copies)
                {
                    continue;
                }

                counts[tile]++;
                var win = Wins(counts, melds);
                counts[tile]--;
                if (win)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool WinsWith(byte[] hand, int count, byte tile, int melds)
        {
            if (count >= hand.Length)
            {
                return false;
            }

            hand[count] = tile;
            var win = MjWin.IsWin(hand, count + 1, melds);
            return win;
        }

        private static bool Wins(int[] counts, int melds)
        {
            var n = 0;
            for (var tile = 0; tile < counts.Length; tile++)
            {
                for (var i = 0; i < counts[tile]; i++)
                {
                    if (n >= Built.Length)
                    {
                        return false;
                    }

                    Built[n] = (byte)tile;
                    n++;
                }
            }

            return MjWin.IsWin(Built, n, melds);
        }

        private static int MeldCopies(byte[] kinds, byte[] meldTiles, int melds, byte tile)
        {
            if (kinds == null || meldTiles == null)
            {
                return 0;
            }

            var n = 0;
            for (var i = 0; i < melds; i++)
            {
                if (kinds[i] == MjClaim.MeldChow)
                {
                    if (tile >= meldTiles[i] && tile <= meldTiles[i] + 2)
                    {
                        n++;
                    }
                }
                else if (meldTiles[i] == tile)
                {
                    n += kinds[i] == MjClaim.MeldPong ? 3 : 4;
                }
            }

            return n;
        }

        private static int CopyHand(MjTable table, int seat, byte[] dest)
        {
            var n = table.HandCount(seat);
            for (var i = 0; i < n; i++)
            {
                dest[i] = table.HandAt(seat, i);
            }

            return n;
        }

        private static int CopyMelds(MjTable table, int seat, byte[] kinds, byte[] tiles)
        {
            var n = table.MeldCount(seat);
            for (var i = 0; i < n; i++)
            {
                kinds[i] = table.MeldKindAt(seat, i);
                tiles[i] = table.MeldTileAt(seat, i);
            }

            return n;
        }

        private static void Fill(byte[] hand, int count, int[] counts)
        {
            for (var i = 0; i < counts.Length; i++)
            {
                counts[i] = 0;
            }

            for (var i = 0; i < count; i++)
            {
                counts[hand[i]]++;
            }
        }

        private static int NextNeed(MjTable table)
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (table.Needs(seat))
                {
                    return seat;
                }
            }

            return -1;
        }

        private static string Expect(byte[] wall, int seat, byte act, byte tile)
        {
            var table = new MjTable();
            if (!table.BeginLaid(wall) || !table.Apply(0, MjTable.ActDiscard, wall[0]))
            {
                return "电脑对局没摆上";
            }

            byte gotAct;
            byte gotTile;
            if (!Choose(table, seat, out gotAct, out gotTile) || gotAct != act || (act != MjTable.ActPass &&
                    act != MjClaim.ActHu && gotTile != tile))
            {
                return act == MjClaim.ActHu ? "能胡的时候没胡" : "听牌还去吃";
            }

            return null;
        }

        private static readonly int[] Seat0 = { 0, 1, 2, 3, 16, 17, 18, 19, 32, 33, 34, 35, 48, 52 };

        private static readonly int[] Seat1 = { 4, 5, 6, 7, 20, 21, 22, 23, 36, 37, 38, 39, 49 };

        private static readonly int[] Seat2 = { 8, 9, 10, 11, 24, 25, 26, 27, 40, 41, 42, 43, 50 };

        private static byte[] ReadyWall(byte discard)
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            var dealer = new byte[] { discard, 28, 28, 28, 29, 29, 29, 30, 30, 30, 31, 31, 31, 32 };
            var wait = new byte[] { 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            PutSeat(wall, Seat0, dealer, left);
            PutSeat(wall, Seat2, wait, left);
            FillRest(wall, left);
            return wall;
        }

        private static byte[] ChowWall()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            var dealer = new byte[] { 5, 28, 28, 28, 29, 29, 29, 30, 30, 30, 31, 31, 31, 32 };
            var next = new byte[] { 0, 1, 6, 7, 8, 9, 10, 11, 18, 19, 20, 25, 25 };
            PutSeat(wall, Seat0, dealer, left);
            PutSeat(wall, Seat1, next, left);
            FillRest(wall, left);
            return wall;
        }

        private static byte[] Blank(int[] left)
        {
            var wall = new byte[MjTile.WallCount];
            for (var i = 0; i < wall.Length; i++)
            {
                wall[i] = 255;
            }

            for (var kind = 0; kind < left.Length; kind++)
            {
                left[kind] = MjTile.Copies;
            }

            return wall;
        }

        private static void PutSeat(byte[] wall, int[] slots, byte[] tiles, int[] left)
        {
            for (var i = 0; i < tiles.Length; i++)
            {
                Put(wall, slots[i], tiles[i], left);
            }
        }

        private static void Put(byte[] wall, int index, byte tile, int[] left)
        {
            wall[index] = tile;
            left[tile]--;
        }

        private static void FillRest(byte[] wall, int[] left)
        {
            var kind = 0;
            for (var i = 0; i < wall.Length; i++)
            {
                if (wall[i] != 255)
                {
                    continue;
                }

                while (kind < left.Length && left[kind] <= 0)
                {
                    kind++;
                }

                wall[i] = (byte)kind;
                left[kind]--;
            }
        }
    }
}
