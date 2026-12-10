//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 弹幕的尺度、五关敌人和三种 Boss 的出场表
//---

namespace DanMu.Common
{

    /// <summary>五关的名字和出场。坐标是像素，逻辑里再乘固定比例。</summary>
    public static class DanMuCatalog
    {

        public const int StageCount = 5;

        public const int Width = 360;

        public const int Height = 640;

        /// <summary>1 像素等于多少内部单位。瞄准用得到小数速度。</summary>
        public const int Scale = 256;

        public const int PlayerY = 108;

        public const int PlayerSpeed = 4;

        public const int HitPx = 4;

        public const int GrazePx = 26;

        public const int BulletPx = 4;

        public const int ShotPx = 3;

        public const int ShotSpeed = 8;

        public const int FireGap = 6;

        /// <summary>贴着弹列站这一距，能擦到，直射也打得到人。</summary>
        public const int AlignPx = 16;

        public const int StartLives = 3;

        public const int InvulnTicks = 18;

        public const int MaxBullets = 96;

        public const int MaxShots = 24;

        public const int MaxEnemies = 4;

        public const int KindDown = 0;

        public const int KindAim = 1;

        public const int KindRing = 2;

        public const int KindFan = 3;

        public const int KindGap = 4;

        /// <summary>直下、瞄准、八方、扇、缺一口的环。速度是像素/拍。</summary>
        public const int BossRing = 2;

        public const int BossFan = 3;

        private const int SpecStride = 8;

        // 关、第几拍出场（-1 表示上一只死了再上）、x、y、生命、种类、间隔、半径
        private static readonly int[] Specs =
        {
            0, 0, 80, 560, 28, KindDown, 30, 18,
            0, 0, 260, 560, 28, KindDown, 34, 18,
            1, 0, 70, 540, 22, KindAim, 46, 18,
            1, -1, 280, 540, 22, KindAim, 46, 18,
            2, 0, 180, 560, 64, KindRing, 40, 30,
            3, 0, 180, 540, 56, KindGap, 32, 18,
            4, 0, 180, 570, 40, KindFan, 36, 30,
            4, -1, 180, 560, 44, KindRing, 34, 30,
        };

        private static readonly int[] StartX = { 80, 70, 180, 180, 180 };

        private static readonly int[] MaxTick = { 2400, 3600, 3600, 3200, 7200 };

        private static readonly string[] Names = { "前哨", "夹道", "守门", "回环", "终局" };

        /// <summary>这一关的名字。</summary>
        public static string Name(int stage)
        {
            if (stage < 0 || stage >= Names.Length)
            {
                return string.Empty;
            }

            return Names[stage];
        }

        /// <summary>开局横坐标。干站会停在弹的正下方。</summary>
        public static int OpeningX(int stage)
        {
            if (stage < 0 || stage >= StartX.Length)
            {
                return Width / 2;
            }

            return StartX[stage];
        }

        /// <summary>这一关的拍数上限。到点人还在就算输。</summary>
        public static int TimeLimit(int stage)
        {
            if (stage < 0 || stage >= MaxTick.Length)
            {
                return 1000;
            }

            return MaxTick[stage];
        }

        /// <summary>这一关有几条出场。</summary>
        public static int SpecCount(int stage)
        {
            var count = 0;
            for (var i = 0; i < Specs.Length; i += SpecStride)
            {
                if (Specs[i] == stage)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>按这一关里的顺序取出场。不够就返回 false。</summary>
        public static bool TrySpec(int stage, int index, out int at, out int x, out int y, out int hp, out int kind,
            out int interval, out int radius)
        {
            var seen = 0;
            for (var i = 0; i < Specs.Length; i += SpecStride)
            {
                if (Specs[i] != stage)
                {
                    continue;
                }

                if (seen == index)
                {
                    at = Specs[i + 1];
                    x = Specs[i + 2];
                    y = Specs[i + 3];
                    hp = Specs[i + 4];
                    kind = Specs[i + 5];
                    interval = Specs[i + 6];
                    radius = Specs[i + 7];
                    return true;
                }

                seen++;
            }

            at = 0;
            x = 0;
            y = 0;
            hp = 0;
            kind = 0;
            interval = 0;
            radius = 0;
            return false;
        }
    }
}
