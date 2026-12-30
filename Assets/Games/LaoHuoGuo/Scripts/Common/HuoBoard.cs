//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊盘面。点盘子上的食材，对上订单进锅，其余进空位。空位里对上新订单的会自动进锅
//---

using System.Collections.Generic;

namespace LaoHuoGuo.Common
{

    /// <summary>点一下之后盘面怎么变。</summary>
    public enum HuoClickResult
    {
        None = 0,
        ToPot = 1,
        ToHole = 2,
        Win = 4,
        Lose = 5
    }

    /// <summary>一关的局面。关卡数据只读，改动留在这一份上。</summary>
    public sealed class HuoBoard
    {

        private readonly List<int>[] mPlates;
        private readonly int[] mHoles;
        private readonly int[] mOrderFood;
        private readonly int[] mOrderNeed;
        private readonly int[] mOrderGot;
        private readonly int[] mPotOrder;
        private int mPlateCount;
        private int mHoleCount;
        private int mHoleUsed;
        private int mSlotCount;
        private int mOrderCount;
        private int mVisible;
        private int mDoneOrders;
        private int mUnlockLeft;
        private int mClearLeft;
        private int mShuffleLeft;
        private int mFinishLeft;
        private bool mWon;
        private bool mLost;
        private HuoLevel mLevel;

        /// <summary>按最大盘子数和空位数开。</summary>
        public HuoBoard(int plateCap, int holeCap)
        {
            mPlates = new List<int>[plateCap];
            for (var i = 0; i < plateCap; i++)
            {
                mPlates[i] = new List<int>(12);
            }

            mHoles = new int[holeCap];
            mOrderFood = new int[24];
            mOrderNeed = new int[24];
            mOrderGot = new int[24];
            mPotOrder = new int[4];
        }

        /// <summary>当前关。</summary>
        public HuoLevel Level => mLevel;

        /// <summary>盘子数。</summary>
        public int PlateCount => mPlateCount;

        /// <summary>已开空位。</summary>
        public int SlotCount => mSlotCount;

        /// <summary>空位上限。</summary>
        public int HoleCap => mHoles.Length;

        /// <summary>空位里已有几份。</summary>
        public int HoleUsed => mHoleUsed;

        /// <summary>订单总数。</summary>
        public int OrderCount => mOrderCount;

        /// <summary>已经完成几张订单。</summary>
        public int DoneOrders => mDoneOrders;

        /// <summary>同时亮着几张。</summary>
        public int VisibleOrders => mVisible;

        /// <summary>过关。</summary>
        public bool Won => mWon;

        /// <summary>失败。</summary>
        public bool Lost => mLost;

        /// <summary>解锁空位还剩几次。</summary>
        public int UnlockLeft => mUnlockLeft;

        /// <summary>清空空位还剩几次。</summary>
        public int ClearLeft => mClearLeft;

        /// <summary>重新随机还剩几次。</summary>
        public int ShuffleLeft => mShuffleLeft;

        /// <summary>完成订单还剩几次。</summary>
        public int FinishLeft => mFinishLeft;

