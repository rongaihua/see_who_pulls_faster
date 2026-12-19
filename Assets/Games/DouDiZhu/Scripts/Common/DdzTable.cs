//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 一局牌。叫分、出牌、春天和计分都在这里，单机和房主共用
//---

using System;
using MyGame;

namespace DouDiZhu.Common
{

    /// <summary>三人一局。成功返回 null，不行就返回原因。</summary>
    public sealed class DdzTable
    {

        /// <summary>三个人。</summary>
        public const int Seats = 3;

        /// <summary>叫分。</summary>
        public const int PhaseBid = 0;

        /// <summary>出牌。</summary>
        public const int PhasePlay = 1;

        /// <summary>这局结束。</summary>
        public const int PhaseOver = 2;

        private readonly int[][] mHand = { new int[20], new int[20], new int[20] };

        private readonly int[] mCount = new int[Seats];

        private readonly int[] mBottom = new int[3];

        private readonly int[] mLast = new int[20];

        private readonly int[][] mShown = { new int[20], new int[20], new int[20] };

        private readonly int[] mShownCount = new int[Seats];

        private readonly bool[] mShownPass = new bool[Seats];

        private readonly int[] mSeen = new int[DdzCard.Ranks];

        private readonly int[] mDelta = new int[Seats];

        private Random mRandom;

        private int mFails;

        private int mSpoken;

        private int mLastCount;

        private DdzPattern mLastPat;

        private int mPasses;

        private bool mFarmerPlayed;

        private int mLandlordPlays;

        /// <summary>叫分、出牌，或已经结束。</summary>
        public int Phase { get; private set; }

        /// <summary>轮到谁。</summary>
        public int Turn { get; private set; }

        /// <summary>地主。还没定是 -1。</summary>
        public int Landlord { get; private set; } = -1;

        /// <summary>当前叫到的分。没人叫是 0。</summary>
        public int Bid { get; private set; }

        /// <summary>谁叫的这个分。没有是 -1。</summary>
        public int BidSeat { get; private set; } = -1;

        /// <summary>发牌次数。重发会加一，用来丢掉过期的操作。</summary>
        public int Epoch { get; private set; }

        /// <summary>已经打出的炸弹和王炸。</summary>
        public int Bombs { get; private set; }

        /// <summary>1 地主胜，2 农民胜，0 还没完。</summary>
        public int Winner { get; private set; }

        /// <summary>1 春天，2 反春天，0 没有。</summary>
        public int SpringKind { get; private set; }

        /// <summary>底牌已经翻开。</summary>
        public bool BottomOpen { get; private set; }

        /// <summary>上一手是谁。没有是 -1。</summary>
        public int LastSeat { get; private set; } = -1;

        /// <summary>上一手有几张。0 就是该你先出。</summary>
        public int LastCount => mLastCount;

        /// <summary>上一手的牌型。没有上一手时 Kind 是 0。</summary>
        public DdzPattern LastPattern => mLastCount == 0 ? default : mLastPat;

        /// <summary>用这个种子发牌，从座位 0 开始叫。</summary>
        public static DdzTable Start(int seed)
        {
            var table = new DdzTable();
            table.mRandom = new Random(seed);
            table.mFails = 0;
            table.Deal();
            return table;
        }

        /// <summary>摆一手现成的牌，给出牌和春天用。不重新发牌。</summary>
        public void Arrange(int[] seat0, int[] seat1, int[] seat2, int landlord, int bid, int turn)
        {
            mRandom = new Random(1);
            Put(0, seat0);
            Put(1, seat1);
            Put(2, seat2);
            Landlord = landlord;
            Bid = bid;
            BidSeat = landlord;
            Turn = turn;
            Phase = PhasePlay;
            BottomOpen = true;
            mBottom[0] = 0;
            mBottom[1] = 1;
            mBottom[2] = 2;
            Epoch = 1;
            Bombs = 0;
            Winner = 0;
            SpringKind = 0;
            mFails = 0;
            mSpoken = 3;
            mFarmerPlayed = false;
            mLandlordPlays = 0;
            ClearLast();
            ClearScores();
        }

