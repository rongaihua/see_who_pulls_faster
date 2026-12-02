//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 用关卡数据现画像素纹理（选关缩略图 + 游戏里的墙）
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using Tzxc.Common;
using UnityEngine;

namespace Tzxc.Client
{
    /// <summary>
    /// 选关页的 1 像素 1 格缩略图。
    /// </summary>
    public static class TzxcLevelTexture
    {
        private static readonly Dictionary<int, Texture2D> Cache = new Dictionary<int, Texture2D>();

        public static Texture2D Get(TzxcLevel level, byte[] palette)
        {
            if (Cache.TryGetValue(level.Number, out var cached))
            {
                return cached;
            }

            var texture = new Texture2D(level.Width, level.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "Level" + level.Number
            };
            var pixels = new Color32[level.Width * level.Height];
            for (var y = 0; y < level.Height; y++)
            {
                for (var x = 0; x < level.Width; x++)
                {
                    var color = level.Cells[y * level.Width + x];
                    pixels[(level.Height - 1 - y) * level.Width + x] =
                        color == 255 ? new Color32(0, 0, 0, 0) : (Color32)TzxcUi.PaletteColor(palette, color);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            Cache[level.Number] = texture;
            return texture;
        }
    }

    /// <summary>
    /// 游戏里的大墙：每格 4×4 像素，带一点斜角高光，看起来像小方块。
    /// </summary>
    public sealed class TzxcWallTexture
    {
        public const int BlockSize = 4;

        public Texture2D Texture { get; }
        public int Width { get; }
        public int Height { get; }

        private readonly byte[] mPalette;
        private readonly Color32[] mPixels;

        public TzxcWallTexture(TzxcLevel level, byte[] palette)
        {
            Width = level.Width;
            Height = level.Height;
            mPalette = palette;
            Texture = new Texture2D(Width * BlockSize, Height * BlockSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "Wall" + level.Number
            };
            mPixels = new Color32[Texture.width * Texture.height];
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    var color = level.Cells[y * Width + x];
                    if (color != 255)
                    {
                        Paint(x, y, color, false);
                    }
                }
            }

            Texture.SetPixels32(mPixels);
            Texture.Apply(false, false);
        }

        /// <summary>
        /// 吃掉一格：把这一块涂成透明。
        /// </summary>
        public void Clear(int x, int y)
        {
            Paint(x, y, 255, true);
        }

        /// <summary>
        /// 重置一格（用于重开）。
        /// </summary>
        public void Restore(int x, int y, byte color)
        {
            Paint(x, y, color, true);
        }

        public void Apply()
        {
            Texture.SetPixels32(mPixels);
            Texture.Apply(false, false);
        }

        private void Paint(int x, int y, byte color, bool apply)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
            {
                return;
            }

            var size = BlockSize;
            var startX = x * size;
            var startY = (Height - 1 - y) * size;
            var empty = color == 255;
            var baseColor = empty ? new Color32(0, 0, 0, 0) : (Color32)TzxcUi.PaletteColor(mPalette, color);
            var light = empty ? baseColor : (Color32)Color.Lerp(baseColor, Color.white, 0.28f);
            var dark = empty ? baseColor : (Color32)Color.Lerp(baseColor, Color.black, 0.22f);

            for (var py = 0; py < size; py++)
            {
                for (var px = 0; px < size; px++)
                {
                    Color32 value;
                    if (empty)
                    {
                        value = baseColor;
                    }
                    else if (py == 0)
                    {
                        value = light;
                    }
                    else if (py == size - 1)
                    {
                        value = dark;
                    }
                    else
                    {
                        value = px == size - 1 ? dark : baseColor;
                    }

                    mPixels[(startY + py) * Texture.width + startX + px] = value;
                }
            }

            if (apply)
            {
                Apply();
            }
        }
    }
}
