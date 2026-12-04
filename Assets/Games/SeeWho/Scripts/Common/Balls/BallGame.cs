//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 球堆玩法的局面：吸球、下落、发车
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace SeeWho.Common.Balls
{
    /// <summary>
    /// 一局球堆游戏。
    /// 规则：车沿跑道把旁边同色的人拉走。人按离跑道的远近聚拢，跑道两边各走各的，不穿过路面。
    /// 没有跑道的老关卡仍然往盘底堆。
    /// </summary>
    public sealed class BallGame
    {
        /// <summary>
        /// 关卡数据
        /// </summary>
        public BallLevel Level { get; private set; }

        /// <summary>
        /// 当前盘面，和 Level.Cells 同构
        /// </summary>
        public int[] Cells { get; private set; }

        /// <summary>
        /// 每列车位上的车，下标 0 是最前面（能发的那辆）
        /// </summary>
        public List<BusCard>[] Stacks { get; private set; }

        /// <summary>
        /// 下一辆要补进车队的车
        /// </summary>
        public int DeckIndex { get; private set; }

        /// <summary>
        /// 已经发了几辆车
        /// </summary>
        public int Dispatched { get; private set; }

        /// <summary>
        /// 已经吸掉几个球
        /// </summary>
        public int Cleared { get; private set; }

        /// <summary>
        /// 掉落队列发到第几个了
        /// </summary>
        public int RefillIndex { get; private set; }

        /// <summary>
        /// 原作补位只进第 10 到第 30 列（40 列宽的盘），按当前盘宽折算
        /// </summary>
        private const int RefillColumnMin = 10;

        /// <summary>
        /// 原作补位列号的上界（含）
        /// </summary>
        private const int RefillColumnMax = 30;

        /// <summary>
        /// 原作盘面列数，用来把补位列号折到现在的宽度
        /// </summary>
        private const int RefillColumnSpan = 40;

        /// <summary>
        /// 造一局
        /// </summary>
        private BallGame()
        {
        }

        /// <summary>
        /// 按关卡摆好开局
        /// </summary>
        /// <param name="level">关卡</param>
        /// <returns>局面</returns>
        public static BallGame Create(BallLevel level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (!level.IsValid(out var error))
            {
                throw new ArgumentException("关卡数据不对：" + error, nameof(level));
            }

            var game = new BallGame
            {
                Level = level,
                Cells = (int[])level.Cells.Clone(),
                Stacks = new List<BusCard>[level.Columns],
                DeckIndex = 0,
            };

            for (var i = 0; i < level.Columns; i++)
            {
                game.Stacks[i] = new List<BusCard>(level.Visible);
            }

            // 先给每列发满可见的车
            for (var i = 0; i < level.Visible; i++)
            {
                for (var column = 0; column < level.Columns; column++)
                {
                    game.PushNextBus(column);
                }
            }

            // 开局就靠向跑道，后面每次取人走的是同一套
            level.Gather(game.Cells);
            return game;
        }

        /// <summary>
        /// 盘上还剩几个球（包括还没掉下来的）
        /// </summary>
        /// <returns>球数</returns>
        public int Remaining()
        {
            var count = 0;
            for (var i = 0; i < Cells.Length; i++)
            {
                if (Cells[i] >= 0)
                {
                    count++;
                }
            }

            var pending = Level.Refill != null ? Level.Refill.Length - RefillIndex : 0;
            return count + Math.Max(0, pending);
        }

        /// <summary>
        /// 某列最前面的车，没有返回空
        /// </summary>
        /// <param name="column">列</param>
        /// <returns>车</returns>
        public BusCard? Front(int column)
        {
            if (column < 0 || column >= Stacks.Length || Stacks[column].Count == 0)
            {
                return null;
            }

            return Stacks[column][0];
        }

        /// <summary>
        /// 这辆车放出去能吸到几个球
        /// </summary>
        /// <param name="column">列</param>
        /// <returns>能吸的数量</returns>
        public int PreviewAbsorb(int column)
        {
            var bus = Front(column);
            if (!bus.HasValue)
            {
                return 0;
            }

            var want = bus.Value.Color;
            var capacity = bus.Value.Capacity;
            var taken = 0;

            for (var i = 0; i < Cells.Length && taken < capacity; i++)
            {
                if (Cells[i] == want)
                {
                    taken++;
                }
            }

            return taken;
        }

        /// <summary>
        /// 发一辆车，返回吸到的球数。吸 0 个也算发车。
        /// </summary>
        /// <param name="column">列</param>
        /// <returns>吸到的球数，不合法返回 -1</returns>
        public int Dispatch(int column)
        {
            var bus = Front(column);
            if (!bus.HasValue)
            {
                return -1;
            }

            Stacks[column].RemoveAt(0);

            var absorbed = Absorb(bus.Value);
            Drop();
            PullRefill();

            Cleared += absorbed;
            Dispatched++;
            PushNextBus(column);

            return absorbed;
        }

        /// <summary>
        /// 把某列最前面的车发出去，但不吸人（新玩法：车在跑道上一边开一边拉人）
        /// </summary>
        /// <param name="column">列</param>
        /// <returns>发出去的车，没车返回空</returns>
        public BusCard? PopBus(int column)
        {
            if (column < 0 || column >= Stacks.Length || Stacks[column].Count == 0)
            {
                return null;
            }

            var bus = Stacks[column][0];
            Stacks[column].RemoveAt(0);
            Dispatched++;
            PushNextBus(column);
            return bus;
        }

        /// <summary>
        /// 把某个格子的人拉走一个，剩下的往下落，再从掉落队列补人
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>格子上有人并且拉走返回 true</returns>
        public bool Take(int x, int y)
        {
            if (x < 0 || x >= Level.Width || y < 0 || y >= Level.Height)
            {
                return false;
            }

            var index = Level.Index(x, y);
            if (Cells[index] < 0)
            {
                return false;
            }

            Cells[index] = -1;
            Drop();
            PullRefill();
            Cleared++;
            return true;
        }

        /// <summary>
        /// 通关：球盘空了
        /// </summary>
        public bool IsWin => Remaining() == 0;

        /// <summary>
        /// 没车了但还有球
        /// </summary>
        public bool IsStuck
        {
            get
            {
                if (IsWin)
                {
                    return false;
                }

                for (var i = 0; i < Stacks.Length; i++)
                {
                    if (Stacks[i].Count > 0)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// 吸球：从下往上找同色的，最多吸 capacity 个
        /// </summary>
        private int Absorb(BusCard bus)
        {
            var taken = 0;

            for (var y = 0; y < Level.Height && taken < bus.Capacity; y++)
            {
                for (var x = 0; x < Level.Width && taken < bus.Capacity; x++)
                {
                    var index = Level.Index(x, y);
                    if (Cells[index] == bus.Color)
                    {
                        Cells[index] = -1;
                        taken++;
                    }
                }
            }

            return taken;
        }

        /// <summary>
        /// 下落：每列的人靠向跑道。跑道把一列切开，上下两段各靠各的，不穿过路面。
        /// </summary>
        private void Drop()
        {
            Level.Gather(Cells);
        }

        /// <summary>
        /// 从掉落队列补人。有跑道时只补进原作那一段列（40 列里的 10 到 30），补在队伍末尾。
        /// </summary>
        private void PullRefill()
        {
            if (Level.Refill == null || Level.Refill.Length == 0 || RefillIndex >= Level.Refill.Length)
            {
                return;
            }

            if (Level.RoadDistance == null || Level.RoadDistance.Length != Level.CellCount)
            {
                Level.BuildRoadDistance();
            }

            var x0 = 0;
            var x1 = Level.Width - 1;
            if (Level.HasRoad)
            {
                x0 = Level.Width * RefillColumnMin / RefillColumnSpan;
                x1 = Level.Width * RefillColumnMax / RefillColumnSpan;
                if (x1 >= Level.Width)
                {
                    x1 = Level.Width - 1;
                }

                if (x0 > x1)
                {
                    x0 = 0;
                    x1 = Level.Width - 1;
                }
            }

            var placed = true;
            while (placed && RefillIndex < Level.Refill.Length)
            {
                placed = false;

                for (var x = x0; x <= x1 && RefillIndex < Level.Refill.Length; x++)
                {
                    var y = ClosestEmpty(x);
                    if (y < 0)
                    {
                        continue;
                    }

                    Cells[Level.Index(x, y)] = Level.Refill[RefillIndex];
                    RefillIndex++;
                    placed = true;
                }
            }
        }

        /// <summary>
        /// 这一列里离跑道最近的空格。聚拢之后它就在队伍末尾。
        /// </summary>
        /// <param name="x">列</param>
        /// <returns>行号，没有空格返回 -1</returns>
        private int ClosestEmpty(int x)
        {
            var bestY = -1;
            var bestDist = int.MaxValue;
            var distance = Level.RoadDistance;

            for (var y = 0; y < Level.Height; y++)
            {
                if (!Level.CanStand(x, y))
                {
                    continue;
                }

                var index = Level.Index(x, y);
                if (Cells[index] >= 0)
                {
                    continue;
                }

                var dist = distance[index];
                if (dist < bestDist || (dist == bestDist && y < bestY))
                {
                    bestDist = dist;
                    bestY = y;
                }
            }

            return bestY;
        }

        /// <summary>
        /// 往某列尾部补一辆车
        /// </summary>
        private void PushNextBus(int column)
        {
            if (DeckIndex >= Level.Deck.Length)
            {
                return;
            }

            if (Stacks[column].Count >= Level.Visible)
            {
                return;
            }

            Stacks[column].Add(Level.Deck[DeckIndex]);
            DeckIndex++;
        }
    }
}
