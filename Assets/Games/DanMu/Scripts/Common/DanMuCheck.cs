//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 确认擦弹、挨打，以及五关干站会输、稳妥能过
//---

namespace DanMu.Common
{

    /// <summary>和局内同一拍。返回 null 就是过了。</summary>
    public static class DanMuCheck
    {

        /// <summary>擦弹和命中各测一次，五关两种走法都打完，再连打五关。</summary>
        public static string Prove()
        {
            var duel = Duel();
            if (duel != null)
            {
                return duel;
            }

            for (var stage = 0; stage < DanMuCatalog.StageCount; stage++)
            {
                var careful = Play(stage, DanMuPilot.Careful, out var graze, out var tick);
                if (careful != DanMuGame.PhaseWon)
                {
                    return DanMuCatalog.Name(stage) + " 稳妥没过，结果 " + careful + " 拍 " + tick;
                }

                if (graze <= 0)
                {
                    return DanMuCatalog.Name(stage) + " 稳妥没有擦弹";
                }

                var idle = Play(stage, DanMuPilot.Idle, out _, out var idleTick);
                if (idle != DanMuGame.PhaseLost)
                {
                    return DanMuCatalog.Name(stage) + " 干站没有输，结果 " + idle + " 拍 " + idleTick;
                }
            }

            var run = Campaign();
            if (run != null)
            {
                return run;
            }

            return null;
        }

        private static string Duel()
        {
            var game = new DanMuGame(0);
            game.Quiet();
            game.PlaceBullet(game.PlayerX + DanMuCatalog.AlignPx, DanMuCatalog.PlayerY);
            game.Step(0);
            if (game.Graze != 1 || game.Lives != DanMuCatalog.StartLives)
            {
                return "贴着弹没有擦到";
            }

            game.PlaceBullet(game.PlayerX, DanMuCatalog.PlayerY);
            var before = game.Lives;
            game.Step(0);
            if (game.Lives != before - 1)
            {
                return "弹打在身上没有掉残机";
            }

            return null;
        }

        private static string Campaign()
        {
            var game = new DanMuGame(0);
            for (var stage = 0; stage < DanMuCatalog.StageCount; stage++)
            {
                var guard = DanMuCatalog.TimeLimit(stage) + 2;
                while (game.Phase == DanMuGame.PhasePlay && guard-- > 0)
                {
                    game.Step(DanMuPilot.Steer(game, DanMuPilot.Careful));
                }

                if (game.Phase != DanMuGame.PhaseWon)
                {
                    return "连打停在 " + DanMuCatalog.Name(game.Stage) + " 结果 " + game.Phase;
                }

                if (stage + 1 < DanMuCatalog.StageCount && !game.Advance())
                {
                    return "连打没有进下一关";
                }
            }

            if (game.Stage != DanMuCatalog.StageCount - 1 || game.Phase != DanMuGame.PhaseWon)
            {
                return "连打没有到终局";
            }

            return null;
        }

        private static int Play(int stage, int policy, out int graze, out int tick)
        {
            var game = new DanMuGame(stage);
            var guard = DanMuCatalog.TimeLimit(stage) + 2;
            while (game.Phase == DanMuGame.PhasePlay && guard-- > 0)
            {
                game.Step(DanMuPilot.Steer(game, policy));
            }

            graze = game.StageGraze;
            tick = game.Tick;
            return game.Phase;
        }
    }
}
