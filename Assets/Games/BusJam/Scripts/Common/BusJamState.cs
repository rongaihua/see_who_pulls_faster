//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 一局游戏的状态和逐 tick 规则（对应网页版 core.js 的 state / step）
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using MyGame;

namespace BusJam.Common
{
    /// <summary>停在某个车位上的车</summary>
    public sealed class BusJamParked
    {
        /// <summary>车辆下标</summary>
        public int Vid;

        /// <summary>已经上车的乘客数</summary>
        public int Filled;

        /// <summary>从第几 tick 开始可以上客</summary>
        public int Ready;

        /// <summary>是否满员</summary>
        public bool Full;

        /// <summary>满员后第几 tick 腾出车位</summary>
        public int FreeAt;
    }

    /// <summary>规则层产生的事件，表现层拿去播动画</summary>
    public enum BusJamEventType
    {
        Exit,
        Board,
        Depart,
        Merge,
        Freed,
    }

    /// <summary>一个规则事件</summary>
    public struct BusJamEvent
    {
        public BusJamEventType Type;
        public int Vid;
        public int Spot;
        public int Slot;
        public int Color;
        public int Lane;
        public int Filled;
        public int Arm;
        public int Index;
    }

    /// <summary>点车的结果</summary>
    public sealed class BusJamTapResult
    {
        public bool Ok;
        public string Reason;
        public int Blocker = -1;
        public readonly List<BusJamEvent> Events = new List<BusJamEvent>();
    }

    /// <summary>撤销用的快照</summary>
    public sealed class BusJamSnapshot
    {
        public bool[] InLot;
        public int[] Colors;
        public int[] Ring;
        public int Rot;
        public int[][] Streams;
        public int[] Qi;
        public BusJamParked[] Parked;
        public int Moves;
    }

    /// <summary>
    /// 一局的状态。规则和网页版一致：环每 tick 走一行，整行 4 人一起上车，两股人流按队列长短轮流汇入。
    /// </summary>
    public sealed class BusJamState
    {
        /// <summary>关卡静态数据</summary>
        public BusJamLevel Level { get; private set; }

        /// <summary>车辆是否还在停车场</summary>
        public bool[] InLot;

        /// <summary>车辆当前颜色（洗牌会改）</summary>
        public int[] Colors;

        /// <summary>环上 200 个位置，-1 空</summary>
        public int[] Ring;

        /// <summary>环转了几行</summary>
        public int Rot;

        /// <summary>当前 tick</summary>
        public int Tick;

        /// <summary>两股人流剩余的人</summary>
        public int[][] Streams;

        /// <summary>两股人流已经汇入多少</summary>
        public int[] Qi;

        /// <summary>8 个车位</summary>
        public BusJamParked[] Parked;

        public int Moves;
        public int Boosters;
        public int Shuffles;
        public int Sorts;
        public int Undos;
        public int Boards;
        public int Merges;

        /// <summary>卡死判定用的颜色表，避免每个 tick 分配</summary>
        private readonly bool[] mStuckNeed = new bool[BusJamConst.ColorHex.Length];

        public BusJamState(BusJamLevel level)
        {
            Level = level;
            var count = level.Vehicles.Length;
            InLot = new bool[count];
            Colors = new int[count];
            for (var i = 0; i < count; i++)
            {
                InLot[i] = true;
                Colors[i] = level.Vehicles[i].Color;
            }

            Ring = (int[])level.Ring.Clone();
            Streams = new int[2][];
            Streams[0] = (int[])level.Streams[0].Clone();
            Streams[1] = (int[])level.Streams[1].Clone();
            Qi = new int[2];
            Parked = new BusJamParked[BusJamConst.Spots];
        }

        /// <summary>环上有几个人</summary>
        public int RingCount()
        {
            var n = 0;
            for (var i = 0; i < Ring.Length; i++)
            {
                if (Ring[i] >= 0)
                {
                    n++;
                }
            }

            return n;
        }

        /// <summary>第 a 股人流还剩几个人</summary>
        public int StreamLeft(int arm)
        {
            return QueueCursor.Remaining(Qi[arm], Streams[arm].Length);
        }

        /// <summary>环上 + 两股人流一共还有多少人</summary>
        public int Waiting()
        {
            return RingCount() + StreamLeft(0) + StreamLeft(1);
        }

        /// <summary>车辆座位数</summary>
        public int SeatsOf(int vid)
        {
            return Level.Vehicles[vid].Seats;
        }

        /// <summary>当前的空车位，没了返回 -1</summary>
        public int FreeSpot()
        {
            return GridLanding.FirstNull(Parked, Parked.Length);
        }

