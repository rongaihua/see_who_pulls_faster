//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》关卡的纯数据模型（不依赖 Unity）
//---------------------------------------------------------------------------------------

using System.Collections.Generic;

namespace Tzxc.Common
{
    /// <summary>
    /// 网格坐标，y=0 在顶部。
    /// </summary>
    public struct TzxcGridPoint
    {
        public int X;
        public int Y;

        /// <summary>网格坐标。y=0 在顶部。</summary>
        public TzxcGridPoint(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>
    /// 关卡里一列盒子的定义。
    /// </summary>
    public struct TzxcBoxDef
    {
        /// <summary>颜色索引</summary>
        public byte Color;

        /// <summary>这只盒子能消掉的像素数</summary>
        public byte Capacity;

        /// <summary>在队列里是否先显示成问号</summary>
        public bool Hidden;

        /// <summary>是否普通盒子（false = 锁/隧道等特殊盒子）</summary>
        public bool Normal;

        /// <summary>联动组，0 表示不联动</summary>
        public byte LinkGroup;
    }

    /// <summary>
    /// 一关的完整数据。
    /// </summary>
    public sealed class TzxcLevel
    {
        /// <summary>关号</summary>
        public int Number;

        /// <summary>宽（格）</summary>
        public int Width;

        /// <summary>高（格）</summary>
        public int Height;

        /// <summary>从左到右、从上到下的颜色，255 表示空</summary>
        public byte[] Cells;

        /// <summary>底部盒子队列，按列分</summary>
        public TzxcBoxDef[][] Columns;

        /// <summary>总像素数</summary>
        public int TotalBricks;

        /// <summary>
        /// 取索引。
        /// </summary>
        public int Index(int x, int y)
        {
            return y * Width + x;
        }

        /// <summary>
        /// 是否在盘面内。
        /// </summary>
        public bool InBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height;
        }

        /// <summary>
        /// 取颜色，越界或空返回 255。
        /// </summary>
        public byte ColorAt(int x, int y)
        {
            return InBounds(x, y) ? Cells[Index(x, y)] : (byte)255;
        }

        /// <summary>
        /// 统计实际像素数。
        /// </summary>
        public int CountBricks()
        {
            var count = 0;
            for (var i = 0; i < Cells.Length; i++)
            {
                if (Cells[i] != 255)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>
    /// 一只蚂蚁这一趟的目标。
    /// </summary>
    public sealed class TzxcTarget
    {
        /// <summary>目标格</summary>
        public TzxcGridPoint Cell;

        /// <summary>从底边哪一列进入</summary>
        public int EntryX;

        /// <summary>从入口到目标的格子路径（含目标）</summary>
        public List<TzxcGridPoint> Path;
    }

    /// <summary>
    /// 自动打关结果，给离线自检用。
    /// </summary>
    public sealed class TzxcSimResult
    {
        public bool Won;
        public int Steps;
        public int Vacuums;
        public int Remaining;
    }
}
