//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 一桌麻将。只认座位动作，校验后改局面，公开事件不含别人的手牌
//---

using MyGame;

namespace MaJiang.Common
{

    /// <summary>
    /// 公开的一步。摸牌和补牌的牌张不写在这里，只留在那一家手里。
    /// </summary>
    public struct MjEv
    {

        public byte Kind;

        public byte Seat;

        public byte From;

        public byte Tile;

        public byte Arg;
    }

    /// <summary>
    /// 四个人的一局。庄家首局是座位 0。谁胡谁庄，流局连庄，杠分当时结清，流局不退。
    /// 过胡、过碰记在各家身上，摸牌或补牌时解开。
    /// </summary>
    public sealed class MjTable
    {

        public const byte PhasePlay = 1;

        public const byte PhaseCall = 2;

        public const byte PhaseRob = 3;

        public const byte PhaseOver = 4;

        public const byte ActPass = 4;

        public const byte ActDiscard = 5;

        public const byte ActAnKong = 6;

        public const byte ActBuKong = 7;

        public const byte EvDiscard = 1;

        public const byte EvChow = 2;

        public const byte EvPong = 3;

        public const byte EvMing = 4;

        public const byte EvAn = 5;

        public const byte EvBu = 6;

        public const byte EvDraw = 7;

        public const byte EvReplace = 8;

        public const byte EvHu = 9;

        public const byte EvDrawGame = 10;

        private readonly MjWall mWall = new MjWall();

        private readonly MjPass[] mPass = new MjPass[MjTile.SeatCount];

        private readonly byte[] mHand = new byte[MjTile.SeatCount * MjTile.DealerCount];

        private readonly int[] mN = new int[MjTile.SeatCount];

        private readonly byte[] mMeldKind = new byte[MjTile.SeatCount * 4];

        private readonly byte[] mMeldTile = new byte[MjTile.SeatCount * 4];

        private readonly int[] mMeldN = new int[MjTile.SeatCount];

        private readonly int[] mScore = new int[MjTile.SeatCount];

        private readonly bool[] mIn = new bool[MjTile.SeatCount];

        private readonly byte[] mAct = new byte[MjTile.SeatCount];

        private readonly byte[] mArg = new byte[MjTile.SeatCount];

        private readonly MjEv[] mEv = new MjEv[192];

        private readonly byte[] mProbe = new byte[MjTile.DealerCount + 1];

        private readonly int[] mPickSeat = new int[3];

        private readonly byte[] mPickAct = new byte[3];

        private readonly byte[] mPickArg = new byte[3];

        private int mEventN;

        private byte mTile;

        private int mDrawKind;

        private byte mDrawTile;

        private bool mEmpty;

        private bool mRonBottom;

        /// <summary>还没结束时是 -1。流局也是 -1。</summary>
        public int Winner { get; private set; } = -1;

        public bool DrawGame { get; private set; }

        public byte Phase { get; private set; }

        public int Turn { get; private set; }

        public int Dealer { get; private set; }

        public int LastFan { get; private set; }

        public int LastTotal { get; private set; }

        public int EventCount => mEventN;

        /// <summary>这一轮待吃、碰、杠、胡的那一张。出牌阶段没有用。</summary>
        public byte Pending => mTile;

        /// <summary>牌墙还没摸的张数。</summary>
        public int WallLeft => mWall.Left;

        public MjTable()
        {
            for (var i = 0; i < mPass.Length; i++)
            {
                mPass[i] = new MjPass();
            }
        }

        /// <summary>洗牌开局。分数和庄家回到座位 0。</summary>
        public bool Begin<TRng>(TRng rng) where TRng : IIndexRng
        {
            for (var i = 0; i < mScore.Length; i++)
            {
                mScore[i] = 0;
            }

            Dealer = 0;
            mWall.Shuffle(rng);
            return Open();
        }

