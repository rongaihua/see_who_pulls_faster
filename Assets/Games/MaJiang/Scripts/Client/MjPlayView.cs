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

    /// <summary>把一桌画出来。逻辑座位不转，只转显示。</summary>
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

        /// <summary>按当前局面重画。半局的分只显示，不写存档。</summary>
        public void Draw(Transform root, Sprite sprite, Font font, MjTable table, int[] book, int[] mark, bool busy,
            string note)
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

            var info = MjUi.Label(mBoard, font, Head(table, book, mark, note), 32);
            MjUi.Place(info.rectTransform, -40f, 880f, 860f, 64f);
            var leave = MjUi.Button(mBoard, sprite, font, "返回", 32, new Color(0.2f, 0.32f, 0.24f), mLeave);
            MjUi.Place(leave.GetComponent<RectTransform>(), 400f, 880f, 180f, 72f);

            DrawSeat(sprite, font, table, 2, 0f, 700f, true);
            DrawSide(sprite, font, table, 3, -490f, 460f);
            DrawSide(sprite, font, table, 1, 490f, 460f);
            DrawRivers(sprite, font, table);
            DrawMelds(sprite, font, table, 0, 0f, -620f, true);
            DrawHand(sprite, font, table, busy);
            DrawActions(sprite, font, table, busy);
        }

        private void DrawSeat(Sprite sprite, Font font, MjTable table, int seat, float x, float y, bool horizontal)
        {
            var name = MjUi.Label(mBoard, font, Who(table, seat), 28);
            MjUi.Place(name.rectTransform, x, y + 90f, 420f, 40f);
            DrawMelds(sprite, font, table, seat, x, y + 36f, horizontal);
            var n = table.HandCount(seat);
            var width = 36f;
            var start = x - (n - 1) * width * 0.5f;
            for (var i = 0; i < n; i++)
            {
                var back = MjUi.Hidden(mBoard, sprite, 34f, 48f);
                MjUi.Place(back.rectTransform, start + i * width, y - 20f, 34f, 48f);
            }
        }

        private void DrawSide(Sprite sprite, Font font, MjTable table, int seat, float x, float y)
        {
            var name = MjUi.Label(mBoard, font, Who(table, seat), 26);
            MjUi.Place(name.rectTransform, x, y + 40f, 160f, 36f);
            var n = table.HandCount(seat);
            for (var i = 0; i < n; i++)
            {
                var back = MjUi.Hidden(mBoard, sprite, 46f, 30f);
                MjUi.Place(back.rectTransform, x, y - i * 32f, 46f, 30f);
            }

            DrawMelds(sprite, font, table, seat, x > 0f ? x - 70f : x + 70f, y - 40f, false);
        }

        private void DrawHand(Sprite sprite, Font font, MjTable table, bool busy)
        {
            var n = table.HandCount(0);
            var tiles = new byte[MjTile.DealerCount];
            for (var i = 0; i < n; i++)
            {
                tiles[i] = table.HandAt(0, i);
            }

            var apart = false;
            byte drawn = 0;
            if (n > 0 && JustDrew(table))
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
            var start = -(shown - 1) * gap * 0.5f;
            var yours = !busy && table.Phase == MjTable.PhasePlay && table.Turn == 0;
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

        private void DrawActions(Sprite sprite, Font font, MjTable table, bool busy)
        {
            if (table.Phase == MjTable.PhaseOver)
            {
                var again = MjUi.Button(mBoard, sprite, font, "再来一局", 32, new Color(0.55f, 0.28f, 0.12f), mAgain);
                MjUi.Place(again.GetComponent<RectTransform>(), 0f, -500f, 320f, 88f);
                return;
            }

            if (busy || !table.Needs(0))
            {
                return;
            }

            var x = -420f;
            if (CanHu(table))
            {
                x = AddAct(sprite, font, "胡", new Color(0.62f, 0.18f, 0.14f), MjClaim.ActHu, 0, x);
            }

            if (table.Phase == MjTable.PhaseCall && !table.PongBlocked(0, table.Pending) &&
                MjClaim.CanPong(table.Turn, 0, table.Pending, Hand(table), table.HandCount(0)))
            {
                x = AddAct(sprite, font, "碰", new Color(0.18f, 0.38f, 0.62f), MjClaim.ActPong, table.Pending, x);
            }

            if (table.Phase == MjTable.PhaseCall &&
                MjClaim.CanMingKong(table.Turn, 0, table.Pending, Hand(table), table.HandCount(0)))
            {
                x = AddAct(sprite, font, "杠", new Color(0.42f, 0.28f, 0.12f), MjClaim.ActMingKong, table.Pending, x);
            }

            if (table.Phase == MjTable.PhasePlay)
            {
                x = AddKongs(sprite, font, table, x);
            }

            if (table.Phase == MjTable.PhaseCall)
            {
                x = AddChows(sprite, font, table, x);
            }

            if (table.Phase == MjTable.PhaseCall || table.Phase == MjTable.PhaseRob)
            {
                AddAct(sprite, font, "过", new Color(0.25f, 0.28f, 0.26f), MjTable.ActPass, 0, x);
            }
        }

        private float AddKongs(Sprite sprite, Font font, MjTable table, float x)
        {
            var seen = new bool[MjTile.KindCount];
            var n = table.HandCount(0);
            for (var i = 0; i < n; i++)
            {
                var tile = table.HandAt(0, i);
                if (seen[tile])
                {
                    continue;
                }

                seen[tile] = true;
                if (Count(table, tile) >= 4)
                {
                    x = AddAct(sprite, font, "暗" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f),
                        MjTable.ActAnKong, tile, x);
                }
            }

            for (var i = 0; i < table.MeldCount(0); i++)
            {
                if (table.MeldKindAt(0, i) != MjClaim.MeldPong)
                {
                    continue;
                }

                var tile = table.MeldTileAt(0, i);
                if (Count(table, tile) >= 1)
                {
                    x = AddAct(sprite, font, "补" + MjUi.Glyph(tile), new Color(0.42f, 0.28f, 0.12f),
                        MjTable.ActBuKong, tile, x);
                }
            }

            return x;
        }

        private float AddChows(Sprite sprite, Font font, MjTable table, float x)
        {
            if (!MjClaim.IsNext(table.Turn, 0) || !MjTile.IsSuit(table.Pending))
            {
                return x;
            }

            var rank = MjTile.Rank(table.Pending);
            for (var start = rank - 2; start <= rank; start++)
            {
                if (start < 0 || start > 6)
                {
                    continue;
                }

                var low = (byte)(table.Pending - rank + start);
                if (HasChow(table, low))
                {
                    x = AddAct(sprite, font, "吃" + MjUi.Glyph(low), new Color(0.16f, 0.4f, 0.3f), MjClaim.ActChow, low, x);
                }
            }

            return x;
        }

        private float AddAct(Sprite sprite, Font font, string title, Color color, byte act, byte tile, float x)
        {
            var width = title.Length > 2 ? 210f : 120f;
            var button = MjUi.Button(mBoard, sprite, font, title, title.Length > 4 ? 22 : 30, color,
                () => mAct(act, tile));
            MjUi.Place(button.GetComponent<RectTransform>(), x + width * 0.5f, -500f, width, 78f);
            return x + width + 12f;
        }

        private void DrawMelds(Sprite sprite, Font font, MjTable table, int seat, float x, float y, bool horizontal)
        {
            var cursor = x;
            var n = table.MeldCount(seat);
            for (var i = 0; i < n; i++)
            {
                var kind = table.MeldKindAt(seat, i);
                var tile = table.MeldTileAt(seat, i);
                var count = kind == MjClaim.MeldChow || kind == MjClaim.MeldPong ? 3 : 4;
                for (var k = 0; k < count; k++)
                {
                    var face = kind == MjClaim.MeldChow ? (byte)(tile + k) : tile;
                    var button = MjUi.Face(mBoard, sprite, font, face, 30f, 42f, 12, null);
                    var px = horizontal ? cursor : x;
                    var py = horizontal ? y : cursor;
                    MjUi.Place(button.GetComponent<RectTransform>(), px, py, 30f, 42f);
                    cursor += horizontal ? 32f : -28f;
                }

                cursor += horizontal ? 10f : -8f;
            }
        }

        private void DrawRivers(Sprite sprite, Font font, MjTable table)
        {
            var tiles = new byte[MjTile.SeatCount][];
            var counts = new int[MjTile.SeatCount];
            for (var seat = 0; seat < tiles.Length; seat++)
            {
                tiles[seat] = new byte[48];
            }

            for (var i = 0; i < table.EventCount; i++)
            {
                var ev = table.EventAt(i);
                if (ev.Kind == MjTable.EvDiscard && counts[ev.Seat] < tiles[ev.Seat].Length)
                {
                    tiles[ev.Seat][counts[ev.Seat]] = ev.Tile;
                    counts[ev.Seat]++;
                }
                else if ((ev.Kind == MjTable.EvChow || ev.Kind == MjTable.EvPong || ev.Kind == MjTable.EvMing) &&
                         counts[ev.From] > 0 && tiles[ev.From][counts[ev.From] - 1] == ev.Tile)
                {
                    counts[ev.From]--;
                }
            }

            LayRiver(sprite, font, tiles[0], counts[0], 0f, -160f, 8, 52f, 36f);
            LayRiver(sprite, font, tiles[2], counts[2], 0f, 300f, 8, 52f, 36f);
            LayRiver(sprite, font, tiles[1], counts[1], 270f, 180f, 2, 48f, 36f);
            LayRiver(sprite, font, tiles[3], counts[3], -270f, 180f, 2, 48f, 36f);
        }

        private void LayRiver(Sprite sprite, Font font, byte[] tiles, int count, float x, float y, int columns,
            float across, float down)
        {
            for (var i = 0; i < count; i++)
            {
                var button = MjUi.Face(mBoard, sprite, font, tiles[i], 44f, 32f, 12, null);
                var col = i % columns;
                var row = i / columns;
                var px = x + (col - (columns - 1) * 0.5f) * across;
                var py = y - row * down;
                MjUi.Place(button.GetComponent<RectTransform>(), px, py, 44f, 32f);
            }
        }

        private static string Head(MjTable table, int[] book, int[] mark, string note)
        {
            if (!string.IsNullOrEmpty(note))
            {
                return note;
            }

            var you = Money(table, book, mark, 0);
            if (table.Phase == MjTable.PhasePlay && table.Turn == 0)
            {
                return "轮到你  剩" + table.WallLeft + "  你" + you;
            }

            if (table.Phase == MjTable.PhaseCall || table.Phase == MjTable.PhaseRob)
            {
                return "等应牌  剩" + table.WallLeft + "  你" + you;
            }

            return Who(table, table.Turn) + "  剩" + table.WallLeft + "  你" + you;
        }

        private static string Who(MjTable table, int seat)
        {
            var name = seat == 0 ? "你" : seat == 1 ? "下家" : seat == 2 ? "对家" : "上家";
            if (table.Dealer == seat)
            {
                name += "庄";
            }

            return name;
        }

        private static string Money(MjTable table, int[] book, int[] mark, int seat)
        {
            var saved = book != null && seat < book.Length ? book[seat] : 0;
            var folded = mark != null && seat < mark.Length ? mark[seat] : 0;
            var n = saved + table.Score(seat) - folded;
            return n > 0 ? "+" + n : n.ToString();
        }

        private static bool JustDrew(MjTable table)
        {
            if (table.EventCount < 1 || table.Phase != MjTable.PhasePlay || table.Turn != 0)
            {
                return false;
            }

            var ev = table.EventAt(table.EventCount - 1);
            return ev.Seat == 0 && (ev.Kind == MjTable.EvDraw || ev.Kind == MjTable.EvReplace);
        }

        private static bool CanHu(MjTable table)
        {
            var hand = Hand(table);
            var n = table.HandCount(0);
            if (table.Phase == MjTable.PhasePlay)
            {
                return MjWin.IsWin(hand, n, table.MeldCount(0));
            }

            if (!table.Needs(0) || table.HuBlocked(0, table.Pending) || n >= hand.Length)
            {
                return false;
            }

            hand[n] = table.Pending;
            return MjWin.IsWin(hand, n + 1, table.MeldCount(0));
        }

        private static bool HasChow(MjTable table, byte low)
        {
            for (var step = 0; step < 3; step++)
            {
                var tile = (byte)(low + step);
                if (tile != table.Pending && Count(table, tile) < 1)
                {
                    return false;
                }
            }

            return true;
        }

        private static int Count(MjTable table, byte tile)
        {
            var n = 0;
            var count = table.HandCount(0);
            for (var i = 0; i < count; i++)
            {
                if (table.HandAt(0, i) == tile)
                {
                    n++;
                }
            }

            return n;
        }

        private static byte[] Hand(MjTable table)
        {
            var hand = new byte[MjTile.DealerCount + 1];
            var n = table.HandCount(0);
            for (var i = 0; i < n; i++)
            {
                hand[i] = table.HandAt(0, i);
            }

            return hand;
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
