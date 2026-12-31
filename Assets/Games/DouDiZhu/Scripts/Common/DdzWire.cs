//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 局域网一局的包。手牌只发给本人，公开的是叫分、上一手、这一轮各家亮出的牌和张数
//---

using System.Text;

namespace DouDiZhu.Common
{

    /// <summary>界面和网上共用的一局快照。别人的手牌不在这里。</summary>
    public sealed class DdzSnapshot
    {

        /// <summary>第几次发牌。</summary>
        public int Epoch;

        /// <summary>叫分、出牌或结束。</summary>
        public int Phase;

        /// <summary>轮到谁。</summary>
        public int Turn;

        /// <summary>地主。没有是 -1。</summary>
        public int Landlord = -1;

        /// <summary>叫到的分。</summary>
        public int Bid;

        /// <summary>谁叫的。没有是 -1。</summary>
        public int BidSeat = -1;

        /// <summary>底牌已经翻开。</summary>
        public bool BottomOpen;

        /// <summary>三张底牌。没翻开时是 0。</summary>
        public readonly int[] Bottom = new int[3];

        /// <summary>上一手是谁。没有是 -1。</summary>
        public int LastSeat = -1;

        /// <summary>上一手张数。0 是先出。</summary>
        public int LastCount;

        /// <summary>上一手的牌。</summary>
        public readonly int[] Last = new int[20];

        /// <summary>这一轮这一家说过不出。</summary>
        public readonly bool[] ShownPass = new bool[3];

        /// <summary>这一轮这一家亮出几张。不出或还没动是 0。</summary>
        public readonly int[] ShownCount = new int[3];

        /// <summary>这一轮各家亮出的牌。</summary>
        public readonly int[][] Shown = { new int[20], new int[20], new int[20] };

        /// <summary>打出的炸弹数。</summary>
        public int Bombs;

        /// <summary>1 地主胜，2 农民胜。</summary>
        public int Winner;

        /// <summary>1 春天，2 反春天。</summary>
        public int Spring;

        /// <summary>已经有几轮全都不叫。</summary>
        public int Redeals;

        /// <summary>三家各剩几张。</summary>
        public readonly int[] HandCount = new int[3];

        /// <summary>这一局三家的得分。</summary>
        public readonly int[] Delta = new int[3];

        /// <summary>每个点数已经打出几张。</summary>
        public readonly int[] Seen = new int[DdzCard.Ranks];

        /// <summary>自己的座位。</summary>
        public int MySeat;

        /// <summary>自己有几张牌。</summary>
        public int MineCount;

        /// <summary>自己的牌。</summary>
        public readonly int[] Mine = new int[20];

        /// <summary>三个名字。不进公开包，房间包另发。</summary>
        public readonly string[] Names = new string[3];

        /// <summary>三家的头像编号。不进公开包，房间包另发。</summary>
        public readonly int[] Face = new int[3];

        /// <summary>界面上的一句提示。</summary>
        public string Note;
    }

    /// <summary>
    /// 包类型从 10 起。正文不超过局域网那一截的上限。
    /// 公开包不带别人的手牌。
    /// </summary>
    public static class DdzWire
    {

        /// <summary>加入，正文是名字。</summary>
        public const byte Join = 10;

        /// <summary>三个座位的名字和是不是电脑。</summary>
        public const byte Roster = 11;

        /// <summary>只发给一个人的手牌。</summary>
        public const byte Hand = 12;

        /// <summary>叫分、出牌或不出来。</summary>
        public const byte Act = 13;

        /// <summary>公开局面。</summary>
        public const byte View = 14;

        /// <summary>这一手被拒绝。</summary>
        public const byte Reject = 15;

        /// <summary>你的座位号。</summary>
        public const byte Seat = 16;

        /// <summary>房主监听的端口。</summary>
        public const int Port = 29100;

        /// <summary>叫分。</summary>
        public const byte ActBid = 1;

        /// <summary>出牌。</summary>
        public const byte ActPlay = 2;

        /// <summary>不出。</summary>
        public const byte ActPass = 3;

        /// <summary>座位还空着。</summary>
        public const int SeatEmpty = 0;

        /// <summary>真人。</summary>
        public const int SeatHuman = 1;

        /// <summary>电脑。</summary>
        public const int SeatAi = 2;

