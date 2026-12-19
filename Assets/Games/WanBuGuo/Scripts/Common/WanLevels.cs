//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 读玩不过你啊的关卡文本。只收缓存和远程包里实际有棋盘的关
//---

using System.Collections.Generic;

namespace WanBuGuo.Common
{

    /// <summary>全部可玩关卡。文本在打开时解析一次。</summary>
    public static class WanLevels
    {

        private static WanLevel[] sLevels;

        /// <summary>关卡数量。Load 之后才有。</summary>
        public static int Count => sLevels == null ? 0 : sLevels.Length;

        /// <summary>解析关卡文本。重复调用会重读。</summary>
        public static void Load(string text)
        {
            var list = new List<WanLevel>();
            WanLevel cur = null;
            if (!string.IsNullOrEmpty(text))
            {
                var lines = text.Split('\n');
                for (var i = 0; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    if (line.Length == 0 || line[0] == '#')
                    {
                        continue;
                    }

                    var parts = line.Split(' ');
                    if (parts[0] == "L" && parts.Length >= 8)
                    {
                        cur = new WanLevel
                        {
                            Stage = int.Parse(parts[1]),
                            LevelId = parts[2],
                            Width = int.Parse(parts[3]),
                            Height = int.Parse(parts[4]),
                            Hard = int.Parse(parts[5]),
                            TimeLimit = int.Parse(parts[6]),
                            Hearts = int.Parse(parts[7])
                        };
                        list.Add(cur);
                    }
                    else if (cur == null)
                    {
                        continue;
                    }
                    else if (parts[0] == "S")
                    {
                        var pts = new int[(parts.Length - 1) * 2];
                        var n = 0;
                        for (var p = 1; p < parts.Length; p++)
                        {
                            var xy = parts[p].Split(',');
                            pts[n++] = int.Parse(xy[0]);
                            pts[n++] = int.Parse(xy[1]);
                        }

                        cur.Snakes.Add(pts);
                    }
                    else if (parts[0] == "K" && parts.Length >= 3)
                    {
                        cur.BlockIndex.Add(int.Parse(parts[1]));
                        cur.BlockNeed.Add(int.Parse(parts[2]));
                    }
                    else if (parts[0] == "H" && parts.Length >= 2)
                    {
                        cur.Holes.Add(int.Parse(parts[1]));
                    }
                    else if (parts[0] == "G" && parts.Length >= 2)
                    {
                        cur.Giants.Add(int.Parse(parts[1]));
                    }
                    else if (parts[0] == "P" && parts.Length >= 3)
                    {
                        cur.PipeNeed.Add(int.Parse(parts[1]));
                        var cells = new int[parts.Length - 2];
                        for (var p = 2; p < parts.Length; p++)
                        {
                            cells[p - 2] = int.Parse(parts[p]);
                        }

                        cur.Pipes.Add(cells);
                    }
                    else if (parts[0] == "T" && parts.Length >= 3)
                    {
                        cur.PortalA.Add(int.Parse(parts[1]));
                        cur.PortalB.Add(int.Parse(parts[2]));
                    }
                }
            }

            sLevels = list.ToArray();
        }

        /// <summary>按下标取一关。</summary>
        public static WanLevel Get(int index)
        {
            return sLevels[index];
        }
    }
}
