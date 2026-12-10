//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 经营的八种建筑、地形和每月收支
//---

namespace Town.Common
{

    /// <summary>建筑、地形和数值。对局和界面都读这里。</summary>
    public static class TownCatalog
    {

        /// <summary>空地。</summary>
        public const int KindNone = 0;

        /// <summary>道路。水上也能修，当桥。</summary>
        public const int KindRoad = 1;

        /// <summary>住房。盖下就住进四个人。</summary>
        public const int KindHouse = 2;

        /// <summary>农田。</summary>
        public const int KindFarm = 3;

        /// <summary>水井。</summary>
        public const int KindWell = 4;

        /// <summary>市场。人要走到市场旁边才算买到。</summary>
        public const int KindMarket = 5;

        /// <summary>作坊。挨着林子才有货。</summary>
        public const int KindMill = 6;

        /// <summary>园子。挨着住房才算安居。</summary>
        public const int KindPark = 7;

        /// <summary>粮仓。提高粮食和水的上限。</summary>
        public const int KindBarn = 8;

        /// <summary>建筑种类数，含空地。</summary>
        public const int KindCount = 9;

        /// <summary>草地。</summary>
        public const int GroundGrass = 0;

        /// <summary>水。</summary>
        public const int GroundWater = 1;

        /// <summary>林子。</summary>
        public const int GroundForest = 2;

        /// <summary>石头。</summary>
        public const int GroundRock = 3;

        /// <summary>沙地。</summary>
        public const int GroundSand = 4;

        /// <summary>泉眼。</summary>
        public const int GroundSpring = 5;

        /// <summary>一户住几个人。</summary>
        public const int HeadsPerHouse = 4;

        /// <summary>同时在路上的人上限。</summary>
        public const int MaxPeople = 48;

        /// <summary>一个月走几步。步数不够就赶不到市场。</summary>
        public const int StepsPerMonth = 12;

        /// <summary>界面上一步的秒数。</summary>
        public const float StepDt = 0.12f;

        /// <summary>粮仓以外的粮食和水上限。</summary>
        public const int BaseCap = 12;

        /// <summary>一座粮仓提高的上限。</summary>
        public const int BarnCap = 24;

        /// <summary>连续几个月没吃饱就搬走。</summary>
        public const int LeaveHunger = 2;

        /// <summary>一个人一个月交的税。</summary>
        public const int Tax = 2;

        /// <summary>园子旁边的人每个月多交的税。</summary>
        public const int ParkTax = 1;

        /// <summary>一件货换成的钱。</summary>
        public const int GoodsGold = 2;

        /// <summary>作坊一个月的货。</summary>
        public const int MillGoods = 5;

        /// <summary>草地农田一个月的粮。</summary>
        public const int FarmGrass = 6;

        /// <summary>沙地农田一个月的粮。</summary>
        public const int FarmSand = 3;

        /// <summary>泉眼水井一个月的水。</summary>
        public const int WellSpring = 8;

        /// <summary>草地水井一个月的水。</summary>
        public const int WellGrass = 4;

        /// <summary>沙地水井一个月的水。</summary>
        public const int WellSand = 2;

        /// <summary>园子能罩住住房的切比雪夫距离。</summary>
        public const int ParkRange = 2;

        private static readonly string[] KindNames =
        {
            "空地", "道路", "住房", "农田", "水井", "市场", "作坊", "园子", "粮仓"
        };

        private static readonly int[] KindCosts =
        {
            0, 5, 36, 24, 20, 44, 32, 16, 28
        };

        /// <summary>建筑名字。越界当空地。</summary>
        public static string KindName(int kind)
        {
            if (kind < 0 || kind >= KindNames.Length)
            {
                return KindNames[0];
            }

            return KindNames[kind];
        }

        /// <summary>造价。卖掉退回一半。</summary>
        public static int Cost(int kind)
        {
            if (kind < 0 || kind >= KindCosts.Length)
            {
                return 0;
            }

            return KindCosts[kind];
        }
    }
}
