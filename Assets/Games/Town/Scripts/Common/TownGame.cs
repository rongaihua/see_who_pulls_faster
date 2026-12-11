//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营的一局。生产、库存、就业、贸易和住房升级都在这里，走一步不分配
//---

namespace Town.Common
{

    /// <summary>路上的一个人。家、岗位和当前位置都是格子下标。</summary>
    public struct TownPerson
    {

        /// <summary>住房那一格。</summary>
        public int Home;

        /// <summary>现在站的格子。</summary>
        public int At;

        /// <summary>这个月要去上班的格子。没有岗位是 -1。</summary>
        public int Work;

        /// <summary>1 表示还住在镇上。</summary>
        public byte Alive;

        /// <summary>1 表示这个月已经走到岗位上。</summary>
        public byte AtWork;

        /// <summary>1 表示这个月已经走到市场。</summary>
        public byte AtMarket;

        /// <summary>0 先去上班，1 再去市场。</summary>
        public byte Leg;
    }

    /// <summary>
    /// 一局经营。调用方持有这一份。地形留在 TownMaps 那一张上，这里只记下标。
    /// 人先走到岗位，再走到市场。田和井沿路交货，作坊、码头和文教要有人上班。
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

        /// <summary>人数、钱和这一张的其他要求都达到了。</summary>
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

        /// <summary>伐木没有挨着林子。</summary>
        public const int CanTimber = 6;

        /// <summary>人已经住满了。</summary>
        public const int CanFull = 7;

        /// <summary>码头没有挨着水。</summary>
        public const int CanDock = 8;

        /// <summary>泥场只能盖在沙地上。</summary>
        public const int CanClay = 9;

        private static readonly int[] DirCol = { 1, -1, 0, 0 };

        private static readonly int[] DirRow = { 0, 0, 1, -1 };

        private readonly int mMapIndex;
        private readonly TownMap mMap;
        private readonly int[] mKind;
        private readonly int[] mLevel;
        private readonly int[] mHunger;
        private readonly byte[] mSupplied;
        private readonly byte[] mGotGoods;
        private readonly int[] mDist;
        private readonly int[] mNext;
        private readonly int[] mQueue;
        private readonly int[] mOrder;
        private readonly int[] mFoodDist;
        private readonly int[] mGoodsDist;
        private readonly int[] mWareDist;
        private readonly int[] mHop;
        private readonly int[] mFar;
        private readonly TownPerson[] mPeople;
        private int mPeopleCount;
        private int mLived;
        private int mStep;
        private int mTimber;
        private int mClay;

