//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 经营的一局。建筑和居民都在这里，走一步不分配
//---

namespace Town.Common
{

    /// <summary>路上的一个人。家和当前位置都是格子下标。</summary>
    public struct TownPerson
    {

        /// <summary>住房那一格。</summary>
        public int Home;

        /// <summary>现在站的格子。</summary>
        public int At;

        /// <summary>1 表示还住在镇上。</summary>
        public byte Alive;

        /// <summary>1 表示这个月已经走到市场旁边。</summary>
        public byte Arrived;

        /// <summary>1 表示这个月粮和水都领到了。</summary>
        public byte Supplied;
    }

    /// <summary>
    /// 一局经营。调用方持有这一份。地形留在 TownMaps 那一张上，这里只记下标。
    /// </summary>
    public sealed class TownGame
    {

        /// <summary>图宽。</summary>
        public const int Width = 14;

        /// <summary>图高。</summary>
        public const int Height = 10;

        /// <summary>格子数。</summary>
        public const int CellCount = Width * Height;

        /// <summary>还在经营。</summary>
        public const int PhasePlay = 0;

        /// <summary>人数、钱和供给都达到了。</summary>
        public const int PhaseWon = 1;

        /// <summary>月数用完还没达到。</summary>
        public const int PhaseLost = 2;

        /// <summary>能盖。</summary>
        public const int CanOk = 0;

        /// <summary>这局已经结束。</summary>
        public const int CanEnded = 1;

        /// <summary>出了图。</summary>
        public const int CanBounds = 2;

        /// <summary>这格已经有东西。</summary>
        public const int CanBusy = 3;

        /// <summary>钱不够。</summary>
        public const int CanGold = 4;

        /// <summary>这种地盖不了这个。</summary>
        public const int CanGround = 5;

        /// <summary>作坊没有挨着林子。</summary>
        public const int CanMill = 6;

        /// <summary>人已经住满了。</summary>
        public const int CanFull = 7;

        private static readonly int[] DirCol = { 1, -1, 0, 0 };

        private static readonly int[] DirRow = { 0, 0, 1, -1 };

        private readonly int mMapIndex;
        private readonly TownMap mMap;
        private readonly int[] mKind;
        private readonly int[] mHunger;
        private readonly int[] mDist;
        private readonly int[] mNext;
        private readonly int[] mQueue;
        private readonly TownPerson[] mPeople;
        private int mPeopleCount;
        private int mStep;

        /// <summary>从这一张的空地开局。</summary>
        public TownGame(int mapIndex)
        {
            mMapIndex = mapIndex;
            mMap = TownMaps.Get(mapIndex);
            mKind = new int[CellCount];
            mHunger = new int[CellCount];
            mDist = new int[CellCount];
            mNext = new int[CellCount];
            mQueue = new int[CellCount];
            mPeople = new TownPerson[TownCatalog.MaxPeople];
            Gold = mMap != null ? mMap.StartGold : 0;
            ClearFlow();
        }

        /// <summary>哪一张图。</summary>
        public int MapIndex => mMapIndex;

        /// <summary>这一张图。没有就是 null。</summary>
        public TownMap Map => mMap;

        /// <summary>当前阶段。</summary>
        public int Phase { get; private set; }

        /// <summary>已经结算过的月数。</summary>
        public int Month { get; private set; }

        /// <summary>手头的钱。</summary>
        public int Gold { get; private set; }

        /// <summary>库存的粮。</summary>
        public int Food { get; private set; }

        /// <summary>库存的水。</summary>
        public int Water { get; private set; }

        /// <summary>刚结算的那个月卖出的货。</summary>
        public int Goods { get; private set; }

        /// <summary>还住在镇上的人。</summary>
        public int People => mPeopleCount;

        /// <summary>这一格的建筑。0 是空的。</summary>
        public int KindAt(int cell)
        {
            if (cell < 0 || cell >= CellCount)
            {
                return TownCatalog.KindNone;
            }

            return mKind[cell];
        }

