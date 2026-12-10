//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇的兵种、地形和伤害。对局和界面都读这里
//---

namespace ZaoYu.Common
{

    /// <summary>兵种、地形和数值。没有随机，同一套走法结果一样。</summary>
    public static class ZaoYuCatalog
    {

        /// <summary>平地。</summary>
        public const int GroundPlain = 0;

        /// <summary>林。防御加二，骑兵进去更慢。挡住后面的远程。</summary>
        public const int GroundForest = 1;

        /// <summary>丘。防御加一，弓在丘上射程加一。</summary>
        public const int GroundHill = 2;

        /// <summary>墙。过不去，也挡住远程。</summary>
        public const int GroundWall = 3;

        /// <summary>枪。挨着打骑伤害更高。</summary>
        public const int KindSpear = 1;

        /// <summary>弓。隔着打，贴脸很弱。</summary>
        public const int KindArcher = 2;

        /// <summary>骑。走得远，冲两格再打有冲锋。</summary>
        public const int KindCavalry = 3;

        /// <summary>步。</summary>
        public const int KindFoot = 4;

        /// <summary>法。忽略地形防御，自己不会反击。</summary>
        public const int KindMage = 5;

        /// <summary>兵种数，含空。</summary>
        public const int KindCount = 6;

        /// <summary>你。</summary>
        public const int TeamPlayer = 0;

        /// <summary>对方。</summary>
        public const int TeamEnemy = 1;

        /// <summary>消灭对方。</summary>
        public const int GoalWipe = 0;

        /// <summary>旗上站过对方的回合。</summary>
        public const int GoalFlag = 1;

        /// <summary>走到出口。</summary>
        public const int GoalExit = 2;

        /// <summary>守过指定回合。</summary>
        public const int GoalHold = 3;

        /// <summary>还在打。</summary>
        public const int PhasePlay = 0;

        /// <summary>这一张过了。</summary>
        public const int PhaseWon = 1;

        /// <summary>这一张没过。</summary>
        public const int PhaseLost = 2;

        /// <summary>走得成、打得成。</summary>
        public const int ActOk = 0;

        /// <summary>这局已经结束。</summary>
        public const int ActEnded = 1;

        /// <summary>不是这方的回合，或这支已经动过。</summary>
        public const int ActBusy = 2;

        /// <summary>格子走不到，或打不到。</summary>
        public const int ActRange = 3;

        /// <summary>图宽。</summary>
        public const int Width = 8;

        /// <summary>图高。</summary>
        public const int Height = 6;

        /// <summary>格子数。</summary>
        public const int CellCount = Width * Height;

        /// <summary>一局最多几支。</summary>
        public const int MaxUnits = 8;

        private static readonly string[] KindNames = { "", "枪", "弓", "骑", "步", "法" };

        private static readonly int[] Hits = { 0, 13, 8, 9, 10, 7 };

        private static readonly int[] Attacks = { 0, 5, 5, 5, 4, 6 };

        private static readonly int[] Defenses = { 0, 2, 1, 0, 1, 0 };

        private static readonly int[] Moves = { 0, 3, 3, 5, 3, 2 };

        private static readonly int[] Ranges = { 0, 1, 3, 1, 1, 2 };

        /// <summary>兵种一个字。越界当空。</summary>
        public static string KindName(int kind)
        {
            if (kind < 0 || kind >= KindNames.Length)
            {
                return KindNames[0];
            }

            return KindNames[kind];
        }

        /// <summary>满血。</summary>
        public static int MaxHp(int kind)
        {
            if (kind <= 0 || kind >= Hits.Length)
            {
                return 0;
            }

            return Hits[kind];
        }

        /// <summary>攻击。</summary>
        public static int Attack(int kind)
        {
            if (kind <= 0 || kind >= Attacks.Length)
            {
                return 0;
            }

            return Attacks[kind];
        }

        /// <summary>防御。</summary>
        public static int Defense(int kind)
        {
            if (kind <= 0 || kind >= Defenses.Length)
            {
                return 0;
            }

            return Defenses[kind];
        }

        /// <summary>一回合能走的力。</summary>
        public static int Move(int kind)
        {
            if (kind <= 0 || kind >= Moves.Length)
            {
                return 0;
            }

            return Moves[kind];
        }

        /// <summary>基础射程。弓在丘上再加一。</summary>
        public static int Range(int kind, int ground)
        {
            if (kind <= 0 || kind >= Ranges.Length)
            {
                return 0;
            }

            var range = Ranges[kind];
            if (kind == KindArcher && ground == GroundHill)
            {
                range += 1;
            }

            return range;
        }

        /// <summary>走进这一格要花的力。墙是负的，表示进不去。</summary>
        public static int Enter(int kind, int ground)
        {
            if (ground == GroundWall)
            {
                return -1;
            }

            if (ground == GroundForest)
            {
                return kind == KindCavalry ? 3 : 2;
            }

            if (ground == GroundHill)
            {
                return 2;
            }

            return 1;
        }

        /// <summary>
        /// 这一击的伤害。贴脸的弓用近战攻击。骑走了至少两格再贴脸，有冲锋。
        /// 枪贴脸打骑更高。法忽略地形。最低打 1。
        /// </summary>
        public static int Damage(int atkKind, int defKind, int dist, int steps, int defGround)
        {
            var atk = Attack(atkKind);
            if (atkKind == KindArcher && dist <= 1)
            {
                atk = 2;
            }

            var bonus = 0;
            if (atkKind == KindCavalry && dist <= 1 && steps >= 2)
            {
                bonus += 3;
            }

            if (atkKind == KindSpear && defKind == KindCavalry && dist <= 1)
            {
                bonus += 4;
            }

            var terrain = 0;
            if (atkKind != KindMage)
            {
                if (defGround == GroundForest)
                {
                    terrain = 2;
                }
                else if (defGround == GroundHill)
                {
                    terrain = 1;
                }
            }

            var dmg = atk + bonus - Defense(defKind) - terrain;
            if (dmg < 1)
            {
                return 1;
            }

            return dmg;
        }
    }
}
