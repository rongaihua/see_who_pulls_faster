//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊的盘面。点一条箭头，前方通到边、黑洞、管道或传送门就能离开
//---

using System.Collections.Generic;

namespace WanBuGuo.Common
{

    /// <summary>
    /// 一关的局面。箭头占格只在这里，界面按格子来画。
    /// 木桩按已经移走的条数消失。管道和传送门一直留在盘上。
    /// </summary>
    public sealed class WanBoard
    {

        private WanLevel mLevel;
        private readonly List<int>[] mCells;
        private readonly bool[] mAlive;
        private readonly int[] mOwner;
        private readonly int[] mBlockLeft;
        private readonly int[] mPipeLeft;
        private int mLeft;
        private int mRemoved;

        /// <summary>按关卡上限分配。真正开局再 Load。</summary>
        public WanBoard(int maxSnakes, int maxCells)
        {
            mCells = new List<int>[maxSnakes];
            for (var i = 0; i < maxSnakes; i++)
            {
                mCells[i] = new List<int>(32);
            }

            mAlive = new bool[maxSnakes];
            mOwner = new int[maxCells];
            mBlockLeft = new int[64];
            mPipeLeft = new int[32];
        }

        /// <summary>当前关。</summary>
        public WanLevel Level => mLevel;

        /// <summary>还剩几条。</summary>
        public int Left => mLeft;

        /// <summary>已经移走几条。</summary>
        public int Removed => mRemoved;

        /// <summary>这条还在。</summary>
        public bool Alive(int snake)
        {
            return snake >= 0 && snake < mLevel.Snakes.Count && mAlive[snake];
        }

        /// <summary>这条占的格子，头在 0。</summary>
        public List<int> Cells(int snake)
        {
            return mCells[snake];
        }

        /// <summary>这一格现在属于哪条。空是 -1。</summary>
        public int OwnerAt(int cell)
        {
            return mOwner[cell];
        }

        /// <summary>木桩还在，并写出剩余次数。</summary>
        public bool BlockAlive(int index, out int left)
        {
            left = 0;
            if (mLevel == null || index < 0 || index >= mLevel.BlockIndex.Count)
            {
                return false;
            }

            left = mBlockLeft[index];
            return left > 0;
        }

        /// <summary>管道还在。</summary>
        public bool PipeAlive(int index)
        {
            return mLevel != null && index >= 0 && index < mLevel.Pipes.Count;
        }

        /// <summary>开一关。折线展不开就返回 false。</summary>
        public bool Load(WanLevel level)
        {
            mLevel = level;
            mLeft = 0;
            mRemoved = 0;
            var cells = level.Width * level.Height;
            for (var i = 0; i < cells; i++)
            {
                mOwner[i] = -1;
            }

            for (var i = 0; i < level.Snakes.Count; i++)
            {
                if (!WanPath.Expand(level.Snakes[i], level.Width, level.Height, mCells[i]))
                {
                    return false;
                }

                mAlive[i] = true;
                mLeft++;
                for (var c = 0; c < mCells[i].Count; c++)
                {
                    mOwner[mCells[i][c]] = i;
                }
            }

            for (var i = level.Snakes.Count; i < mAlive.Length; i++)
            {
                mAlive[i] = false;
            }

            for (var i = 0; i < level.BlockIndex.Count; i++)
            {
                mBlockLeft[i] = level.BlockNeed[i];
            }

            for (var i = 0; i < level.Pipes.Count; i++)
            {
                mPipeLeft[i] = 1;
            }

            return true;
        }

        /// <summary>点中的格子属于哪条。没有是 -1。</summary>
        public int SnakeAt(int cell)
        {
            if (mLevel == null || cell < 0 || cell >= mLevel.Width * mLevel.Height)
            {
                return -1;
            }

            return mOwner[cell];
        }

        /// <summary>这条现在能不能离开。</summary>
        public bool CanExit(int snake)
        {
            return Trace(snake, null) == 1;
        }

        /// <summary>把前进路线写进格子列表，给辅助线和长按用。</summary>
        public bool TraceRay(int snake, List<int> ray)
        {
            ray.Clear();
            return Trace(snake, ray) == 1;
        }

