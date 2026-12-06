//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 洗牌和排序两个无限次道具（对应网页版 core.js 的 shuffle / sortQueue）
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace BusJam.Common
{
    /// <summary>洗牌、排序，以及保证洗牌后仍然可解的派单逻辑。</summary>
    public static class BusJamBoosters
    {
        private sealed class Live
        {
            public int Vid;
            public int Need;
        }

        /// <summary>
        /// 把还在停车场里的车按座位数分组，同组里互换颜色；再重排人流。
        /// 每个候选都会用求解器验证，保证洗完仍然能通关。
        /// </summary>
        public static bool Shuffle(BusJamState state, uint seed)
        {
            var rng = new BusJamRng(seed);
            var originalColors = (int[])state.Colors.Clone();
            var originalStreams = new int[2][];
            originalStreams[0] = (int[])state.Streams[0].Clone();
            originalStreams[1] = (int[])state.Streams[1].Clone();
            var originalRing = (int[])state.Ring.Clone();

            var groups = new Dictionary<int, List<int>>();
            for (var vid = 0; vid < state.InLot.Length; vid++)
            {
                if (!state.InLot[vid])
                {
                    continue;
                }

                var seats = state.SeatsOf(vid);
                if (!groups.TryGetValue(seats, out var list))
                {
                    list = new List<int>();
                    groups[seats] = list;
                }

                list.Add(vid);
            }

            var prefix0 = new List<int>();
            var prefix1 = new List<int>();
            for (var i = 0; i < state.Qi[0]; i++)
            {
                prefix0.Add(originalStreams[0][i]);
            }

            for (var i = 0; i < state.Qi[1]; i++)
            {
                prefix1.Add(originalStreams[1][i]);
            }

            void SetStreams(List<int>[] streams)
            {
                var s0 = new List<int>(prefix0);
                s0.AddRange(streams[0]);
                var s1 = new List<int>(prefix1);
                s1.AddRange(streams[1]);
                state.Streams = new[] { s0.ToArray(), s1.ToArray() };
            }

            bool TryIt(string mode, int slots)
            {
                state.Colors = (int[])originalColors.Clone();
                state.Ring = (int[])originalRing.Clone();

                foreach (var pair in groups)
                {
                    var ids = pair.Value;
                    var colors = new List<int>(ids.Count);
                    for (var i = 0; i < ids.Count; i++)
                    {
                        colors.Add(originalColors[ids[i]]);
                    }

                    ShuffleList(rng, colors);
                    for (var i = 0; i < ids.Count; i++)
                    {
                        state.Colors[ids[i]] = colors[i];
                    }
                }

                if (mode == "streams")
                {
                    var rest = new List<int>();
                    for (var i = state.Qi[0]; i < originalStreams[0].Length; i++)
                    {
                        rest.Add(originalStreams[0][i]);
                    }

                    for (var i = state.Qi[1]; i < originalStreams[1].Length; i++)
                    {
                        rest.Add(originalStreams[1][i]);
                    }

                    ShuffleList(rng, rest);
                    rest.Sort();
                    SetStreams(DealStreams(rest, rng));
                }
                else
                {
                    state.Streams = new[]
                    {
                        prefix0.ToArray(),
                        prefix1.ToArray(),
                    };

                    var seq = PlanSequence(state, rng, slots, 12, 24, 0f);
                    var cursor = 0;
                    for (var k = 0; k < BusJamConst.Capacity && cursor < seq.Count; k++)
                    {
                        if (state.Ring[k] >= 0)
                        {
                            state.Ring[k] = seq[cursor++];
                        }
                    }

                    var rest = seq.GetRange(cursor, seq.Count - cursor);
                    if (mode == "blocks")
                    {
                        SetStreams(DealStreams(rest, rng));
                    }
                    else
                    {
                        var streams = new[] { new List<int>(), new List<int>() };
                        var tod0 = rest.Count / BusJamConst.Row / 2 * BusJamConst.Row;
                        var tod1 = rest.Count - tod0;
                        for (var i = 0; i < rest.Count; i += BusJamConst.Row)
                        {
                            var arm = BusJamConst.MergeTurn(tod0 - streams[0].Count, tod1 - streams[1].Count);
                            for (var lane = 0; lane < BusJamConst.Row && i + lane < rest.Count; lane++)
                            {
                                streams[arm].Add(rest[i + lane]);
                            }
                        }

                        SetStreams(streams);
                    }
                }

                return BusJamSolver.Solve(state.Level, 30000, state).Solution != null;
            }

            var ok = false;
            for (var i = 0; i < 4 && !ok; i++)
            {
                ok = TryIt("streams", 0);
            }

            for (var i = 0; i < 12 && !ok; i++)
            {
                ok = TryIt("blocks", i < 6 ? 5 : 3);
            }

            for (var i = 0; i < 12 && !ok; i++)
            {
                ok = TryIt("exact", i < 4 ? 4 : 2);
            }

            if (!ok)
            {
                state.Colors = originalColors;
                state.Streams = originalStreams;
                state.Ring = originalRing;
            }

            state.Shuffles++;
            state.Boosters++;
            return ok;
        }

        /// <summary>
        /// 把人流里能上已停车的乘客挪到前面。只调整人流顺序，不动环和车。
        /// </summary>
        public static void SortQueue(BusJamState state)
        {
            var need = new Dictionary<int, int>();
            for (var k = 0; k < state.Parked.Length; k++)
            {
                var p = state.Parked[k];
                if (p == null || p.Full)
                {
                    continue;
                }

                var color = state.Colors[p.Vid];
                var missing = state.SeatsOf(p.Vid) - p.Filled;
                need[color] = need.TryGetValue(color, out var current) ? current + missing : missing;
            }

            for (var i = 0; i < state.Ring.Length; i++)
            {
                var c = state.Ring[i];
                if (c >= 0 && need.TryGetValue(c, out var current) && current > 0)
                {
                    need[c] = current - 1;
                }
            }

            for (var arm = 0; arm < 2; arm++)
            {
                var rest = new List<int>();
                for (var i = state.Qi[arm]; i < state.Streams[arm].Length; i++)
                {
                    rest.Add(state.Streams[arm][i]);
                }

                var front = new List<int>();
                var back = new List<int>();
                for (var i = 0; i < rest.Count; i += BusJamConst.Row)
                {
                    var color = rest[i];
                    if (need.TryGetValue(color, out var current) && current >= BusJamConst.Row)
                    {
                        for (var lane = 0; lane < BusJamConst.Row && i + lane < rest.Count; lane++)
                        {
                            front.Add(rest[i + lane]);
                        }

                        need[color] = current - BusJamConst.Row;
                    }
                    else
                    {
                        for (var lane = 0; lane < BusJamConst.Row && i + lane < rest.Count; lane++)
                        {
                            back.Add(rest[i + lane]);
                        }
                    }
                }

                var merged = new List<int>(state.Qi[arm] + front.Count + back.Count);
                for (var i = 0; i < state.Qi[arm]; i++)
                {
                    merged.Add(state.Streams[arm][i]);
                }

                merged.AddRange(front);
                merged.AddRange(back);
                state.Streams[arm] = merged.ToArray();
            }

            state.Sorts++;
            state.Boosters++;
        }

        /// <summary>人流里有没有乘客能上现在停着的车</summary>
        public static bool CanSort(BusJamState state)
        {
            var need = new HashSet<int>();
            for (var k = 0; k < state.Parked.Length; k++)
            {
                var p = state.Parked[k];
                if (p != null && !p.Full)
                {
                    need.Add(state.Colors[p.Vid]);
                }
            }

            for (var arm = 0; arm < 2; arm++)
            {
                for (var i = state.Qi[arm]; i < state.Streams[arm].Length; i++)
                {
                    if (need.Contains(state.Streams[arm][i]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 把还没服务的车的座位排成一条颜色序列，按这个顺序服务最多同时占 slots 个车位。
        /// focus 越大越倾向于只从已经上场的颜色里抽车，环上颜色会更集中。
        /// </summary>
        public static List<int> PlanSequence(BusJamState state, BusJamRng rng, int slots, int gmin, int gmax, float focus)
        {
            var level = state.Level;
            var lot = (bool[])state.InLot.Clone();
            var seq = new List<int>();
            var live = new List<Live>();

            for (var k = 0; k < state.Parked.Length; k++)
            {
                var p = state.Parked[k];
                if (p != null && !p.Full)
                {
                    live.Add(new Live { Vid = p.Vid, Need = state.SeatsOf(p.Vid) - p.Filled });
                }
            }

            void Emit(int color)
            {
                var need = 0;
                for (var i = 0; i < live.Count; i++)
                {
                    if (state.Colors[live[i].Vid] == color)
                    {
                        need += live[i].Need;
                    }
                }

                var target = rng.Range(gmin, gmax);
                var rows = (int)Math.Floor(target / (double)BusJamConst.Row + 0.5);
                var g = Math.Min(need, Math.Max(BusJamConst.Row, BusJamConst.Row * rows));
                for (var i = 0; i < g; i++)
                {
                    seq.Add(color);
                }

                var left = g;
                for (var i = 0; i < live.Count && left > 0; i++)
                {
                    var item = live[i];
                    if (state.Colors[item.Vid] != color)
                    {
                        continue;
                    }

                    var take = Math.Min(left, item.Need);
                    item.Need -= take;
                    left -= take;
                }

                for (var i = live.Count - 1; i >= 0; i--)
                {
                    if (live[i].Need == 0)
                    {
                        live.RemoveAt(i);
                    }
                }
            }

            while (live.Count > 0)
            {
                var pick = live[rng.Pick(live.Count)];
                Emit(state.Colors[pick.Vid]);
            }

            for (;;)
            {
                var lotLeft = false;
                for (var vid = 0; vid < lot.Length; vid++)
                {
                    if (lot[vid])
                    {
                        lotLeft = true;
                        break;
                    }
                }

                if (lotLeft && live.Count < slots)
                {
                    var free = BusJamRules.FreeVehicles(level, lot);
                    if (free.Count == 0)
                    {
                        throw new InvalidOperationException("layout deadlock");
                    }

                    var recent = new HashSet<int>();
                    for (var i = 0; i < live.Count; i++)
                    {
                        recent.Add(state.Colors[live[i].Vid]);
                    }

                    var start = Math.Max(0, seq.Count - 60);
                    for (var i = start; i < seq.Count; i++)
                    {
                        recent.Add(seq[i]);
                    }

                    var prefer = new List<int>();
                    if (focus > 0f && rng.Next() < focus)
                    {
                        for (var i = 0; i < free.Count; i++)
                        {
                            if (recent.Contains(state.Colors[free[i]]))
                            {
                                prefer.Add(free[i]);
                            }
                        }
                    }

                    var vid = prefer.Count > 0
                        ? prefer[rng.Pick(prefer.Count)]
                        : free[rng.Pick(free.Count)];
                    lot[vid] = false;
                    live.Add(new Live { Vid = vid, Need = level.Vehicles[vid].Seats });
                    continue;
                }

                if (live.Count == 0)
                {
                    break;
                }

                var next = rng.Next() < 0.55 ? live[0].Vid : live[rng.Pick(live.Count)].Vid;
                Emit(state.Colors[next]);
            }

            return seq;
        }

        /// <summary>把颜色序列按块交替分给两股人流</summary>
        public static List<int>[] DealStreams(List<int> seq, BusJamRng rng)
        {
            var blocks = new List<List<int>>();
            for (var i = 0; i < seq.Count; i++)
            {
                var color = seq[i];
                if (blocks.Count > 0)
                {
                    var last = blocks[blocks.Count - 1];
                    if (last[0] == color && last.Count < 24)
                    {
                        last.Add(color);
                        continue;
                    }
                }

                blocks.Add(new List<int> { color });
            }

            var streams = new[] { new List<int>(), new List<int>() };
            var arm = rng.Next() < 0.5 ? 0 : 1;
            for (var i = 0; i < blocks.Count; i++)
            {
                var block = blocks[i];
                streams[arm].AddRange(block);
                if (block.Count >= 12 || rng.Next() < 0.5)
                {
                    arm = 1 - arm;
                }
            }

            return streams;
        }

        /// <summary>Fisher-Yates，和网页版 shuffleArr 一样从后往前</summary>
        private static void ShuffleList(BusJamRng rng, List<int> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = rng.Pick(i + 1);
                var tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