        /// <summary>从这一张的空地开局。</summary>
        public TownGame(int mapIndex)
        {
            mMapIndex = mapIndex;
            mMap = TownMaps.Get(mapIndex);
            mKind = new int[CellCount];
            mLevel = new int[CellCount];
            mHunger = new int[CellCount];
            mSupplied = new byte[CellCount];
            mGotGoods = new byte[CellCount];
            mDist = new int[CellCount];
            mNext = new int[CellCount];
            mQueue = new int[CellCount];
            mOrder = new int[CellCount];
            mFoodDist = new int[CellCount];
            mGoodsDist = new int[CellCount];
            mWareDist = new int[CellCount];
            mHop = new int[TownCatalog.MaxPeople * CellCount];
            mFar = new int[TownCatalog.MaxPeople * CellCount];
            mPeople = new TownPerson[TownCatalog.MaxPeople];
            Gold = mMap != null ? mMap.StartGold : 0;
            ClearRoads();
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

        /// <summary>库存的货。</summary>
        public int Goods { get; private set; }

        /// <summary>库存的木。</summary>
        public int Timber => mTimber;

        /// <summary>库存的泥。</summary>
        public int Clay => mClay;

        /// <summary>这个月卖掉的货，含码头和市面。</summary>
        public int Sold { get; private set; }

        /// <summary>码头累计装出的货。</summary>
        public int Trade { get; private set; }

        /// <summary>这个月走到岗位上的人。</summary>
        public int Employed { get; private set; }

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

        /// <summary>住房现在的等级。不是住房就是 0。</summary>
        public int LevelAt(int cell)
        {
            if (cell < 0 || cell >= CellCount)
            {
                return 0;
            }

            return mLevel[cell];
        }

        /// <summary>有人住的房子里，最高那一级。</summary>
        public int TopLevel
        {
            get
            {
                var top = 0;
                for (var i = 0; i < CellCount; i++)
                {
                    if (mKind[i] == TownCatalog.KindHouse && mLevel[i] > top && Heads(i) > 0)
                    {
                        top = mLevel[i];
                    }
                }

                return top;
            }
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
            if (kind == TownCatalog.KindClay && ground != TownCatalog.GroundSand)
            {
                return CanClay;
            }

            if (!GroundAllows(kind, ground))
            {
                return CanGround;
            }

            if (kind == TownCatalog.KindTimber && !Touches(cell, TownCatalog.GroundForest))
            {
                return CanTimber;
            }

            if (kind == TownCatalog.KindDock && !Touches(cell, TownCatalog.GroundWater))
            {
                return CanDock;
            }

            if (kind == TownCatalog.KindHouse && FreeSlots() < TownCatalog.HeadsOf(1))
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
            mLevel[cell] = 0;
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

        /// <summary>把建筑、挨饿月数和住房等级抄出去。数组要和格子数一样长。</summary>
        public void Write(int[] kinds, int[] hunger, int[] level)
        {
            if (kinds == null || hunger == null || level == null || kinds.Length < CellCount ||
                hunger.Length < CellCount || level.Length < CellCount)
            {
                return;
            }

            for (var i = 0; i < CellCount; i++)
            {
                kinds[i] = mKind[i];
                hunger[i] = mHunger[i];
                level[i] = mLevel[i];
            }
        }

        /// <summary>按存档摆回去。人回到屋里，这个月的路程不记。</summary>
        public void Read(int[] kinds, int[] hunger, int[] level, int gold, int food, int water, int goods, int timber,
            int clay, int trade, int month)
        {
            if (kinds == null || hunger == null || level == null || kinds.Length < CellCount ||
                hunger.Length < CellCount || level.Length < CellCount)
            {
                return;
            }

            for (var i = 0; i < CellCount; i++)
            {
                mKind[i] = TownCatalog.KindNone;
                mLevel[i] = 0;
                mHunger[i] = 0;
                mSupplied[i] = 0;
                mGotGoods[i] = 0;
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                mPeople[i].Alive = 0;
                mPeople[i].Work = -1;
            }

            mPeopleCount = 0;
            Gold = gold;
            Food = food;
            Water = water;
            Goods = goods;
            mTimber = timber;
            mClay = clay;
            Trade = trade;
            Sold = 0;
            Employed = 0;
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

                if (CanRestore(kind, i) != CanOk)
                {
                    continue;
                }

                mKind[i] = kind;
                mHunger[i] = hunger[i];
                if (kind == TownCatalog.KindHouse)
                {
                    var houseLevel = level[i];
                    if (houseLevel < 1)
                    {
                        houseLevel = 1;
                    }

                    if (houseLevel > TownCatalog.LevelMax)
                    {
                        houseLevel = TownCatalog.LevelMax;
                    }

                    mLevel[i] = houseLevel;
                }
            }

            Rebuild();
            for (var i = 0; i < CellCount; i++)
            {
                if (mKind[i] != TownCatalog.KindHouse || mLevel[i] <= 0)
                {
                    continue;
                }

                SpawnHeads(i, TownCatalog.HeadsOf(mLevel[i]));
            }
        }

        private int CanRestore(int kind, int cell)
        {
            var ground = GroundOf(cell);
            if (kind == TownCatalog.KindClay && ground != TownCatalog.GroundSand)
            {
                return CanClay;
            }

            if (!GroundAllows(kind, ground))
            {
                return CanGround;
            }

            if (kind == TownCatalog.KindTimber && !Touches(cell, TownCatalog.GroundForest))
            {
                return CanTimber;
            }

            if (kind == TownCatalog.KindDock && !Touches(cell, TownCatalog.GroundWater))
            {
                return CanDock;
            }

            return CanOk;
        }

        private void Put(int kind, int cell, bool spawn)
        {
            mKind[cell] = kind;
            mHunger[cell] = 0;
            mLevel[cell] = 0;
            if (spawn && kind == TownCatalog.KindHouse)
            {
                mLevel[cell] = 1;
                SpawnHeads(cell, TownCatalog.HeadsOf(1));
            }

            Rebuild();
        }

        private void SpawnHeads(int home, int count)
        {
            var have = Heads(home);
            while (have < count)
            {
                if (Spawn(home) < 0)
                {
                    return;
                }

                have++;
            }
        }

        private int Spawn(int home)
        {
            var slot = FreeSlot();
            if (slot < 0)
            {
                return -1;
            }

            mPeople[slot].Home = home;
            mPeople[slot].At = home;
            mPeople[slot].Work = -1;
            mPeople[slot].Alive = 1;
            mPeople[slot].AtWork = 0;
            mPeople[slot].AtMarket = 0;
            mPeople[slot].Leg = 1;
            mPeopleCount++;
            if (mStep > 0)
            {
                BakeMarkets(slot);
            }

            return slot;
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
                mPeople[i].Work = -1;
                mPeopleCount--;
            }
        }

