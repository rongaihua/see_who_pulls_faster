//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 停车场轮廓：钻石、心形、圆形、六边形、蝴蝶
//---------------------------------------------------------------------------------------

using System;

namespace BusJam.Common
{
    /// <summary>
    /// 把网页版的 fun jam 轮廓函数搬过来。u 向右，v 向下，范围大约 -1..1。
    /// </summary>
    public static class BusJamShapes
    {
        private const float Sqrt2 = 1.41421356f;

        /// <summary>
        /// 生成 w×h 的掩码，1 表示这一格属于停车场。
        /// </summary>
        public static byte[] MaskOf(int w, int h, string shape)
        {
            var mask = new byte[w * h];
            var d = (w + h) / 2f / Sqrt2 * 0.98f;
            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < w; x++)
                {
                    var lx = x + 0.5f - w / 2f;
                    var lz = y + 0.5f - h / 2f;
                    var u = (lx + lz) / Sqrt2 / d;
                    var v = (lz - lx) / Sqrt2 / d;
                    mask[y * w + x] = Hit(shape, u, v) ? (byte)1 : (byte)0;
                }
            }

            return mask;
        }

        /// <summary>
        /// 某个 u/v 是否在轮廓里。未知形状按钻石处理。
        /// </summary>
        public static bool Hit(string shape, float u, float v)
        {
            switch (shape)
            {
                case "heart":
                {
                    var x = u * 1.72f;
                    var y = -v * 1.72f + 0.3f;
                    var q = x * x + y * y - 1f;
                    return q * q * q - x * x * y * y * y <= 0f;
                }

                case "circle":
                    return u * u + v * v <= 0.5f;

                case "hexagon":
                    return Math.Abs(v) <= 0.6f && Math.Abs(u) * 0.866f + Math.Abs(v) * 0.5f <= 0.62f;

                case "butterfly":
                {
                    var body = Math.Abs(u) < 0.09f && Math.Abs(v) < 0.55f;
                    return Circle(u, v, -0.33f, -0.08f, 0.34f)
                        || Circle(u, v, 0.33f, -0.08f, 0.34f)
                        || Circle(u, v, -0.24f, 0.3f, 0.24f)
                        || Circle(u, v, 0.24f, 0.3f, 0.24f)
                        || body;
                }

                default:
                    return true;
            }
        }

        private static bool Circle(float u, float v, float x, float y, float r)
        {
            var dx = u - x;
            var dy = v - y;
            return dx * dx + dy * dy <= r * r;
        }
    }
}
