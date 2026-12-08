//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看局面：分层牌面、空位通路、死局和保证有解的洗牌
//---

using System;
using MyGame;

namespace LianLianKan.Common
{

    /// <summary>
    /// 一局连连看。格子上最多叠两张，只有最上面那张能点。
    /// 两张同图案，中间有一条最多拐两次、只走空位的通路，才能消去。
    /// 牌面由调用方持有。发牌按关卡种子重摆这一份；洗牌失败时还原的也是这一份。
    /// </summary>
    public sealed class LianKanBoard
    {

        /// <summary>内盘最多几列。关卡不会超过它，缓冲按这个分配一次。</summary>
        public const int MaxCols = 8;

        /// <summary>内盘最多几行。</summary>
        public const int MaxRows = 8;

        /// <summary>图案最多几种。</summary>
        public const int MaxTypes = 8;

        /// <summary>一格最多几张。</summary>
        public const int MaxStack = 2;

        private const int MaxCells = MaxCols * MaxRows;
        private const int SeedTries = 24;

        private readonly byte[] mStack = new byte[MaxCells * MaxStack];
        private readonly byte[] mCount = new byte[MaxCells];
        private readonly byte[] mSavedStack = new byte[MaxCells * MaxStack];
        private readonly byte[] mSavedCount = new byte[MaxCells];
        private readonly int[] mOrder = new int[MaxCells];
        private readonly int[] mOccupied = new int[MaxCells];
        private readonly int[] mEmpty = new int[MaxCells];
        private readonly byte[] mPairs = new byte[MaxCells * MaxStack / 2];
        private readonly int[] mXs = new int[MaxCells];
        private readonly int[] mYs = new int[MaxCells];
        private readonly byte[] mTops = new byte[MaxCells];
        private readonly int[] mTypeCounts = new int[MaxTypes + 1];

        private int mCols;
        private int mRows;
        private int mTypeCount;
        private int mTiles;
        private bool mOpened;

        /// <summary>这一局的列数。还没发牌是 0。</summary>
        public int Cols => mCols;

        /// <summary>这一局的行数。还没发牌是 0。</summary>
        public int Rows => mRows;

        /// <summary>这一局的图案种类。</summary>
        public int TypeCount => mTypeCount;

        /// <summary>还剩几张牌。</summary>
        public int TileCount => mTiles;

        /// <summary>这一局已经发出来，并且牌消完了。</summary>
        public bool IsWon => mOpened && mTiles == 0;

        /// <summary>这一格叠了几张。越界是 0。</summary>
        public int HeightAt(int x, int y)
        {
            if ((uint)x >= (uint)mCols || (uint)y >= (uint)mRows)
            {
                return 0;
            }

            return mCount[y * mCols + x];
        }

        /// <summary>最上面那张的图案。空格是 0。</summary>
        public byte Top(int x, int y)
        {
            var height = HeightAt(x, y);
            if (height == 0)
            {
                return 0;
            }

            return mStack[(y * mCols + x) * MaxStack + height - 1];
        }

        /// <summary>没通关，并且没有一对能消。</summary>
        public bool IsStuck()
        {
            return Deadlock.IsStuck(IsWon, HasMove());
        }

