//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔的一局。建筑和敌人都在这里，推进一步不分配
//---

namespace ShouTa.Common
{

    /// <summary>场上的一座建筑。</summary>
    public struct LineTower
    {

        /// <summary>种类，1 到 10。</summary>
        public int Kind;

        /// <summary>所在格，行 * 宽 + 列。</summary>
        public int Cell;

        /// <summary>中心列。</summary>
        public float X;

        /// <summary>中心行。</summary>
        public float Y;

        /// <summary>离下一发还要等的秒数。</summary>
        public float Cool;

        /// <summary>金矿还没结成整数的那一点。</summary>
        public float Mine;
    }

    /// <summary>场上的一只敌人。</summary>
    public struct LineCreep
    {

        /// <summary>种类。</summary>
        public int Kind;

        /// <summary>沿路走了多远。</summary>
        public float Dist;

        /// <summary>剩余生命。</summary>
        public float Hp;

        /// <summary>当前位置。</summary>
        public float X;

        /// <summary>当前位置。</summary>
        public float Y;

        /// <summary>减速还剩几秒。</summary>
        public float Slow;

        /// <summary>中毒还剩几秒。</summary>
        public float Poison;

        /// <summary>中毒每秒伤害。</summary>
        public float PoisonDps;
    }

    /// <summary>
    /// 一局守塔。调用方持有这一份。路留在 LineMaps 那一张上，这里只记下标。
    /// </summary>
    public sealed class LineGame
    {

        /// <summary>还在两波之间。</summary>
        public const int PhaseBreak = 0;

        /// <summary>这一波正在出怪。</summary>
        public const int PhaseSpawn = 1;

        /// <summary>二十波都守住了。</summary>
        public const int PhaseWon = 2;

        /// <summary>生命没了。</summary>
        public const int PhaseLost = 3;

        /// <summary>同时在场的建筑上限。</summary>
        public const int MaxTowers = 40;

        /// <summary>同时在场的敌人上限。</summary>
        public const int MaxCreeps = 64;

        private readonly LineMap mMap;
        private readonly LineTower[] mTowers = new LineTower[MaxTowers];
        private readonly LineCreep[] mCreeps = new LineCreep[MaxCreeps];
        private readonly int[] mOcc;
        private readonly int[] mHit = new int[4];
        private int mTowerCount;
        private int mCreepCount;
        private int mWave;
        private int mGroup;
        private int mLeft;
        private float mSpawn;
        private float mBreak = LineCatalog.BreakTime;
        private int mPhase = PhaseBreak;
        private int mReached;

        /// <summary>这一局打的是哪一张。下标从 0 开始。</summary>
        public int MapIndex { get; }

        /// <summary>这一局的图。路在图上，不在这一局里再存一份。</summary>
        public LineMap Map => mMap;

        /// <summary>开一局。图按下标从 LineMaps 拿。</summary>
        public LineGame(int mapIndex)
        {
            if (mapIndex < 0 || mapIndex >= LineMaps.Count)
            {
                mapIndex = 0;
            }

            MapIndex = mapIndex;
            mMap = LineMaps.Get(MapIndex);
            mOcc = new int[mMap.CellCount];
        }

        /// <summary>金币。</summary>
        public int Gold = LineCatalog.StartGold;

        /// <summary>还剩的生命。</summary>
        public int Lives = LineCatalog.StartLives;

        /// <summary>当前这一波，从 0 开始。赢了之后停在最后一波。</summary>
        public int Wave => mWave;

        /// <summary>0 休息，1 出怪，2 赢，3 输。</summary>
        public int Phase => mPhase;

        /// <summary>已经开始过的最远一波，从 1 数。还没出怪是 0。</summary>
        public int Reached => mReached;

        /// <summary>场上建筑数。</summary>
        public int TowerCount => mTowerCount;

        /// <summary>场上敌人数。</summary>
        public int CreepCount => mCreepCount;

        /// <summary>第 i 座建筑。</summary>
        public LineTower Tower(int index)
        {
            return mTowers[index];
        }

        /// <summary>第 i 只敌人。</summary>
        public LineCreep Creep(int index)
        {
            return mCreeps[index];
        }