        /// <summary>把公开局面写入 dest。返回字节数。</summary>
        public static int WriteView(DdzSnapshot snap, byte[] dest)
        {
            var i = 0;
            dest[i++] = (byte)snap.Epoch;
            dest[i++] = (byte)snap.Phase;
            dest[i++] = (byte)snap.Turn;
            dest[i++] = (byte)(snap.Landlord + 1);
            dest[i++] = (byte)snap.Bid;
            dest[i++] = (byte)(snap.BidSeat + 1);
            dest[i++] = (byte)(snap.BottomOpen ? 1 : 0);
            for (var b = 0; b < 3; b++)
            {
                dest[i++] = snap.BottomOpen ? (byte)snap.Bottom[b] : (byte)0;
            }

            dest[i++] = (byte)(snap.LastSeat + 1);
            dest[i++] = (byte)snap.LastCount;
            for (var c = 0; c < snap.LastCount; c++)
            {
                dest[i++] = (byte)snap.Last[c];
            }

            for (var s = 0; s < 3; s++)
            {
                dest[i++] = snap.ShownPass[s] ? (byte)255 : (byte)snap.ShownCount[s];
                for (var c = 0; c < snap.ShownCount[s]; c++)
                {
                    dest[i++] = (byte)snap.Shown[s][c];
                }
            }

            dest[i++] = (byte)snap.Bombs;
            dest[i++] = (byte)snap.Winner;
            dest[i++] = (byte)snap.Spring;
            dest[i++] = (byte)snap.Redeals;
            for (var s = 0; s < 3; s++)
            {
                dest[i++] = (byte)snap.HandCount[s];
            }

            for (var s = 0; s < 3; s++)
            {
                var value = snap.Delta[s];
                if (value > 32767)
                {
                    value = 32767;
                }

                if (value < -32768)
                {
                    value = -32768;
                }

                dest[i++] = (byte)value;
                dest[i++] = (byte)(value >> 8);
            }

            for (var r = 0; r < DdzCard.Ranks; r++)
            {
                dest[i++] = (byte)snap.Seen[r];
            }

            return i;
        }

        /// <summary>从正文还原公开局面。不改自己的手牌、名字和提示。</summary>
        public static bool ReadView(byte[] body, int len, DdzSnapshot snap)
        {
            if (body == null || len < 16)
            {
                return false;
            }

            var i = 0;
            snap.Epoch = body[i++];
            snap.Phase = body[i++];
            snap.Turn = body[i++];
            snap.Landlord = body[i++] - 1;
            snap.Bid = body[i++];
            snap.BidSeat = body[i++] - 1;
            snap.BottomOpen = body[i++] != 0;
            for (var b = 0; b < 3; b++)
            {
                snap.Bottom[b] = body[i++];
            }

            snap.LastSeat = body[i++] - 1;
            snap.LastCount = body[i++];
            if (snap.LastCount > 20 || i + snap.LastCount + 4 + 3 + 6 + DdzCard.Ranks > len)
            {
                return false;
            }

            for (var c = 0; c < snap.LastCount; c++)
            {
                snap.Last[c] = body[i++];
            }

            for (var s = 0; s < 3; s++)
            {
                if (i >= len)
                {
                    return false;
                }

                var mark = body[i++];
                snap.ShownPass[s] = mark == 255;
                snap.ShownCount[s] = snap.ShownPass[s] ? 0 : mark;
                if (snap.ShownCount[s] > 20 || i + snap.ShownCount[s] > len)
                {
                    return false;
                }

                for (var c = 0; c < snap.ShownCount[s]; c++)
                {
                    snap.Shown[s][c] = body[i++];
                }
            }

            if (i + 4 + 3 + 6 + DdzCard.Ranks > len)
            {
                return false;
            }

            snap.Bombs = body[i++];
            snap.Winner = body[i++];
            snap.Spring = body[i++];
            snap.Redeals = body[i++];
            for (var s = 0; s < 3; s++)
            {
                snap.HandCount[s] = body[i++];
            }

            for (var s = 0; s < 3; s++)
            {
                var raw = body[i] | (body[i + 1] << 8);
                i += 2;
                snap.Delta[s] = (short)raw;
            }

            for (var r = 0; r < DdzCard.Ranks; r++)
            {
                snap.Seen[r] = body[i++];
            }

            return true;
        }

