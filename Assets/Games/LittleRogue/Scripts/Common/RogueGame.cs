//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢一局。地图、玩家和回合都在这一份上，换层时换掉当前层
//---

using System;

namespace LittleRogue.Common
{

    /// <summary>
    /// 一局小地牢。十层，打完最后一层的下楼楼梯算通关。死了这一局就结束。
    /// </summary>
    public sealed class RogueGame
    {

        private const int Sight = 6;
        private const int BagSize = 8;

        private readonly RogueMap mMap = new RogueMap();
        private readonly int[] mBag = new int[BagSize];
        private readonly Random mRng;

        private int mBagCount;

        /// <summary>本局种子。同一层的墙由它重算。</summary>
        public int Seed { get; }

        /// <summary>当前层，从 0 开始。</summary>
        public int FloorIndex { get; private set; }

        /// <summary>当前这层地图。</summary>
        public RogueMap Map => mMap;

        /// <summary>列。</summary>
        public int X { get; private set; }

        /// <summary>行。</summary>
        public int Y { get; private set; }

        /// <summary>生命。</summary>
        public int Hp { get; private set; }

        /// <summary>生命上限。</summary>
        public int MaxHp { get; private set; }

        /// <summary>基础攻击。</summary>
        public int Atk { get; private set; }

        /// <summary>基础防御。</summary>
        public int Def { get; private set; }

        /// <summary>武器种类。0 是赤手。</summary>
        public int Weapon { get; private set; }

        /// <summary>护甲种类。0 是没穿。</summary>
        public int Armor { get; private set; }

        /// <summary>算上武器的攻击。</summary>
        public int Attack => Atk + RogueCatalog.WeaponBonus(Weapon);

        /// <summary>算上护甲的防御。</summary>
        public int Defense => Def + RogueCatalog.ArmorBonus(Armor);

        /// <summary>背包里几件。</summary>
        public int BagCount => mBagCount;

        /// <summary>死了。</summary>
        public bool Dead { get; private set; }

        /// <summary>走出了地牢。</summary>
        public bool Won { get; private set; }

        /// <summary>上一拍发生的事。</summary>
        public string Log { get; private set; }

        /// <summary>新的一局，从第一层开始。</summary>
        public RogueGame(int seed)
        {
            Seed = seed;
            mRng = new Random(seed ^ 20261208);
            Hp = 30;
            MaxHp = 30;
            Atk = 4;
            Def = 0;
            Log = "";
            if (!EnterNewFloor(0))
            {
                Dead = true;
                Log = "这一层没有路";
            }
        }

        /// <summary>按快照回到打到一半的那一层。墙仍由种子重算。</summary>
        public RogueGame(RogueRun run)
        {
            Seed = run.seed;
            mRng = new Random(run.seed ^ 20261208);
            Hp = run.hp;
            MaxHp = run.maxHp < 1 ? 1 : run.maxHp;
            Atk = run.atk;
            Def = run.def;
            Weapon = run.weapon;
            Armor = run.armor;
            if (run.bag != null)
            {
                var n = run.bag.Length < BagSize ? run.bag.Length : BagSize;
                for (var i = 0; i < n; i++)
                {
                    if (run.bag[i] > 0)
                    {
                        mBag[mBagCount++] = run.bag[i];
                    }
                }
            }

            Log = "继续";
            if (!BuildTerrain(run.floor))
            {
                Dead = true;
                Log = "这一层没有路";
                return;
            }

            FloorIndex = run.floor;
            mMap.ClearContents();
            if (run.monsterKind != null)
            {
                var n = run.monsterKind.Length;
                for (var i = 0; i < n; i++)
                {
                    var hp = run.monsterHp != null && i < run.monsterHp.Length ? run.monsterHp[i] : 1;
                    var x = run.monsterX != null && i < run.monsterX.Length ? run.monsterX[i] : 0;
                    var y = run.monsterY != null && i < run.monsterY.Length ? run.monsterY[i] : 0;
                    mMap.AddMonster(run.monsterKind[i], x, y, hp);
                }
            }

            if (run.itemKind != null)
            {
                var n = run.itemKind.Length;
                for (var i = 0; i < n; i++)
                {
                    var x = run.itemX != null && i < run.itemX.Length ? run.itemX[i] : 0;
                    var y = run.itemY != null && i < run.itemY.Length ? run.itemY[i] : 0;
                    mMap.AddItem(run.itemKind[i], x, y);
                }
            }

            mMap.ApplySeen(run.seen);
            X = mMap.IsFloor(run.x, run.y) ? run.x : mMap.UpX;
            Y = mMap.IsFloor(run.x, run.y) ? run.y : mMap.UpY;
            Refresh();
        }

