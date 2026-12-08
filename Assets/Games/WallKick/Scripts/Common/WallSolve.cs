//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 确认一关跳得过去。只在验证时搜索，不进对局的每拍
//---

using System.Collections.Generic;

namespace WallKick.Common
{

    /// <summary>
    /// 从出生点试跳，看能不能碰到终点。落地的位置只展开一次。
    /// </summary>
    public static class WallSolve
    {

        /// <summary>第一关过不了就返回它的下标。全过返回 -1。</summary>
        public static int FirstBroken()
        {
            for (var i = 0; i < WallLevels.Count; i++)
            {
                if (!CanClear(WallLevels.Get(i)))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>这一关有没有一条跳上去的路。</summary>
        public static bool CanClear(WallLevel level)
        {
            var start = default(WallBody);
            WallSim.Spawn(level, ref start);
            var queue = new Queue<WallBody>();
            var seen = new HashSet<int>();
            queue.Enqueue(start);
            seen.Add(Key(start.X, start.Y));
            var guard = 0;
            while (queue.Count > 0 && guard < 4000)
            {
                guard++;
                if (Expand(level, queue.Dequeue(), queue, seen))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Expand(WallLevel level, WallBody ground, Queue<WallBody> queue, HashSet<int> seen)
        {
            if (Walk(level, ground, -1, out var minX))
            {
                return true;
            }

            if (Walk(level, ground, 1, out var maxX))
            {
                return true;
            }

            if (minX > maxX)
            {
                var swap = minX;
                minX = maxX;
                maxX = swap;
            }

            for (var x = minX; x <= maxX + 0.1f; x += 12f)
            {
                for (var dir = -1; dir <= 1; dir++)
                {
                    var body = ground;
                    body.X = x;
                    body.Vx = 0f;
                    body.Vy = 0f;
                    body.Hold = 0;
                    body.Lock = 0;
                    if (Air(level, body, dir, true, 5, queue, seen))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>沿地面走到头。走到终点返回 true。</summary>
        private static bool Walk(WallLevel level, WallBody ground, int dir, out float x)
        {
            x = ground.X;
            var body = ground;
            for (var i = 0; i < 90; i++)
            {
                WallSim.Tick(level, ref body, dir, false, false);
                if (body.Won)
                {
                    return true;
                }

                if (body.Dead || !body.Grounded)
                {
                    return false;
                }

                x = body.X;
            }

            return false;
        }

        /// <summary>
        /// 从当前身体往前飞。takeoff 为 true 时这一拍起跳。
        /// 贴墙时分出一次蹬墙，这条路自己继续下滑。
        /// </summary>
        private static bool Air(WallLevel level, WallBody body, int dir, bool takeoff, int kicks,
            Queue<WallBody> queue, HashSet<int> seen)
        {
            for (var tick = 0; tick < 160; tick++)
            {
                WallSim.Tick(level, ref body, dir, takeoff, takeoff || body.Hold > 0);
                takeoff = false;
                if (body.Won)
                {
                    return true;
                }

                if (body.Dead)
                {
                    return false;
                }

                if (kicks > 0 && !body.Grounded && body.Wall != 0 && tick > 0)
                {
                    var kicked = body;
                    WallSim.Tick(level, ref kicked, body.Wall, true, true);
                    if (kicked.Won)
                    {
                        return true;
                    }

                    if (!kicked.Dead && Air(level, kicked, -body.Wall, false, kicks - 1, queue, seen))
                    {
                        return true;
                    }

                    kicks = 0;
                }

                if (body.Grounded && tick > 4)
                {
                    var key = Key(body.X, body.Y);
                    if (seen.Add(key))
                    {
                        queue.Enqueue(body);
                    }

                    return false;
                }
            }

            return false;
        }

        private static int Key(float x, float y)
        {
            return ((int)(x / 8f) << 16) ^ (int)(y / 8f);
        }
    }
}
