//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》关卡二进制包
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Tzxc.Common
{
        /// <summary>
        /// 关卡包：4 字节头 "TZXC" + 调色板 + 全部关卡。
        /// </summary>
    public sealed class TzxcPack
    {
        /// <summary>调色板，每 3 字节一个 RGB</summary>
        public byte[] PaletteRgb;

        /// <summary>关卡列表，按关号排序</summary>
        public readonly List<TzxcLevel> Levels = new List<TzxcLevel>();

        /// <summary>按关号查</summary>
        public readonly Dictionary<int, TzxcLevel> ByNumber = new Dictionary<int, TzxcLevel>();

        /// <summary>调色板颜色数</summary>
        public int ColorCount => PaletteRgb.Length / 3;

        /// <summary>
        /// 读一个关卡包。
        /// </summary>
        /// <param name="data">包内容</param>
        /// <param name="error">失败原因</param>
        /// <returns>关卡包，失败返回空</returns>
        public static TzxcPack Parse(byte[] data, out string error)
        {
            error = null;
            if (data == null || data.Length < 6)
            {
                error = "关卡包为空";
                return null;
            }

            try
            {
                using (var stream = new MemoryStream(data, false))
                using (var reader = new BinaryReader(stream, Encoding.UTF8))
                {
                    var magic = reader.ReadBytes(4);
                    if (magic.Length != 4 || magic[0] != 'T' || magic[1] != 'Z' || magic[2] != 'X' || magic[3] != 'C')
                    {
                        error = "关卡包头不对";
                        return null;
                    }

                    var version = reader.ReadByte();
                    if (version != 1)
                    {
                        error = "关卡包版本不支持：" + version;
                        return null;
                    }

                    var pack = new TzxcPack();
                    var paletteCount = reader.ReadByte();
                    pack.PaletteRgb = reader.ReadBytes(paletteCount * 3);
                    if (pack.PaletteRgb.Length != paletteCount * 3)
                    {
                        error = "调色板数据不完整";
                        return null;
                    }

                    var levelCount = reader.ReadUInt16();
                    for (var i = 0; i < levelCount; i++)
                    {
                        var level = ReadLevel(reader);
                        pack.Levels.Add(level);
                        pack.ByNumber[level.Number] = level;
                    }

                    return pack;
                }
            }
            catch (Exception exception)
            {
                error = "读关卡包出错：" + exception.Message;
                return null;
            }
        }

        /// <summary>
        /// 读一关的格子和每列盒子。flags 最低位是问号，次位表示特殊盒。
        /// </summary>
        private static TzxcLevel ReadLevel(BinaryReader reader)
        {
            var level = new TzxcLevel();
            level.Number = reader.ReadUInt16();
            level.Width = reader.ReadByte();
            level.Height = reader.ReadByte();
            level.Cells = reader.ReadBytes(level.Width * level.Height);
            if (level.Cells.Length != level.Width * level.Height)
            {
                throw new InvalidDataException("level " + level.Number + " cells");
            }

            var columnCount = reader.ReadByte();
            level.Columns = new TzxcBoxDef[columnCount][];
            for (var c = 0; c < columnCount; c++)
            {
                var boxCount = reader.ReadByte();
                var boxes = new TzxcBoxDef[boxCount];
                for (var b = 0; b < boxCount; b++)
                {
                    var color = reader.ReadByte();
                    var capacity = reader.ReadByte();
                    var flags = reader.ReadByte();
                    var linkGroup = reader.ReadByte();
                    boxes[b] = new TzxcBoxDef
                    {
                        Color = color,
                        Capacity = capacity,
                        Hidden = (flags & 1) != 0,
                        Normal = (flags & 2) == 0,
                        LinkGroup = linkGroup
                    };
                }

                level.Columns[c] = boxes;
            }

            level.TotalBricks = level.CountBricks();
            return level;
        }
    }
}
