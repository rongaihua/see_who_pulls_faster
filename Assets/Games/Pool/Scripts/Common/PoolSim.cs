//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 八球往前推一拍。摩擦、侧旋、碰库、球碰球、落袋都不分配
//---

using System;

namespace Pool.Common
{

    /// <summary>桌子只读规则，球在传入的那一张上改。</summary>
    public static class PoolSim
    {

        /// <summary>一拍的秒数。</summary>
        public const float TickDt = 1f / 60f;

        /// <summary>每秒掉这么多速度。</summary>
        public const float Friction = 165f;

        /// <summary>慢过这个就停。</summary>
        public const float Rest = 8f;

        /// <summary>击球初速的上限。</summary>
        public const float MaxLaunch = 680f;

        private const float Bounce = 0.8f;
        private const float BallBounce = 0.96f;
        private const float RailKick = 48f;
        private const float Swerve = 70f;
        private const float SpinKeep = 0.986f;
        private const int Substeps = 4;

        /// <summary>还有球在走。</summary>
        public static bool Moving(PoolTable table)
        {
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (balls[i].Down)
                {
                    continue;
                }

                var vx = balls[i].Vx;
                var vy = balls[i].Vy;
                if (vx * vx + vy * vy > 1f)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>全部停住。超时的那一拍用。</summary>
        public static void Halt(PoolTable table)
        {
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                balls[i].Vx = 0f;
                balls[i].Vy = 0f;
                balls[i].Side = 0f;
                balls[i].Follow = 0f;
            }
        }

        /// <summary>推一拍。</summary>
        public static void Tick(PoolTable table)
        {
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (!balls[i].Down)
                {
                    Damp(ref balls[i]);
                }
            }

            var step = TickDt / Substeps;
            for (var s = 0; s < Substeps; s++)
            {
                for (var i = 0; i < PoolTable.Count; i++)
                {
                    if (balls[i].Down)
                    {
                        continue;
                    }

                    balls[i].X += balls[i].Vx * step;
                    balls[i].Y += balls[i].Vy * step;
                }

                Collide(table);
                Rails(table);
            }
        }

        private static void Damp(ref PoolBall ball)
        {
            var speed = Len(ball.Vx, ball.Vy);
            if (speed < Rest)
            {
                ball.Vx = 0f;
                ball.Vy = 0f;
                ball.Side = 0f;
                ball.Follow = 0f;
                return;
            }

            var drop = Friction * TickDt;
            var scale = drop >= speed ? 0f : (speed - drop) / speed;
            ball.Vx *= scale;
            ball.Vy *= scale;
            var now = speed * scale;
            if (now > 1f && Math.Abs(ball.Side) > 0.001f)
            {
                var px = -ball.Vy / now;
                var py = ball.Vx / now;
                ball.Vx += (float)(px * ball.Side * Swerve * TickDt);
                ball.Vy += (float)(py * ball.Side * Swerve * TickDt);
            }

            ball.Side *= SpinKeep;
            ball.Follow *= SpinKeep;
            if (scale <= 0f)
            {
                ball.Side = 0f;
                ball.Follow = 0f;
            }
        }

