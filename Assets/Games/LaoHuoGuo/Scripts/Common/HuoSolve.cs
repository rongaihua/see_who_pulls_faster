//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊按同一套点菜规则看这一关能不能过
//---

using System.Collections.Generic;

namespace LaoHuoGuo.Common
{

    /// <summary>不用道具，只点盘子。</summary>
    public static class HuoSolve
    {

        private const int NodeCap = 12000;

        /// <summary>按当前最高分一直点，看能不能过。打开游戏时用这一条，不走整棵搜索。</summary>
        public static bool GreedyClear(HuoLevel level, HuoBoard scratch)
        {
            if (scratch == null || !scratch.Load(level))
            {
                return false;
            }

            var guard = 0;
            while (!scratch.Won && !scratch.Lost && guard < 256)
            {
                var best = -1;
                var bestScore = -1;
                for (var i = 0; i < scratch.PlateCount; i++)
                {
                    if (scratch.PlateSize(i) <= 0)
                    {
                        continue;
                    }

                    var score = Score(scratch, i);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = i;
                    }
                }

                if (best < 0 || scratch.ClickPlate(best) == HuoClickResult.None)
                {
                    return false;
                }

                guard++;
            }

            return scratch.Won;
        }

        /// <summary>能过就返回一条点盘子的顺序。</summary>
        public static bool CanClear(HuoLevel level, HuoBoard scratch, List<int> path)
        {
            if (path != null)
            {
                path.Clear();
            }

            if (scratch == null || !scratch.Load(level))
            {
                return false;
            }

            var seen = new HashSet<ulong>();
            var nodes = 0;
            return Search(scratch, seen, path, ref nodes);
        }

        private static bool Search(HuoBoard board, HashSet<ulong> seen, List<int> path, ref int nodes)
        {
            if (board.Won)
            {
                return true;
            }

            if (board.Lost || nodes >= NodeCap)
            {
                return false;
            }

            var hash = Hash(board);
            if (!seen.Add(hash))
            {
                return false;
            }

            nodes++;
            var order = new int[board.PlateCount];
            var score = new int[board.PlateCount];
            var n = 0;
            for (var i = 0; i < board.PlateCount; i++)
            {
                if (board.PlateSize(i) <= 0)
                {
                    continue;
                }

                order[n] = i;
                score[n] = Score(board, i);
                n++;
            }

            for (var i = 0; i < n; i++)
            {
                var best = i;
                for (var k = i + 1; k < n; k++)
                {
                    if (score[k] > score[best])
                    {
                        best = k;
                    }
                }

                var t = order[i];
                order[i] = order[best];
                order[best] = t;
                var s = score[i];
                score[i] = score[best];
                score[best] = s;
            }

            for (var i = 0; i < n; i++)
            {
                var next = board.Clone();
                var result = next.ClickPlate(order[i]);
                if (result == HuoClickResult.None)
                {
                    continue;
                }

                if (path != null)
                {
                    path.Add(order[i]);
                }

                if (Search(next, seen, path, ref nodes))
                {
                    return true;
                }

                if (path != null && path.Count > 0)
                {
                    path.RemoveAt(path.Count - 1);
                }
            }

            return false;
        }

        private static int Score(HuoBoard board, int plate)
        {
            var food = board.PlateTop(plate);
            for (var i = 0; i < board.OrderCount; i++)
            {
                if (board.OrderVisible(i) && board.OrderFood(i) == food)
                {
                    return 30 + board.OrderLeft(i);
                }
            }

            if (board.PlateSize(plate) == 1)
            {
                return 8;
            }

            return 1;
        }

        private static ulong Hash(HuoBoard board)
        {
            ulong h = 1469598103934665603UL;
            h = Mix(h, (ulong)board.HoleUsed);
            h = Mix(h, (ulong)board.DoneOrders);
            h = Mix(h, (ulong)board.SlotCount);
            for (var i = 0; i < board.HoleUsed; i++)
            {
                h = Mix(h, (ulong)board.HoleFood(i));
            }

            for (var i = 0; i < board.OrderCount; i++)
            {
                h = Mix(h, (ulong)board.OrderLeft(i));
            }

            for (var p = 0; p < board.PlateCount; p++)
            {
                h = Mix(h, (ulong)board.PlateSize(p));
                for (var i = 0; i < board.PlateSize(p); i++)
                {
                    h = Mix(h, (ulong)board.PlateFood(p, i));
                }
            }

            return h;
        }

        private static ulong Mix(ulong h, ulong v)
        {
            h ^= v + 0x9e3779b97f4a7c15UL;
            h *= 1099511628211UL;
            return h;
        }
    }
}
