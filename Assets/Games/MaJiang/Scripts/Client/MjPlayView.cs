//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 横屏牌桌。自己在下，对家在上，左右两家并成两列，河牌在中间
//---

using MaJiang.Common;
using UnityEngine;
using UnityEngine.Events;

namespace MaJiang.Client
{

    /// <summary>把一桌画出来。逻辑座位不转，自己永远在下面。</summary>
    public sealed class MjPlayView
    {

        private Transform mBoard;

        private UnityAction mLeave;

        private UnityAction mAgain;

        private UnityAction<byte> mDiscard;

        private UnityAction<byte, byte> mAct;

        private readonly byte[] mTiles = new byte[MjTile.DealerCount];

        private readonly string[] mActTitle = new string[16];

        private readonly Color[] mActColor = new Color[16];

        private readonly byte[] mActId = new byte[16];

        private readonly byte[] mActTile = new byte[16];

        private int mActN;

        /// <summary>离开、再来、弃牌、吃碰杠胡过。弃牌参数是牌，动作参数是动作和牌。</summary>
        public void Bind(UnityAction leave, UnityAction again, UnityAction<byte> discard, UnityAction<byte, byte> act)
        {
            mLeave = leave;
            mAgain = again;
            mDiscard = discard;
            mAct = act;
        }

        /// <summary>按当前局面重画。自己在下方，对家在上，下家在右，上家在左。</summary>
        public void Draw(Transform root, Sprite sprite, Font font, MjLook look, bool busy, string note, bool allowAgain)
        {
            if (mBoard != null)
            {
                Object.Destroy(mBoard.gameObject);
            }

            var boardGo = new GameObject("Board", typeof(RectTransform));
            boardGo.transform.SetParent(root, false);
            mBoard = boardGo.transform;
            MjUi.Stretch((RectTransform)mBoard);
            var felt = MjUi.Block(mBoard, sprite, MjUi.Felt);
            MjUi.Stretch(felt.rectTransform);

            var info = MjUi.Label(mBoard, font, Head(look, note), 30);
            MjUi.Place(info.rectTransform, -80f, 500f, 1280f, 52f);
            var leave = MjUi.Button(mBoard, sprite, font, "返回", 42, new Color(0.2f, 0.32f, 0.24f), mLeave);
            MjUi.Place(leave.GetComponent<RectTransform>(), 780f, 490f, 255f, 84f);

            DrawSeat(sprite, font, look, Seat(look, 2), 0f, 355f, true);
            DrawSide(sprite, font, look, Seat(look, 3), -920f, 50f);
            DrawSide(sprite, font, look, Seat(look, 1), 920f, 50f);
            DrawRivers(sprite, font, look);
            DrawMelds(sprite, font, look, look.Self, -800f, -300f, true);
            DrawHand(sprite, font, look, busy);
            DrawActions(sprite, font, look, busy, allowAgain);
        }

        private void DrawSeat(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var name = MjUi.Label(mBoard, font, Who(look, seat), 30);
            MjUi.Place(name.rectTransform, x, y + 82f, 480f, 44f);
            DrawMelds(sprite, font, look, seat, x - 420f, y - 90f, horizontal);
            if (look.ShowOpen)
            {
                DrawOpen(sprite, font, look, seat, x, y, true);
                return;
            }

            var n = look.HandCount[seat];
            var width = 66f;
            var start = x - (n - 1) * width * 0.5f;
            for (var i = 0; i < n; i++)
            {
                var back = MjUi.Hidden(mBoard, sprite, 62f, 84f);
                MjUi.Place(back.rectTransform, start + i * width, y, 62f, 84f);
            }
        }

        private void DrawSide(Sprite sprite, Font font, MjLook look, int seat, float x, float y)
        {
            const int cols = 2;
            var n = look.ShowOpen ? look.OpenN[seat] : look.HandCount[seat];
            var rows = n <= 0 ? 1 : (n + cols - 1) / cols;
            var rowH = 44f;
            var colW = 60f;
            var top = y + (rows - 1) * rowH * 0.5f;
            var name = MjUi.Label(mBoard, font, Who(look, seat), 26);
            MjUi.Place(name.rectTransform, x, top + 40f, 200f, 36f);
            var turn = x > 0f ? 90f : -90f;
            for (var i = 0; i < n; i++)
            {
                var col = i % cols;
                var row = i / cols;
                var px = x + (col - (cols - 1) * 0.5f) * colW;
                var py = top - row * rowH;
                if (look.ShowOpen)
                {
                    var tile = look.Open[seat * MjTile.DealerCount + i];
                    var face = MjUi.Face(mBoard, sprite, font, tile, 56f, 40f, 18, null, turn);
                    MjUi.Place(face.GetComponent<RectTransform>(), px, py, 56f, 40f);
                }
                else
                {
                    var back = MjUi.Hidden(mBoard, sprite, 56f, 40f, turn);
                    MjUi.Place(back.rectTransform, px, py, 56f, 40f);
                }
            }

            DrawMelds(sprite, font, look, seat, x > 0f ? x - 150f : x + 150f, top, false);
        }