        /// <summary>这一格的人还饿了几个月。</summary>
        public int HungerAt(int cell)
        {
            if (cell < 0 || cell >= CellCount)
            {
                return 0;
            }

            return mHunger[cell];
        }

        /// <summary>第几个居民。不在镇上就返回 false。</summary>
        public bool PersonAt(int index, out int cell)
        {
            cell = 0;
            if (index < 0 || index >= mPeople.Length || mPeople[index].Alive == 0)
            {
                return false;
            }

            cell = mPeople[index].At;
            return true;
        }

        /// <summary>居民槽位数。画面按这个扫，空槽跳过。</summary>
        public int PersonSlots => mPeople.Length;

        /// <summary>能不能盖。0 是可以。</summary>
        public int CanPlace(int kind, int cell)
        {
            if (Phase != PhasePlay || mMap == null)
            {
                return CanEnded;
            }

            if (kind <= TownCatalog.KindNone || kind >= TownCatalog.KindCount)
            {
                return CanGround;
            }

            if (cell < 0 || cell >= CellCount)
            {
                return CanBounds;
            }

            if (mKind[cell] != TownCatalog.KindNone)
            {
                return CanBusy;
            }

            if (Gold < TownCatalog.Cost(kind))
            {
                return CanGold;
            }

            var ground = GroundOf(cell);
            if (!GroundAllows(kind, ground))
            {
                return CanGround;
            }

            if (kind == TownCatalog.KindMill && !TouchesForest(cell))
            {
                return CanMill;
            }

            if (kind == TownCatalog.KindHouse && FreeSlots() < TownCatalog.HeadsPerHouse)
            {
                return CanFull;
            }

            return CanOk;
        }

        /// <summary>扣钱盖上。盖不成返回 false。</summary>
        public bool TryPlace(int kind, int cell)
        {
            if (CanPlace(kind, cell) != CanOk)
            {
                return false;
            }

            Gold -= TownCatalog.Cost(kind);
            Put(kind, cell, true);
            return true;
        }

        /// <summary>卖掉。退回一半造价。没有建筑就返回 false。</summary>
        public bool TrySell(int cell)
        {
            if (Phase != PhasePlay || cell < 0 || cell >= CellCount)
            {
                return false;
            }

            var kind = mKind[cell];
            if (kind == TownCatalog.KindNone)
            {
                return false;
            }

            if (kind == TownCatalog.KindHouse)
            {
                RemoveHouse(cell);
            }

            mKind[cell] = TownCatalog.KindNone;
            mHunger[cell] = 0;
            Gold += TownCatalog.Cost(kind) / 2;
            Rebuild();
            return true;
        }

        /// <summary>
        /// 居民走一步。走到一个月就结算。
        /// 返回 true 表示刚刚结算过一个月。
        /// </summary>
        public bool Step()
        {
            if (Phase != PhasePlay || mMap == null)
            {
                return false;
            }

            Walk();
            mStep++;
            if (mStep < TownCatalog.StepsPerMonth)
            {
                return false;
            }

            CloseMonth();
            return true;
        }

        /// <summary>把建筑和挨饿月数抄出去。数组要和格子数一样长。</summary>
        public void Write(int[] kinds, int[] hunger)
        {
            if (kinds == null || hunger == null || kinds.Length < CellCount || hunger.Length < CellCount)
            {
                return;
            }

            for (var i = 0; i < CellCount; i++)
            {
                kinds[i] = mKind[i];
                hunger[i] = mHunger[i];
            }
        }

