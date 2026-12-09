//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 开球三角阵，以及验证用的一条直线摆法
//---

namespace Pool.Common
{

    /// <summary>把球摆上桌子，并写成你开球。</summary>
    public static class PoolRack
    {

        private static readonly int[] Triangle =
        {
            1,
            9, 2,
            3, 8, 10,
            11, 4, 5, 12,
            6, 13, 7, 14, 15
        };

        /// <summary>标准三角。黑 8 在中间，底角一颗实心一颗花色。</summary>
        public static void Standard(PoolTable table)
        {
            Clear(table);
            var sep = PoolTable.Radius * 2.04f;
            var dx = sep * 0.8660254f;
            var footX = PoolTable.Width * 0.70f;
            var footY = PoolTable.Height * 0.5f;
            var index = 0;
            for (var row = 0; row < 5; row++)
            {
                var count = row + 1;
                var x = footX + row * dx;
                var y0 = footY - (count - 1) * sep * 0.5f;
                for (var col = 0; col < count; col++)
                {
                    Place(table, Triangle[index], x, y0 + col * sep);
                    index++;
                }
            }

            Place(table, 0, PoolTable.Width * 0.22f, footY);
            Open(table);
        }

        /// <summary>实心球各自对着一个袋。验证用这一摆，确认同一套规则能打完。</summary>
        public static void Lined(PoolTable table)
        {
            Clear(table);
            Place(table, 0, 220f, 225f);
            Place(table, 1, 130f, 70f);
            Place(table, 2, 770f, 70f);
            Place(table, 3, 130f, 380f);
            Place(table, 4, 770f, 380f);
            Place(table, 5, 450f, 78f);
            Place(table, 6, 450f, 372f);
            Place(table, 7, 300f, 360f);
            Place(table, 8, 450f, 225f);
            Place(table, 9, 620f, 170f);
            Place(table, 10, 670f, 170f);
            Place(table, 11, 720f, 210f);
            Place(table, 12, 620f, 250f);
            Place(table, 13, 670f, 250f);
            Place(table, 14, 720f, 290f);
            Place(table, 15, 640f, 210f);
            Open(table);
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
        }

        private static void Place(PoolTable table, int id, float x, float y)
        {
            table.Balls[id].X = x;
            table.Balls[id].Y = y;
            table.Balls[id].Vx = 0f;
            table.Balls[id].Vy = 0f;
            table.Balls[id].Side = 0f;
            table.Balls[id].Follow = 0f;
            table.Balls[id].Down = false;
        }

        private static void Open(PoolTable table)
        {
            table.Turn = PoolRules.You;
            table.Group = PoolRules.Open;
            table.Phase = PoolRules.Aim;
            table.Winner = -1;
            table.Break = true;
            table.FirstHit = -1;
            table.RailAfterHit = false;
            table.UpMask = 0;
            table.Revision++;
            table.Note = PoolRules.AimText(table);
        }
    }
}
