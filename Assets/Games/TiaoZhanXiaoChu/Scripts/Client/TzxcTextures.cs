//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 用关卡数据现画像素纹理（选关缩略图 + 游戏里的墙）
//---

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

        /// <summary>
        /// 一关一张缩略图，按关号缓存。空格透明，行序翻成纹理向上。
        /// </summary>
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

        /// <summary>
        /// 入口销毁时清掉缩略图。缓存只活在这一次进游戏里，关掉要还原生纹理。
        /// </summary>
        public static void Clear()
        {
            foreach (var pair in Cache)
            {
                DestroyOwned(pair.Value);
            }

            Cache.Clear();
        }

        /// <summary>
        /// 运行中 Destroy，编辑器里立刻销毁。
        /// </summary>
        internal static void DestroyOwned(Object owned)
        {
            if (owned == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(owned);
            }
            else
            {
                Object.DestroyImmediate(owned);
            }
        }
    }

    /// <summary>
    /// 游戏里的大墙：每格 4×4 像素，带一点斜角高光，看起来像小方块。
    /// </summary>
    public sealed class TzxcWallTexture
    {
        public const int BlockSize = 4;

        public Texture2D Texture => mTexture;
        public int Width { get; }
        public int Height { get; }

        private readonly byte[] mPalette;
        private Texture2D mTexture;
        private Color32[] mPixels;

        /// <summary>
        /// 按关卡铺一张带斜角的墙纹理。像素先写在缓冲里。
        /// </summary>
        public TzxcWallTexture(TzxcLevel level, byte[] palette)
        {
            Width = level.Width;
            Height = level.Height;
            mPalette = palette;
            mTexture = new Texture2D(Width * BlockSize, Height * BlockSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "Wall" + level.Number
            };
            mPixels = new Color32[mTexture.width * mTexture.height];
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    var color = level.Cells[y * Width + x];
                    if (color != 255)
                    {
                        Paint(x, y, color);
                    }
                }
            }

            mTexture.SetPixels32(mPixels);
            mTexture.Apply(false, false);
        }

        /// <summary>
        /// 关卡界面销毁时还掉这张运行时纹理。只丢掉 C# 引用不会释放显存。
        /// </summary>
        public void Release()
        {
            mPixels = null;
            var texture = mTexture;
            mTexture = null;
            TzxcLevelTexture.DestroyOwned(texture);
        }

        /// <summary>
        /// 吃掉一格：只改像素缓冲。上传由调用方在这一帧结束时 Apply 一次。
        /// </summary>
        public void Clear(int x, int y)
        {
            Paint(x, y, 255);
        }

        /// <summary>
        /// 重置一格（用于重开）。同样不在这里上传。
        /// </summary>
        public void Restore(int x, int y, byte color)
        {
            Paint(x, y, color);
        }

        /// <summary>
        /// 把这一帧改过的像素一次上传。
        /// </summary>
        public void Apply()
        {
            if (mTexture == null || mPixels == null)
            {
                return;
            }

            mTexture.SetPixels32(mPixels);
            mTexture.Apply(false, false);
        }

        /// <summary>
        /// 画一格 4×4。空格全透明，实格上沿亮、下沿和右边暗。
        /// </summary>
        private void Paint(int x, int y, byte color)
        {
            if (mTexture == null || mPixels == null || x < 0 || y < 0 || x >= Width || y >= Height)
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

                    mPixels[(startY + py) * mTexture.width + startX + px] = value;
                }
            }
        }
    }
}
