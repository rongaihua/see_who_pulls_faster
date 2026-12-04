//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 离线自动打关：验证每关用“贪心放置 + 吸尘器”能不能通关
//---------------------------------------------------------------------------------------

using System.Collections.Generic;

namespace Tzxc.Common
{
    /// <summary>
    /// 自动打关器。它不负责画面，只负责把规则跑完，给编辑器自检和 LevelLab 用。
    /// </summary>
    public static class TzxcSimulator
    {
        /// <summary>
        /// 贪心放盒子、能吃就吃，卡住再用吸尘器，直到赢、走不动或步数用尽。
        /// </summary>
        public static TzxcSimResult Run(TzxcLevel level, int maxSteps = 20000)
        {
            var result = new TzxcSimResult();
            var game = new TzxcGame(level);
            var reserved = new HashSet<int>();
            var steps = 0;
            var vacuums = 0;

            while (steps < maxSteps)
            {
                steps++;
                if (game.IsWon)
                {
                    result.Won = true;
                    break;
                }

                var picks = Step(game, reserved);
                if (picks == 0)
                {
                    if (!PlaceRound(game))
                    {
                        if (!TryVacuum(game, ref vacuums))
                        {
                            break;
                        }
                    }
                }
                else
                {
                    PlaceRound(game);
                }
            }

            result.Steps = steps;
            result.Vacuums = vacuums;
            result.Remaining = game.Remaining;
            result.Won = game.IsWon;
            return result;
        }

        /// <summary>
        /// 每个有罐子的车位找一个目标、预定格子、吃一格并扣容量。返回这一拍吃掉的格数。
        /// </summary>
        private static int Step(TzxcGame game, HashSet<int> reserved)
        {
            var picks = 0;
            for (var slot = 0; slot < TzxcGame.SlotCount; slot++)
            {
                var box = game.Slots[slot];
                if (box == null || box.Released || box.Capacity <= 0)
                {
                    continue;
                }

                if (!game.FindTarget(box, reserved, out var target))
                {
                    continue;
                }

                var key = target.Cell.Y * game.Width + target.Cell.X;
                reserved.Add(key);
                if (game.Pickup(target))
                {
                    picks++;
                }

                reserved.Remove(key);
                game.Consume(box);
            }

            return picks;
        }

        /// <summary>
        /// 有空位就继续放队首。这一只被挡住就换一列，一列都放不下就停。
        /// </summary>
        private static bool PlaceRound(TzxcGame game)
        {
            var placedAny = false;
            while (true)
            {
                var slot = game.FirstFreeSlot();
                if (slot < 0)
                {
                    break;
                }

                var chosen = ChooseFrontBox(game, slot);
                if (chosen == null)
                {
                    break;
                }

                if (game.PlaceBox(chosen) != null)
                {
                    placedAny = true;
                    continue;
                }

                // 被联动/相邻车位挡住，换一列试试
                var placed = false;
                for (var c = 0; c < game.Queue.Length; c++)
                {
                    var other = game.Front(c);
                    if (other == null || other == chosen || !other.Normal)
                    {
                        continue;
                    }

                    if (game.PlaceBox(other) != null)
                    {
                        placed = true;
                        placedAny = true;
                        break;
                    }
                }

                if (!placed)
                {
                    break;
                }
            }

            return placedAny;
        }

        /// <summary>
        /// 优先放当前空位入口能吃到的颜色，否则拿最靠前的普通队首。
        /// </summary>
        private static TzxcBox ChooseFrontBox(TzxcGame game, int freeSlot)
        {
            TzxcBox fallback = null;
            for (var c = 0; c < game.Queue.Length; c++)
            {
                var box = game.Front(c);
                if (box == null || !box.Normal)
                {
                    continue;
                }

                if (fallback == null)
                {
                    fallback = box;
                }

                if (game.Board.HasTarget(box.Color, game.SlotColumn(freeSlot), null))
                {
                    return box;
                }
            }

            return fallback;
        }

        /// <summary>
        /// 选一个车位上够不着、盘上还剩得最多的颜色吸掉。
        /// </summary>
        private static bool TryVacuum(TzxcGame game, ref int vacuums)
        {
            var bestColor = -1;
            var bestRemaining = 0;
            for (var slot = 0; slot < TzxcGame.SlotCount; slot++)
            {
                var box = game.Slots[slot];
                if (box == null || box.Released || box.Capacity <= 0)
                {
                    continue;
                }

                var remaining = game.Board.RemainingOf(box.Color);
                if (remaining <= 0)
                {
                    continue;
                }

                var reserved = new HashSet<int>();
                if (game.FindTarget(box, reserved, out _))
                {
                    continue;
                }

                if (remaining > bestRemaining)
                {
                    bestRemaining = remaining;
                    bestColor = box.Color;
                }
            }

            if (bestColor < 0)
            {
                return false;
            }

            game.VacuumColor((byte)bestColor, null);
            vacuums++;
            return true;
        }
    }
}
