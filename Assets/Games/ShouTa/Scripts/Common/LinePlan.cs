//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 用和局内同一套演算走完八张图。只在验证时盖这些建筑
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
    /// 确认每张图的二十波守得住，并且一座不盖会守不住。
    /// </summary>
    public static class LinePlan
    {

        private static readonly LineStep[][] Steps =
        {
            new[]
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
            },
            new[]
            {
                new LineStep(0, 6, 6, 1),
                new LineStep(0, 4, 8, 1),
                new LineStep(0, 4, 4, 1),
                new LineStep(0, 3, 6, 1),
                new LineStep(0, 1, 2, 10),
                new LineStep(2, 7, 8, 5),
                new LineStep(3, 7, 4, 2),
                new LineStep(4, 7, 6, 3),
                new LineStep(6, 3, 8, 4),
                new LineStep(8, 3, 4, 6),
                new LineStep(9, 5, 6, 7),
                new LineStep(10, 4, 6, 8),
                new LineStep(11, 5, 8, 9),
                new LineStep(12, 5, 4, 1),
                new LineStep(14, 6, 8, 3),
                new LineStep(16, 6, 4, 4),
            },
            new[]
            {
                new LineStep(0, 3, 6, 1),
                new LineStep(0, 4, 8, 1),
                new LineStep(0, 3, 8, 1),
                new LineStep(0, 2, 6, 1),
                new LineStep(0, 5, 12, 10),
                new LineStep(2, 3, 10, 5),
                new LineStep(3, 2, 10, 2),
                new LineStep(4, 3, 4, 3),
                new LineStep(6, 4, 4, 4),
                new LineStep(8, 3, 12, 6),
                new LineStep(9, 3, 2, 7),
                new LineStep(10, 2, 8, 8),
                new LineStep(11, 4, 6, 9),
                new LineStep(12, 2, 4, 1),
                new LineStep(14, 4, 10, 3),
                new LineStep(16, 4, 12, 4),
            },
            new[]
            {
                new LineStep(0, 6, 4, 1),
                new LineStep(0, 8, 4, 1),
                new LineStep(0, 4, 4, 1),
                new LineStep(0, 6, 3, 1),
                new LineStep(0, 2, 1, 10),
                new LineStep(2, 8, 5, 5),
                new LineStep(3, 4, 5, 2),
                new LineStep(4, 6, 5, 3),
                new LineStep(6, 4, 3, 4),
                new LineStep(8, 8, 3, 6),
                new LineStep(9, 6, 2, 7),
                new LineStep(10, 6, 6, 8),
                new LineStep(11, 4, 6, 9),
                new LineStep(12, 8, 6, 1),
                new LineStep(14, 2, 4, 3),
                new LineStep(16, 10, 4, 4),
            },
            new[]
            {
                new LineStep(0, 10, 7, 1),
                new LineStep(0, 10, 8, 1),
                new LineStep(0, 10, 3, 1),
                new LineStep(0, 9, 7, 1),
                new LineStep(0, 13, 11, 10),
                new LineStep(2, 9, 8, 5),
                new LineStep(3, 9, 3, 2),
                new LineStep(4, 5, 5, 3),
                new LineStep(6, 5, 10, 4),
                new LineStep(8, 10, 5, 6),
                new LineStep(9, 4, 7, 7),
                new LineStep(10, 7, 7, 8),
                new LineStep(11, 8, 7, 9),
                new LineStep(12, 4, 8, 1),
                new LineStep(14, 10, 2, 3),
                new LineStep(16, 4, 3, 4),
            },
            new[]
            {
                new LineStep(0, 10, 6, 1),
                new LineStep(0, 7, 6, 1),
                new LineStep(0, 8, 6, 1),
                new LineStep(0, 5, 6, 1),
                new LineStep(0, 1, 2, 10),
                new LineStep(2, 9, 6, 5),
                new LineStep(3, 9, 4, 2),
                new LineStep(4, 9, 8, 3),
                new LineStep(6, 11, 6, 4),
                new LineStep(8, 6, 6, 6),
                new LineStep(9, 8, 4, 7),
                new LineStep(10, 7, 4, 8),
                new LineStep(11, 8, 8, 9),
                new LineStep(12, 4, 6, 1),
                new LineStep(14, 10, 4, 3),
                new LineStep(16, 10, 8, 4),
            },
            new[]
            {
                new LineStep(0, 8, 8, 1),
                new LineStep(0, 6, 6, 1),
                new LineStep(0, 4, 8, 1),
                new LineStep(0, 6, 10, 1),
                new LineStep(0, 1, 2, 10),
                new LineStep(2, 8, 7, 5),
                new LineStep(3, 5, 10, 2),
                new LineStep(4, 4, 7, 3),
                new LineStep(6, 4, 9, 4),
                new LineStep(8, 7, 6, 6),
                new LineStep(9, 5, 6, 7),
                new LineStep(10, 6, 8, 8),
                new LineStep(11, 7, 8, 9),
                new LineStep(12, 9, 4, 1),
                new LineStep(14, 10, 5, 3),
                new LineStep(16, 10, 9, 4),
            },
            new[]
            {
                new LineStep(0, 4, 4, 1),
                new LineStep(0, 5, 4, 1),
                new LineStep(0, 3, 4, 1),
                new LineStep(0, 4, 6, 1),
                new LineStep(0, 1, 2, 10),
                new LineStep(2, 4, 2, 5),
                new LineStep(3, 6, 4, 2),
                new LineStep(4, 5, 2, 3),
                new LineStep(6, 5, 6, 4),
                new LineStep(8, 2, 4, 6),
                new LineStep(9, 3, 2, 7),
                new LineStep(10, 3, 6, 8),
                new LineStep(11, 6, 6, 9),
                new LineStep(12, 6, 2, 1),
                new LineStep(14, 2, 6, 3),
                new LineStep(16, 2, 2, 4),
            },
        };

        /// <summary>
        /// 八张图都守住返回 true。没守住时 map 是图的下标，code 是失败原因：
        /// -2 路是断的，-3 一座不盖也能守住，大于等于 0 是没守住的波次。
        /// </summary>
        public static bool Holds(out int map, out int code)
        {
            for (var i = 0; i < LineMaps.Count; i++)
            {
                map = i;
                if (i >= Steps.Length)
                {
                    code = -2;
                    return false;
                }

                code = Check(i);
                if (code != -1)
                {
                    return false;
                }
            }

            map = -1;
            code = -1;
            return true;
        }

        private static int Check(int map)
        {
            if (LineMaps.Get(map).PathCount <= 0)
            {
                return -2;
            }

            var steps = Steps[map];
            if (Won(map, steps, false, false, out _))
            {
                return -3;
            }

            if (!Won(map, steps, true, true, out var wave))
            {
                return wave;
            }

            if (!Won(map, steps, true, false, out wave))
            {
                return wave;
            }

            return -1;
        }

        private static bool Won(int map, LineStep[] steps, bool build, bool skip, out int wave)
        {
            var game = new LineGame(map);
            var done = new bool[steps.Length];
            wave = 0;
            for (var tick = 0; tick < 80000; tick++)
            {
                if (build)
                {
                    Buy(game, steps, done);
                }

                if (skip && game.Phase == LineGame.PhaseBreak && Ready(game, steps, done))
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

        private static void Buy(LineGame game, LineStep[] steps, bool[] done)
        {
            for (var i = 0; i < steps.Length; i++)
            {
                if (done[i] || steps[i].Wave > game.Wave)
                {
                    continue;
                }

                if (game.TryBuild(steps[i].Col, steps[i].Row, steps[i].Kind))
                {
                    done[i] = true;
                }
            }
        }

        private static bool Ready(LineGame game, LineStep[] steps, bool[] done)
        {
            for (var i = 0; i < steps.Length; i++)
            {
                if (done[i] || steps[i].Wave > game.Wave)
                {
                    continue;
                }

                if (LineCatalog.Build(steps[i].Kind).Cost <= game.Gold)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
