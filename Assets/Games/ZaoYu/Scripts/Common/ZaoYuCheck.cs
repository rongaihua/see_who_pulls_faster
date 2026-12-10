//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 用和局内同一套走法确认八张图都能过，平推和干站会输，骑不会往枪上撞
//---

namespace ZaoYu.Common
{

    /// <summary>批量打八张图。过了返回 null。</summary>
    public static class ZaoYuCheck
    {

        /// <summary>稳妥要过关。干站要输。标明平推会输的图，平推要输。骑要去打残血的步，不贴枪。</summary>
        public static string Prove()
        {
            var duel = Duel();
            if (duel != null)
            {
                return duel;
            }

            for (var i = 0; i < ZaoYuMaps.Count; i++)
            {
                var map = ZaoYuMaps.Get(i);
                var won = Play(i, ZaoYuAi.Careful);
                if (won != ZaoYuCatalog.PhaseWon)
                {
                    return map.Name + " 稳妥没过：" + Why(won);
                }

                var idle = Play(i, ZaoYuAi.Idle);
                if (idle != ZaoYuCatalog.PhaseLost)
                {
                    return map.Name + " 干站也过了";
                }

                if (map.RushLoses)
                {
                    var rush = Play(i, ZaoYuAi.Rush);
                    if (rush != ZaoYuCatalog.PhaseLost)
                    {
                        return map.Name + " 平推也过了";
                    }
                }
            }

            return null;
        }

        /// <summary>把这一张用这种走法走完，返回最后的局面。走不了就当输。</summary>
        public static int Play(int mapIndex, int policy)
        {
            var game = new ZaoYuGame(mapIndex);
            var guard = 0;
            while (game.Phase == ZaoYuCatalog.PhasePlay && guard < 48)
            {
                guard++;
                var side = game.Side;
                var used = side == ZaoYuCatalog.TeamPlayer ? policy : ZaoYuAi.Careful;
                var err = ZaoYuAi.Act(game, used);
                if (err != null)
                {
                    return ZaoYuCatalog.PhaseLost;
                }

                if (game.Phase != ZaoYuCatalog.PhasePlay)
                {
                    break;
                }

                game.EndTurn();
            }

            return game.Phase;
        }

        private static string Duel()
        {
            var game = NewDuel();
            ZaoYuAi.Choose(game, 2, out var dest, out var target);
            if (target != 1)
            {
                return "骑没有去打残血的步，打的是 " + target;
            }

            if (Adjacent(dest, game.Cell(0)))
            {
                return "骑贴到了枪旁边";
            }

            var rush = NewDuel();
            ZaoYuAi.RushTo(rush, 2, out var rushDest, out var rushTarget);
            if (rushTarget != 0)
            {
                return "平推没有去撞枪，打的是 " + rushTarget;
            }

            if (!Adjacent(rushDest, rush.Cell(0)) && rushDest != rush.Cell(2))
            {
                return "平推没有朝枪靠";
            }

            return null;
        }

        private static ZaoYuGame NewDuel()
        {
            var ground = new byte[ZaoYuCatalog.CellCount];
            var kind = new byte[] { ZaoYuCatalog.KindSpear, ZaoYuCatalog.KindFoot, ZaoYuCatalog.KindCavalry };
            var team = new byte[] { ZaoYuCatalog.TeamPlayer, ZaoYuCatalog.TeamPlayer, ZaoYuCatalog.TeamEnemy };
            var x = new byte[] { 3, 7, 5 };
            var y = new byte[] { 3, 5, 3 };
            var game = new ZaoYuGame(ZaoYuCatalog.GoalWipe, 6, 0, -1, -1, ground, kind, team, x, y);
            game.SetHp(1, 4);
            game.EndTurn();
            return game;
        }

        private static bool Adjacent(int a, int b)
        {
            var ax = a % ZaoYuCatalog.Width;
            var ay = a / ZaoYuCatalog.Width;
            var bx = b % ZaoYuCatalog.Width;
            var by = b / ZaoYuCatalog.Width;
            var dx = ax > bx ? ax - bx : bx - ax;
            var dy = ay > by ? ay - by : by - ay;
            return dx + dy == 1;
        }

        private static string Why(int phase)
        {
            if (phase == ZaoYuCatalog.PhaseLost)
            {
                return "输了";
            }

            if (phase == ZaoYuCatalog.PhasePlay)
            {
                return "没分出胜负";
            }

            return "局面 " + phase;
        }
    }
}
