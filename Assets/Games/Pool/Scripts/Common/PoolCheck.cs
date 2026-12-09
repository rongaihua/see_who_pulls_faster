//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 用和局内同一拍核对摩擦、碰库、旋转、胜负，以及一局能分出胜负
//---

using System;

namespace Pool.Common
{

    /// <summary>验证。不过时返回原因，过了返回空。</summary>
    public static class PoolCheck
    {

        /// <summary>物理、规则、摆好的一局。</summary>
        public static string Run()
        {
            var table = new PoolTable();
            var scratch = new PoolTable();
            var fail = Physics(table);
            if (fail != null)
            {
                return fail;
            }

            fail = Rules(table);
            if (fail != null)
            {
                return fail;
            }

            fail = OnePocket(table);
            if (fail != null)
            {
                return fail;
            }

            fail = Finish(table, scratch);
            if (fail != null)
            {
                return fail;
            }

            fail = RackFits(table);
            if (fail != null)
            {
                return fail;
            }

            return HardBreak(table);
        }

        private static string Physics(PoolTable table)
        {
            Clear(table);
            table.Balls[0].X = 200f;
            table.Balls[0].Y = 225f;
            table.Balls[0].Vx = 240f;
            table.Balls[0].Down = false;
            for (var i = 0; i < 400 && PoolSim.Moving(table); i++)
            {
                PoolSim.Tick(table);
            }

            if (PoolSim.Moving(table))
            {
                return "摩擦没有把球停住";
            }

            Clear(table);
            table.Balls[0].X = 40f;
            table.Balls[0].Y = 225f;
            table.Balls[0].Vx = -220f;
            table.Balls[0].Down = false;
            for (var i = 0; i < 40; i++)
            {
                PoolSim.Tick(table);
            }

            if (table.Balls[0].Vx <= 0f || table.Balls[0].Down)
            {
                return "碰库没有弹回来";
            }

            Clear(table);
            table.Balls[0].X = 80f;
            table.Balls[0].Y = 180f;
            table.Balls[0].Vx = -200f;
            table.Balls[0].Vy = 40f;
            table.Balls[0].Down = false;
            var plain = table.Balls[0];
            RunUntilBounce(table);
            var plainVy = table.Balls[0].Vy;
            Clear(table);
            table.Balls[0] = plain;
            table.Balls[0].Side = 1f;
            RunUntilBounce(table);
            if (Math.Abs(table.Balls[0].Vy - plainVy) < 8f)
            {
                return "侧旋碰库没有改变出射";
            }

            Clear(table);
            table.Balls[0].X = 100f;
            table.Balls[0].Y = 225f;
            table.Balls[0].Vx = 420f;
            table.Balls[0].Down = false;
            table.Balls[1].X = 140f;
            table.Balls[1].Y = 225f;
            table.Balls[1].Down = false;
            for (var i = 0; i < 30; i++)
            {
                PoolSim.Tick(table);
            }

            if (table.Balls[1].Vx < 200f || table.Balls[0].Vx > 120f)
            {
                return "对撞没有把速度交给目标球";
            }

            if (float.IsNaN(table.Balls[0].X) || float.IsNaN(table.Balls[1].X))
            {
                return "球的位置坏了";
            }

            return null;
        }

        private static string Rules(PoolTable table)
        {
            Clear(table);
            Up(table, 0);
            Up(table, 1);
            table.Balls[1].Down = true;
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 1;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 1);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Aim || table.Turn != PoolRules.You)
            {
                return "进了自己的球却没有继续";
            }

