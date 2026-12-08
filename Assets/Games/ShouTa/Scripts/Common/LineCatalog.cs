//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 守塔的十种建筑、四种敌人和二十波出怪
//---

namespace ShouTa.Common
{

    /// <summary>一种建筑。下标从 1 开始，0 空着。</summary>
    public readonly struct LineBuild
    {

        /// <summary>名字。</summary>
        public readonly string Name;

        /// <summary>造价。</summary>
        public readonly int Cost;

        /// <summary>射程，像素。</summary>
        public readonly float Range;

        /// <summary>一发伤害。号角和金矿是 0。</summary>
        public readonly float Damage;

        /// <summary>两发之间的秒数。</summary>
        public readonly float Gap;

        /// <summary>溅射半径。0 表示只打一个。</summary>
        public readonly float Splash;

        /// <summary>减速后的速度比例。1 表示不减速。</summary>
        public readonly float Slow;

        /// <summary>减速持续秒数。</summary>
        public readonly float SlowTime;

        /// <summary>中毒每秒伤害。</summary>
        public readonly float Poison;

        /// <summary>中毒持续秒数。</summary>
        public readonly float PoisonTime;

        /// <summary>闪电最多打几个，含第一个。</summary>
        public readonly int Chain;

        /// <summary>号角给范围内建筑的伤害倍率。1 表示不是号角。</summary>
        public readonly float Buff;

        /// <summary>金矿每秒产出。0 表示不产金。</summary>
        public readonly float Mine;

        /// <summary>填一条建筑。</summary>
        public LineBuild(string name, int cost, float range, float damage, float gap, float splash, float slow,
            float slowTime, float poison, float poisonTime, int chain, float buff, float mine)
        {
            Name = name;
            Cost = cost;
            Range = range;
            Damage = damage;
            Gap = gap;
            Splash = splash;
            Slow = slow;
            SlowTime = slowTime;
            Poison = poison;
            PoisonTime = poisonTime;
            Chain = chain;
            Buff = buff;
            Mine = mine;
        }
    }

    /// <summary>一种敌人。下标从 1 开始。</summary>
    public readonly struct LineFoe
    {

        /// <summary>名字。</summary>
        public readonly string Name;

        /// <summary>生命。</summary>
        public readonly float Hp;

        /// <summary>速度，像素每秒。</summary>
        public readonly float Speed;

        /// <summary>击破给的金币。</summary>
        public readonly int Reward;

        /// <summary>漏掉扣的生命。</summary>
        public readonly int Leak;

        /// <summary>填一种敌人。</summary>
        public LineFoe(string name, float hp, float speed, int reward, int leak)
        {
            Name = name;
            Hp = hp;
            Speed = speed;
            Reward = reward;
            Leak = leak;
        }
    }

    /// <summary>一小波：同一种连续出。</summary>
    public readonly struct LineSpawn
    {

        /// <summary>敌人种类。</summary>
        public readonly int Kind;

        /// <summary>只数。</summary>
        public readonly int Count;

        /// <summary>两只之间的秒数。</summary>
        public readonly float Gap;

        /// <summary>填一小波。</summary>
        public LineSpawn(int kind, int count, float gap)
        {
            Kind = kind;
            Count = count;
            Gap = gap;
        }
    }

    /// <summary>建筑、敌人和波次。只读，开局时这一份就够了。</summary>
    public static class LineCatalog
    {

        /// <summary>建筑种类数。</summary>
        public const int BuildCount = 10;

        /// <summary>敌人种类数。</summary>
        public const int FoeCount = 4;

        /// <summary>波数。</summary>
        public const int WaveCount = 20;

        /// <summary>开局金币。</summary>
        public const int StartGold = 240;

        /// <summary>开局生命。</summary>
        public const int StartLives = 20;

        /// <summary>两波之间的秒数。</summary>
        public const float BreakTime = 5f;

        /// <summary>一拍的秒数。局内和验证都走这一拍。</summary>
        public const float TickDt = 0.05f;

