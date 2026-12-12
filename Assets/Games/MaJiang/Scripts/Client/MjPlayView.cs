//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 竖屏牌桌。自己在下，对家在上，左右侧放，河牌在中间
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

            var info = MjUi.Label(mBoard, font, Head(look, note), 32);
            MjUi.Place(info.rectTransform, -40f, 880f, 860f, 64f);
            var leave = MjUi.Button(mBoard, sprite, font, "返回", 32, new Color(0.2f, 0.32f, 0.24f), mLeave);
            MjUi.Place(leave.GetComponent<RectTransform>(), 400f, 880f, 180f, 72f);

            DrawSeat(sprite, font, look, Seat(look, 2), 0f, 700f, true);
            DrawSide(sprite, font, look, Seat(look, 3), -490f, 460f);
            DrawSide(sprite, font, look, Seat(look, 1), 490f, 460f);
            DrawRivers(sprite, font, look);
            DrawMelds(sprite, font, look, look.Self, 0f, -620f, true);
            DrawHand(sprite, font, look, busy);
            DrawActions(sprite, font, look, busy, allowAgain);
        }

        private void DrawSeat(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var name = MjUi.Label(mBoard, font, Who(look, seat), 28);
            MjUi.Place(name.rectTransform, x, y + 90f, 420f, 40f);
            DrawMelds(sprite, font, look, seat, x, y + 36f, horizontal);
            if (look.ShowOpen)
            {
                DrawOpen(sprite, font, look, seat, x, y - 20f, true);
                return;
            }

            var n = look.HandCount[seat];
            var width = 36f;
            var start = x - (n - 1) * width * 0.5f;
            for (var i = 0; i < n; i++)
            {
                var back = MjUi.Hidden(mBoard, sprite, 34f, 48f);
                MjUi.Place(back.rectTransform, start + i * width, y - 20f, 34f, 48f);
            }
        }

        private void DrawSide(Sprite sprite, Font font, MjLook look, int seat, float x, float y)
        {
            var name = MjUi.Label(mBoard, font, Who(look, seat), 26);
            MjUi.Place(name.rectTransform, x, y + 40f, 160f, 36f);
            if (look.ShowOpen)
            {
                DrawOpen(sprite, font, look, seat, x, y, false);
            }
            else
            {
                var n = look.HandCount[seat];
                for (var i = 0; i < n; i++)
                {
                    var back = MjUi.Hidden(mBoard, sprite, 46f, 30f);
                    MjUi.Place(back.rectTransform, x, y - i * 32f, 46f, 30f);
                }
            }

            DrawMelds(sprite, font, look, seat, x > 0f ? x - 70f : x + 70f, y - 40f, false);
        }

        private void DrawOpen(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var n = look.OpenN[seat];
            var gap = horizontal ? 36f : 32f;
            var start = horizontal ? x - (n - 1) * gap * 0.5f : y;
            for (var i = 0; i < n; i++)
            {
                var tile = look.Open[seat * MjTile.DealerCount + i];
                var face = MjUi.Face(mBoard, sprite, font, tile, horizontal ? 34f : 46f, horizontal ? 48f : 30f, 12, null);
                var px = horizontal ? start + i * gap : x;
                var py = horizontal ? y : start - i * gap;
                MjUi.Place(face.GetComponent<RectTransform>(), px, py, horizontal ? 34f : 46f, horizontal ? 48f : 30f);
            }
        }

        private void DrawHand(Sprite sprite, Font font, MjLook look, bool busy)
        {
            var n = look.MineCount;
            var tiles = new byte[MjTile.DealerCount];
            for (var i = 0; i < n && i < tiles.Length; i++)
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
            var gap = 66f;
            var start = shown > 0 ? -(shown - 1) * gap * 0.5f : 0f;
            var yours = !busy && look.Phase == MjTable.PhasePlay && look.Turn == look.Self;
            for (var i = 0; i < shown; i++)
            {
                var tile = tiles[i];
                var button = MjUi.Face(mBoard, sprite, font, tile, 62f, 88f, 22, yours ? (UnityAction)(() => mDiscard(tile)) : null);
                MjUi.Place(button.GetComponent<RectTransform>(), start + i * gap, -800f, 62f, 88f);
            }

            if (!apart)
            {
                return;
            }

            var extra = MjUi.Face(mBoard, sprite, font, drawn, 62f, 88f, 22, yours ? (UnityAction)(() => mDiscard(drawn)) : null);
            MjUi.Place(extra.GetComponent<RectTransform>(), start + (shown - 1) * gap + 86f, -800f, 62f, 88f);
        }

        private void DrawActions(Sprite sprite, Font font, MjLook look, bool busy, bool allowAgain)
        {
            if (look.Phase == MjTable.PhaseOver)
            {
                if (!allowAgain)
                {
                    return;
                }

                var again = MjUi.Button(mBoard, sprite, font, "再来一局", 32, new Color(0.55f, 0.28f, 0.12f), mAgain);
                MjUi.Place(again.GetComponent<RectTransform>(), 0f, -500f, 320f, 88f);
                return;
            }

            if (busy)
            {
                return;
            }

            var x = -420f;
            if (look.CanHu)
            {
                x = AddAct(sprite, font, "胡", new Color(0.62f, 0.18f, 0.14f), MjClaim.ActHu, 0, x);
            }

            if (look.CanPong)
            {
                x = AddAct(sprite, font, "碰", new Color(0.18f, 0.38f, 0.62f), MjClaim.ActPong, look.Pending, x);
            }

            if (look.CanMing)
            {
                x = AddAct(sprite, font, "杠", new Color(0.42f, 0.28f, 0.12f), MjClaim.ActMingKong, look.Pending, x);
            }

            for (var i = 0; i < look.AnN; i++)
            {
                var tile = look.An[i];
                x = AddAct(sprite, font, "暗" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f), MjTable.ActAnKong, tile, x);
            }

            for (var i = 0; i < look.BuN; i++)
            {
                var tile = look.Bu[i];
                x = AddAct(sprite, font, "补" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f), MjTable.ActBuKong, tile, x);
            }

            for (var i = 0; i < look.ChowN; i++)
            {
                var low = look.Chow[i];
                x = AddAct(sprite, font, "吃" + MjUi.Glyph(low), new Color(0.16f, 0.4f, 0.3f), MjClaim.ActChow, low, x);
            }

            if (look.CanPass)
            {
                AddAct(sprite, font, "过", new Color(0.25f, 0.28f, 0.26f), MjTable.ActPass, 0, x);
            }
        }

        private float AddAct(Sprite sprite, Font font, string title, Color color, byte act, byte tile, float x)
        {
            var width = title.Length > 2 ? 210f : 120f;
            var button = MjUi.Button(mBoard, sprite, font, title, title.Length > 4 ? 22 : 30, color,
                () => mAct(act, tile));
            MjUi.Place(button.GetComponent<RectTransform>(), x + width * 0.5f, -500f, width, 78f);
            return x + width + 12f;
        }

        private void DrawMelds(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal)
        {
            var cursor = horizontal ? x : y;
            var n = look.MeldN[seat];
            for (var i = 0; i < n; i++)
            {
                var kind = look.MeldKind[seat * 4 + i];
                var tile = look.MeldTile[seat * 4 + i];
                var count = kind == MjClaim.MeldChow || kind == MjClaim.MeldPong ? 3 : 4;
                for (var k = 0; k < count; k++)
                {
                    var faceTile = kind == MjClaim.MeldChow ? (byte)(tile + k) : tile;
                    var button = MjUi.Face(mBoard, sprite, font, faceTile, 30f, 42f, 12, null);
                    var px = horizontal ? cursor : x;
                    var py = horizontal ? y : cursor;
                    MjUi.Place(button.GetComponent<RectTransform>(), px, py, 30f, 42f);
                    cursor += horizontal ? 32f : -28f;
                }

                cursor += horizontal ? 10f : -8f;
            }
        }

        private void DrawRivers(Sprite sprite, Font font, MjLook look)
        {
            LayRiver(sprite, font, look, Seat(look, 0), 0f, -160f, 8, 52f, 36f);
            LayRiver(sprite, font, look, Seat(look, 2), 0f, 300f, 8, 52f, 36f);
            LayRiver(sprite, font, look, Seat(look, 1), 270f, 180f, 2, 48f, 36f);
            LayRiver(sprite, font, look, Seat(look, 3), -270f, 180f, 2, 48f, 36f);
        }

        private void LayRiver(Sprite sprite, Font font, MjLook look, int seat, float x, float y, int columns,
            float across, float down)
        {
            var count = look.RiverN[seat];
            for (var i = 0; i < count; i++)
            {
                var button = MjUi.Face(mBoard, sprite, font, look.River[seat * MjLook.RiverMax + i], 44f, 32f, 12, null);
                var col = i % columns;
                var row = i / columns;
                var px = x + (col - (columns - 1) * 0.5f) * across;
                var py = y - row * down;
                MjUi.Place(button.GetComponent<RectTransform>(), px, py, 44f, 32f);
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