        /// <summary>这一格上的建筑种类。没有就是 0。</summary>
        public int KindAt(int cell)
        {
            if (cell < 0 || cell >= mOcc.Length)
            {
                return 0;
            }

            var slot = mOcc[cell];
            if (slot <= 0)
            {
                return 0;
            }

            return mTowers[slot - 1].Kind;
        }

        /// <summary>休息时立刻开始这一波。不在休息就不动。</summary>
        public void SkipBreak()
        {
            if (mPhase != PhaseBreak)
            {
                return;
            }

            BeginWave();
        }

        /// <summary>
        /// 往前一拍。不分配。金币、出怪、走路、攻击都在这一拍里。
        /// </summary>
        public void Tick()
        {
            if (mPhase == PhaseWon || mPhase == PhaseLost)
            {
                return;
            }

            var dt = LineCatalog.TickDt;
            Mine(dt);
            if (mPhase == PhaseBreak)
            {
                mBreak -= dt;
                if (mBreak <= 0f)
                {
                    BeginWave();
                }
            }

            if (mPhase == PhaseSpawn)
            {
                Spawn(dt);
            }

            Move(dt);
            Shoot(dt);
            if (mPhase == PhaseLost)
            {
                return;
            }

            if (mPhase == PhaseSpawn && mGroup >= LineCatalog.GroupCount(mWave) && mCreepCount == 0)
            {
                if (mWave + 1 >= LineCatalog.WaveCount)
                {
                    mPhase = PhaseWon;
                    return;
                }

                mWave++;
                mGroup = 0;
                mLeft = 0;
                mBreak = LineCatalog.BreakTime;
                mPhase = PhaseBreak;
            }
        }

        /// <summary>花钱盖一座。盖不成返回 false，金币不动。</summary>
        public bool TryBuild(int col, int row, int kind)
        {
            if (mPhase == PhaseWon || mPhase == PhaseLost)
            {
                return false;
            }

            var build = LineCatalog.Build(kind);
            if (build.Cost <= 0 || Gold < build.Cost || !mMap.CanBuild(col, row))
            {
                return false;
            }

            var cell = row * mMap.Width + col;
            if (cell < 0 || cell >= mOcc.Length || mOcc[cell] != 0 || mTowerCount >= MaxTowers)
            {
                return false;
            }

            Gold -= build.Cost;
            Put(cell, kind);
            return true;
        }

        /// <summary>拆掉这一格，退回一半造价。没有建筑就不动。</summary>
        public bool TrySell(int col, int row)
        {
            if (mPhase == PhaseWon || mPhase == PhaseLost)
            {
                return false;
            }

            var cell = row * mMap.Width + col;
            if (cell < 0 || cell >= mOcc.Length || mOcc[cell] == 0)
            {
                return false;
            }

            var slot = mOcc[cell] - 1;
            var cost = LineCatalog.Build(mTowers[slot].Kind).Cost;
            Gold += cost / 2;
            mOcc[cell] = 0;
            var last = mTowerCount - 1;
            if (slot != last)
            {
                mTowers[slot] = mTowers[last];
                mOcc[mTowers[slot].Cell] = slot + 1;
            }

            mTowerCount--;
            return true;
        }

        /// <summary>按存档把已经盖好的建筑放回去，不再扣一次钱。</summary>
        public void PlaceSaved(int cell, int kind)
        {
            if (kind <= 0 || cell < 0 || cell >= mOcc.Length || mOcc[cell] != 0 || mTowerCount >= MaxTowers)
            {
                return;
            }

            if (LineCatalog.Build(kind).Cost <= 0)
            {
                return;
            }

            var col = cell % mMap.Width;
            var row = cell / mMap.Width;
            if (!mMap.CanBuild(col, row))
            {
                return;
            }

            Put(cell, kind);
        }

        /// <summary>把这一局拨到某一波开始前的休息。读档用，不做出怪。</summary>
        public void RestAt(int wave)
        {
            if (wave < 0)
            {
                wave = 0;
            }

            if (wave >= LineCatalog.WaveCount)
            {
                wave = LineCatalog.WaveCount - 1;
            }

            mWave = wave;
            mGroup = 0;
            mLeft = 0;
            mSpawn = 0f;
            mBreak = LineCatalog.BreakTime;
            mPhase = PhaseBreak;
            mCreepCount = 0;
            if (wave + 1 > mReached)
            {
                mReached = wave;
            }
        }

