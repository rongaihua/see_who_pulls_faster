//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊关卡。原作 LevelData 仍是加密表，这里按读到的订单、盘子、空位规则排出能过的关
//---

using System.Collections.Generic;

namespace LaoHuoGuo.Common
{

    /// <summary>六十关。同一关每次同一盘。</summary>
    public static class HuoLevels
    {

        /// <summary>关卡数。</summary>
        public const int Count = 60;

        private static readonly HuoLevel[] Levels = BuildAll();

        /// <summary>按下标取。越界返回第一关。</summary>
        public static HuoLevel Get(int index)
        {
            if (index < 0 || index >= Levels.Length)
            {
                return Levels[0];
            }

            return Levels[index];
        }

        private static HuoLevel[] BuildAll()
        {
            var list = new HuoLevel[Count];
            var scratch = new HuoBoard(12, 7);
            var path = new List<int>(64);
            for (var i = 0; i < Count; i++)
            {
                list[i] = BuildOne(i, scratch, path);
            }

            return list;
        }

        private static HuoLevel BuildOne(int index, HuoBoard scratch, List<int> path)
        {
            var stage = index + 1;
            for (var attempt = 0; attempt < 24; attempt++)
            {
                var level = Deal(stage, 17001 + stage * 97 + attempt * 13, false);
                if (HuoSolve.CanClear(level, scratch, path))
                {
                    return level;
                }
            }

            var fallback = Deal(stage, 17001 + stage * 97, true);
            return fallback;
        }

        private static HuoLevel Deal(int stage, int seed, bool grouped)
        {
            var types = 3 + (stage - 1) / 6;
            if (types > 10)
            {
                types = 10;
            }

            var plates = 6 + (stage - 1) / 10;
            if (plates > 12)
            {
                plates = 12;
            }

            var visible = stage < 8 ? 2 : (stage < 24 ? 3 : 4);
            if (visible > types)
            {
                visible = types;
            }

            var extra = stage >= 16 ? 1 : 0;
            var rng = new HuoRng(seed);
            var foods = new int[types + extra];
            PickFoods(rng, foods);

            var orders = new HuoOrder[types];
            var bagCount = types * 3 + extra * 3;
            var bag = new int[bagCount];
            var at = 0;
            for (var i = 0; i < types; i++)
            {
                orders[i] = new HuoOrder { FoodId = foods[i], Need = 3 };
                bag[at++] = foods[i];
                bag[at++] = foods[i];
                bag[at++] = foods[i];
            }

            if (extra > 0)
            {
                bag[at++] = foods[types];
                bag[at++] = foods[types];
                bag[at++] = foods[types];
            }

            var stacks = new int[plates][];
            if (grouped)
            {
                FillGrouped(bag, stacks, plates);
            }
            else
            {
                rng.Shuffle(bag);
                FillMixed(bag, stacks, plates, rng);
            }

            return new HuoLevel
            {
                Stage = stage,
                SlotCount = 5,
                Plates = stacks,
                Orders = orders,
                VisibleOrders = visible
            };
        }

        private static void PickFoods(HuoRng rng, int[] foods)
        {
            var used = new bool[HuoFoods.Ids.Length];
            for (var i = 0; i < foods.Length; i++)
            {
                var guard = 0;
                var pick = rng.Next(HuoFoods.Ids.Length);
                while (used[pick] && guard < 80)
                {
                    pick = rng.Next(HuoFoods.Ids.Length);
                    guard++;
                }

                used[pick] = true;
                foods[i] = HuoFoods.Ids[pick];
            }
        }

        private static void FillMixed(int[] bag, int[][] stacks, int plates, HuoRng rng)
        {
            var counts = new int[plates];
            for (var i = 0; i < bag.Length; i++)
            {
                counts[i % plates]++;
            }

            for (var i = plates - 1; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                var t = counts[i];
                counts[i] = counts[j];
                counts[j] = t;
            }

            var at = 0;
            for (var p = 0; p < plates; p++)
            {
                var size = counts[p];
                if (size < 1)
                {
                    size = 1;
                }

                if (at + size > bag.Length)
                {
                    size = bag.Length - at;
                }

                stacks[p] = new int[size];
                for (var k = 0; k < size; k++)
                {
                    stacks[p][k] = bag[at++];
                }
            }

            while (at < bag.Length)
            {
                var p = rng.Next(plates);
                var old = stacks[p];
                var next = new int[old.Length + 1];
                for (var i = 0; i < old.Length; i++)
                {
                    next[i] = old[i];
                }

                next[old.Length] = bag[at++];
                stacks[p] = next;
            }
        }

        private static void FillGrouped(int[] bag, int[][] stacks, int plates)
        {
            var at = 0;
            for (var p = 0; p < plates; p++)
            {
                stacks[p] = new int[0];
            }

            var plate = 0;
            while (at < bag.Length)
            {
                var food = bag[at];
                var n = 0;
                while (at + n < bag.Length && bag[at + n] == food)
                {
                    n++;
                }

                stacks[plate] = new int[n];
                for (var i = 0; i < n; i++)
                {
                    stacks[plate][i] = bag[at++];
                }

                plate = (plate + 1) % plates;
            }
        }
    }
}
