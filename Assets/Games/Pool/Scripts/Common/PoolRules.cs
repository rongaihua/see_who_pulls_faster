//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 八球这一杆停稳之后谁继续、谁犯规、谁赢
//---

using System;

namespace Pool.Common
{

    /// <summary>
    /// 规则只改传入的那张桌子。出杆、自由球、停稳结算走这里。
    /// </summary>
    public static class PoolRules
    {

        /// <summary>你。</summary>
        public const int You = 0;

        /// <summary>对方。</summary>
        public const int Cpu = 1;

        /// <summary>花色还没定。</summary>
        public const int Open = 0;

        /// <summary>你打实心。</summary>
        public const int YouSolids = 1;

        /// <summary>你打花色。</summary>
        public const int YouStripes = 2;

        /// <summary>可以击球。</summary>
        public const int Aim = 0;

        /// <summary>球还在走。</summary>
        public const int Roll = 1;

        /// <summary>自由球，把白球放上台。</summary>
        public const int Place = 2;

        /// <summary>这一局结束了。</summary>
        public const int Over = 3;

        /// <summary>停稳时按这个角度和初速击出。角度是弧度，0 向右。侧旋和跟进各是 -1 到 1。</summary>
        public static bool Strike(PoolTable table, float angle, float speed, float side, float follow)
        {
            if (table.Phase != Aim)
            {
                return false;
            }

            ref var cue = ref table.Balls[0];
            if (cue.Down || speed < 8f)
            {
                return false;
            }

            if (speed > PoolSim.MaxLaunch)
            {
                speed = PoolSim.MaxLaunch;
            }

            cue.Vx = (float)Math.Cos(angle) * speed;
            cue.Vy = (float)Math.Sin(angle) * speed;
            cue.Side = Clamp(side);
            cue.Follow = Clamp(follow);
            table.FirstHit = -1;
            table.RailAfterHit = false;
            var mask = 0;
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (!balls[i].Down)
                {
                    mask |= 1 << i;
                }
            }

            table.UpMask = mask;
            table.Phase = Roll;
            table.Revision++;
            return true;
        }

        /// <summary>自由球放到这个点。压着别的球、或在袋口里，就不放。</summary>
        public static bool PutCue(PoolTable table, float x, float y)
        {
            if (table.Phase != Place)
            {
                return false;
            }

            var r = PoolTable.Radius;
            if (x < r || y < r || x > PoolTable.Width - r || y > PoolTable.Height - r)
            {
                return false;
            }

            if (InPocket(x, y))
            {
                return false;
            }

            var balls = table.Balls;
            var min = r * 2f;
            var min2 = min * min;
            for (var i = 1; i < PoolTable.Count; i++)
            {
                if (balls[i].Down)
                {
                    continue;
                }

                var dx = balls[i].X - x;
                var dy = balls[i].Y - y;
                if (dx * dx + dy * dy < min2)
                {
                    return false;
                }
            }

            balls[0].X = x;
            balls[0].Y = y;
            balls[0].Vx = 0f;
            balls[0].Vy = 0f;
            balls[0].Side = 0f;
            balls[0].Follow = 0f;
            balls[0].Down = false;
            table.Phase = Aim;
            table.Note = AimText(table);
            table.Revision++;
            return true;
        }

