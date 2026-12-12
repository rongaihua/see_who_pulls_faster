//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 136 张牌墙。洗牌、发牌、摸牌从墙头，杠从墙尾补
//---

using System;
using MyGame;

namespace MaJiang.Common
{

    /// <summary>
    /// 一副牌墙。洗牌写进自己的数组，手牌写进调用方的数组。
    /// 发牌从庄家起逆时针：四张发三轮，再各一张，庄家再拿一张。
    /// 之后摸牌从墙头往前，杠补从墙尾往回，两边碰头就没牌了。
    /// </summary>
    public sealed class MjWall
    {

        private readonly byte[] mTiles = new byte[MjTile.WallCount];

        /// <summary>下一张摸牌的下标。</summary>
        private int mLive;

        /// <summary>墙尾的后一格。杠补先减再拿。</summary>
        private int mDead = MjTile.WallCount;

        /// <summary>还没摸走、也没拿去补杠的张数。</summary>
        public int Left
        {
            get { return mDead - mLive; }
        }

        /// <summary>
        /// 排好 136 张再洗牌，墙头墙尾回到整副。
        /// </summary>
        /// <typeparam name="TRng">下标源。</typeparam>
        /// <param name="rng">调用方的随机数。</param>
        public void Shuffle<TRng>(TRng rng) where TRng : IIndexRng
        {
            Fill(mTiles);
            MyGame.Shuffle.FisherYates(mTiles, rng);
            mLive = 0;
            mDead = MjTile.WallCount;
        }

        /// <summary>
        /// 把调用方排好的 136 张直接当成牌墙。每种必须正好四张。
        /// </summary>
        /// <param name="order">长度 136，牌张编号。</param>
        /// <returns>张数对才换上，并且墙头墙尾回到整副。</returns>
        public bool Lay(byte[] order)
        {
            if (order == null || order.Length != MjTile.WallCount)
            {
                return false;
            }

            var seen = new int[MjTile.KindCount];
            for (var i = 0; i < order.Length; i++)
            {
                if (order[i] >= MjTile.KindCount)
                {
                    return false;
                }

                seen[order[i]]++;
            }

            for (var kind = 0; kind < seen.Length; kind++)
            {
                if (seen[kind] != MjTile.Copies)
                {
                    return false;
                }
            }

            for (var i = 0; i < order.Length; i++)
            {
                mTiles[i] = order[i];
            }

            mLive = 0;
            mDead = MjTile.WallCount;
            return true;
        }

        /// <summary>
        /// 发牌。只在刚洗完、还没摸的墙上做一次。
        /// </summary>
        /// <param name="dealer">庄家座位，0 到 3。</param>
        /// <param name="hands">四家手牌，每家从 seat×14 起，至少 4×14 格。</param>
        /// <param name="counts">每家张数，至少 4 格，由这里写入。</param>
        /// <returns>发出去了就是 true。座位或数组不对、或者已经发过，就是 false，墙不动。</returns>
        public bool Deal(int dealer, byte[] hands, int[] counts)
        {
            if ((uint)dealer >= MjTile.SeatCount || hands == null || counts == null)
            {
                return false;
            }

            if (hands.Length < MjTile.SeatCount * MjTile.DealerCount || counts.Length < MjTile.SeatCount)
            {
                return false;
            }

            if (mLive != 0 || mDead != MjTile.WallCount)
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                counts[seat] = 0;
            }

            for (var round = 0; round < 3; round++)
            {
                for (var step = 0; step < MjTile.SeatCount; step++)
                {
                    Give((dealer + step) % MjTile.SeatCount, 4, hands, counts);
                }
            }

            for (var step = 0; step < MjTile.SeatCount; step++)
            {
                Give((dealer + step) % MjTile.SeatCount, 1, hands, counts);
            }

            Give(dealer, 1, hands, counts);
            return true;
        }

        /// <summary>
        /// 从墙头摸一张。没牌了就是 false。
        /// </summary>
        /// <param name="tile">摸到的牌。没牌时是 0。</param>
        public bool Draw(out byte tile)
        {
            if (mLive >= mDead)
            {
                tile = 0;
                return false;
            }

            tile = mTiles[mLive];
            mLive++;
            return true;
        }

        /// <summary>
        /// 杠之后从墙尾补一张。没牌了就是 false。
        /// </summary>
        /// <param name="tile">补到的牌。没牌时是 0。</param>
        public bool Replace(out byte tile)
        {
            if (mLive >= mDead)
            {
                tile = 0;
                return false;
            }

            mDead--;
            tile = mTiles[mDead];
            return true;
        }

