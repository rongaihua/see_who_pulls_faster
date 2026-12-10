//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔的八张图。路在每张图上算一次，对局只读
//---

namespace ShouTa.Common
{

    /// <summary>
    /// 一张图。格子和路点在创建时算好。图录持有这一份，对局不另抄路。
    /// </summary>
    public sealed class LineMap
    {

        /// <summary>格子边长，像素。</summary>
        public const float Tile = 32f;

        /// <summary>名字。</summary>
        public readonly string Name;

        /// <summary>列数。</summary>
        public readonly int Width;

        /// <summary>行数。</summary>
        public readonly int Height;

        /// <summary>格子数。</summary>
        public readonly int CellCount;

        private readonly string[] mRows;
        private readonly float[] mPathX;
        private readonly float[] mPathY;
        private readonly float[] mPathRun;

        /// <summary>路上有几个点。0 表示这张图的路是断的。</summary>
        public int PathCount { get; private set; }

        /// <summary>路的总长，像素。</summary>
        public float PathLength { get; private set; }

        /// <summary>用字符图建一张。每行等长，井号是墙。</summary>
        public LineMap(string name, string[] rows)
        {
            Name = name;
            mRows = rows;
            Height = rows == null ? 0 : rows.Length;
            Width = Height > 0 && rows[0] != null ? rows[0].Length : 0;
            CellCount = Width * Height;
            if (CellCount <= 0)
            {
                mPathX = System.Array.Empty<float>();
                mPathY = System.Array.Empty<float>();
                mPathRun = System.Array.Empty<float>();
                return;
            }

            mPathX = new float[CellCount];
            mPathY = new float[CellCount];
            mPathRun = new float[CellCount];
            for (var row = 1; row < Height; row++)
            {
                if (mRows[row] == null || mRows[row].Length != Width)
                {
                    return;
                }
            }

            Walk();
        }

        /// <summary>这一格的字符。越界是墙。</summary>
        public char At(int col, int row)
        {
            if (col < 0 || row < 0 || row >= Height || col >= Width)
            {
                return '#';
            }

            return mRows[row][col];
        }

        /// <summary>能盖建筑。</summary>
        public bool CanBuild(int col, int row)
        {
            return At(col, row) == '.';
        }

        /// <summary>格子中心。行从上往下数，世界坐标向上。</summary>
        public void Center(int col, int row, out float x, out float y)
        {
            x = (col + 0.5f) * Tile;
            y = (Height - 1 - row + 0.5f) * Tile;
        }

        /// <summary>沿路走到 dist 处的坐标。dist 会被夹在路的两端之间。</summary>
        public void Along(float dist, out float x, out float y)
        {
            if (PathCount <= 0)
            {
                x = 0f;
                y = 0f;
                return;
            }

            if (dist <= 0f)
            {
                x = mPathX[0];
                y = mPathY[0];
                return;
            }

            if (dist >= PathLength)
            {
                x = mPathX[PathCount - 1];
                y = mPathY[PathCount - 1];
                return;
            }

            for (var i = 1; i < PathCount; i++)
            {
                if (dist > mPathRun[i])
                {
                    continue;
                }

                var span = mPathRun[i] - mPathRun[i - 1];
                var t = span > 0.001f ? (dist - mPathRun[i - 1]) / span : 0f;
                x = mPathX[i - 1] + (mPathX[i] - mPathX[i - 1]) * t;
                y = mPathY[i - 1] + (mPathY[i] - mPathY[i - 1]) * t;
                return;
            }

            x = mPathX[PathCount - 1];
            y = mPathY[PathCount - 1];
        }

