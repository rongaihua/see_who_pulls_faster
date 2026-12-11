//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营的十二张图。每张的过关要求不一样，地形在打开时铺一次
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

        /// <summary>码头要累计装出多少件货。0 表示不看出货。</summary>
        public readonly int GoalTrade;

        /// <summary>要有多少人上班。0 表示不看在职。</summary>
        public readonly int GoalJobs;

        /// <summary>有人的住房至少要到这一级。0 表示棚户也行。</summary>
        public readonly int GoalLevel;

        /// <summary>多少个月还没达到就算没守住。</summary>
        public readonly int MonthLimit;

        /// <summary>每一格的地形。长度是整张图的格子数。</summary>
        public readonly byte[] Ground;

        /// <summary>铺一张图。</summary>
        public TownMap(string name, int startGold, int goalPeople, int goalGold, int goalTrade, int goalJobs,
            int goalLevel, int monthLimit, string rows)
        {
            Name = name;
            StartGold = startGold;
            GoalPeople = goalPeople;
            GoalGold = goalGold;
            GoalTrade = goalTrade;
            GoalJobs = goalJobs;
            GoalLevel = goalLevel;
            MonthLimit = monthLimit;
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

        /// <summary>主页和局内用的一句过关要求。</summary>
        public string GoalLine()
        {
            var text = "住到 " + GoalPeople + " 人，攒到 " + GoalGold + " 钱";
            if (GoalTrade > 0)
            {
                text = text + "，出口 " + GoalTrade + " 件";
            }

            if (GoalJobs > 0)
            {
                text = text + "，在职 " + GoalJobs + " 人";
            }

            if (GoalLevel >= 4)
            {
                text = text + "，住房升到院";
            }
            else if (GoalLevel == 3)
            {
                text = text + "，住房升到宅";
            }
            else if (GoalLevel == 2)
            {
                text = text + "，住房升到屋";
            }

            return text;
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

    /// <summary>十二张图。顺序就是解锁顺序。</summary>
    public static class TownMaps
    {

        /// <summary>张数。</summary>
        public const int Count = 12;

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
                new TownMap("平原", 420, 8, 180, 0, 0, 0, 16,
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
                new TownMap("河岸", 480, 8, 240, 0, 0, 0, 16,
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
                new TownMap("林地", 520, 8, 400, 0, 0, 2, 16,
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
                new TownMap("丘陵", 460, 8, 220, 0, 0, 0, 16,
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
                new TownMap("旱地", 500, 8, 220, 0, 0, 0, 16,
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
                new TownMap("河谷", 560, 8, 420, 0, 0, 2, 16,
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
                new TownMap("港湾", 640, 8, 80, 12, 0, 2, 16,
                    "~~~~~~~~~~~~~~" +
                    "~~..........~~" +
                    "~~f.........~~" +
                    "~~....oo....~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~..........~~" +
                    "~~~~~~~~~~~~~~"),
                new TownMap("大镇", 780, 16, 400, 0, 0, 0, 18,
                    ".ff........ff." +
                    ".............." +
                    ".............." +
                    "....o....o...." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".ff........ff." +
                    ".............."),
                new TownMap("工镇", 860, 12, 450, 0, 6, 0, 18,
                    "fff..........." +
                    "fff..........." +
                    ".............." +
                    "....o........." +
                    ".............." +
                    "..ssss........" +
                    "..ssss........" +
                    ".............." +
                    "~~~~~~........" +
                    ".............."),
                new TownMap("学镇", 920, 12, 60, 0, 0, 4, 18,
                    "fff..........." +
                    "fff..........." +
                    ".............." +
                    "....o....o...." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............." +
                    ".............."),
                new TownMap("商埠", 680, 8, 200, 16, 0, 2, 18,
                    "fff..........." +
                    "fff..........." +
                    ".............." +
                    "....o........." +
                    ".............." +
                    ".............." +
                    "~~~~~~........" +
                    ".............." +
                    ".............." +
                    ".............."),
                new TownMap("都城", 1100, 16, 80, 8, 0, 4, 20,
                    "fff..........." +
                    "fff..........." +
                    ".............." +
                    "....o....o...." +
                    ".............." +
                    ".............." +
                    ".............." +
                    "~~~~~~........" +
                    ".............." +
                    "..............")
            };
        }
    }
}