        /// <summary>在台面上找一个空位放下白球。</summary>
        public static bool PlaceFree(PoolTable table)
        {
            if (table.Phase != Place)
            {
                return false;
            }

            if (PutCue(table, PoolTable.Width * 0.22f, PoolTable.Height * 0.5f))
            {
                return true;
            }

            for (var y = PoolTable.Height * 0.5f; y >= 48f; y -= 26f)
            {
                if (ScanRow(table, y))
                {
                    return true;
                }
            }

            for (var y = PoolTable.Height * 0.5f + 26f; y <= PoolTable.Height - 48f; y += 26f)
            {
                if (ScanRow(table, y))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ScanRow(PoolTable table, float y)
        {
            for (var x = 80f; x <= PoolTable.Width - 80f; x += 36f)
            {
                if (PutCue(table, x, y))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>球都停了。谁继续、谁拿自由球、这一局有没有结束，都写回这张桌子。</summary>
        public static void Resolve(PoolTable table)
        {
            if (table.Phase != Roll)
            {
                return;
            }

            var balls = table.Balls;
            var shooter = table.Turn;
            var wasBreak = table.Break;
            var cueDown = balls[0].Down && Bit(table.UpMask, 0);
            var eightThis = balls[8].Down && Bit(table.UpMask, 8);
            var sunkSolid = 0;
            var sunkStripe = 0;
            for (var i = 1; i < PoolTable.Count; i++)
            {
                if (i == 8 || !balls[i].Down || !Bit(table.UpMask, i))
                {
                    continue;
                }

                if (i <= 7)
                {
                    sunkSolid++;
                }
                else
                {
                    sunkStripe++;
                }
            }

            var onEight = WasCleared(table, shooter);
            var foul = IsFoul(table, shooter, onEight, cueDown, eightThis, sunkSolid + sunkStripe);
            if (wasBreak && eightThis)
            {
                SpotEight(table);
                eightThis = false;
            }

            if (!wasBreak && eightThis)
            {
                table.Winner = !onEight || foul ? 1 - shooter : shooter;
                table.Phase = Over;
                table.Break = false;
                table.Note = table.Winner == You ? "你赢了" : "你输了";
                table.Revision++;
                return;
            }

            if (!wasBreak && table.Group == Open && !foul)
            {
                if (sunkSolid > 0 && sunkStripe == 0)
                {
                    table.Group = shooter == You ? YouSolids : YouStripes;
                }
                else if (sunkStripe > 0 && sunkSolid == 0)
                {
                    table.Group = shooter == You ? YouStripes : YouSolids;
                }
            }

            var own = wasBreak || table.Group == Open
                ? sunkSolid + sunkStripe
                : ShooterSolids(table, shooter) ? sunkSolid : sunkStripe;
            table.Break = false;
            if (foul)
            {
                balls[0].Down = true;
                balls[0].Vx = 0f;
                balls[0].Vy = 0f;
                balls[0].Side = 0f;
                balls[0].Follow = 0f;
                table.Turn = 1 - shooter;
                table.Phase = Place;
                table.Note = shooter == You ? "犯规，对方自由球" : "对方犯规，你自由球";
                table.Revision++;
                return;
            }

            if (own <= 0)
            {
                table.Turn = 1 - shooter;
            }

            table.Phase = Aim;
            table.Note = AimText(table);
            table.Revision++;
        }

        /// <summary>界面上的那一句。结束语由结算单独写。</summary>
        public static string AimText(PoolTable table)
        {
            if (table.Phase == Place)
            {
                return table.Turn == You ? "自由球，把白球拖到台面上" : "对方自由球";
            }

            if (table.Break && table.Turn == You)
            {
                return "你开球";
            }

            var who = table.Turn == You ? "你的回合" : "对方回合";
            if (table.Group == Open)
            {
                return who + " · 花色未定";
            }

            if (Cleared(table, table.Turn))
            {
                return who + " · 打黑8";
            }

            return who + (ShooterSolids(table, table.Turn) ? " · 实心" : " · 花色");
        }

        /// <summary>这一方是不是打实心。</summary>
        public static bool ShooterSolids(PoolTable table, int shooter)
        {
            if (table.Group == YouSolids)
            {
                return shooter == You;
            }

            if (table.Group == YouStripes)
            {
                return shooter == Cpu;
            }

            return false;
        }

        /// <summary>这一方自己的球是不是都已经进了。</summary>
        public static bool Cleared(PoolTable table, int shooter)
        {
            if (table.Group == Open)
            {
                return false;
            }

            var solids = ShooterSolids(table, shooter);
            var balls = table.Balls;
            for (var i = 1; i <= 7; i++)
            {
                var id = solids ? i : i + 8;
                if (!balls[id].Down)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool WasCleared(PoolTable table, int shooter)
        {
            if (table.Group == Open)
            {
                return false;
            }

            var solids = ShooterSolids(table, shooter);
            for (var i = 1; i <= 7; i++)
            {
                var id = solids ? i : i + 8;
                if (Bit(table.UpMask, id))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsFoul(PoolTable table, int shooter, bool onEight, bool cueDown, bool eightThis,
            int sunkObject)
        {
            if (cueDown || table.FirstHit < 0)
            {
                return true;
            }

            if (!LegalFirst(table, shooter, onEight, table.FirstHit))
            {
                return true;
            }

            if (sunkObject == 0 && !eightThis && !table.RailAfterHit)
            {
                return true;
            }

            return false;
        }

        private static bool LegalFirst(PoolTable table, int shooter, bool onEight, int hit)
        {
            if (hit <= 0 || hit >= PoolTable.Count)
            {
                return false;
            }

            if (table.Break)
            {
                return true;
            }

            if (onEight)
            {
                return hit == 8;
            }

            if (table.Group == Open)
            {
                return hit != 8;
            }

            if (ShooterSolids(table, shooter))
            {
                return hit >= 1 && hit <= 7;
            }

            return hit >= 9 && hit <= 15;
        }

        private static void SpotEight(PoolTable table)
        {
            ref var eight = ref table.Balls[8];
            eight.Down = false;
            eight.Vx = 0f;
            eight.Vy = 0f;
            eight.Side = 0f;
            eight.Follow = 0f;
            var x = PoolTable.Width * 0.72f;
            var y = PoolTable.Height * 0.5f;
            var min = PoolTable.Radius * 2f;
            var balls = table.Balls;
            for (var n = 0; n < 12; n++)
            {
                var blocked = InPocket(x, y);
                if (!blocked)
                {
                    for (var i = 0; i < PoolTable.Count; i++)
                    {
                        if (i == 8 || balls[i].Down)
                        {
                            continue;
                        }

                        var dx = balls[i].X - x;
                        var dy = balls[i].Y - y;
                        if (dx * dx + dy * dy < min * min)
                        {
                            blocked = true;
                            break;
                        }
                    }
                }

                if (!blocked)
                {
                    eight.X = x;
                    eight.Y = y;
                    return;
                }

                x -= min;
            }

            eight.X = x;
            eight.Y = y;
        }

        private static bool InPocket(float x, float y)
        {
            for (var p = 0; p < PoolTable.PocketCount; p++)
            {
                PoolTable.Pocket(p, out var px, out var py, out var capture);
                var dx = x - px;
                var dy = y - py;
                if (dx * dx + dy * dy <= capture * capture)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Bit(int mask, int index)
        {
            return (mask & (1 << index)) != 0;
        }

        private static float Clamp(float value)
        {
            if (value < -1f)
            {
                return -1f;
            }

            if (value > 1f)
            {
                return 1f;
            }

            return value;
        }
    }
}
