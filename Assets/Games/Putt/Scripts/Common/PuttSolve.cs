//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 确认每个洞都有一杆能进。只在验证时搜索，不进对局
//---

using System;

namespace Putt.Common
{

    /// <summary>
    /// 从发球点试角度和力度，看球会不会进洞。用的是和局内同一拍。
    /// </summary>
    public static class PuttSolve
    {

        /// <summary>第一个打不进的洞。都能进返回 -1。</summary>
        public static int FirstBroken()
        {
            for (var i = 0; i < PuttHoles.Count; i++)
            {
                if (!CanSink(PuttHoles.Get(i)))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>这一洞有没有一杆能进。</summary>
        public static bool CanSink(PuttHole hole)
        {
            if (TryAim(hole, hole.CupX, hole.CupY))
            {
                return true;
            }

            var inset = PuttSim.Radius;
            if (TryAim(hole, inset * 2f - hole.CupX, hole.CupY))
            {
                return true;
            }

            if (TryAim(hole, hole.Width * 2f - inset * 2f - hole.CupX, hole.CupY))
            {
                return true;
            }

            if (TryAim(hole, hole.CupX, inset * 2f - hole.CupY))
            {
                return true;
            }

            if (TryAim(hole, hole.CupX, hole.Height * 2f - inset * 2f - hole.CupY))
            {
                return true;
            }

            for (var deg = 0; deg < 360; deg += 3)
            {
                var angle = deg * (float)Math.PI / 180f;
                for (var speed = 90f; speed <= PuttSim.MaxLaunch; speed += 28f)
                {
                    if (Shoot(hole, angle, speed))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool TryAim(PuttHole hole, float x, float y)
        {
            var dx = x - hole.TeeX;
            var dy = y - hole.TeeY;
            var distance = (float)Math.Sqrt(dx * dx + dy * dy);
            if (distance < 1f)
            {
                return false;
            }

            var angle = (float)Math.Atan2(dy, dx);
            var speed = (float)Math.Sqrt(distance * 2f * PuttSim.Friction + PuttSim.Rest * PuttSim.Rest);
            for (var scale = 0.92f; scale <= 1.7f; scale += 0.06f)
            {
                var launch = speed * scale;
                if (launch > PuttSim.MaxLaunch)
                {
                    continue;
                }

                if (Shoot(hole, angle, launch))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Shoot(PuttHole hole, float angle, float speed)
        {
            var ball = default(PuttBall);
            PuttSim.Tee(hole, ref ball);
            PuttSim.Launch(ref ball, angle, speed);
            for (var i = 0; i < 700; i++)
            {
                PuttSim.Tick(hole, ref ball);
                if (ball.Sunk)
                {
                    return true;
                }

                if (ball.Stopped)
                {
                    return false;
                }
            }

            return false;
        }
    }
}
