//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇的走法。稳妥会躲枪、让血少的退后；平推只朝最近的人冲
//---

namespace ZaoYu.Common
{

    /// <summary>一方这一回合怎么动。调用方负责结束回合。</summary>
    public static class ZaoYuAi
    {

        /// <summary>看克制、地形和下一击会不会死。</summary>
        public const int Careful = 0;

        /// <summary>只朝最近的敌人走，贴脸就打，不管反击。</summary>
        public const int Rush = 1;

        /// <summary>站着不动。</summary>
        public const int Idle = 2;

        /// <summary>让当前这一方每支都动一次。走不了或打不了就返回原因。</summary>
        public static string Act(ZaoYuGame game, int policy)
        {
            if (game.Phase != ZaoYuCatalog.PhasePlay)
            {
                return null;
            }

            var count = game.FillReady();
            for (var i = 0; i < count; i++)
            {
                if (game.Phase != ZaoYuCatalog.PhasePlay)
                {
                    return null;
                }

                var unit = game.Ready(i);
                if (!game.Alive(unit) || game.Acted(unit))
                {
                    continue;
                }

                if (policy == Idle)
                {
                    game.TryWait(unit);
                    continue;
                }

                int dest;
                int target;
                if (policy == Rush)
                {
                    RushTo(game, unit, out dest, out target);
                }
                else
                {
                    Choose(game, unit, out dest, out target);
                }

                var cell = game.Cell(unit);
                if (dest != cell)
                {
                    var code = game.TryMove(unit, dest);
                    if (code != ZaoYuCatalog.ActOk)
                    {
                        return ZaoYuCatalog.KindName(game.Kind(unit)) + " 走不了 " + dest;
                    }
                }

                if (game.Phase != ZaoYuCatalog.PhasePlay)
                {
                    return null;
                }

                if (target >= 0)
                {
                    var code = game.TryAttack(unit, target);
                    if (code != ZaoYuCatalog.ActOk)
                    {
                        return ZaoYuCatalog.KindName(game.Kind(unit)) + " 打不了 " + target;
                    }
                }
                else if (!game.Acted(unit))
                {
                    game.TryWait(unit);
                }
            }

            return null;
        }

        /// <summary>选一格，以及打谁。不打就是 -1。只看，不改局面。</summary>
        public static void Choose(ZaoYuGame game, int unit, out int dest, out int target)
        {
            game.Prepare(unit);
            var kind = game.Kind(unit);
            var start = game.Cell(unit);
            var hp = game.Hp(unit);
            var best = int.MinValue / 4;
            dest = start;
            target = -1;
            var cells = ZaoYuCatalog.CellCount;
            for (var cell = 0; cell < cells; cell++)
            {
                if (game.CostAt(cell) == 255)
                {
                    continue;
                }

                if (cell != start && game.UnitAt(cell) >= 0)
                {
                    continue;
                }

                var steps = game.StepsAt(cell);
                var quiet = PlaceScore(game, unit, kind, cell, hp, -1);
                if (quiet > best)
                {
                    best = quiet;
                    dest = cell;
                    target = -1;
                }

                var foes = game.UnitCount;
                for (var foe = 0; foe < foes; foe++)
                {
                    if (!game.CanAttack(unit, cell, foe))
                    {
                        continue;
                    }

                    var score = StrikeScore(game, unit, kind, cell, steps, hp, foe);
                    if (score > best)
                    {
                        best = score;
                        dest = cell;
                        target = foe;
                    }
                }
            }
        }

        /// <summary>朝最近的敌人靠，只打离自己最近的那个，不看反击，也不挑残血。</summary>
        public static void RushTo(ZaoYuGame game, int unit, out int dest, out int target)
        {
            game.Prepare(unit);
            var start = game.Cell(unit);
            var bestDist = 99;
            dest = start;
            var cells = ZaoYuCatalog.CellCount;
            for (var cell = 0; cell < cells; cell++)
            {
                if (game.CostAt(cell) == 255)
                {
                    continue;
                }

                if (cell != start && game.UnitAt(cell) >= 0)
                {
                    continue;
                }

                var dist = game.DistNearest(unit, cell);
                if (dist < bestDist || (dist == bestDist && cell < dest))
                {
                    bestDist = dist;
                    dest = cell;
                }
            }

            target = -1;
            var foeDist = 99;
            var foes = game.UnitCount;
            for (var foe = 0; foe < foes; foe++)
            {
                if (!game.CanAttack(unit, dest, foe))
                {
                    continue;
                }

                var dist = Manhattan(dest, game.Cell(foe));
                if (dist < foeDist)
                {
                    foeDist = dist;
                    target = foe;
                }
            }
        }