        /// <summary>
        /// 编号、张数、发牌顺序、墙头和墙尾。过了返回 null。
        /// </summary>
        public static string Verify()
        {
            var raw = new byte[MjTile.WallCount];
            Fill(raw);
            if (raw[0] != MjTile.Wan || raw[MjTile.WallCount - 1] != MjTile.White)
            {
                return "排好的牌墙两头不是一万和白板";
            }

            var seen = new int[MjTile.KindCount];
            for (var i = 0; i < raw.Length; i++)
            {
                if (raw[i] != i / MjTile.Copies)
                {
                    return "四种没有排在一起";
                }

                seen[raw[i]]++;
            }

            for (var kind = 0; kind < seen.Length; kind++)
            {
                if (seen[kind] != MjTile.Copies)
                {
                    return "有的牌不是四张";
                }
            }

            var first = new MjWall();
            var second = new MjWall();
            first.Shuffle(new RandomIndexRng(new Random(7)));
            second.Shuffle(new RandomIndexRng(new Random(7)));
            for (var i = 0; i < MjTile.WallCount; i++)
            {
                if (first.mTiles[i] != second.mTiles[i])
                {
                    return "同一颗种子洗出来不一样";
                }
            }

            CountKinds(first.mTiles, 0, MjTile.WallCount, seen);
            for (var kind = 0; kind < seen.Length; kind++)
            {
                if (seen[kind] != MjTile.Copies)
                {
                    return "洗完有的牌不是四张";
                }
            }

            var shortHands = new byte[4];
            var counts = new int[MjTile.SeatCount];
            if (first.Deal(4, shortHands, counts) || first.Left != MjTile.WallCount)
            {
                return "非法庄家仍然发了牌";
            }

            var hands = new byte[MjTile.SeatCount * MjTile.DealerCount];
            if (!first.Deal(0, hands, counts))
            {
                return "洗完发不出牌";
            }

            if (counts[0] != MjTile.DealerCount || counts[1] != MjTile.HandCount ||
                counts[2] != MjTile.HandCount || counts[3] != MjTile.HandCount)
            {
                return "起手张数不是庄家 14、闲家 13";
            }

            if (first.Left != MjTile.WallCount - (MjTile.HandCount * MjTile.SeatCount + 1))
            {
                return "发出去之后墙的张数不对";
            }

            for (var i = 0; i < 4; i++)
            {
                if (hands[i] != first.mTiles[i] || hands[MjTile.DealerCount + i] != first.mTiles[4 + i])
                {
                    return "头一轮没有从庄家起逆时针发四张";
                }
            }

            if (hands[12] != first.mTiles[48] || hands[MjTile.DealerCount + 12] != first.mTiles[49] ||
                hands[MjTile.DealerCount * 2 + 12] != first.mTiles[50] ||
                hands[MjTile.DealerCount * 3 + 12] != first.mTiles[51] ||
                hands[13] != first.mTiles[52])
            {
                return "单张和庄家最后一张没接在四轮后面";
            }

            if (first.Deal(0, hands, counts))
            {
                return "同一副墙发了两次";
            }

            byte drawn;
            if (!first.Draw(out drawn) || drawn != first.mTiles[53] || first.Left != 82)
            {
                return "摸牌不是墙头";
            }

            byte extra;
            if (!first.Replace(out extra) || extra != first.mTiles[MjTile.WallCount - 1] || first.Left != 81)
            {
                return "杠补不是墙尾";
            }

            var expect = 54;
            while (first.Left > 1)
            {
                if (!first.Draw(out drawn) || drawn != first.mTiles[expect])
                {
                    return "续摸离开了墙头";
                }

                expect++;
            }

            if (!first.Replace(out extra) || extra != first.mTiles[expect] || first.Left != 0 ||
                first.Draw(out drawn) || first.Replace(out extra))
            {
                return "最后一张补走之后墙没有停";
            }

            var shifted = new MjWall();
            shifted.Shuffle(new RandomIndexRng(new Random(3)));
            var other = new byte[MjTile.SeatCount * MjTile.DealerCount];
            var otherCounts = new int[MjTile.SeatCount];
            if (!shifted.Deal(2, other, otherCounts))
            {
                return "换庄发不出牌";
            }

            if (otherCounts[2] != MjTile.DealerCount || otherCounts[0] != MjTile.HandCount ||
                otherCounts[1] != MjTile.HandCount || otherCounts[3] != MjTile.HandCount)
            {
                return "换庄之后不是庄家 14 张";
            }

            for (var i = 0; i < 4; i++)
            {
                if (other[2 * MjTile.DealerCount + i] != shifted.mTiles[i])
                {
                    return "换庄后头四张没发给新庄家";
                }
            }

            CountKinds(shifted.mTiles, shifted.mLive, shifted.mDead, seen);
            AddHands(other, otherCounts, seen);
            for (var kind = 0; kind < MjTile.KindCount; kind++)
            {
                if (seen[kind] != MjTile.Copies)
                {
                    return "手牌加牌墙不是每种四张";
                }
            }

            return null;
        }

        private static void Fill(byte[] tiles)
        {
            var index = 0;
            for (var kind = 0; kind < MjTile.KindCount; kind++)
            {
                for (var copy = 0; copy < MjTile.Copies; copy++)
                {
                    tiles[index] = (byte)kind;
                    index++;
                }
            }
        }

        private void Give(int seat, int count, byte[] hands, int[] counts)
        {
            var at = seat * MjTile.DealerCount + counts[seat];
            for (var i = 0; i < count; i++)
            {
                hands[at + i] = mTiles[mLive];
                mLive++;
            }

            counts[seat] += count;
        }

        private static void CountKinds(byte[] tiles, int from, int to, int[] seen)
        {
            for (var kind = 0; kind < seen.Length; kind++)
            {
                seen[kind] = 0;
            }

            for (var i = from; i < to; i++)
            {
                seen[tiles[i]]++;
            }
        }

        private static void AddHands(byte[] hands, int[] counts, int[] seen)
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                var at = seat * MjTile.DealerCount;
                for (var i = 0; i < counts[seat]; i++)
                {
                    seen[hands[at + i]]++;
                }
            }
        }
    }
}