        /// <summary>按存档摆回去。人回到屋里，这个月的路程不记。</summary>
        public void Read(int[] kinds, int[] hunger, int gold, int food, int water, int month)
        {
            if (kinds == null || hunger == null || kinds.Length < CellCount || hunger.Length < CellCount)
            {
                return;
            }

            for (var i = 0; i < CellCount; i++)
            {
                mKind[i] = TownCatalog.KindNone;
                mHunger[i] = 0;
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                mPeople[i].Alive = 0;
            }

            mPeopleCount = 0;
            Gold = gold;
            Food = food;
            Water = water;
            Goods = 0;
            Month = month;
            mStep = 0;
            Phase = PhasePlay;
            for (var i = 0; i < CellCount; i++)
            {
                var kind = kinds[i];
                if (kind <= TownCatalog.KindNone || kind >= TownCatalog.KindCount)
                {
                    continue;
                }

                if (!GroundAllows(kind, GroundOf(i)))
                {
                    continue;
                }

                if (kind == TownCatalog.KindMill && !TouchesForest(i))
                {
                    continue;
                }

                mKind[i] = kind;
                mHunger[i] = hunger[i];
            }

            Rebuild();
            for (var i = 0; i < CellCount; i++)
            {
                if (mKind[i] != TownCatalog.KindHouse || mHunger[i] >= TownCatalog.LeaveHunger)
                {
                    continue;
                }

                Spawn(i);
            }
        }

        private void Put(int kind, int cell, bool spawn)
        {
            mKind[cell] = kind;
            mHunger[cell] = 0;
            if (spawn && kind == TownCatalog.KindHouse)
            {
                Spawn(cell);
            }

            Rebuild();
        }

        private void Spawn(int home)
        {
            for (var n = 0; n < TownCatalog.HeadsPerHouse; n++)
            {
                var slot = FreeSlot();
                if (slot < 0)
                {
                    return;
                }

                mPeople[slot].Home = home;
                mPeople[slot].At = home;
                mPeople[slot].Alive = 1;
                mPeople[slot].Arrived = 0;
                mPeople[slot].Supplied = 0;
                mPeopleCount++;
            }
        }

        private void RemoveHouse(int home)
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0 || mPeople[i].Home != home)
                {
                    continue;
                }

