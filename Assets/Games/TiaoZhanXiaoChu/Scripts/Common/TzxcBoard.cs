//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 盘面与寻路：蚂蚁从底边进入，穿过空格去吃同色像素
//---------------------------------------------------------------------------------------

using System.Collections.Generic;

namespace Tzxc.Common
{
    /// <summary>
    /// 一关的盘面。颜色索引 255 表示已经空出来的格子。
    /// </summary>
    public sealed class TzxcBoard
    {
        private const byte Empty = 255;
        private const int Infinite = int.MaxValue / 4;

        private readonly TzxcLevel mLevel;
        private readonly byte[] mCells;
        private readonly int[] mRemainingByColor = new int[64];
        private readonly List<int>[] mByColor = new List<int>[64];

        private readonly int[] mDist;
        private readonly int[] mParent;
        private readonly int[] mHeapNodes;
        private readonly int[] mHeapCosts;
        private readonly int[] mListIndex;
        private readonly List<TzxcGridPoint> mPath = new List<TzxcGridPoint>(128);
        private readonly TzxcTarget mTarget = new TzxcTarget();
        private int mHeapCount;

        private int mRemaining;

        public TzxcBoard(TzxcLevel level)
        {
            mLevel = level;
            mCells = (byte[])level.Cells.Clone();
            var count = level.Width * level.Height;
            mDist = new int[count];
            mParent = new int[count];
            mListIndex = new int[count];
            mHeapNodes = new int[count * 8 + 16];
            mHeapCosts = new int[count * 8 + 16];
            for (var i = 0; i < mByColor.Length; i++)
            {
                mByColor[i] = new List<int>();
            }

            for (var i = 0; i < count; i++)
            {
                mListIndex[i] = -1;
                var color = mCells[i];
                if (color == Empty)
                {
                    continue;
                }

                mRemaining++;
                mRemainingByColor[color]++;
                mListIndex[i] = mByColor[color].Count;
                mByColor[color].Add(i);
            }
        }

        public int Width => mLevel.Width;
        public int Height => mLevel.Height;
        public int Remaining => mRemaining;

        public int RemainingOf(byte color)
        {
            return color < mRemainingByColor.Length ? mRemainingByColor[color] : 0;
        }

        public byte ColorAt(int x, int y)
        {
            return mLevel.InBounds(x, y) ? mCells[y * mLevel.Width + x] : Empty;
        }

        public bool IsRemoved(int x, int y)
        {
            return ColorAt(x, y) == Empty;
        }

        /// <summary>
        /// 把已经空出来的格子恢复成可通行（这里只读，真正改由 RemoveAt 做）。
        /// </summary>
        public bool IsTraversable(int index, HashSet<int> reserved)
        {
            return mCells[index] == Empty || (reserved != null && reserved.Contains(index));
        }

        /// <summary>
        /// 从底边进入，找同色最近的目标；空格和别的蚂蚁预留的格子可以穿。
        /// </summary>
        /// <param name="color">盒子颜色</param>
        /// <param name="preferredX">盒子所在列对应的入口列</param>
        /// <param name="reserved">别的蚂蚁已经预定的目标格（不能重复选，但可以穿过）</param>
        /// <param name="target">找到的目标</param>
        /// <returns>找到返回 true</returns>
        public bool FindTarget(byte color, int preferredX, HashSet<int> reserved, out TzxcTarget target)
        {
            target = null;
            if (color >= mRemainingByColor.Length || mRemainingByColor[color] <= 0)
            {
                return false;
            }

            var width = mLevel.Width;
            var height = mLevel.Height;
            preferredX = preferredX < 0 ? 0 : (preferredX >= width ? width - 1 : preferredX);
            ComputeDistances(preferredX, reserved);

            var bestIndex = -1;
            var bestCost = Infinite;
            var bestEntry = -1;
            var bestDistance = Infinite;
            var bestX = 0;
            var bestY = 0;

            var candidates = mByColor[color];
            for (var i = 0; i < candidates.Count; i++)
            {
                var index = candidates[i];
                if (mCells[index] == Empty || (reserved != null && reserved.Contains(index)))
                {
                    continue;
                }

                var x = index % width;
                var y = index / width;
                var cost = Infinite;
                var entry = -1;

                if (y == height - 1)
                {
                    cost = (x > preferredX ? x - preferredX : preferredX - x) + 1;
                }
                else
                {
                    cost = NeighbourCost(x + 1, y, reserved, out entry);
                    var candidateCost = NeighbourCost(x - 1, y, reserved, out var candidateEntry);
                    if (candidateCost < cost)
                    {
                        cost = candidateCost;
                        entry = candidateEntry;
                    }

                    candidateCost = NeighbourCost(x, y + 1, reserved, out candidateEntry);
                    if (candidateCost < cost)
                    {
                        cost = candidateCost;
                        entry = candidateEntry;
                    }

                    candidateCost = NeighbourCost(x, y - 1, reserved, out candidateEntry);
                    if (candidateCost < cost)
                    {
                        cost = candidateCost;
                        entry = candidateEntry;
                    }
                }

                if (cost >= Infinite)
                {
                    continue;
                }

                var distance = x > preferredX ? x - preferredX : preferredX - x;
                if (bestIndex < 0 || IsBetter(cost, y, distance, x, bestCost, bestY, bestDistance, bestX))
                {
                    bestIndex = index;
                    bestCost = cost;
                    bestEntry = entry;
                    bestDistance = distance;
                    bestX = x;
                    bestY = y;
                }
            }

            if (bestIndex < 0)
            {
                return false;
            }

            // 路径和目标对象都是这块盘面自己的，只活到下一次寻路。调用方要当场把格子抄走。
            mPath.Clear();
            if (bestY == height - 1 && bestEntry < 0)
            {
                mPath.Add(new TzxcGridPoint(bestX, bestY));
            }
            else
            {
                var walk = bestEntry;
                while (walk >= 0)
                {
                    mPath.Add(new TzxcGridPoint(walk % width, walk / width));
                    walk = mParent[walk];
                }

                mPath.Reverse();
                mPath.Add(new TzxcGridPoint(bestX, bestY));
            }

            mTarget.Cell = new TzxcGridPoint(bestX, bestY);
            mTarget.EntryX = mPath.Count > 0 ? mPath[0].X : bestX;
            mTarget.Path = mPath;
            target = mTarget;
            return true;
        }

