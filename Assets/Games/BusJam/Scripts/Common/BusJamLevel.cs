//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 关卡数据结构和停车场网格查询
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace BusJam.Common
{
    /// <summary>车辆朝向：车头往哪边</summary>
    public enum BusJamDir
    {
        N,
        S,
        E,
        W,
    }

    /// <summary>一辆车：{X,Y} 是车头格，车身朝反方向延伸 Len 格</summary>
    public sealed class BusJamVehicle
    {
        public int X;
        public int Y;
        public BusJamDir Dir;
        public int Len;
        public int Seats;
        public int Color;
        public bool Mystery;
    }

    /// <summary>一关的全部静态数据。对应网页版 levels.js 里的一项。</summary>
    public sealed class BusJamLevel
    {
        /// <summary>关号，从 1 开始</summary>
        public int Number;

        /// <summary>停车场宽（格）</summary>
        public int W;

        /// <summary>停车场高（格）</summary>
        public int H;

        /// <summary>轮廓名：diamond / heart / circle / hexagon / butterfly</summary>
        public string Shape;

        /// <summary>障碍物，平铺的 x,y 对。现有 36 关都是空的，留着兼容。</summary>
        public int[] Blockers;

        /// <summary>全部车辆</summary>
        public BusJamVehicle[] Vehicles;

        /// <summary>环上 200 个位置，-1 是空</summary>
        public int[] Ring;

        /// <summary>两股人流，[0] 左 [1] 右</summary>
        public int[][] Streams;
    }

    /// <summary>
    /// 停车场里的格子查询。规则层只用整数格，表现层用 JamLayout 转世界坐标。
    /// </summary>
    public static class BusJamRules
    {
        /// <summary>朝向换成 dx/dy。N 是向上（z 减小）。</summary>
        public static void Dxy(BusJamDir dir, out int dx, out int dy)
        {
            switch (dir)
            {
                case BusJamDir.N:
                    dx = 0;
                    dy = -1;
                    return;
                case BusJamDir.S:
                    dx = 0;
                    dy = 1;
                    return;
                case BusJamDir.E:
                    dx = 1;
                    dy = 0;
                    return;
                default:
                    dx = -1;
                    dy = 0;
                    return;
            }
        }

        /// <summary>第 i 节车身的 x</summary>
        public static int CellX(BusJamVehicle v, int i)
        {
            Dxy(v.Dir, out var dx, out _);
            return v.X - dx * i;
        }

        /// <summary>第 i 节车身的 y</summary>
        public static int CellY(BusJamVehicle v, int i)
        {
            Dxy(v.Dir, out _, out var dy);
            return v.Y - dy * i;
        }

        /// <summary>
        /// 建一张 w*h 的格子表：-1 空，-2 障碍，其余是车辆下标。
        /// </summary>
        public static int[] BuildGrid(BusJamLevel level, bool[] inLot)
        {
            var grid = new int[level.W * level.H];
            for (var i = 0; i < grid.Length; i++)
            {
                grid[i] = -1;
            }

            if (level.Blockers != null)
            {
                for (var i = 0; i + 1 < level.Blockers.Length; i += 2)
                {
                    var x = level.Blockers[i];
                    var y = level.Blockers[i + 1];
                    if (x >= 0 && y >= 0 && x < level.W && y < level.H)
                    {
                        grid[y * level.W + x] = -2;
                    }
                }
            }

            for (var vid = 0; vid < level.Vehicles.Length; vid++)
            {
                if (inLot == null || !inLot[vid])
                {
                    continue;
                }

                var v = level.Vehicles[vid];
                for (var i = 0; i < v.Len; i++)
                {
                    var x = CellX(v, i);
                    var y = CellY(v, i);
                    if (x >= 0 && y >= 0 && x < level.W && y < level.H)
                    {
                        grid[y * level.W + x] = vid;
                    }
                }
            }

            return grid;
        }

        /// <summary>
        /// 车头前方到停车场边界的路径是否为空。空返回 -1，否则返回第一个挡路的车辆下标或 -2。
        /// </summary>
        public static int FirstBlocker(BusJamLevel level, bool[] inLot, int vid, int[] grid = null)
        {
            if (grid == null)
            {
                grid = BuildGrid(level, inLot);
            }

            var v = level.Vehicles[vid];
            Dxy(v.Dir, out var dx, out var dy);
            var x = v.X + dx;
            var y = v.Y + dy;
            while (x >= 0 && y >= 0 && x < level.W && y < level.H)
            {
                var cell = grid[y * level.W + x];
                if (cell != -1)
                {
                    return cell;
                }

                x += dx;
                y += dy;
            }

            return -1;
        }

        /// <summary>当前可以开走的车</summary>
        public static List<int> FreeVehicles(BusJamLevel level, bool[] inLot)
        {
            var grid = BuildGrid(level, inLot);
            var result = new List<int>();
            for (var vid = 0; vid < inLot.Length; vid++)
            {
                if (inLot[vid] && FirstBlocker(level, inLot, vid, grid) == -1)
                {
                    result.Add(vid);
                }
            }

            return result;
        }
    }
}
