//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢的怪物、物品和存档快照。快照只在离开时写入，局内不另留一份
//---

using System;

namespace LittleRogue.Common
{

    /// <summary>
    /// 怪物和物品的固定表。种类号从 1 开始。
    /// </summary>
    public static class RogueCatalog
    {

        /// <summary>怪物种类。</summary>
        public const int MonsterKinds = 8;

        /// <summary>物品种类。</summary>
        public const int ItemKinds = 15;

        /// <summary>层数。</summary>
        public const int Floors = 10;

        private static readonly string[] MonsterNames =
        {
            "", "老鼠", "蝙蝠", "哥布林", "骷髅", "蜘蛛", "兽人", "食人魔", "巨龙",
        };

        private static readonly string[] ItemNames =
        {
            "", "小血瓶", "大血瓶", "面包", "短剑", "长剑", "战斧", "皮甲", "锁甲", "板甲",
            "火球卷", "照明卷", "传送卷", "力量药剂", "护身符", "地图卷",
        };

        private static readonly int[] MonsterHp = { 0, 5, 6, 10, 14, 12, 18, 28, 40 };
        private static readonly int[] MonsterAtk = { 0, 2, 3, 4, 5, 6, 7, 9, 12 };
        private static readonly int[] MonsterDef = { 0, 0, 0, 0, 1, 0, 1, 2, 3 };

        /// <summary>怪物名字。种类越界是空串。</summary>
        public static string MonsterName(int kind)
        {
            if (kind <= 0 || kind >= MonsterNames.Length)
            {
                return "";
            }

            return MonsterNames[kind];
        }

        /// <summary>物品名字。种类越界是空串。</summary>
        public static string ItemName(int kind)
        {
            if (kind <= 0 || kind >= ItemNames.Length)
            {
                return "";
            }

            return ItemNames[kind];
        }

        /// <summary>这种怪的生命。</summary>
        public static int HpOf(int kind)
        {
            if (kind <= 0 || kind >= MonsterHp.Length)
            {
                return 1;
            }

            return MonsterHp[kind];
        }

        /// <summary>这种怪的攻击。</summary>
        public static int AtkOf(int kind)
        {
            if (kind <= 0 || kind >= MonsterAtk.Length)
            {
                return 1;
            }

            return MonsterAtk[kind];
        }

        /// <summary>这种怪的防御。</summary>
        public static int DefOf(int kind)
        {
            if (kind <= 0 || kind >= MonsterDef.Length)
            {
                return 0;
            }

            return MonsterDef[kind];
        }

        /// <summary>武器加成。不是武器就是 0。</summary>
        public static int WeaponBonus(int kind)
        {
            if (kind < 4 || kind > 6)
            {
                return 0;
            }

            return kind - 3;
        }

        /// <summary>护甲加成。不是护甲就是 0。</summary>
        public static int ArmorBonus(int kind)
        {
            if (kind < 7 || kind > 9)
            {
                return 0;
            }

            return kind - 6;
        }
    }

    /// <summary>
    /// 一局打到一半的快照。地图墙由种子重算，这里只记会变的那一部分。
    /// </summary>
    [Serializable]
    public sealed class RogueRun
    {

        /// <summary>本局种子。</summary>
        public int seed;

        /// <summary>当前层，从 0 开始。</summary>
        public int floor;

        /// <summary>生命。</summary>
        public int hp;

        /// <summary>生命上限。</summary>
        public int maxHp;

        /// <summary>基础攻击。</summary>
        public int atk;

        /// <summary>基础防御。</summary>
        public int def;

        /// <summary>身上的武器种类。0 是没有。</summary>
        public int weapon;

        /// <summary>身上的护甲种类。0 是没有。</summary>
        public int armor;

        /// <summary>玩家列。</summary>
        public int x;

        /// <summary>玩家行。</summary>
        public int y;

        /// <summary>背包。0 是空位。</summary>
        public int[] bag;

        /// <summary>怪的种类。</summary>
        public int[] monsterKind;

        /// <summary>怪的列。</summary>
        public int[] monsterX;

        /// <summary>怪的行。</summary>
        public int[] monsterY;

        /// <summary>怪的生命。</summary>
        public int[] monsterHp;

        /// <summary>地上物品种类。</summary>
        public int[] itemKind;

        /// <summary>地上物品列。</summary>
        public int[] itemX;

        /// <summary>地上物品行。</summary>
        public int[] itemY;

        /// <summary>已经看见过的格子，1 是看见过。</summary>
        public int[] seen;
    }
}