        /// <summary>背包里第 index 件的种类。</summary>
        public int BagKind(int index)
        {
            if (index < 0 || index >= mBagCount)
            {
                return 0;
            }

            return mBag[index];
        }

        /// <summary>验证用。攻击和生命拉高，用来确认每一层都走得通。</summary>
        public void BoostForVerify()
        {
            Atk = 80;
            Def = 30;
            Hp = 9999;
            MaxHp = 9999;
        }

        /// <summary>
        /// 朝下楼楼梯走一格，已经站在上面就下楼。走不通返回 false。
        /// </summary>
        public bool AutoStep()
        {
            if (Dead || Won)
            {
                return false;
            }

            if (X == mMap.DownX && Y == mMap.DownY)
            {
                return Descend();
            }

            if (!mMap.NextStep(X, Y, mMap.DownX, mMap.DownY, out var nx, out var ny))
            {
                return false;
            }

            return TryMove(nx - X, ny - Y);
        }

        /// <summary>
        /// 走一格或打相邻的怪。不是相邻地板就不动，也不算一回合。
        /// </summary>
        public bool TryMove(int dx, int dy)
        {
            if (Dead || Won)
            {
                return false;
            }

            if (dx == 0 && dy == 0)
            {
                return Wait();
            }

            if (Math.Abs(dx) + Math.Abs(dy) != 1)
            {
                return false;
            }

            var nx = X + dx;
            var ny = Y + dy;
            if (!mMap.IsFloor(nx, ny))
            {
                return false;
            }

            var monster = mMap.MonsterOn(nx, ny);
            if (monster >= 0)
            {
                HitMonster(monster);
            }
            else
            {
                X = nx;
                Y = ny;
                var item = mMap.ItemOn(nx, ny);
                Log = item >= 0 ? "地上有" + RogueCatalog.ItemName(mMap.ItemAt(item).Kind) : "你向前走";
            }

            if (!Dead)
            {
                MonsterTurn();
            }

            Refresh();
            return true;
        }

        /// <summary>原地等一回合。</summary>
        public bool Wait()
        {
            if (Dead || Won)
            {
                return false;
            }

            Log = "你等了一会儿";
            MonsterTurn();
            Refresh();
            return true;
        }

        /// <summary>捡起脚边的物品。</summary>
        public bool Pickup()
        {
            if (Dead || Won)
            {
                return false;
            }

            var index = mMap.ItemOn(X, Y);
            if (index < 0)
            {
                return false;
            }

            if (mBagCount >= BagSize)
            {
                Log = "背包满了";
                return false;
            }

            var kind = mMap.ItemAt(index).Kind;
            mMap.RemoveItem(index);
            mBag[mBagCount++] = kind;
            Log = "捡起" + RogueCatalog.ItemName(kind);
            MonsterTurn();
            Refresh();
            return true;
        }

        /// <summary>用背包里的一件。武器和护甲会换上，原来的那件回到这一格。</summary>
        public bool Use(int index)
        {
            if (Dead || Won || index < 0 || index >= mBagCount)
            {
                return false;
            }

            var kind = mBag[index];
            if (!ApplyItem(kind, index))
            {
                return false;
            }

            MonsterTurn();
            Refresh();
            return true;
        }

        /// <summary>站在下楼楼梯上才算。最后一层走出去就通关。</summary>
        public bool Descend()
        {
            if (Dead || Won)
            {
                return false;
            }

            if (X != mMap.DownX || Y != mMap.DownY)
            {
                Log = "这里没有向下的楼梯";
                return false;
            }

            if (FloorIndex + 1 >= RogueCatalog.Floors)
            {
                Won = true;
                Log = "你走出了地牢";
                return true;
            }

            if (!EnterNewFloor(FloorIndex + 1))
            {
                Dead = true;
                Log = "下一层没有路";
                return false;
            }

            return true;
        }