        /// <summary>还有没有能消的一对。</summary>
        public bool HasMove()
        {
            var count = CollectTops();
            for (var i = 0; i < count; i++)
            {
                for (var j = i + 1; j < count; j++)
                {
                    if (mTops[i] == mTops[j] && CanConnect(mXs[i], mYs[i], mXs[j], mYs[j]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 消去这两张最上面的牌。图案不同、没有通路、或点到空格，局面不动。
        /// </summary>
        public bool TryRemove(int x1, int y1, int x2, int y2)
        {
            var a = Top(x1, y1);
            var b = Top(x2, y2);
            if (a == 0 || a != b)
            {
                return false;
            }

            if (x1 == x2 && y1 == y2)
            {
                return false;
            }

            if (!CanConnect(x1, y1, x2, y2))
            {
                return false;
            }

            Pop(x1, y1);
            Pop(x2, y2);
            return true;
        }

        /// <summary>
        /// 按这一关的种子重摆这一盘。种子往后试几步，取第一份摆得开的。
        /// 摆不开时盘面是空的，也不算通关。
        /// </summary>
        public bool Deal(LianKanLevel level)
        {
            if (!Fits(level))
            {
                mCols = 0;
                mRows = 0;
                mTypeCount = 0;
                Clear();
                return false;
            }

            mCols = level.Cols;
            mRows = level.Rows;
            mTypeCount = level.TypeCount;
            for (var n = 0; n < SeedTries; n++)
            {
                if (Build(new Random(level.Seed + n), null, level.PairCount))
                {
                    return true;
                }
            }

            Clear();
            return false;
        }

        /// <summary>
        /// 把剩下的牌重新摆开，并且整局仍有解。摆不开就回到洗牌前。
        /// </summary>
        public bool Shuffle(Random random)
        {
            if (!mOpened || mTiles < 2 || (mTiles & 1) != 0)
            {
                return false;
            }

            Array.Copy(mStack, mSavedStack, mStack.Length);
            Array.Copy(mCount, mSavedCount, mCount.Length);
            var savedTiles = mTiles;
            var pairs = CollectPairs();
            for (var attempt = 0; attempt < SeedTries; attempt++)
            {
                if (Build(random, mPairs, pairs))
                {
                    return true;
                }
            }

            Array.Copy(mSavedStack, mStack, mStack.Length);
            Array.Copy(mSavedCount, mCount, mCount.Length);
            mTiles = savedTiles;
            mOpened = true;
            return false;
        }

        private static bool Fits(LianKanLevel level)
        {
            if (level.Cols < 2 || level.Rows < 2 || level.Cols > MaxCols || level.Rows > MaxRows)
            {
                return false;
            }

            if (level.TypeCount < 1 || level.TypeCount > MaxTypes || level.PairCount < 1)
            {
                return false;
            }

            return level.PairCount * 2 <= level.Cols * level.Rows * MaxStack;
        }

        private bool Build(Random random, byte[] pairs, int pairCount)
        {
            Clear();
            var rng = new RandomIndexRng(random);
            for (var i = 0; i < pairCount; i++)
            {
                var type = pairs == null ? (byte)(1 + i % mTypeCount) : pairs[i];
                if (!TryPlace(type, rng))
                {
                    return false;
                }
            }

            mOpened = mTiles == pairCount * 2;
            return mOpened;
        }

        private bool TryPlace(byte type, RandomIndexRng rng)
        {
            var cellCount = mCols * mRows;
            var occupied = 0;
            var empty = 0;
            for (var i = 0; i < cellCount; i++)
            {
                if (mCount[i] >= MaxStack)
                {
                    continue;
                }

                if (mCount[i] > 0)
                {
                    mOccupied[occupied++] = i;
                }
                else
                {
                    mEmpty[empty++] = i;
                }
            }

            MyGame.Shuffle.FisherYates(mOccupied, occupied, rng);
            MyGame.Shuffle.FisherYates(mEmpty, empty, rng);
            var total = 0;
            for (var i = 0; i < occupied; i++)
            {
                mOrder[total++] = mOccupied[i];
            }

            for (var i = 0; i < empty; i++)
            {
                mOrder[total++] = mEmpty[i];
            }

            for (var i = 0; i < total; i++)
            {
                var a = mOrder[i];
                var ax = a % mCols;
                var ay = a / mCols;
                for (var j = i + 1; j < total; j++)
                {
                    var b = mOrder[j];
                    var bx = b % mCols;
                    var by = b / mCols;
                    if (!CanConnect(ax, ay, bx, by))
                    {
                        continue;
                    }

                    Push(ax, ay, type);
                    Push(bx, by, type);
                    return true;
                }
            }

            return false;
        }

        private int CollectPairs()
        {
            Array.Clear(mTypeCounts, 0, mTypeCounts.Length);
            var cellCount = mCols * mRows;
            for (var i = 0; i < cellCount; i++)
            {
                var height = mCount[i];
                var at = i * MaxStack;
                for (var h = 0; h < height; h++)
                {
                    var type = mStack[at + h];
                    if (type > 0 && type <= mTypeCount)
                    {
                        mTypeCounts[type]++;
                    }
                }
            }

            var pairs = 0;
            for (var type = 1; type <= mTypeCount; type++)
            {
                while (mTypeCounts[type] >= 2 && pairs < mPairs.Length)
                {
                    mPairs[pairs++] = (byte)type;
                    mTypeCounts[type] -= 2;
                }
            }

            return pairs;
        }

        private int CollectTops()
        {
            var count = 0;
            for (var y = 0; y < mRows; y++)
            {
                for (var x = 0; x < mCols; x++)
                {
                    var type = Top(x, y);
                    if (type == 0)
                    {
                        continue;
                    }

                    mXs[count] = x;
                    mYs[count] = y;
                    mTops[count] = type;
                    count++;
                }
            }

            return count;
        }

        private bool CanConnect(int x1, int y1, int x2, int y2)
        {
            var ax = x1 + 1;
            var ay = y1 + 1;
            var bx = x2 + 1;
            var by = y2 + 1;
            if (ax == bx && ay == by)
            {
                return false;
            }

            if ((ax == bx || ay == by) && BetweenClear(ax, ay, bx, by))
            {
                return true;
            }

            if (OneCorner(ax, ay, bx, by))
            {
                return true;
            }

            var pathCols = mCols + 2;
            var pathRows = mRows + 2;
            for (var x = 0; x < pathCols; x++)
            {
                if (x == ax || !IsOpen(x, ay) || !BetweenClear(ax, ay, x, ay))
                {
                    continue;
                }

                if ((x == bx || ay == by) && BetweenClear(x, ay, bx, by))
                {
                    return true;
                }

                if (OneCorner(x, ay, bx, by))
                {
                    return true;
                }
            }

            for (var y = 0; y < pathRows; y++)
            {
                if (y == ay || !IsOpen(ax, y) || !BetweenClear(ax, ay, ax, y))
                {
                    continue;
                }

                if ((ax == bx || y == by) && BetweenClear(ax, y, bx, by))
                {
                    return true;
                }

                if (OneCorner(ax, y, bx, by))
                {
                    return true;
                }
            }

            return false;
        }

        private bool OneCorner(int ax, int ay, int bx, int by)
        {
            if (IsOpen(bx, ay) && BetweenClear(ax, ay, bx, ay) && BetweenClear(bx, ay, bx, by))
            {
                return true;
            }

            return IsOpen(ax, by) && BetweenClear(ax, ay, ax, by) && BetweenClear(ax, by, bx, by);
        }

        private bool BetweenClear(int x1, int y1, int x2, int y2)
        {
            if (x1 == x2 && y1 == y2)
            {
                return true;
            }

            if (x1 != x2 && y1 != y2)
            {
                return false;
            }

            if (x1 == x2)
            {
                var step = y2 > y1 ? 1 : -1;
                for (var y = y1 + step; y != y2; y += step)
                {
                    if (!IsOpen(x1, y))
                    {
                        return false;
                    }
                }

                return true;
            }

            var stepX = x2 > x1 ? 1 : -1;
            for (var x = x1 + stepX; x != x2; x += stepX)
            {
                if (!IsOpen(x, y1))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>通路坐标。边框永远是空的，内盘有牌就挡住。</summary>
        private bool IsOpen(int px, int py)
        {
            var pathCols = mCols + 2;
            var pathRows = mRows + 2;
            if ((uint)px >= (uint)pathCols || (uint)py >= (uint)pathRows)
            {
                return false;
            }

            if (px == 0 || py == 0 || px == pathCols - 1 || py == pathRows - 1)
            {
                return true;
            }

            return mCount[(py - 1) * mCols + (px - 1)] == 0;
        }

        private void Push(int x, int y, byte type)
        {
            var index = y * mCols + x;
            mStack[index * MaxStack + mCount[index]] = type;
            mCount[index]++;
            mTiles++;
        }

        private void Pop(int x, int y)
        {
            var index = y * mCols + x;
            if (mCount[index] == 0)
            {
                return;
            }

            mCount[index]--;
            mTiles--;
        }

        private void Clear()
        {
            Array.Clear(mCount, 0, mCount.Length);
            mTiles = 0;
            mOpened = false;
        }
    }
}
