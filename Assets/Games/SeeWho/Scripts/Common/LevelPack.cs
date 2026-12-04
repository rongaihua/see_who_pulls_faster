//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-17
// Desc: 关卡二进制包：一个文件装 2000 关，带 id -> (offset, length) 索引
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using SeeWho.Common.Balls;

namespace SeeWho.Common
{
    /// <summary>
    /// 关卡二进制包。格式和 <c>Tools/SeeWho/ArtExtract/export_levels.py</c> 里的 <c>pack_level</c> 一一对应，
    /// 全部小端：
    /// <code>
    /// 文件头 12 字节：magic "SWLV" + 版本 u8 + 标志 u8 + 保留 u16 + 关卡数 u32
    /// 索引：每关 12 字节（id u32 / offset u32 / length u32）
    /// 关卡数据：u8 width/height/colorCount/columns/visible/bgStyle
    ///           u16 deckCount/refillCount/pathCount/roadId
    ///           i8 cells[] / u8 roadCells[] / u8 deck[] / u8 refill[] / u16 roadPath[]
    /// </code>
    /// 读法：<see cref="Parse"/> 一次，之后 <see cref="TryDecode"/> 按关号取。
    /// </summary>
    public sealed class LevelPack
    {
        /// <summary>
        /// 文件头长度
        /// </summary>
        private const int HeaderSize = 12;

        /// <summary>
        /// 索引里每一项的长度
        /// </summary>
        private const int EntrySize = 12;

        /// <summary>
        /// 一关固定头的长度（u8*6 + u16*4）
        /// </summary>
        private const int LevelHeaderSize = 14;

        /// <summary>
        /// 整个包的数据
        /// </summary>
        private readonly byte[] mData;

        /// <summary>
        /// 关卡 id 到数据块的索引
        /// </summary>
        private readonly Dictionary<int, Entry> mIndex = new Dictionary<int, Entry>();

        /// <summary>
        /// 一关在包里的位置
        /// </summary>
        private struct Entry
        {
            /// <summary>起始偏移</summary>
            public int Offset;

            /// <summary>数据长度</summary>
            public int Length;
        }

        /// <summary>
        /// 包里一共几关
        /// </summary>
        public int Count => mIndex.Count;

        /// <summary>
        /// 包里的第一个 / 最后一个关卡 id
        /// </summary>
        public int FirstId { get; private set; }

        /// <summary>
        /// 包里最后一个关卡 id
        /// </summary>
        public int LastId { get; private set; }

        /// <summary>
        /// 造一个包
        /// </summary>
        /// <param name="data">文件内容</param>
        private LevelPack(byte[] data)
        {
            mData = data;
        }

        /// <summary>
        /// 解析文件头和索引
        /// </summary>
        /// <param name="data">文件内容</param>
        /// <param name="error">解析失败的原因</param>
        /// <returns>关卡包，失败返回空</returns>
        public static LevelPack Parse(byte[] data, out string error)
        {
            error = null;

            if (data == null || data.Length < HeaderSize)
            {
                error = "关卡包太短";
                return null;
            }

            if (data[0] != 'S' || data[1] != 'W' || data[2] != 'L' || data[3] != 'V')
            {
                error = "关卡包标记不对";
                return null;
            }

            if (data[4] != 1)
            {
                error = "关卡包版本不支持：" + data[4];
                return null;
            }

            var count = (int)ReadU32(data, 8);
            if (count <= 0 || count > 100000 || HeaderSize + EntrySize * count > data.Length)
            {
                error = "关卡包数量不对：" + count;
                return null;
            }

            var pack = new LevelPack(data);
            for (var i = 0; i < count; i++)
            {
                var at = HeaderSize + EntrySize * i;
                var id = (int)ReadU32(data, at);
                var offset = (int)ReadU32(data, at + 4);
                var length = (int)ReadU32(data, at + 8);

                if (offset < HeaderSize + EntrySize * count || length <= 0 || offset + length > data.Length)
                {
                    error = "关卡 " + id + " 的索引越界";
                    return null;
                }

                pack.mIndex[id] = new Entry { Offset = offset, Length = length };
                if (pack.FirstId == 0 || id < pack.FirstId)
                {
                    pack.FirstId = id;
                }

                if (id > pack.LastId)
                {
                    pack.LastId = id;
                }
            }

            return pack;
        }

        /// <summary>
        /// 按关卡 id 解出一关
        /// </summary>
        /// <param name="id">原作 id（1000 + 界面关号）</param>
        /// <param name="level">解出来的关卡</param>
        /// <returns>解出来了返回 true</returns>
        public bool TryDecode(int id, out BallLevel level)
        {
            level = null;

            if (!mIndex.TryGetValue(id, out var entry))
            {
                return false;
            }

            var data = mData;
            var at = entry.Offset;
            var end = entry.Offset + entry.Length;
            if (at + LevelHeaderSize > end)
            {
                return false;
            }

            var width = data[at];
            var height = data[at + 1];
            var colorCount = data[at + 2];
            var columns = data[at + 3];
            var visible = data[at + 4];
            var bgStyle = data[at + 5];
            var deckCount = ReadU16(data, at + 6);
            var refillCount = ReadU16(data, at + 8);
            var pathCount = ReadU16(data, at + 10);
            var roadId = ReadU16(data, at + 12);
            at += LevelHeaderSize;

            var cellCount = width * height;
            if (width < 1 || height < 1 || cellCount > 64 * 64)
            {
                return false;
            }

            var need = cellCount * 2 + deckCount * 2 + refillCount + pathCount * 4;
            if (at + need > end)
            {
                return false;
            }

            var cells = new int[cellCount];
            for (var i = 0; i < cellCount; i++)
            {
                cells[i] = (sbyte)data[at + i];
            }

            at += cellCount;

            var road = new int[cellCount];
            for (var i = 0; i < cellCount; i++)
            {
                road[i] = data[at + i];
            }

            at += cellCount;

            var deck = new BusCard[deckCount];
            for (var i = 0; i < deckCount; i++)
            {
                deck[i] = new BusCard(data[at], data[at + 1]);
                at += 2;
            }

            var refill = new int[refillCount];
            for (var i = 0; i < refillCount; i++)
            {
                refill[i] = data[at + i];
            }

            at += refillCount;

            var path = new RoadPoint[pathCount];
            for (var i = 0; i < pathCount; i++)
            {
                var x = ReadU16(data, at) / 100f;
                var y = ReadU16(data, at + 2) / 100f;
                path[i] = new RoadPoint(x, y);
                at += 4;
            }

            level = new BallLevel
            {
                Id = "real-" + id,
                RoadId = roadId,
                BgStyle = bgStyle <= 5 ? bgStyle : 0,
                Width = width,
                Height = height,
                ColorCount = Math.Max(1, (int)colorCount),
                Columns = Math.Max(1, (int)columns),
                Visible = Math.Max(1, (int)visible),
                Cells = cells,
                Refill = refill,
                Deck = deck,
                RoadCells = road,
                RoadPath = path,
            };

            return true;
        }

        /// <summary>
        /// 读一个小端 u16
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="at">位置</param>
        /// <returns>值</returns>
        private static ushort ReadU16(byte[] data, int at)
        {
            return (ushort)(data[at] | (data[at + 1] << 8));
        }

        /// <summary>
        /// 读一个小端 u32
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="at">位置</param>
        /// <returns>值</returns>
        private static uint ReadU32(byte[] data, int at)
        {
            return (uint)(data[at] | (data[at + 1] << 8) | (data[at + 2] << 16) | (data[at + 3] << 24));
        }
    }
}
