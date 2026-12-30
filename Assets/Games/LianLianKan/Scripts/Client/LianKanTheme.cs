//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看主题。每个主题一个目录，配色和牌面图都在这一份里
//---

using System.Collections.Generic;
using System.Globalization;
using LianLianKan.Common;
using UnityEngine;

namespace LianLianKan.Client
{

    /// <summary>
    /// 一份主题的配色。颜色在加载时写进这一份，界面只读，不另抄一份。
    /// </summary>
    public sealed class LianKanTheme
    {

        private readonly Color[] mColors;
        private readonly Color[] mTiles;
        private Sprite[] mSprites;
        private bool mSpritesLoaded;

        /// <summary>目录名，也是存档里记的 id。</summary>
        public string Id { get; }

        /// <summary>主页上显示的名字。</summary>
        public string Name { get; }

        /// <summary>主页上的排列顺序，小的在前。</summary>
        public int Order { get; }

        /// <summary>相机底色。</summary>
        public Color Background => mColors[0];

        /// <summary>标题和状态的字色。</summary>
        public Color Text => mColors[1];

        /// <summary>按钮和牌上的字色。</summary>
        public Color Mark => mColors[2];

        /// <summary>选中那张牌的底色。</summary>
        public Color Selected => mColors[3];

        /// <summary>选中那张牌的字色。</summary>
        public Color SelectedMark => mColors[4];

        /// <summary>继续按钮。</summary>
        public Color Continue => mColors[5];

        /// <summary>当前这一关。</summary>
        public Color Current => mColors[6];

        /// <summary>已经通过的关。</summary>
        public Color Cleared => mColors[7];

        /// <summary>已解锁、还没打过的关。</summary>
        public Color Open => mColors[8];

        /// <summary>还没解锁的关。</summary>
        public Color Locked => mColors[9];

        /// <summary>局内普通按钮。</summary>
        public Color Button => mColors[10];

        /// <summary>下一关。</summary>
        public Color Next => mColors[11];

        /// <summary>按不了的按钮。</summary>
        public Color Disabled => mColors[12];

        /// <summary>提示字。</summary>
        public Color Notice => mColors[13];

        /// <summary>选关列表的底。</summary>
        public Color Panel => mColors[14];

        /// <summary>
        /// 没有牌面图时用的底色。图案从 1 开始。
        /// </summary>
        public Color Tile(int type)
        {
            if (type <= 0 || type > mTiles.Length)
            {
                return Mark;
            }

            return mTiles[type - 1];
        }

        /// <summary>
        /// 这一关这一图案用的牌面。图按文件名排好，关卡号决定从哪一张开始，同一关始终是同一批。
        /// 没有图时是 null，界面退回底色。
        /// </summary>
        public Sprite TileSprite(int type, int shift)
        {
            EnsureSprites();
            var count = mSprites.Length;
            if (count == 0 || type <= 0)
            {
                return null;
            }

            var start = shift % count;
            if (start < 0)
            {
                start += count;
            }

            return mSprites[(start + type - 1) % count];
        }

        internal LianKanTheme(string id, string name, int order, Color[] colors, Color[] tiles, Sprite[] sprites)
        {
            Id = id;
            Name = name;
            Order = order;
            mColors = colors;
            mTiles = tiles;
            mSprites = sprites;
            mSpritesLoaded = sprites != null;
        }

        /// <summary>牌面图第一次用到才读。主页只看配色，不把全部主题图一次拉进来。</summary>
        private void EnsureSprites()
        {
            if (mSpritesLoaded)
            {
                return;
            }

            mSpritesLoaded = true;
            mSprites = LianKanThemes.LoadSprites(Id) ?? System.Array.Empty<Sprite>();
        }
    }

    /// <summary>
    /// 从 <c>Resources/LianLianKan/Themes/&lt;目录名&gt;</c> 读全部主题。一个目录一份，会话里只读一次。
    /// </summary>
    public static class LianKanThemes
    {

        /// <summary>没选过、或选中的目录已经不在时，用这个。</summary>
        public const string DefaultId = "Round";

        private const string Root = "LianLianKan/Themes";

        private static LianKanTheme[] mThemes = System.Array.Empty<LianKanTheme>();
        private static bool mLoaded;

        /// <summary>主题数量。</summary>
        public static int Count => mThemes.Length;

        /// <summary>按下标取。调用方保证下标有效。</summary>
        public static LianKanTheme At(int index)
        {
            return mThemes[index];
        }

        /// <summary>按目录名找。没有就是 null。</summary>
        public static LianKanTheme Find(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            for (var i = 0; i < mThemes.Length; i++)
            {
                if (mThemes[i].Id == id)
                {
                    return mThemes[i];
                }
            }

            return null;
        }

        /// <summary>默认主题。一个目录都没有时，退回内置的经典配色。</summary>
        public static LianKanTheme Default
        {
            get
            {
                var found = Find(DefaultId);
                if (found != null)
                {
                    return found;
                }

                if (mThemes.Length > 0)
                {
                    return mThemes[0];
                }

                return Builtin();
            }
        }

