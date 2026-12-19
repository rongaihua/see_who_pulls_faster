//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊的一关：折线箭头、木桩、黑洞、管道和传送门
//---

using System.Collections.Generic;

namespace WanBuGuo.Common
{

    /// <summary>一关的静态数据。打开时从关卡文本读出，对局里再展开成格子。</summary>
    public sealed class WanLevel
    {

        /// <summary>原作关卡号。</summary>
        public int Stage;

        /// <summary>关卡文件号。</summary>
        public string LevelId;

        /// <summary>宽。</summary>
        public int Width;

        /// <summary>高。</summary>
        public int Height;

        /// <summary>困难关是 1。</summary>
        public int Hard;

        /// <summary>时限，秒。</summary>
        public int TimeLimit;

        /// <summary>生命。</summary>
        public int Hearts;

        /// <summary>每条箭头的折点。</summary>
        public readonly List<int[]> Snakes = new List<int[]>();

        /// <summary>木桩：格子下标、要移走几条才消失。</summary>
        public readonly List<int> BlockIndex = new List<int>();

        /// <summary>木桩对应的数量。</summary>
        public readonly List<int> BlockNeed = new List<int>();

        /// <summary>黑洞格子。</summary>
        public readonly List<int> Holes = new List<int>();

        /// <summary>巨大箭头的头格。</summary>
        public readonly List<int> Giants = new List<int>();

        /// <summary>管道消失前要经过的箭头数。</summary>
        public readonly List<int> PipeNeed = new List<int>();

        /// <summary>管道格子，按下标顺序。</summary>
        public readonly List<int[]> Pipes = new List<int[]>();

        /// <summary>传送门两端。</summary>
        public readonly List<int> PortalA = new List<int>();

        /// <summary>传送门另一端。</summary>
        public readonly List<int> PortalB = new List<int>();
    }

    /// <summary>把折线展开成格子，并给出箭头朝向。</summary>
    public static class WanPath
    {

        /// <summary>折点展开成占格。斜线和直线都按格子走。</summary>
        public static bool Expand(int[] points, int width, int height, List<int> cells)
        {
            cells.Clear();
            if (points == null || points.Length < 4)
            {
                return false;
            }

            var seen = new HashSet<int>();
            for (var i = 0; i + 3 < points.Length; i += 2)
            {
                if (!Walk(points[i], points[i + 1], points[i + 2], points[i + 3], width, height, cells, seen))
                {
                    return false;
                }
            }

            return cells.Count >= 2;
        }

        /// <summary>头朝向。由头格指向身体外侧。</summary>
        public static void Face(List<int> cells, int width, out int dx, out int dy)
        {
            var head = cells[0];
            var neck = cells[1];
            var hx = head % width;
            var hy = head / width;
            var nx = neck % width;
            var ny = neck / width;
            dx = hx - nx;
            dy = hy - ny;
            if (dx != 0)
            {
                dx = dx > 0 ? 1 : -1;
            }

            if (dy != 0)
            {
                dy = dy > 0 ? 1 : -1;
            }
        }

        private static bool Walk(int x0, int y0, int x1, int y1, int width, int height, List<int> cells, HashSet<int> seen)
        {
            var dx = x1 - x0;
            var dy = y1 - y0;
            var adx = dx < 0 ? -dx : dx;
            var ady = dy < 0 ? -dy : dy;
            var sx = dx == 0 ? 0 : (dx > 0 ? 1 : -1);
            var sy = dy == 0 ? 0 : (dy > 0 ? 1 : -1);
            var err = adx - ady;
            var x = x0;
            var y = y0;
            var guard = 0;
            while (true)
            {
                if (x < 0 || y < 0 || x >= width || y >= height)
                {
                    return false;
                }

                var idx = y * width + x;
                if (seen.Add(idx))
                {
                    cells.Add(idx);
                }

                if (x == x1 && y == y1)
                {
                    return true;
                }

                var e2 = err * 2;
                if (e2 > -ady)
                {
                    err -= ady;
                    x += sx;
                }

                if (e2 < adx)
                {
                    err += adx;
                    y += sy;
                }

                guard++;
                if (guard > width * height + 2)
                {
                    return false;
                }
            }
        }
    }
}
