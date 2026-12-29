//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊关卡用的固定随机数
//---

namespace LaoHuoGuo.Common
{

    /// <summary>同一关每次排出同一盘。</summary>
    public sealed class HuoRng
    {

        private uint mState;

        /// <summary>用种子开。</summary>
        public HuoRng(int seed)
        {
            mState = seed == 0 ? 1u : (uint)seed;
        }

        /// <summary>下一个。</summary>
        public int Next()
        {
            var x = mState;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            mState = x;
            return (int)(x & 0x7fffffff);
        }

        /// <summary>0 到 max-1。</summary>
        public int Next(int max)
        {
            if (max <= 1)
            {
                return 0;
            }

            return Next() % max;
        }

        /// <summary>打乱。</summary>
        public void Shuffle(int[] items)
        {
            for (var i = items.Length - 1; i > 0; i--)
            {
                var j = Next(i + 1);
                var t = items[i];
                items[i] = items[j];
                items[j] = t;
            }
        }
    }
}
