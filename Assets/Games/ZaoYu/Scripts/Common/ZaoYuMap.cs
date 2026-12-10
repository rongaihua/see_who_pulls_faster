//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇的八张小图。地形和开局兵都在这里，打的时候不改地形
//---

namespace ZaoYu.Common
{

    /// <summary>一张图。地形和开局是模板，对局另抄一份兵。</summary>
    public sealed class ZaoYuMap
    {

        /// <summary>图名。</summary>
        public readonly string Name;

        /// <summary>过关方式。</summary>
        public readonly int Goal;

        /// <summary>第几回合开始还没过就算输。不含这一回合。</summary>
        public readonly int MaxTurn;

        /// <summary>坚守要熬过的回合。回合数比这个大，下一回合开始算过。</summary>
        public readonly int HoldTurn;

        /// <summary>旗的格子。没有是 -1。</summary>
        public readonly int Flag;

        /// <summary>出口的格子。没有是 -1。</summary>
        public readonly int Exit;

        /// <summary>平推这条路会输。验证用来确认不能只往前冲。</summary>
        public readonly bool RushLoses;

        /// <summary>每一格的地形。下标是 y * 宽 + x，y 从下往上。</summary>
        public readonly byte[] Ground;

        /// <summary>开局兵种。</summary>
        public readonly byte[] Kind;

        /// <summary>开局哪一方。</summary>
        public readonly byte[] Team;

        /// <summary>开局横坐标。</summary>
        public readonly byte[] X;

        /// <summary>开局纵坐标。</summary>
        public readonly byte[] Y;

        /// <summary>开局有几支。</summary>
        public int Count => Kind.Length;

        /// <summary>拼一张图。</summary>
        public ZaoYuMap(string name, int goal, int maxTurn, int holdTurn, int flag, int exit, bool rushLoses,
            byte[] ground, byte[] kind, byte[] team, byte[] x, byte[] y)
        {
            Name = name;
            Goal = goal;
            MaxTurn = maxTurn;
            HoldTurn = holdTurn;
            Flag = flag;
            Exit = exit;
            RushLoses = rushLoses;
            Ground = ground;
            Kind = kind;
            Team = team;
            X = x;
            Y = y;
        }
    }

    /// <summary>八张图。顺序就是解锁顺序。</summary>
    public static class ZaoYuMaps
    {

        /// <summary>图数。</summary>
        public const int Count = 8;

        private static readonly ZaoYuMap[] Maps = Build();

        /// <summary>按下标取。越界是第一张。</summary>
        public static ZaoYuMap Get(int index)
        {
            if (index < 0 || index >= Maps.Length)
            {
                return Maps[0];
            }

            return Maps[index];
        }