        private void Put(int cell, int kind)
        {
            var slot = mTowerCount;
            mTowerCount++;
            var tower = new LineTower();
            tower.Kind = kind;
            tower.Cell = cell;
            var col = cell % mMap.Width;
            var row = cell / mMap.Width;
            mMap.Center(col, row, out tower.X, out tower.Y);
            mTowers[slot] = tower;
            mOcc[cell] = slot + 1;
        }

        private void BeginWave()
        {
            mPhase = PhaseSpawn;
            mGroup = 0;
            mLeft = 0;
            mSpawn = 0f;
            var reached = mWave + 1;
            if (reached > mReached)
            {
                mReached = reached;
            }
        }

        private void Mine(float dt)
        {
            for (var i = 0; i < mTowerCount; i++)
            {
                var rate = LineCatalog.Build(mTowers[i].Kind).Mine;
                if (rate <= 0f)
                {
                    continue;
                }

                var tower = mTowers[i];
                tower.Mine += rate * dt;
                while (tower.Mine >= 1f)
                {
                    tower.Mine -= 1f;
                    Gold++;
                }

                mTowers[i] = tower;
            }
        }

        private void Spawn(float dt)
        {
            var groups = LineCatalog.GroupCount(mWave);
            while (mGroup < groups)
            {
                if (mLeft <= 0)
                {
                    mLeft = LineCatalog.Group(mWave, mGroup).Count;
                    mSpawn = 0f;
                }

                if (mSpawn > 0f)
                {
                    mSpawn -= dt;
                    return;
                }

                if (mCreepCount >= MaxCreeps)
                {
                    return;
                }

                var spawn = LineCatalog.Group(mWave, mGroup);
                var foe = LineCatalog.Foe(spawn.Kind);
                var creep = new LineCreep();
                creep.Kind = spawn.Kind;
                creep.Hp = foe.Hp;
                mMap.Along(0f, out creep.X, out creep.Y);
                mCreeps[mCreepCount] = creep;
                mCreepCount++;
                mLeft--;
                mSpawn = spawn.Gap;
                if (mLeft <= 0)
                {
                    mGroup++;
                }

                return;
            }
        }

        private void Move(float dt)
        {
            for (var i = mCreepCount - 1; i >= 0; i--)
            {
                var creep = mCreeps[i];
                if (creep.Poison > 0f)
                {
                    creep.Hp -= creep.PoisonDps * dt;
                    creep.Poison -= dt;
                }

                if (creep.Hp <= 0f)
                {
                    Gold += LineCatalog.Foe(creep.Kind).Reward;
                    RemoveCreep(i);
                    continue;
                }

                var speed = LineCatalog.Foe(creep.Kind).Speed;
                if (creep.Slow > 0f)
                {
                    speed *= 0.5f;
                    creep.Slow -= dt;
                }

                creep.Dist += speed * dt;
                if (creep.Dist >= mMap.PathLength)
                {
                    Lives -= LineCatalog.Foe(creep.Kind).Leak;
                    RemoveCreep(i);
                    if (Lives <= 0)
                    {
                        Lives = 0;
                        mPhase = PhaseLost;
                        return;
                    }

                    continue;
                }

                mMap.Along(creep.Dist, out creep.X, out creep.Y);
                mCreeps[i] = creep;
            }
        }

        private void Shoot(float dt)
        {
            if (mPhase == PhaseLost)
            {
                return;
            }

            for (var i = 0; i < mTowerCount; i++)
            {
                var build = LineCatalog.Build(mTowers[i].Kind);
                if (build.Damage <= 0f || build.Gap <= 0f)
                {
                    continue;
                }

                var tower = mTowers[i];
                tower.Cool -= dt;
                if (tower.Cool > 0f)
                {
                    mTowers[i] = tower;
                    continue;
                }

                var target = Pick(tower.X, tower.Y, build.Range);
                if (target < 0)
                {
                    mTowers[i] = tower;
                    continue;
                }

                tower.Cool += build.Gap;
                mTowers[i] = tower;
                var damage = build.Damage * Buff(tower.X, tower.Y);
                if (build.Splash > 0f)
                {
                    Splash(mCreeps[target].X, mCreeps[target].Y, build.Splash, damage);
                }
                else if (build.Chain > 1)
                {
                    Chain(target, build.Chain, damage, build.Slow, build.SlowTime, build.Poison, build.PoisonTime);
                }
                else
                {
                    Hit(target, damage, build.Slow, build.SlowTime, build.Poison, build.PoisonTime);
                }
            }

            Collect();
        }