        /// <summary>铺开一关。</summary>
        public bool Load(HuoLevel level)
        {
            if (level == null || level.Plates == null || level.Orders == null)
            {
                return false;
            }

            if (level.Plates.Length > mPlates.Length || level.Orders.Length > mOrderFood.Length)
            {
                return false;
            }

            mLevel = level;
            mPlateCount = level.Plates.Length;
            mHoleCount = mHoles.Length;
            mHoleUsed = 0;
            mSlotCount = level.SlotCount < 1 ? 1 : level.SlotCount;
            if (mSlotCount > mHoleCount)
            {
                mSlotCount = mHoleCount;
            }

            mOrderCount = level.Orders.Length;
            mVisible = level.VisibleOrders < 1 ? 1 : level.VisibleOrders;
            if (mVisible > mOrderCount)
            {
                mVisible = mOrderCount;
            }

            if (mVisible > mPotOrder.Length)
            {
                mVisible = mPotOrder.Length;
            }

            mDoneOrders = 0;
            mUnlockLeft = 1;
            mClearLeft = 1;
            mShuffleLeft = 1;
            mFinishLeft = 1;
            mWon = false;
            mLost = false;
            for (var i = 0; i < mPlateCount; i++)
            {
                var plate = mPlates[i];
                plate.Clear();
                var src = level.Plates[i];
                if (src == null)
                {
                    continue;
                }

                for (var k = 0; k < src.Length; k++)
                {
                    plate.Add(src[k]);
                }
            }

            for (var i = 0; i < mOrderCount; i++)
            {
                mOrderFood[i] = level.Orders[i].FoodId;
                mOrderNeed[i] = level.Orders[i].Need < 1 ? 3 : level.Orders[i].Need;
                mOrderGot[i] = 0;
            }

            for (var pot = 0; pot < mPotOrder.Length; pot++)
            {
                mPotOrder[pot] = pot < mVisible && pot < mOrderCount ? pot : -1;
            }

            return true;
        }

        /// <summary>这口锅上的订单。没有是 -1。</summary>
        public int PotOrder(int pot)
        {
            if (pot < 0 || pot >= mPotOrder.Length)
            {
                return -1;
            }

            return mPotOrder[pot];
        }

        /// <summary>盘子上还剩几份。</summary>
        public int PlateSize(int plate)
        {
            if (plate < 0 || plate >= mPlateCount)
            {
                return 0;
            }

            return mPlates[plate].Count;
        }

        /// <summary>盘子上第 index 份，0 是底下。</summary>
        public int PlateFood(int plate, int index)
        {
            if (plate < 0 || plate >= mPlateCount)
            {
                return 0;
            }

            var list = mPlates[plate];
            if (index < 0 || index >= list.Count)
            {
                return 0;
            }

            return list[index];
        }

        /// <summary>盘子面上那一份。空盘是 0。</summary>
        public int PlateTop(int plate)
        {
            var size = PlateSize(plate);
            return size <= 0 ? 0 : mPlates[plate][size - 1];
        }

        /// <summary>空位上第 index 份。空着是 0。</summary>
        public int HoleFood(int index)
        {
            if (index < 0 || index >= mHoleUsed)
            {
                return 0;
            }

            return mHoles[index];
        }

        /// <summary>第 index 张订单的食材。</summary>
        public int OrderFood(int index)
        {
            if (index < 0 || index >= mOrderCount)
            {
                return 0;
            }

            return mOrderFood[index];
        }

        /// <summary>第 index 张订单还要几份。</summary>
        public int OrderLeft(int index)
        {
            if (index < 0 || index >= mOrderCount)
            {
                return 0;
            }

            var left = mOrderNeed[index] - mOrderGot[index];
            return left < 0 ? 0 : left;
        }

