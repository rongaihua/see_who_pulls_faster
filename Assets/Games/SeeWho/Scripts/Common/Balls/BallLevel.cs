//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-12-07
// Desc: 球堆玩法的数据：球盘、车队
//---------------------------------------------------------------------------------------

using System;

namespace SeeWho.Common.Balls
{
    /// <summary>
    /// 一辆车。颜色决定吸什么球，容量决定吸几个。
    /// </summary>
    public struct BusCard
    {
        /// <summary>
        /// 颜色索引
        /// </summary>
        public int Color;

        /// <summary>
        /// 能吸几个球
        /// </summary>
        public int Capacity;

        /// <summary>
        /// 造一辆车
        /// </summary>
        /// <param name="color">颜色</param>
        /// <param name="capacity">容量</param>
        public BusCard(int color, int capacity)
        {
            Color = color;
            Capacity = capacity;
        }

        /// <summary>
        /// 车身上印的数字，和原作一样按 10 分一个人算
        /// </summary>
        public int Points => Capacity * 10;

        /// <summary>
        /// 打印成短串
        /// </summary>
        /// <returns>可读的车</returns>
        public override string ToString()
        {
            return "车(色" + Color + ", 容量" + Capacity + ")";
        }
    }

    /// <summary>
    /// 跑道折线上的一个点，单位是格（x=0 是第 0 列的中心，y=0 是第 0 行的中心，y 向上）。
    /// Common 不依赖 Unity，所以自己定义，不用 Vector2。
    /// </summary>
    public struct RoadPoint
    {
        /// <summary>
        /// 列，允许小数（在格子中间）
        /// </summary>
        public float X;

        /// <summary>
        /// 行，y 向上
        /// </summary>
        public float Y;