        private int Pick(float x, float y, float range)
        {
            var best = -1;
            var bestDist = -1f;
            var limit = range * range;
            for (var i = 0; i < mCreepCount; i++)
            {
                var dx = mCreeps[i].X - x;
                var dy = mCreeps[i].Y - y;
                if (mCreeps[i].Hp <= 0f || dx * dx + dy * dy > limit)
                {
                    continue;
                }

                if (mCreeps[i].Dist <= bestDist)
                {
                    continue;
                }

                bestDist = mCreeps[i].Dist;
                best = i;
            }

            return best;
        }

        private void Splash(float x, float y, float radius, float damage)
        {
            var limit = radius * radius;
            for (var i = 0; i < mCreepCount; i++)
            {
                var dx = mCreeps[i].X - x;
                var dy = mCreeps[i].Y - y;
                if (dx * dx + dy * dy > limit)
                {
                    continue;
                }

                Hit(i, damage, 1f, 0f, 0f, 0f);
            }
        }

        private void Chain(int first, int jumps, float damage, float slow, float slowTime, float poison, float poisonTime)
        {
            if (jumps > mHit.Length)
            {
                jumps = mHit.Length;
            }

            mHit[0] = first;
            Hit(first, damage, slow, slowTime, poison, poisonTime);
            var have = 1;
            var fromX = mCreeps[first].X;
            var fromY = mCreeps[first].Y;
            while (have < jumps)
            {
                var next = -1;
                var best = 80f * 80f;
                for (var i = 0; i < mCreepCount; i++)
                {
                    var used = false;
                    for (var h = 0; h < have; h++)
                    {
                        if (mHit[h] == i)
                        {
                            used = true;
                            break;
                        }
                    }

                    if (used || mCreeps[i].Hp <= 0f)
                    {
                        continue;
                    }

                    var dx = mCreeps[i].X - fromX;
                    var dy = mCreeps[i].Y - fromY;
                    var dist = dx * dx + dy * dy;
                    if (dist >= best)
                    {
                        continue;
                    }

                    best = dist;
                    next = i;
                }

                if (next < 0)
                {
                    return;
                }

                mHit[have] = next;
                have++;
                Hit(next, damage, slow, slowTime, poison, poisonTime);
                fromX = mCreeps[next].X;
                fromY = mCreeps[next].Y;
            }
        }

        private void Hit(int index, float damage, float slow, float slowTime, float poison, float poisonTime)
        {
            var creep = mCreeps[index];
            creep.Hp -= damage;
            if (slow < 1f && slowTime > creep.Slow)
            {
                creep.Slow = slowTime;
            }

            if (poison > 0f && poisonTime > 0f)
            {
                creep.Poison = poisonTime;
                if (poison > creep.PoisonDps)
                {
                    creep.PoisonDps = poison;
                }
            }

            mCreeps[index] = creep;
        }

        private float Buff(float x, float y)
        {
            var scale = 1f;
            for (var i = 0; i < mTowerCount; i++)
            {
                var build = LineCatalog.Build(mTowers[i].Kind);
                if (build.Buff <= 1f)
                {
                    continue;
                }

                var dx = mTowers[i].X - x;
                var dy = mTowers[i].Y - y;
                if (dx * dx + dy * dy > build.Range * build.Range)
                {
                    continue;
                }

                if (build.Buff > scale)
                {
                    scale = build.Buff;
                }
            }

            return scale;
        }

        private void Collect()
        {
            for (var i = mCreepCount - 1; i >= 0; i--)
            {
                if (mCreeps[i].Hp > 0f)
                {
                    continue;
                }

                Gold += LineCatalog.Foe(mCreeps[i].Kind).Reward;
                RemoveCreep(i);
            }
        }

        private void RemoveCreep(int index)
        {
            var last = mCreepCount - 1;
            if (index != last)
            {
                mCreeps[index] = mCreeps[last];
            }

            mCreepCount--;
        }
    }
}