        private void DrawOpen(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var n = look.OpenN[seat];
            var gap = horizontal ? 66f : 44f;
            var wide = horizontal ? 62f : 56f;
            var tall = horizontal ? 84f : 40f;
            var start = horizontal ? x - (n - 1) * gap * 0.5f : y;
            for (var i = 0; i < n; i++)
            {
                var tile = look.Open[seat * MjTile.DealerCount + i];
                var face = MjUi.Face(mBoard, sprite, font, tile, wide, tall, horizontal ? 24 : 18, null);
                var px = horizontal ? start + i * gap : x;
                var py = horizontal ? y : start - i * gap;
                MjUi.Place(face.GetComponent<RectTransform>(), px, py, wide, tall);
            }
        }

        private void DrawHand(Sprite sprite, Font font, MjLook look, bool busy)
        {
            var n = look.MineCount;
            var tiles = mTiles;
            if (n > tiles.Length)
            {
                n = tiles.Length;
            }

            for (var i = 0; i < n; i++)
            {
                tiles[i] = look.Mine[i];
            }

            var apart = false;
            byte drawn = 0;
            if (n > 0 && look.JustDrew)
            {
                apart = true;
                drawn = tiles[n - 1];
                Sort(tiles, n - 1);
            }
            else
            {
                Sort(tiles, n);
            }

            var shown = apart ? n - 1 : n;
            var gap = 102f;
            var start = shown > 0 ? -(shown - 1) * gap * 0.5f : 0f;
            var yours = !busy && look.Phase == MjTable.PhasePlay && look.Turn == look.Self;
            for (var i = 0; i < shown; i++)
            {
                var tile = tiles[i];
                var button = MjUi.Face(mBoard, sprite, font, tile, 98f, 134f, 40, yours ? (UnityAction)(() => mDiscard(tile)) : null);
                MjUi.Place(button.GetComponent<RectTransform>(), start + i * gap, -442f, 98f, 134f);
            }

            if (!apart)
            {
                return;
            }

            var extra = MjUi.Face(mBoard, sprite, font, drawn, 98f, 134f, 40, yours ? (UnityAction)(() => mDiscard(drawn)) : null);
            MjUi.Place(extra.GetComponent<RectTransform>(), start + (shown - 1) * gap + 118f, -442f, 98f, 134f);
        }

        private void DrawActions(Sprite sprite, Font font, MjLook look, bool busy, bool allowAgain)
        {
            if (look.Phase == MjTable.PhaseOver)
            {
                if (!allowAgain)
                {
                    return;
                }

                var again = MjUi.Button(mBoard, sprite, font, "再来一局", 45, new Color(0.55f, 0.28f, 0.12f), mAgain);
                MjUi.Place(again.GetComponent<RectTransform>(), 0f, -220f, 420f, 102f);
                return;
            }

            if (busy)
            {
                return;
            }

            mActN = 0;
            if (look.CanHu)
            {
                PushAct("胡", new Color(0.62f, 0.18f, 0.14f), MjClaim.ActHu, 0);
            }

            if (look.CanPong)
            {
                PushAct("碰", new Color(0.18f, 0.38f, 0.62f), MjClaim.ActPong, look.Pending);
            }

            if (look.CanMing)
            {
                PushAct("杠", new Color(0.42f, 0.28f, 0.12f), MjClaim.ActMingKong, look.Pending);
            }

            for (var i = 0; i < look.AnN; i++)
            {
                var tile = look.An[i];
                PushAct("暗" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f), MjTable.ActAnKong, tile);
            }

            for (var i = 0; i < look.BuN; i++)
            {
                var tile = look.Bu[i];
                PushAct("补" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f), MjTable.ActBuKong, tile);
            }

            for (var i = 0; i < look.ChowN; i++)
            {
                var low = look.Chow[i];
                PushAct("吃" + MjUi.Glyph(low), new Color(0.16f, 0.4f, 0.3f), MjClaim.ActChow, low);
            }

            if (look.CanPass && look.HasChoice())
            {
                PushAct("过", new Color(0.25f, 0.28f, 0.26f), MjTable.ActPass, 0);
            }

            if (mActN == 0)
            {
                return;
            }

            var total = 0f;
            var widths = new float[mActN];
            for (var i = 0; i < mActN; i++)
            {
                widths[i] = mActTitle[i].Length > 2 ? 252f : 162f;
                total += widths[i];
            }

