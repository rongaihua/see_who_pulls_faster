//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 蹬墙的身体和一拍物理。不分配，调用方拿着这一份身体
//---

using System;

namespace WallKick.Common
{

    /// <summary>
    /// 玩家这一拍的位置。结构体，搜索分叉时整份拷走，不另建对象。
    /// </summary>
    public struct WallBody
    {

        /// <summary>中心列，像素，向右。</summary>
        public float X;

        /// <summary>中心行，像素，向上。</summary>
        public float Y;

        /// <summary>横向速度。</summary>
        public float Vx;

        /// <summary>纵向速度。</summary>
        public float Vy;

        /// <summary>起跳后还能减轻重力的拍数。</summary>
        public int Hold;

        /// <summary>蹬墙后锁定朝向的拍数。</summary>
        public int Lock;

        /// <summary>锁定朝向。-1 向左，1 向右。</summary>
        public int LockDir;

        /// <summary>脚底下有墙。</summary>
        public bool Grounded;

        /// <summary>贴着的墙。-1 左，1 右，0 没有。</summary>
        public int Wall;

        /// <summary>掉出或碰到刺。</summary>
        public bool Dead;

        /// <summary>碰到终点。</summary>
        public bool Won;
    }

    /// <summary>
    /// 一关里的玩家。身体由调用方持有，这里只往前推一拍。
    /// </summary>
    public static class WallSim
    {

        /// <summary>一拍的秒数。</summary>
        public const float TickDt = 1f / 60f;

        /// <summary>半宽。</summary>
        public const float HalfW = 10f;

        /// <summary>半高。</summary>
        public const float HalfH = 13f;

        private const float Speed = 150f;
        private const float JumpV = 430f;
        private const float Gravity = 1300f;
        private const float LowGravity = 460f;
        private const float MaxFall = 560f;
        private const float WallSlide = 80f;
        private const int JumpTicks = 12;
        private const int LockTicks = 8;

        /// <summary>把身体放到这一关的出生点。</summary>
        public static void Spawn(WallLevel level, ref WallBody body)
        {
            body = default;
            level.StartAt(out body.X, out body.Y);
            var col = (int)(body.X / WallLevel.Tile);
            var row = (int)(body.Y / WallLevel.Tile);
            for (var below = row; below >= 0; below--)
            {
                if (level.At(col, below) != '#')
                {
                    continue;
                }

                body.Y = (below + 1) * WallLevel.Tile + HalfH;
                body.Grounded = true;
                return;
            }

            body.Grounded = true;
        }

        /// <summary>
        /// 推一拍。dir 是 -1、0、1。jumpDown 只在按下的那一拍为 true。
        /// </summary>
        public static void Tick(WallLevel level, ref WallBody body, int dir, bool jumpDown, bool jumpHeld)
        {
            if (body.Dead || body.Won)
            {
                return;
            }

            var wall = TouchWall(level, body.X, body.Y);
            var kicked = false;
            if (jumpDown && body.Grounded)
            {
                body.Vy = JumpV;
                body.Hold = JumpTicks;
                body.Grounded = false;
            }
            else if (jumpDown && !body.Grounded && wall != 0 && dir == wall)
            {
                body.LockDir = -wall;
                body.Lock = LockTicks;
                body.Vy = JumpV;
                body.Hold = JumpTicks;
                kicked = true;
            }

            if (body.Lock > 0)
            {
                body.Vx = body.LockDir * Speed;
                body.Lock--;
            }
            else if (!kicked)
            {
                body.Vx = dir * Speed;
            }

            var gravity = jumpHeld && body.Hold > 0 ? LowGravity : Gravity;
            if (body.Hold > 0)
            {
                body.Hold--;
            }

            body.Vy -= gravity * TickDt;
            if (body.Vy < -MaxFall)
            {
                body.Vy = -MaxFall;
            }

            if (!body.Grounded && wall != 0 && body.Vy < -WallSlide && dir == wall)
            {
                body.Vy = -WallSlide;
            }

            MoveX(level, ref body);
            MoveY(level, ref body);
            body.Wall = TouchWall(level, body.X, body.Y);
            if (body.Y < -WallLevel.Tile)
            {
                body.Dead = true;
                return;
            }

            if (Overlap(level, body.X, body.Y, true))
            {
                body.Won = true;
                return;
            }

            if (Overlap(level, body.X, body.Y, false))
            {
                body.Dead = true;
            }
        }

        private static void MoveX(WallLevel level, ref WallBody body)
        {
            var delta = body.Vx * TickDt;
            var sign = delta >= 0f ? 1f : -1f;
            var remain = Math.Abs(delta);
            while (remain > 0.001f)
            {
                var step = remain > 1f ? 1f : remain;
                var next = body.X + sign * step;
                if (OverlapSolid(level, next, body.Y))
                {
                    body.Vx = 0f;
                    return;
                }

                body.X = next;
                remain -= step;
            }
        }

        private static void MoveY(WallLevel level, ref WallBody body)
        {
            var delta = body.Vy * TickDt;
            var sign = delta >= 0f ? 1f : -1f;
            var remain = Math.Abs(delta);
            body.Grounded = false;
            while (remain > 0.001f)
            {
                var step = remain > 1f ? 1f : remain;
                var next = body.Y + sign * step;
                if (OverlapSolid(level, body.X, next))
                {
                    if (delta < 0f)
                    {
                        body.Grounded = true;
                    }

                    body.Vy = 0f;
                    return;
                }

                body.Y = next;
                remain -= step;
            }
        }

        private static int TouchWall(WallLevel level, float x, float y)
        {
            var left = OverlapSolid(level, x - 1.2f, y);
            var right = OverlapSolid(level, x + 1.2f, y);
            if (left && !right)
            {
                return -1;
            }

            if (right && !left)
            {
                return 1;
            }

            return 0;
        }

        private static bool OverlapSolid(WallLevel level, float cx, float cy)
        {
            return Sample(level, cx, cy, '#');
        }

        private static bool Overlap(WallLevel level, float cx, float cy, bool goal)
        {
            return Sample(level, cx, cy, goal ? 'G' : '^');
        }

        private static bool Sample(WallLevel level, float cx, float cy, char want)
        {
            var x0 = cx - HalfW + 0.2f;
            var x1 = cx + HalfW - 0.2f;
            var y0 = cy - HalfH + 0.2f;
            var y1 = cy + HalfH - 0.2f;
            if (Hit(level, x0, y0, want) || Hit(level, x1, y0, want) || Hit(level, x0, y1, want) ||
                Hit(level, x1, y1, want) || Hit(level, cx, cy, want))
            {
                return true;
            }

            return false;
        }

        private static bool Hit(WallLevel level, float x, float y, char want)
        {
            if (x < 0f || y < 0f)
            {
                return false;
            }

            var col = (int)(x / WallLevel.Tile);
            var row = (int)(y / WallLevel.Tile);
            return level.At(col, row) == want;
        }
    }
}
