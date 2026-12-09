//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 小地牢用的格子图。打开界面时从资源读一次，局面仍在入口上
//---

using UnityEngine;

namespace LittleRogue.Client
{

    /// <summary>
    /// 墙、人、楼梯、怪和物品的图。只是贴图引用，不记地图。
    /// 某张读不到时对应格子退回纯色。
    /// </summary>
    public static class RogueArt
    {

        private static bool sReady;
        private static Sprite[] sMonsters;
        private static Sprite[] sItems;

        /// <summary>墙。</summary>
        public static Sprite Wall { get; private set; }

        /// <summary>玩家。</summary>
        public static Sprite Player { get; private set; }

        /// <summary>楼梯。</summary>
        public static Sprite Stair { get; private set; }

        /// <summary>读一次。墙没读到就留着，下次打开再试。</summary>
        public static void Load()
        {
            if (sReady)
            {
                return;
            }

            Wall = Resources.Load<Sprite>("LittleRogue/Tiles/wall");
            if (Wall == null)
            {
                return;
            }

            Player = Resources.Load<Sprite>("LittleRogue/Tiles/player");
            Stair = Resources.Load<Sprite>("LittleRogue/Tiles/stair");
            sMonsters = new Sprite[9];
            for (var kind = 1; kind <= 8; kind++)
            {
                sMonsters[kind] = Resources.Load<Sprite>("LittleRogue/Tiles/m" + kind);
            }

            var potion = Resources.Load<Sprite>("LittleRogue/Tiles/potion");
            var food = Resources.Load<Sprite>("LittleRogue/Tiles/food");
            var sword = Resources.Load<Sprite>("LittleRogue/Tiles/sword");
            var armor = Resources.Load<Sprite>("LittleRogue/Tiles/armor");
            var scroll = Resources.Load<Sprite>("LittleRogue/Tiles/scroll");
            var amulet = Resources.Load<Sprite>("LittleRogue/Tiles/amulet");
            sItems = new Sprite[16];
            sItems[1] = potion;
            sItems[2] = potion;
            sItems[3] = food;
            sItems[4] = sword;
            sItems[5] = sword;
            sItems[6] = sword;
            sItems[7] = armor;
            sItems[8] = armor;
            sItems[9] = armor;
            sItems[10] = scroll;
            sItems[11] = scroll;
            sItems[12] = scroll;
            sItems[13] = potion;
            sItems[14] = amulet;
            sItems[15] = scroll;
            sReady = true;
        }

        /// <summary>这种怪的图。没有就是空。</summary>
        public static Sprite Monster(int kind)
        {
            if (sMonsters == null || kind <= 0 || kind >= sMonsters.Length)
            {
                return null;
            }

            return sMonsters[kind];
        }

        /// <summary>这种物品的图。没有就是空。</summary>
        public static Sprite Item(int kind)
        {
            if (sItems == null || kind <= 0 || kind >= sItems.Length)
            {
                return null;
            }

            return sItems[kind];
        }
    }
}
