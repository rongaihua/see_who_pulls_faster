//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 推杆的十八个洞。墙是固定的矩形，开局只建一次
//---

namespace Putt.Common
{

    /// <summary>
    /// 一个洞。宽高、发球点、洞口和挡板都在这里。调用方只读。
    /// </summary>
    public sealed class PuttHole
    {

        /// <summary>从 0 开始。</summary>
        public readonly int Index;

        /// <summary>标准杆。</summary>
        public readonly int Par;

        /// <summary>场地宽。</summary>
        public readonly float Width;

        /// <summary>场地高。</summary>
        public readonly float Height;

        /// <summary>发球点。</summary>
        public readonly float TeeX;

        /// <summary>发球点。</summary>
        public readonly float TeeY;

        /// <summary>洞口。</summary>
        public readonly float CupX;

        /// <summary>洞口。</summary>
        public readonly float CupY;

        private readonly float[] mWall;

        /// <summary>挡板块数。</summary>
        public int Walls => mWall.Length / 4;

        /// <summary>用挡板的 x,y,宽,高 排成一条来建洞。</summary>
        public PuttHole(int index, int par, float width, float height, float teeX, float teeY, float cupX, float cupY,
            float[] walls)
        {
            Index = index;
            Par = par;
            Width = width;
            Height = height;
            TeeX = teeX;
            TeeY = teeY;
            CupX = cupX;
            CupY = cupY;
            mWall = walls ?? new float[0];
        }

        /// <summary>第 i 块挡板。</summary>
        public void Wall(int index, out float x, out float y, out float w, out float h)
        {
            var at = index * 4;
            x = mWall[at];
            y = mWall[at + 1];
            w = mWall[at + 2];
            h = mWall[at + 3];
        }
    }

    /// <summary>十八个洞，从直球到要碰边的洞。</summary>
    public static class PuttHoles
    {

        /// <summary>洞数。</summary>
        public const int Count = 18;

        /// <summary>一洞最多打这么多杆。还没进就收杆，按这个数记，避免一洞把整轮卡住。</summary>
        public const int StrokeCap = 8;

        private const float W = 300f;
        private const float H = 520f;

        private static readonly PuttHole[] All = Build();

        /// <summary>取一个洞。下标越界就夹住。</summary>
        public static PuttHole Get(int index)
        {
            if (index < 0)
            {
                index = 0;
            }
            else if (index >= Count)
            {
                index = Count - 1;
            }

            return All[index];
        }

        private static PuttHole[] Build()
        {
            return new[]
            {
                Hole(0, 2, 150f, 70f, 150f, 260f),
                Hole(1, 2, 150f, 60f, 150f, 450f),
                Hole(2, 2, 70f, 80f, 230f, 420f),
                Hole(3, 2, 240f, 80f, 70f, 440f),
                Hole(4, 2, 50f, 90f, 250f, 300f),
                Hole(5, 3, 40f, 60f, 260f, 470f),
                Hole(6, 2, 150f, 70f, 150f, 460f, 40f, 240f, 70f, 28f, 190f, 240f, 70f, 28f),
                Hole(7, 3, 150f, 60f, 150f, 460f, 118f, 230f, 64f, 90f),
                Hole(8, 3, 80f, 70f, 220f, 450f, 130f, 200f, 140f, 26f),
                Hole(9, 3, 220f, 70f, 80f, 450f, 30f, 210f, 140f, 26f),
                Hole(10, 3, 220f, 80f, 70f, 450f, 130f, 220f, 150f, 30f),
                Hole(11, 3, 80f, 80f, 230f, 450f, 20f, 220f, 150f, 30f),
                Hole(12, 3, 60f, 80f, 240f, 440f, 214f, 160f, 26f, 180f),
                Hole(13, 3, 240f, 80f, 60f, 440f, 60f, 170f, 26f, 180f),
                Hole(14, 4, 246f, 70f, 74f, 470f, 0f, 188f, 155f, 26f, 165f, 328f, 135f, 26f),
                Hole(15, 3, 50f, 70f, 250f, 250f, 140f, 120f, 24f, 200f),
                Hole(16, 3, 55f, 60f, 70f, 470f, 130f, 140f, 150f, 22f, 130f, 270f, 150f, 22f, 130f, 400f, 150f, 22f),
                Hole(17, 4, 260f, 70f, 50f, 460f, 0f, 180f, 140f, 24f, 160f, 320f, 140f, 24f, 180f, 400f, 100f, 20f),
            };
        }

        private static PuttHole Hole(int index, int par, float teeX, float teeY, float cupX, float cupY, params float[] walls)
        {
            return new PuttHole(index, par, W, H, teeX, teeY, cupX, cupY, walls);
        }
    }
}