            total += (mActN - 1) * 18f;
            var x = -total * 0.5f;
            for (var i = 0; i < mActN; i++)
            {
                var act = mActId[i];
                var tile = mActTile[i];
                var title = mActTitle[i];
                var button = MjUi.Button(mBoard, sprite, font, title, title.Length > 4 ? 33 : 42, mActColor[i],
                    () => mAct(act, tile));
                MjUi.Place(button.GetComponent<RectTransform>(), x + widths[i] * 0.5f, -220f, widths[i], 102f);
                x += widths[i] + 18f;
            }
        }

        private void PushAct(string title, Color color, byte act, byte tile)
        {
            if (mActN >= mActTitle.Length)
            {
                return;
            }

            mActTitle[mActN] = title;
            mActColor[mActN] = color;
            mActId[mActN] = act;
            mActTile[mActN] = tile;
            mActN++;
        }

        private void DrawMelds(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var cursor = horizontal ? x : y;
            var wide = horizontal ? 50f : 44f;
            var tall = horizontal ? 68f : 58f;
            var step = horizontal ? 54f : -40f;
            var pad = horizontal ? 16f : -12f;
            var n = look.MeldN[seat];
            for (var i = 0; i < n; i++)
            {
                var kind = look.MeldKind[seat * 4 + i];
                var tile = look.MeldTile[seat * 4 + i];
                var count = kind == MjClaim.MeldChow || kind == MjClaim.MeldPong ? 3 : 4;
                for (var k = 0; k < count; k++)
                {
                    var faceTile = kind == MjClaim.MeldChow ? (byte)(tile + k) : tile;
                    var button = MjUi.Face(mBoard, sprite, font, faceTile, wide, tall, horizontal ? 22 : 18, null);
                    var px = horizontal ? cursor : x;
                    var py = horizontal ? y : cursor;
                    MjUi.Place(button.GetComponent<RectTransform>(), px, py, wide, tall);
                    cursor += step;
                }

                cursor += pad;
            }
        }

        private void DrawRivers(Sprite sprite, Font font, MjLook look)
        {
            LayRiver(sprite, font, look, Seat(look, 0), 0f, -24f, 10, 102f, 78f, 96f, 69f, 33, 0f);
            LayRiver(sprite, font, look, Seat(look, 2), 0f, 200f, 10, 102f, 78f, 96f, 69f, 33, 0f);
            LaySide(sprite, font, look, Seat(look, 1), 630f);
            LaySide(sprite, font, look, Seat(look, 3), -630f);
        }

        /// <summary>左右两家的河牌和手牌一样：侧放，两列，从中间向上下长。尺寸是手牌的一倍半。</summary>
        private void LaySide(Sprite sprite, Font font, MjLook look, int seat, float x)
        {
            const int columns = 2;
            const float down = 66f;
            var n = look.RiverN[seat];
            var rows = n <= 0 ? 1 : (n + columns - 1) / columns;
            var top = 20f + (rows - 1) * down * 0.5f;
            var turn = x > 0f ? 90f : -90f;
            LayRiver(sprite, font, look, seat, x, top, columns, 90f, down, 84f, 60f, 27, turn);
        }

        private void LayRiver(Sprite sprite, Font font, MjLook look, int seat, float x, float y, int columns,
            float across, float down, float wide, float tall, int size, float turn)
        {
            var count = look.RiverN[seat];
            for (var i = 0; i < count; i++)
            {
                var button = MjUi.Face(mBoard, sprite, font, look.River[seat * MjLook.RiverMax + i], wide, tall, size,
                    null, turn);
                var col = i % columns;
                var row = i / columns;
                var px = x + (col - (columns - 1) * 0.5f) * across;
                var py = y - row * down;
                MjUi.Place(button.GetComponent<RectTransform>(), px, py, wide, tall);
            }
        }

        private static int Seat(MjLook look, int screen)
        {
            return (look.Self + screen) % MjTile.SeatCount;
        }

        private static string Head(MjLook look, string note)
        {
            if (!string.IsNullOrEmpty(note))
            {
                return note;
            }

            var you = Money(look.Score[look.Self]);
            if (look.Phase == MjTable.PhasePlay && look.Turn == look.Self)
            {
                return "轮到你  剩" + look.WallLeft + "  你" + you;
            }

            if (look.Phase == MjTable.PhaseCall || look.Phase == MjTable.PhaseRob)
            {
                return "等应牌  剩" + look.WallLeft + "  你" + you;
            }

            if (look.Phase == MjTable.PhaseOver)
            {
                return look.ResultText();
            }

            return Who(look, look.Turn) + "  剩" + look.WallLeft + "  你" + you;
        }

        private static string Who(MjLook look, int seat)
        {
            var screen = (seat - look.Self + MjTile.SeatCount) % MjTile.SeatCount;
            var name = screen == 0 ? "你" : screen == 1 ? "下家" : screen == 2 ? "对家" : "上家";
            if (screen != 0 && !string.IsNullOrEmpty(look.Names[seat]))
            {
                name = look.Names[seat];
            }

            if (look.Dealer == seat)
            {
                name += "庄";
            }

            return name;
        }

        private static string Money(int n)
        {
            return n > 0 ? "+" + n : n.ToString();
        }

        private static void Sort(byte[] tiles, int count)
        {
            for (var i = 1; i < count; i++)
            {
                var tile = tiles[i];
                var j = i;
                while (j > 0 && tiles[j - 1] > tile)
                {
                    tiles[j] = tiles[j - 1];
                    j--;
                }

                tiles[j] = tile;
            }
        }
    }
}