                mPeople[i].Alive = 0;
                mPeopleCount--;
            }
        }

        private int FreeSlot()
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FreeSlots()
        {
            var count = 0;
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    count++;
                }
            }

            return count;
        }

        private void Walk()
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0 || mPeople[i].Arrived != 0)
                {
                    continue;
                }

                var person = mPeople[i];
                if (person.At == person.Home)
                {
                    var exit = BestExit(person.Home);
                    if (exit >= 0)
                    {
                        person.At = exit;
                        if (IsService(exit))
                        {
                            person.Arrived = 1;
                        }
                    }
                }
                else if (mDist[person.At] <= 0 || IsService(person.At))
                {
                    if (IsService(person.At))
                    {
                        person.Arrived = 1;
                    }
                }
                else
                {
                    var to = mNext[person.At];
                    person.At = to;
                    if (IsService(to))
                    {
                        person.Arrived = 1;
                    }
                }

                mPeople[i] = person;
            }
        }

        private int BestExit(int home)
        {
            var best = -1;
            var bestDist = int.MaxValue;
            var col = home % Width;
            var row = home / Width;
            for (var d = 0; d < 4; d++)
            {
                var nc = col + DirCol[d];
                var nr = row + DirRow[d];
                if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                {
                    continue;
                }

                var cell = nr * Width + nc;
                if (mKind[cell] == TownCatalog.KindMarket)
                {
                    return cell;
                }

                if (mKind[cell] == TownCatalog.KindRoad && mDist[cell] >= 0 && mDist[cell] < bestDist)
                {
                    best = cell;
                    bestDist = mDist[cell];
                }
            }

            return best;
        }

        private bool IsService(int cell)
        {
            if (cell < 0 || cell >= CellCount)
            {
                return false;
            }

            return mKind[cell] == TownCatalog.KindMarket || mDist[cell] == 0;
        }

        private void CloseMonth()
        {
            Produce();
            Supply();
            TaxAndLeave();
            Month++;
            mStep = 0;
            if (Won())
            {
                Phase = PhaseWon;
                ResetWalk();
                return;
            }

            ResetWalk();
            if (Month >= mMap.MonthLimit)
            {
                Phase = PhaseLost;
            }
        }

        private void Produce()
        {
            var foodAdd = 0;
            var waterAdd = 0;
            var goodsAdd = 0;
            var barns = 0;
            for (var i = 0; i < CellCount; i++)
            {
                var kind = mKind[i];
                if (kind == TownCatalog.KindBarn)
                {
                    barns++;
                }

                if (!Delivers(i))
                {
                    continue;
                }

                var ground = GroundOf(i);
                if (kind == TownCatalog.KindFarm)
                {
                    foodAdd += ground == TownCatalog.GroundSand ? TownCatalog.FarmSand : TownCatalog.FarmGrass;
                }
                else if (kind == TownCatalog.KindWell)
                {
                    if (ground == TownCatalog.GroundSpring)
                    {
                        waterAdd += TownCatalog.WellSpring;
                    }
                    else if (ground == TownCatalog.GroundSand)
                    {
                        waterAdd += TownCatalog.WellSand;
                    }
                    else
                    {
                        waterAdd += TownCatalog.WellGrass;
                    }
                }
                else if (kind == TownCatalog.KindMill && TouchesForest(i))
                {
                    goodsAdd += TownCatalog.MillGoods;
                }
            }

            var cap = TownCatalog.BaseCap + barns * TownCatalog.BarnCap;
            Food += foodAdd;
            if (Food > cap)
            {
                Food = cap;
            }

            Water += waterAdd;
            if (Water > cap)
            {
                Water = cap;
            }

            Goods = goodsAdd;
            Gold += goodsAdd * TownCatalog.GoodsGold;
        }

        private void Supply()
        {
            var arrived = 0;
            for (var i = 0; i < mPeople.Length; i++)
            {
                mPeople[i].Supplied = 0;
                if (mPeople[i].Alive != 0 && mPeople[i].Arrived != 0)
                {
                    arrived++;
                }
            }

            var served = arrived;
            if (served > Food)
            {
                served = Food;
            }

            if (served > Water)
            {
                served = Water;
            }

            Food -= served;
            Water -= served;
            var left = served;
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0 || mPeople[i].Arrived == 0 || left <= 0)
                {
                    continue;
                }

                mPeople[i].Supplied = 1;
                left--;
            }
        }

        private void TaxAndLeave()
        {
            var upkeep = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                var kind = mKind[cell];
                if (kind == TownCatalog.KindNone)
                {
                    continue;
                }

                if (kind != TownCatalog.KindRoad)
                {
                    upkeep++;
                }

                if (kind != TownCatalog.KindHouse)
                {
                    continue;
                }

                var have = 0;
                var ok = 0;
                for (var i = 0; i < mPeople.Length; i++)
                {
                    if (mPeople[i].Alive == 0 || mPeople[i].Home != cell)
                    {
                        continue;
                    }

                    have++;
                    if (mPeople[i].Supplied != 0)
                    {
                        ok++;
                    }
                }

                if (have == 0)
                {
                    continue;
                }

                if (ok == have)
                {
                    mHunger[cell] = 0;
                    var tax = TownCatalog.Tax;
                    if (ParkNear(cell))
                    {
                        tax += TownCatalog.ParkTax;
                    }

                    Gold += tax * have;
                    continue;
                }

                mHunger[cell]++;
                if (mHunger[cell] < TownCatalog.LeaveHunger)
                {
                    continue;
                }

                RemoveHouse(cell);
            }

            Gold -= upkeep;
        }

        private bool Won()
        {
            if (mPeopleCount < mMap.GoalPeople || Gold < mMap.GoalGold)
            {
                return false;
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive != 0 && mPeople[i].Supplied == 0)
                {
                    return false;
                }
            }

            if (!mMap.NeedPark)
            {
                return true;
            }

            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindHouse || Heads(cell) == 0)
                {
                    continue;
                }

                if (!ParkNear(cell))
                {
                    return false;
                }
            }

            return true;
        }

        private int Heads(int home)
        {
            var count = 0;
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive != 0 && mPeople[i].Home == home)
                {
                    count++;
                }
            }

            return count;
        }

        private bool ParkNear(int home)
        {
            var col = home % Width;
            var row = home / Width;
            for (var r = row - TownCatalog.ParkRange; r <= row + TownCatalog.ParkRange; r++)
            {
                for (var c = col - TownCatalog.ParkRange; c <= col + TownCatalog.ParkRange; c++)
                {
                    if (c < 0 || r < 0 || c >= Width || r >= Height)
                    {
                        continue;
                    }

                    if (mKind[r * Width + c] == TownCatalog.KindPark)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void ResetWalk()
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    continue;
                }

                mPeople[i].At = mPeople[i].Home;
                mPeople[i].Arrived = 0;
                mPeople[i].Supplied = 0;
            }
        }

        private bool Delivers(int cell)
        {
            var col = cell % Width;
            var row = cell / Width;
            for (var d = 0; d < 4; d++)
            {
                var nc = col + DirCol[d];
                var nr = row + DirRow[d];
                if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                {
                    continue;
                }

                var next = nr * Width + nc;
                if (mKind[next] == TownCatalog.KindMarket)
                {
                    return true;
                }

                if (mKind[next] == TownCatalog.KindRoad && mDist[next] >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private void Rebuild()
        {
            ClearFlow();
            var head = 0;
            var tail = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindMarket)
                {
                    continue;
                }

                var col = cell % Width;
                var row = cell / Width;
                for (var d = 0; d < 4; d++)
                {
                    var nc = col + DirCol[d];
                    var nr = row + DirRow[d];
                    if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                    {
                        continue;
                    }

                    var road = nr * Width + nc;
                    if (mKind[road] != TownCatalog.KindRoad || mDist[road] >= 0)
                    {
                        continue;
                    }

                    mDist[road] = 0;
                    mNext[road] = road;
                    mQueue[tail++] = road;
                }
            }

            while (head < tail)
            {
                var cell = mQueue[head++];
                var col = cell % Width;
                var row = cell / Width;
                var step = mDist[cell] + 1;
                for (var d = 0; d < 4; d++)
                {
                    var nc = col + DirCol[d];
                    var nr = row + DirRow[d];
                    if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                    {
                        continue;
                    }

                    var next = nr * Width + nc;
                    if (mKind[next] != TownCatalog.KindRoad || mDist[next] >= 0)
                    {
                        continue;
                    }

                    mDist[next] = step;
                    mNext[next] = cell;
                    mQueue[tail++] = next;
                }
            }
        }

        private void ClearFlow()
        {
            for (var i = 0; i < CellCount; i++)
            {
                mDist[i] = -1;
                mNext[i] = -1;
            }
        }

        private bool TouchesForest(int cell)
        {
            var col = cell % Width;
            var row = cell / Width;
            for (var d = 0; d < 4; d++)
            {
                var nc = col + DirCol[d];
                var nr = row + DirRow[d];
                if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                {
                    continue;
                }

                if (GroundOf(nr * Width + nc) == TownCatalog.GroundForest)
                {
                    return true;
                }
            }

            return false;
        }

        private int GroundOf(int cell)
        {
            if (mMap == null)
            {
                return TownCatalog.GroundRock;
            }

            return mMap.GroundAt(cell);
        }

        private static bool GroundAllows(int kind, int ground)
        {
            if (ground == TownCatalog.GroundRock || ground == TownCatalog.GroundForest)
            {
                return false;
            }

            if (ground == TownCatalog.GroundWater)
            {
                return kind == TownCatalog.KindRoad;
            }

            if (ground == TownCatalog.GroundSpring)
            {
                return kind == TownCatalog.KindWell || kind == TownCatalog.KindRoad;
            }

            return true;
        }
    }
}