        /// <summary>用排好的牌墙开局。分数和庄家回到座位 0。</summary>
        public bool BeginLaid(byte[] order)
        {
            for (var i = 0; i < mScore.Length; i++)
            {
                mScore[i] = 0;
            }

            Dealer = 0;
            if (!mWall.Lay(order))
            {
                return false;
            }

            return Open();
        }

        /// <summary>下一局。沿用分数和庄家，重新洗牌。</summary>
        public bool Next<TRng>(TRng rng) where TRng : IIndexRng
        {
            if (Phase != PhaseOver)
            {
                return false;
            }

            mWall.Shuffle(rng);
            return Open();
        }

        /// <summary>下一局。沿用分数和庄家，换一副排好的牌墙。</summary>
        public bool NextLaid(byte[] order)
        {
            if (Phase != PhaseOver || !mWall.Lay(order))
            {
                return false;
            }

            return Open();
        }

        public int Score(int seat)
        {
            return mScore[seat];
        }

        public int HandCount(int seat)
        {
            return mN[seat];
        }

        public byte HandAt(int seat, int index)
        {
            return mHand[seat * MjTile.DealerCount + index];
        }

        public int MeldCount(int seat)
        {
            return mMeldN[seat];
        }

        public byte MeldKindAt(int seat, int index)
        {
            return mMeldKind[seat * 4 + index];
        }

        public byte MeldTileAt(int seat, int index)
        {
            return mMeldTile[seat * 4 + index];
        }

        public bool Needs(int seat)
        {
            if ((uint)seat >= MjTile.SeatCount)
            {
                return false;
            }

            if (Phase == PhasePlay)
            {
                return seat == Turn;
            }

            if (Phase == PhaseCall || Phase == PhaseRob)
            {
                return seat != Turn && !mIn[seat];
            }

            return false;
        }

        public bool HuBlocked(int seat, byte tile)
        {
            return mPass[seat].BlocksHu(tile);
        }

        /// <summary>这一手是摸进来的，或是庄家起手的十四张，才能自摸。吃碰之后只能出牌或杠。</summary>
        public bool CanSelfHu(int seat)
        {
            return Phase == PhasePlay && seat == Turn && mDrawKind != 0 && Wins(seat, false, 0);
        }

        public bool PongBlocked(int seat, byte tile)
        {
            return mPass[seat].BlocksPong(tile);
        }

        public MjEv EventAt(int index)
        {
            return mEv[index];
        }

        /// <summary>
        /// 座位请求一个动作。不合法就不改局面。
        /// 吃的 tile 是顺子最小的一张。弃牌、暗杠、补杠的 tile 是那张牌。
        /// </summary>
        public bool Apply(int seat, byte act, byte tile)
        {
            if ((uint)seat >= MjTile.SeatCount || Phase == PhaseOver || Phase == 0)
            {
                return false;
            }

            if (Phase == PhasePlay)
            {
                return Play(seat, act, tile);
            }

            return Answer(seat, act, tile);
        }

        private bool Open()
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                mN[seat] = 0;
                mMeldN[seat] = 0;
                mPass[seat].Drawn();
                mIn[seat] = false;
            }

            mEventN = 0;
            Winner = -1;
            DrawGame = false;
            LastFan = 0;
            LastTotal = 0;
            mDrawKind = 0;
            mRonBottom = false;
            if (!mWall.Deal(Dealer, mHand, mN))
            {
                return false;
            }

