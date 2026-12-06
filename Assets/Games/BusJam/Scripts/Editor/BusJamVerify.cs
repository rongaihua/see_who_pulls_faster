//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 离线验证：36 关都能被求解器解出来，并且逐 tick 模拟能走到通关
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using BusJam.Client;
using BusJam.Common;
using UnityEditor;
using UnityEngine;

namespace BusJam.Editor
{
    /// <summary>
    /// 菜单：BusJam/自动验证全部关卡。也支持命令行：
    /// Unity.exe -batchMode -quit -projectPath &lt;工程&gt; -executeMethod BusJam.Editor.BusJamVerify.RunAll
    /// </summary>
    public static class BusJamVerify
    {
        [MenuItem("BusJam/自动验证全部关卡")]
        public static void RunAll()
        {
            var levels = BusJamLevelLoader.LoadAll();
            if (levels.Count == 0)
            {
                Debug.LogError("[BusJam] 没有读到关卡");
                Exit(1);
                return;
            }

            var failed = 0;
            var events = new List<BusJamEvent>(64);
            for (var i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                var result = BusJamSolver.Solve(level, 300000);
                if (result.Solution == null)
                {
                    Debug.LogError("[BusJam] 第 " + level.Number + " 关求解失败");
                    failed++;
                    continue;
                }

                var state = new BusJamState(level);
                Settle(state, events);
                var ok = true;
                for (var k = 0; k < result.Solution.Count && ok; k++)
                {
                    var tap = state.Tap(result.Solution[k], state.Tick + 4);
                    if (!tap.Ok)
                    {
                        Debug.LogError("[BusJam] 第 " + level.Number + " 关第 " + k + " 步点车失败：" +
                                       tap.Reason);
                        ok = false;
                        break;
                    }

                    Settle(state, events);
                }

                if (!ok || !state.IsWon())
                {
                    Debug.LogError("[BusJam] 第 " + level.Number + " 关模拟没有通关，剩余乘客 " + state.Waiting() +
                                   "，场上车 " + CountLeft(state));
                    failed++;
                }
                else
                {
                    Debug.Log("[BusJam] 第 " + level.Number + " 关 OK：车 " + level.Vehicles.Length +
                              "，求解 " + result.Solution.Count + " 步，节点 " + result.Nodes);
                }
            }

            Debug.Log("[BusJam] 验证完成：" + (levels.Count - failed) + "/" + levels.Count + " 关通过");
            Exit(failed == 0 ? 0 : 1);
        }

        private static void Settle(BusJamState state, List<BusJamEvent> events)
        {
            var quiet = 0;
            var ticks = 0;
            while (quiet < BusJamConst.Rows * 2 + BusJamConst.DepartTicks && ticks < 20000)
            {
                events.Clear();
                state.Step(events);
                ticks++;
                quiet = events.Count == 0 ? quiet + 1 : 0;
            }
        }

        private static int CountLeft(BusJamState state)
        {
            var count = 0;
            for (var i = 0; i < state.InLot.Length; i++)
            {
                if (state.InLot[i])
                {
                    count++;
                }
            }

            return count;
        }

        private static void Exit(int code)
        {
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(code);
            }
        }
    }
}