            Clear(table);
            Up(table, 0);
            Up(table, 1);
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 1;
            table.RailAfterHit = true;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 1);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Aim || table.Turn != PoolRules.Cpu)
            {
                return "没进球却没有换手";
            }

            Clear(table);
            table.Balls[0].Down = true;
            Up(table, 1);
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 1;
            table.RailAfterHit = true;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 1);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Place || table.Turn != PoolRules.Cpu)
            {
                return "白球落袋没有判自由球";
            }

            Clear(table);
            Up(table, 0);
            Up(table, 1);
            Up(table, 8);
            table.Balls[8].Down = true;
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 1;
            table.RailAfterHit = true;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 1) | (1 << 8);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Over || table.Winner != PoolRules.Cpu)
            {
                return "黑8提前落袋没有判负";
            }

            Clear(table);
            Up(table, 0);
            for (var i = 1; i <= 7; i++)
            {
                table.Balls[i].Down = true;
            }

            Up(table, 8);
            table.Balls[8].Down = true;
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 8;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 8);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Over || table.Winner != PoolRules.You)
            {
                return "清完再进黑8没有判胜";
            }

            Clear(table);
            table.Balls[0].Down = true;
            for (var i = 1; i <= 7; i++)
            {
                table.Balls[i].Down = true;
            }

            table.Balls[8].Down = true;
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Roll;
            table.FirstHit = 8;
            table.Break = false;
            table.UpMask = (1 << 0) | (1 << 8);
            PoolRules.Resolve(table);
            if (table.Phase != PoolRules.Over || table.Winner != PoolRules.Cpu)
            {
                return "打黑8时白球落袋没有判负";
            }

            return null;
        }

        private static string OnePocket(PoolTable table)
        {
            Clear(table);
            table.Balls[0].X = 450f;
            table.Balls[0].Y = 220f;
            table.Balls[0].Down = false;
            table.Balls[1].X = 450f;
            table.Balls[1].Y = 90f;
            table.Balls[1].Down = false;
            for (var i = 2; i <= 7; i++)
            {
                table.Balls[i].Down = true;
            }

            for (var i = 9; i < PoolTable.Count; i++)
            {
                table.Balls[i].Down = true;
            }

            table.Balls[8].X = 700f;
            table.Balls[8].Y = 225f;
            table.Balls[8].Down = false;
            table.Turn = PoolRules.You;
            table.Group = PoolRules.YouSolids;
            table.Phase = PoolRules.Aim;
            table.Break = false;
            table.Winner = -1;
            PoolShot.Play(table, -(float)Math.PI * 0.5f, 520f, 0f, 0f);
            if (!table.Balls[1].Down)
            {
                return "对着袋打，一号没有进";
            }

            if (table.Phase == PoolRules.Over || table.Turn != PoolRules.You)
            {
                return "进了自己的球，这一杆不该结束或换手";
            }

            return null;
        }

        private static string Finish(PoolTable play, PoolTable scratch)
        {
            PoolRack.Lined(play);
            var shots = 0;
            while (play.Phase != PoolRules.Over && shots < 48)
            {
                shots++;
                if (play.Phase == PoolRules.Place && !PoolRules.PlaceFree(play))
                {
                    return "自由球放不下";
                }

                if (play.Phase != PoolRules.Aim)
                {
                    return "打到第 " + shots + " 杆阶段卡住了";
                }

                var aim = PoolShot.Find(play, scratch);
                var before = DownMask(play);
                PoolShot.Play(play, aim.Angle, aim.Speed, 0f, 0f);
                if (play.Phase == PoolRules.Roll)
                {
                    return "第 " + shots + " 杆没有停下来";
                }

                if (DownMask(play) == before && play.Phase != PoolRules.Over && shots > 40)
                {
                    break;
                }
            }

            if (play.Phase != PoolRules.Over)
            {
                return "四十八杆还没分出胜负，停在「" + play.Note + "」";
            }

            if (play.Winner != PoolRules.You && play.Winner != PoolRules.Cpu)
            {
                return "结束了却没有胜负";
            }

            if (shots < 3)
            {
                return "第 " + shots + " 杆就结束，不像一局八球";
            }

            return null;
        }

        private static string RackFits(PoolTable table)
        {
            PoolRack.Standard(table);
            var balls = table.Balls;
            var min = PoolTable.Radius * 2f;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (balls[i].Down)
                {
                    return "开球有球已经在袋里";
                }

                if (balls[i].X < PoolTable.Radius || balls[i].Y < PoolTable.Radius
                    || balls[i].X > PoolTable.Width - PoolTable.Radius
                    || balls[i].Y > PoolTable.Height - PoolTable.Radius)
                {
                    return "开球有球在台面外";
                }

                for (var p = 0; p < PoolTable.PocketCount; p++)
                {
                    PoolTable.Pocket(p, out var px, out var py, out var capture);
                    var dx = balls[i].X - px;
                    var dy = balls[i].Y - py;
                    if (dx * dx + dy * dy <= capture * capture)
                    {
                        return "开球有球摆进了袋口";
                    }
                }

                for (var j = i + 1; j < PoolTable.Count; j++)
                {
                    var dx = balls[i].X - balls[j].X;
                    var dy = balls[i].Y - balls[j].Y;
                    if (dx * dx + dy * dy < min * min - 0.5f)
                    {
                        return "开球有两颗球叠在一起";
                    }
                }
            }

            return null;
        }

        private static string HardBreak(PoolTable table)
        {
            PoolRack.Standard(table);
            PoolShot.Play(table, 0f, PoolSim.MaxLaunch, 0f, 0f);
            if (table.FirstHit < 0)
            {
                return "全力开球没有碰到球";
            }

            if (table.Phase == PoolRules.Place)
            {
                return "全力开球被判了犯规";
            }

            if (table.Phase == PoolRules.Roll)
            {
                return "全力开球没有停下来";
            }

            return null;
        }

        private static void RunUntilBounce(PoolTable table)
        {
            for (var i = 0; i < 50; i++)
            {
                PoolSim.Tick(table);
                if (table.Balls[0].Vx > 0f || table.Balls[0].Down)
                {
                    return;
                }
            }
        }

        private static int DownMask(PoolTable table)
        {
            var mask = 0;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                if (table.Balls[i].Down)
                {
                    mask |= 1 << i;
                }
            }

            return mask;
        }

        private static void Clear(PoolTable table)
        {
            var balls = table.Balls;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                balls[i].X = 0f;
                balls[i].Y = 0f;
                balls[i].Vx = 0f;
                balls[i].Vy = 0f;
                balls[i].Side = 0f;
                balls[i].Follow = 0f;
                balls[i].Down = true;
            }

            table.FirstHit = -1;
            table.RailAfterHit = false;
            table.Winner = -1;
            table.Note = string.Empty;
        }

        private static void Up(PoolTable table, int id)
        {
            table.Balls[id].Down = false;
            table.Balls[id].X = 200f + id * 30f;
            table.Balls[id].Y = 225f;
            table.Balls[id].Vx = 0f;
            table.Balls[id].Vy = 0f;
        }
    }
}