        /// <summary>叫分。0 是不叫，1 到 3 必须比前面高。叫 3 分立刻当地主。</summary>
        public string BidAct(int seat, int score)
        {
            if (Phase != PhaseBid)
            {
                return "现在不是叫分";
            }

            if (seat != Turn)
            {
                return "还没轮到";
            }

            if (score < 0 || score > 3)
            {
                return "叫分不对";
            }

            if (score > 0 && score <= Bid)
            {
                return "叫分要比前面高";
            }

            if (score > 0)
            {
                Bid = score;
                BidSeat = seat;
            }

            if (score == 3)
            {
                CloseBid(seat, 3);
                return null;
            }

            mSpoken++;
            if (mSpoken < Seats)
            {
                Turn = (Turn + 1) % Seats;
                return null;
            }

            if (Bid == 0)
            {
                if (mFails >= 2)
                {
                    CloseBid(0, 1);
                    return null;
                }

                mFails++;
                Deal();
                return null;
            }

            CloseBid(BidSeat, Bid);
            return null;
        }

        /// <summary>出这些牌。先出时什么合法牌型都行，跟牌必须压得住。</summary>
        public string PlayAct(int seat, int[] cards, int count)
        {
            if (Phase != PhasePlay)
            {
                return "现在不能出牌";
            }

            if (seat != Turn)
            {
                return "还没轮到";
            }

            if (cards == null || count < 1)
            {
                return "先选牌";
            }

            if (!Holds(seat, cards, count))
            {
                return "没有这些牌";
            }

            if (!DdzPattern.TryParse(cards, count, out var pattern))
            {
                return "牌型不对";
            }

            if (mLastCount > 0 && !DdzPattern.Beats(pattern, mLastPat))
            {
                return "压不住";
            }

            Remove(seat, cards, count);
            if (pattern.Kind == DdzPattern.Bomb || pattern.Kind == DdzPattern.Rocket)
            {
                Bombs++;
            }

            if (seat == Landlord)
            {
                mLandlordPlays++;
            }
            else
            {
                mFarmerPlayed = true;
            }

            for (var i = 0; i < count; i++)
            {
                mSeen[DdzCard.Rank(cards[i])]++;
                mLast[i] = cards[i];
            }

            mLastCount = count;
            mLastPat = pattern;
            LastSeat = seat;
            mPasses = 0;
            RememberPlay(seat, cards, count);
            if (mCount[seat] == 0)
            {
                Finish(seat);
                return null;
            }

            Turn = (seat + 1) % Seats;
            return null;
        }

        /// <summary>不出。该你先出时不能不出。</summary>
        public string PassAct(int seat)
        {
            if (Phase != PhasePlay)
            {
                return "现在不能不出";
            }

            if (seat != Turn)
            {
                return "还没轮到";
            }

            if (mLastCount == 0)
            {
                return "先出不能不出";
            }

            mPasses++;
            RememberPass(seat);
            if (mPasses >= 2)
            {
                Turn = LastSeat;
                ClearLast();
                return null;
            }

            Turn = (seat + 1) % Seats;
            return null;
        }

        /// <summary>这个座位还剩几张。</summary>
        public int HandCount(int seat)
        {
            return mCount[seat];
        }

        /// <summary>抄这个座位的手牌。返回张数。</summary>
        public int CopyHand(int seat, int[] dest)
        {
            var n = mCount[seat];
            for (var i = 0; i < n; i++)
            {
                dest[i] = mHand[seat][i];
            }

            return n;
        }

        /// <summary>另外两家里张数更少的那家。</summary>
        public int OtherMin(int seat)
        {
            var min = 99;
            for (var i = 0; i < Seats; i++)
            {
                if (i == seat)
                {
                    continue;
                }

                if (mCount[i] < min)
                {
                    min = mCount[i];
                }
            }

            return min;
        }