        private static readonly LineBuild[] Builds =
        {
            default,
            new LineBuild("箭塔", 40, 100f, 12f, 0.45f, 0f, 1f, 0f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("连弩", 70, 92f, 5f, 0.18f, 0f, 1f, 0f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("重弩", 110, 130f, 42f, 1.25f, 0f, 1f, 0f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("爆炮", 140, 96f, 18f, 1.05f, 52f, 1f, 0f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("冰塔", 90, 96f, 3f, 0.5f, 0f, 0.5f, 2.4f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("毒塔", 100, 88f, 4f, 0.55f, 0f, 1f, 0f, 10f, 3f, 1, 1f, 0f),
            new LineBuild("电塔", 150, 96f, 14f, 0.85f, 0f, 1f, 0f, 0f, 0f, 3, 1f, 0f),
            new LineBuild("狙击", 170, 190f, 70f, 1.5f, 0f, 1f, 0f, 0f, 0f, 1, 1f, 0f),
            new LineBuild("号角", 80, 110f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0, 1.5f, 0f),
            new LineBuild("金矿", 60, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0, 1f, 2f),
        };

        private static readonly LineFoe[] Foes =
        {
            default,
            new LineFoe("小兵", 36f, 64f, 5, 1),
            new LineFoe("快兵", 22f, 108f, 5, 1),
            new LineFoe("厚甲", 150f, 44f, 8, 2),
            new LineFoe("巨兽", 560f, 34f, 20, 4),
        };

        private static readonly LineSpawn[][] Waves =
        {
            new[] { new LineSpawn(1, 6, 0.7f) },
            new[] { new LineSpawn(1, 8, 0.55f) },
            new[] { new LineSpawn(2, 8, 0.4f) },
            new[] { new LineSpawn(1, 6, 0.5f), new LineSpawn(3, 1, 0.8f) },
            new[] { new LineSpawn(2, 10, 0.35f) },
            new[] { new LineSpawn(1, 8, 0.45f), new LineSpawn(3, 2, 0.7f) },
            new[] { new LineSpawn(3, 4, 0.6f) },
            new[] { new LineSpawn(2, 12, 0.3f) },
            new[] { new LineSpawn(1, 10, 0.4f), new LineSpawn(2, 6, 0.35f) },
            new[] { new LineSpawn(3, 5, 0.55f), new LineSpawn(4, 1, 1f) },
            new[] { new LineSpawn(2, 12, 0.28f) },
            new[] { new LineSpawn(3, 6, 0.5f) },
            new[] { new LineSpawn(1, 10, 0.35f), new LineSpawn(2, 8, 0.3f) },
            new[] { new LineSpawn(4, 2, 1.2f) },
            new[] { new LineSpawn(2, 10, 0.28f), new LineSpawn(3, 5, 0.45f) },
            new[] { new LineSpawn(3, 8, 0.4f), new LineSpawn(2, 8, 0.25f) },
            new[] { new LineSpawn(4, 3, 1f) },
            new[] { new LineSpawn(2, 14, 0.22f), new LineSpawn(3, 6, 0.4f) },
            new[] { new LineSpawn(3, 10, 0.35f), new LineSpawn(4, 2, 0.9f) },
            new[] { new LineSpawn(4, 3, 0.8f), new LineSpawn(3, 8, 0.35f), new LineSpawn(2, 10, 0.22f) },
        };

        /// <summary>建筑。种类越界返回空。</summary>
        public static LineBuild Build(int kind)
        {
            if (kind <= 0 || kind >= Builds.Length)
            {
                return default;
            }

            return Builds[kind];
        }

        /// <summary>敌人。种类越界返回空。</summary>
        public static LineFoe Foe(int kind)
        {
            if (kind <= 0 || kind >= Foes.Length)
            {
                return default;
            }

            return Foes[kind];
        }

        /// <summary>这一波有几小波。</summary>
        public static int GroupCount(int wave)
        {
            if (wave < 0 || wave >= Waves.Length)
            {
                return 0;
            }

            return Waves[wave].Length;
        }

        /// <summary>这一波的一小波。</summary>
        public static LineSpawn Group(int wave, int index)
        {
            return Waves[wave][index];
        }
    }
}