        /// <summary>
        /// 只判断有没有目标，不建路径。
        /// </summary>
        public bool HasTarget(byte color, int preferredX, HashSet<int> reserved)
        {
            if (color >= mRemainingByColor.Length || mRemainingByColor[color] <= 0)
            {
                return false;
            }

            var width = mLevel.Width;
            var height = mLevel.Height;
            preferredX = preferredX < 0 ? 0 : (preferredX >= width ? width - 1 : preferredX);
            ComputeDistances(preferredX, reserved);

            var candidates = mByColor[color];
            for (var i = 0; i < candidates.Count; i++)
            {
                var index = candidates[i];
                if (mCells[index] == Empty || (reserved != null && reserved.Contains(index)))
                {
                    continue;
                }

                var x = index % width;
                var y = index / width;
                if (y == height - 1)
                {
                    return true;
                }

                if (NeighbourCost(x + 1, y, reserved, out _) < Infinite
                    || NeighbourCost(x - 1, y, reserved, out _) < Infinite
                    || NeighbourCost(x, y + 1, reserved, out _) < Infinite
                    || NeighbourCost(x, y - 1, reserved, out _) < Infinite)
                {
                    return true;
                }
            }

            return false;
        }

        private void ComputeDistances(int preferredX, HashSet<int> reserved)
        {
            var width = mLevel.Width;
            var height = mLevel.Height;
            var count = width * height;
            for (var i = 0; i < count; i++)
            {
                mDist[i] = Infinite;
                mParent[i] = -1;
            }

            mHeapCount = 0;
            var bottom = (height - 1) * width;
            for (var x = 0; x < width; x++)
            {
                var index = bottom + x;
                if (!IsTraversable(index, reserved))
                {
                    continue;
                }

                var cost = x > preferredX ? x - preferredX : preferredX - x;
                mDist[index] = cost;
                HeapPush(index, cost);
            }

            while (mHeapCount > 0)
            {
                var current = HeapPop(out var currentCost);
                if (currentCost != mDist[current])
                {
                    continue;
                }

                var x = current % width;
                var y = current / width;
                Relax(x + 1, y, currentCost + 1, current, reserved);
                Relax(x - 1, y, currentCost + 1, current, reserved);
                Relax(x, y + 1, currentCost + 1, current, reserved);
                Relax(x, y - 1, currentCost + 1, current, reserved);
            }
        }

        private static bool IsBetter(int cost, int y, int distance, int x, int bestCost, int bestY, int bestDistance, int bestX)
        {
            if (cost != bestCost)
            {
                return cost < bestCost;
            }

            // 同代价优先吃靠下的（更接近入口），再优先离入口近的
            if (y != bestY)
            {
                return y > bestY;
            }

            if (distance != bestDistance)
            {
                return distance < bestDistance;
            }

            return x < bestX;
        }

        private void Relax(int x, int y, int cost, int parent, HashSet<int> reserved)
        {
            if (x < 0 || y < 0 || x >= mLevel.Width || y >= mLevel.Height)
            {
                return;
            }

            var index = y * mLevel.Width + x;
            if (!IsTraversable(index, reserved) || cost >= mDist[index])
            {
                return;
            }

            mDist[index] = cost;
            mParent[index] = parent;
            HeapPush(index, cost);
        }

