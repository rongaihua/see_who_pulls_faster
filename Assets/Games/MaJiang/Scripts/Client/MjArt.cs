//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: FluffyStuff 的 Regular 牌面，以及桌上用的头像。打开时读一次
//---

using MaJiang.Common;
using UnityEngine;

namespace MaJiang.Client
{

    /// <summary>牌面图。某张没有就返回空，界面退回字牌。</summary>
    public static class MjArt
    {

        private static readonly string[] Names =
        {
            "Man1", "Man2", "Man3", "Man4", "Man5", "Man6", "Man7", "Man8", "Man9",
            "Sou1", "Sou2", "Sou3", "Sou4", "Sou5", "Sou6", "Sou7", "Sou8", "Sou9",
            "Pin1", "Pin2", "Pin3", "Pin4", "Pin5", "Pin6", "Pin7", "Pin8", "Pin9",
            "Ton", "Nan", "Shaa", "Pei", "Chun", "Hatsu", "Haku"
        };

        private static Sprite[] sFace;

        private static Sprite sFront;

        private static Sprite sBack;

        private static Sprite sTable;

        private static Sprite[] sAvatar;

        private static bool sReady;

        /// <summary>一共几张头像。</summary>
        public const int AvatarCount = 16;

        private static readonly string[] AvatarNames =
        {
            "boy_01_sakura", "boy_02_moonlight", "boy_03_window_sunlight", "boy_04_pastel_dusk",
            "boy_05_starry_night", "boy_06_summer_sky", "boy_07_winter_snow", "boy_08_autumn_leaves",
            "girl_01_sakura", "girl_02_moonlight", "girl_03_window_sunlight", "girl_04_sunset_daisy",
            "girl_05_starry_night", "girl_06_ocean_sky", "girl_07_winter_snow", "girl_08_autumn_maple"
        };

        /// <summary>这一张的花色。没有图就返回空。白板的花色是空的，要垫在牌底上。</summary>
        public static Sprite Face(byte tile)
        {
            Load();
            if (tile >= MjTile.KindCount)
            {
                return null;
            }

            return sFace[tile];
        }

        /// <summary>象牙色牌底。花色画在它上面。</summary>
        public static Sprite Front()
        {
            Load();
            return sFront;
        }

        /// <summary>扣着的牌背。</summary>
        public static Sprite Back()
        {
            Load();
            return sBack;
        }

        /// <summary>牌桌绿毡。没有图就返回空，界面退回纯色。</summary>
        public static Sprite Table()
        {
            Load();
            return sTable;
        }

        /// <summary>把头像编号收进 0 到 15。</summary>
        public static int ClampFace(int face)
        {
            if (face < 0 || face >= AvatarCount)
            {
                return 0;
            }

            return face;
        }

        /// <summary>这一张头像。没有图就返回空。</summary>
        public static Sprite Avatar(int face)
        {
            Load();
            face = ClampFace(face);
            return sAvatar[face];
        }

        /// <summary>从 prefer 起找一张还没被占用的头像。taken 里负数不算占用。</summary>
        public static int FreeFace(int[] taken, int n, int prefer)
        {
            prefer = ClampFace(prefer);
            for (var step = 0; step < AvatarCount; step++)
            {
                var face = (prefer + step) % AvatarCount;
                var used = false;
                if (taken != null)
                {
                    for (var i = 0; i < n && i < taken.Length; i++)
                    {
                        if (taken[i] == face)
                        {
                            used = true;
                            break;
                        }
                    }
                }

                if (!used)
                {
                    return face;
                }
            }

            return prefer;
        }

        private static void Load()
        {
            if (sReady)
            {
                return;
            }

            sReady = true;
            sFace = new Sprite[MjTile.KindCount];
            for (var i = 0; i < Names.Length; i++)
            {
                sFace[i] = Resources.Load<Sprite>("MaJiang/Tiles/" + Names[i]);
            }

            sFront = Resources.Load<Sprite>("MaJiang/Tiles/Front");
            sBack = Resources.Load<Sprite>("MaJiang/Tiles/Back");
            sTable = Resources.Load<Sprite>("MaJiang/Table/Felt");
            sAvatar = new Sprite[AvatarCount];
            for (var i = 0; i < AvatarCount; i++)
            {
                sAvatar[i] = Resources.Load<Sprite>("MaJiang/Avatars/" + AvatarNames[i]);
            }
        }

        /// <summary>离开这一局时丢掉牌面引用。</summary>
        public static void Clear()
        {
            sFace = null;
            sFront = null;
            sBack = null;
            sTable = null;
            sAvatar = null;
            sReady = false;
        }
    }
}
