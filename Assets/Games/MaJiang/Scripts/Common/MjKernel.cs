//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 内核断言。胡牌、互斥番、吃上家、抢杠、杠上开花、点炮和自摸
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 把牌型、番和一桌行牌对一遍。过了返回 null。
    /// </summary>
    public static class MjKernel
    {

        private const byte Empty = 255;

        private static readonly int[] Seat0 = { 0, 1, 2, 3, 16, 17, 18, 19, 32, 33, 34, 35, 48, 52 };

        private static readonly int[] Seat1 = { 4, 5, 6, 7, 20, 21, 22, 23, 36, 37, 38, 39, 49 };

        private static readonly int[] Seat2 = { 8, 9, 10, 11, 24, 25, 26, 27, 40, 41, 42, 43, 50 };

        /// <summary>核对内核。</summary>
        public static string Verify()
        {
            string reason;
            if ((reason = Shapes()) != null || (reason = Exclusion()) != null || (reason = PassBits()) != null ||
                (reason = ChowOnlyNext()) != null || (reason = MingPay()) != null || (reason = SelfDraw()) != null ||
                (reason = Blossom()) != null || (reason = RonAndDraw()) != null || (reason = Rob()) != null ||
                (reason = ClaimNoSelfHu()) != null)
            {
                return reason;
            }

            return null;
        }

        private static string Shapes()
        {
            var standard = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 25, 25 };
            if (!MjWin.IsWin(standard, 14, 0) || !MjWin.IsStandard(standard, 14, 0))
            {
                return "标准胡没认出来";
            }

            var seven = new byte[] { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 8, 8, 9, 9 };
            if (MjWin.IsSevenPairs(seven, 14, 0) != 1 || !MjWin.IsWin(seven, 14, 0))
            {
                return "七对没认出来";
            }

            var luxury = new byte[] { 0, 0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 9, 9 };
            if (MjWin.IsSevenPairs(luxury, 14, 0) != 2)
            {
                return "豪华七对没认出来";
            }

            var two = new byte[] { 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 3, 3, 4, 4 };
            var three = new byte[] { 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3 };
            if (MjWin.IsSevenPairs(two, 14, 0) != 3 || MjWin.IsSevenPairs(three, 14, 0) != 4)
            {
                return "双豪华或三豪华不对";
            }

            var orphans = new byte[] { 0, 8, 9, 17, 18, 26, 27, 28, 29, 30, 31, 32, 33, 0 };
            if (!MjWin.IsThirteen(orphans, 14, 0) || !MjWin.IsWin(orphans, 14, 0))
            {
                return "十三幺没认出来";
            }

            var broken = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 25, 26 };
            if (MjWin.IsWin(broken, 14, 0) || MjWin.IsWin(standard, 13, 0) || MjWin.IsThirteen(orphans, 14, 1))
            {
                return "不是胡牌的也过了";
            }

            var ping = new byte[] { 0, 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            var mask = MjFan.Evaluate(ping, 14, null, null, 0, 0, MjFan.WaySelf);
            if ((mask & MjFan.Ping) == 0 || (mask & MjFan.Closed) == 0 || (mask & MjFan.Self) == 0 ||
                MjFan.Total(mask) != 3)
            {
                return "平胡自摸番不对";
            }

            mask = MjFan.Evaluate(seven, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Ping) != 0 || (mask & MjFan.Seven) == 0 || MjFan.Total(mask) != 5)
            {
                return "七对把平胡也算进去了";
            }

            mask = MjFan.Evaluate(luxury, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Seven1) == 0 || (mask & MjFan.Seven) != 0 || (mask & MjFan.Pung) != 0 ||
                MjFan.Total(mask) != 9)
            {
                return "豪华七对和七对、碰碰胡叠在一起了";
            }

            mask = MjFan.Evaluate(orphans, 14, null, null, 0, 0, MjFan.WaySelf);
            if (mask != (MjFan.Thirteen | MjFan.Self) || MjFan.Total(mask) != 33)
            {
                return "十三幺不是只加自摸";
            }

            return null;
        }

        private static string Exclusion()
        {
            if (MjFan.Total(MjFan.Pure | MjFan.Mixed | MjFan.Honor) != 8)
            {
                return "花色番没有只留字一色";
            }

            if (MjFan.Total(MjFan.Seven | MjFan.Seven1 | MjFan.Ping | MjFan.Pung) != 8)
            {
                return "七对一档没有只留豪华";
            }

            if (MjFan.Total(MjFan.Big3 | MjFan.Small3) != 8 || MjFan.Total(MjFan.Big4 | MjFan.Small4) != 16)
            {
                return "大小三元或大小四喜叠在一起了";
            }

            if (MjFan.Total(MjFan.Thirteen | MjFan.Self | MjFan.Closed | MjFan.Ping | MjFan.Blossom) != 33)
            {
                return "十三幺把别的番也加了";
            }

            var pure = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 1, 2, 3, 4, 4 };
            var mask = MjFan.Evaluate(pure, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Pure) == 0 || (mask & MjFan.Mixed) != 0 || (mask & MjFan.Dragon) == 0 ||
                MjFan.Total(mask) != 10)
            {
                return "清一色一条龙番不对";
            }

            var mixed = new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 27, 27, 27, 31, 31 };
            mask = MjFan.Evaluate(mixed, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Mixed) == 0 || (mask & MjFan.Pure) != 0 || (mask & MjFan.Honor) != 0 ||
                (mask & MjFan.Dragon) == 0 || MjFan.Total(mask) != 8)
            {
                return "混一色和清一色没分开";
            }

            var big3 = new byte[] { 31, 31, 31, 32, 32, 32, 33, 33, 33, 0, 0, 0, 9, 9 };
            mask = MjFan.Evaluate(big3, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Big3) == 0 || (mask & MjFan.Small3) != 0)
            {
                return "大三元把小三元也算了";
            }

            var small3 = new byte[] { 0, 0, 0, 9, 9, 9, 31, 31, 31, 32, 32, 32, 33, 33 };
            mask = MjFan.Evaluate(small3, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Small3) == 0 || (mask & MjFan.Big3) != 0 || (mask & MjFan.Mixed) != 0)
            {
                return "小三元不对";
            }

            var big4 = new byte[] { 27, 27, 27, 28, 28, 28, 29, 29, 29, 30, 30, 30, 31, 31 };
            mask = MjFan.Evaluate(big4, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Big4) == 0 || (mask & MjFan.Small4) != 0 || (mask & MjFan.Honor) == 0 ||
                MjFan.Total(mask) != 28)
            {
                return "大四喜番不对";
            }

            var small4 = new byte[] { 27, 27, 27, 28, 28, 28, 29, 29, 29, 30, 30, 31, 31, 31 };
            mask = MjFan.Evaluate(small4, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Small4) == 0 || (mask & MjFan.Big4) != 0 || MjFan.Total(mask) != 20)
            {
                return "小四喜番不对";
            }

            var duan = new byte[] { 1, 2, 3, 4, 5, 6, 2, 3, 4, 10, 11, 12, 23, 23 };
            mask = MjFan.Evaluate(duan, 14, null, null, 0, 0, 0);
            if ((mask & MjFan.Duan) == 0 || MjFan.Total(mask) != 3)
            {
                return "断幺番不对";
            }

            var pair = new byte[] { 31, 31 };
            var kinds = new byte[] { MjClaim.MeldPong, MjClaim.MeldPong, MjClaim.MeldPong, MjClaim.MeldPong };
            var tiles = new byte[] { 27, 28, 29, 30 };
            mask = MjFan.Evaluate(pair, 2, kinds, tiles, 0, 4, 0);
            if ((mask & MjFan.AllOut) == 0 || (mask & MjFan.Closed) != 0 || MjFan.Total(mask) != 29)
            {
                return "全求人番不对";
            }

            kinds[0] = MjClaim.MeldAnKong;
            mask = MjFan.Evaluate(pair, 2, kinds, tiles, 0, 4, 0);
            if ((mask & MjFan.AllOut) != 0)
            {
                return "暗杠也算了全求人";
            }

            return null;
        }

        private static string PassBits()
        {
            var pass = new MjPass();
            pass.PassHu(0);
            pass.PassPong(1);
            if (!pass.BlocksHu(0) || pass.BlocksHu(1) || pass.BlocksPong(0) || !pass.BlocksPong(1))
            {
                return "过胡过碰拦错了牌";
            }

            pass.Drawn();
            if (pass.BlocksHu(0) || pass.BlocksPong(1))
            {
                return "摸牌之后过手没解开";
            }

            return null;
        }

        private static string ChowOnlyNext()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            Put(wall, 0, 2, left);
            Put(wall, Seat1[0], 0, left);
            Put(wall, Seat1[1], 1, left);
            Put(wall, Seat2[0], 0, left);
            Put(wall, Seat2[1], 1, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall))
            {
                return "吃的牌墙没摆上";
            }

            if (!table.Apply(0, MjTable.ActDiscard, 2))
            {
                return "庄家没打出三万";
            }

            if (table.Apply(2, MjClaim.ActChow, 0))
            {
                return "下家以外也能吃";
            }

            if (!table.Apply(2, MjTable.ActPass, 0) || !table.Apply(3, MjTable.ActPass, 0) ||
                !table.Apply(1, MjClaim.ActChow, 0))
            {
                return "下家没吃成";
            }

            if (table.MeldCount(1) != 1 || table.MeldKindAt(1, 0) != MjClaim.MeldChow || table.MeldTileAt(1, 0) != 0)
            {
                return "吃下去的顺子不对";
            }

            return null;
        }

        private static string MingPay()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            Put(wall, 0, 0, left);
            Put(wall, Seat1[0], 0, left);
            Put(wall, Seat1[1], 0, left);
            Put(wall, Seat1[2], 0, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall) || !table.Apply(0, MjTable.ActDiscard, 0))
            {
                return "明杠那张牌没打出";
            }

            if (!table.Apply(1, MjClaim.ActMingKong, 0) || !table.Apply(2, MjTable.ActPass, 0) ||
                !table.Apply(3, MjTable.ActPass, 0))
            {
                return "明杠没成立";
            }

            if (table.Score(0) != -2 || table.Score(1) != 2 || table.Score(2) != 0 || table.Score(3) != 0)
            {
                return "明杠不是放杠者付 2";
            }

            return null;
        }

        private static string SelfDraw()
        {
            var tiles = new byte[] { 0, 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            var table = OpenSeat(Seat0, tiles);
            if (table == null)
            {
                return "自摸的牌没摆上";
            }

            if (!table.Apply(0, MjClaim.ActHu, 0) || table.LastTotal != 3 || table.Dealer != 0)
            {
                return "自摸番或庄家不对";
            }

            if (table.Score(0) != 9 || table.Score(1) != -3 || table.Score(2) != -3 || table.Score(3) != -3)
            {
                return "自摸不是另三家各付";
            }

            return null;
        }

        private static string Blossom()
        {
            var tiles = new byte[] { 0, 1, 2, 3, 4, 5, 9, 10, 11, 25, 27, 27, 27, 27 };
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            PutSeat(wall, Seat0, tiles, left);
            Put(wall, 135, 25, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall))
            {
                return "杠上开花的牌没摆上";
            }

            if (!table.Apply(0, MjTable.ActAnKong, 27) || !table.Apply(0, MjClaim.ActHu, 0))
            {
                return "杠上开花没胡成";
            }

            if ((table.LastFan & MjFan.Blossom) == 0 || (table.LastFan & MjFan.Self) == 0 || table.LastTotal != 4)
            {
                return "杠上开花的番不对";
            }

            if (table.Score(0) != 18 || table.Score(1) != -6)
            {
                return "暗杠和杠上开花的钱没加在一起";
            }

            return null;
        }

        private static string RonAndDraw()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            var dealer = new byte[] { 0, 28, 28, 28, 29, 29, 29, 30, 30, 30, 31, 31, 31, 32 };
            var wait = new byte[] { 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            PutSeat(wall, Seat0, dealer, left);
            PutSeat(wall, Seat2, wait, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall) || !table.Apply(0, MjTable.ActDiscard, 0))
            {
                return "点炮那张牌没打出";
            }

            if (!table.Apply(2, MjClaim.ActHu, 0) || !table.Apply(1, MjTable.ActPass, 0) ||
                !table.Apply(3, MjTable.ActPass, 0))
            {
                return "点炮没胡成";
            }

            if (table.LastTotal != 2 || table.Score(2) != 2 || table.Score(0) != -2 || table.Score(1) != 0 ||
                table.Dealer != 2)
            {
                return "点炮不是放炮者付，或庄没给胡牌的人";
            }

            if (!table.NextLaid(Canon()) || !Drain(table))
            {
                return "流局没打完";
            }

            if (!table.DrawGame || table.Winner != -1 || table.Dealer != 2 || table.Score(2) != 2 ||
                table.Score(0) != -2)
            {
                return "流局连庄没保住，或杠分以外的钱变了";
            }

            return null;
        }

        private static string Rob()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            var dealer = new byte[] { 0, 28, 28, 28, 29, 29, 29, 30, 30, 30, 31, 31, 31, 32 };
            var pong = new byte[] { 0, 0, 18, 19, 20, 21, 22, 23, 24, 26, 32, 32, 33 };
            var wait = new byte[] { 1, 2, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            PutSeat(wall, Seat0, dealer, left);
            PutSeat(wall, Seat1, pong, left);
            PutSeat(wall, Seat2, wait, left);
            Put(wall, 53, 33, left);
            Put(wall, 54, 32, left);
            Put(wall, 55, 26, left);
            Put(wall, 56, 0, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return "抢杠牌墙：" + reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall) || !table.Apply(0, MjTable.ActDiscard, 0))
            {
                return "抢杠开局没打出";
            }

            if (!table.Apply(2, MjTable.ActPass, 0) || !table.HuBlocked(2, 0))
            {
                return "弃胡之后没有过手";
            }

            if (!table.Apply(1, MjClaim.ActPong, 0) || !table.Apply(3, MjTable.ActPass, 0))
            {
                return "抢杠前的碰没成立";
            }

            if (!table.HuBlocked(2, 0) || !table.Apply(1, MjTable.ActDiscard, 18))
            {
                return "碰完没打出牌";
            }

            if (!PassOthers(table) || table.HuBlocked(2, 0))
            {
                return "摸进牌之后过手还在";
            }

            if (!table.Apply(2, MjTable.ActDiscard, 33) || !PassOthers(table))
            {
                return "听牌的人没把摸进的牌打掉";
            }

            if (!table.Apply(3, MjTable.ActDiscard, 32) || !PassOthers(table))
            {
                return "对家没打完";
            }

            if (!table.Apply(0, MjTable.ActDiscard, 26) || !PassOthers(table))
            {
                return "庄家第二轮没打完";
            }

            if (!table.Apply(1, MjTable.ActBuKong, 0))
            {
                return "补杠没成立";
            }

            if (!table.Apply(0, MjTable.ActPass, 0) || !table.Apply(2, MjClaim.ActHu, 0) ||
                !table.Apply(3, MjTable.ActPass, 0))
            {
                return "抢杠没胡成";
            }

            if ((table.LastFan & MjFan.Rob) == 0 || (table.LastFan & MjFan.Self) != 0 || table.LastTotal != 3 ||
                table.Dealer != 2)
            {
                return "抢杠的番不对";
            }

            if (table.Score(0) != -1 || table.Score(1) != 0 || table.Score(2) != 2 || table.Score(3) != -1)
            {
                return "补杠和抢杠的钱没对上";
            }

            if (table.MeldKindAt(1, 0) != MjClaim.MeldPong)
            {
                return "抢杠之后杠还留着";
            }

            return null;
        }

        private static string ClaimNoSelfHu()
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            var held = new byte[] { 0, 0, 3, 3, 3, 9, 10, 11, 18, 19, 20, 25, 25 };
            Put(wall, Seat0[0], 0, left);
            PutSeat(wall, Seat1, held, left);
            var reason = Fill(wall, left);
            if (reason != null)
            {
                return "吃碰后自摸的牌墙：" + reason;
            }

            var table = new MjTable();
            if (!table.BeginLaid(wall) || !table.Apply(0, MjTable.ActDiscard, 0))
            {
                return "吃碰后自摸那张牌没打出";
            }

            if (!table.Apply(1, MjClaim.ActPong, 0) || !table.Apply(2, MjTable.ActPass, 0) ||
                !table.Apply(3, MjTable.ActPass, 0))
            {
                return "能胡的牌没有先碰上";
            }

            if (table.CanSelfHu(1) || table.Apply(1, MjClaim.ActHu, 0))
            {
                return "碰完被当成自摸";
            }

            if (!table.Apply(1, MjTable.ActDiscard, 3))
            {
                return "碰完没能出牌";
            }

            return null;
        }

        private static bool Drain(MjTable table)
        {
            var guard = 0;
            while (table.Phase != MjTable.PhaseOver && guard < 500)
            {
                guard++;
                if (table.Phase == MjTable.PhasePlay)
                {
                    var seat = table.Turn;
                    var tile = table.HandAt(seat, table.HandCount(seat) - 1);
                    if (!table.Apply(seat, MjTable.ActDiscard, tile))
                    {
                        return false;
                    }
                }
                else if (!PassOthers(table))
                {
                    return false;
                }
            }

            return table.Phase == MjTable.PhaseOver;
        }

        private static bool PassOthers(MjTable table)
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (table.Needs(seat) && !table.Apply(seat, MjTable.ActPass, 0))
                {
                    return false;
                }
            }

            return true;
        }

        private static MjTable OpenSeat(int[] slots, byte[] tiles)
        {
            var left = new int[MjTile.KindCount];
            var wall = Blank(left);
            PutSeat(wall, slots, tiles, left);
            var table = new MjTable();
            if (Fill(wall, left) != null || !table.BeginLaid(wall))
            {
                return null;
            }

            return table;
        }

        private static byte[] Canon()
        {
            var wall = new byte[MjTile.WallCount];
            var n = 0;
            for (var kind = 0; kind < MjTile.KindCount; kind++)
            {
                for (var copy = 0; copy < MjTile.Copies; copy++)
                {
                    wall[n] = (byte)kind;
                    n++;
                }
            }

            return wall;
        }

        private static byte[] Blank(int[] left)
        {
            var wall = new byte[MjTile.WallCount];
            for (var i = 0; i < wall.Length; i++)
            {
                wall[i] = Empty;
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

        private static string Fill(byte[] wall, int[] left)
        {
            var kind = 0;
            for (var i = 0; i < wall.Length; i++)
            {
                if (wall[i] != Empty)
                {
                    continue;
                }

                while (kind < left.Length && left[kind] <= 0)
                {
                    kind++;
                }

                if (kind >= left.Length)
                {
                    return "牌不够填";
                }

                wall[i] = (byte)kind;
                left[kind]--;
            }

            for (var tile = 0; tile < left.Length; tile++)
            {
                if (left[tile] != 0)
                {
                    return "有的牌不是四张";
                }
            }

            return null;
        }
    }
}
