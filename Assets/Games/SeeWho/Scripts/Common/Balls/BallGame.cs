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
    /// 规则：底下一排是“能被吸到”的球，把车放出去只吸底排同色的，吸完上面的球往下落。
    /// 如果放出去的车一个都没吸到，这一次就白发了，所以要挑着放。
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
        /// 下落时临时存一列的颜色，避免每次分配
        /// </summary>
        private readonly List<int> mColumnBuffer = new List<int>();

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
        /// 下落：每列把剩下的球堆到底部。跑道格跳过，人不会停在跑道上。
        /// </summary>
        private void Drop()
        {
            for (var x = 0; x < Level.Width; x++)
            {
                mColumnBuffer.Clear();
                for (var y = 0; y < Level.Height; y++)
                {
                    if (Level.IsRoad(x, y))
                    {
                        continue;
                    }

                    var color = Cells[Level.Index(x, y)];
                    if (color >= 0)
                    {
                        mColumnBuffer.Add(color);
                    }
                }

                for (var y = 0; y < Level.Height; y++)
                {
                    if (!Level.IsRoad(x, y))
                    {
                        Cells[Level.Index(x, y)] = -1;
                    }
                }

                for (var i = 0; i < mColumnBuffer.Count; i++)
                {
                    Cells[Level.Index(x, Level.SlotY(x, i))] = mColumnBuffer[i];
                }
            }
        }

        /// <summary>
        /// 从掉落队列往每列顶部补人，补到没空位或者队列发完
        /// </summary>
        private void PullRefill()
        {
            if (Level.Refill == null || Level.Refill.Length == 0)
            {
                return;
            }

            var placed = true;
            while (placed && RefillIndex < Level.Refill.Length)
            {
                placed = false;

                for (var x = 0; x < Level.Width && RefillIndex < Level.Refill.Length; x++)
                {
                    var slot = FirstEmptySlot(x);
                    if (slot >= Level.SlotCount(x))
                    {
                        continue;
                    }

                    // 补在现有人的最上面一格；槽位跳过跑道格
                    Cells[Level.Index(x, Level.SlotY(x, slot))] = Level.Refill[RefillIndex];
                    RefillIndex++;
                    placed = true;
                }
            }
        }

        /// <summary>
        /// 某列从下往上第一个空槽。正常下落之后人总是占满前 N 个槽，就是 N。
        /// </summary>
        private int FirstEmptySlot(int x)
        {
            var slots = Level.SlotCount(x);
            for (var slot = 0; slot < slots; slot++)
            {
                if (Cells[Level.Index(x, Level.SlotY(x, slot))] < 0)
                {
                    return slot;
                }
            }

            return slots;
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
