//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 停车场（转 45 度）的摆放和坐标换算
//---------------------------------------------------------------------------------------

using System;

namespace BusJam.Common
{
    /// <summary>
    /// 停车场按 45 度斜放。这里把网页版 setupLevel 里的缩放和中心算法搬过来，
    /// 让 36 关的轮廓和车辆位置和网页版一致。
    /// </summary>
    public sealed class BusJamJamLayout
    {
        private const float Sqrt2 = 1.41421356f;

        /// <summary>停车场格子掩码</summary>
        public byte[] Mask;

        /// <summary>一格多宽（世界单位）</summary>
        public float Scale;

        /// <summary>停车场中心 x</summary>
        public float CenterX;

        /// <summary>停车场中心 z</summary>
        public float CenterZ;

        /// <summary>停车场底部 z</summary>
        public float Bottom;

        /// <summary>按关卡数据算缩放和中心</summary>
        public static BusJamJamLayout Create(BusJamLevel level)
        {
            var layout = new BusJamJamLayout();
            layout.Mask = BusJamShapes.MaskOf(level.W, level.H, level.Shape);

            var u0 = float.MaxValue;
            var u1 = float.MinValue;
            var v0 = float.MaxValue;
            var v1 = float.MinValue;
            for (var y = 0; y < level.H; y++)
            {
                for (var x = 0; x < level.W; x++)
                {
                    if (layout.Mask[y * level.W + x] == 0)
                    {
                        continue;
                    }

                    var lx = x + 0.5f - level.W / 2f;
                    var lz = y + 0.5f - level.H / 2f;
                    var u = (lx + lz) / Sqrt2;
                    var v = (lz - lx) / Sqrt2;
                    if (u < u0)
                    {
                        u0 = u;
                    }

                    if (u > u1)
                    {
                        u1 = u;
                    }

                    if (v < v0)
                    {
                        v0 = v;
                    }

                    if (v > v1)
                    {
                        v1 = v;
                    }
                }
            }

            if (u0 > u1)
            {
                u0 = u1 = 0f;
                v0 = v1 = 0f;
            }

            layout.Scale = Math.Min(0.8f, BusJamConst.JamWidth / (u1 - u0 + 1.6f));
            layout.CenterX = -layout.Scale * (u0 + u1) / 2f;
            layout.CenterZ = BusJamConst.JamTop + 0.35f - layout.Scale * (v0 - 0.8f);
            layout.Bottom = layout.CenterZ + layout.Scale * (v1 + 0.8f) + 0.3f;
            return layout;
        }

        /// <summary>停车场局部坐标（格为单位的中心）转世界坐标</summary>
        public void CellToWorld(float lx, float lz, out float x, out float z)
        {
            x = CenterX + Scale * (lx + lz) / Sqrt2;
            z = CenterZ + Scale * (lz - lx) / Sqrt2;
        }

        /// <summary>世界坐标反算格号，超出范围时返回的格号也会超</summary>
        public void WorldToCell(float x, float z, int w, int h, out int ix, out int iy)
        {
            var u = (x - CenterX) / Scale;
            var v = (z - CenterZ) / Scale;
            var lx = (u - v) / Sqrt2;
            var lz = (u + v) / Sqrt2;
            ix = (int)Math.Floor(lx + w / 2f);
            iy = (int)Math.Floor(lz + h / 2f);
        }

        /// <summary>车辆中心（世界坐标）</summary>
        public void VehicleCenter(BusJamVehicle v, int w, int h, out float x, out float z)
        {
            BusJamRules.Dxy(v.Dir, out var dx, out var dy);
            var lx = v.X + 0.5f - w / 2f - dx * (v.Len - 1) / 2f;
            var lz = v.Y + 0.5f - h / 2f - dy * (v.Len - 1) / 2f;
            CellToWorld(lx, lz, out x, out z);
        }

        /// <summary>
        /// 车辆在画布局部坐标（y 向上）里的朝向角，度。四边形的长边沿局部 x 轴。
        /// </summary>
        public float VehicleAngle(BusJamVehicle v)
        {
            BusJamRules.Dxy(v.Dir, out var dx, out var dy);
            var u = (dx + dy) / Sqrt2;
            var vv = (dy - dx) / Sqrt2;
            return (float)Math.Atan2(-vv, u) * (180f / (float)Math.PI);
        }

        /// <summary>车身长（世界单位）</summary>
        public static float VehicleLength(BusJamVehicle v)
        {
            return v.Len * 0.94f - 0.14f;
        }

        /// <summary>车身宽（世界单位）</summary>
        public const float VehicleWidth = 0.8f;
    }
}