        private void Walk()
        {
            var start = Find('S');
            if (start < 0)
            {
                return;
            }

            var current = start;
            var prev = -1;
            while (PathCount < mPathX.Length)
            {
                var col = current % Width;
                var row = current / Width;
                Center(col, row, out mPathX[PathCount], out mPathY[PathCount]);
                if (PathCount > 0)
                {
                    var dx = mPathX[PathCount] - mPathX[PathCount - 1];
                    var dy = mPathY[PathCount] - mPathY[PathCount - 1];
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

                mPathRun[PathCount] = PathLength;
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

        private int Next(int current, int prev)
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

        private int Step(int col, int row)
        {
            var cell = At(col, row);
            if (cell != 'o' && cell != 'S' && cell != 'G')
            {
                return -1;
            }

            return row * Width + col;
        }

        private bool Covered()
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

        private int Find(char want)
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

    /// <summary>八张图。下标 0 仍是原来的蛇形，旧存档的格子对得上。</summary>
    public static class LineMaps
    {

        private static readonly LineMap[] All =
        {
            new LineMap("蛇形", new[]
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
            }),
            new LineMap("宽折", new[]
            {
                "###########",
                "#Soooooooo#",
                "#........o#",
                "#ooooooooo#",
                "#o........#",
                "#ooooooooo#",
                "#........o#",
                "#ooooooooo#",
                "#o........#",
                "#ooooooooo#",
                "#........o#",
                "#Goooooooo#",
                "###########",
            }),
            new LineMap("窄廊", new[]
            {
                "#######",
                "#Soooo#",
                "#....o#",
                "#ooooo#",
                "#o....#",
                "#ooooo#",
                "#....o#",
                "#ooooo#",
                "#o....#",
                "#ooooo#",
                "#....o#",
                "#ooooo#",
                "#o....#",
                "#ooooG#",
                "#######",
            }),
            new LineMap("竖折", new[]
            {
                "#############",
                "#S.ooo.ooo.G#",
                "#o.o.o.o.o.o#",
                "#o.o.o.o.o.o#",
                "#o.o.o.o.o.o#",
                "#o.o.o.o.o.o#",
                "#o.o.o.o.o.o#",
                "#ooo.ooo.ooo#",
                "#############",
            }),
            new LineMap("内折", new[]
            {
                "###############",
                "#Sooooooooooo.#",
                "#...........o.#",
                "#...........o.#",
                "#.ooooooooooo.#",
                "#.o...........#",
                "#.ooooooooooo.#",
                "#...........o.#",
                "#...........o.#",
                "#.ooooooooooo.#",
                "#.o...........#",
                "#.ooooooooooG.#",
                "###############",
            }),
            Stairs(),
            Spiral(),
            new LineMap("急弯", new[]
            {
                "#########",
                "#Soooooo#",
                "#......o#",
                "#ooooooo#",
                "#o......#",
                "#ooooooo#",
                "#......o#",
                "#Goooooo#",
                "#########",
            }),
        };

        /// <summary>图的张数。</summary>
        public static int Count => All.Length;

        /// <summary>按下标取图。越界回到第一张。</summary>
        public static LineMap Get(int index)
        {
            if (index < 0 || index >= All.Length)
            {
                return All[0];
            }

            return All[index];
        }

        private static LineMap Stairs()
        {
            var cols = new int[96];
            var rows = new int[96];
            var count = 0;
            Hor(cols, rows, ref count, 1, 1, 6);
            Ver(cols, rows, ref count, 6, 2, 3);
            Hor(cols, rows, ref count, 3, 7, 12);
            Ver(cols, rows, ref count, 12, 4, 5);
            Hor(cols, rows, ref count, 5, 11, 2);
            Ver(cols, rows, ref count, 2, 6, 7);
            Hor(cols, rows, ref count, 7, 3, 12);
            Ver(cols, rows, ref count, 12, 8, 9);
            Hor(cols, rows, ref count, 9, 11, 1);
            return FromPath("台阶", 14, 11, cols, rows, count);
        }

        private static LineMap Spiral()
        {
            var cols = new int[220];
            var rows = new int[220];
            var count = 0;
            Hor(cols, rows, ref count, 1, 1, 13);
            Ver(cols, rows, ref count, 13, 2, 13);
            Hor(cols, rows, ref count, 13, 12, 1);
            Ver(cols, rows, ref count, 1, 12, 3);
            Hor(cols, rows, ref count, 3, 2, 11);
            Ver(cols, rows, ref count, 11, 4, 11);
            Hor(cols, rows, ref count, 11, 10, 3);
            Ver(cols, rows, ref count, 3, 10, 5);
            Hor(cols, rows, ref count, 5, 4, 9);
            Ver(cols, rows, ref count, 9, 6, 9);
            Hor(cols, rows, ref count, 9, 8, 5);
            Ver(cols, rows, ref count, 5, 8, 7);
            Hor(cols, rows, ref count, 7, 6, 7);
            return FromPath("螺旋", 15, 15, cols, rows, count);
        }

        private static void Hor(int[] cols, int[] rows, ref int count, int row, int col0, int col1)
        {
            var step = col0 <= col1 ? 1 : -1;
            for (var col = col0; col != col1 + step; col += step)
            {
                cols[count] = col;
                rows[count] = row;
                count++;
            }
        }

        private static void Ver(int[] cols, int[] rows, ref int count, int col, int row0, int row1)
        {
            var step = row0 <= row1 ? 1 : -1;
            for (var row = row0; row != row1 + step; row += step)
            {
                cols[count] = col;
                rows[count] = row;
                count++;
            }
        }

        private static LineMap FromPath(string name, int width, int height, int[] cols, int[] rows, int count)
        {
            var cells = new char[height][];
            for (var row = 0; row < height; row++)
            {
                cells[row] = new char[width];
                for (var col = 0; col < width; col++)
                {
                    var edge = row == 0 || col == 0 || row == height - 1 || col == width - 1;
                    cells[row][col] = edge ? '#' : '.';
                }
            }

            for (var i = 0; i < count; i++)
            {
                var col = cols[i];
                var row = rows[i];
                if (col < 0 || row < 0 || col >= width || row >= height)
                {
                    continue;
                }

                var mark = 'o';
                if (i == 0)
                {
                    mark = 'S';
                }
                else if (i == count - 1)
                {
                    mark = 'G';
                }

                cells[row][col] = mark;
            }

            var text = new string[height];
            for (var row = 0; row < height; row++)
            {
                text[row] = new string(cells[row]);
            }

            return new LineMap(name, text);
        }
    }
}