        /// <summary>
        /// 造一个点
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        public RoadPoint(float x, float y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// 一关的静态数据：一个球盘加一副车队。
    /// </summary>
    public sealed class BallLevel
    {
        /// <summary>
        /// 关卡编号
        /// </summary>
        public string Id = string.Empty;

        /// <summary>
        /// 原作跑道 id（roadNCXHCfg 的 key），决定用哪种环线
        /// </summary>
        public int RoadId;

        /// <summary>
        /// 原作底图皮肤（bgStyle，1–5）。同一条跑道有多套配色时用它选轨道图
        /// </summary>
        public int BgStyle;

        /// <summary>
        /// 球盘宽（列数）
        /// </summary>
        public int Width = 12;

        /// <summary>
        /// 球盘高（行数），第 0 行在最下面
        /// </summary>
        public int Height = 9;

        /// <summary>
        /// 颜色数
        /// </summary>
        public int ColorCount = 5;

        /// <summary>
        /// 底部几列车位
        /// </summary>
        public int Columns = 4;

        /// <summary>
        /// 每列显示几辆车
        /// </summary>
        public int Visible = 3;

        /// <summary>
        /// 球的颜色，长度 Width * Height，-1 表示空
        /// </summary>
        public int[] Cells = Array.Empty<int>();

        /// <summary>
        /// 车队，按发车顺序
        /// </summary>
        public BusCard[] Deck = Array.Empty<BusCard>();

        /// <summary>
        /// 后续从顶部掉下来补位的人，按顺序
        /// </summary>
        public int[] Refill = Array.Empty<int>();

        /// <summary>
        /// 跑道路面，长度 Width * Height，1 表示这格是路、不能站人
        /// </summary>
        public int[] RoadCells = Array.Empty<int>();

        /// <summary>
        /// 车沿跑道开的折线（格坐标，y 向上），两端是盘底的两个入口
        /// </summary>
        public RoadPoint[] RoadPath = Array.Empty<RoadPoint>();

        /// <summary>
        /// 球格总数
        /// </summary>
        public int CellCount => Width * Height;

        /// <summary>
        /// 有没有盘内跑道数据。老关卡（程序生成的）没有，回退到盘外的圆角环
        /// </summary>
        public bool HasRoad => RoadCells != null && RoadCells.Length == CellCount &&
                               RoadPath != null && RoadPath.Length >= 3;

        /// <summary>
        /// 这一格是不是跑道
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>是跑道返回 true</returns>
        public bool IsRoad(int x, int y)
        {
            return HasRoad && RoadCells[Index(x, y)] == 1;
        }

        /// <summary>
        /// 这一格能不能站人。跑道和盘外空地都不行。
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>能站返回 true</returns>
        public bool CanStand(int x, int y)
        {
            return !HasRoad || RoadCells[Index(x, y)] == 0;
        }

        /// <summary>
        /// 这一列有几个能站人的格子（去掉跑道）
        /// </summary>
        /// <param name="x">列</param>
        /// <returns>格子数</returns>
        public int SlotCount(int x)
        {
            if (!HasRoad)
            {
                return Height;
            }

            var count = 0;
            for (var y = 0; y < Height; y++)
            {
                if (CanStand(x, y))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 每格离跑道有多远。跑道本身是 0，紧挨着跑道的格子是 1，越远越大。
        /// 没有跑道时就是行号（0 在最下面）。进关时算一次，下落和补位都读这份。
        /// </summary>
        public int[] RoadDistance;

        /// <summary>
        /// 聚拢时暂存一列里的人，长度够一列就行，避免每次下落再分配
        /// </summary>
        private int[] mGatherColor;

        /// <summary>
        /// 和 mGatherColor 对齐的距离
        /// </summary>
        private int[] mGatherDist;

        /// <summary>
        /// 和 mGatherColor 对齐的行号
        /// </summary>
        private int[] mGatherY;

        /// <summary>
        /// 这一段能站人的行号
        /// </summary>
        private int[] mGatherSlot;

        /// <summary>
        /// 和 mGatherSlot 对齐的距离
        /// </summary>
        private int[] mGatherSlotDist;

        /// <summary>
        /// 这块空地有没有扫过。有跑道时按整盘复用，避免每次聚拢再分配
        /// </summary>
        private byte[] mGatherSeen;

        /// <summary>
        /// 扫空地用的队列
        /// </summary>
        private int[] mGatherQueue;

        /// <summary>
        /// 把车行折线拉到轨道图的路面上。
        /// 图上的路比 gate 折线伸得更远，人贴着路头站，车在折线顶点就掉头，剩下的人永远进不了吸附范围。
        /// 只拉“最近点落在顶点上”的路面，路肩两侧不动，免得把已经贴着路的弯拉偏。进关时走一次。
        /// </summary>
        public void FitPathToRoad()
        {
            if (!HasRoad)
            {
                return;
            }

            var path = RoadPath;
            var count = path.Length;
            var sumX = new float[count];
            var sumY = new float[count];
            var sumN = new int[count];

            for (var step = 0; step < 6; step++)
            {
                Array.Clear(sumX, 0, count);
                Array.Clear(sumY, 0, count);
                Array.Clear(sumN, 0, count);

                var any = false;
                for (var y = 0; y < Height; y++)
                {
                    for (var x = 0; x < Width; x++)
                    {
                        if (!IsRoad(x, y))
                        {
                            continue;
                        }

                        var vertex = RoadPastVertex(path, x, y, out var distance);
                        if (vertex <= 0 || vertex >= count - 1 || distance <= 3f)
                        {
                            continue;
                        }

                        sumX[vertex] += x;
                        sumY[vertex] += y;
                        sumN[vertex]++;
                        any = true;
                    }
                }

                if (!any)
                {
                    return;
                }

                var moved = false;
                for (var i = 1; i < count - 1; i++)
                {
                    var n = sumN[i];
                    if (n == 0)
                    {
                        continue;
                    }

                    var dx = sumX[i] / n - path[i].X;
                    var dy = sumY[i] / n - path[i].Y;
                    if (dx * dx + dy * dy > 144f)
                    {
                        continue;
                    }

                    path[i] = new RoadPoint(path[i].X + dx * 0.8f, path[i].Y + dy * 0.8f);
                    moved = true;
                }

                if (!moved)
                {
                    return;
                }
            }
        }

        /// <summary>
        /// 这一格离折线的距离。最近点落在某个顶点上（而不是线段中段）时返回那个顶点，否则返回 -1。
        /// </summary>
        private static int RoadPastVertex(RoadPoint[] path, float x, float y, out float distance)
        {
            var best = float.MaxValue;
            var vertex = -1;
            var count = path.Length;
            for (var i = 0; i < count - 1; i++)
            {
                var ax = path[i].X;
                var ay = path[i].Y;
                var bx = path[i + 1].X;
                var by = path[i + 1].Y;
                var vx = bx - ax;
                var vy = by - ay;
                var len2 = vx * vx + vy * vy;
                if (len2 < 1e-6f)
                {
                    len2 = 1e-6f;
                }

                var t = ((x - ax) * vx + (y - ay) * vy) / len2;
                if (t < 0f)
                {
                    t = 0f;
                }
                else if (t > 1f)
                {
                    t = 1f;
                }

                var px = ax + vx * t;
                var py = ay + vy * t;
                var dx = px - x;
                var dy = py - y;
                var d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d >= best)
                {
                    continue;
                }

                best = d;
                if (t <= 0f)
                {
                    vertex = i;
                }
                else if (t >= 1f)
                {
                    vertex = i + 1;
                }
                else if ((px - ax) * (px - ax) + (py - ay) * (py - ay) <= 0.36f)
                {
                    vertex = i;
                }
                else if ((px - bx) * (px - bx) + (py - by) * (py - by) <= 0.36f)
                {
                    vertex = i + 1;
                }
                else
                {
                    vertex = -1;
                }
            }

            distance = best;
            return vertex;
        }

        /// <summary>
        /// 按跑道算每格的距离。没有跑道时距离就是行号，人仍然往盘底靠。
        /// </summary>
        public void BuildRoadDistance()
        {
            var count = CellCount;
            if (RoadDistance == null || RoadDistance.Length != count)
            {
                RoadDistance = new int[count];
            }

            if (!HasRoad)
            {
                for (var y = 0; y < Height; y++)
                {
                    for (var x = 0; x < Width; x++)
                    {
                        RoadDistance[Index(x, y)] = y;
                    }
                }

                return;
            }

            for (var i = 0; i < count; i++)
            {
                RoadDistance[i] = -1;
            }

            var queue = new int[count];
            var tail = 0;
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    if (!IsRoad(x, y))
                    {
                        continue;
                    }

                    var index = Index(x, y);
                    RoadDistance[index] = 0;
                    queue[tail++] = index;
                }
            }

            var head = 0;
            while (head < tail)
            {
                var index = queue[head++];
                var x = index % Width;
                var y = index / Width;
                var next = RoadDistance[index] + 1;
                VisitDistance(queue, ref tail, x + 1, y, next);
                VisitDistance(queue, ref tail, x - 1, y, next);
                VisitDistance(queue, ref tail, x, y + 1, next);
                VisitDistance(queue, ref tail, x, y - 1, next);
            }

            // 跑道没连到的格子放到最远，聚拢时垫在队伍最后
            var far = Width + Height;
            for (var i = 0; i < count; i++)
            {
                if (RoadDistance[i] < 0)
                {
                    RoadDistance[i] = far;
                }
            }
        }

        /// <summary>
        /// 人靠向跑道聚拢，不穿过跑道，也不穿过盘外空地。
        /// 有跑道时，同一片能走通的空地里的人占离跑道最近的格子，可以横着靠过去。
        /// 只在一列里掉的话，弯路旁边的人会一直停在自己那一列，车开到路肩也够不着。
        /// 没有跑道时仍按列往盘底堆。
        /// </summary>
        /// <param name="cells">盘面，原地改</param>
        public void Gather(int[] cells)
        {
            if (cells == null || cells.Length != CellCount)
            {
                return;
            }

            if (RoadDistance == null || RoadDistance.Length != CellCount)
            {
                BuildRoadDistance();
            }

            if (!HasRoad)
            {
                EnsureGatherBuffers(Height);
                PackColumns(cells);
                return;
            }

            EnsureGatherBuffers(CellCount);
            PackOpenAreas(cells);
        }

        /// <summary>
        /// 没有跑道：每一列的人往盘底堆
        /// </summary>
        private void PackColumns(int[] cells)
        {
            for (var x = 0; x < Width; x++)
            {
                var y = 0;
                while (y < Height)
                {
                    if (!CanStand(x, y))
                    {
                        y++;
                        continue;
                    }

                    var y0 = y;
                    while (y < Height && CanStand(x, y))
                    {
                        y++;
                    }

                    PackSegment(cells, x, y0, y);
                }
            }
        }

        /// <summary>
        /// 有跑道：每一片四连通的空地各自靠向跑道
        /// </summary>
        private void PackOpenAreas(int[] cells)
        {
            var count = CellCount;
            for (var i = 0; i < count; i++)
            {
                mGatherSeen[i] = 0;
            }

            var width = Width;
            for (var start = 0; start < count; start++)
            {
                if (mGatherSeen[start] != 0 || !CanStand(start % width, start / width))
                {
                    continue;
                }

                var slots = 0;
                var people = 0;
                var head = 0;
                var tail = 0;
                mGatherQueue[tail++] = start;
                mGatherSeen[start] = 1;

                while (head < tail)
                {
                    var index = mGatherQueue[head++];
                    var x = index % width;
                    var y = index / width;
                    mGatherSlot[slots] = index;
                    mGatherSlotDist[slots] = RoadDistance[index];
                    slots++;

                    var color = cells[index];
                    if (color >= 0)
                    {
                        mGatherColor[people] = color;
                        mGatherDist[people] = RoadDistance[index];
                        mGatherY[people] = index;
                        people++;
                    }

                    EnqueueStand(x + 1, y, ref tail);
                    EnqueueStand(x - 1, y, ref tail);
                    EnqueueStand(x, y + 1, ref tail);
                    EnqueueStand(x, y - 1, ref tail);
                }

                SortByDistance(mGatherDist, mGatherY, mGatherColor, people);
                SortByDistance(mGatherSlotDist, mGatherSlot, null, slots);

                for (var i = 0; i < slots; i++)
                {
                    cells[mGatherSlot[i]] = -1;
                }

                for (var i = 0; i < people; i++)
                {
                    cells[mGatherSlot[i]] = mGatherColor[i];
                }
            }
        }

        /// <summary>
        /// 空地四邻里还能站人、又没扫过的格子进队列
        /// </summary>
        private void EnqueueStand(int x, int y, ref int tail)
        {
            if ((uint)x >= (uint)Width || (uint)y >= (uint)Height || !CanStand(x, y))
            {
                return;
            }

            var index = Index(x, y);
            if (mGatherSeen[index] != 0)
            {
                return;
            }

            mGatherSeen[index] = 1;
            mGatherQueue[tail++] = index;
        }

        /// <summary>
        /// 这一列从下往上数第 slot 个能站人的格子的行号。只用来查格子，下落不走这里。
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="slot">第几个，0 是最下面</param>
        /// <returns>行号</returns>
        public int SlotY(int x, int slot)
        {
            if (!HasRoad)
            {
                return slot;
            }

            for (var y = 0; y < Height; y++)
            {
                if (!CanStand(x, y))
                {
                    continue;
                }

                if (slot <= 0)
                {
                    return y;
                }

                slot--;
            }

            return Height - 1;
        }

        /// <summary>
        /// 从跑道格往外标距离，已经标过的格子跳过
        /// </summary>
        private void VisitDistance(int[] queue, ref int tail, int x, int y, int distance)
        {
            if ((uint)x >= (uint)Width || (uint)y >= (uint)Height || !CanStand(x, y))
            {
                return;
            }

            var index = Index(x, y);
            if (RoadDistance[index] >= 0)
            {
                return;
            }

            RoadDistance[index] = distance;
            queue[tail++] = index;
        }

        /// <summary>
        /// 聚拢用的暂存。没跑道时一列就够，有跑道时要装下一整片空地。
        /// </summary>
        /// <param name="size">至少要能装下的格子数</param>
        private void EnsureGatherBuffers(int size)
        {
            if (mGatherColor != null && mGatherColor.Length >= size &&
                mGatherSeen != null && mGatherSeen.Length >= size)
            {
                return;
            }

            mGatherColor = new int[size];
            mGatherDist = new int[size];
            mGatherY = new int[size];
            mGatherSlot = new int[size];
            mGatherSlotDist = new int[size];
            mGatherSeen = new byte[size];
            mGatherQueue = new int[size];
        }

        /// <summary>
        /// 一段（中间没有跑道）里的人按离跑道从近到远重排
        /// </summary>
        private void PackSegment(int[] cells, int x, int y0, int y1)
        {
            var people = 0;
            var slots = 0;
            for (var y = y0; y < y1; y++)
            {
                var index = Index(x, y);
                var color = cells[index];
                if (color >= 0)
                {
                    mGatherColor[people] = color;
                    mGatherDist[people] = RoadDistance[index];
                    mGatherY[people] = y;
                    people++;
                }

                mGatherSlot[slots] = y;
                mGatherSlotDist[slots] = RoadDistance[index];
                slots++;
            }

            SortByDistance(mGatherDist, mGatherY, mGatherColor, people);
            SortByDistance(mGatherSlotDist, mGatherSlot, null, slots);

            for (var y = y0; y < y1; y++)
            {
                cells[Index(x, y)] = -1;
            }

            for (var i = 0; i < people; i++)
            {
                cells[Index(x, mGatherSlot[i])] = mGatherColor[i];
            }
        }

        /// <summary>
        /// 按距离从近到远排，距离一样时行号小的在前。color 可以是空。
        /// </summary>
        private static void SortByDistance(int[] distance, int[] row, int[] color, int count)
        {
            for (var i = 1; i < count; i++)
            {
                var dist = distance[i];
                var y = row[i];
                var paint = color != null ? color[i] : 0;
                var j = i;
                while (j > 0 && (distance[j - 1] > dist || (distance[j - 1] == dist && row[j - 1] > y)))
                {
                    distance[j] = distance[j - 1];
                    row[j] = row[j - 1];
                    if (color != null)
                    {
                        color[j] = color[j - 1];
                    }

                    j--;
                }

                distance[j] = dist;
                row[j] = y;
                if (color != null)
                {
                    color[j] = paint;
                }
            }
        }

        /// <summary>
        /// 把二维坐标转成下标，y 从下往上
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>下标</returns>
        public int Index(int x, int y)
        {
            return y * Width + x;
        }

        /// <summary>
        /// 检查数据是否自洽
        /// </summary>
        /// <param name="error">不自洽的原因</param>
        /// <returns>自洽为 true</returns>
        public bool IsValid(out string error)
        {
            error = null;

            if (Width < 1 || Height < 1)
            {
                error = "球盘尺寸必须大于 0";
                return false;
            }

            if (Cells == null || Cells.Length != CellCount)
            {
                error = "Cells 长度和球盘尺寸对不上";
                return false;
            }

            if (Deck == null || Deck.Length == 0)
            {
                error = "车队不能为空";
                return false;
            }

            for (var i = 0; i < Cells.Length; i++)
            {
                if (Cells[i] < -1 || Cells[i] >= ColorCount)
                {
                    error = "Cells[" + i + "] 颜色越界";
                    return false;
                }
            }

            if (RoadCells != null && RoadCells.Length > 0)
            {
                if (RoadCells.Length != CellCount)
                {
                    error = "RoadCells 长度和球盘尺寸对不上";
                    return false;
                }

                for (var i = 0; i < RoadCells.Length; i++)
                {
                    if (RoadCells[i] < 0 || RoadCells[i] > 2)
                    {
                        error = "RoadCells[" + i + "] 只能是 0、1 或 2";
                        return false;
                    }

                    if (RoadCells[i] != 0 && Cells[i] >= 0)
                    {
                        error = "Cells[" + i + "] 站到跑道上了";
                        return false;
                    }
                }

                if (RoadPath == null || RoadPath.Length < 3)
                {
                    error = "有跑道格但没有跑道折线";
                    return false;
                }
            }

            for (var i = 0; i < Deck.Length; i++)
            {
                if (Deck[i].Color < 0 || Deck[i].Color >= ColorCount)
                {
                    error = "Deck[" + i + "] 颜色越界";
                    return false;
                }

                if (Deck[i].Capacity < 1)
                {
                    error = "Deck[" + i + "] 容量必须大于 0";
                    return false;
                }
            }

            if (Refill != null)
            {
                for (var i = 0; i < Refill.Length; i++)
                {
                    if (Refill[i] < 0 || Refill[i] >= ColorCount)
                    {
                        error = "Refill[" + i + "] 颜色越界";
                        return false;
                    }
                }
            }

            if (Columns < 1 || Visible < 1)
            {
                error = "车位列数和可见数必须大于 0";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 盘上每种颜色还剩几个球
        /// </summary>
        /// <returns>长度为 ColorCount 的计数</returns>
        public int[] CountColors()
        {
            var counts = new int[ColorCount];
            for (var i = 0; i < Cells.Length; i++)
            {
                if (Cells[i] >= 0)
                {
                    counts[Cells[i]]++;
                }
            }

            return counts;
        }

        /// <summary>
        /// 打印成一行
        /// </summary>
        /// <returns>摘要</returns>
        public override string ToString()
        {
            return "BallLevel(" + Id + ", " + Width + "x" + Height + ", 色 " + ColorCount +
                   ", 车 " + Deck.Length + ")";
        }
    }
}
