//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 局域网包。暗牌只写给本人，公开步不含别人摸到的牌
//---

using System;
using System.Text;
using MyGame;

namespace MaJiang.Common
{

    /// <summary>
    /// 画一桌用的公开局面，加上自己的手牌。
    /// 别人的暗牌不在这里。逻辑座位不转，自己画在下方。
    /// </summary>
    public sealed class MjLook
    {

        public const int RiverMax = 32;

        public int Self;

        public byte Phase;

        public int Turn;

        public int Dealer;

        public int WallLeft;

        public byte Pending;

        public int Winner = -1;

        public bool DrawGame;

        public int LastFan;

        public int LastTotal;

        public bool JustDrew;

        public bool ShowOpen;

        public readonly int[] HandCount = new int[MjTile.SeatCount];

        public readonly byte[] Mine = new byte[MjTile.DealerCount];

        public int MineCount;

        public readonly int[] Score = new int[MjTile.SeatCount];

        public readonly byte[] MeldN = new byte[MjTile.SeatCount];

        public readonly byte[] MeldKind = new byte[MjTile.SeatCount * 4];

        public readonly byte[] MeldTile = new byte[MjTile.SeatCount * 4];

        public readonly byte[] RiverN = new byte[MjTile.SeatCount];

        public readonly byte[] River = new byte[MjTile.SeatCount * RiverMax];

        public readonly byte[] OpenN = new byte[MjTile.SeatCount];

        public readonly byte[] Open = new byte[MjTile.SeatCount * MjTile.DealerCount];

        public bool CanHu;

        public bool CanPong;

        public bool CanMing;

        public bool CanPass;

        public byte AnN;

        public readonly byte[] An = new byte[4];

        public byte BuN;

        public readonly byte[] Bu = new byte[4];

        public byte ChowN;

        public readonly byte[] Chow = new byte[3];

        /// <summary>现在有吃、碰、杠或胡可以选。</summary>
        public bool HasChoice()
        {
            return CanHu || CanPong || CanMing || AnN > 0 || BuN > 0 || ChowN > 0;
        }

        /// <summary>别人打出的牌跟自己无关，应答直接跳过。</summary>
        public bool OnlyPass()
        {
            return CanPass && !HasChoice();
        }

        public readonly string[] Names = new string[MjTile.SeatCount];

        /// <summary>四家的头像编号。不进牌局包，名单另发。</summary>
        public readonly int[] Face = new int[MjTile.SeatCount];

        private readonly byte[] mActHand = new byte[MjTile.DealerCount + 1];

        private readonly bool[] mSeen = new bool[MjTile.KindCount];

        private readonly byte[] mSnapHead = new byte[160];

        private int mSnapHeadN;

        private readonly byte[] mSnapRiver = new byte[160];

        private int mSnapRiverN;

        private int mSnapNeed;

        /// <summary>从权威的一桌抄公开部分和自己的手牌。名字留着。</summary>
        public void Copy(MjTable table, int self, int[] scores)
        {
            Self = self < 0 ? 0 : self;
            Phase = table.Phase;
            Turn = table.Turn;
            Dealer = table.Dealer;
            WallLeft = table.WallLeft;
            Pending = table.Pending;
            Winner = table.Winner;
            DrawGame = table.DrawGame;
            LastFan = table.LastFan;
            LastTotal = table.LastTotal;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                HandCount[seat] = table.HandCount(seat);
                Score[seat] = scores != null ? scores[seat] : table.Score(seat);
                MeldN[seat] = (byte)table.MeldCount(seat);
                for (var i = 0; i < MeldN[seat]; i++)
                {
                    MeldKind[seat * 4 + i] = table.MeldKindAt(seat, i);
                    MeldTile[seat * 4 + i] = table.MeldTileAt(seat, i);
                }
            }

            MineCount = table.HandCount(Self);
            for (var i = 0; i < MineCount; i++)
            {
                Mine[i] = table.HandAt(Self, i);
            }

            RebuildRiver(table);
            JustDrew = false;
            if (table.EventCount > 0 && Phase == MjTable.PhasePlay && Turn == Self)
            {
                var ev = table.EventAt(table.EventCount - 1);
                JustDrew = ev.Seat == Self && (ev.Kind == MjTable.EvDraw || ev.Kind == MjTable.EvReplace);
            }

            ShowOpen = Phase == MjTable.PhaseOver;
            if (ShowOpen)
            {
                for (var seat = 0; seat < MjTile.SeatCount; seat++)
                {
                    OpenN[seat] = (byte)table.HandCount(seat);
                    for (var i = 0; i < OpenN[seat]; i++)
                    {
                        Open[seat * MjTile.DealerCount + i] = table.HandAt(seat, i);
                    }
                }
            }

            FillActions(table);
        }

        /// <summary>轮到自己时，列出现在允许的吃碰杠胡。没轮到就清空。</summary>
        public void FillActions(MjTable table)
        {
            CanHu = false;
            CanPong = false;
            CanMing = false;
            CanPass = false;
            AnN = 0;
            BuN = 0;
            ChowN = 0;
            if (table == null || !table.Needs(Self))
            {
                return;
            }

            var hand = mActHand;
            var n = table.HandCount(Self);
            if (n > hand.Length)
            {
                n = hand.Length;
            }

            for (var i = 0; i < n; i++)
            {
                hand[i] = table.HandAt(Self, i);
            }

            if (table.Phase == MjTable.PhasePlay)
            {
                CanHu = table.CanSelfHu(Self);
                FillKongs(table, hand, n);
                return;
            }

            if (table.Phase != MjTable.PhaseCall && table.Phase != MjTable.PhaseRob)
            {
                return;
            }

            CanPass = true;
            if (!table.HuBlocked(Self, table.Pending) && n < hand.Length)
            {
                hand[n] = table.Pending;
                CanHu = MjWin.IsWin(hand, n + 1, table.MeldCount(Self));
            }

            if (table.Phase != MjTable.PhaseCall)
            {
                return;
            }

            if (!table.PongBlocked(Self, table.Pending) &&
                MjClaim.CanPong(table.Turn, Self, table.Pending, hand, n))
            {
                CanPong = true;
            }

            if (MjClaim.CanMingKong(table.Turn, Self, table.Pending, hand, n))
            {
                CanMing = true;
            }

            FillChows(table, hand, n);
        }

