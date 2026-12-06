//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 运行时生成的贴图集：圆角矩形、圆点、箭头、纯色
//---------------------------------------------------------------------------------------

using UnityEngine;

namespace BusJam.Client
{
    /// <summary>
    /// 本游戏不带美术资源，全部形状在运行时画进一张 256×256 的图集：
    /// 圆角矩形（按钮/车身）、圆点（乘客）、箭头（车顶）、纯色（地砖）。
    /// 这样 uGUI 和自绘网格可以共用一张贴图，只有一个材质。
    /// </summary>
    public static class BusJamArt
    {
        /// <summary>图集边长</summary>
        public const int AtlasSize = 256;

        private static Texture2D sAtlas;
        private static Sprite sSolid;
        private static Sprite sRound;
        private static Sprite sCircle;
        private static Sprite sArrow;

        /// <summary>纯色块</summary>
        public static readonly Rect SolidRect = new Rect(4f, 4f, 32f, 32f);

        /// <summary>圆角矩形，九宫格用</summary>
        public static readonly Rect RoundRect = new Rect(44f, 4f, 72f, 72f);

        /// <summary>圆点</summary>
        public static readonly Rect CircleRect = new Rect(124f, 4f, 72f, 72f);

        /// <summary>箭头</summary>
        public static readonly Rect ArrowRect = new Rect(204f, 4f, 40f, 40f);

        /// <summary>图集贴图</summary>
        public static Texture2D Atlas
        {
            get
            {
                Ensure();
                return sAtlas;
            }
        }

        public static Sprite Solid
        {
            get
            {
                Ensure();
                return sSolid;
            }
        }

        public static Sprite Round
        {
            get
            {
                Ensure();
                return sRound;
            }
        }

        public static Sprite Circle
        {
            get
            {
                Ensure();
                return sCircle;
            }
        }

        public static Sprite Arrow
        {
            get
            {
                Ensure();
                return sArrow;
            }
        }

        /// <summary>某块图在 0..1 UV 里的范围：xMin,yMin,xMax,yMax</summary>
        public static Vector4 Uv(BusJamShape shape)
        {
            var rect = shape == BusJamShape.Circle ? CircleRect
                : shape == BusJamShape.Round ? RoundRect
                : shape == BusJamShape.Arrow ? ArrowRect
                : SolidRect;
            return new Vector4(
                rect.x / AtlasSize,
                rect.y / AtlasSize,
                (rect.x + rect.width) / AtlasSize,
                (rect.y + rect.height) / AtlasSize);
        }

        /// <summary>第一次用的时候画图集</summary>
        private static void Ensure()
        {
            if (sAtlas != null)
            {
                return;
            }

            var pixels = new Color32[AtlasSize * AtlasSize];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(255, 255, 255, 0);
            }

            FillSolid(pixels);
            FillRound(pixels);
            FillCircle(pixels);
            FillArrow(pixels);

            sAtlas = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false)
            {
                name = "BusJamAtlas",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            sAtlas.SetPixels32(pixels);
            sAtlas.Apply(false, false);

            sSolid = MakeSprite(SolidRect, Vector4.zero);
            sRound = MakeSprite(RoundRect, new Vector4(22f, 22f, 22f, 22f));
            sCircle = MakeSprite(CircleRect, Vector4.zero);
            sArrow = MakeSprite(ArrowRect, Vector4.zero);
        }

        private static Sprite MakeSprite(Rect rect, Vector4 border)
        {
            return Sprite.Create(sAtlas, rect, new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, border);
        }

        private static void FillSolid(Color32[] pixels)
        {
            for (var y = (int)SolidRect.y; y < SolidRect.y + SolidRect.height; y++)
            {
                for (var x = (int)SolidRect.x; x < SolidRect.x + SolidRect.width; x++)
                {
                    pixels[y * AtlasSize + x] = new Color32(255, 255, 255, 255);
                }
            }
        }

        private static void FillRound(Color32[] pixels)
        {
            const float radius = 20f;
            var left = RoundRect.x + 2f;
            var bottom = RoundRect.y + 2f;
            var size = RoundRect.width - 4f;
            for (var y = 0; y < RoundRect.height; y++)
            {
                for (var x = 0; x < RoundRect.width; x++)
                {
                    var px = left + x + 0.5f;
                    var py = bottom + y + 0.5f;
                    var dx = Mathf.Max(Mathf.Abs(px - (left + size * 0.5f)) - (size * 0.5f - radius), 0f);
                    var dy = Mathf.Max(Mathf.Abs(py - (bottom + size * 0.5f)) - (size * 0.5f - radius), 0f);
                    var distance = Mathf.Sqrt(dx * dx + dy * dy);
                    var alpha = Mathf.Clamp01(radius - distance + 0.5f);
                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    var index = (int)(RoundRect.y + y) * AtlasSize + (int)(RoundRect.x + x);
                    pixels[index] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }
        }

        private static void FillCircle(Color32[] pixels)
        {
            const float radius = 34f;
            var centerX = CircleRect.x + CircleRect.width * 0.5f;
            var centerY = CircleRect.y + CircleRect.height * 0.5f;
            for (var y = 0; y < CircleRect.height; y++)
            {
                for (var x = 0; x < CircleRect.width; x++)
                {
                    var dx = CircleRect.x + x + 0.5f - centerX;
                    var dy = CircleRect.y + y + 0.5f - centerY;
                    var distance = Mathf.Sqrt(dx * dx + dy * dy);
                    var alpha = Mathf.Clamp01(radius - distance + 0.5f);
                    if (alpha <= 0f)
                    {
                        continue;
                    }

                    var index = (int)(CircleRect.y + y) * AtlasSize + (int)(CircleRect.x + x);
                    pixels[index] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }
        }

        private static void FillArrow(Color32[] pixels)
        {
            // 一个朝上的三角，车顶箭头
            var ax = ArrowRect.x + ArrowRect.width * 0.5f;
            var ay = ArrowRect.y + ArrowRect.height * 0.92f;
            var bx = ArrowRect.x + ArrowRect.width * 0.08f;
            var by = ArrowRect.y + ArrowRect.height * 0.14f;
            var cx = ArrowRect.x + ArrowRect.width * 0.92f;
            var cy = ArrowRect.y + ArrowRect.height * 0.14f;
            for (var y = 0; y < ArrowRect.height; y++)
            {
                for (var x = 0; x < ArrowRect.width; x++)
                {
                    var px = ArrowRect.x + x + 0.5f;
                    var py = ArrowRect.y + y + 0.5f;
                    if (!InsideTriangle(px, py, ax, ay, bx, by, cx, cy))
                    {
                        continue;
                    }

                    var index = (int)(ArrowRect.y + y) * AtlasSize + (int)(ArrowRect.x + x);
                    pixels[index] = new Color32(255, 255, 255, 255);
                }
            }
        }

        private static bool InsideTriangle(float px, float py, float ax, float ay, float bx, float by, float cx,
            float cy)
        {
            var d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            var d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            var d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            var haveNeg = d1 < 0f || d2 < 0f || d3 < 0f;
            var havePos = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(haveNeg && havePos);
        }
    }
}