        private void Trim(int home, int keep)
        {
            var have = Heads(home);
            for (var i = mPeople.Length - 1; i >= 0 && have > keep; i--)
            {
                if (mPeople[i].Alive == 0 || mPeople[i].Home != home)
                {
                    continue;
                }

                mPeople[i].Alive = 0;
                mPeople[i].Work = -1;
                mPeopleCount--;
                have--;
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
            if (mStep == 0)
            {
                AssignAndBake();
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    continue;
                }

                var person = mPeople[i];
                if (person.Leg == 0 && person.Work >= 0 && person.AtWork == 0)
                {
                    person = Move(i, person);
                    if (person.At == person.Work)
                    {
                        person.AtWork = 1;
                        person.Leg = 1;
                        BakeMarkets(i);
                    }
                }
                else if (person.AtMarket == 0)
                {
                    if (At(person.At) == TownCatalog.KindMarket)
                    {
                        person.AtMarket = 1;
                    }
                    else
                    {
                        person = Move(i, person);
                        if (At(person.At) == TownCatalog.KindMarket)
                        {
                            person.AtMarket = 1;
                        }
                    }
                }

                mPeople[i] = person;
            }
        }

        private TownPerson Move(int index, TownPerson person)
        {
            var next = BestStep(index, person.At);
            if (next >= 0)
            {
                person.At = next;
            }

            return person;
        }

        private int BestStep(int index, int from)
        {
            if (from < 0 || from >= CellCount)
            {
                return -1;
            }

            var slot = index * CellCount;
            if (mFar[slot + from] >= 0)
            {
                return mHop[slot + from];
            }

            var best = -1;
            var bestFar = int.MaxValue;
            var col = from % Width;
            var row = from / Width;
            for (var d = 0; d < 4; d++)
            {
                var nc = col + DirCol[d];
                var nr = row + DirRow[d];
                if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                {
                    continue;
                }

                var cell = nr * Width + nc;
                var far = mFar[slot + cell];
                if (far < 0 || far >= bestFar)
                {
                    continue;
                }

                best = cell;
                bestFar = far;
            }

            return best;
        }