        private static int PlaceScore(ZaoYuGame game, int unit, int kind, int cell, int hp, int dead)
        {
            var score = 0;
            var ground = game.GroundAt(cell);
            if (ground == ZaoYuCatalog.GroundForest)
            {
                score += 6;
            }

            if (kind == ZaoYuCatalog.KindArcher && ground == ZaoYuCatalog.GroundHill)
            {
                score += 8;
            }

            var dist = game.DistNearest(unit, cell);
            var max = ZaoYuCatalog.MaxHp(kind);
            var holding = game.Goal == ZaoYuCatalog.GoalHold && game.Team(unit) == ZaoYuCatalog.TeamPlayer;
            if (holding)
            {
                score += dist * 3;
                if (ground == ZaoYuCatalog.GroundForest)
                {
                    score += 20;
                }
            }
            else if (hp * 2 <= max)
            {
                score += dist * 4;
            }
            else if (kind == ZaoYuCatalog.KindArcher || kind == ZaoYuCatalog.KindMage)
            {
                var range = ZaoYuCatalog.Range(kind, ground);
                if (dist > range)
                {
                    score -= (dist - range) * 6;
                }
                else
                {
                    score += 6;
                }
            }
            else
            {
                score += 14 - dist;
            }

            if (game.Team(unit) == ZaoYuCatalog.TeamPlayer)
            {
                if (game.Goal == ZaoYuCatalog.GoalFlag && game.Flag >= 0)
                {
                    score += (18 - Manhattan(cell, game.Flag)) * 6;
                    if (cell == game.Flag)
                    {
                        score += 40;
                    }
                }

                if (game.Goal == ZaoYuCatalog.GoalExit && game.Exit >= 0)
                {
                    score += (18 - Manhattan(cell, game.Exit)) * 6;
                    if (cell == game.Exit)
                    {
                        score += 80;
                    }
                }
            }
            else if (game.Goal == ZaoYuCatalog.GoalFlag && game.Flag >= 0)
            {
                score += (12 - Manhattan(cell, game.Flag)) * 2;
            }

            var incoming = game.Incoming(unit, cell, dead);
            score -= incoming * 2;
            if (incoming >= hp)
            {
                score -= 60;
            }

            return score;
        }

        private static int StrikeScore(ZaoYuGame game, int unit, int kind, int cell, int steps, int hp, int foe)
        {
            var dmg = game.Preview(unit, cell, steps, foe);
            var counter = game.PreviewCounter(unit, cell, steps, foe);
            var score = dmg * 4 + 16;
            var kill = dmg >= game.Hp(foe);
            if (kill)
            {
                score += 36;
            }

            if (counter >= hp)
            {
                score -= 80;
            }
            else
            {
                score -= counter * 2;
            }

            if (kind == ZaoYuCatalog.KindCavalry && game.Kind(foe) == ZaoYuCatalog.KindSpear && !kill)
            {
                score -= 40;
            }

            if (kind == ZaoYuCatalog.KindMage && Manhattan(cell, game.Cell(foe)) <= 1)
            {
                score -= 28;
            }

            if (kind == ZaoYuCatalog.KindArcher && Manhattan(cell, game.Cell(foe)) <= 1 && !kill)
            {
                score -= 22;
            }

            var hpAfter = hp - counter;
            if (hpAfter < 0)
            {
                hpAfter = 0;
            }

            var dead = kill ? foe : -1;
            if (hpAfter > 0)
            {
                var incoming = game.Incoming(unit, cell, dead);
                score -= incoming * 2;
                if (incoming >= hpAfter)
                {
                    score -= 48;
                }
            }

            score += PlaceScore(game, unit, kind, cell, hpAfter, dead) / 4;
            return score;
        }

        private static int Manhattan(int a, int b)
        {
            var ax = a % ZaoYuCatalog.Width;
            var ay = a / ZaoYuCatalog.Width;
            var bx = b % ZaoYuCatalog.Width;
            var by = b / ZaoYuCatalog.Width;
            var dx = ax > bx ? ax - bx : bx - ax;
            var dy = ay > by ? ay - by : by - ay;
            return dx + dy;
        }
    }
}
