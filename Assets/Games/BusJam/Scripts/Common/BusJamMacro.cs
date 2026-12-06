//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 求解器用的“宏观”模型：只保留颜色计数、人流和车位，能精确算出每次点车后环的落点
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;

namespace BusJam.Common
{
    /// <summary>求解器用的状态。环上只记每种颜色多少人，不记位置。</summary>
    public sealed class BusJamMacro
    {
        public BusJamLevel Level;
        public bool[] InLot;
        public int[] Colors;
        public int[] Cnt;
        public int[][] Streams;
        public int[] Qi;
        public BusJamParked[] Parked;
    }

    /// <summary>宏观模型的构造、落点计算和评分</summary>
    public static class BusJamMacroModel
    {
        /// <summary>从真实状态构造宏观状态，并直接算到稳定</summary>
        public static BusJamMacro ToMacro(BusJamState state)
        {
            var macro = new BusJamMacro
            {
                Level = state.Level,
                InLot = (bool[])state.InLot.Clone(),
                Colors = state.Colors,
                Cnt = new int[BusJamConst.ColorHex.Length],
                Streams = state.Streams,
                Qi = (int[])state.Qi.Clone(),
                Parked = new BusJamParked[state.Parked.Length],
            };

            for (var i = 0; i < state.Ring.Length; i++)
            {
                var c = state.Ring[i];
                if (c >= 0)
                {
                    macro.Cnt[c]++;
                }
            }

            for (var k = 0; k < state.Parked.Length; k++)
            {
                var p = state.Parked[k];
                macro.Parked[k] = p == null || p.Full ? null : new BusJamParked { Vid = p.Vid, Filled = p.Filled };
            }

            Settle(macro);
            return macro;
        }

        /// <summary>
        /// 一 tick 一 tick 走到不再变化。和逐 tick 模拟的落点一致（simcheck 验证过）。
        /// </summary>
        public static void Settle(BusJamMacro m)
        {
            for (;;)
            {
                var changed = false;

                for (var k = 0; k < m.Parked.Length; k++)
                {
                    var p = m.Parked[k];
                    if (p == null)
                    {
                        continue;
                    }

                    var color = m.Colors[p.Vid];
                    var seats = m.Level.Vehicles[p.Vid].Seats;
                    var take = Math.Min(seats - p.Filled, m.Cnt[color]);
                    if (take > 0)
                    {
                        m.Cnt[color] -= take;
                        p.Filled += take;
                        changed = true;
                    }

                    if (p.Filled >= seats)
                    {
                        m.Parked[k] = null;
                    }
                }

                var remaining = 0;
                for (var c = 0; c < m.Cnt.Length; c++)
                {
                    remaining += m.Cnt[c];
                }

                var gaps = BusJamConst.Capacity - remaining;
                while (gaps > 0)
                {
                    var arm = BusJamConst.MergeTurn(
                        m.Streams[0].Length - m.Qi[0],
                        m.Streams[1].Length - m.Qi[1]);
                    if (arm < 0 || gaps < BusJamConst.Row)
                    {
                        break;
                    }

                    for (var lane = 0; lane < BusJamConst.Row; lane++)
                    {
                        m.Cnt[m.Streams[arm][m.Qi[arm]]]++;
                        m.Qi[arm]++;
                        gaps--;
                    }

                    changed = true;
                }

                if (!changed)
                {
                    return;
                }
            }
        }

        /// <summary>宏观状态里的第一个空车位，没有返回 -1</summary>
        public static int FreeSpot(BusJamMacro m)
        {
            for (var k = 0; k < m.Parked.Length; k++)
            {
                if (m.Parked[k] == null)
                {
                    return k;
                }
            }

            return -1;
        }

        /// <summary>
        /// 在宏观状态上点一辆车。调用方负责保证车在停车场里、路是通的、还有空位。
        /// </summary>
        public static bool TryTap(BusJamMacro m, int vid)
        {
            if (vid < 0 || vid >= m.InLot.Length || !m.InLot[vid])
            {
                return false;
            }

            var spot = FreeSpot(m);
            if (spot < 0)
            {
                return false;
            }

            m.InLot[vid] = false;
            m.Parked[spot] = new BusJamParked { Vid = vid, Filled = 0 };
            Settle(m);
            return true;
        }

        /// <summary>宏观状态是否已经赢了</summary>
        public static bool Won(BusJamMacro m)
        {
            for (var i = 0; i < m.InLot.Length; i++)
            {
                if (m.InLot[i])
                {
                    return false;
                }
            }

            for (var k = 0; k < m.Parked.Length; k++)
            {
                if (m.Parked[k] != null)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>去重用的键</summary>
        public static string Key(BusJamMacro m)
        {
            var sb = new StringBuilder(64 + m.InLot.Length + m.Parked.Length * 8);
            for (var i = 0; i < m.InLot.Length; i++)
            {
                sb.Append(m.InLot[i] ? '1' : '0');
            }

            sb.Append('|').Append(m.Qi[0]).Append(',').Append(m.Qi[1]).Append('|');
            for (var k = 0; k < m.Parked.Length; k++)
            {
                var p = m.Parked[k];
                if (p == null)
                {
                    sb.Append("-, ");
                }
                else
                {
                    sb.Append(p.Vid).Append(':').Append(p.Filled).Append(',');
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// 现在把某辆车开出去看起来有多值：环上同色的人越多越好，人流里前 24 个同色的也算一点。
        /// </summary>
        public static double Score(BusJamMacro m, int vid)
        {
            var color = m.Colors[vid];
            var seats = m.Level.Vehicles[vid].Seats;
            var soon = 0;
            for (var arm = 0; arm < 2; arm++)
            {
                var end = Math.Min(m.Streams[arm].Length, m.Qi[arm] + 24);
                for (var i = m.Qi[arm]; i < end; i++)
                {
                    if (m.Streams[arm][i] == color)
                    {
                        soon++;
                    }
                }
            }

            return Math.Min(seats, m.Cnt[color]) * 4 + Math.Min(seats, soon) - seats * 0.05;
        }

        /// <summary>深拷贝一份，DFS 每个分支都要改</summary>
        public static BusJamMacro Clone(BusJamMacro m)
        {
            var copy = new BusJamMacro
            {
                Level = m.Level,
                InLot = (bool[])m.InLot.Clone(),
                Colors = m.Colors,
                Cnt = (int[])m.Cnt.Clone(),
                Streams = m.Streams,
                Qi = (int[])m.Qi.Clone(),
                Parked = new BusJamParked[m.Parked.Length],
            };
            for (var k = 0; k < m.Parked.Length; k++)
            {
                var p = m.Parked[k];
                copy.Parked[k] = p == null ? null : new BusJamParked { Vid = p.Vid, Filled = p.Filled };
            }

            return copy;
        }

        /// <summary>能开走的车</summary>
        public static List<int> FreeVehicles(BusJamMacro m)
        {
            return BusJamRules.FreeVehicles(m.Level, m.InLot);
        }
    }
}