        /// <summary>这一局这个座位的得分。没结束是 0。</summary>
        public int Delta(int seat)
        {
            return mDelta[seat];
        }

        /// <summary>这一档点数已经打出几张。</summary>
        public int Seen(int rank)
        {
            return mSeen[rank];
        }

        /// <summary>抄底牌。还没翻开就返回 0。</summary>
        public int CopyBottom(int[] dest)
        {
            if (!BottomOpen)
            {
                return 0;
            }

            dest[0] = mBottom[0];
            dest[1] = mBottom[1];
            dest[2] = mBottom[2];
            return 3;
        }

        /// <summary>抄上一手。返回张数。</summary>
        public int CopyLast(int[] dest)
        {
            for (var i = 0; i < mLastCount; i++)
            {
                dest[i] = mLast[i];
            }

            return mLastCount;
        }

        /// <summary>这一轮这一家亮出几张。不出或还没动是 0。</summary>
        public int ShownCount(int seat)
        {
            return seat >= 0 && seat < Seats ? mShownCount[seat] : 0;
        }

        /// <summary>这一轮这一家说过不出。</summary>
        public bool ShownPass(int seat)
        {
            return seat >= 0 && seat < Seats && mShownPass[seat];
        }

        /// <summary>抄这一轮这一家亮出的牌。返回张数。</summary>
        public int CopyShown(int seat, int[] dest)
        {
            if (seat < 0 || seat >= Seats)
            {
                return 0;
            }

            var n = mShownCount[seat];
            for (var i = 0; i < n; i++)
            {
                dest[i] = mShown[seat][i];
            }

            return n;
        }

        /// <summary>把公开局面和这个座位的手牌写进快照。名字由界面自己填。</summary>
        public void CopyTo(DdzSnapshot snap, int mySeat)
        {
            snap.Epoch = Epoch;
            snap.Phase = Phase;
            snap.Turn = Turn;
            snap.Landlord = Landlord;
            snap.Bid = Bid;
            snap.BidSeat = BidSeat;
            snap.BottomOpen = BottomOpen;
            for (var i = 0; i < 3; i++)
            {
                snap.Bottom[i] = BottomOpen ? mBottom[i] : 0;
                snap.HandCount[i] = mCount[i];
                snap.Delta[i] = mDelta[i];
            }

            snap.LastSeat = mLastCount == 0 ? -1 : LastSeat;
            snap.LastCount = CopyLast(snap.Last);
            for (var s = 0; s < Seats; s++)
            {
                snap.ShownPass[s] = mShownPass[s];
                snap.ShownCount[s] = CopyShown(s, snap.Shown[s]);
            }

            snap.Bombs = Bombs;
            snap.Winner = Winner;
            snap.Spring = SpringKind;
            snap.Redeals = mFails;
            for (var r = 0; r < DdzCard.Ranks; r++)
            {
                snap.Seen[r] = mSeen[r];
            }

            snap.MySeat = mySeat;
            if (mySeat >= 0 && mySeat < Seats)
            {
                snap.MineCount = CopyHand(mySeat, snap.Mine);
            }
        }

        private void Deal()
        {
            var deck = new int[DdzCard.Count];
            for (var i = 0; i < deck.Length; i++)
            {
                deck[i] = i;
            }

            Shuffle.FisherYates(deck, new RandomIndexRng(mRandom));
            for (var seat = 0; seat < Seats; seat++)
            {
                mCount[seat] = 17;
                for (var i = 0; i < 17; i++)
                {
                    mHand[seat][i] = deck[seat * 17 + i];
                }

                DdzCard.Sort(mHand[seat], 17);
            }

            mBottom[0] = deck[51];
            mBottom[1] = deck[52];
            mBottom[2] = deck[53];
            Epoch++;
            Phase = PhaseBid;
            Turn = 0;
            Landlord = -1;
            Bid = 0;
            BidSeat = -1;
            mSpoken = 0;
            BottomOpen = false;
            Bombs = 0;
            Winner = 0;
            SpringKind = 0;
            mFarmerPlayed = false;
            mLandlordPlays = 0;
            ClearLast();
            ClearScores();
        }

