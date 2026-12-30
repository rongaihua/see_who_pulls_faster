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

        /// <summary>解析关卡文本。重复调用会重读。按行扫，不拆整份行数组。</summary>
        public static void Load(string text)
        {
            var list = new List<WanLevel>();
            WanLevel cur = null;
            if (!string.IsNullOrEmpty(text))
            {
                var i = 0;
                var len = text.Length;
                while (i < len)
                {
                    var lineStart = i;
                    while (i < len && text[i] != '\n')
                    {
                        i++;
                    }

                    var lineEnd = i;
                    if (lineEnd > lineStart && text[lineEnd - 1] == '\r')
                    {
                        lineEnd--;
                    }

                    ParseLine(text, lineStart, lineEnd, list, ref cur);
                    if (i < len)
                    {
                        i++;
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

        private static void ParseLine(string text, int start, int end, List<WanLevel> list, ref WanLevel cur)
        {
            while (start < end && IsSpace(text[start]))
            {
                start++;
            }

            while (end > start && IsSpace(text[end - 1]))
            {
                end--;
            }

            if (start >= end || text[start] == '#')
            {
                return;
            }

            var cursor = start;
            if (!NextToken(text, ref cursor, end, out var kindStart, out var kindEnd))
            {
                return;
            }

            var kindLen = kindEnd - kindStart;
            if (kindLen == 1 && text[kindStart] == 'L')
            {
                if (!ReadInt(text, ref cursor, end, out var stage)
                    || !NextToken(text, ref cursor, end, out var idStart, out var idEnd)
                    || !ReadInt(text, ref cursor, end, out var width)
                    || !ReadInt(text, ref cursor, end, out var height)
                    || !ReadInt(text, ref cursor, end, out var hard)
                    || !ReadInt(text, ref cursor, end, out var time)
                    || !ReadInt(text, ref cursor, end, out var hearts))
                {
                    return;
                }

                cur = new WanLevel
                {
                    Stage = stage,
                    LevelId = text.Substring(idStart, idEnd - idStart),
                    Width = width,
                    Height = height,
                    Hard = hard,
                    TimeLimit = time,
                    Hearts = hearts
                };
                list.Add(cur);
                return;
            }

            if (cur == null)
            {
                return;
            }

            if (kindLen == 1 && text[kindStart] == 'S')
            {
                var count = CountTokens(text, cursor, end);
                var pts = new int[count * 2];
                var n = 0;
                while (NextToken(text, ref cursor, end, out var tokStart, out var tokEnd))
                {
                    var comma = IndexOf(text, tokStart, tokEnd, ',');
                    if (comma < 0)
                    {
                        continue;
                    }

                    pts[n++] = ParseInt(text, tokStart, comma);
                    pts[n++] = ParseInt(text, comma + 1, tokEnd);
                }

                if (n == pts.Length)
                {
                    cur.Snakes.Add(pts);
                }
                else if (n > 0)
                {
                    var slim = new int[n];
                    for (var p = 0; p < n; p++)
                    {
                        slim[p] = pts[p];
                    }

                    cur.Snakes.Add(slim);
                }

                return;
            }

            if (kindLen == 1 && text[kindStart] == 'K')
            {
                if (ReadInt(text, ref cursor, end, out var index) && ReadInt(text, ref cursor, end, out var need))
                {
                    cur.BlockIndex.Add(index);
                    cur.BlockNeed.Add(need);
                }

                return;
            }

            if (kindLen == 1 && text[kindStart] == 'H')
            {
                if (ReadInt(text, ref cursor, end, out var hole))
                {
                    cur.Holes.Add(hole);
                }

                return;
            }

            if (kindLen == 1 && text[kindStart] == 'G')
            {
                if (ReadInt(text, ref cursor, end, out var giant))
                {
                    cur.Giants.Add(giant);
                }

                return;
            }

            if (kindLen == 1 && text[kindStart] == 'P')
            {
                if (!ReadInt(text, ref cursor, end, out var need))
                {
                    return;
                }

                cur.PipeNeed.Add(need);
                var count = CountTokens(text, cursor, end);
                var cells = new int[count];
                var n = 0;
                while (ReadInt(text, ref cursor, end, out var cell))
                {
                    if (n < cells.Length)
                    {
                        cells[n] = cell;
                    }

                    n++;
                }

                cur.Pipes.Add(cells);
                return;
            }

            if (kindLen == 1 && text[kindStart] == 'T')
            {
                if (ReadInt(text, ref cursor, end, out var a) && ReadInt(text, ref cursor, end, out var b))
                {
                    cur.PortalA.Add(a);
                    cur.PortalB.Add(b);
                }
            }
        }

        private static bool NextToken(string text, ref int cursor, int end, out int start, out int stop)
        {
            while (cursor < end && IsSpace(text[cursor]))
            {
                cursor++;
            }

            start = cursor;
            if (cursor >= end)
            {
                stop = cursor;
                return false;
            }

            while (cursor < end && !IsSpace(text[cursor]))
            {
                cursor++;
            }

            stop = cursor;
            return stop > start;
        }

        private static int CountTokens(string text, int cursor, int end)
        {
            var count = 0;
            while (NextToken(text, ref cursor, end, out _, out _))
            {
                count++;
            }

            return count;
        }

        private static bool ReadInt(string text, ref int cursor, int end, out int value)
        {
            if (!NextToken(text, ref cursor, end, out var start, out var stop))
            {
                value = 0;
                return false;
            }

            value = ParseInt(text, start, stop);
            return true;
        }

        private static int ParseInt(string text, int start, int end)
        {
            var i = start;
            var sign = 1;
            if (i < end && text[i] == '-')
            {
                sign = -1;
                i++;
            }

            var n = 0;
            for (; i < end; i++)
            {
                var c = text[i];
                if (c < '0' || c > '9')
                {
                    break;
                }

                n = n * 10 + (c - '0');
            }

            return n * sign;
        }

        private static int IndexOf(string text, int start, int end, char c)
        {
            for (var i = start; i < end; i++)
            {
                if (text[i] == c)
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool IsSpace(char c)
        {
            return c == ' ' || c == '\t';
        }
    }
}