        /// <summary>这张订单现在亮着。只看它占着哪一口锅，完成了也不把右边的挪过来。</summary>
        public bool OrderVisible(int index)
        {
            if (index < 0 || index >= mOrderCount || OrderLeft(index) <= 0)
            {
                return false;
            }

            for (var pot = 0; pot < mPotOrder.Length; pot++)
            {
                if (mPotOrder[pot] == index)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>点盘子。求解仍拿面上那一份。</summary>
        public HuoClickResult ClickPlate(int plate)
        {
            if (plate < 0 || plate >= mPlateCount)
            {
                return HuoClickResult.None;
            }

            return ClickFood(plate, mPlates[plate].Count - 1);
        }

        /// <summary>点盘子上指定的一份。前面挡住的那一份由画面决定点不点得到。</summary>
        public HuoClickResult ClickFood(int plate, int foodIndex)
        {
            if (mWon || mLost || plate < 0 || plate >= mPlateCount)
            {
                return HuoClickResult.None;
            }

            var list = mPlates[plate];
            if (foodIndex < 0 || foodIndex >= list.Count)
            {
                return HuoClickResult.None;
            }

            var food = list[foodIndex];
            var order = FindVisibleOrder(food);
            if (order < 0 && mHoleUsed >= mSlotCount)
            {
                return HuoClickResult.None;
            }

            list.RemoveAt(foodIndex);
            HuoClickResult result;
            if (order >= 0)
            {
                mOrderGot[order]++;
                if (mOrderGot[order] >= mOrderNeed[order])
                {
                    mDoneOrders++;
                    RefillPots();
                }

                result = HuoClickResult.ToPot;
            }
            else
            {
                mHoles[mHoleUsed] = food;
                mHoleUsed++;
                result = HuoClickResult.ToHole;
            }

            if (DrainHolesToOrders() > 0 && result != HuoClickResult.ToPot)
            {
                result = HuoClickResult.ToPot;
            }

            if (mDoneOrders >= mOrderCount)
            {
                mWon = true;
                return HuoClickResult.Win;
            }

            if (mHoleUsed >= mSlotCount)
            {
                mLost = true;
                return HuoClickResult.Lose;
            }

            return result;
        }

        /// <summary>再开一个空位。</summary>
        public bool UnlockSlot()
        {
            if (mWon || mLost || mUnlockLeft <= 0 || mSlotCount >= mHoleCount)
            {
                return false;
            }

            mUnlockLeft--;
            mSlotCount++;
            if (mLost && mHoleUsed < mSlotCount)
            {
                mLost = false;
            }

            return true;
        }

        /// <summary>把空位上的食材放回盘子。</summary>
        public bool ClearHoles()
        {
            if (mWon || mLost || mClearLeft <= 0 || mHoleUsed <= 0)
            {
                return false;
            }

            mClearLeft--;
            var plate = 0;
            for (var i = 0; i < mHoleUsed; i++)
            {
                if (mPlateCount < 1)
                {
                    return false;
                }

                var index = plate % mPlateCount;
                mPlates[index].Add(mHoles[i]);
                plate = index + 1;
            }

            mHoleUsed = 0;
            mLost = false;
            return true;
        }

        /// <summary>把盘子上剩下的食材重新码一遍。</summary>
        public bool ShufflePlates(int seed)
        {
            if (mWon || mLost || mShuffleLeft <= 0)
            {
                return false;
            }

            var total = 0;
            for (var i = 0; i < mPlateCount; i++)
            {
                total += mPlates[i].Count;
            }

            if (total <= 1)
            {
                return false;
            }

            mShuffleLeft--;
            var bag = new int[total];
            var at = 0;
            var sizes = new int[mPlateCount];
            for (var i = 0; i < mPlateCount; i++)
            {
                sizes[i] = mPlates[i].Count;
                for (var k = 0; k < mPlates[i].Count; k++)
                {
                    bag[at++] = mPlates[i][k];
                }
            }

            var rng = new HuoRng(seed);
            rng.Shuffle(bag);
            at = 0;
            for (var i = 0; i < mPlateCount; i++)
            {
                mPlates[i].Clear();
                for (var k = 0; k < sizes[i]; k++)
                {
                    mPlates[i].Add(bag[at++]);
                }
            }

            return true;
        }

        /// <summary>直接完成一张亮着的订单。盘子和空位上能拿的先拿走。</summary>
        public bool FinishOrder()
        {
            if (mWon || mLost || mFinishLeft <= 0)
            {
                return false;
            }

            var order = -1;
            for (var i = 0; i < mOrderCount; i++)
            {
                if (OrderVisible(i))
                {
                    order = i;
                    break;
                }
            }

            if (order < 0)
            {
                return false;
            }

            mFinishLeft--;
            var food = mOrderFood[order];
            var need = mOrderNeed[order] - mOrderGot[order];
            need -= TakeFromHoles(food, need);
            for (var p = 0; p < mPlateCount && need > 0; p++)
            {
                var list = mPlates[p];
                for (var i = list.Count - 1; i >= 0 && need > 0; i--)
                {
                    if (list[i] != food)
                    {
                        continue;
                    }

                    list.RemoveAt(i);
                    need--;
                }
            }

            mOrderGot[order] = mOrderNeed[order];
            mDoneOrders++;
            RefillPots();
            DrainHolesToOrders();
            if (mDoneOrders >= mOrderCount)
            {
                mWon = true;
            }

            return true;
        }

        /// <summary>复制一份给求解用。</summary>
        public HuoBoard Clone()
        {
            var copy = new HuoBoard(mPlates.Length, mHoles.Length);
            copy.mLevel = mLevel;
            copy.mPlateCount = mPlateCount;
            copy.mHoleCount = mHoleCount;
            copy.mHoleUsed = mHoleUsed;
            copy.mSlotCount = mSlotCount;
            copy.mOrderCount = mOrderCount;
            copy.mVisible = mVisible;
            copy.mDoneOrders = mDoneOrders;
            for (var pot = 0; pot < mPotOrder.Length; pot++)
            {
                copy.mPotOrder[pot] = mPotOrder[pot];
            }
            copy.mUnlockLeft = mUnlockLeft;
            copy.mClearLeft = mClearLeft;
            copy.mShuffleLeft = mShuffleLeft;
            copy.mFinishLeft = mFinishLeft;
            copy.mWon = mWon;
            copy.mLost = mLost;
            for (var i = 0; i < mPlateCount; i++)
            {
                copy.mPlates[i].Clear();
                copy.mPlates[i].AddRange(mPlates[i]);
            }

            for (var i = 0; i < mHoleUsed; i++)
            {
                copy.mHoles[i] = mHoles[i];
            }

            for (var i = 0; i < mOrderCount; i++)
            {
                copy.mOrderFood[i] = mOrderFood[i];
                copy.mOrderNeed[i] = mOrderNeed[i];
                copy.mOrderGot[i] = mOrderGot[i];
            }

            return copy;
        }

        private int FindVisibleOrder(int food)
        {
            for (var i = 0; i < mOrderCount; i++)
            {
                if (OrderVisible(i) && mOrderFood[i] == food)
                {
                    return i;
                }
            }

            return -1;
        }

        private void RefillPots()
        {
            for (var pot = 0; pot < mVisible; pot++)
            {
                var order = mPotOrder[pot];
                if (order >= 0 && OrderLeft(order) > 0)
                {
                    continue;
                }

                mPotOrder[pot] = NextFreeOrder();
            }
        }

        private int NextFreeOrder()
        {
            for (var i = 0; i < mOrderCount; i++)
            {
                if (OrderLeft(i) <= 0)
                {
                    continue;
                }

                var used = false;
                for (var pot = 0; pot < mPotOrder.Length; pot++)
                {
                    if (mPotOrder[pot] == i)
                    {
                        used = true;
                        break;
                    }
                }

                if (!used)
                {
                    return i;
                }
            }

            return -1;
        }

        private int DrainHolesToOrders()
        {
            var moved = 0;
            var guard = 0;
            while (guard < 32)
            {
                guard++;
                var found = -1;
                var order = -1;
                for (var i = 0; i < mHoleUsed; i++)
                {
                    order = FindVisibleOrder(mHoles[i]);
                    if (order >= 0)
                    {
                        found = i;
                        break;
                    }
                }

                if (found < 0)
                {
                    break;
                }

                var write = 0;
                for (var i = 0; i < mHoleUsed; i++)
                {
                    if (i == found)
                    {
                        continue;
                    }

                    mHoles[write++] = mHoles[i];
                }

                mHoleUsed = write;
                mOrderGot[order]++;
                if (mOrderGot[order] >= mOrderNeed[order])
                {
                    mDoneOrders++;
                    RefillPots();
                }

                moved++;
            }

            return moved;
        }

        private int TakeFromHoles(int food, int need)
        {
            if (need <= 0)
            {
                return 0;
            }

            var taken = 0;
            var write = 0;
            for (var i = 0; i < mHoleUsed; i++)
            {
                if (mHoles[i] == food && taken < need)
                {
                    taken++;
                    continue;
                }

                mHoles[write++] = mHoles[i];
            }

            mHoleUsed = write;
            return taken;
        }
    }
}
