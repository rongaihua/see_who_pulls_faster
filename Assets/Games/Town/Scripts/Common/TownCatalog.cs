//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营的建筑、地形和每月收支。生产链、就业、贸易、住房升级都在这些数上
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

        /// <summary>住房。盖下是棚，吃饱、有货、有园子和文教才往上升。</summary>
        public const int KindHouse = 2;

        /// <summary>农田。</summary>
        public const int KindFarm = 3;

        /// <summary>水井。</summary>
        public const int KindWell = 4;

        /// <summary>市场。要有人走到市场，这一户才算买到。</summary>
        public const int KindMarket = 5;

        /// <summary>作坊。挨着林子直接出货，否则消耗货栈里的木或泥。</summary>
        public const int KindMill = 6;

        /// <summary>园子。住房挨到它才能升到宅。</summary>
        public const int KindPark = 7;

        /// <summary>粮仓。提高粮食和水的上限。</summary>
        public const int KindBarn = 8;

        /// <summary>货栈。木、泥和多余的货堆在这里。</summary>
        public const int KindWarehouse = 9;

        /// <summary>伐木。挨着林子，把木头送进货栈。</summary>
        public const int KindTimber = 10;

        /// <summary>泥场。只能盖在沙地上。</summary>
        public const int KindClay = 11;

        /// <summary>码头。挨着水，把货装船卖掉。</summary>
        public const int KindDock = 12;

        /// <summary>医馆。要有人上班，附近的住房才能升到院。</summary>
        public const int KindClinic = 13;

        /// <summary>祠堂。</summary>
        public const int KindTemple = 14;

        /// <summary>学堂。</summary>
        public const int KindSchool = 15;

        /// <summary>戏台。有人上班时，和园子一样能让住房往上升。</summary>
        public const int KindTheater = 16;

        /// <summary>建筑种类数，含空地。</summary>
        public const int KindCount = 17;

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

        /// <summary>棚、屋、宅、院。0 是已经搬走的空房。</summary>
        public const int LevelMax = 4;

        /// <summary>同时在路上的人上限。</summary>
        public const int MaxPeople = 80;

        /// <summary>一个月走几步。上班再去市场，步数要够来回。</summary>
        public const int StepsPerMonth = 36;

        /// <summary>界面上一步的秒数。</summary>
        public const float StepDt = 0.06f;

        /// <summary>没有粮仓时，粮食和水各自的上限。</summary>
        public const int BaseCap = 10;

        /// <summary>一座粮仓提高的上限。</summary>
        public const int BarnCap = 24;

        /// <summary>没有货栈时的货上限。</summary>
        public const int GoodsCap = 8;

        /// <summary>一座货栈提高的货、木、泥上限。</summary>
        public const int WarehouseCap = 16;

        /// <summary>连续几个月没吃饱就降一级，棚户再挨就搬走。</summary>
        public const int LeaveHunger = 2;

        /// <summary>棚户一个人一个月交的税。每高一级多 1。</summary>
        public const int Tax = 2;

        /// <summary>一个上了班的人，一个月的工钱。</summary>
        public const int Wage = 1;

        /// <summary>除了路，一座建筑一个月的维持。</summary>
        public const int Upkeep = 1;

        /// <summary>市面上一件货换成的钱。</summary>
        public const int GoodsGold = 2;

        /// <summary>码头一件货换成的钱。</summary>
        public const int ExportGold = 3;

        /// <summary>码头一个月最多装几件。</summary>
        public const int ExportCap = 4;

        /// <summary>作坊一个月的货。</summary>
        public const int MillGoods = 4;

        /// <summary>伐木或泥场一个月的原料。</summary>
        public const int RawGoods = 4;

        /// <summary>作坊消耗的原料。</summary>
        public const int RawCost = 2;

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

        /// <summary>园子、戏台、医馆、祠堂、学堂沿路能罩住住房的距离。</summary>
        public const int ServiceRange = 8;

        private static readonly string[] KindNames =
        {
            "空地", "道路", "住房", "农田", "水井", "市场", "作坊", "园子", "粮仓",
            "货栈", "伐木", "泥场", "码头", "医馆", "祠堂", "学堂", "戏台"
        };

        private static readonly int[] KindCosts =
        {
            0, 5, 36, 24, 20, 44, 32, 16, 28, 36, 28, 28, 40, 30, 30, 30, 24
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

        /// <summary>这种建筑要几个人上班才运转。田、井、粮仓、市场、园子不用人守着。</summary>
        public static int Labor(int kind)
        {
            switch (kind)
            {
                case KindMill:
                case KindWarehouse:
                case KindTimber:
                case KindClay:
                case KindDock:
                case KindClinic:
                case KindTemple:
                case KindSchool:
                case KindTheater:
                    return 1;
                default:
                    return 0;
            }
        }

        /// <summary>招工时谁先占人。原料和作坊先于码头，码头先于文教。</summary>
        public static int JobRank(int kind)
        {
            switch (kind)
            {
                case KindTimber:
                    return 0;
                case KindWarehouse:
                    return 1;
                case KindMill:
                    return 2;
                case KindDock:
                    return 3;
                case KindClinic:
                    return 4;
                case KindTemple:
                    return 5;
                case KindSchool:
                    return 6;
                case KindClay:
                    return 7;
                case KindTheater:
                    return 8;
                default:
                    return 9;
            }
        }

        /// <summary>这一级住几个人。空房是 0。</summary>
        public static int HeadsOf(int level)
        {
            if (level <= 0)
            {
                return 0;
            }

            if (level > LevelMax)
            {
                level = LevelMax;
            }

            return level * 2;
        }

        /// <summary>住房这一级的叫法。</summary>
        public static string LevelName(int level)
        {
            switch (level)
            {
                case 1:
                    return "棚";
                case 2:
                    return "屋";
                case 3:
                    return "宅";
                case 4:
                    return "院";
                default:
                    return "空";
            }
        }
    }
}
