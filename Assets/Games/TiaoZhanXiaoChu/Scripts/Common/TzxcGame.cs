//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》玩法状态：盒子队列、车位、退格、吸尘器、洗牌
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Tzxc.Common
{
    /// <summary>
    /// 一只盒子（颜色 + 剩余能消掉的像素数）。
    /// </summary>
    public sealed class TzxcBox
    {
        public int Id;
        public byte Color;
        public int Capacity;
        public int InitialCapacity;
        public bool Hidden;
        public bool Normal;
        public byte LinkGroup;
        public int Column;
        public int Row;
        public bool OnLand;
        public int Slot = -1;
        public bool Released;
    }

    /// <summary>
    /// 一次放置：盒子飞到哪个车位。
    /// </summary>
    public struct TzxcPlacement
    {
        public TzxcBox Box;
        public int Slot;
    }

    /// <summary>
    /// 一局游戏的状态。视图层负责把状态画出来。
    /// </summary>
    public sealed class TzxcGame
    {
        /// <summary>车位总数（下排 5 个 + 上排 4 个，上排中间是洞）</summary>
        public const int SlotCount = 9;

        /// <summary>复活清掉的是下排中间到右边这三格（2、3、4）上的罐子。</summary>
        public static readonly int[] ReviveSlots = { 2, 3, 4 };

        /// <summary>
        /// 画面上连成一排的车位。下排 5 格是一排，上排被中间的洞分成左右两段。
        /// 联动只在同一排里腾位置，不跨洞挪。
        /// </summary>
        private static readonly int[][] SlotLines =
        {
            new[] { 0, 1, 2, 3, 4 },
            new[] { 5, 6 },
            new[] { 7, 8 }
        };

        /// <summary>车位在屏幕上的横向位置（0..1）</summary>
        // 车位中心投到相框开口上的横向比例，和 MainPage 的 land 坐标一致
        private static readonly float[] SlotXNorm =
        {
            0f, 0.24f, 0.50f, 0.77f, 1f,
            0f, 0.24f, 0.77f, 1f
        };

        public readonly TzxcLevel Level;
        public readonly TzxcBoard Board;
        public readonly List<TzxcBox>[] Queue;
        public readonly TzxcBox[] Slots = new TzxcBox[SlotCount];
        public readonly bool[] Unlocked = new bool[SlotCount];

        private readonly List<TzxcBox> mAll = new List<TzxcBox>();
        private int mNextId;

        /// <summary>
        /// 按关卡把队列建好，并打开下排 5 个车位。
        /// </summary>
        public TzxcGame(TzxcLevel level)
        {
            Level = level;
            Board = new TzxcBoard(level);
            Queue = new List<TzxcBox>[level.Columns.Length];
            for (var c = 0; c < level.Columns.Length; c++)
            {
                Queue[c] = new List<TzxcBox>();
                var defs = level.Columns[c];
                for (var r = 0; r < defs.Length; r++)
                {
                    var def = defs[r];
                    var box = new TzxcBox
                    {
                        Id = mNextId++,
                        Color = def.Color,
                        Capacity = def.Capacity,
                        InitialCapacity = def.Capacity,
                        Hidden = def.Hidden,
                        Normal = def.Normal,
                        LinkGroup = def.LinkGroup,
                        Column = c,
                        Row = r
                    };
                    Queue[c].Add(box);
                    mAll.Add(box);
                }
            }

            for (var i = 0; i < 5; i++)
            {
                Unlocked[i] = true;
            }
        }

        public int Width => Level.Width;
        public int Height => Level.Height;
        public int Remaining => Board.Remaining;
        public int TotalBricks => Level.TotalBricks;
        public bool IsWon => Board.Remaining <= 0;

        /// <summary>
        /// 车位对应的盘面入口列。
        /// </summary>
        public int SlotColumn(int slot)
        {
            var column = SlotXNorm[slot] * (Width - 1);
            return column < 0 ? 0 : (column > Width - 1 ? Width - 1 : (int)Math.Round(column));
        }

        /// <summary>
        /// 第一只没被占用的已解锁车位。
        /// </summary>
        public int FirstFreeSlot()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                if (Unlocked[i] && Slots[i] == null)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 已解锁且空着的车位数。
        /// </summary>
        public int FreeSlotCount()
        {
            var count = 0;
            for (var i = 0; i < SlotCount; i++)
            {
                if (Unlocked[i] && Slots[i] == null)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 这一列的队首。列越界或空列返回空。
        /// </summary>
        public TzxcBox Front(int column)
        {
            return column >= 0 && column < Queue.Length && Queue[column].Count > 0 ? Queue[column][0] : null;
        }

        public IReadOnlyList<TzxcBox> AllBoxes => mAll;

        /// <summary>
        /// 联动伙伴：同列的下一行，或者另一列的第一行。
        /// </summary>
        public TzxcBox FindLinkedPartner(TzxcBox box)
        {
            if (box == null || box.LinkGroup == 0)
            {
                return null;
            }

            for (var c = 0; c < Queue.Length; c++)
            {
                var column = Queue[c];
                for (var i = 0; i < column.Count; i++)
                {
                    var candidate = column[i];
                    if (candidate == box || candidate.Released || candidate.OnLand || candidate.LinkGroup != box.LinkGroup)
                    {
                        continue;
                    }

                    if (candidate.Column == box.Column && candidate.Row == box.Row + 1)
                    {
                        return candidate;
                    }

                    if (box.Row == 0 && candidate.Row == 0)
                    {
                        return candidate;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 点队列里的盒子：落到车位。联动盒子要同一排里两个空位，不挨着就先把空位前面的罐子往前挪。
        /// </summary>
        public List<TzxcPlacement> PlaceBox(TzxcBox box)
        {
            if (box == null || box.Released || box.OnLand || box.Row != 0)
            {
                return null;
            }

            if (box.Hidden)
            {
                box.Hidden = false;
            }

            var partner = FindLinkedPartner(box);
            if (box.LinkGroup != 0 && partner == null)
            {
                return null;
            }

            if (partner != null)
            {
                if (partner.Row > 1)
                {
                    return null;
                }

                var pairA = 0;
                var pairB = 0;
                if (!TrySeatLinked(out pairA, out pairB))
                {
                    return null;
                }

                // 左边那罐进靠前的空位，右边那罐进靠后的，和点的是哪一个无关。
                var left = box.Column <= partner.Column ? box : partner;
                var right = left == box ? partner : box;
                var placements = new List<TzxcPlacement>
                {
                    new TzxcPlacement { Box = left, Slot = pairA },
                    new TzxcPlacement { Box = right, Slot = pairB }
                };
                Queue[box.Column].Remove(box);
                Queue[partner.Column].Remove(partner);
                ApplyPlacement(left, pairA);
                ApplyPlacement(right, pairB);
                BreakGroup(box.LinkGroup);
                RefreshRows();
                return placements;
            }

            var slot = FirstFreeSlot();
            if (slot < 0)
            {
                return null;
            }

            Queue[box.Column].Remove(box);
            ApplyPlacement(box, slot);
            BreakGroup(box.LinkGroup);
            RefreshRows();
            return new List<TzxcPlacement> { new TzxcPlacement { Box = box, Slot = slot } };
        }

        /// <summary>
        /// 无人机：不管在第几行，直接拿一只普通盒子放到空位。
        /// </summary>
        public List<TzxcPlacement> PlaceBoxDirect(TzxcBox box)
        {
            if (box == null || box.Released || box.OnLand || !box.Normal)
            {
                return null;
            }

            var slot = FirstFreeSlot();
            if (slot < 0)
            {
                return null;
            }

            box.Hidden = false;
            Queue[box.Column].Remove(box);
            ApplyPlacement(box, slot);
            BreakGroup(box.LinkGroup);
            RefreshRows();
            return new List<TzxcPlacement> { new TzxcPlacement { Box = box, Slot = slot } };
        }

        /// <summary>
        /// 给一对联动罐找两个车位。同一排已经有两个挨着的空位就直接用；
        /// 空位够两个但不挨着，就把空位紧后面的罐子往前挪，空出一对再放下。
        /// 例如 [空, 罐, 空, 罐, 空] 先把第二个挪到第一个，联动就落在第二、三格。
        /// </summary>
        private bool TrySeatLinked(out int first, out int second)
        {
            if (TryExistingPair(out first, out second))
            {
                return true;
            }

            for (var i = 0; i < SlotLines.Length; i++)
            {
                if (ShiftLineUntilPair(SlotLines[i], out first, out second))
                {
                    return true;
                }
            }

            first = -1;
            second = -1;
            return false;
        }

        /// <summary>只读：某一排上有没有两个空车位（不必挨着）。</summary>
        private bool CanSeatLinked()
        {
            for (var i = 0; i < SlotLines.Length; i++)
            {
                var line = SlotLines[i];
                var start = 0;
                while (start < line.Length)
                {
                    while (start < line.Length && !Unlocked[line[start]])
                    {
                        start++;
                    }

                    var end = start;
                    while (end < line.Length && Unlocked[line[end]])
                    {
                        end++;
                    }

                    if (FreeCount(line, start, end) >= 2)
                    {
                        return true;
                    }

                    start = end;
                }
            }

            return false;
        }

        /// <summary>已经有两个挨着的空位就用最靠前的那对，不再挪罐子。</summary>
        private bool TryExistingPair(out int first, out int second)
        {
            for (var i = 0; i < SlotLines.Length; i++)
            {
                var line = SlotLines[i];
                for (var n = 0; n < line.Length - 1; n++)
                {
                    var a = line[n];
                    var b = line[n + 1];
                    if (!Unlocked[a] || !Unlocked[b] || Slots[a] != null || Slots[b] != null)
                    {
                        continue;
                    }

                    first = a;
                    second = b;
                    return true;
                }
            }

            first = -1;
            second = -1;
            return false;
        }

        /// <summary>
        /// 这一排空位够两个但不挨着时，反复把空位紧后面的那一罐挪进空位，直到出现两个连续空位。
        /// 每挪一次空位都往右走一格，所以一定会停。
        /// </summary>
        private bool ShiftLineUntilPair(int[] line, out int first, out int second)
        {
            var start = 0;
            while (start < line.Length)
            {
                while (start < line.Length && !Unlocked[line[start]])
                {
                    start++;
                }

                var end = start;
                while (end < line.Length && Unlocked[line[end]])
                {
                    end++;
                }

                if (FreeCount(line, start, end) >= 2 && OpenPair(line, start, end, out first, out second))
                {
                    return true;
                }

                start = end;
            }

            first = -1;
            second = -1;
            return false;
        }

        /// <summary>
        /// 这一段已解锁车位里空着的个数。
        /// </summary>
        private int FreeCount(int[] line, int start, int end)
        {
            var count = 0;
            for (var i = start; i < end; i++)
            {
                if (Slots[line[i]] == null)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 反复把空位紧后面的罐子往前挪，直到出现两个连续空位。
        /// </summary>
        private bool OpenPair(int[] line, int start, int end, out int first, out int second)
        {
            while (true)
            {
                for (var i = start; i < end - 1; i++)
                {
                    if (Slots[line[i]] != null || Slots[line[i + 1]] != null)
                    {
                        continue;
                    }

                    first = line[i];
                    second = line[i + 1];
                    return true;
                }

                var moved = false;
                for (var i = start; i < end - 1; i++)
                {
                    if (Slots[line[i]] != null || Slots[line[i + 1]] == null)
                    {
                        continue;
                    }

                    var sitting = Slots[line[i + 1]];
                    Slots[line[i]] = sitting;
                    Slots[line[i + 1]] = null;
                    sitting.Slot = line[i];
                    moved = true;
                    break;
                }

                if (!moved)
                {
                    first = -1;
                    second = -1;
                    return false;
                }
            }
        }

        /// <summary>
        /// 盒子落到车位上，队列行号清掉。
        /// </summary>
        private void ApplyPlacement(TzxcBox box, int slot)
        {
            box.OnLand = true;
            box.Slot = slot;
            box.Row = 0;
            Slots[slot] = box;
        }

        /// <summary>
        /// 盒子用完/被吸走，腾出车位。
        /// </summary>
        public void ReleaseBox(TzxcBox box)
        {
            if (box == null || box.Released)
            {
                return;
            }

            if (box.Slot >= 0 && box.Slot < SlotCount && Slots[box.Slot] == box)
            {
                Slots[box.Slot] = null;
            }

            box.Slot = -1;
            box.OnLand = false;
            box.Released = true;
        }

        /// <summary>
        /// 派一只蚂蚁：容量减一。
        /// </summary>
        public bool Consume(TzxcBox box)
        {
            if (box == null || box.Released || box.Capacity <= 0)
            {
                return false;
            }

            box.Capacity--;
            if (box.Capacity <= 0)
            {
                ReleaseBox(box);
            }

            return true;
        }

        /// <summary>
        /// 找这只盒子现在能吃的目标。
        /// </summary>
        public bool FindTarget(TzxcBox box, HashSet<int> reserved, out TzxcTarget target)
        {
            target = null;
            if (box == null || box.Slot < 0)
            {
                return false;
            }

            return Board.FindTarget(box.Color, SlotColumn(box.Slot), reserved, out target);
        }

        /// <summary>
        /// 吃掉目标格。
        /// </summary>
        public bool Pickup(TzxcTarget target)
        {
            return target != null && Board.RemoveAt(target.Cell);
        }

        /// <summary>
        /// 吸尘器：清掉这个颜色的所有像素和所有盒子。
        /// </summary>
        public int VacuumColor(byte color, List<TzxcGridPoint> removedPixels)
        {
            var groups = new HashSet<byte>();
            for (var c = 0; c < Queue.Length; c++)
            {
                for (var i = Queue[c].Count - 1; i >= 0; i--)
                {
                    var box = Queue[c][i];
                    if (box.Color != color)
                    {
                        continue;
                    }

                    if (box.LinkGroup != 0)
                    {
                        groups.Add(box.LinkGroup);
                    }

                    box.Released = true;
                    Queue[c].RemoveAt(i);
                }
            }

            for (var slot = 0; slot < SlotCount; slot++)
            {
                var box = Slots[slot];
                if (box == null || box.Color != color)
                {
                    continue;
                }

                if (box.LinkGroup != 0)
                {
                    groups.Add(box.LinkGroup);
                }

                ReleaseBox(box);
            }

            foreach (var group in groups)
            {
                BreakGroup(group);
            }

            RefreshRows();
            return Board.ClearColor(color, removedPixels);
        }

        /// <summary>
        /// 洗牌：普通队列盒子之间交换颜色和容量。
        /// </summary>
        public bool Shuffle(Random random)
        {
            var boxes = new List<TzxcBox>();
            for (var c = 0; c < Queue.Length; c++)
            {
                for (var i = 0; i < Queue[c].Count; i++)
                {
                    var box = Queue[c][i];
                    if (box.LinkGroup == 0 && !box.OnLand && !box.Released)
                    {
                        boxes.Add(box);
                    }
                }
            }

            if (boxes.Count < 2)
            {
                return false;
            }

            var colors = new byte[boxes.Count];
            var capacities = new int[boxes.Count];
            for (var i = 0; i < boxes.Count; i++)
            {
                colors[i] = boxes[i].Color;
                capacities[i] = boxes[i].Capacity;
            }

            for (var i = colors.Length - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                var color = colors[i];
                colors[i] = colors[j];
                colors[j] = color;
                var capacity = capacities[i];
                capacities[i] = capacities[j];
                capacities[j] = capacity;
            }

            for (var i = 0; i < boxes.Count; i++)
            {
                boxes[i].Color = colors[i];
                boxes[i].Capacity = capacities[i];
                boxes[i].InitialCapacity = capacities[i];
            }

            return true;
        }

        /// <summary>
        /// 解锁点中的那一格，不是序号最靠前的那一格。
        /// </summary>
        public bool UnlockSlot(int slot)
        {
            if (slot < 0 || slot >= SlotCount || Unlocked[slot])
            {
                return false;
            }

            Unlocked[slot] = true;
            return true;
        }

        /// <summary>
        /// 下排 2、3、4 上还有罐子时才能复活：这些罐子按剩余容量清掉同色像素后离场。
        /// </summary>
        public bool CanRevive()
        {
            foreach (var slot in ReviveSlots)
            {
                var box = Slots[slot];
                if (box != null && !box.Released && box.Capacity > 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 复活。清掉的格子写进 removed。
        /// </summary>
        public bool ReviveFromStall(List<TzxcGridPoint> removed)
        {
            if (!CanRevive())
            {
                return false;
            }

            foreach (var slot in ReviveSlots)
            {
                var box = Slots[slot];
                if (box == null || box.Released || box.Capacity <= 0)
                {
                    continue;
                }

                Board.RemoveColorUpTo(box.Color, box.Capacity, removed);
                ReleaseBox(box);
            }

            return true;
        }

        /// <summary>
        /// 还有没有可走的棋：场上盒子能吃，或者有空位能放队列盒子。
        /// </summary>
        public bool HasAnyMove(HashSet<int> reserved)
        {
            for (var slot = 0; slot < SlotCount; slot++)
            {
                var box = Slots[slot];
                if (box == null || box.Released || box.Capacity <= 0)
                {
                    continue;
                }

                if (Board.HasTarget(box.Color, SlotColumn(slot), reserved))
                {
                    return true;
                }
            }

            var free = FreeSlotCount();
            if (free <= 0)
            {
                return false;
            }

            for (var c = 0; c < Queue.Length; c++)
            {
                var box = Front(c);
                if (box == null || !box.Normal)
                {
                    continue;
                }

                if (box.LinkGroup == 0)
                {
                    return true;
                }

                if (FindLinkedPartner(box) != null && CanSeatLinked())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 还没离场的盒子数，含队列和车位。
        /// </summary>
        public int BoxesRemaining()
        {
            var count = 0;
            for (var i = 0; i < mAll.Count; i++)
            {
                if (!mAll[i].Released)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 这一组联动拆掉。0 表示本来就没有组。
        /// </summary>
        private void BreakGroup(byte group)
        {
            if (group == 0)
            {
                return;
            }

            for (var i = 0; i < mAll.Count; i++)
            {
                if (mAll[i].LinkGroup == group)
                {
                    mAll[i].LinkGroup = 0;
                }
            }
        }

        /// <summary>
        /// 队列变动后按当前顺序重写每只盒子的列和行。
        /// </summary>
        private void RefreshRows()
        {
            for (var c = 0; c < Queue.Length; c++)
            {
                for (var i = 0; i < Queue[c].Count; i++)
                {
                    Queue[c][i].Column = c;
                    Queue[c][i].Row = i;
                }
            }
        }
    }
}
