//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 推杆的球。摩擦、碰墙、进洞都在一拍里，不分配
//---

using System;

namespace Putt.Common
{

    /// <summary>球这一拍的位置。结构体，调用方拿着这一份。</summary>
    public struct PuttBall
    {

        /// <summary>位置。</summary>
        public float X;

        /// <summary>位置。</summary>
        public float Y;

        /// <summary>速度。</summary>
        public float Vx;

        /// <summary>速度。</summary>
        public float Vy;

        /// <summary>已经进洞。</summary>
        public bool Sunk;

        /// <summary>停稳了，可以再打。</summary>
        public bool Stopped;
    }

    /// <summary>
    /// 把球往前推一拍。洞的数据只读，球由调用方持有。
    /// </summary>
    public static class PuttSim
    {

        /// <summary>一拍的秒数。</summary>
        public const float TickDt = 1f / 60f;

        /// <summary>球的半径。</summary>
        public const float Radius = 9f;

        /// <summary>洞口半径。球心进到这里，并且不够快，就算进了。</summary>
        public const float CupRadius = 22f;

        /// <summary>超过这个速度会从洞口上滚过去。</summary>
        public const float Capture = 200f;

        /// <summary>慢到这个速度就停。</summary>
        public const float Rest = 16f;

        /// <summary>击球初速的上限。验证搜索也不超过它，避免写出人手拉不到的洞。</summary>
        public const float MaxLaunch = 640f;

        /// <summary>每秒掉这么多速度。</summary>
        public const float Friction = 260f;
        private const float Bounce = 0.62f;

        /// <summary>把球放回发球点。</summary>
        public static void Tee(PuttHole hole, ref PuttBall ball)
        {
            ball.X = hole.TeeX;
            ball.Y = hole.TeeY;
            ball.Vx = 0f;
            ball.Vy = 0f;
            ball.Sunk = false;
            ball.Stopped = true;
        }

        /// <summary>停稳时按这个角度和初速击出。角度是弧度，0 向右。</summary>
        public static void Launch(ref PuttBall ball, float angle, float speed)
        {
            if (ball.Sunk || !ball.Stopped)
            {
                return;
            }

            if (speed < 1f)
            {
                return;
            }

            ball.Vx = (float)Math.Cos(angle) * speed;
            ball.Vy = (float)Math.Sin(angle) * speed;
            ball.Stopped = false;
        }

        /// <summary>推一拍。</summary>
        public static void Tick(PuttHole hole, ref PuttBall ball)
        {
            if (ball.Sunk || ball.Stopped)
            {
                return;
            }

            var speed = Len(ball.Vx, ball.Vy);
            var drop = Friction * TickDt;
            if (drop >= speed)
            {
                ball.Vx = 0f;
                ball.Vy = 0f;
                ball.Stopped = true;
                TryCup(hole, ref ball, 0f);
                return;
            }

            var scale = (speed - drop) / speed;
            ball.Vx *= scale;
            ball.Vy *= scale;
            speed -= drop;
            var left = speed * TickDt;
            var guard = 0;
            while (left > 0.05f && guard < 6 && !ball.Sunk)
            {
                guard++;
                var step = left > 4f ? 4f : left;
                var now = Len(ball.Vx, ball.Vy);
                if (now < 1f)
                {
                    break;
                }

                var portion = step / now;
                Move(hole, ref ball, ball.X + ball.Vx * portion, ball.Y + ball.Vy * portion);
                left -= step;
                if (TryCup(hole, ref ball, Len(ball.Vx, ball.Vy)))
                {
                    return;
                }
            }

            if (Len(ball.Vx, ball.Vy) < Rest)
            {
                ball.Vx = 0f;
                ball.Vy = 0f;
                ball.Stopped = true;
                TryCup(hole, ref ball, 0f);
            }
        }

        private static void Move(PuttHole hole, ref PuttBall ball, float nx, float ny)
        {
            var limitX = hole.Width - Radius;
            var limitY = hole.Height - Radius;
            if (nx < Radius)
            {
                nx = Radius;
                if (ball.Vx < 0f)
                {
                    ball.Vx = -ball.Vx * Bounce;
                }
            }
            else if (nx > limitX)
            {
                nx = limitX;
                if (ball.Vx > 0f)
                {
                    ball.Vx = -ball.Vx * Bounce;
                }
            }

            if (ny < Radius)
            {
                ny = Radius;
                if (ball.Vy < 0f)
                {
                    ball.Vy = -ball.Vy * Bounce;
                }
            }
            else if (ny > limitY)
            {
                ny = limitY;
                if (ball.Vy > 0f)
                {
                    ball.Vy = -ball.Vy * Bounce;
                }
            }

            var walls = hole.Walls;
            for (var i = 0; i < walls; i++)
            {
                hole.Wall(i, out var wx, out var wy, out var ww, out var wh);
                Push(ref ball, ref nx, ref ny, wx, wy, ww, wh);
            }

            ball.X = nx;
            ball.Y = ny;
        }

        private static void Push(ref PuttBall ball, ref float nx, ref float ny, float wx, float wy, float ww, float wh)
        {
            var closestX = nx < wx ? wx : nx > wx + ww ? wx + ww : nx;
            var closestY = ny < wy ? wy : ny > wy + wh ? wy + wh : ny;
            var dx = nx - closestX;
            var dy = ny - closestY;
            var dist2 = dx * dx + dy * dy;
            if (dist2 >= Radius * Radius)
            {
                return;
            }

            float normalX;
            float normalY;
            if (dist2 > 0.01f)
            {
                var dist = (float)Math.Sqrt(dist2);
                normalX = dx / dist;
                normalY = dy / dist;
                var push = Radius - dist + 0.25f;
                nx += normalX * push;
                ny += normalY * push;
            }
            else
            {
                var left = nx - wx;
                var right = wx + ww - nx;
                var down = ny - wy;
                var up = wy + wh - ny;
                var best = left;
                normalX = -1f;
                normalY = 0f;
                if (right < best)
                {
                    best = right;
                    normalX = 1f;
                    normalY = 0f;
                }

                if (down < best)
                {
                    best = down;
                    normalX = 0f;
                    normalY = -1f;
                }

                if (up < best)
                {
                    normalX = 0f;
                    normalY = 1f;
                    best = up;
                }

                nx += normalX * (best + Radius);
                ny += normalY * (best + Radius);
            }

            var into = ball.Vx * normalX + ball.Vy * normalY;
            if (into < 0f)
            {
                var bounce = (1f + Bounce) * into;
                ball.Vx -= bounce * normalX;
                ball.Vy -= bounce * normalY;
            }
        }

        private static bool TryCup(PuttHole hole, ref PuttBall ball, float speed)
        {
            var dx = ball.X - hole.CupX;
            var dy = ball.Y - hole.CupY;
            if (dx * dx + dy * dy > CupRadius * CupRadius)
            {
                return false;
            }

            if (speed > Capture)
            {
                return false;
            }

            ball.Sunk = true;
            ball.Stopped = true;
            ball.Vx = 0f;
            ball.Vy = 0f;
            ball.X = hole.CupX;
            ball.Y = hole.CupY;
            return true;
        }

        private static float Len(float x, float y)
        {
            return (float)Math.Sqrt(x * x + y * y);
        }
    }
}