        /// <summary>读全部主题目录。已经读过就不再读。</summary>
        public static void Load()
        {
            if (mLoaded)
            {
                return;
            }

            mLoaded = true;
            var assets = Resources.LoadAll<TextAsset>(Root);
            var list = new List<LianKanTheme>(assets.Length);
            for (var i = 0; i < assets.Length; i++)
            {
                var theme = Parse(assets[i]);
                if (theme == null || FindIn(list, theme.Id) != null)
                {
                    continue;
                }

                list.Add(theme);
            }

            for (var i = 1; i < list.Count; i++)
            {
                var item = list[i];
                var j = i;
                while (j > 0 && Ahead(list[j - 1], item))
                {
                    list[j] = list[j - 1];
                    j--;
                }

                list[j] = item;
            }

            if (list.Count == 0)
            {
                list.Add(Builtin());
            }

            mThemes = list.ToArray();
        }

        private static bool Ahead(LianKanTheme left, LianKanTheme right)
        {
            if (left.Order != right.Order)
            {
                return left.Order > right.Order;
            }

            return string.CompareOrdinal(left.Id, right.Id) > 0;
        }

        private static LianKanTheme FindIn(List<LianKanTheme> list, string id)
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (list[i].Id == id)
                {
                    return list[i];
                }
            }

            return null;
        }

        private static LianKanTheme Parse(TextAsset asset)
        {
            if (asset == null || string.IsNullOrEmpty(asset.text))
            {
                return null;
            }

            var colors = ClassicColors();
            var tiles = ClassicTiles();
            var name = asset.name;
            var order = 100;
            var tileCount = 0;
            var lines = asset.text.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }

                var cut = line.IndexOf('=');
                if (cut <= 0)
                {
                    continue;
                }

                var key = line.Substring(0, cut).Trim();
                var value = line.Substring(cut + 1).Trim();
                if (key == "name")
                {
                    if (value.Length > 0)
                    {
                        name = value;
                    }

                    continue;
                }

                if (key == "order")
                {
                    if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                    {
                        order = parsed;
                    }

                    continue;
                }

                if (!TryColor(value, out var color))
                {
                    continue;
                }

                if (key == "tile")
                {
                    if (tileCount < tiles.Length)
                    {
                        tiles[tileCount++] = color;
                    }

                    continue;
                }

                var slot = Slot(key);
                if (slot >= 0)
                {
                    colors[slot] = color;
                }
            }

            return new LianKanTheme(asset.name, name, order, colors, tiles, null);
        }

        internal static Sprite[] LoadSprites(string id)
        {
            var loaded = Resources.LoadAll<Sprite>(Root + "/" + id);
            var count = 0;
            for (var i = 0; i < loaded.Length; i++)
            {
                if (loaded[i] != null)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return System.Array.Empty<Sprite>();
            }

            var sprites = new Sprite[count];
            var filled = 0;
            for (var i = 0; i < loaded.Length; i++)
            {
                if (loaded[i] != null)
                {
                    sprites[filled++] = loaded[i];
                }
            }

            for (var i = 1; i < sprites.Length; i++)
            {
                var item = sprites[i];
                var j = i;
                while (j > 0 && string.CompareOrdinal(sprites[j - 1].name, item.name) > 0)
                {
                    sprites[j] = sprites[j - 1];
                    j--;
                }

                sprites[j] = item;
            }

            return sprites;
        }

        private static int Slot(string key)
        {
            switch (key)
            {
                case "background": return 0;
                case "text": return 1;
                case "mark": return 2;
                case "selected": return 3;
                case "selectedMark": return 4;
                case "continue": return 5;
                case "current": return 6;
                case "cleared": return 7;
                case "open": return 8;
                case "locked": return 9;
                case "button": return 10;
                case "next": return 11;
                case "disabled": return 12;
                case "notice": return 13;
                case "panel": return 14;
                default: return -1;
            }
        }

        private static bool TryColor(string text, out Color color)
        {
            color = Color.white;
            var parts = text.Split(',');
            if (parts.Length < 3)
            {
                return false;
            }

            if (!float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var r) ||
                !float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var g) ||
                !float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var b))
            {
                return false;
            }

            var a = 1f;
            if (parts.Length >= 4 &&
                !float.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out a))
            {
                return false;
            }

            color = new Color(r, g, b, a);
            return true;
        }

        private static LianKanTheme Builtin()
        {
            return new LianKanTheme(DefaultId, "圆角", 0, ClassicColors(), ClassicTiles(), System.Array.Empty<Sprite>());
        }

        private static Color[] ClassicColors()
        {
            return new[]
            {
                new Color(0.16f, 0.20f, 0.28f),
                Color.white,
                Color.white,
                Color.white,
                new Color(0.15f, 0.18f, 0.24f),
                new Color(0.30f, 0.62f, 0.42f),
                new Color(0.25f, 0.55f, 0.86f),
                new Color(0.22f, 0.42f, 0.34f),
                new Color(0.22f, 0.28f, 0.38f),
                new Color(0.14f, 0.16f, 0.20f),
                new Color(0.22f, 0.28f, 0.38f),
                new Color(0.30f, 0.62f, 0.42f),
                new Color(0.16f, 0.18f, 0.22f),
                new Color(0.95f, 0.62f, 0.20f),
                new Color(0f, 0f, 0f, 0.18f),
            };
        }

        private static Color[] ClassicTiles()
        {
            return new Color[LianKanBoard.MaxTypes]
            {
                new Color(0.90f, 0.33f, 0.31f),
                new Color(0.95f, 0.62f, 0.20f),
                new Color(0.95f, 0.82f, 0.25f),
                new Color(0.30f, 0.70f, 0.40f),
                new Color(0.25f, 0.55f, 0.86f),
                new Color(0.62f, 0.40f, 0.82f),
                new Color(0.90f, 0.45f, 0.65f),
                new Color(0.20f, 0.72f, 0.72f),
            };
        }
    }
}