        /// <summary>手牌包。</summary>
        public static int WriteHand(int epoch, int seat, int[] cards, int count, byte[] dest)
        {
            dest[0] = (byte)epoch;
            dest[1] = (byte)seat;
            dest[2] = (byte)count;
            for (var i = 0; i < count; i++)
            {
                dest[3 + i] = (byte)cards[i];
            }

            return 3 + count;
        }

        /// <summary>解开手牌。牌抄进 cards。</summary>
        public static bool ReadHand(byte[] body, int len, out int epoch, out int seat, int[] cards, out int count)
        {
            epoch = 0;
            seat = 0;
            count = 0;
            if (body == null || len < 3)
            {
                return false;
            }

            epoch = body[0];
            seat = body[1];
            count = body[2];
            if (count > 20 || len < 3 + count)
            {
                return false;
            }

            for (var i = 0; i < count; i++)
            {
                cards[i] = body[3 + i];
            }

            return true;
        }

        /// <summary>叫分、出牌或不出。</summary>
        public static int WriteAct(int epoch, byte kind, int value, int[] cards, byte[] dest)
        {
            dest[0] = (byte)epoch;
            dest[1] = kind;
            dest[2] = (byte)value;
            var n = kind == ActPlay ? value : 0;
            for (var i = 0; i < n; i++)
            {
                dest[3 + i] = (byte)cards[i];
            }

            return 3 + n;
        }

        /// <summary>解开操作。出牌时 value 是张数。</summary>
        public static bool ReadAct(byte[] body, int len, out int epoch, out int kind, out int value, int[] cards)
        {
            epoch = 0;
            kind = 0;
            value = 0;
            if (body == null || len < 3)
            {
                return false;
            }

            epoch = body[0];
            kind = body[1];
            value = body[2];
            if (kind != ActPlay)
            {
                return true;
            }

            if (value > 20 || len < 3 + value)
            {
                return false;
            }

            for (var i = 0; i < value; i++)
            {
                cards[i] = body[3 + i];
            }

            return true;
        }

        /// <summary>头像编号，再跟名字。名字最多八个字。</summary>
        public static int WriteJoin(string name, int face, byte[] dest)
        {
            var raw = Clip(name);
            dest[0] = (byte)ClipFace(face);
            dest[1] = (byte)raw.Length;
            for (var i = 0; i < raw.Length; i++)
            {
                dest[2 + i] = raw[i];
            }

            return 2 + raw.Length;
        }

        /// <summary>解开名字和头像。</summary>
        public static bool ReadJoin(byte[] body, int len, out string name, out int face)
        {
            name = "";
            face = 0;
            if (body == null || len < 2 || len < 2 + body[1])
            {
                return false;
            }

            face = ClipFace(body[0]);
            name = Encoding.UTF8.GetString(body, 2, body[1]);
            return true;
        }

        /// <summary>三个座位。kind 是空位、真人或电脑，后面是头像和名字。</summary>
        public static int WriteRoster(int[] kind, int[] face, string[] names, byte[] dest)
        {
            dest[0] = 3;
            var i = 1;
            for (var seat = 0; seat < 3; seat++)
            {
                var raw = Clip(names[seat]);
                dest[i++] = (byte)kind[seat];
                dest[i++] = (byte)ClipFace(face != null ? face[seat] : 0);
                dest[i++] = (byte)raw.Length;
                for (var c = 0; c < raw.Length; c++)
                {
                    dest[i++] = raw[c];
                }
            }

            return i;
        }

        /// <summary>解开三个座位。</summary>
        public static bool ReadRoster(byte[] body, int len, int[] kind, int[] face, string[] names)
        {
            if (body == null || len < 1 || body[0] != 3)
            {
                return false;
            }

            var i = 1;
            for (var seat = 0; seat < 3; seat++)
            {
                if (i + 3 > len)
                {
                    return false;
                }

                kind[seat] = body[i++];
                var id = ClipFace(body[i++]);
                if (face != null)
                {
                    face[seat] = id;
                }

                var n = body[i++];
                if (i + n > len)
                {
                    return false;
                }

                names[seat] = Encoding.UTF8.GetString(body, i, n);
                i += n;
            }

            return true;
        }

        private static int ClipFace(int face)
        {
            if (face < 0 || face > 15)
            {
                return 0;
            }

            return face;
        }

        private static byte[] Clip(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                name = "玩家";
            }

            if (name.Length > 8)
            {
                name = name.Substring(0, 8);
            }

            return Encoding.UTF8.GetBytes(name);
        }
    }
}
