//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 《公交大堵车》规则常量：环形车道、停车位、颜色、几何
//---------------------------------------------------------------------------------------

using System;

namespace BusJam.Common
{
    /// <summary>
    /// 从网页版 core.js 搬过来的常量。世界坐标 x 向右、z 向下（俯视），单位是网页版的世界单位。
    /// 表现层再按自己的比例换算成画布坐标。
    /// </summary>
    public static class BusJamConst
    {
        /// <summary>停车位数量</summary>
        public const int Spots = 8;

        /// <summary>环上一圈有多少行</summary>
        public const int Rows = 50;

        /// <summary>每行几个人（并排）</summary>
        public const int Lanes = 4;

        /// <summary>环容量：50 行 × 4 人</summary>
        public const int Capacity = Rows * Lanes;

        /// <summary>一行的人数</summary>
        public const int Row = Lanes;

        /// <summary>满员后过几 tick 离场</summary>
        public const int DepartTicks = 7;

        /// <summary>每秒走几行</summary>
        public const float TickRate = 6f;

        /// <summary>环形直道半长</summary>
        public const float RingA = 2.4f;

        /// <summary>环形弯道半径</summary>
        public const float RingR = 2f;

        /// <summary>环中心 z</summary>
        public const float RingCz = -10f;

        /// <summary>半个环道宽度</summary>
        public const float RingHalfWidth = 0.62f;

        /// <summary>停车位宽</summary>
        public const float SpotWidth = 1.25f;

        /// <summary>停车位靠环一侧 z</summary>
        public const float SpotNearZ = -7f;

        /// <summary>停车位靠停车场一侧 z</summary>
        public const float SpotFarZ = -4.2f;

        /// <summary>停车位前的马路 z</summary>
        public const float RoadZ = -3.65f;

        /// <summary>停车场顶部 z</summary>
        public const float JamTop = -2.3f;

        /// <summary>停车场最大宽度</summary>
        public const float JamWidth = 11.8f;

        /// <summary>停车场旋转角度（弧度）</summary>
        public const float JamTheta = 0.7853982f;

        /// <summary>四条车道的横向偏移</summary>
        public static readonly float[] LaneOffsets = { -0.45f, -0.15f, 0.15f, 0.45f };

        /// <summary>9 种颜色，和网页版 v6 调色板一致</summary>
        public static readonly string[] ColorHex =
        {
            "#1FAA3A", "#FFE11A", "#0A80FF", "#FF8AD8", "#A535EC",
            "#DC1A22", "#1C1F26", "#21D4F0", "#FF9A0A",
        };

        /// <summary>颜色名字，调试和报告用</summary>
        public static readonly string[] ColorNames =
        {
            "green", "yellow", "blue", "pink", "purple", "red", "black", "cyan", "orange",
        };

        /// <summary>环的周长</summary>
        public static readonly float RingLength = 4f * RingA + 2f * (float)Math.PI * RingR;

        /// <summary>每个停车位对应的上客格</summary>
        public static readonly int[] BoardCell;

        /// <summary>两股人流在环上的汇入格，0 左 1 右</summary>
        public static readonly int[] JoinCell;

        static BusJamConst()
        {
            BoardCell = new int[Spots];
            for (var k = 0; k < Spots; k++)
            {
                var best = 0;
                var bestDistance = float.MaxValue;
                for (var cell = 0; cell < Rows; cell++)
                {
                    RingPoint(CellU(cell), 0f, out var x, out var z, out _, out _);
                    if (z < RingCz - 1e-6f)
                    {
                        continue;
                    }

                    var dx = x - SpotX(k);
                    var dz = z - SpotNearZ;
                    var distance = dx * dx + dz * dz;
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = cell;
                    }
                }

                BoardCell[k] = best;
            }

            JoinCell = new int[2];
            for (var sideIndex = 0; sideIndex < 2; sideIndex++)
            {
                var side = sideIndex == 0 ? -1f : 1f;
                var best = 0;
                var bestDistance = float.MaxValue;
                for (var cell = 0; cell < Rows; cell++)
                {
                    RingPoint(CellU(cell), 0f, out var x, out var z, out _, out _);
                    if (z > RingCz)
                    {
                        continue;
                    }

                    var distance = Math.Abs(x - side * 2.9f) + (z > RingCz - RingR * 0.5f ? 5f : 0f);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = cell;
                    }
                }

                JoinCell[sideIndex] = best;
            }
        }

        /// <summary>第 k 个停车位的中心 x</summary>
        public static float SpotX(int k)
        {
            return (k - 3.5f) * SpotWidth;
        }

        /// <summary>第 cell 行在环上的弧长。允许小数，表现层要用带相位的行号。</summary>
        public static float CellU(float cell)
        {
            return cell * RingLength / Rows;
        }

        /// <summary>
        /// 环上弧长 u 处的点。off 是横向偏移，正数向外。切线方向是行进方向。
        /// </summary>
        public static void RingPoint(float u, float off, out float x, out float z, out float tx, out float tz)
        {
            var length = RingLength;
            u = u % length;
            if (u < 0f)
            {
                u += length;
            }

            const float pi = (float)Math.PI;
            float nx;
            float nz;
            if (u < RingA)
            {
                x = u;
                z = RingCz + RingR;
                nx = 0f;
                nz = 1f;
                tx = 1f;
                tz = 0f;
            }
            else if (u < RingA + pi * RingR)
            {
                var g = (u - RingA) / RingR;
                x = RingA + RingR * (float)Math.Sin(g);
                z = RingCz + RingR * (float)Math.Cos(g);
                nx = (float)Math.Sin(g);
                nz = (float)Math.Cos(g);
                tx = (float)Math.Cos(g);
                tz = -(float)Math.Sin(g);
            }
            else if (u < 3f * RingA + pi * RingR)
            {
                x = RingA - (u - RingA - pi * RingR);
                z = RingCz - RingR;
                nx = 0f;
                nz = -1f;
                tx = -1f;
                tz = 0f;
            }
            else if (u < 3f * RingA + 2f * pi * RingR)
            {
                var g = (u - 3f * RingA - pi * RingR) / RingR;
                x = -RingA - RingR * (float)Math.Sin(g);
                z = RingCz - RingR * (float)Math.Cos(g);
                nx = -(float)Math.Sin(g);
                nz = -(float)Math.Cos(g);
                tx = -(float)Math.Cos(g);
                tz = (float)Math.Sin(g);
            }
            else
            {
                x = -RingA + (u - 3f * RingA - 2f * pi * RingR);
                z = RingCz + RingR;
                nx = 0f;
                nz = 1f;
                tx = 1f;
                tz = 0f;
            }

            x += nx * off;
            z += nz * off;
        }

        /// <summary>
        /// 汇入时的先后：队列更长的一股先走，平手走右边。这个规则和时间无关，求解器才能精确建模。
        /// </summary>
        public static int MergeTurn(int left, int right)
        {
            if (right > 0 && right >= left)
            {
                return 1;
            }

            return left > 0 ? 0 : -1;
        }

        /// <summary>颜色下标转 HTML 十六进制</summary>
        public static string ColorOf(int index)
        {
            return index >= 0 && index < ColorHex.Length ? ColorHex[index] : "#FF00FF";
        }
    }
}
