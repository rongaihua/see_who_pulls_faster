//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 在宏观模型上做深度优先搜索，找一串能通关的点车顺序
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace BusJam.Common
{
    /// <summary>求解结果</summary>
    public sealed class BusJamSolveResult
    {
        /// <summary>点车顺序，没解时是 null</summary>
        public List<int> Solution;

        /// <summary>搜了多少个节点</summary>
        public int Nodes;

        /// <summary>是不是节点预算用完了提前退出</summary>
        public bool Aborted;
    }

    /// <summary>
    /// 网页版求解器的移植。每次点车后环都会落到稳定状态，所以只要在宏观状态上搜就行。
    /// 关卡本身按“有解”生成，实际几乎不回溯，但洗牌和工具仍然靠它兜底。
    /// </summary>
    public static class BusJamSolver
    {
        /// <summary>
        /// 求解。startState 为空时从关卡初始状态开始。
        /// </summary>
        public static BusJamSolveResult Solve(BusJamLevel level, int maxNodes = 300000, BusJamState startState = null)
        {
            var start = startState != null
                ? BusJamMacroModel.ToMacro(startState)
                : BusJamMacroModel.ToMacro(new BusJamState(level));

            var seen = new HashSet<string>();
            var nodes = 0;
            var aborted = false;
            var path = new List<int>();

            var solution = Dfs(start, path);
            return new BusJamSolveResult
            {
                Solution = solution,
                Nodes = nodes,
                Aborted = aborted,
            };

            List<int> Dfs(BusJamMacro m, List<int> current)
            {
                if (BusJamMacroModel.Won(m))
                {
                    return new List<int>(current);
                }

                nodes++;
                if (nodes > maxNodes)
                {
                    aborted = true;
                    return null;
                }

                var key = BusJamMacroModel.Key(m);
                if (!seen.Add(key))
                {
                    return null;
                }

                if (BusJamMacroModel.FreeSpot(m) < 0)
                {
                    return null;
                }

                var free = BusJamMacroModel.FreeVehicles(m);
                if (free.Count == 0)
                {
                    return null;
                }

                var scores = new Dictionary<int, double>(free.Count);
                for (var i = 0; i < free.Count; i++)
                {
                    scores[free[i]] = BusJamMacroModel.Score(m, free[i]);
                }

                free.Sort((a, b) =>
                {
                    var byScore = scores[b].CompareTo(scores[a]);
                    return byScore != 0 ? byScore : a.CompareTo(b);
                });

                for (var i = 0; i < free.Count; i++)
                {
                    var vid = free[i];
                    var next = BusJamMacroModel.Clone(m);
                    if (!BusJamMacroModel.TryTap(next, vid))
                    {
                        continue;
                    }

                    current.Add(vid);
                    var found = Dfs(next, current);
                    if (found != null)
                    {
                        return found;
                    }

                    current.RemoveAt(current.Count - 1);
                    if (aborted)
                    {
                        return null;
                    }
                }

                return null;
            }
        }
    }
}