        private static ZaoYuMap[] Build()
        {
            return new[]
            {
                Make("平原", ZaoYuCatalog.GoalFlag, 8, 0, 6, 5, -1, -1, true,
                    "......f.",
                    "........",
                    "........",
                    "........",
                    "........",
                    "........",
                    Pack(ZaoYuCatalog.KindCavalry, 0, 7, 3,
                        ZaoYuCatalog.KindFoot, 0, 7, 1,
                        ZaoYuCatalog.KindSpear, 1, 1, 1,
                        ZaoYuCatalog.KindSpear, 1, 2, 0,
                        ZaoYuCatalog.KindArcher, 1, 0, 2)),
                Make("林地", ZaoYuCatalog.GoalWipe, 12, 0, -1, -1, -1, -1, true,
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    Pack(ZaoYuCatalog.KindArcher, 0, 1, 4,
                        ZaoYuCatalog.KindArcher, 0, 1, 1,
                        ZaoYuCatalog.KindSpear, 0, 0, 3,
                        ZaoYuCatalog.KindFoot, 1, 3, 4,
                        ZaoYuCatalog.KindFoot, 1, 3, 1,
                        ZaoYuCatalog.KindCavalry, 1, 3, 3)),
                Make("高地", ZaoYuCatalog.GoalWipe, 12, 0, -1, -1, -1, -1, true,
                    "hh......",
                    "hh......",
                    "hh......",
                    "hh......",
                    "hh......",
                    "hh......",
                    Pack(ZaoYuCatalog.KindArcher, 0, 0, 4,
                        ZaoYuCatalog.KindArcher, 0, 1, 2,
                        ZaoYuCatalog.KindSpear, 0, 0, 1,
                        ZaoYuCatalog.KindFoot, 1, 4, 4,
                        ZaoYuCatalog.KindFoot, 1, 4, 2,
                        ZaoYuCatalog.KindCavalry, 1, 6, 3)),
                Make("渡口", ZaoYuCatalog.GoalWipe, 12, 0, -1, -1, -1, -1, false,
                    "###..###",
                    "###..###",
                    "h.ff....",
                    "..ff....",
                    "###..###",
                    "###..###",
                    Pack(ZaoYuCatalog.KindArcher, 0, 0, 3,
                        ZaoYuCatalog.KindSpear, 0, 2, 3,
                        ZaoYuCatalog.KindFoot, 0, 1, 2,
                        ZaoYuCatalog.KindCavalry, 1, 6, 3,
                        ZaoYuCatalog.KindFoot, 1, 6, 2,
                        ZaoYuCatalog.KindFoot, 1, 7, 3)),
                Make("侧翼", ZaoYuCatalog.GoalWipe, 16, 0, -1, -1, -1, -1, true,
                    "hh.....f",
                    "hh.....f",
                    "hh.....f",
                    "hh.....f",
                    "hh.....f",
                    "hh.....f",
                    Pack(ZaoYuCatalog.KindArcher, 0, 0, 4,
                        ZaoYuCatalog.KindArcher, 0, 1, 2,
                        ZaoYuCatalog.KindSpear, 0, 0, 1,
                        ZaoYuCatalog.KindFoot, 1, 4, 4,
                        ZaoYuCatalog.KindFoot, 1, 4, 2,
                        ZaoYuCatalog.KindCavalry, 1, 6, 3)),
                Make("夺旗", ZaoYuCatalog.GoalFlag, 8, 0, 1, 5, -1, -1, true,
                    ".f......",
                    "........",
                    "........",
                    "........",
                    "........",
                    "........",
                    Pack(ZaoYuCatalog.KindCavalry, 0, 0, 3,
                        ZaoYuCatalog.KindFoot, 0, 0, 1,
                        ZaoYuCatalog.KindSpear, 1, 6, 1,
                        ZaoYuCatalog.KindSpear, 1, 5, 0,
                        ZaoYuCatalog.KindArcher, 1, 7, 2)),
                Make("突围", ZaoYuCatalog.GoalExit, 8, 0, -1, -1, 7, 5, true,
                    "........",
                    "........",
                    "###..###",
                    "###..###",
                    "........",
                    "........",
                    Pack(ZaoYuCatalog.KindCavalry, 0, 0, 5,
                        ZaoYuCatalog.KindFoot, 0, 0, 4,
                        ZaoYuCatalog.KindSpear, 1, 3, 0,
                        ZaoYuCatalog.KindSpear, 1, 5, 1,
                        ZaoYuCatalog.KindArcher, 1, 6, 0)),
                Make("坚守", ZaoYuCatalog.GoalHold, 8, 4, -1, -1, -1, -1, true,
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    "ff......",
                    Pack(ZaoYuCatalog.KindSpear, 0, 3, 3,
                        ZaoYuCatalog.KindArcher, 0, 3, 2,
                        ZaoYuCatalog.KindArcher, 1, 6, 4,
                        ZaoYuCatalog.KindArcher, 1, 6, 1,
                        ZaoYuCatalog.KindFoot, 1, 7, 3))
            };
        }

        private static ZaoYuMap Make(string name, int goal, int maxTurn, int holdTurn, int flagX, int flagY,
            int exitX, int exitY, bool rushLoses, string y5, string y4, string y3, string y2, string y1, string y0,
            int[] spawn)
        {
            var ground = new byte[ZaoYuCatalog.CellCount];
            var rows = new[] { y5, y4, y3, y2, y1, y0 };
            for (var r = 0; r < ZaoYuCatalog.Height; r++)
            {
                var y = ZaoYuCatalog.Height - 1 - r;
                for (var x = 0; x < ZaoYuCatalog.Width; x++)
                {
                    ground[y * ZaoYuCatalog.Width + x] = Char(rows[r][x]);
                }
            }

            var n = spawn.Length / 4;
            var kind = new byte[n];
            var team = new byte[n];
            var xPos = new byte[n];
            var yPos = new byte[n];
            for (var i = 0; i < n; i++)
            {
                kind[i] = (byte)spawn[i * 4];
                team[i] = (byte)spawn[i * 4 + 1];
                xPos[i] = (byte)spawn[i * 4 + 2];
                yPos[i] = (byte)spawn[i * 4 + 3];
            }

            var flag = flagX < 0 ? -1 : flagY * ZaoYuCatalog.Width + flagX;
            var exit = exitX < 0 ? -1 : exitY * ZaoYuCatalog.Width + exitX;
            return new ZaoYuMap(name, goal, maxTurn, holdTurn, flag, exit, rushLoses, ground, kind, team, xPos, yPos);
        }

        private static int[] Pack(params int[] values)
        {
            return values;
        }

        private static byte Char(char mark)
        {
            if (mark == 'f')
            {
                return ZaoYuCatalog.GroundForest;
            }

            if (mark == 'h')
            {
                return ZaoYuCatalog.GroundHill;
            }

            if (mark == '#')
            {
                return ZaoYuCatalog.GroundWall;
            }

            return ZaoYuCatalog.GroundPlain;
        }
    }
}
