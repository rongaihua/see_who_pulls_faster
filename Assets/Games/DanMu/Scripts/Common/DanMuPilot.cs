//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 验证用的走法。干站不动，稳妥贴着弹列擦过去再躲开近弹
//---

namespace DanMu.Common
{

    /// <summary>不改局里的东西，只给出这一拍该往哪移多少像素。</summary>
    public static class DanMuPilot
    {

        public const int Idle = 0;

        public const int Careful = 1;

        /// <summary>这一拍的横向位移，像素。干站是 0。</summary>
        public static int Steer(DanMuGame game, int policy)
        {
            if (game == null || policy == Idle || game.Phase != DanMuGame.PhasePlay)
            {
                return 0;
            }

            var scale = DanMuCatalog.Scale;
            var px = game.PlayerRaw;
            var want = px;
            var enemy = Nearest(game, px);
            if (enemy >= 0)
            {
                want = game.EnemyX(enemy) + DanMuCatalog.AlignPx * scale;
                var edge = (DanMuCatalog.Width - 12) * scale;
                if (want > edge)
                {
                    want = game.EnemyX(enemy) - DanMuCatalog.AlignPx * scale;
                }
            }

            var py = DanMuCatalog.PlayerY * scale;
            var band = 14 * scale;
            var push = 20 * scale;
            for (var n = 0; n < 4; n++)
            {
                var moved = false;
                for (var i = 0; i < game.BulletSlots; i++)
                {
                    if (game.BulletOn(i) == 0)
                    {
                        continue;
                    }

                    var vy = game.BulletVy(i);
                    if (vy >= 0)
                    {
                        continue;
                    }

                    var dy = game.BulletY(i) - py;
                    if (dy < 0)
                    {
                        continue;
                    }

                    var ticks = dy / (-vy);
                    if (ticks < 0 || ticks > 36)
                    {
                        continue;
                    }

                    var ax = game.BulletX(i) + game.BulletVx(i) * ticks;
                    var gap = ax - want;
                    if (gap < 0)
                    {
                        gap = -gap;
                    }

                    if (gap > band)
                    {
                        continue;
                    }

                    want = px >= ax ? ax + push : ax - push;
                    moved = true;
                    break;
                }

                if (!moved)
                {
                    break;
                }
            }

            var min = 12 * scale;
            var max = (DanMuCatalog.Width - 12) * scale;
            if (want < min)
            {
                want = min;
            }

            if (want > max)
            {
                want = max;
            }

            var delta = want - px;
            var step = DanMuCatalog.PlayerSpeed * scale;
            if (delta > step)
            {
                delta = step;
            }

            if (delta < -step)
            {
                delta = -step;
            }

            return delta / scale;
        }

        private static int Nearest(DanMuGame game, int px)
        {
            var best = -1;
            var bestDist = int.MaxValue;
            for (var i = 0; i < game.EnemySlots; i++)
            {
                if (game.EnemyOn(i) == 0)
                {
                    continue;
                }

                var dist = game.EnemyX(i) - px;
                if (dist < 0)
                {
                    dist = -dist;
                }

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = i;
                }
            }

            return best;
        }
    }
}
