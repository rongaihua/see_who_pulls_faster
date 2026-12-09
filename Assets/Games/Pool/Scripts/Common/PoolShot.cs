//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 找一杆能打的球。对方和验证用同一套，打在拷走的那张桌上
//---

using System;

namespace Pool.Common
{

    /// <summary>一杆的角度和力度。侧旋留给人手，找杆时不带。</summary>
    public struct PoolAim
    {

        /// <summary>弧度，0 向右。</summary>
        public float Angle;

        /// <summary>初速。</summary>
        public float Speed;

        /// <summary>这一杆在拷贝桌上的好坏。只用于挑杆。</summary>
        public int Score;
    }

    /// <summary>直线进袋优先。没有就朝自己的球打。</summary>
    public static class PoolShot
    {

        private static readonly float[] Speeds = { 190f, 270f, 360f, 480f, 640f };

        /// <summary>在拷贝上把这一杆打完，直到停稳并结算。</summary>
        public static void Play(PoolTable table, float angle, float speed, float side, float follow)
        {
            if (!PoolRules.Strike(table, angle, speed, side, follow))
            {
                return;
            }

            for (var i = 0; i < 720; i++)
            {
                PoolSim.Tick(table);
                if (!PoolSim.Moving(table))
                {
                    break;
                }
            }

            if (table.Phase != PoolRules.Roll)
            {
                return;
            }

            if (PoolSim.Moving(table))
            {
                PoolSim.Halt(table);
            }

            PoolRules.Resolve(table);
        }

        /// <summary>给当前这一方找一杆。scratch 只做演算，打完就丢。</summary>
        public static PoolAim Find(PoolTable table, PoolTable scratch)
        {
            var best = new PoolAim { Score = -100000, Speed = 360f };
            var cue = table.Balls[0];
            var shooter = table.Turn;
            var clean = false;
            for (var i = 1; i < PoolTable.Count && !clean; i++)
            {
                if (table.Balls[i].Down || !OwnTarget(table, shooter, i))
                {
                    continue;
                }

                for (var p = 0; p < PoolTable.PocketCount && !clean; p++)
                {
                    if (!Ghost(table, i, p, out var gx, out var gy))
                    {
                        continue;
                    }

                    if (!See(table, 0, i, cue.X, cue.Y, gx, gy))
                    {
                        continue;
                    }

                    PoolTable.Pocket(p, out var px, out var py, out _);
                    if (!See(table, i, -1, table.Balls[i].X, table.Balls[i].Y, px, py))
                    {
                        continue;
                    }

                    var angle = (float)Math.Atan2(gy - cue.Y, gx - cue.X);
                    for (var s = 0; s < Speeds.Length; s++)
                    {
                        var score = Try(table, scratch, shooter, angle, Speeds[s]);
                        if (score > best.Score)
                        {
                            best.Score = score;
                            best.Angle = angle;
                            best.Speed = Speeds[s];
                        }

                        if (score >= 500)
                        {
                            clean = true;
                            break;
                        }
                    }
                }
            }

            if (best.Score < 400)
            {
                var fallback = Fallback(table, scratch, shooter, cue.X, cue.Y);
                if (fallback.Score > best.Score)
                {
                    best = fallback;
                }
            }

            return best;
        }

        private static PoolAim Fallback(PoolTable table, PoolTable scratch, int shooter, float cueX, float cueY)
        {
            var best = new PoolAim { Score = -100000, Speed = 320f, Angle = 0f };
            var near = -1;
            var nearD = 0f;
            var balls = table.Balls;
            for (var i = 1; i < PoolTable.Count; i++)
            {
                if (balls[i].Down || !OwnTarget(table, shooter, i))
                {
                    continue;
                }

                var dx = balls[i].X - cueX;
                var dy = balls[i].Y - cueY;
                var d = dx * dx + dy * dy;
                if (near < 0 || d < nearD)
                {
                    near = i;
                    nearD = d;
                }
            }

            if (near < 0)
            {
                best.Score = 0;
                return best;
            }

            var baseAngle = (float)Math.Atan2(balls[near].Y - cueY, balls[near].X - cueX);
            for (var deg = -10; deg <= 10; deg += 10)
            {
                var angle = baseAngle + deg * ((float)Math.PI / 180f);
                for (var s = 0; s < Speeds.Length; s++)
                {
                    var score = Try(table, scratch, shooter, angle, Speeds[s]);
                    if (score > best.Score)
                    {
                        best.Score = score;
                        best.Angle = angle;
                        best.Speed = Speeds[s];
                    }
                }
            }

            return best;
        }

