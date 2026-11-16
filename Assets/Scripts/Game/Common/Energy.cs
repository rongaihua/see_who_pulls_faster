//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-16
// Desc: 体力：上限 5、15 分钟回 1，第 2 关起每关扣 1（纯逻辑，不依赖 Unity）
//---------------------------------------------------------------------------------------

using System;

namespace SeeWho.Common
{
    /// <summary>
    /// 体力。存档只存两个数：当前体力和“下一次回复的时间”，离线也照常回复。
    /// </summary>
    public sealed class Energy
    {
        /// <summary>
        /// 上限
        /// </summary>
        public const int Max = 5;

        /// <summary>
        /// 回 1 点要多少秒
        /// </summary>
        public const int RegenSeconds = 15 * 60;

        /// <summary>
        /// 看一次广告补多少
        /// </summary>
        public const int AdReward = 5;

        /// <summary>
        /// 当前体力
        /// </summary>
        public int Value { get; private set; }

        /// <summary>
        /// 下一点体力的时间戳（Unix 秒）；满体力时是 0
        /// </summary>
        public long NextAt { get; private set; }

        /// <summary>
        /// 造一份体力
        /// </summary>
        private Energy()
        {
        }

        /// <summary>
        /// 从存档恢复，并按当前时间把离线期间的体力补上
        /// </summary>
        /// <param name="value">存档里的体力</param>
        /// <param name="nextAt">存档里的下一点时间戳</param>
        /// <param name="now">当前时间戳（Unix 秒）</param>
        /// <returns>体力</returns>
        public static Energy FromSave(int value, long nextAt, long now)
        {
            var energy = new Energy
            {
                Value = Math.Max(0, Math.Min(Max, value)),
                NextAt = Math.Max(0, nextAt),
            };

            energy.Refresh(now);
            return energy;
        }

        /// <summary>
        /// 按时间补体力：够一整轮就加点，没满就记着下一点的时间
        /// </summary>
        /// <param name="now">当前时间戳（Unix 秒）</param>
        public void Refresh(long now)
        {
            if (Value >= Max)
            {
                Value = Max;
                NextAt = 0;
                return;
            }

            if (NextAt <= 0)
            {
                NextAt = now + RegenSeconds;
                return;
            }

            if (now < NextAt)
            {
                return;
            }

            var gained = (int)((now - NextAt) / RegenSeconds) + 1;
            Value = Math.Min(Max, Value + gained);
            NextAt = Value >= Max ? 0 : NextAt + (long)gained * RegenSeconds;
        }

        /// <summary>
        /// 这一关要不要扣体力：第 1 关是新手关，不扣
        /// </summary>
        /// <param name="level">界面关号（从 1 开始）</param>
        /// <returns>要扣返回 true</returns>
        public static bool CostsEnergy(int level)
        {
            return level > 1;
        }

        /// <summary>
        /// 能不能开这一关
        /// </summary>
        /// <param name="level">界面关号</param>
        /// <returns>能开返回 true</returns>
        public bool CanPlay(int level)
        {
            return !CostsEnergy(level) || Value > 0;
        }

        /// <summary>
        /// 扣体力并开一关
        /// </summary>
        /// <param name="level">界面关号</param>
        /// <param name="now">当前时间戳（Unix 秒）</param>
        /// <returns>扣成功（或这关不扣）返回 true</returns>
        public bool Spend(int level, long now)
        {
            if (!CostsEnergy(level))
            {
                return true;
            }

            if (Value <= 0)
            {
                return false;
            }

            var wasFull = Value >= Max;
            Value--;

            // 从满体力开始扣的时候，现在才开始计时
            if (wasFull || NextAt <= 0)
            {
                NextAt = now + RegenSeconds;
            }

            return true;
        }

        /// <summary>
        /// 加体力（看广告 / 道具），满了就截断
        /// </summary>
        /// <param name="count">加多少</param>
        public void Add(int count)
        {
            if (count <= 0)
            {
                return;
            }

            Value = Math.Min(Max, Value + count);
            if (Value >= Max)
            {
                NextAt = 0;
            }
        }

        /// <summary>
        /// 离下一点体力还有几秒；满体力返回 0
        /// </summary>
        /// <param name="now">当前时间戳（Unix 秒）</param>
        /// <returns>秒数</returns>
        public int SecondsToNext(long now)
        {
            if (Value >= Max || NextAt <= 0)
            {
                return 0;
            }

            return (int)Math.Max(0, NextAt - now);
        }

        /// <summary>
        /// 打印成一行
        /// </summary>
        /// <returns>摘要</returns>
        public override string ToString()
        {
            return "体力 " + Value + "/" + Max;
        }
    }
}