        private static void Collide(PoolTable table)
        {
            var balls = table.Balls;
            var min = PoolTable.Radius * 2f;
            var min2 = min * min;
            for (var pass = 0; pass < 3; pass++)
            {
                for (var i = 0; i < PoolTable.Count; i++)
                {
                    if (balls[i].Down)
                    {
                        continue;
                    }

                    for (var j = i + 1; j < PoolTable.Count; j++)
                    {
                        if (balls[j].Down)
                        {
                            continue;
                        }

                        var dx = balls[j].X - balls[i].X;
                        var dy = balls[j].Y - balls[i].Y;
                        var d2 = dx * dx + dy * dy;
                        if (d2 >= min2)
                        {
                            continue;
                        }

                        if (d2 < 1e-6f)
                        {
                            balls[j].X += min;
                            continue;
                        }

                        var dist = (float)Math.Sqrt(d2);
                        var nx = dx / dist;
                        var ny = dy / dist;
                        var overlap = (min - dist) * 0.5f;
                        balls[i].X -= nx * overlap;
                        balls[i].Y -= ny * overlap;
                        balls[j].X += nx * overlap;
                        balls[j].Y += ny * overlap;
                        var dvn = (balls[i].Vx - balls[j].Vx) * nx + (balls[i].Vy - balls[j].Vy) * ny;
                        if (dvn <= 0f)
                        {
                            continue;
                        }

                        var change = (1f + BallBounce) * dvn * 0.5f;
                        balls[i].Vx -= change * nx;
                        balls[i].Vy -= change * ny;
                        balls[j].Vx += change * nx;
                        balls[j].Vy += change * ny;
                        var tx = -ny;
                        var ty = nx;
                        var dvt = (balls[i].Vx - balls[j].Vx) * tx + (balls[i].Vy - balls[j].Vy) * ty;
                        var jt = dvt * 0.05f + (balls[i].Side - balls[j].Side) * 10f;
                        balls[i].Vx -= jt * tx;
                        balls[i].Vy -= jt * ty;
                        balls[j].Vx += jt * tx;
                        balls[j].Vy += jt * ty;
                        var push = (balls[i].Follow - balls[j].Follow) * 8f;
                        balls[i].Vx -= push * nx;
                        balls[i].Vy -= push * ny;
                        balls[j].Vx += push * nx;
                        balls[j].Vy += push * ny;
                        balls[i].Side *= 0.55f;
                        balls[j].Side *= 0.55f;
                        balls[i].Follow *= 0.55f;
                        balls[j].Follow *= 0.55f;
                        if (table.FirstHit < 0 && i == 0)
                        {
                            table.FirstHit = j;
                        }
                        else if (table.FirstHit < 0 && j == 0)
                        {
                            table.FirstHit = i;
                        }
                    }
                }
            }
        }

        private static void Rails(PoolTable table)
        {
            var balls = table.Balls;
            var r = PoolTable.Radius;
            var right = PoolTable.Width - r;
            var top = PoolTable.Height - r;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (balls[i].Down)
                {
                    continue;
                }

                if (TryPocket(ref balls[i]))
                {
                    continue;
                }

                var before = Len(balls[i].Vx, balls[i].Vy);
                var hit = false;
                if (balls[i].X < r)
                {
                    balls[i].X = r;
                    if (balls[i].Vx < 0f)
                    {
                        balls[i].Vx = -balls[i].Vx * Bounce;
                        balls[i].Vy += balls[i].Side * RailKick;
                        hit = true;
                    }
                }
                else if (balls[i].X > right)
                {
                    balls[i].X = right;
                    if (balls[i].Vx > 0f)
                    {
                        balls[i].Vx = -balls[i].Vx * Bounce;
                        balls[i].Vy -= balls[i].Side * RailKick;
                        hit = true;
                    }
                }

                if (balls[i].Down)
                {
                    continue;
                }

                if (balls[i].Y < r)
                {
                    balls[i].Y = r;
                    if (balls[i].Vy < 0f)
                    {
                        balls[i].Vy = -balls[i].Vy * Bounce;
                        balls[i].Vx += balls[i].Side * RailKick;
                        hit = true;
                    }
                }
                else if (balls[i].Y > top)
                {
                    balls[i].Y = top;
                    if (balls[i].Vy > 0f)
                    {
                        balls[i].Vy = -balls[i].Vy * Bounce;
                        balls[i].Vx -= balls[i].Side * RailKick;
                        hit = true;
                    }
                }

                if (!hit)
                {
                    continue;
                }

                var kick = 1f + balls[i].Follow * 0.05f;
                balls[i].Vx *= kick;
                balls[i].Vy *= kick;
                var after = Len(balls[i].Vx, balls[i].Vy);
                var cap = before * Bounce + 6f;
                if (after > cap && after > 1f)
                {
                    var cut = cap / after;
                    balls[i].Vx *= cut;
                    balls[i].Vy *= cut;
                }

                balls[i].Side *= 0.4f;
                balls[i].Follow *= 0.4f;
                if (table.FirstHit >= 0)
                {
                    table.RailAfterHit = true;
                }

                TryPocket(ref balls[i]);
            }
        }

        private static bool TryPocket(ref PoolBall ball)
        {
            for (var p = 0; p < PoolTable.PocketCount; p++)
            {
                PoolTable.Pocket(p, out var x, out var y, out var capture);
                var dx = ball.X - x;
                var dy = ball.Y - y;
                if (dx * dx + dy * dy > capture * capture)
                {
                    continue;
                }

                ball.Down = true;
                ball.Vx = 0f;
                ball.Vy = 0f;
                ball.Side = 0f;
                ball.Follow = 0f;
                return true;
            }

            return false;
        }

        private static float Len(float x, float y)
        {
            return (float)Math.Sqrt(x * x + y * y);
        }
    }
}
