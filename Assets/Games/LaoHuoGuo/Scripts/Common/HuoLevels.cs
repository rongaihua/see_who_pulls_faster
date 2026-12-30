//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊关卡。原作 LevelData 仍是加密表，这里按读到的订单、盘子、空位规则排出能过的关
//---

namespace LaoHuoGuo.Common
{

    /// <summary>六十关。同一关每次同一盘。</summary>
    public static class HuoLevels
    {

        /// <summary>关卡数。</summary>
        public const int Count = 60;

        private static readonly HuoLevel[] Levels = new HuoLevel[Count];
        private static readonly HuoBoard Scratch = new HuoBoard(16, 7);

        /// <summary>按下标取。越界返回第一关。这一关第一次取时才排盘。</summary>
        public static HuoLevel Get(int index)
        {
            if (index < 0 || index >= Count)
            {
                index = 0;
            }

            var level = Levels[index];
            if (level == null)
            {
                level = BuildOne(index);
                Levels[index] = level;
            }

            return level;
        }

        private static HuoLevel BuildOne(int index)
        {
            var stage = index + 1;
            for (var attempt = 0; attempt < 16; attempt++)
            {
                var seed = 17001 + stage * 97 + attempt * 13;
                var level = Deal(stage, seed, true);
                if (!HuoSolve.GreedyClear(level, Scratch))
                {
                    continue;
                }

                MixSwaps(level, seed + 99, 280);
                if (HuoSolve.GreedyClear(level, Scratch))
                {
                    return level;
                }
            }

            return Deal(stage, 17001 + stage * 97, true);
        }

        private static HuoLevel Deal(int stage, int seed, bool grouped)
        {
            var types = 10 + (stage - 1) / 8;
            if (types > 12)
            {
                types = 12;
            }

            var plates = 13;
            var visible = stage < 10 ? 2 : (stage < 24 ? 3 : 4);
            if (visible > types)
            {
                visible = types;
            }

            var extra = 0;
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

            for (var e = 0; e < extra; e++)
            {
                bag[at++] = foods[types + e];
                bag[at++] = foods[types + e];
                bag[at++] = foods[types + e];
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
            var remain = bag.Length;
            var minSize = bag.Length >= plates * 2 ? 2 : 1;
            for (var p = 0; p < plates; p++)
            {
                counts[p] = minSize;
                remain -= minSize;
            }

            var guard = 0;
            while (remain > 0 && guard < 200)
            {
                var p = rng.Next(plates);
                if (counts[p] < 5)
                {
                    counts[p]++;
                    remain--;
                }

                guard++;
            }

            while (remain > 0)
            {
                var p = rng.Next(plates);
                counts[p]++;
                remain--;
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

            while (at < bag.Length)
            {
                var food = bag[at];
                var n = 0;
                while (at + n < bag.Length && bag[at + n] == food)
                {
                    n++;
                }

                var plate = 0;
                for (var p = 1; p < plates; p++)
                {
                    if (stacks[p].Length < stacks[plate].Length)
                    {
                        plate = p;
                    }
                }

                var old = stacks[plate];
                var next = new int[old.Length + n];
                for (var i = 0; i < old.Length; i++)
                {
                    next[i] = old[i];
                }

                for (var i = 0; i < n; i++)
                {
                    next[old.Length + i] = bag[at++];
                }

                stacks[plate] = next;
            }

            for (var p = 0; p < plates; p++)
            {
                if (stacks[p].Length > 0)
                {
                    continue;
                }

                var donor = -1;
                for (var i = 0; i < plates; i++)
                {
                    if (stacks[i].Length > 1)
                    {
                        donor = i;
                        break;
                    }
                }

                if (donor < 0)
                {
                    break;
                }

                var src = stacks[donor];
                stacks[p] = new int[] { src[src.Length - 1] };
                var trimmed = new int[src.Length - 1];
                for (var i = 0; i < trimmed.Length; i++)
                {
                    trimmed[i] = src[i];
                }

                stacks[donor] = trimmed;
            }
        }

        private static void MixSwaps(HuoLevel level, int seed, int swaps)
        {
            var plates = level.Plates;
            var rng = new HuoRng(seed);
            for (var s = 0; s < swaps; s++)
            {
                var total = 0;
                for (var p = 0; p < plates.Length; p++)
                {
                    total += plates[p].Length;
                }

                if (total < 2)
                {
                    return;
                }

                var a = rng.Next(total);
                var b = rng.Next(total);
                if (a == b)
                {
                    continue;
                }

                var pa = 0;
                var ka = a;
                while (pa < plates.Length && ka >= plates[pa].Length)
                {
                    ka -= plates[pa].Length;
                    pa++;
                }

                var pb = 0;
                var kb = b;
                while (pb < plates.Length && kb >= plates[pb].Length)
                {
                    kb -= plates[pb].Length;
                    pb++;
                }

                if (pa >= plates.Length || pb >= plates.Length)
                {
                    continue;
                }

                var t = plates[pa][ka];
                plates[pa][ka] = plates[pb][kb];
                plates[pb][kb] = t;
                if (!HuoSolve.GreedyClear(level, Scratch))
                {
                    plates[pb][kb] = plates[pa][ka];
                    plates[pa][ka] = t;
                }
            }
        }
    }
}
