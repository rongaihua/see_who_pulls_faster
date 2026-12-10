//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 用和局内同一套收支确认八张图都能过，空着或拆掉关键建筑就过不了
//---

namespace Town.Common
{

    /// <summary>批量走八张图。过了返回 null。</summary>
    public static class TownCheck
    {

        /// <summary>预定盖法要过关。什么都不盖、拆掉桥、作坊、园子或粮仓，要失败。</summary>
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

                if (Has(plan, TownCatalog.KindMill))
                {
                    var bare = Play(map, plan, TownCatalog.KindMill, false);
                    if (bare == null)
                    {
                        return map.Name + " 不作坊也过了";
                    }
                }

                if (map.NeedPark)
                {
                    var bare = Play(map, plan, TownCatalog.KindPark, false);
                    if (bare == null)
                    {
                        return map.Name + " 不盖园子也过了";
                    }
                }

                if (Has(plan, TownCatalog.KindBarn))
                {
                    var bare = Play(map, plan, TownCatalog.KindBarn, false);
                    if (bare == null)
                    {
                        return map.Name + " 不盖粮仓也过了";
                    }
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
                   " 阶段" + game.Phase;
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
