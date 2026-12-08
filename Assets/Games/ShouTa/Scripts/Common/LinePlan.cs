//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 用和局内同一套演算走完二十波。只在验证时盖这些建筑
//---

namespace ShouTa.Common
{

    /// <summary>验证用的一座预定建筑。波次从 0 开始，到了这波就盖。</summary>
    public readonly struct LineStep
    {

        /// <summary>从这一波起可以盖。</summary>
        public readonly int Wave;

        /// <summary>列。</summary>
        public readonly int Col;

        /// <summary>行，从上往下。</summary>
        public readonly int Row;

        /// <summary>建筑种类。</summary>
        public readonly int Kind;

        /// <summary>填一步。</summary>
        public LineStep(int wave, int col, int row, int kind)
        {
            Wave = wave;
            Col = col;
            Row = row;
            Kind = kind;
        }
    }

    /// <summary>
    /// 确认这张图的二十波守得住，并且一座不盖会守不住。
    /// </summary>
    public static class LinePlan
    {

        private static readonly LineStep[] Steps =
        {
            new LineStep(0, 6, 2, 1),
            new LineStep(0, 2, 4, 1),
            new LineStep(0, 6, 6, 1),
            new LineStep(0, 2, 8, 1),
            new LineStep(0, 5, 10, 10),
            new LineStep(2, 6, 4, 5),
            new LineStep(3, 2, 6, 2),
            new LineStep(4, 6, 8, 3),
            new LineStep(6, 2, 10, 4),
            new LineStep(8, 4, 2, 6),
            new LineStep(9, 4, 4, 7),
            new LineStep(10, 4, 8, 8),
            new LineStep(11, 4, 6, 9),
            new LineStep(12, 5, 2, 1),
            new LineStep(14, 3, 10, 3),
            new LineStep(16, 5, 6, 4),
        };

        /// <summary>
        /// 守住了返回 -1。没守住返回失败的波次下标。
        /// 路是断的返回 -2，一座不盖也能混过去返回 -3。
        /// </summary>
        public static int FirstBroken()
        {
            if (LineMap.PathCount <= 0)
            {
                return -2;
            }

            if (Won(false, false, out _))
            {
                return -3;
            }

            if (!Won(true, true, out var wave))
            {
                return wave;
            }

            if (!Won(true, false, out wave))
            {
                return wave;
            }

            return -1;
        }

        private static bool Won(bool build, bool skip, out int wave)
        {
            var game = new LineGame();
            var done = new bool[Steps.Length];
            wave = 0;
            for (var tick = 0; tick < 80000; tick++)
            {
                if (build)
                {
                    Buy(game, done);
                }

                if (skip && game.Phase == LineGame.PhaseBreak && Ready(game, done))
                {
                    game.SkipBreak();
                }

                game.Tick();
                wave = game.Wave;
                if (game.Phase == LineGame.PhaseWon)
                {
                    return true;
                }

                if (game.Phase == LineGame.PhaseLost)
                {
                    return false;
                }
            }

            return false;
        }

        private static void Buy(LineGame game, bool[] done)
        {
            for (var i = 0; i < Steps.Length; i++)
            {
                if (done[i] || Steps[i].Wave > game.Wave)
                {
                    continue;
                }

                if (game.TryBuild(Steps[i].Col, Steps[i].Row, Steps[i].Kind))
                {
                    done[i] = true;
                }
            }
        }

        private static bool Ready(LineGame game, bool[] done)
        {
            for (var i = 0; i < Steps.Length; i++)
            {
                if (done[i] || Steps[i].Wave > game.Wave)
                {
                    continue;
                }

                if (LineCatalog.Build(Steps[i].Kind).Cost <= game.Gold)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
