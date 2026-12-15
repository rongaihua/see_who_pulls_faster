//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: FluffyStuff 的 Regular 牌面。打开牌桌时读一次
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

        private static bool sReady;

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
        }
    }
}
