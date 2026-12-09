//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 八球的一桌。球、轮到谁、花色都在这一份上
//---

namespace Pool.Common
{

    /// <summary>一颗球。调用方拿着桌子上的这一份。</summary>
    public struct PoolBall
    {

        /// <summary>位置。</summary>
        public float X;

        /// <summary>位置。</summary>
        public float Y;

        /// <summary>速度。</summary>
        public float Vx;

        /// <summary>速度。</summary>
        public float Vy;

        /// <summary>侧旋。碰库和走位用，打完会自己消掉。</summary>
        public float Side;

        /// <summary>跟进是正，缩杆是负。</summary>
        public float Follow;

        /// <summary>已经落袋。</summary>
        public bool Down;
    }

    /// <summary>
    /// 一局的桌子。入口创建，打完这一局还是这一张。
    /// 搜索下一杆时整张拷走，不另做一份规则。
    /// </summary>
    public sealed class PoolTable
    {

        /// <summary>白球加十五颗子球。</summary>
        public const int Count = 16;

        /// <summary>台面宽。长边。</summary>
        public const float Width = 900f;

        /// <summary>台面高。</summary>
        public const float Height = 450f;

        /// <summary>球半径。</summary>
        public const float Radius = 11f;

        /// <summary>六个袋：四角和两条长边的中袋。</summary>
        public const int PocketCount = 6;

        /// <summary>十六颗球。下标 0 是白球，8 是黑 8。</summary>
        public readonly PoolBall[] Balls;

        /// <summary>0 是你，1 是对方。</summary>
        public int Turn;

        /// <summary>0 未定，1 你打实心，2 你打花色。</summary>
        public int Group;

        /// <summary>瞄准、滚动、自由球、结束。数和 PoolRules 里的常量一致。</summary>
        public int Phase;

        /// <summary>还没分出胜负是 -1。</summary>
        public int Winner;

        /// <summary>这一杆是开球。开球进了黑 8 只摆回去。</summary>
        public bool Break;

        /// <summary>这一杆白球先碰到的球。没有是 -1。</summary>
        public int FirstHit;

        /// <summary>先碰到球之后，有没有球再碰到库。</summary>
        public bool RailAfterHit;

        /// <summary>出杆时还在台上的球。第 i 位是 1 表示当时还在。</summary>
        public int UpMask;

        /// <summary>局面变一次加一。界面只在对不上的时候改字。</summary>
        public int Revision;

        /// <summary>这一拍给界面看的那一句。</summary>
        public string Note;

        /// <summary>空桌。球稍后由开局摆上。</summary>
        public PoolTable()
        {
            Balls = new PoolBall[Count];
            Winner = -1;
            FirstHit = -1;
            Note = string.Empty;
        }

        /// <summary>把这一局抄到另一张桌上。球是值，两边之后各走各的。</summary>
        public void CopyTo(PoolTable dst)
        {
            for (var i = 0; i < Count; i++)
            {
                dst.Balls[i] = Balls[i];
            }

            dst.Turn = Turn;
            dst.Group = Group;
            dst.Phase = Phase;
            dst.Winner = Winner;
            dst.Break = Break;
            dst.FirstHit = FirstHit;
            dst.RailAfterHit = RailAfterHit;
            dst.UpMask = UpMask;
            dst.Revision = Revision;
            dst.Note = Note;
        }

        /// <summary>第 i 个袋的位置和吞球半径。</summary>
        public static void Pocket(int index, out float x, out float y, out float capture)
        {
            switch (index)
            {
                case 1:
                    x = Width;
                    y = 0f;
                    capture = 34f;
                    return;
                case 2:
                    x = 0f;
                    y = Height;
                    capture = 34f;
                    return;
                case 3:
                    x = Width;
                    y = Height;
                    capture = 34f;
                    return;
                case 4:
                    x = Width * 0.5f;
                    y = 0f;
                    capture = 30f;
                    return;
                case 5:
                    x = Width * 0.5f;
                    y = Height;
                    capture = 30f;
                    return;
                default:
                    x = 0f;
                    y = 0f;
                    capture = 34f;
                    return;
            }
        }
    }
}
