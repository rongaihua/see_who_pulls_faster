//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看 50 关的盘面规格。种子决定牌面，不另存一份布局
//---

namespace LianLianKan.Common
{

    /// <summary>
    /// 一关的规格。同一关每次发牌都从同一个种子窗口里取第一份摆得开的布局。
    /// </summary>
    public readonly struct LianKanLevel
    {

        /// <summary>从 0 开始。</summary>
        public readonly int Index;

        /// <summary>内盘列数。</summary>
        public readonly int Cols;

        /// <summary>内盘行数。</summary>
        public readonly int Rows;

        /// <summary>图案种类。</summary>
        public readonly int TypeCount;

        /// <summary>对数。每对两张。</summary>
        public readonly int PairCount;

        /// <summary>发牌种子。往后顺延的尝试仍由局面自己做。</summary>
        public readonly int Seed;

        /// <summary>
        /// 填一关的规格。
        /// </summary>
        public LianKanLevel(int index, int cols, int rows, int typeCount, int pairCount, int seed)
        {
            Index = index;
            Cols = cols;
            Rows = rows;
            TypeCount = typeCount;
            PairCount = pairCount;
            Seed = seed;
        }
    }

    /// <summary>
    /// 50 关。前松后紧：格子变大，图案变多，空位变少。
    /// 第 1–10 关 4×4、3 种、4–7 对；
    /// 第 11–20 关 5×4、4 种、7–11 对；
    /// 第 21–30 关 6×5、5 种、10–14 对；
    /// 第 31–40 关 6×6、6 种、12–16 对；
    /// 第 41–50 关 6×7、8 种、15–19 对。
    /// </summary>
    public static class LianKanLevels
    {

        /// <summary>关卡数。</summary>
        public const int Count = 50;

        /// <summary>
        /// 取一关。下标超出范围时夹到第一关或最后一关。
        /// </summary>
        public static LianKanLevel Get(int index)
        {
            if (index < 0)
            {
                index = 0;
            }
            else if (index >= Count)
            {
                index = Count - 1;
            }

            int cols;
            int rows;
            int types;
            int pairs;
            if (index < 10)
            {
                cols = 4;
                rows = 4;
                types = 3;
                pairs = 4 + index / 3;
            }
            else if (index < 20)
            {
                cols = 5;
                rows = 4;
                types = 4;
                pairs = 7 + (index - 10) / 2;
            }
            else if (index < 30)
            {
                cols = 6;
                rows = 5;
                types = 5;
                pairs = 10 + (index - 20) / 2;
            }
            else if (index < 40)
            {
                cols = 6;
                rows = 6;
                types = 6;
                pairs = 12 + (index - 30) / 2;
            }
            else
            {
                cols = 6;
                rows = 7;
                types = 8;
                pairs = 15 + (index - 40) / 2;
            }

            var cap = cols * rows * LianKanBoard.MaxStack / 2;
            if (pairs > cap)
            {
                pairs = cap;
            }

            if (types > LianKanBoard.MaxTypes)
            {
                types = LianKanBoard.MaxTypes;
            }

            return new LianKanLevel(index, cols, rows, types, pairs, 20261208 + index * 7919);
        }

        /// <summary>
        /// 从第一关验到最后一关。摆不开，或摆开后一步都走不了，返回那一关的下标。全过返回 -1。
        /// 用调用方的那一盘，不另建。
        /// </summary>
        public static int FirstFailure(LianKanBoard board)
        {
            for (var i = 0; i < Count; i++)
            {
                var level = Get(i);
                if (!board.Deal(level) || board.TileCount != level.PairCount * 2 || !board.HasMove())
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