        /// <summary>找一条现在能走的。没有返回 -1。</summary>
        public int FindHint()
        {
            if (mLevel == null)
            {
                return -1;
            }

            for (var i = 0; i < mLevel.Snakes.Count; i++)
            {
                if (mAlive[i] && CanExit(i))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>能走就移走。不能走返回 false，调用方扣生命。</summary>
        public bool TryExit(int snake)
        {
            if (!Alive(snake) || Trace(snake, null) != 1)
            {
                return false;
            }

            for (var c = 0; c < mCells[snake].Count; c++)
            {
                mOwner[mCells[snake][c]] = -1;
            }

            mAlive[snake] = false;
            mLeft--;
            mRemoved++;
            for (var i = 0; i < mLevel.BlockIndex.Count; i++)
            {
                if (mBlockLeft[i] > 0)
                {
                    mBlockLeft[i]--;
                }
            }

            return true;
        }

        /// <summary>这一格是不是还在的木桩。</summary>
        public bool IsBlock(int cell)
        {
            if (mLevel == null)
            {
                return false;
            }

            for (var i = 0; i < mLevel.BlockIndex.Count; i++)
            {
                if (mBlockLeft[i] > 0 && mLevel.BlockIndex[i] == cell)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>这一格是不是黑洞。</summary>
        public bool IsHole(int cell)
        {
            return IndexOf(mLevel == null ? null : mLevel.Holes, cell) >= 0;
        }

        /// <summary>这一格所属的还在的管道。没有是 -1。</summary>
        public int PipeAt(int cell)
        {
            if (mLevel == null)
            {
                return -1;
            }

            for (var i = 0; i < mLevel.Pipes.Count; i++)
            {
                var path = mLevel.Pipes[i];
                for (var c = 0; c < path.Length; c++)
                {
                    if (path[c] == cell)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        /// <summary>传送门另一端。没有是 -1。</summary>
        public int PortalOther(int cell)
        {
            if (mLevel == null)
            {
                return -1;
            }

            for (var i = 0; i < mLevel.PortalA.Count; i++)
            {
                if (mLevel.PortalA[i] == cell)
                {
                    return mLevel.PortalB[i];
                }

                if (mLevel.PortalB[i] == cell)
                {
                    return mLevel.PortalA[i];
                }
            }

            return -1;
        }

        /// <summary>这条是不是巨大箭头。</summary>
        public bool IsGiant(int snake)
        {
            if (!Alive(snake) || mCells[snake].Count == 0)
            {
                return false;
            }

            return IndexOf(mLevel.Giants, mCells[snake][0]) >= 0;
        }

        private int LastPipe;

        private int Trace(int snake, List<int> ray)
        {
            LastPipe = -1;
            if (!Alive(snake))
            {
                return 0;
            }

            var width = mLevel.Width;
            var height = mLevel.Height;
            WanPath.Face(mCells[snake], width, out var dx, out var dy);
            if (dx == 0 && dy == 0)
            {
                return 0;
            }

            var head = mCells[snake][0];
            var x = head % width + dx;
            var y = head / width + dy;
            var steps = 0;
            while (x >= 0 && y >= 0 && x < width && y < height && steps < width * height * 3)
            {
                steps++;
                var cell = y * width + x;
                if (ray != null)
                {
                    ray.Add(cell);
                }

                if (IsHole(cell) || PipeAt(cell) >= 0 || PortalOther(cell) >= 0)
                {
                    LastPipe = PipeAt(cell);
                    return 1;
                }

                if (IsBlock(cell))
                {
                    return 0;
                }

                var owner = mOwner[cell];
                if (owner >= 0)
                {
                    return 0;
                }

                x += dx;
                y += dy;
            }

            return 1;
        }

        private static int IndexOf(List<int> list, int value)
        {
            if (list == null)
            {
                return -1;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] == value)
                {
                    return i;
                }
            }

            return -1;
        }
    }

    /// <summary>按提示顺序把一关走完。验证和提示都用这一套。</summary>
    public static class WanSolve
    {

        /// <summary>能走完返回 true。先按提示顺序走，走不通再换一条能走的。</summary>
        public static bool CanClear(WanLevel level, WanBoard board)
        {
            if (!board.Load(level))
            {
                return false;
            }

            var guard = 0;
            while (board.Left > 0 && guard < 8000)
            {
                var hint = board.FindHint();
                if (hint < 0 || !board.TryExit(hint))
                {
                    break;
                }

                guard++;
            }

            if (board.Left == 0)
            {
                return true;
            }

            var path = new List<int>(level.Snakes.Count);
            var nodes = 0;
            return Search(level, board, path, ref nodes);
        }

        private static bool Search(WanLevel level, WanBoard board, List<int> path, ref int nodes)
        {
            if (nodes > 200000)
            {
                return false;
            }

            nodes++;
            if (!Replay(level, board, path))
            {
                return false;
            }

            if (board.Left == 0)
            {
                return true;
            }

            for (var i = 0; i < level.Snakes.Count; i++)
            {
                if (!board.Alive(i) || !board.CanExit(i))
                {
                    continue;
                }

                path.Add(i);
                if (Search(level, board, path, ref nodes))
                {
                    return true;
                }

                path.RemoveAt(path.Count - 1);
            }

            return false;
        }

        private static bool Replay(WanLevel level, WanBoard board, List<int> path)
        {
            if (!board.Load(level))
            {
                return false;
            }

            for (var i = 0; i < path.Count; i++)
            {
                if (!board.TryExit(path[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