        private void CloseBid(int seat, int bid)
        {
            Landlord = seat;
            Bid = bid;
            BidSeat = seat;
            for (var i = 0; i < 3; i++)
            {
                mHand[seat][mCount[seat]++] = mBottom[i];
            }

            DdzCard.Sort(mHand[seat], mCount[seat]);
            BottomOpen = true;
            Phase = PhasePlay;
            Turn = seat;
            ClearLast();
            mFarmerPlayed = false;
            mLandlordPlays = 0;
            Bombs = 0;
        }

        private void Finish(int seat)
        {
            Phase = PhaseOver;
            var landlordWin = seat == Landlord;
            Winner = landlordWin ? 1 : 2;
            var spring = landlordWin && !mFarmerPlayed;
            var anti = !landlordWin && mLandlordPlays <= 1;
            SpringKind = spring ? 1 : anti ? 2 : 0;
            var mult = 1;
            for (var i = 0; i < Bombs; i++)
            {
                mult *= 2;
            }

            if (SpringKind != 0)
            {
                mult *= 2;
            }

            var point = Bid * mult;
            for (var i = 0; i < Seats; i++)
            {
                if (i == Landlord)
                {
                    mDelta[i] = landlordWin ? point * 2 : -point * 2;
                }
                else
                {
                    mDelta[i] = landlordWin ? -point : point;
                }
            }
        }

        private void Put(int seat, int[] cards)
        {
            mCount[seat] = cards.Length;
            for (var i = 0; i < cards.Length; i++)
            {
                mHand[seat][i] = cards[i];
            }

            DdzCard.Sort(mHand[seat], mCount[seat]);
        }

        private bool Holds(int seat, int[] cards, int count)
        {
            var left = new int[20];
            var n = mCount[seat];
            for (var i = 0; i < n; i++)
            {
                left[i] = mHand[seat][i];
            }

            for (var i = 0; i < count; i++)
            {
                var found = -1;
                for (var j = 0; j < n; j++)
                {
                    if (left[j] != cards[i])
                    {
                        continue;
                    }

                    found = j;
                    break;
                }

                if (found < 0)
                {
                    return false;
                }

                left[found] = left[n - 1];
                n--;
            }

            return true;
        }

        private void Remove(int seat, int[] cards, int count)
        {
            for (var i = 0; i < count; i++)
            {
                var n = mCount[seat];
                for (var j = 0; j < n; j++)
                {
                    if (mHand[seat][j] != cards[i])
                    {
                        continue;
                    }

                    mHand[seat][j] = mHand[seat][n - 1];
                    mCount[seat] = n - 1;
                    break;
                }
            }

            DdzCard.Sort(mHand[seat], mCount[seat]);
        }

        private void RememberPlay(int seat, int[] cards, int count)
        {
            mShownPass[seat] = false;
            mShownCount[seat] = count;
            for (var i = 0; i < count; i++)
            {
                mShown[seat][i] = cards[i];
            }

            DdzCard.Sort(mShown[seat], count);
        }

        private void RememberPass(int seat)
        {
            mShownPass[seat] = true;
            mShownCount[seat] = 0;
        }

        private void ClearShown()
        {
            for (var s = 0; s < Seats; s++)
            {
                mShownPass[s] = false;
                mShownCount[s] = 0;
            }
        }

        private void ClearLast()
        {
            mLastCount = 0;
            mLastPat = default;
            mPasses = 0;
            ClearShown();
        }

        private void ClearScores()
        {
            for (var i = 0; i < Seats; i++)
            {
                mDelta[i] = 0;
            }

            for (var r = 0; r < mSeen.Length; r++)
            {
                mSeen[r] = 0;
            }
        }
    }
}
