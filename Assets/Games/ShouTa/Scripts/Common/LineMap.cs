//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 守塔的一张图。路是一条没有岔路的走廊，点位在这里算好
//---

namespace ShouTa.Common
{

    /// <summary>
    /// 唯一的一张图。格子和路点在第一次用到时算好，对局只读，不另抄一份。
    /// </summary>
    public static class LineMap
    {

        /// <summary>格子边长，像素。</summary>
        public const float Tile = 32f;

        /// <summary>列数。</summary>
        public const int Width = 9;

        /// <summary>行数。</summary>
        public const int Height = 13;

        /// <summary>格子数。</summary>
        public const int CellCount = Width * Height;

        private static readonly string[] Rows =
        {
            "#########",
            "#Soooooo#",
            "#......o#",
            "#ooooooo#",
            "#o......#",
            "#ooooooo#",
            "#......o#",
            "#ooooooo#",
            "#o......#",
            "#ooooooo#",
            "#......o#",
            "#Goooooo#",
            "#########",
        };

        private static readonly float[] PathX = new float[64];
        private static readonly float[] PathY = new float[64];
        private static readonly float[] PathRun = new float[64];

        /// <summary>路上有几个点。0 表示这张图的路是断的。</summary>
        public static int PathCount { get; private set; }

        /// <summary>路的总长，像素。</summary>
        public static float PathLength { get; private set; }

        static LineMap()
        {
            Walk();
        }

        /// <summary>这一格的字符。越界是墙。</summary>
        public static char At(int col, int row)
        {
            if (col < 0 || row < 0 || row >= Rows.Length || col >= Rows[row].Length)
            {
                return '#';
            }

            return Rows[row][col];
        }

        /// <summary>能盖建筑。</summary>
        public static bool CanBuild(int col, int row)
        {
            return At(col, row) == '.';
        }

        /// <summary>格子中心。行从上往下数，世界坐标向上。</summary>
        public static void Center(int col, int row, out float x, out float y)
        {
            x = (col + 0.5f) * Tile;
            y = (Height - 1 - row + 0.5f) * Tile;
        }

        /// <summary>沿路走到 dist 处的坐标。dist 会被夹在路的两端之间。</summary>
        public static void Along(float dist, out float x, out float y)
        {
            if (PathCount <= 0)
            {
                x = 0f;
                y = 0f;
                return;
            }

            if (dist <= 0f)
            {
                x = PathX[0];
                y = PathY[0];
                return;
            }

            if (dist >= PathLength)
            {
                x = PathX[PathCount - 1];
                y = PathY[PathCount - 1];
                return;
            }

            for (var i = 1; i < PathCount; i++)
            {
                if (dist > PathRun[i])
                {
                    continue;
                }

                var span = PathRun[i] - PathRun[i - 1];
                var t = span > 0.001f ? (dist - PathRun[i - 1]) / span : 0f;
                x = PathX[i - 1] + (PathX[i] - PathX[i - 1]) * t;
                y = PathY[i - 1] + (PathY[i] - PathY[i - 1]) * t;
                return;
            }

            x = PathX[PathCount - 1];
            y = PathY[PathCount - 1];
        }

        private static void Walk()
        {
            var start = Find('S');
            if (start < 0)
            {
                return;
            }

            var current = start;
            var prev = -1;
            while (PathCount < PathX.Length)
            {
                var col = current % Width;
                var row = current / Width;
                Center(col, row, out PathX[PathCount], out PathY[PathCount]);
                if (PathCount > 0)
                {
                    var dx = PathX[PathCount] - PathX[PathCount - 1];
                    var dy = PathY[PathCount] - PathY[PathCount - 1];
                    if (dx < 0f)
                    {
                        dx = -dx;
                    }

                    if (dy < 0f)
                    {
                        dy = -dy;
                    }

                    PathLength += dx > dy ? dx : dy;
                }

                PathRun[PathCount] = PathLength;
                PathCount++;
                if (At(col, row) == 'G')
                {
                    if (!Covered())
                    {
                        PathCount = 0;
                        PathLength = 0f;
                    }

                    return;
                }

                var next = Next(current, prev);
                if (next < 0)
                {
                    PathCount = 0;
                    PathLength = 0f;
                    return;
                }

                prev = current;
                current = next;
            }

            PathCount = 0;
            PathLength = 0f;
        }

        private static int Next(int current, int prev)
        {
            var col = current % Width;
            var row = current / Width;
            var found = -1;
            found = Take(found, Step(col + 1, row), prev);
            found = Take(found, Step(col - 1, row), prev);
            found = Take(found, Step(col, row + 1), prev);
            found = Take(found, Step(col, row - 1), prev);
            return found;
        }

        private static int Take(int found, int next, int prev)
        {
            if (found < -1 || next < 0 || next == prev)
            {
                return found;
            }

            if (found >= 0)
            {
                return -2;
            }

            return next;
        }

        private static int Step(int col, int row)
        {
            var cell = At(col, row);
            if (cell != 'o' && cell != 'S' && cell != 'G')
            {
                return -1;
            }

            return row * Width + col;
        }

        private static bool Covered()
        {
            var marks = 0;
            for (var row = 0; row < Height; row++)
            {
                for (var col = 0; col < Width; col++)
                {
                    var cell = At(col, row);
                    if (cell == 'o' || cell == 'S' || cell == 'G')
                    {
                        marks++;
                    }
                }
            }

            return marks == PathCount;
        }

        private static int Find(char want)
        {
            for (var row = 0; row < Height; row++)
            {
                for (var col = 0; col < Width; col++)
                {
                    if (At(col, row) == want)
                    {
                        return row * Width + col;
                    }
                }
            }

            return -1;
        }
    }
}