        private void AssignAndBake()
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                mPeople[i].Work = -1;
                mPeople[i].AtWork = 0;
                mPeople[i].AtMarket = 0;
                mPeople[i].Leg = 1;
            }

            var jobs = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                if (TownCatalog.Labor(mKind[cell]) <= 0)
                {
                    continue;
                }

                mOrder[jobs++] = cell;
            }

            for (var i = 0; i < jobs; i++)
            {
                var best = i;
                var bestRank = TownCatalog.JobRank(mKind[mOrder[i]]);
                for (var j = i + 1; j < jobs; j++)
                {
                    var rank = TownCatalog.JobRank(mKind[mOrder[j]]);
                    if (rank < bestRank || (rank == bestRank && mOrder[j] < mOrder[best]))
                    {
                        best = j;
                        bestRank = rank;
                    }
                }

                var swap = mOrder[i];
                mOrder[i] = mOrder[best];
                mOrder[best] = swap;
            }

            for (var j = 0; j < jobs; j++)
            {
                var work = mOrder[j];
                BfsTarget(work);
                var who = -1;
                var bestDist = int.MaxValue;
                for (var i = 0; i < mPeople.Length; i++)
                {
                    if (mPeople[i].Alive == 0 || mPeople[i].Work >= 0)
                    {
                        continue;
                    }

                    var dist = HomeDist(work, mPeople[i].Home);
                    if (dist < 0 || dist >= bestDist)
                    {
                        continue;
                    }

                    who = i;
                    bestDist = dist;
                }

                if (who >= 0)
                {
                    mPeople[who].Work = work;
                    mPeople[who].Leg = 0;
                }
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    continue;
                }

                if (mPeople[i].Work >= 0)
                {
                    BakeTarget(i, mPeople[i].Work);
                }
                else
                {
                    BakeMarkets(i);
                }
            }
        }

        private int HomeDist(int origin, int home)
        {
            if (Adjacent(origin, home))
            {
                return 1;
            }

            var best = int.MaxValue;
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
                if (cell == origin)
                {
                    return 1;
                }

                if (mDist[cell] >= 0 && mDist[cell] < best)
                {
                    best = mDist[cell];
                }
            }

            if (best == int.MaxValue)
            {
                return -1;
            }

            return best + 1;
        }

        private void BakeTarget(int person, int target)
        {
            BfsTarget(target);
            CopyFlow(person);
        }

        private void BakeMarkets(int person)
        {
            ClearFlow();
            var tail = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindMarket)
                {
                    continue;
                }

                mDist[cell] = 0;
                mNext[cell] = cell;
                mQueue[tail++] = cell;
            }

            FlowRoads(tail);
            CopyFlow(person);
        }

        private void BfsTarget(int target)
        {
            ClearFlow();
            if (target < 0 || target >= CellCount)
            {
                return;
            }

            mDist[target] = 0;
            mNext[target] = target;
            mQueue[0] = target;
            FlowRoads(1);
        }

        private void FlowRoads(int tail)
        {
            var head = 0;
            while (head < tail)
            {
                var cell = mQueue[head++];
                var step = mDist[cell] + 1;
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
                    if (mDist[next] >= 0 || mKind[next] != TownCatalog.KindRoad)
                    {
                        continue;
                    }

                    mDist[next] = step;
                    mNext[next] = cell;
                    mQueue[tail++] = next;
                }
            }
        }

        private void CopyFlow(int person)
        {
            var slot = person * CellCount;
            for (var i = 0; i < CellCount; i++)
            {
                if (mDist[i] >= 0)
                {
                    mHop[slot + i] = mNext[i];
                    mFar[slot + i] = mDist[i];
                }
                else
                {
                    mHop[slot + i] = -1;
                    mFar[slot + i] = -1;
                }
            }
        }

        private void CloseMonth()
        {
            mLived = mPeopleCount;
            Produce();
            Supply();
            Commerce();
            TaxAndUpkeep();
            Evolve();
            Month++;
            mStep = 0;
            if (Won())
            {
                Phase = PhaseWon;
                ResetWalk();
                return;
            }

            ResetWalk();
            if (mMap != null && Month >= mMap.MonthLimit)
            {
                Phase = PhaseLost;
            }
        }

        private void Produce()
        {
            var foodAdd = 0;
            var waterAdd = 0;
            var goodsAdd = 0;
            var timberAdd = 0;
            var clayAdd = 0;
            var barns = 0;
            var warehouses = 0;
            var wareStaffed = false;
            for (var i = 0; i < CellCount; i++)
            {
                if (mKind[i] == TownCatalog.KindBarn)
                {
                    barns++;
                }

                if (mKind[i] == TownCatalog.KindWarehouse)
                {
                    warehouses++;
                    if (Staffed(i))
                    {
                        wareStaffed = true;
                    }
                }
            }

            for (var i = 0; i < CellCount; i++)
            {
                var kind = mKind[i];
                var ground = GroundOf(i);
                if (kind == TownCatalog.KindFarm && Linked(i, mFoodDist, TownCatalog.KindMarket, TownCatalog.KindBarn))
                {
                    foodAdd += ground == TownCatalog.GroundSand ? TownCatalog.FarmSand : TownCatalog.FarmGrass;
                }
                else if (kind == TownCatalog.KindWell &&
                         Linked(i, mFoodDist, TownCatalog.KindMarket, TownCatalog.KindBarn))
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
                else if (kind == TownCatalog.KindTimber && Staffed(i) && wareStaffed &&
                         Touches(i, TownCatalog.GroundForest) &&
                         Linked(i, mWareDist, TownCatalog.KindWarehouse, TownCatalog.KindNone))
                {
                    timberAdd += TownCatalog.RawGoods;
                }
                else if (kind == TownCatalog.KindClay && Staffed(i) && wareStaffed &&
                         Linked(i, mWareDist, TownCatalog.KindWarehouse, TownCatalog.KindNone))
                {
                    clayAdd += TownCatalog.RawGoods;
                }
            }

            var foodCap = TownCatalog.BaseCap + barns * TownCatalog.BarnCap;
            Food += foodAdd;
            if (Food > foodCap)
            {
                Food = foodCap;
            }

            Water += waterAdd;
            if (Water > foodCap)
            {
                Water = foodCap;
            }

            var rawCap = warehouses * TownCatalog.WarehouseCap;
            mTimber += timberAdd;
            if (mTimber > rawCap)
            {
                mTimber = rawCap;
            }

            mClay += clayAdd;
            if (mClay > rawCap)
            {
                mClay = rawCap;
            }

            for (var i = 0; i < CellCount; i++)
            {
                if (mKind[i] != TownCatalog.KindMill || !Staffed(i) ||
                    !Linked(i, mGoodsDist, TownCatalog.KindMarket, TownCatalog.KindWarehouse))
                {
                    continue;
                }

                if (Touches(i, TownCatalog.GroundForest))
                {
                    goodsAdd += TownCatalog.MillGoods;
                }
                else if (Linked(i, mWareDist, TownCatalog.KindWarehouse, TownCatalog.KindNone) &&
                         mTimber >= TownCatalog.RawCost)
                {
                    mTimber -= TownCatalog.RawCost;
                    goodsAdd += TownCatalog.MillGoods;
                }
                else if (Linked(i, mWareDist, TownCatalog.KindWarehouse, TownCatalog.KindNone) &&
                         mClay >= TownCatalog.RawCost)
                {
                    mClay -= TownCatalog.RawCost;
                    goodsAdd += TownCatalog.MillGoods;
                }
            }

            var goodsCap = TownCatalog.GoodsCap + warehouses * TownCatalog.WarehouseCap;
            Goods += goodsAdd;
            if (Goods > goodsCap)
            {
                Goods = goodsCap;
            }
        }

        private void Supply()
        {
            for (var i = 0; i < CellCount; i++)
            {
                mSupplied[i] = 0;
                mGotGoods[i] = 0;
            }

            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindHouse || Heads(cell) <= 0 || !BuyerArrived(cell))
                {
                    continue;
                }

                var heads = Heads(cell);
                if (Food < heads || Water < heads)
                {
                    continue;
                }

                Food -= heads;
                Water -= heads;
                mSupplied[cell] = 1;
                if (mLevel[cell] < 2 && Goods > 0)
                {
                    Goods--;
                    mGotGoods[cell] = 1;
                }
            }
        }

        private void Commerce()
        {
            Sold = 0;
            var shipped = 0;
            for (var i = 0; i < CellCount; i++)
            {
                if (mKind[i] != TownCatalog.KindDock || !Staffed(i) ||
                    !Linked(i, mGoodsDist, TownCatalog.KindMarket, TownCatalog.KindWarehouse))
                {
                    continue;
                }

                var room = TownCatalog.ExportCap - shipped;
                if (room <= 0 || Goods <= 0)
                {
                    break;
                }

                var take = Goods < room ? Goods : room;
                Goods -= take;
                shipped += take;
            }

            Trade += shipped;
            Gold += shipped * TownCatalog.ExportGold;
            var local = Goods < TownCatalog.ExportCap ? Goods : TownCatalog.ExportCap;
            Goods -= local;
            Gold += local * TownCatalog.GoodsGold;
            Sold = shipped + local;
        }

        private void TaxAndUpkeep()
        {
            Employed = CountEmployed();
            var upkeep = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                var kind = mKind[cell];
                if (kind == TownCatalog.KindNone || kind == TownCatalog.KindRoad)
                {
                    continue;
                }

                upkeep += TownCatalog.Upkeep;
                if (kind != TownCatalog.KindHouse || Heads(cell) <= 0)
                {
                    continue;
                }

                var tax = TownCatalog.Tax + mLevel[cell] - 1;
                if (tax < 1)
                {
                    tax = 1;
                }

                Gold += tax * Heads(cell);
            }

            Gold -= Employed * TownCatalog.Wage;
            Gold -= upkeep;
            if (Gold < 0)
            {
                Gold = 0;
            }
        }

        private void Evolve()
        {
            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindHouse || Heads(cell) <= 0)
                {
                    continue;
                }

                if (mSupplied[cell] == 0)
                {
                    mHunger[cell]++;
                    if (mHunger[cell] < TownCatalog.LeaveHunger)
                    {
                        continue;
                    }

                    if (mLevel[cell] <= 1)
                    {
                        RemoveHouse(cell);
                        mLevel[cell] = 0;
                        continue;
                    }

                    mLevel[cell]--;
                    Trim(cell, TownCatalog.HeadsOf(mLevel[cell]));
                    mHunger[cell] = 0;
                    continue;
                }

                mHunger[cell] = 0;
                if (mLevel[cell] >= TownCatalog.LevelMax || !MeetsNext(cell))
                {
                    continue;
                }

                mLevel[cell]++;
                SpawnHeads(cell, TownCatalog.HeadsOf(mLevel[cell]));
            }
        }

        private bool MeetsNext(int cell)
        {
            var next = mLevel[cell] + 1;
            if (next == 2 && mGotGoods[cell] == 0)
            {
                return false;
            }

            if (next >= 3 && !Fun(cell))
            {
                return false;
            }

            if (next >= 4 && !Civic(cell))
            {
                return false;
            }

            return true;
        }

        private bool Fun(int cell)
        {
            if (Reaches(cell, TownCatalog.KindPark, false))
            {
                return true;
            }

            return Reaches(cell, TownCatalog.KindTheater, true);
        }

        private bool Civic(int cell)
        {
            return Reaches(cell, TownCatalog.KindClinic, true) &&
                   Reaches(cell, TownCatalog.KindTemple, true) &&
                   Reaches(cell, TownCatalog.KindSchool, true);
        }

        private bool Reaches(int home, int kind, bool needStaff)
        {
            if (NeighborKind(home, kind, needStaff))
            {
                return true;
            }

            ClearFlow();
            var tail = 0;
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
                if (mKind[cell] != TownCatalog.KindRoad || mDist[cell] >= 0)
                {
                    continue;
                }

                mDist[cell] = 1;
                mQueue[tail++] = cell;
            }

            var head = 0;
            while (head < tail)
            {
                var cell = mQueue[head++];
                var step = mDist[cell];
                if (NeighborKind(cell, kind, needStaff))
                {
                    return step <= TownCatalog.ServiceRange;
                }

                if (step >= TownCatalog.ServiceRange)
                {
                    continue;
                }

                var c = cell % Width;
                var r = cell / Width;
                for (var d = 0; d < 4; d++)
                {
                    var nc = c + DirCol[d];
                    var nr = r + DirRow[d];
                    if (nc < 0 || nr < 0 || nc >= Width || nr >= Height)
                    {
                        continue;
                    }

                    var next = nr * Width + nc;
                    if (mKind[next] != TownCatalog.KindRoad || mDist[next] >= 0)
                    {
                        continue;
                    }

                    mDist[next] = step + 1;
                    mQueue[tail++] = next;
                }
            }

            return false;
        }

        private bool NeighborKind(int cell, int kind, bool needStaff)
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
                if (mKind[next] != kind)
                {
                    continue;
                }

                if (!needStaff || Staffed(next))
                {
                    return true;
                }
            }

            return false;
        }

        private bool Won()
        {
            if (mMap == null || mLived < mMap.GoalPeople || Gold < mMap.GoalGold || Trade < mMap.GoalTrade ||
                Employed < mMap.GoalJobs)
            {
                return false;
            }

            var occupied = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                if (mKind[cell] != TownCatalog.KindHouse || Heads(cell) <= 0)
                {
                    continue;
                }

                occupied++;
                if (mLevel[cell] < mMap.GoalLevel || mSupplied[cell] == 0)
                {
                    return false;
                }
            }

            return occupied > 0;
        }

        private int CountEmployed()
        {
            var count = 0;
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive != 0 && mPeople[i].AtWork != 0 && mPeople[i].Work >= 0)
                {
                    count++;
                }
            }

            return count;
        }

        private bool BuyerArrived(int home)
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive != 0 && mPeople[i].Home == home && mPeople[i].AtMarket != 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool Staffed(int cell)
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive != 0 && mPeople[i].Work == cell && mPeople[i].AtWork != 0)
                {
                    return true;
                }
            }

            return false;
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

        private void ResetWalk()
        {
            for (var i = 0; i < mPeople.Length; i++)
            {
                if (mPeople[i].Alive == 0)
                {
                    continue;
                }

                mPeople[i].At = mPeople[i].Home;
                mPeople[i].AtWork = 0;
                mPeople[i].AtMarket = 0;
                mPeople[i].Leg = 1;
                mPeople[i].Work = -1;
            }
        }

        private bool Linked(int cell, int[] roadDist, int sinkA, int sinkB)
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
                var kind = mKind[next];
                if (kind == sinkA || (sinkB != TownCatalog.KindNone && kind == sinkB))
                {
                    return true;
                }

                if (kind == TownCatalog.KindRoad && roadDist[next] >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private void Rebuild()
        {
            Stamp(mFoodDist, TownCatalog.KindMarket, TownCatalog.KindBarn);
            Stamp(mGoodsDist, TownCatalog.KindMarket, TownCatalog.KindWarehouse);
            Stamp(mWareDist, TownCatalog.KindWarehouse, TownCatalog.KindNone);
        }

        private void Stamp(int[] dist, int sinkA, int sinkB)
        {
            for (var i = 0; i < CellCount; i++)
            {
                dist[i] = -1;
            }

            var tail = 0;
            for (var cell = 0; cell < CellCount; cell++)
            {
                var kind = mKind[cell];
                if (kind != sinkA && (sinkB == TownCatalog.KindNone || kind != sinkB))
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
                    if (mKind[road] != TownCatalog.KindRoad || dist[road] >= 0)
                    {
                        continue;
                    }

                    dist[road] = 0;
                    mQueue[tail++] = road;
                }
            }

            var head = 0;
            while (head < tail)
            {
                var cell = mQueue[head++];
                var step = dist[cell] + 1;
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
                    if (mKind[next] != TownCatalog.KindRoad || dist[next] >= 0)
                    {
                        continue;
                    }

                    dist[next] = step;
                    mQueue[tail++] = next;
                }
            }
        }

        private void ClearRoads()
        {
            for (var i = 0; i < CellCount; i++)
            {
                mFoodDist[i] = -1;
                mGoodsDist[i] = -1;
                mWareDist[i] = -1;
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

        private bool Touches(int cell, int ground)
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

                if (GroundOf(nr * Width + nc) == ground)
                {
                    return true;
                }
            }

            return false;
        }

        private bool Adjacent(int a, int b)
        {
            var ac = a % Width;
            var ar = a / Width;
            var bc = b % Width;
            var br = b / Width;
            var dc = ac - bc;
            var dr = ar - br;
            if (dc < 0)
            {
                dc = -dc;
            }

            if (dr < 0)
            {
                dr = -dr;
            }

            return dc + dr == 1;
        }

        private int At(int cell)
        {
            if (cell < 0 || cell >= CellCount)
            {
                return TownCatalog.KindNone;
            }

            return mKind[cell];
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
