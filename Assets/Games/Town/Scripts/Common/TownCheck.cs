//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 用和局内同一套收支确认十二张图都能过，空着或拆掉关键建筑就过不了
//---

namespace Town.Common
{

    /// <summary>批量走十二张图。过了返回 null。</summary>
    public static class TownCheck
    {

        /// <summary>预定盖法要过关。什么都不盖，或拆掉这张图靠的那一种建筑，要失败。</summary>
        public static string Prove()
        {
            for (var i = 0; i < TownMaps.Count; i++)
            {
                var map = TownMaps.Get(i);
                var plan = TownPlan.For(i);
                var won = Play(map, plan, 0, false);
                if (won != null)
                {
                    return map.Name + " 预定盖法没过：" + won;
                }

                var empty = Play(map, null, 0, false);
                if (empty == null)
                {
                    return map.Name + " 什么都不盖也过了";
                }

                var text = Skip(map, plan, TownCatalog.KindMill);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindPark);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindBarn);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindDock);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindTimber);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindWarehouse);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindClay);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindTheater);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindClinic);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindTemple);
                if (text != null)
                {
                    return text;
                }

                text = Skip(map, plan, TownCatalog.KindSchool);
                if (text != null)
                {
                    return text;
                }

                if (HasWaterRoad(map, plan))
                {
                    var bare = Play(map, plan, 0, true);
                    if (bare == null)
                    {
                        return map.Name + " 不修桥也过了";
                    }
                }
            }

            return null;
        }

        private static string Skip(TownMap map, int[] plan, int kind)
        {
            if (!Has(plan, kind) || !Depends(map, kind))
            {
                return null;
            }

            var bare = Play(map, plan, kind, false);
            if (bare == null)
            {
                return map.Name + " 不盖" + TownCatalog.KindName(kind) + "也过了";
            }

            return null;
        }

        private static bool Depends(TownMap map, int kind)
        {
            switch (kind)
            {
                case TownCatalog.KindMill:
                    return map.GoalLevel >= 2 || map.GoalTrade > 0 || map.GoalJobs > 0;
                case TownCatalog.KindPark:
                    return map.GoalLevel >= 3;
                case TownCatalog.KindBarn:
                    return map.GoalPeople > TownCatalog.BaseCap;
                case TownCatalog.KindDock:
                    return map.GoalTrade > 0 || map.GoalJobs > 0;
                case TownCatalog.KindClinic:
                case TownCatalog.KindTemple:
                case TownCatalog.KindSchool:
                    return map.GoalLevel >= 4;
                case TownCatalog.KindTimber:
                case TownCatalog.KindWarehouse:
                case TownCatalog.KindClay:
                case TownCatalog.KindTheater:
                    return map.GoalJobs > 0;
                default:
                    return false;
            }
        }

        private static string Play(TownMap map, int[] plan, int skipKind, bool skipWater)
        {
            var index = IndexOf(map);
            var game = new TownGame(index);
            if (plan != null)
            {
                for (var i = 0; i < plan.Length; i++)
                {
                    TownPlan.Unpack(plan[i], out var kind, out var col, out var row);
                    if (kind == skipKind)
                    {
                        continue;
                    }

                    var cell = row * TownGame.Width + col;
                    if (skipWater && kind == TownCatalog.KindRoad &&
                        map.GroundAt(cell) == TownCatalog.GroundWater)
                    {
                        continue;
                    }

                    if (!game.TryPlace(kind, cell))
                    {
                        return "盖不上 " + TownCatalog.KindName(kind) + " " + col + "," + row + " 代码 " +
                               game.CanPlace(kind, cell);
                    }
                }
            }

            var guard = (map.MonthLimit + 2) * TownCatalog.StepsPerMonth;
            for (var i = 0; i < guard && game.Phase == TownGame.PhasePlay; i++)
            {
                game.Step();
            }

            if (game.Phase == TownGame.PhaseWon)
            {
                return null;
            }

            return "月" + game.Month + " 金" + game.Gold + " 人" + game.People + " 粮" + game.Food + " 水" + game.Water +
                   " 货" + game.Goods + " 木" + game.Timber + " 泥" + game.Clay + " 售" + game.Sold + " 出口" +
                   game.Trade + " 在职" + game.Employed + " 住房" + game.TopLevel + " 阶段" + game.Phase;
        }

        private static int IndexOf(TownMap map)
        {
            for (var i = 0; i < TownMaps.Count; i++)
            {
                if (TownMaps.Get(i) == map)
                {
                    return i;
                }
            }

            return 0;
        }

        private static bool Has(int[] plan, int kind)
        {
            if (plan == null)
            {
                return false;
            }

            for (var i = 0; i < plan.Length; i++)
            {
                TownPlan.Unpack(plan[i], out var packed, out _, out _);
                if (packed == kind)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasWaterRoad(TownMap map, int[] plan)
        {
            if (plan == null)
            {
                return false;
            }

            for (var i = 0; i < plan.Length; i++)
            {
                TownPlan.Unpack(plan[i], out var kind, out var col, out var row);
                if (kind != TownCatalog.KindRoad)
                {
                    continue;
                }

                var cell = row * TownGame.Width + col;
                if (map.GroundAt(cell) == TownCatalog.GroundWater)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