        /// <summary>车头前方第一个挡路的格子，-1 表示畅通</summary>
        public int FirstBlocker(int vid, int[] grid = null)
        {
            return BusJamRules.FirstBlocker(Level, InLot, vid, grid);
        }

        /// <summary>当前能开走的车</summary>
        public List<int> FreeVehicles()
        {
            return BusJamRules.FreeVehicles(Level, InLot);
        }

        /// <summary>点一辆车：开到最左边的空位，从 ready 这一 tick 开始上客</summary>
        public BusJamTapResult Tap(int vid, int ready = -1)
        {
            var result = new BusJamTapResult();
            if (vid < 0 || vid >= InLot.Length || !InLot[vid])
            {
                result.Reason = "gone";
                return result;
            }

            var blocker = FirstBlocker(vid);
            if (blocker != -1)
            {
                result.Reason = "blocked";
                result.Blocker = blocker;
                return result;
            }

            var spot = FreeSpot();
            if (spot < 0)
            {
                result.Reason = "full";
                return result;
            }

            InLot[vid] = false;
            Parked[spot] = new BusJamParked
            {
                Vid = vid,
                Filled = 0,
                Ready = ready < 0 ? Tick : ready,
            };
            Moves++;
            result.Ok = true;
            result.Events.Add(new BusJamEvent { Type = BusJamEventType.Exit, Vid = vid, Spot = spot });
            return result;
        }

        /// <summary>走一个 tick</summary>
        public void Step(List<BusJamEvent> events)
        {
            Tick++;
            Rot = (Rot + 1) % BusJamConst.Rows;

            // 满员车到点离场，腾出车位
            for (var k = 0; k < Parked.Length; k++)
            {
                var p = Parked[k];
                if (p != null && p.Full && Tick >= p.FreeAt)
                {
                    Parked[k] = null;
                    events.Add(new BusJamEvent { Type = BusJamEventType.Freed, Spot = k });
                }
            }

            // 环上的整行经过车位时上车
            for (var k = 0; k < Parked.Length; k++)
            {
                var p = Parked[k];
                if (p == null || p.Full || Tick < p.Ready)
                {
                    continue;
                }

                var color = Colors[p.Vid];
                var seats = SeatsOf(p.Vid);
                if (seats - p.Filled < BusJamConst.Row)
                {
                    continue;
                }

                var r = ((BusJamConst.BoardCell[k] - Rot) % BusJamConst.Rows + BusJamConst.Rows) % BusJamConst.Rows;
                var all = true;
                for (var lane = 0; lane < BusJamConst.Lanes; lane++)
                {
                    if (Ring[r * BusJamConst.Lanes + lane] != color)
                    {
                        all = false;
                        break;
                    }
                }

                if (!all)
                {
                    continue;
                }

                p.Filled += BusJamConst.Row;
                Boards += BusJamConst.Row;
                for (var lane = 0; lane < BusJamConst.Lanes; lane++)
                {
                    var slot = r * BusJamConst.Lanes + lane;
                    Ring[slot] = -1;
                    events.Add(new BusJamEvent
                    {
                        Type = BusJamEventType.Board,
                        Spot = k,
                        Vid = p.Vid,
                        Slot = slot,
                        Color = color,
                        Lane = lane,
                        Filled = p.Filled,
                    });
                }

                if (p.Filled >= seats)
                {
                    p.Full = true;
                    p.FreeAt = Tick + BusJamConst.DepartTicks;
                    events.Add(new BusJamEvent { Type = BusJamEventType.Depart, Vid = p.Vid, Spot = k });
                }
            }

            // 空行经过汇入点时，从人流里补一整行
            for (var index = 0; index < 2; index++)
            {
                var arm = index == 0 ? 1 : 0;
                var r = ((BusJamConst.JoinCell[arm] - Rot) % BusJamConst.Rows + BusJamConst.Rows) % BusJamConst.Rows;
                var empty = true;
                for (var lane = 0; lane < BusJamConst.Lanes; lane++)
                {
                    if (Ring[r * BusJamConst.Lanes + lane] != -1)
                    {
                        empty = false;
                        break;
                    }
                }

                if (!empty || BusJamConst.MergeTurn(StreamLeft(0), StreamLeft(1)) != arm)
                {
                    continue;
                }

                for (var lane = 0; lane < BusJamConst.Lanes; lane++)
                {
                    var slot = r * BusJamConst.Lanes + lane;
                    var taken = QueueCursor.Advance(ref Qi[arm]);
                    var color = Streams[arm][taken];
                    Ring[slot] = color;
                    events.Add(new BusJamEvent
                    {
                        Type = BusJamEventType.Merge,
                        Arm = arm,
                        Index = taken,
                        Slot = slot,
                        Color = color,
                    });
                    Merges++;
                }
            }
        }

