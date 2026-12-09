//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 赛道中线。点在开局时定好，比赛里只读
//---

using System;

namespace Race.Common
{

    /// <summary>一条封闭赛道。中线点顺时针或逆时针绕一圈，最后一点回到第一点。</summary>
    public sealed class RaceTrack
    {

        /// <summary>要跑的圈数。</summary>
        public const int Laps = 3;

        /// <summary>中线点的横坐标。</summary>
        public readonly float[] X;

        /// <summary>中线点的纵坐标。</summary>
        public readonly float[] Y;

        /// <summary>中线有几个点。</summary>
        public readonly int Count;

        /// <summary>赛道全宽。车心离中线超过一半就会被拉回来。</summary>
        public readonly float Width;

        /// <summary>主页上的名字。</summary>
        public readonly string Name;

        /// <summary>含路宽的包围盒，界面缩放用。</summary>
        public readonly float MinX;

        /// <summary>含路宽的包围盒。</summary>
        public readonly float MinY;

        /// <summary>含路宽的包围盒。</summary>
        public readonly float MaxX;

        /// <summary>含路宽的包围盒。</summary>
        public readonly float MaxY;

        /// <summary>用已经分配好的中线点建一条赛道。</summary>
        public RaceTrack(string name, float[] x, float[] y, float width)
        {
            Name = name;
            X = x;
            Y = y;
            Count = x.Length;
            Width = width;
            var minX = x[0];
            var minY = y[0];
            var maxX = x[0];
            var maxY = y[0];
            for (var i = 1; i < Count; i++)
            {
                if (x[i] < minX)
                {
                    minX = x[i];
                }

                if (y[i] < minY)
                {
                    minY = y[i];
                }

                if (x[i] > maxX)
                {
                    maxX = x[i];
                }

                if (y[i] > maxY)
                {
                    maxY = y[i];
                }
            }

            var pad = width * 0.5f;
            MinX = minX - pad;
            MinY = minY - pad;
            MaxX = maxX + pad;
            MaxY = maxY + pad;
        }
    }

    /// <summary>八条赛道。第一次用到时铺好，之后只读。</summary>
    public static class RaceTracks
    {

        /// <summary>赛道条数。</summary>
        public const int Count = 8;

        private static readonly RaceTrack[] All = Build();

        /// <summary>第 index 条，从 0 开始。</summary>
        public static RaceTrack Get(int index)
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

        private static RaceTrack[] Build()
        {
            return new[]
            {
                Oval("椭圆", 230f, 430f, 116f, 48),
                Stadium("长环", 520f, 168f, 112f, 56),
                Oval("弯月", 250f, 400f, 120f, 52, 42f),
                Rounded("圆角", Rect(), 4, 118f),
                Oval("发卡", 150f, 470f, 128f, 60),
                Rounded("方环", Square(), 3, 124f),
                Rounded("五边", Pentagon(), 3, 122f),
                Oval("大圈", 300f, 460f, 130f, 56)
            };
        }

        private static float[] Rect()
        {
            var raw = new[]
            {
                280f, 460f, 280f, -460f, -280f, -460f, -280f, 460f
            };
            for (var i = 0; i < raw.Length; i += 2)
            {
                var across = raw[i];
                raw[i] = raw[i + 1];
                raw[i + 1] = -across;
            }

            return raw;
        }

        private static float[] Square()
        {
            return new[]
            {
                340f, 340f, 340f, -340f, -340f, -340f, -340f, 340f
            };
        }

        private static float[] Pentagon()
        {
            var raw = new float[10];
            for (var i = 0; i < 5; i++)
            {
                var a = -Math.PI * 0.5 + i * Math.PI * 2.0 / 5.0;
                raw[i * 2] = (float)(Math.Cos(a) * 400.0);
                raw[i * 2 + 1] = (float)(Math.Sin(a) * 400.0);
            }

            return raw;
        }

        private static RaceTrack Oval(string name, float rx, float ry, float width, int n, float wobble)
        {
            var x = new float[n];
            var y = new float[n];
            for (var i = 0; i < n; i++)
            {
                var t = i * Math.PI * 2.0 / n;
                x[i] = (float)(Math.Cos(t) * rx + Math.Sin(t * 2.0) * wobble);
                y[i] = (float)(Math.Sin(t) * ry);
            }

            Widen(x, y);
            return new RaceTrack(name, x, y, width);
        }

        private static RaceTrack Oval(string name, float rx, float ry, float width, int n)
        {
            return Oval(name, rx, ry, width, n, 0f);
        }

        private static RaceTrack Stadium(string name, float straight, float radius, float width, int n)
        {
            var x = new float[n];
            var y = new float[n];
            var cap = Math.PI * radius;
            var total = straight * 2f + cap * 2.0;
            var half = straight * 0.5f;
            for (var i = 0; i < n; i++)
            {
                var d = total * i / n;
                if (d < straight)
                {
                    x[i] = radius;
                    y[i] = (float)(-half + d);
                }
                else if (d < straight + cap)
                {
                    var a = (d - straight) / radius;
                    x[i] = (float)(Math.Cos(a) * radius);
                    y[i] = (float)(half + Math.Sin(a) * radius);
                }
                else if (d < straight * 2f + cap)
                {
                    x[i] = -radius;
                    y[i] = (float)(half - (d - straight - cap));
                }
                else
                {
                    var a = (d - straight * 2f - cap) / radius;
                    x[i] = (float)(-Math.Cos(a) * radius);
                    y[i] = (float)(-half - Math.Sin(a) * radius);
                }
            }

            Widen(x, y);
            return new RaceTrack(name, x, y, width);
        }

        /// <summary>把竖长的中线转成横长，赛道形状不变。</summary>
        private static void Widen(float[] x, float[] y)
        {
            for (var i = 0; i < x.Length; i++)
            {
                var across = x[i];
                x[i] = y[i];
                y[i] = -across;
            }
        }

        private static RaceTrack Rounded(string name, float[] xy, int times, float width)
        {
            var n = xy.Length / 2;
            var x = new float[n];
            var y = new float[n];
            for (var i = 0; i < n; i++)
            {
                x[i] = xy[i * 2];
                y[i] = xy[i * 2 + 1];
            }

            for (var t = 0; t < times; t++)
            {
                var nx = new float[n * 2];
                var ny = new float[n * 2];
                for (var i = 0; i < n; i++)
                {
                    var j = i + 1;
                    if (j >= n)
                    {
                        j = 0;
                    }

                    nx[i * 2] = x[i] * 0.75f + x[j] * 0.25f;
                    ny[i * 2] = y[i] * 0.75f + y[j] * 0.25f;
                    nx[i * 2 + 1] = x[i] * 0.25f + x[j] * 0.75f;
                    ny[i * 2 + 1] = y[i] * 0.25f + y[j] * 0.75f;
                }

                x = nx;
                y = ny;
                n *= 2;
            }

            return new RaceTrack(name, x, y, width);
        }
    }
}