        private static int Try(PoolTable table, PoolTable scratch, int shooter, float angle, float speed)
        {
            table.CopyTo(scratch);
            Play(scratch, angle, speed, 0f, 0f);
            if (scratch.Phase == PoolRules.Roll)
            {
                return -100000;
            }

            if (scratch.Phase == PoolRules.Over)
            {
                return scratch.Winner == shooter ? 10000 : -10000;
            }

            if (scratch.Phase == PoolRules.Place)
            {
                return -200;
            }

            var own = 0;
            var other = 0;
            for (var i = 1; i < PoolTable.Count; i++)
            {
                if (table.Balls[i].Down || !scratch.Balls[i].Down)
                {
                    continue;
                }

                if (i != 8 && IsOwn(table, shooter, i))
                {
                    own++;
                }
                else
                {
                    other++;
                }
            }

            var score = own * 120 - other * 25;
            if (own > 0 && scratch.Turn == shooter)
            {
                score += 80;
            }

            if (own == 1 && other == 0 && scratch.Turn == shooter)
            {
                score += 500;
            }

            return score;
        }

        private static bool OwnTarget(PoolTable table, int shooter, int id)
        {
            if (table.Break || table.Group == PoolRules.Open)
            {
                return id != 8;
            }

            if (PoolRules.Cleared(table, shooter))
            {
                return id == 8;
            }

            return IsOwn(table, shooter, id);
        }

        private static bool IsOwn(PoolTable table, int shooter, int id)
        {
            if (id == 8)
            {
                return false;
            }

            if (table.Group == PoolRules.Open)
            {
                return true;
            }

            var solids = PoolRules.ShooterSolids(table, shooter);
            return solids ? id <= 7 : id >= 9;
        }

        private static bool Ghost(PoolTable table, int ball, int pocket, out float gx, out float gy)
        {
            PoolTable.Pocket(pocket, out var px, out var py, out _);
            var bx = table.Balls[ball].X;
            var by = table.Balls[ball].Y;
            var dx = px - bx;
            var dy = py - by;
            var len = Math.Sqrt(dx * dx + dy * dy);
            gx = 0f;
            gy = 0f;
            if (len < PoolTable.Radius * 2.4)
            {
                return false;
            }

            var ux = dx / len;
            var uy = dy / len;
            gx = (float)(bx - ux * PoolTable.Radius * 2.0);
            gy = (float)(by - uy * PoolTable.Radius * 2.0);
            var r = PoolTable.Radius;
            return gx >= r && gy >= r && gx <= PoolTable.Width - r && gy <= PoolTable.Height - r;
        }

        private static bool See(PoolTable table, int ignoreA, int ignoreB, float x0, float y0, float x1, float y1)
        {
            var dx = x1 - x0;
            var dy = y1 - y0;
            var len2 = dx * dx + dy * dy;
            if (len2 < 1f)
            {
                return true;
            }

            var limit = PoolTable.Radius * 2f;
            var limit2 = limit * limit;
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (i == ignoreA || i == ignoreB || balls[i].Down)
                {
                    continue;
                }

                var t = ((balls[i].X - x0) * dx + (balls[i].Y - y0) * dy) / len2;
                if (t < 0f)
                {
                    t = 0f;
                }
                else if (t > 1f)
                {
                    t = 1f;
                }

                var cx = x0 + dx * t;
                var cy = y0 + dy * t;
                var ox = balls[i].X - cx;
                var oy = balls[i].Y - cy;
                if (ox * ox + oy * oy < limit2)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