        /// <summary>把这一局抄进调用方的快照。数组不够才重新分配。</summary>
        public void Fill(RogueRun run)
        {
            run.seed = Seed;
            run.floor = FloorIndex;
            run.hp = Hp;
            run.maxHp = MaxHp;
            run.atk = Atk;
            run.def = Def;
            run.weapon = Weapon;
            run.armor = Armor;
            run.x = X;
            run.y = Y;
            if (run.bag == null || run.bag.Length != mBagCount)
            {
                run.bag = new int[mBagCount];
            }

            for (var i = 0; i < mBagCount; i++)
            {
                run.bag[i] = mBag[i];
            }

            var monsters = mMap.MonsterCount;
            if (run.monsterKind == null || run.monsterKind.Length != monsters)
            {
                run.monsterKind = new int[monsters];
                run.monsterX = new int[monsters];
                run.monsterY = new int[monsters];
                run.monsterHp = new int[monsters];
            }

            for (var i = 0; i < monsters; i++)
            {
                var monster = mMap.MonsterAt(i);
                run.monsterKind[i] = monster.Kind;
                run.monsterX[i] = monster.X;
                run.monsterY[i] = monster.Y;
                run.monsterHp[i] = monster.Hp;
            }

            var items = mMap.ItemCount;
            if (run.itemKind == null || run.itemKind.Length != items)
            {
                run.itemKind = new int[items];
                run.itemX = new int[items];
                run.itemY = new int[items];
            }

            for (var i = 0; i < items; i++)
            {
                var item = mMap.ItemAt(i);
                run.itemKind[i] = item.Kind;
                run.itemX[i] = item.X;
                run.itemY[i] = item.Y;
            }

            if (run.seen == null || run.seen.Length != RogueMap.CellCount)
            {
                run.seen = new int[RogueMap.CellCount];
            }

            mMap.CopySeen(run.seen);
        }

        /// <summary>
        /// 从第 1 个种子验到 runs。走不通或死在路上，返回那个种子。全过返回 0。
        /// </summary>
        public static int FirstBrokenSeed(int runs)
        {
            for (var seed = 1; seed <= runs; seed++)
            {
                var game = new RogueGame(seed);
                game.BoostForVerify();
                var steps = 0;
                while (!game.Won && !game.Dead && steps < 8000)
                {
                    if (!game.AutoStep())
                    {
                        return seed;
                    }

                    steps++;
                }

                if (!game.Won || game.Dead)
                {
                    return seed;
                }
            }

            return 0;
        }

        private bool EnterNewFloor(int index)
        {
            if (!BuildTerrain(index))
            {
                return false;
            }

            FloorIndex = index;
            X = mMap.UpX;
            Y = mMap.UpY;
            mMap.ClearContents();
            mMap.SpawnContents(index, new Random(ContentSeed(Seed, index)));
            Log = "第 " + (index + 1) + " 层";
            Refresh();
            return true;
        }

        private bool BuildTerrain(int index)
        {
            for (var salt = 0; salt < 24; salt++)
            {
                if (mMap.BuildTerrain(TerrainSeed(Seed, index, salt)))
                {
                    return true;
                }
            }

            return false;
        }

        private void HitMonster(int index)
        {
            var monster = mMap.MonsterAt(index);
            var damage = Hurt(Attack, RogueCatalog.DefOf(monster.Kind));
            var left = monster.Hp - damage;
            var name = RogueCatalog.MonsterName(monster.Kind);
            if (left <= 0)
            {
                mMap.SetMonsterHp(index, 0);
                Log = name + "被打倒了";
                return;
            }

            mMap.SetMonsterHp(index, left);
            Log = "你对" + name + "造成 " + damage + " 点伤害";
        }