        /// <summary>是否通关：停车场空、车位空、没有等待的乘客</summary>
        public bool IsWon()
        {
            for (var i = 0; i < InLot.Length; i++)
            {
                if (InLot[i])
                {
                    return false;
                }
            }

            for (var k = 0; k < Parked.Length; k++)
            {
                if (Parked[k] != null)
                {
                    return false;
                }
            }

            return Waiting() == 0;
        }

        /// <summary>
        /// 是否卡死：8 个车位都被还没满的车占着，环上没人能上任何一辆，也没有人能再进环。
        /// </summary>
        public bool IsStuck()
        {
            if (IsWon())
            {
                return false;
            }

            return Deadlock.IsStuck(false, HasProgress());
        }

        /// <summary>
        /// 车位还没被未满的车占满，或者环上、人流里还有人能上去。
        /// </summary>
        private bool HasProgress()
        {
            for (var i = 0; i < mStuckNeed.Length; i++)
            {
                mStuckNeed[i] = false;
            }

            for (var k = 0; k < Parked.Length; k++)
            {
                var p = Parked[k];
                if (p == null || p.Full)
                {
                    return true;
                }

                mStuckNeed[Colors[p.Vid]] = true;
            }

            for (var i = 0; i < Ring.Length; i++)
            {
                var c = Ring[i];
                if (c >= 0 && c < mStuckNeed.Length && mStuckNeed[c])
                {
                    return true;
                }
            }

            return RingCount() < BusJamConst.Capacity && (StreamLeft(0) > 0 || StreamLeft(1) > 0);
        }

        /// <summary>撤销用快照</summary>
        public BusJamSnapshot Snapshot()
        {
            var snap = new BusJamSnapshot
            {
                InLot = (bool[])InLot.Clone(),
                Colors = (int[])Colors.Clone(),
                Ring = (int[])Ring.Clone(),
                Rot = Rot,
                Qi = (int[])Qi.Clone(),
                Moves = Moves,
            };
            snap.Streams = new int[2][];
            snap.Streams[0] = (int[])Streams[0].Clone();
            snap.Streams[1] = (int[])Streams[1].Clone();
            snap.Parked = new BusJamParked[Parked.Length];
            for (var k = 0; k < Parked.Length; k++)
            {
                var p = Parked[k];
                snap.Parked[k] = p == null || p.Full
                    ? null
                    : new BusJamParked { Vid = p.Vid, Filled = p.Filled };
            }

            return snap;
        }

        /// <summary>
        /// 恢复快照。环的旋转保留当前值，只把乘客放回原来那几个格子里，避免画面跳一下。
        /// </summary>
        public void Restore(BusJamSnapshot snap)
        {
            InLot = (bool[])snap.InLot.Clone();
            Colors = (int[])snap.Colors.Clone();
            Streams = new int[2][];
            Streams[0] = (int[])snap.Streams[0].Clone();
            Streams[1] = (int[])snap.Streams[1].Clone();
            Qi = (int[])snap.Qi.Clone();

            var shift = ((Rot - snap.Rot) % BusJamConst.Rows + BusJamConst.Rows) % BusJamConst.Rows;
            var ring = new int[BusJamConst.Capacity];
            for (var i = 0; i < ring.Length; i++)
            {
                ring[i] = -1;
            }

            for (var r = 0; r < BusJamConst.Rows; r++)
            {
                for (var lane = 0; lane < BusJamConst.Lanes; lane++)
                {
                    ring[r * BusJamConst.Lanes + lane] =
                        snap.Ring[((r + shift) % BusJamConst.Rows) * BusJamConst.Lanes + lane];
                }
            }

            Ring = ring;
            Parked = new BusJamParked[snap.Parked.Length];
            for (var k = 0; k < snap.Parked.Length; k++)
            {
                var p = snap.Parked[k];
                Parked[k] = p == null
                    ? null
                    : new BusJamParked { Vid = p.Vid, Filled = p.Filled, Ready = 0, Full = false, FreeAt = 0 };
            }

            Moves = snap.Moves;
        }

        /// <summary>一个格子的下标，越界返回 -1</summary>
        public int CellIndex(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Level.W || y >= Level.H)
            {
                return -1;
            }

            return y * Level.W + x;
        }
    }
}
