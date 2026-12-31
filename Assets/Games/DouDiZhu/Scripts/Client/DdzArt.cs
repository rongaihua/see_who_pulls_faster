//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 战舰工程里的 54 张牌面和牌背，以及桌上用的头像
//---

using UnityEngine;
using DouDiZhu.Common;

namespace DouDiZhu.Client
{

    /// <summary>牌面图。打开牌桌时读一次。某张没有就退回画的字。</summary>
    public static class DdzArt
    {

        private static Sprite[] sFace;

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

        /// <summary>这一张的牌面。没有图就返回空。</summary>
        public static Sprite Face(int card)
        {
            Load();
            if (card < 0 || card >= DdzCard.Count)
            {
                return null;
            }

            return sFace[card];
        }

        /// <summary>扣着的牌背。</summary>
        public static Sprite Back()
        {
            Load();
            return sBack;
        }

        /// <summary>俯视的空牌桌。没有就返回空，界面退回色块。</summary>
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
            sFace = new Sprite[DdzCard.Count];
            for (var suit = 0; suit < 4; suit++)
            {
                for (var rank = 0; rank <= DdzCard.Two; rank++)
                {
                    var card = DdzCard.Make(rank, suit);
                    sFace[card] = Resources.Load<Sprite>("DouDiZhu/Cards/s" + suit + "_" + rank);
                }
            }

            sFace[DdzCard.JokerSmall] = Resources.Load<Sprite>("DouDiZhu/Cards/joker_s");
            sFace[DdzCard.JokerBig] = Resources.Load<Sprite>("DouDiZhu/Cards/joker_b");
            sBack = Resources.Load<Sprite>("DouDiZhu/Cards/back");
            sTable = Resources.Load<Sprite>("DouDiZhu/table");
            sAvatar = new Sprite[AvatarCount];
            for (var i = 0; i < AvatarCount; i++)
            {
                sAvatar[i] = Resources.Load<Sprite>("DouDiZhu/Avatars/" + AvatarNames[i]);
            }
        }

        /// <summary>离开这一局时丢掉牌面引用。</summary>
        public static void Clear()
        {
            sFace = null;
            sBack = null;
            sTable = null;
            sAvatar = null;
            sReady = false;
        }
    }
}
