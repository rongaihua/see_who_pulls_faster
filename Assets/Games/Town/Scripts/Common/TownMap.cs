//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 经营的八张图。地形在打开时铺一次，对局只读
//---

using System;

namespace Town.Common
{

    /// <summary>一张图的地形和过关要求。</summary>
    public sealed class TownMap
    {

        /// <summary>图名。</summary>
        public readonly string Name;

        /// <summary>开局的钱。</summary>
        public readonly int StartGold;

        /// <summary>要住到多少人。</summary>
        public readonly int GoalPeople;

        /// <summary>要攒到多少钱。</summary>
        public readonly int GoalGold;

        /// <summary>多少个月还没达到就算没守住。</summary>
        public readonly int MonthLimit;

        /// <summary>为真时，每户都要挨着园子才算过。</summary>
        public readonly bool NeedPark;

        /// <summary>每一格的地形。长度是整张图的格子数。</summary>
        public readonly byte[] Ground;

        /// <summary>铺一张图。</summary>
        public TownMap(string name, int startGold, int goalPeople, int goalGold, int monthLimit, bool needPark,
            string rows)
        {
            Name = name;
            StartGold = startGold;
            GoalPeople = goalPeople;
            GoalGold = goalGold;
            MonthLimit = monthLimit;
            NeedPark = needPark;
            Ground = new byte[TownGame.CellCount];
            if (rows == null || rows.Length != TownGame.CellCount)
            {
                throw new ArgumentException(name + " 的地形长度不对");
            }

            for (var i = 0; i < rows.Length; i++)
            {
                Ground[i] = Code(rows[i]);
            }
        }

        /// <summary>这一格的地形。</summary>
        public int GroundAt(int cell)
        {
            if (cell < 0 || cell >= Ground.Length)
            {
                return TownCatalog.GroundRock;
            }

            return Ground[cell];
        }

        private static byte Code(char mark)
        {
            switch (mark)
            {
                case '~':
                    return TownCatalog.GroundWater;
                case 'f':
                    return TownCatalog.GroundForest;
                case '#':
                    return TownCatalog.GroundRock;
                case 's':
                    return TownCatalog.GroundSand;
                case 'o':
                    return TownCatalog.GroundSpring;
                default:
                    return TownCatalog.GroundGrass;
            }
        }
    }

    /// <summary>八张图。顺序就是解锁顺序。</summary>
    public static class TownMaps
    {

        /// <summary>张数。</summary>
        public const int Count = 8;

        private static readonly TownMap[] All = Build();

        /// <summary>按下标取。越界返回 null。</summary>
        public static TownMap Get(int index)
        {
            if (index < 0 || index >= All.Length)
            {
                return null;
            }

            return All[index];
        }

        private static TownMap[] Build()
        {
            return new[]
            {
                new TownMap("平原", 280, 8, 40, 16, false,
                    ".............." +
                    ".............." +
                    ".............." +
                    ".....oo......." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............."),
                new TownMap("河岸", 360, 8, 40, 16, false,
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "..o...~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......"),
                new TownMap("林地", 290, 8, 190, 10, false,
                    "fff..........." +
                    "fff..........." +
                    "fff..........." +
                    ".............." +
                    "....o........." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............."),
                new TownMap("丘陵", 300, 8, 40, 16, false,
                    ".............." +
                    "..####..####.." +
                    "..####..####.." +
                    ".............." +
                    "....o........." +
                    ".............." +
                    "..####..####.." +
                    "..####..####.." +
                    ".............." +
                    ".............."),
                new TownMap("旱地", 320, 8, 40, 16, false,
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "sssssoosssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss" +
                    "ssssssssssssss"),
                new TownMap("河谷", 300, 8, 180, 10, false,
                    "......~~......" +
                    "......~~......" +
                    "..o...~~....ff" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......" +
                    "......~~......"),
                new TownMap("港湾", 340, 8, 40, 16, true,
                    "~~~~~~~~~~~~~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~....oo....~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~~~~~~~~~~~~~"),
                new TownMap("大镇", 560, 16, 50, 18, true,
                    ".ff........ff." +
                    ".............." +
                    ".............." +
                    "....o....o...." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".ff........ff." +
                    "..............")
            };
        }
    }
}
