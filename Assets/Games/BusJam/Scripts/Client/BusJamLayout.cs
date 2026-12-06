//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 世界坐标（x 向右、z 向下）和画布坐标的换算
//---------------------------------------------------------------------------------------

using UnityEngine;

namespace BusJam.Client
{
    /// <summary>
    /// 世界坐标 z=-16.5 在画布顶部，z=9.5 在底部。按画布高度算一个统一缩放，
    /// 上面留 HUD，下面留工具栏。静态层和动态层都用它，保证和点选换算一致。
    /// </summary>
    public sealed class BusJamLayout
    {
        /// <summary>可见世界顶部 z</summary>
        public const float WorldTopZ = -16.5f;

        /// <summary>可见世界底部 z</summary>
        public const float WorldBottomZ = 9.5f;

        /// <summary>画布宽（1080 参考）</summary>
        public readonly float Width;

        /// <summary>画布高（高屏会更高）</summary>
        public readonly float Height;

        /// <summary>一个世界单位多少像素</summary>
        public readonly float Scale;

        /// <summary>世界原点在画布上的 x</summary>
        public readonly float CenterX;

        /// <summary>世界顶部在画布上的 y（从顶部算）</summary>
        public readonly float TopY;

        public BusJamLayout(float width, float height)
        {
            Width = Mathf.Max(1f, width);
            Height = Mathf.Max(1f, height);

            var top = 180f;
            var bottom = Height - 210f;
            if (bottom < top + 240f)
            {
                bottom = top + 240f;
            }

            Scale = Mathf.Min(64f, (bottom - top) / (WorldBottomZ - WorldTopZ));
            CenterX = Width * 0.5f;
            TopY = top;
        }

        /// <summary>世界 x/z 转画布坐标（y 从顶部向下）</summary>
        public Vector2 Canvas(float x, float z)
        {
            return new Vector2(CenterX + x * Scale, TopY + (z - WorldTopZ) * Scale);
        }

        /// <summary>画布坐标转世界</summary>
        public Vector2 World(Vector2 canvas)
        {
            return new Vector2(
                (canvas.x - CenterX) / Scale,
                (canvas.y - TopY) / Scale + WorldTopZ);
        }

        /// <summary>画布坐标转 Graphic 局部坐标（y 向上）</summary>
        public Vector2 Local(Vector2 canvas)
        {
            return new Vector2(canvas.x, Height - canvas.y);
        }

        /// <summary>世界坐标直接转 Graphic 局部坐标</summary>
        public Vector2 LocalWorld(float x, float z)
        {
            return Local(Canvas(x, z));
        }

        /// <summary>世界长度转像素</summary>
        public float Px(float world)
        {
            return world * Scale;
        }
    }
}