        /// <summary>开局。只放入这一家的牌。</summary>
        public void ApplyDeal(int dealer, int wall, int[] counts, byte[] mine, int mineCount, int[] scores)
        {
            ClearTable();
            Phase = MjTable.PhasePlay;
            Turn = dealer;
            Dealer = dealer;
            WallLeft = wall;
            Winner = -1;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                HandCount[seat] = counts[seat];
                if (scores != null)
                {
                    Score[seat] = scores[seat];
                }
            }

            MineCount = mineCount;
            for (var i = 0; i < mineCount && i < Mine.Length; i++)
            {
                Mine[i] = mine[i];
            }
        }

        /// <summary>一步公开事件。牌张为 0 的摸牌不加进手牌。</summary>
        public void ApplyEvent(byte kind, int seat, int from, byte tile, byte arg, int wall, int[] counts, int[] scores,
            int fan, int total)
        {
            WallLeft = wall;
            LastFan = fan;
            LastTotal = total;
            if (counts != null)
            {
                for (var i = 0; i < MjTile.SeatCount; i++)
                {
                    HandCount[i] = counts[i];
                }
            }

            if (scores != null)
            {
                for (var i = 0; i < MjTile.SeatCount; i++)
                {
                    Score[i] = scores[i];
                }
            }

            if (kind == MjTable.EvDiscard)
            {
                PushRiver(seat, tile);
                if (seat == Self)
                {
                    Remove(tile, 1);
                }

                Phase = MjTable.PhaseCall;
                Turn = seat;
                Pending = tile;
                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvChow || kind == MjTable.EvPong || kind == MjTable.EvMing)
            {
                PopRiver(from, tile);
                if (seat == Self)
                {
                    if (kind == MjTable.EvChow)
                    {
                        byte a;
                        byte b;
                        Others(arg, tile, out a, out b);
                        Remove(a, a == b ? 2 : 1);
                        if (a != b)
                        {
                            Remove(b, 1);
                        }
                    }
                    else
                    {
                        Remove(tile, kind == MjTable.EvPong ? 2 : 3);
                    }
                }

                var meld = kind == MjTable.EvChow ? MjClaim.MeldChow :
                    kind == MjTable.EvPong ? MjClaim.MeldPong : MjClaim.MeldMingKong;
                AddMeld(seat, meld, kind == MjTable.EvChow ? arg : tile);
                if (kind != MjTable.EvMing)
                {
                    Phase = MjTable.PhasePlay;
                    Turn = seat;
                    Pending = 0;
                }

                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvAn)
            {
                if (seat == Self)
                {
                    Remove(tile, 4);
                }

                AddMeld(seat, MjClaim.MeldAnKong, tile);
                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvBu)
            {
                if (seat == Self)
                {
                    Remove(tile, 1);
                }

                Promote(seat, tile);
                Phase = MjTable.PhaseRob;
                Turn = seat;
                Pending = tile;
                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvDraw || kind == MjTable.EvReplace)
            {
                Phase = MjTable.PhasePlay;
                Turn = seat;
                Pending = 0;
                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvHu)
            {
                if (seat == Self && from != seat)
                {
                    if (MineCount < Mine.Length)
                    {
                        Mine[MineCount++] = tile;
                    }
                }

                Phase = MjTable.PhaseOver;
                Winner = seat;
                DrawGame = false;
                JustDrew = false;
                return;
            }

            if (kind == MjTable.EvDrawGame)
            {
                Phase = MjTable.PhaseOver;
                DrawGame = true;
                Winner = -1;
                JustDrew = false;
            }
        }

        /// <summary>摸牌者拿到那一张。别人不会进这里。</summary>
        public void TakeDrawn(byte tile)
        {
            if (MineCount < Mine.Length)
            {
                Mine[MineCount++] = tile;
            }

            JustDrew = true;
            Phase = MjTable.PhasePlay;
            Turn = Self;
        }

        /// <summary>房主告诉你现在可以做什么。</summary>
        public void ApplyTurn(byte phase, int turn, byte pending, bool hu, bool pong, bool ming, bool pass,
            byte[] an, int anN, byte[] bu, int buN, byte[] chow, int chowN)
        {
            Phase = phase;
            Turn = turn;
            Pending = pending;
            CanHu = hu;
            CanPong = pong;
            CanMing = ming;
            CanPass = pass;
            AnN = (byte)(anN > An.Length ? An.Length : anN);
            for (var i = 0; i < AnN; i++)
            {
                An[i] = an[i];
            }

            BuN = (byte)(buN > Bu.Length ? Bu.Length : buN);
            for (var i = 0; i < BuN; i++)
            {
                Bu[i] = bu[i];
            }

            ChowN = (byte)(chowN > Chow.Length ? Chow.Length : chowN);
            for (var i = 0; i < ChowN; i++)
            {
                Chow[i] = chow[i];
            }
        }

        /// <summary>结算摊牌。</summary>
        public void ApplySettle(int winner, bool draw, int fan, int total, int[] scores, byte[] open, int[] openN)
        {
            Phase = MjTable.PhaseOver;
            Winner = winner;
            DrawGame = draw;
            LastFan = fan;
            LastTotal = total;
            ShowOpen = true;
            CanHu = false;
            CanPong = false;
            CanMing = false;
            CanPass = false;
            AnN = 0;
            BuN = 0;
            ChowN = 0;
            JustDrew = false;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (scores != null)
                {
                    Score[seat] = scores[seat];
                }

                OpenN[seat] = (byte)openN[seat];
                HandCount[seat] = openN[seat];
                for (var i = 0; i < openN[seat]; i++)
                {
                    Open[seat * MjTile.DealerCount + i] = open[seat * MjTile.DealerCount + i];
                }
            }

            MineCount = OpenN[Self];
            for (var i = 0; i < MineCount; i++)
            {
                Mine[i] = Open[Self * MjTile.DealerCount + i];
            }
        }

        /// <summary>快照分包。齐了才改局面，返回 true。</summary>
        public bool ReadSnap(byte[] body, int len)
        {
            if (body == null || len < 2 || body[0] > 1 || len > mSnapHead.Length)
            {
                return false;
            }

            if (body[0] == 0)
            {
                Buffer.BlockCopy(body, 0, mSnapHead, 0, len);
                mSnapHeadN = len;
                mSnapNeed = body[1];
                mSnapRiverN = 0;
            }
            else
            {
                Buffer.BlockCopy(body, 0, mSnapRiver, 0, len);
                mSnapRiverN = len;
            }

            if (mSnapHeadN < 27)
            {
                return false;
            }

            if (mSnapNeed > 1 && mSnapRiverN < 2)
            {
                return false;
            }

            return CommitSnap();
        }

        /// <summary>和另一份局面比公开信息和自己的手牌。一样就返回 null。</summary>
        public string Diff(MjLook other)
        {
            if (other == null)
            {
                return "没有对照";
            }

            if (Phase != other.Phase || Turn != other.Turn || Dealer != other.Dealer || WallLeft != other.WallLeft)
            {
                return "局面 " + Phase + "/" + Turn + "/" + WallLeft + " 对照 " + other.Phase + "/" + other.Turn + "/" +
                       other.WallLeft;
            }

            if (Pending != other.Pending || Winner != other.Winner || DrawGame != other.DrawGame)
            {
                return "应牌";
            }

            if (LastFan != other.LastFan || LastTotal != other.LastTotal || JustDrew != other.JustDrew)
            {
                return "番 " + LastFan + "/" + other.LastFan + " 摸 " + JustDrew + "/" + other.JustDrew;
            }

            if (MineCount != other.MineCount)
            {
                return "手牌张数 " + MineCount + "/" + other.MineCount;
            }

            for (var i = 0; i < MineCount; i++)
            {
                if (Mine[i] != other.Mine[i])
                {
                    return "手牌";
                }
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (HandCount[seat] != other.HandCount[seat] || Score[seat] != other.Score[seat])
                {
                    return "张数或分 " + seat;
                }

                if (MeldN[seat] != other.MeldN[seat] || RiverN[seat] != other.RiverN[seat])
                {
                    return "副露或河 " + seat;
                }

                for (var i = 0; i < MeldN[seat]; i++)
                {
                    if (MeldKind[seat * 4 + i] != other.MeldKind[seat * 4 + i] ||
                        MeldTile[seat * 4 + i] != other.MeldTile[seat * 4 + i])
                    {
                        return "副露 " + seat;
                    }
                }

                for (var i = 0; i < RiverN[seat]; i++)
                {
                    if (River[seat * RiverMax + i] != other.River[seat * RiverMax + i])
                    {
                        return "河牌 " + seat;
                    }
                }
            }

            if (CanHu != other.CanHu || CanPong != other.CanPong || CanMing != other.CanMing || CanPass != other.CanPass)
            {
                return "按钮";
            }

            if (AnN != other.AnN || BuN != other.BuN || ChowN != other.ChowN)
            {
                return "杠吃";
            }

            return null;
        }

        /// <summary>这一局结束时的那一句。还没结束就是空的。</summary>
        public string ResultText()
        {
            if (Phase != MjTable.PhaseOver)
            {
                return "";
            }

            if (DrawGame)
            {
                return "流局，庄家继续";
            }

            var who = Winner == Self ? "你" : Call(Winner);
            var how = (LastFan & MjFan.Self) != 0 ? "自摸" : (LastFan & MjFan.Rob) != 0 ? "抢杠" : "点炮";
            var skip = how == "自摸" ? MjFan.Self : how == "抢杠" ? MjFan.Rob : 0;
            var mask = LastFan & ~skip;
            var text = "";
            text = Fan(text, mask, MjFan.Thirteen, "十三幺");
            text = Fan(text, mask, MjFan.Big4, "大四喜");
            text = Fan(text, mask, MjFan.Seven3, "三豪华");
            text = Fan(text, mask, MjFan.Big3, "大三元");
            text = Fan(text, mask, MjFan.Seven2, "双豪华");
            text = Fan(text, mask, MjFan.Small4, "小四喜");
            text = Fan(text, mask, MjFan.Honor, "字一色");
            text = Fan(text, mask, MjFan.Seven1, "豪华七对");
            text = Fan(text, mask, MjFan.Dragon, "一条龙");
            text = Fan(text, mask, MjFan.Small3, "小三元");
            text = Fan(text, mask, MjFan.Pure, "清一色");
            text = Fan(text, mask, MjFan.Seven, "七对");
            text = Fan(text, mask, MjFan.AllOut, "全求人");
            text = Fan(text, mask, MjFan.Mixed, "混一色");
            text = Fan(text, mask, MjFan.Pung, "碰碰胡");
            text = Fan(text, mask, MjFan.Bottom, "海底");
            text = Fan(text, mask, MjFan.Rob, "抢杠");
            text = Fan(text, mask, MjFan.Blossom, "杠上开花");
            text = Fan(text, mask, MjFan.Self, "自摸");
            text = Fan(text, mask, MjFan.Closed, "门清");
            text = Fan(text, mask, MjFan.Duan, "断幺");
            text = Fan(text, mask, MjFan.Ping, "平胡");
            return who + how + "  " + text + LastTotal + "番";
        }

        private string Call(int seat)
        {
            if (!string.IsNullOrEmpty(Names[seat]))
            {
                return Names[seat];
            }

            var screen = (seat - Self + MjTile.SeatCount) % MjTile.SeatCount;
            if (screen == 1)
            {
                return "下家";
            }

            if (screen == 2)
            {
                return "对家";
            }

            return "上家";
        }

        private static string Fan(string text, int mask, int bit, string name)
        {
            if ((mask & bit) == 0)
            {
                return text;
            }

            return text + name + " ";
        }

        private bool CommitSnap()
        {
            var names = new string[MjTile.SeatCount];
            var faces = new int[MjTile.SeatCount];
            for (var i = 0; i < names.Length; i++)
            {
                names[i] = Names[i];
                faces[i] = Face[i];
            }

            var self = Self;
            ClearTable();
            Self = self;
            for (var i = 0; i < names.Length; i++)
            {
                Names[i] = names[i];
                Face[i] = faces[i];
            }

            var p = mSnapHead;
            var n = mSnapHeadN;
            if (n < 27 || p[0] != 0)
            {
                return false;
            }

            var iRead = 2;
            Phase = p[iRead++];
            Turn = p[iRead++];
            Dealer = p[iRead++];
            WallLeft = p[iRead++];
            Pending = p[iRead++];
            Winner = p[iRead++] - 1;
            var flags = p[iRead++];
            DrawGame = (flags & 1) != 0;
            JustDrew = (flags & 2) != 0;
            CanHu = (flags & 4) != 0;
            CanPong = (flags & 8) != 0;
            CanMing = (flags & 16) != 0;
            CanPass = (flags & 32) != 0;
            LastFan = p[iRead] | (p[iRead + 1] << 8) | (p[iRead + 2] << 16) | (p[iRead + 3] << 24);
            iRead += 4;
            LastTotal = p[iRead++];
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                Score[seat] = ReadI16(p, ref iRead);
            }

            if (iRead + 5 > n)
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                HandCount[seat] = p[iRead++];
            }

            MineCount = p[iRead++];
            if (MineCount > Mine.Length || iRead + MineCount > n)
            {
                return false;
            }

            for (var i = 0; i < MineCount; i++)
            {
                Mine[i] = p[iRead++];
            }

            if (iRead + 4 > n)
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                MeldN[seat] = p[iRead++];
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                for (var i = 0; i < MeldN[seat]; i++)
                {
                    if (iRead + 2 > n)
                    {
                        return false;
                    }

                    MeldKind[seat * 4 + i] = p[iRead++];
                    MeldTile[seat * 4 + i] = p[iRead++];
                }
            }

            if (iRead + 4 > n)
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                RiverN[seat] = p[iRead++];
            }

            AnN = p[iRead++];
            for (var i = 0; i < AnN && i < An.Length; i++)
            {
                An[i] = p[iRead++];
            }

            BuN = p[iRead++];
            for (var i = 0; i < BuN && i < Bu.Length; i++)
            {
                Bu[i] = p[iRead++];
            }

            ChowN = p[iRead++];
            for (var i = 0; i < ChowN && i < Chow.Length; i++)
            {
                Chow[i] = p[iRead++];
            }

            if (mSnapNeed > 1)
            {
                if (!ReadRivers())
                {
                    return false;
                }
            }

            return true;
        }

        private bool ReadRivers()
        {
            if (mSnapRiverN < 2 || mSnapRiver[0] != 1)
            {
                return false;
            }

            var iRead = 1;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                for (var i = 0; i < RiverN[seat]; i++)
                {
                    if (iRead >= mSnapRiverN || i >= RiverMax)
                    {
                        return false;
                    }

                    River[seat * RiverMax + i] = mSnapRiver[iRead++];
                }
            }

            return true;
        }

        private void FillKongs(MjTable table, byte[] hand, int n)
        {
            for (var i = 0; i < mSeen.Length; i++)
            {
                mSeen[i] = false;
            }

            for (var i = 0; i < n; i++)
            {
                var tile = hand[i];
                if (mSeen[tile])
                {
                    continue;
                }

                mSeen[tile] = true;
                var count = 0;
                for (var j = 0; j < n; j++)
                {
                    if (hand[j] == tile)
                    {
                        count++;
                    }
                }

                if (count >= 4 && AnN < An.Length)
                {
                    An[AnN++] = tile;
                }
            }

            for (var i = 0; i < table.MeldCount(Self); i++)
            {
                if (table.MeldKindAt(Self, i) != MjClaim.MeldPong)
                {
                    continue;
                }

                var tile = table.MeldTileAt(Self, i);
                var count = 0;
                for (var j = 0; j < n; j++)
                {
                    if (hand[j] == tile)
                    {
                        count++;
                    }
                }

                if (count >= 1 && BuN < Bu.Length)
                {
                    Bu[BuN++] = tile;
                }
            }
        }

        private void FillChows(MjTable table, byte[] hand, int n)
        {
            if (!MjClaim.IsNext(table.Turn, Self) || !MjTile.IsSuit(table.Pending))
            {
                return;
            }

            var rank = MjTile.Rank(table.Pending);
            for (var start = rank - 2; start <= rank; start++)
            {
                if (start < 0 || start > 6 || ChowN >= Chow.Length)
                {
                    continue;
                }

                var low = (byte)(table.Pending - rank + start);
                if (Holds(hand, n, low, table.Pending))
                {
                    Chow[ChowN++] = low;
                }
            }
        }

        private static bool Holds(byte[] hand, int n, byte low, byte pending)
        {
            for (var step = 0; step < 3; step++)
            {
                var tile = (byte)(low + step);
                if (tile == pending)
                {
                    continue;
                }

                var count = 0;
                for (var i = 0; i < n; i++)
                {
                    if (hand[i] == tile)
                    {
                        count++;
                    }
                }

                if (count < 1)
                {
                    return false;
                }
            }

            return true;
        }

        private void RebuildRiver(MjTable table)
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                RiverN[seat] = 0;
            }

            for (var i = 0; i < table.EventCount; i++)
            {
                var ev = table.EventAt(i);
                if (ev.Kind == MjTable.EvDiscard)
                {
                    PushRiver(ev.Seat, ev.Tile);
                }
                else if (ev.Kind == MjTable.EvChow || ev.Kind == MjTable.EvPong || ev.Kind == MjTable.EvMing)
                {
                    PopRiver(ev.From, ev.Tile);
                }
            }
        }

        private void ClearTable()
        {
            Phase = 0;
            Turn = 0;
            Dealer = 0;
            WallLeft = 0;
            Pending = 0;
            Winner = -1;
            DrawGame = false;
            LastFan = 0;
            LastTotal = 0;
            JustDrew = false;
            ShowOpen = false;
            MineCount = 0;
            CanHu = false;
            CanPong = false;
            CanMing = false;
            CanPass = false;
            AnN = 0;
            BuN = 0;
            ChowN = 0;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                HandCount[seat] = 0;
                Score[seat] = 0;
                MeldN[seat] = 0;
                RiverN[seat] = 0;
                OpenN[seat] = 0;
            }
        }

        private void PushRiver(int seat, byte tile)
        {
            if ((uint)seat >= MjTile.SeatCount || RiverN[seat] >= RiverMax)
            {
                return;
            }

            River[seat * RiverMax + RiverN[seat]] = tile;
            RiverN[seat]++;
        }

        private void PopRiver(int seat, byte tile)
        {
            if ((uint)seat >= MjTile.SeatCount || RiverN[seat] < 1)
            {
                return;
            }

            var last = seat * RiverMax + RiverN[seat] - 1;
            if (River[last] == tile)
            {
                RiverN[seat]--;
            }
        }

        private void AddMeld(int seat, byte kind, byte tile)
        {
            if ((uint)seat >= MjTile.SeatCount || MeldN[seat] >= 4)
            {
                return;
            }

            var at = seat * 4 + MeldN[seat];
            MeldKind[at] = kind;
            MeldTile[at] = tile;
            MeldN[seat]++;
        }

        private void Promote(int seat, byte tile)
        {
            for (var i = 0; i < MeldN[seat]; i++)
            {
                var at = seat * 4 + i;
                if (MeldKind[at] == MjClaim.MeldPong && MeldTile[at] == tile)
                {
                    MeldKind[at] = MjClaim.MeldBuKong;
                    return;
                }
            }
        }

        private void Remove(byte tile, int count)
        {
            var left = count;
            var write = 0;
            for (var i = 0; i < MineCount; i++)
            {
                if (left > 0 && Mine[i] == tile)
                {
                    left--;
                    continue;
                }

                Mine[write++] = Mine[i];
            }

            MineCount = write;
        }

        private static void Others(byte low, byte tile, out byte a, out byte b)
        {
            a = low;
            b = (byte)(low + 1);
            if (tile == low)
            {
                a = (byte)(low + 1);
                b = (byte)(low + 2);
            }
            else if (tile == low + 1)
            {
                b = (byte)(low + 2);
            }
        }

        private static int ReadI16(byte[] body, ref int i)
        {
            var value = (short)(body[i] | (body[i + 1] << 8));
            i += 2;
            return value;
        }
    }

    /// <summary>
    /// 包类型从 10 起。正文不超过 255 字节。
    /// 摸到的牌只出现在发给摸牌者的包里。
    /// </summary>
    public static class MjWire
    {

        public const byte Join = 10;

        public const byte Roster = 11;

        public const byte Ready = 12;

        public const byte Deal = 13;

        public const byte Act = 14;

        public const byte Event = 15;

        public const byte Turn = 16;

        public const byte Draw = 17;

        public const byte Settle = 18;

        public const byte Snap = 19;

        public const int Port = 29136;

        public const int MaxBody = 255;

        public const byte SeatEmpty = 0;

        public const byte SeatHuman = 1;

        public const byte SeatAi = 2;

        public const byte ReadyOff = 0;

        public const byte ReadyOn = 1;

        public const byte ReadyStart = 2;

        /// <summary>断线后停这一小会，再摸牌就打、应答就过。</summary>
        public const float AwayLimit = 8f;

        /// <summary>电脑补一步之前的停顿。</summary>
        public const float AiDelay = 0.35f;

        /// <summary>读包时复用。只在主线程上用。</summary>
        private static readonly int[] SeatN = new int[MjTile.SeatCount];

        private static readonly int[] SeatScore = new int[MjTile.SeatCount];

        private static readonly byte[] MineBuf = new byte[MjTile.DealerCount];

        private static readonly byte[] AnBuf = new byte[4];

        private static readonly byte[] BuBuf = new byte[4];

        private static readonly byte[] ChowBuf = new byte[3];

        private static readonly byte[] OpenBuf = new byte[MjTile.SeatCount * MjTile.DealerCount];

        /// <summary>断线托管。应牌一律过，摸进的牌打出最后一张。</summary>
        public static bool Timeout(MjTable table, int seat, out byte act, out byte tile)
        {
            act = 0;
            tile = 0;
            if (table == null || !table.Needs(seat))
            {
                return false;
            }

            if (table.Phase == MjTable.PhaseCall || table.Phase == MjTable.PhaseRob)
            {
                act = MjTable.ActPass;
                return true;
            }

            if (table.Phase != MjTable.PhasePlay)
            {
                return false;
            }

            var n = table.HandCount(seat);
            if (n < 1)
            {
                return false;
            }

            act = MjTable.ActDiscard;
            tile = table.HandAt(seat, n - 1);
            return true;
        }

        public static string Clip(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return "玩家";
            }

            name = name.Trim();
            if (name.Length == 0)
            {
                return "玩家";
            }

            if (name.Length > 8)
            {
                name = name.Substring(0, 8);
            }

            while (Encoding.UTF8.GetByteCount(name) > 18 && name.Length > 1)
            {
                name = name.Substring(0, name.Length - 1);
            }

            return name;
        }

        public static int WriteJoin(string name, int face, byte[] dest)
        {
            var raw = Encoding.UTF8.GetBytes(Clip(name));
            if (dest == null || dest.Length < 1 + raw.Length)
            {
                return 0;
            }

            dest[0] = (byte)ClipFace(face);
            Buffer.BlockCopy(raw, 0, dest, 1, raw.Length);
            return 1 + raw.Length;
        }

        public static bool ReadJoin(byte[] body, int len, out string name, out int face)
        {
            name = "玩家";
            face = 0;
            if (body == null || len < 1)
            {
                return false;
            }

            if (len > body.Length)
            {
                len = body.Length;
            }

            face = ClipFace(body[0]);
            if (len > 1)
            {
                name = Clip(Encoding.UTF8.GetString(body, 1, len - 1));
            }

            return true;
        }

        public static int WriteRoster(int self, byte[] kind, byte[] ready, int[] face, string[] names, byte[] dest)
        {
            if (dest == null || dest.Length < 16)
            {
                return 0;
            }

            var i = 0;
            dest[i++] = (byte)self;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                var text = Clip(names != null ? names[seat] : "");
                var raw = Encoding.UTF8.GetBytes(text);
                if (i + 4 + raw.Length > MaxBody)
                {
                    return 0;
                }

                dest[i++] = kind != null ? kind[seat] : SeatEmpty;
                dest[i++] = ready != null ? ready[seat] : (byte)0;
                dest[i++] = (byte)ClipFace(face != null ? face[seat] : 0);
                dest[i++] = (byte)raw.Length;
                Buffer.BlockCopy(raw, 0, dest, i, raw.Length);
                i += raw.Length;
            }

            return i;
        }

        private static int ClipFace(int face)
        {
            if (face < 0 || face > 15)
            {
                return 0;
            }

            return face;
        }

        public static int WriteReject(string reason, byte[] dest)
        {
            var raw = Encoding.UTF8.GetBytes(reason ?? "");
            if (raw.Length > 80)
            {
                raw = Encoding.UTF8.GetBytes(Clip(reason));
            }

            if (dest == null || dest.Length < 2 + raw.Length)
            {
                return 0;
            }

            dest[0] = 255;
            dest[1] = (byte)raw.Length;
            Buffer.BlockCopy(raw, 0, dest, 2, raw.Length);
            return 2 + raw.Length;
        }

        public static bool ReadRoster(byte[] body, int len, out int self, byte[] kind, byte[] ready, int[] face,
            string[] names, out string reject)
        {
            self = -1;
            reject = "";
            if (body == null || len < 1)
            {
                return false;
            }

            if (body[0] == 255)
            {
                var n = len > 1 ? body[1] : 0;
                if (2 + n > len)
                {
                    n = len - 2;
                }

                reject = n > 0 ? Encoding.UTF8.GetString(body, 2, n) : "";
                return false;
            }

            var i = 0;
            self = body[i++];
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (i + 4 > len)
                {
                    return false;
                }

                if (kind != null)
                {
                    kind[seat] = body[i];
                }

                if (ready != null)
                {
                    ready[seat] = body[i + 1];
                }

                if (face != null)
                {
                    face[seat] = ClipFace(body[i + 2]);
                }

                var n = body[i + 3];
                i += 4;
                if (i + n > len)
                {
                    return false;
                }

                if (names != null)
                {
                    names[seat] = Encoding.UTF8.GetString(body, i, n);
                }

                i += n;
            }

            return self < MjTile.SeatCount;
        }

        public static int WriteDeal(MjTable table, int seat, byte[] dest)
        {
            if (table == null || dest == null || (uint)seat >= MjTile.SeatCount)
            {
                return 0;
            }

            var n = table.HandCount(seat);
            if (dest.Length < 14 + n)
            {
                return 0;
            }

            var i = 0;
            dest[i++] = (byte)table.Dealer;
            dest[i++] = (byte)table.WallLeft;
            dest[i++] = table.Phase;
            dest[i++] = (byte)table.Turn;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                dest[i++] = (byte)table.HandCount(s);
            }

            dest[i++] = (byte)n;
            for (var t = 0; t < n; t++)
            {
                dest[i++] = table.HandAt(seat, t);
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                WriteI16(dest, ref i, table.Score(s));
            }

            return i;
        }

        public static bool ReadDeal(byte[] body, int len, MjLook look)
        {
            if (body == null || look == null || len < 14)
            {
                return false;
            }

            var i = 0;
            var dealer = body[i++];
            var wall = body[i++];
            i++;
            i++;
            for (var s = 0; s < SeatN.Length; s++)
            {
                SeatN[s] = body[i++];
            }

            var n = body[i++];
            if (i + n + 8 > len || n > MineBuf.Length)
            {
                return false;
            }

            for (var t = 0; t < n; t++)
            {
                MineBuf[t] = body[i++];
            }

            for (var s = 0; s < SeatScore.Length; s++)
            {
                SeatScore[s] = ReadI16(body, ref i);
            }

            look.ApplyDeal(dealer, wall, SeatN, MineBuf, n, SeatScore);
            return true;
        }

        public static int WriteAct(byte act, byte tile, byte[] dest)
        {
            if (dest == null || dest.Length < 2)
            {
                return 0;
            }

            dest[0] = act;
            dest[1] = tile;
            return 2;
        }

        public static bool ReadAct(byte[] body, int len, out byte act, out byte tile)
        {
            act = 0;
            tile = 0;
            if (body == null || len < 2)
            {
                return false;
            }

            act = body[0];
            tile = body[1];
            return true;
        }

        public static int WriteEvent(MjTable table, int index, byte[] dest)
        {
            if (table == null || dest == null || index < 0 || index >= table.EventCount || dest.Length < 23)
            {
                return 0;
            }

            var ev = table.EventAt(index);
            var i = 0;
            dest[i++] = ev.Kind;
            dest[i++] = ev.Seat;
            dest[i++] = ev.From;
            dest[i++] = ev.Tile;
            dest[i++] = ev.Arg;
            dest[i++] = (byte)table.WallLeft;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                dest[i++] = (byte)table.HandCount(s);
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                WriteI16(dest, ref i, table.Score(s));
            }

            dest[i++] = (byte)table.LastFan;
            dest[i++] = (byte)(table.LastFan >> 8);
            dest[i++] = (byte)(table.LastFan >> 16);
            dest[i++] = (byte)(table.LastFan >> 24);
            dest[i++] = (byte)table.LastTotal;
            return i;
        }

        public static bool ReadEvent(byte[] body, int len, MjLook look)
        {
            if (body == null || look == null || len < 23)
            {
                return false;
            }

            var i = 5;
            var wall = body[i++];
            for (var s = 0; s < SeatN.Length; s++)
            {
                SeatN[s] = body[i++];
            }

            for (var s = 0; s < SeatScore.Length; s++)
            {
                SeatScore[s] = ReadI16(body, ref i);
            }

            var fan = body[i] | (body[i + 1] << 8) | (body[i + 2] << 16) | (body[i + 3] << 24);
            i += 4;
            look.ApplyEvent(body[0], body[1], body[2], body[3], body[4], wall, SeatN, SeatScore, fan, body[i]);
            return true;
        }

        public static int WriteTurn(MjLook look, byte[] dest)
        {
            if (look == null || dest == null || dest.Length < 8 + look.AnN + look.BuN + look.ChowN)
            {
                return 0;
            }

            var i = 0;
            dest[i++] = look.Phase;
            dest[i++] = (byte)look.Turn;
            dest[i++] = look.Pending;
            var flags = 0;
            if (look.CanHu)
            {
                flags |= 4;
            }

            if (look.CanPong)
            {
                flags |= 8;
            }

            if (look.CanMing)
            {
                flags |= 16;
            }

            if (look.CanPass)
            {
                flags |= 32;
            }

            dest[i++] = (byte)flags;
            dest[i++] = look.AnN;
            for (var a = 0; a < look.AnN; a++)
            {
                dest[i++] = look.An[a];
            }

            dest[i++] = look.BuN;
            for (var a = 0; a < look.BuN; a++)
            {
                dest[i++] = look.Bu[a];
            }

            dest[i++] = look.ChowN;
            for (var a = 0; a < look.ChowN; a++)
            {
                dest[i++] = look.Chow[a];
            }

            return i <= MaxBody ? i : 0;
        }

        public static bool ReadTurn(byte[] body, int len, MjLook look)
        {
            if (body == null || look == null || len < 7)
            {
                return false;
            }

            var i = 0;
            var phase = body[i++];
            var turn = body[i++];
            var pending = body[i++];
            var flags = body[i++];
            var anN = body[i++];
            if (anN > AnBuf.Length || i + anN > len)
            {
                return false;
            }

            for (var a = 0; a < anN; a++)
            {
                AnBuf[a] = body[i++];
            }

            if (i >= len)
            {
                return false;
            }

            var buN = body[i++];
            if (buN > BuBuf.Length || i + buN > len)
            {
                return false;
            }

            for (var a = 0; a < buN; a++)
            {
                BuBuf[a] = body[i++];
            }

            if (i >= len)
            {
                return false;
            }

            var chowN = body[i++];
            if (chowN > ChowBuf.Length || i + chowN > len)
            {
                return false;
            }

            for (var a = 0; a < chowN; a++)
            {
                ChowBuf[a] = body[i++];
            }

            look.ApplyTurn(phase, turn, pending, (flags & 4) != 0, (flags & 8) != 0, (flags & 16) != 0,
                (flags & 32) != 0, AnBuf, anN, BuBuf, buN, ChowBuf, chowN);
            return true;
        }

        public static int WriteDraw(byte tile, byte[] dest)
        {
            if (dest == null || dest.Length < 1)
            {
                return 0;
            }

            dest[0] = tile;
            return 1;
        }

        public static int WriteSettle(MjTable table, byte[] dest)
        {
            if (table == null || dest == null || dest.Length < 32)
            {
                return 0;
            }

            var i = 0;
            dest[i++] = (byte)(table.Winner + 1);
            dest[i++] = (byte)(table.DrawGame ? 1 : 0);
            dest[i++] = (byte)table.LastFan;
            dest[i++] = (byte)(table.LastFan >> 8);
            dest[i++] = (byte)(table.LastFan >> 16);
            dest[i++] = (byte)(table.LastFan >> 24);
            dest[i++] = (byte)table.LastTotal;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                WriteI16(dest, ref i, table.Score(s));
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                var n = table.HandCount(s);
                dest[i++] = (byte)n;
                for (var t = 0; t < n; t++)
                {
                    dest[i++] = table.HandAt(s, t);
                }
            }

            return i <= MaxBody ? i : 0;
        }

        public static bool ReadSettle(byte[] body, int len, MjLook look)
        {
            if (body == null || look == null || len < 16)
            {
                return false;
            }

            var i = 0;
            var winner = body[i++] - 1;
            var draw = body[i++] != 0;
            var fan = body[i] | (body[i + 1] << 8) | (body[i + 2] << 16) | (body[i + 3] << 24);
            i += 4;
            var total = body[i++];
            for (var s = 0; s < SeatScore.Length; s++)
            {
                SeatScore[s] = ReadI16(body, ref i);
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                if (i >= len)
                {
                    return false;
                }

                var n = body[i++];
                if (n > MjTile.DealerCount || i + n > len)
                {
                    return false;
                }

                SeatN[s] = n;
                for (var t = 0; t < n; t++)
                {
                    OpenBuf[s * MjTile.DealerCount + t] = body[i++];
                }
            }

            look.ApplySettle(winner, draw, fan, total, SeatScore, OpenBuf, SeatN);
            return true;
        }

        public static bool WriteSnap(MjLook look, byte[] head, out int headN, byte[] river, out int riverN)
        {
            headN = 0;
            riverN = 0;
            if (look == null || head == null || head.Length < 120)
            {
                return false;
            }

            var tiles = 0;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                tiles += look.RiverN[seat];
            }

            var parts = tiles > 0 ? 2 : 1;
            var i = 0;
            head[i++] = 0;
            head[i++] = (byte)parts;
            head[i++] = look.Phase;
            head[i++] = (byte)look.Turn;
            head[i++] = (byte)look.Dealer;
            head[i++] = (byte)look.WallLeft;
            head[i++] = look.Pending;
            head[i++] = (byte)(look.Winner + 1);
            var flags = 0;
            if (look.DrawGame)
            {
                flags |= 1;
            }

            if (look.JustDrew)
            {
                flags |= 2;
            }

            if (look.CanHu)
            {
                flags |= 4;
            }

            if (look.CanPong)
            {
                flags |= 8;
            }

            if (look.CanMing)
            {
                flags |= 16;
            }

            if (look.CanPass)
            {
                flags |= 32;
            }

            head[i++] = (byte)flags;
            head[i++] = (byte)look.LastFan;
            head[i++] = (byte)(look.LastFan >> 8);
            head[i++] = (byte)(look.LastFan >> 16);
            head[i++] = (byte)(look.LastFan >> 24);
            head[i++] = (byte)look.LastTotal;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                WriteI16(head, ref i, look.Score[s]);
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                head[i++] = (byte)look.HandCount[s];
            }

            head[i++] = (byte)look.MineCount;
            for (var t = 0; t < look.MineCount; t++)
            {
                head[i++] = look.Mine[t];
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                head[i++] = look.MeldN[s];
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                for (var m = 0; m < look.MeldN[s]; m++)
                {
                    head[i++] = look.MeldKind[s * 4 + m];
                    head[i++] = look.MeldTile[s * 4 + m];
                }
            }

            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                head[i++] = look.RiverN[s];
            }

            head[i++] = look.AnN;
            for (var a = 0; a < look.AnN; a++)
            {
                head[i++] = look.An[a];
            }

            head[i++] = look.BuN;
            for (var a = 0; a < look.BuN; a++)
            {
                head[i++] = look.Bu[a];
            }

            head[i++] = look.ChowN;
            for (var a = 0; a < look.ChowN; a++)
            {
                head[i++] = look.Chow[a];
            }

            if (i > MaxBody)
            {
                return false;
            }

            headN = i;
            if (parts == 1)
            {
                return true;
            }

            if (river == null || river.Length < 2 + tiles)
            {
                return false;
            }

            river[0] = 1;
            var r = 1;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                for (var t = 0; t < look.RiverN[s]; t++)
                {
                    river[r++] = look.River[s * MjLook.RiverMax + t];
                }
            }

            if (r > MaxBody)
            {
                return false;
            }

            riverN = r;
            return true;
        }

        /// <summary>包能来回，客人跟完一局和房主一致，断线只过或打出最后一张。</summary>
        public static string Verify()
        {
            var roster = CheckRoster();
            if (roster != null)
            {
                return roster;
            }

            var replay = CheckReplay();
            if (replay != null)
            {
                return replay;
            }

            var away = CheckTimeout();
            if (away != null)
            {
                return away;
            }

            return null;
        }

        private static string CheckRoster()
        {
            var kind = new byte[] { SeatHuman, SeatHuman, SeatAi, SeatEmpty };
            var ready = new byte[] { ReadyOn, ReadyOn, 0, 0 };
            var names = new[] { "房主", "东边", "电脑", "" };
            var faces = new[] { 1, 8, 3, 0 };
            var buf = new byte[MaxBody];
            var n = WriteRoster(1, kind, ready, faces, names, buf);
            var backKind = new byte[4];
            var backReady = new byte[4];
            var backFace = new int[4];
            var backNames = new string[4];
            string reject;
            if (!ReadRoster(buf, n, out var self, backKind, backReady, backFace, backNames, out reject) || self != 1)
            {
                return "名单";
            }

            if (backNames[1] != "东边" || backKind[2] != SeatAi || backFace[1] != 8)
            {
                return "名单内容";
            }

            n = WriteReject("已经开局", buf);
            if (ReadRoster(buf, n, out self, backKind, backReady, backFace, backNames, out reject) || reject != "已经开局")
            {
                return "拒绝";
            }

            return null;
        }

        private static string CheckReplay()
        {
            var table = new MjTable();
            if (!table.Begin(new RandomIndexRng(new Random(4))))
            {
                return "开局";
            }

            var guest = new MjLook();
            guest.Self = 2;
            var deal = new byte[MaxBody];
            var dealN = WriteDeal(table, 2, deal);
            if (dealN < 1 || dealN > MaxBody || !ReadDeal(deal, dealN, guest))
            {
                return "发牌包";
            }

            var seen = 0;
            var drew = false;
            var buf = new byte[MaxBody];
            var guard = 0;
            while (table.Phase != MjTable.PhaseOver && guard++ < 1200)
            {
                var seat = -1;
                for (var i = 0; i < MjTile.SeatCount; i++)
                {
                    if (table.Needs(i))
                    {
                        seat = i;
                        break;
                    }
                }

                if (seat < 0)
                {
                    return "无人应牌";
                }

                byte act;
                byte tile;
                if (!MjAi.Choose(table, seat, out act, out tile) || !table.Apply(seat, act, tile))
                {
                    return "电脑没走通";
                }

                var reason = Pump(table, guest, ref seen, ref drew, buf);
                if (reason != null)
                {
                    return reason;
                }
            }

            if (table.Phase != MjTable.PhaseOver)
            {
                return "没打完";
            }

            var tail = Pump(table, guest, ref seen, ref drew, buf);
            if (tail != null)
            {
                return tail;
            }

            if (!drew)
            {
                return "没有摸牌包";
            }

            var settleN = WriteSettle(table, buf);
            if (settleN < 1 || settleN > MaxBody || !ReadSettle(buf, settleN, guest))
            {
                return "结算包";
            }

            var host = new MjLook();
            host.Copy(table, 2, null);
            var diff = guest.Diff(host);
            if (diff != null)
            {
                return "跟局 " + diff;
            }

            byte[] head = new byte[MaxBody];
            byte[] river = new byte[MaxBody];
            int headN;
            int riverN;
            if (!WriteSnap(host, head, out headN, river, out riverN) || headN > MaxBody || riverN > MaxBody)
            {
                return "快照写";
            }

            var restored = new MjLook();
            restored.Self = 2;
            if (riverN > 0 && restored.ReadSnap(head, headN))
            {
                return "快照不该提前齐";
            }

            if (!restored.ReadSnap(head, headN) && riverN == 0)
            {
                return "快照读";
            }

            if (riverN > 0 && !restored.ReadSnap(river, riverN))
            {
                return "快照河";
            }

            diff = restored.Diff(host);
            if (diff != null)
            {
                return "快照 " + diff;
            }

            var sum = 0;
            for (var s = 0; s < MjTile.SeatCount; s++)
            {
                sum += table.Score(s);
            }

            if (sum != 0)
            {
                return "分不相抵";
            }

            return null;
        }

        private static string Pump(MjTable table, MjLook guest, ref int seen, ref bool drew, byte[] buf)
        {
            while (seen < table.EventCount)
            {
                var n = WriteEvent(table, seen, buf);
                if (n != 23 || n > MaxBody)
                {
                    return "事件长度";
                }

                var ev = table.EventAt(seen);
                if ((ev.Kind == MjTable.EvDraw || ev.Kind == MjTable.EvReplace) && buf[3] != 0)
                {
                    return "摸牌漏了";
                }

                if (!ReadEvent(buf, n, guest))
                {
                    return "事件读";
                }

                if ((ev.Kind == MjTable.EvDraw || ev.Kind == MjTable.EvReplace) && ev.Seat == guest.Self)
                {
                    var tile = table.HandAt(guest.Self, table.HandCount(guest.Self) - 1);
                    var drawN = WriteDraw(tile, buf);
                    guest.TakeDrawn(buf[0]);
                    if (drawN != 1)
                    {
                        return "摸牌包";
                    }

                    drew = true;
                }

                seen++;
            }

            var host = new MjLook();
            host.Copy(table, guest.Self, null);
            var turnN = WriteTurn(host, buf);
            if (turnN < 1 || !ReadTurn(buf, turnN, guest))
            {
                return "轮到你";
            }

            return guest.Diff(host);
        }

        private static string CheckTimeout()
        {
            var table = new MjTable();
            if (!table.Begin(new RandomIndexRng(new Random(8))))
            {
                return "托管开局";
            }

            byte act;
            byte tile;
            if (!Timeout(table, 0, out act, out tile) || act != MjTable.ActDiscard)
            {
                return "托管该打";
            }

            if (tile != table.HandAt(0, table.HandCount(0) - 1))
            {
                return "托管不该挑牌";
            }

            if (!table.Apply(0, act, tile))
            {
                return "托管出牌";
            }

            if (!Timeout(table, 1, out act, out tile) || act != MjTable.ActPass)
            {
                return "托管该过";
            }

            return null;
        }

        private static void WriteI16(byte[] dest, ref int i, int value)
        {
            if (value > 32767)
            {
                value = 32767;
            }

            if (value < -32768)
            {
                value = -32768;
            }

            dest[i++] = (byte)value;
            dest[i++] = (byte)(value >> 8);
        }

        private static int ReadI16(byte[] body, ref int i)
        {
            var value = (short)(body[i] | (body[i + 1] << 8));
            i += 2;
            return value;
        }
    }
}