            mDrawKind = 1;
            Turn = Dealer;
            Phase = PhasePlay;
            return true;
        }

        private bool Play(int seat, byte act, byte tile)
        {
            if (seat != Turn)
            {
                return false;
            }

            if (act == ActDiscard)
            {
                return DoDiscard(seat, tile);
            }

            if (act == MjClaim.ActHu)
            {
                return DoSelfHu(seat);
            }

            if (act == ActAnKong)
            {
                return DoAn(seat, tile);
            }

            if (act == ActBuKong)
            {
                return DoBu(seat, tile);
            }

            return false;
        }

        private bool Answer(int seat, byte act, byte tile)
        {
            if (seat == Turn || mIn[seat])
            {
                return false;
            }

            if (Phase == PhaseRob && act != ActPass && act != MjClaim.ActHu)
            {
                return false;
            }

            if (act != ActPass && act != MjClaim.ActHu && act != MjClaim.ActPong && act != MjClaim.ActMingKong &&
                act != MjClaim.ActChow)
            {
                return false;
            }

            if (!CanAnswer(seat, act, tile))
            {
                return false;
            }

            mIn[seat] = true;
            mAct[seat] = act;
            mArg[seat] = tile;
            if (act == ActPass)
            {
                NotePass(seat);
            }

            if (Answered())
            {
                CloseCall();
            }

            return true;
        }

        private bool CanAnswer(int seat, byte act, byte tile)
        {
            if (act == ActPass)
            {
                return true;
            }

            if (act == MjClaim.ActHu)
            {
                return CouldHu(seat);
            }

            if (Phase != PhaseCall)
            {
                return false;
            }

            if (act == MjClaim.ActPong)
            {
                return CouldPong(seat);
            }

            if (act == MjClaim.ActMingKong)
            {
                return MjClaim.CanMingKong(Turn, seat, mTile, Hand(seat), mN[seat]);
            }

            if (act == MjClaim.ActChow)
            {
                return ChowFits(seat, tile);
            }

            return false;
        }

        private bool CouldHu(int seat)
        {
            return !mPass[seat].BlocksHu(mTile) && Wins(seat, true, mTile);
        }

        private bool CouldPong(int seat)
        {
            return !mPass[seat].BlocksPong(mTile) &&
                   MjClaim.CanPong(Turn, seat, mTile, Hand(seat), mN[seat]);
        }

        private void NotePass(int seat)
        {
            if (CouldHu(seat))
            {
                mPass[seat].PassHu(mTile);
            }

            if (Phase == PhaseCall && CouldPong(seat))
            {
                mPass[seat].PassPong(mTile);
            }
        }

        private bool Answered()
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (seat != Turn && !mIn[seat])
                {
                    return false;
                }
            }

            return true;
        }

        private void CloseCall()
        {
            var seats = mPickSeat;
            var acts = mPickAct;
            var args = mPickArg;
            var n = 0;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (seat == Turn || mAct[seat] == ActPass)
                {
                    continue;
                }

                seats[n] = seat;
                acts[n] = mAct[seat];
                args[n] = mArg[seat];
                n++;
            }

            var pick = n == 0 ? -1 : MjClaim.Resolve(Turn, seats, acts, n);
            if (pick < 0)
            {
                if (Phase == PhaseRob)
                {
                    if (!DrawWall(Turn, true))
                    {
                        DrawEnd();
                    }
                }
                else if (!DrawWall((Turn + 1) % MjTile.SeatCount, false))
                {
                    DrawEnd();
                }

                return;
            }

            var who = seats[pick];
            var act = acts[pick];
            if (act == MjClaim.ActHu)
            {
                Ron(who, Phase == PhaseRob);
                return;
            }

            if (act == MjClaim.ActPong)
            {
                Take(who, mTile, 2);
                AddMeld(who, MjClaim.MeldPong, mTile);
                Push(EvPong, who, Turn, mTile, 0);
                Sit(who);
                return;
            }

            if (act == MjClaim.ActChow)
            {
                byte a;
                byte b;
                ChowOthers(args[pick], mTile, out a, out b);
                Take(who, a, 1);
                Take(who, b, 1);
                AddMeld(who, MjClaim.MeldChow, args[pick]);
                Push(EvChow, who, Turn, mTile, args[pick]);
                Sit(who);
                return;
            }

            Take(who, mTile, 3);
            AddMeld(who, MjClaim.MeldMingKong, mTile);
            Pay(Turn, who, 2);
            Push(EvMing, who, Turn, mTile, 0);
            if (!DrawWall(who, true))
            {
                DrawEnd();
            }
        }

        private void Ron(int seat, bool rob)
        {
            if (rob)
            {
                RevertBu();
            }

            Add(seat, mTile);
            var way = 0;
            if (rob)
            {
                way |= MjFan.WayRob;
            }

            if (mRonBottom)
            {
                way |= MjFan.WayBottom;
            }

            FinishWin(seat, Turn, way, mTile);
        }

        private bool DoDiscard(int seat, byte tile)
        {
            if (Have(seat, tile) < 1)
            {
                return false;
            }

            Take(seat, tile, 1);
            mRonBottom = mDrawKind != 0 && mEmpty && tile == mDrawTile;
            mDrawKind = 0;
            Turn = seat;
            mTile = tile;
            Phase = PhaseCall;
            ClearIn();
            Push(EvDiscard, seat, seat, tile, 0);
            return true;
        }

        private bool DoSelfHu(int seat)
        {
            if (!CanSelfHu(seat))
            {
                return false;
            }

            var way = MjFan.WaySelf;
            if (mDrawKind == 2)
            {
                way |= MjFan.WayBlossom;
            }

            if (mDrawKind != 0 && mEmpty)
            {
                way |= MjFan.WayBottom;
            }

            var tile = mDrawKind != 0 ? mDrawTile : (byte)0;
            FinishWin(seat, seat, way, tile);
            return true;
        }

        private bool DoAn(int seat, byte tile)
        {
            if (!MjClaim.CanAnKong(tile, Hand(seat), mN[seat]))
            {
                return false;
            }

            Take(seat, tile, 4);
            AddMeld(seat, MjClaim.MeldAnKong, tile);
            PayOthers(seat, 2);
            Push(EvAn, seat, seat, tile, 0);
            if (!DrawWall(seat, true))
            {
                DrawEnd();
            }

            return true;
        }

        private bool DoBu(int seat, byte tile)
        {
            var at = FindPung(seat, tile);
            if (at < 0 || Have(seat, tile) < 1)
            {
                return false;
            }

            var bottom = mDrawKind != 0 && mEmpty && tile == mDrawTile;
            Take(seat, tile, 1);
            mMeldKind[at] = MjClaim.MeldBuKong;
            mDrawKind = 0;
            mRonBottom = bottom;
            Turn = seat;
            mTile = tile;
            PayOthers(seat, 1);
            Push(EvBu, seat, seat, tile, 0);
            Phase = PhaseRob;
            ClearIn();
            return true;
        }

        private void FinishWin(int seat, int from, int way, byte tile)
        {
            CopyProbe(seat);
            var mask = MjFan.Evaluate(mProbe, mN[seat], mMeldKind, mMeldTile, seat * 4, mMeldN[seat], way);
            var fan = MjFan.Total(mask);
            LastFan = mask;
            LastTotal = fan;
            if ((way & MjFan.WaySelf) != 0)
            {
                PayOthers(seat, fan);
            }
            else
            {
                Pay(from, seat, fan);
            }

            Winner = seat;
            Dealer = seat;
            DrawGame = false;
            Phase = PhaseOver;
            Push(EvHu, seat, from, tile, 0);
        }

        private bool DrawWall(int seat, bool replace)
        {
            byte tile;
            var ok = replace ? mWall.Replace(out tile) : mWall.Draw(out tile);
            if (!ok || !Add(seat, tile))
            {
                return false;
            }

            mPass[seat].Drawn();
            mDrawKind = replace ? 2 : 1;
            mDrawTile = tile;
            mEmpty = mWall.Left == 0;
            Turn = seat;
            Phase = PhasePlay;
            Push(replace ? EvReplace : EvDraw, seat, seat, 0, 0);
            return true;
        }

        private void DrawEnd()
        {
            DrawGame = true;
            Winner = -1;
            Phase = PhaseOver;
            Push(EvDrawGame, Turn, Turn, 0, 0);
        }

        private void Sit(int seat)
        {
            Turn = seat;
            Phase = PhasePlay;
            mDrawKind = 0;
        }

        private void RevertBu()
        {
            var at = Turn * 4;
            for (var i = 0; i < mMeldN[Turn]; i++)
            {
                if (mMeldKind[at + i] == MjClaim.MeldBuKong && mMeldTile[at + i] == mTile)
                {
                    mMeldKind[at + i] = MjClaim.MeldPong;
                }
            }
        }

        private bool Wins(int seat, bool extra, byte tile)
        {
            CopyProbe(seat);
            var n = mN[seat];
            if (extra)
            {
                mProbe[n] = tile;
                n++;
            }

            return MjWin.IsWin(mProbe, n, mMeldN[seat]);
        }

        private void CopyProbe(int seat)
        {
            var at = seat * MjTile.DealerCount;
            for (var i = 0; i < mN[seat]; i++)
            {
                mProbe[i] = mHand[at + i];
            }
        }

        private bool ChowFits(int seat, byte low)
        {
            if (!MjClaim.IsNext(Turn, seat) || !MjTile.IsSuit(low) || MjTile.Rank(low) > 6)
            {
                return false;
            }

            var hi = (byte)(low + 2);
            if (MjTile.Suit(hi) != MjTile.Suit(low))
            {
                return false;
            }

            if (mTile < low || mTile > hi)
            {
                return false;
            }

            byte a;
            byte b;
            ChowOthers(low, mTile, out a, out b);
            if (a == b)
            {
                return Have(seat, a) >= 2;
            }

            return Have(seat, a) >= 1 && Have(seat, b) >= 1;
        }

        private static void ChowOthers(byte low, byte tile, out byte a, out byte b)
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

        private int FindPung(int seat, byte tile)
        {
            var at = seat * 4;
            for (var i = 0; i < mMeldN[seat]; i++)
            {
                if (mMeldKind[at + i] == MjClaim.MeldPong && mMeldTile[at + i] == tile)
                {
                    return at + i;
                }
            }

            return -1;
        }

        private byte[] Hand(int seat)
        {
            CopyProbe(seat);
            return mProbe;
        }

        private int Have(int seat, byte tile)
        {
            var n = 0;
            var at = seat * MjTile.DealerCount;
            for (var i = 0; i < mN[seat]; i++)
            {
                if (mHand[at + i] == tile)
                {
                    n++;
                }
            }

            return n;
        }

        private bool Take(int seat, byte tile, int count)
        {
            if (Have(seat, tile) < count)
            {
                return false;
            }

            var at = seat * MjTile.DealerCount;
            var left = count;
            var write = 0;
            for (var i = 0; i < mN[seat]; i++)
            {
                if (left > 0 && mHand[at + i] == tile)
                {
                    left--;
                    continue;
                }

                mHand[at + write] = mHand[at + i];
                write++;
            }

            mN[seat] = write;
            return true;
        }

        private bool Add(int seat, byte tile)
        {
            if (mN[seat] >= MjTile.DealerCount)
            {
                return false;
            }

            mHand[seat * MjTile.DealerCount + mN[seat]] = tile;
            mN[seat]++;
            return true;
        }

        private void AddMeld(int seat, byte kind, byte tile)
        {
            var at = seat * 4 + mMeldN[seat];
            mMeldKind[at] = kind;
            mMeldTile[at] = tile;
            mMeldN[seat]++;
        }

        private void Pay(int from, int to, int amount)
        {
            mScore[from] -= amount;
            mScore[to] += amount;
        }

        private void PayOthers(int seat, int amount)
        {
            for (var i = 0; i < MjTile.SeatCount; i++)
            {
                if (i != seat)
                {
                    Pay(i, seat, amount);
                }
            }
        }

        private void ClearIn()
        {
            for (var i = 0; i < mIn.Length; i++)
            {
                mIn[i] = false;
            }
        }

        private void Push(byte kind, int seat, int from, byte tile, byte arg)
        {
            if (mEventN >= mEv.Length)
            {
                return;
            }

            mEv[mEventN].Kind = kind;
            mEv[mEventN].Seat = (byte)seat;
            mEv[mEventN].From = (byte)from;
            mEv[mEventN].Tile = tile;
            mEv[mEventN].Arg = arg;
            mEventN++;
        }
    }
}