        private void MonsterTurn()
        {
            if (Dead)
            {
                return;
            }

            mMap.ComputeFov(X, Y, Sight);
            for (var i = mMap.MonsterCount - 1; i >= 0; i--)
            {
                if (Dead)
                {
                    return;
                }

                var monster = mMap.MonsterAt(i);
                if (!mMap.InView(monster.X, monster.Y))
                {
                    continue;
                }

                if (!mMap.NextStep(monster.X, monster.Y, X, Y, out var nx, out var ny))
                {
                    continue;
                }

                if (nx == X && ny == Y)
                {
                    var damage = Hurt(RogueCatalog.AtkOf(monster.Kind), Defense);
                    Hp -= damage;
                    var name = RogueCatalog.MonsterName(monster.Kind);
                    if (Hp <= 0)
                    {
                        Hp = 0;
                        Dead = true;
                        Log = name + "把你打倒了";
                        return;
                    }

                    Log = name + "对你造成 " + damage + " 点伤害";
                    continue;
                }

                if (mMap.MonsterOn(nx, ny) >= 0)
                {
                    continue;
                }

                mMap.MoveMonster(i, nx, ny);
            }
        }

        private bool ApplyItem(int kind, int index)
        {
            var name = RogueCatalog.ItemName(kind);
            if (kind >= 1 && kind <= 3)
            {
                var heal = kind == 2 ? 24 : kind == 3 ? 16 : 10;
                Hp += heal;
                if (Hp > MaxHp)
                {
                    Hp = MaxHp;
                }

                RemoveBag(index);
                Log = "用了" + name;
                return true;
            }

            if (kind >= 4 && kind <= 6)
            {
                var old = Weapon;
                Weapon = kind;
                if (old == 0)
                {
                    RemoveBag(index);
                }
                else
                {
                    mBag[index] = old;
                }

                Log = "装备" + name;
                return true;
            }

            if (kind >= 7 && kind <= 9)
            {
                var old = Armor;
                Armor = kind;
                if (old == 0)
                {
                    RemoveBag(index);
                }
                else
                {
                    mBag[index] = old;
                }

                Log = "穿上" + name;
                return true;
            }

            if (kind == 10)
            {
                for (var i = mMap.MonsterCount - 1; i >= 0; i--)
                {
                    var monster = mMap.MonsterAt(i);
                    if (!mMap.InView(monster.X, monster.Y))
                    {
                        continue;
                    }

                    mMap.SetMonsterHp(i, monster.Hp - 8);
                }

                RemoveBag(index);
                Log = "火球烧过视野里的怪";
                return true;
            }

            if (kind == 11)
            {
                mMap.RevealAll();
                RemoveBag(index);
                Log = "整层都亮了";
                return true;
            }

            if (kind == 12)
            {
                if (!mMap.RandomOpenFloor(mRng, X, Y, out var tx, out var ty))
                {
                    Log = "没有地方可传";
                    return false;
                }

                X = tx;
                Y = ty;
                RemoveBag(index);
                Log = "你被传走了";
                return true;
            }

            if (kind == 13)
            {
                Atk += 1;
                RemoveBag(index);
                Log = "攻击变高了";
                return true;
            }

            if (kind == 14)
            {
                Def += 1;
                RemoveBag(index);
                Log = "防御变高了";
                return true;
            }

            if (kind == 15)
            {
                mMap.RevealStairs();
                RemoveBag(index);
                Log = "你想起楼梯的位置";
                return true;
            }

            return false;
        }

        private void RemoveBag(int index)
        {
            mBagCount--;
            for (var i = index; i < mBagCount; i++)
            {
                mBag[i] = mBag[i + 1];
            }
        }

        private void Refresh()
        {
            mMap.ComputeFov(X, Y, Sight);
        }

        private static int Hurt(int atk, int def)
        {
            var damage = atk - def;
            return damage < 1 ? 1 : damage;
        }

        private static int TerrainSeed(int seed, int floor, int salt)
        {
            unchecked
            {
                return seed * 10007 + floor * 97 + salt * 13 + 20261208;
            }
        }

        private static int ContentSeed(int seed, int floor)
        {
            unchecked
            {
                return seed * 17 + floor * 131 + 99;
            }
        }
    }
}