        private int NeighbourCost(int x, int y, HashSet<int> reserved, out int neighbour)
        {
            neighbour = -1;
            if (x < 0 || y < 0 || x >= mLevel.Width || y >= mLevel.Height)
            {
                return Infinite;
            }

            var index = y * mLevel.Width + x;
            if (!IsTraversable(index, reserved))
            {
                return Infinite;
            }

            neighbour = index;
            return mDist[index] >= Infinite ? Infinite : mDist[index] + 1;
        }

        /// <summary>
        /// 吃掉一格。
        /// </summary>
        public bool RemoveAt(TzxcGridPoint point)
        {
            return RemoveAt(point.Y * mLevel.Width + point.X);
        }

        /// <summary>
        /// 吃掉一格。
        /// </summary>
        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= mCells.Length || mCells[index] == Empty)
            {
                return false;
            }

            var color = mCells[index];
            mCells[index] = Empty;
            mRemaining--;
            if (color < mRemainingByColor.Length)
            {
                mRemainingByColor[color]--;
            }

            var list = color < mByColor.Length ? mByColor[color] : null;
            var listIndex = mListIndex[index];
            if (list != null && listIndex >= 0 && listIndex < list.Count)
            {
                var last = list.Count - 1;
                var moved = list[last];
                list[listIndex] = moved;
                mListIndex[moved] = listIndex;
                list.RemoveAt(last);
            }

            mListIndex[index] = -1;
            return true;
        }

        /// <summary>
        /// 按列从左到右、列内从上到下，清掉这个颜色最多 count 格。复活用。
        /// </summary>
        public int RemoveColorUpTo(byte color, int count, List<TzxcGridPoint> removed)
        {
            if (count <= 0 || color >= mByColor.Length)
            {
                return 0;
            }

            var removedCount = 0;
            var width = mLevel.Width;
            var height = mLevel.Height;
            for (var x = 0; x < width && removedCount < count; x++)
            {
                for (var y = 0; y < height && removedCount < count; y++)
                {
                    var index = y * width + x;
                    if (mCells[index] != color)
                    {
                        continue;
                    }

                    if (!RemoveAt(index))
                    {
                        continue;
                    }

                    removedCount++;
                    if (removed != null)
                    {
                        removed.Add(new TzxcGridPoint(x, y));
                    }
                }
            }

            return removedCount;
        }

        /// <summary>
        /// 吸尘器：清掉这个颜色剩下的全部像素。
        /// </summary>
        public int ClearColor(byte color, List<TzxcGridPoint> removed)
        {
            if (color >= mByColor.Length)
            {
                return 0;
            }

            var count = 0;
            var candidates = mByColor[color];
            for (var i = candidates.Count - 1; i >= 0; i--)
            {
                var index = candidates[i];
                if (mCells[index] == Empty)
                {
                    continue;
                }

                if (RemoveAt(index))
                {
                    count++;
                    if (removed != null)
                    {
                        removed.Add(new TzxcGridPoint(index % mLevel.Width, index / mLevel.Width));
                    }
                }
            }

            return count;
        }

        private void HeapPush(int node, int cost)
        {
            if (mHeapCount * 2 + 2 >= mHeapNodes.Length)
            {
                return;
            }

            var index = mHeapCount++;
            mHeapNodes[index] = node;
            mHeapCosts[index] = cost;
            while (index > 0)
            {
                var parent = (index - 1) / 2;
                if (mHeapCosts[parent] <= mHeapCosts[index])
                {
                    break;
                }

                Swap(index, parent);
                index = parent;
            }
        }

        private int HeapPop(out int cost)
        {
            var node = mHeapNodes[0];
            cost = mHeapCosts[0];
            mHeapCount--;
            if (mHeapCount > 0)
            {
                mHeapNodes[0] = mHeapNodes[mHeapCount];
                mHeapCosts[0] = mHeapCosts[mHeapCount];
                var index = 0;
                while (true)
                {
                    var left = index * 2 + 1;
                    var right = left + 1;
                    var smallest = index;
                    if (left < mHeapCount && mHeapCosts[left] < mHeapCosts[smallest])
                    {
                        smallest = left;
                    }

                    if (right < mHeapCount && mHeapCosts[right] < mHeapCosts[smallest])
                    {
                        smallest = right;
                    }

                    if (smallest == index)
                    {
                        break;
                    }

                    Swap(index, smallest);
                    index = smallest;
                }
            }

            return node;
        }

        private void Swap(int a, int b)
        {
            var node = mHeapNodes[a];
            mHeapNodes[a] = mHeapNodes[b];
            mHeapNodes[b] = node;
            var cost = mHeapCosts[a];
            mHeapCosts[a] = mHeapCosts[b];
            mHeapCosts[b] = cost;
        }
    }
}
