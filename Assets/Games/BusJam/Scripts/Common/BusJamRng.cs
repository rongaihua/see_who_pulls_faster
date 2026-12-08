//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 确定性随机数，和网页版 core.js 的 rng 逐位一致
//---------------------------------------------------------------------------------------

using MyGame;

namespace BusJam.Common
{
    /// <summary>
    /// mulberry32 的小变体。网页版用它生成关卡和洗牌，这里保持同样的序列，
    /// 这样同一个种子在 JS 和 C# 里会得到同一关、同一次洗牌。
    /// </summary>
    public sealed class BusJamRng : IIndexRng
    {
        private uint mState;

        public BusJamRng(uint seed)
        {
            mState = seed;
        }

        /// <summary>0..1 之间的下一个数</summary>
        public double Next()
        {
            unchecked
            {
                mState += 0x6D2B79F5u;
                var t = mState;
                t = (t ^ (t >> 15)) * (t | 1u);
                t ^= t + (t ^ (t >> 7)) * (t | 61u);
                return (t ^ (t >> 14)) / 4294967296.0;
            }
        }

        /// <summary>[a,b] 闭区间整数</summary>
        public int Range(int a, int b)
        {
            return a + (int)(Next() * (b - a + 1));
        }

        /// <summary>列表里随机取一个下标</summary>
        public int Pick(int count)
        {
            return (int)(Next() * count);
        }

        /// <summary>[0, exclusiveUpper)，和 Pick 是同一次取数。</summary>
        public int NextIndex(int exclusiveUpper)
        {
            return Pick(exclusiveUpper);
        }
    }
}
