//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 蹬墙的二十关。字符图从上往下，井号是墙
//---

namespace WallKick.Common
{

    /// <summary>
    /// 一关的字符图。S 是出生点，G 是终点，^ 是刺，井号是实心。
    /// 图的第一行在最上面。
    /// </summary>
    public sealed class WallLevel
    {

        /// <summary>格子边长，像素。</summary>
        public const float Tile = 32f;

        /// <summary>从 0 开始。</summary>
        public readonly int Index;

        private readonly string[] mRows;

        /// <summary>列数。</summary>
        public int Width => mRows[0].Length;

        /// <summary>行数。</summary>
        public int Height => mRows.Length;

        /// <summary>
        /// 用从上往下的行建一关。
        /// </summary>
        public WallLevel(int index, string[] rows)
        {
            Index = index;
            mRows = rows;
        }

        /// <summary>
        /// 世界坐标上的字符。越界是空的。y 向上，0 在最底下。
        /// </summary>
        public char At(int col, int row)
        {
            var fromTop = Height - 1 - row;
            if (col < 0 || row < 0 || fromTop < 0 || fromTop >= mRows.Length)
            {
                return '.';
            }

            var line = mRows[fromTop];
            if (col >= line.Length)
            {
                return '.';
            }

            return line[col];
        }

        /// <summary>这一点是不是墙。</summary>
        public bool Solid(float x, float y)
        {
            return At((int)(x / Tile), (int)(y / Tile)) == '#';
        }

        /// <summary>这一点是不是刺。</summary>
        public bool Spike(float x, float y)
        {
            return At((int)(x / Tile), (int)(y / Tile)) == '^';
        }

        /// <summary>这一点是不是终点。</summary>
        public bool Goal(float x, float y)
        {
            return At((int)(x / Tile), (int)(y / Tile)) == 'G';
        }

        /// <summary>出生点的中心。找不到就在左下。</summary>
        public void StartAt(out float x, out float y)
        {
            for (var row = 0; row < Height; row++)
            {
                for (var col = 0; col < Width; col++)
                {
                    if (At(col, row) != 'S')
                    {
                        continue;
                    }

                    x = (col + 0.5f) * Tile;
                    y = (row + 0.5f) * Tile;
                    return;
                }
            }

            x = Tile;
            y = Tile;
        }
    }

    /// <summary>二十关，从平地走到要连蹬墙才能上去。</summary>
    public static class WallLevels
    {

        /// <summary>关卡数。</summary>
        public const int Count = 20;

        private static readonly WallLevel[] All = Build();

        /// <summary>取一关。下标越界就夹住。</summary>
        public static WallLevel Get(int index)
        {
            if (index < 0)
            {
                index = 0;
            }
            else if (index >= Count)
            {
                index = Count - 1;
            }

            return All[index];
        }

        private static WallLevel[] Build()
        {
            var rows = new[]
            {
                new[]
                {
                    "S........G.",
                    "###########",
                },
                new[]
                {
                    "S....G.....",
                    "####.######",
                },
                new[]
                {
                    "S.....G....",
                    "####..#####",
                },
                new[]
                {
                    "......G....",
                    "......###..",
                    "S..........",
                    "###########",
                },
                new[]
                {
                    ".......G...",
                    ".......##..",
                    "...........",
                    "S..........",
                    "###########",
                },
                new[]
                {
                    "........G..",
                    "........##.",
                    ".....###...",
                    "S..........",
                    "###########",
                },
                new[]
                {
                    "S....G.....",
                    "####^######",
                },
                new[]
                {
                    "........G..",
                    "........#..",
                    ".....#.....",
                    ".....#.....",
                    "S..........",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#G........#",
                    "#.........#",
                    "#.........#",
                    "#S........#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#G........#",
                    "#.........#",
                    "#.........#",
                    "#.........#",
                    "#S........#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#........G#",
                    "#.........#",
                    "#.........#",
                    "#.........#",
                    "#.......S.#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#G........#",
                    "#.........#",
                    "#.........#",
                    "#..^......#",
                    "#S........#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#.....G...#",
                    "#.........#",
                    "#.........#",
                    "#.........#",
                    "#S........#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#......G..#",
                    "#......#..#",
                    "#..#...#..#",
                    "#..#......#",
                    "#S.#......#",
                    "###########",
                },
                new[]
                {
                    "........G..",
                    "........#..",
                    ".....#..#..",
                    ".....#..#..",
                    "S....#.....",
                    "###########",
                },
                new[]
                {
                    "G..........",
                    "#..#.......",
                    "#..#.......",
                    "#..#.......",
                    "#..#.......",
                    "#S.#.......",
                    "###########",
                },
                new[]
                {
                    "G..........",
                    "#..#.......",
                    "#..#.......",
                    "#..#..#....",
                    "#..#..#....",
                    "#S.#..#....",
                    "###########",
                },
                new[]
                {
                    "..........G",
                    "..........#",
                    ".......#..#",
                    ".......#..#",
                    "...#......#",
                    "S..#.......",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#G........#",
                    "#.........#",
                    "#..^......#",
                    "#.....#...#",
                    "#.....#...#",
                    "#S........#",
                    "###########",
                },
                new[]
                {
                    "###########",
                    "#......G..#",
                    "#......#..#",
                    "#..^...#..#",
                    "#..#...#..#",
                    "#..#......#",
                    "#S.#......#",
                    "###########",
                },
            };

            var levels = new WallLevel[rows.Length];
            for (var i = 0; i < rows.Length; i++)
            {
                levels[i] = new WallLevel(i, rows[i]);
            }

            return levels;
        }
    }
}
