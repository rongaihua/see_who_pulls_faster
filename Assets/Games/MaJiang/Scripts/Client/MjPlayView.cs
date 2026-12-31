//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 横屏牌桌。自己在下，对家在上，左右两家并成两列，河牌在中间
//---

using MaJiang.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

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

        private Text mClock;

        private int mClockShown = -2;

        /// <summary>离开、再来、弃牌、吃碰杠胡过。弃牌参数是牌，动作参数是动作和牌。</summary>
        public void Bind(UnityAction leave, UnityAction again, UnityAction<byte> discard, UnityAction<byte, byte> act)
        {
            mLeave = leave;
            mAgain = again;
            mDiscard = discard;
            mAct = act;
        }

        /// <summary>按当前局面重画。自己在下方，对家在上，下家在右，上家在左。deal 小于 0 是整手，否则只摆发到这一张为止。</summary>
        public void Draw(Transform root, Sprite sprite, Font font, MjLook look, bool busy, string note, bool allowAgain,
            int deal = -1, int[] hand = null, int clockSeat = -1)
        {
            if (mBoard != null)
            {
                Object.Destroy(mBoard.gameObject);
            }

            mClock = null;
            mClockShown = -2;

            var boardGo = new GameObject("Board", typeof(RectTransform));
            boardGo.transform.SetParent(root, false);
            mBoard = boardGo.transform;
            MjUi.Stretch((RectTransform)mBoard);
            var cloth = MjArt.Table();
            var felt = cloth != null
                ? MjUi.Block(mBoard, cloth, Color.white)
                : MjUi.Block(mBoard, sprite, MjUi.Felt);
            MjUi.Stretch(felt.rectTransform);
            DrawWall(sprite, look, deal);

            var info = MjUi.Label(mBoard, font, Head(look, note), 30);
            MjUi.Place(info.rectTransform, -80f, 500f, 1280f, 52f);
            var leave = MjUi.Button(mBoard, sprite, font, "返回", 42, new Color(0.2f, 0.32f, 0.24f), mLeave);
            MjUi.Place(leave.GetComponent<RectTransform>(), 780f, 490f, 255f, 84f);

            DrawSeat(sprite, font, look, Seat(look, 2), 0f, 355f, true, deal);
            DrawSide(sprite, font, look, Seat(look, 3), -920f, 50f, deal);
            DrawSide(sprite, font, look, Seat(look, 1), 920f, 50f, deal);
            DrawRivers(sprite, font, look);
            DrawMelds(sprite, font, look, look.Self, -800f, -300f, true);
            DrawHand(sprite, font, look, busy, deal);
            var mineTurn = look.Turn == look.Self && look.Phase != MjTable.PhaseOver;
            MjUi.Avatar(mBoard, sprite, FaceOf(look, look.Self), -860f, -280f, 80f, mineTurn);
            var mine = MjUi.Label(mBoard, font, Who(look, look.Self), 26);
            MjUi.Place(mine.rectTransform, -740f, -280f, 140f, 32f);
            DrawClock(sprite, font, look, deal, clockSeat);
            DrawResult(sprite, font, look, hand);
            DrawActions(sprite, font, look, busy, allowAgain);
        }

        /// <summary>这一拍还剩几秒。没有倒计时牌就不动。</summary>
        public void ShowClock(int seconds)
        {
            if (mClock == null || seconds == mClockShown)
            {
                return;
            }

            mClockShown = seconds;
            mClock.text = seconds < 0 ? "" : seconds.ToString();
        }

        private void DrawClock(Sprite sprite, Font font, MjLook look, int deal, int clockSeat)
        {
            var actor = deal < 0 ? clockSeat : -1;
            if (actor < 0)
            {
                return;
            }

            var screen = (actor - look.Self + MjTile.SeatCount) % MjTile.SeatCount;
            float x;
            float y;
            if (screen == 0)
            {
                x = -860f;
                y = -400f;
            }
            else if (screen == 1)
            {
                x = 785f;
                y = 180f;
            }
            else if (screen == 2)
            {
                x = 560f;
                y = 400f;
            }
            else
            {
                x = -785f;
                y = 180f;
            }

            var plate = MjUi.Block(mBoard, sprite, new Color(0.16f, 0.1f, 0.03f, 0.9f));
            MjUi.Place(plate.rectTransform, x, y, 132f, 96f);
            mClock = MjUi.Label(mBoard, font, "", 68);
            mClock.color = new Color(1f, 0.84f, 0.28f);
            MjUi.Place(mClock.rectTransform, x, y, 132f, 96f);
        }

        private void DrawResult(Sprite sprite, Font font, MjLook look, int[] hand)
        {
            if (look.Phase != MjTable.PhaseOver)
            {
                return;
            }

            var plate = MjUi.Block(mBoard, sprite, new Color(0.04f, 0.1f, 0.07f, 0.94f));
            MjUi.Place(plate.rectTransform, 0f, 150f, 920f, 500f);
            var won = hand != null && hand[look.Self] > 0;
            var lost = hand != null && hand[look.Self] < 0;
            var titleText = look.DrawGame ? "流局" : won || look.Winner == look.Self ? "你赢了" : lost ? "你输了" :
                Who(look, look.Winner) + "赢了";
            var title = MjUi.Label(mBoard, font, titleText, 84);
            title.color = look.DrawGame ? Color.white : won || look.Winner == look.Self ? new Color(1f, 0.84f, 0.28f) :
                new Color(1f, 0.45f, 0.38f);
            MjUi.Place(title.rectTransform, 0f, 330f, 860f, 110f);
            var sub = MjUi.Label(mBoard, font, look.ResultText(), 32);
            MjUi.Place(sub.rectTransform, 0f, 240f, 860f, 48f);
            if (hand == null)
            {
                return;
            }

            var y = 150f;
            for (var screen = 0; screen < MjTile.SeatCount; screen++)
            {
                var seat = (look.Self + screen) % MjTile.SeatCount;
                var delta = hand[seat];
                var mark = delta > 0 ? "胜" : delta < 0 ? "负" : "平";
                MjUi.Avatar(mBoard, sprite, FaceOf(look, seat), -300f, y, 44f, false);
                var line = MjUi.Label(mBoard, font, Who(look, seat) + "   " + mark + "   " + Money(delta), 40);
                line.color = delta > 0 ? new Color(1f, 0.84f, 0.28f) : delta < 0 ? new Color(1f, 0.55f, 0.45f) :
                    Color.white;
                MjUi.Place(line.rectTransform, 40f, y, 640f, 52f);
                y -= 58f;
            }
        }

        private void DrawSeat(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal,
            int deal)
        {
            var turn = look.Turn == seat && look.Phase != MjTable.PhaseOver;
            MjUi.Avatar(mBoard, sprite, FaceOf(look, seat), x - 250f, y + 82f, 72f, turn);
            var name = MjUi.Label(mBoard, font, Who(look, seat), 30);
            MjUi.Place(name.rectTransform, x + 20f, y + 82f, 400f, 44f);
            DrawMelds(sprite, font, look, seat, x - 420f, y - 90f, horizontal);
            if (look.ShowOpen)
            {
                DrawOpen(sprite, font, look, seat, x, y, true);
                return;
            }

            var full = look.HandCount[seat];
            var n = Shown(look, seat, deal, full);
            var width = 66f;
            var start = full > 0 ? x - (full - 1) * width * 0.5f : x;
            var fresh = deal < 0 ? 0 : Fresh(look.Dealer, deal, seat);
            for (var i = 0; i < n; i++)
            {
                var back = MjUi.Hidden(mBoard, sprite, 62f, 84f);
                PlaceDeal(back.rectTransform, start + i * width, y, 62f, 84f, i >= n - fresh);
            }
        }

        private void DrawSide(Sprite sprite, Font font, MjLook look, int seat, float x, float y, int deal)
        {
            const int cols = 2;
            var full = look.ShowOpen ? look.OpenN[seat] : look.HandCount[seat];
            var n = look.ShowOpen ? full : Shown(look, seat, deal, full);
            var rows = full <= 0 ? 1 : (full + cols - 1) / cols;
            var rowH = 44f;
            var colW = 60f;
            var top = y + (rows - 1) * rowH * 0.5f;
            var acting = look.Turn == seat && look.Phase != MjTable.PhaseOver;
            MjUi.Avatar(mBoard, sprite, FaceOf(look, seat), x, top + 96f, 72f, acting);
            var name = MjUi.Label(mBoard, font, Who(look, seat), 26);
            MjUi.Place(name.rectTransform, x, top + 40f, 200f, 36f);
            var turn = x > 0f ? 90f : -90f;
            var fresh = deal < 0 || look.ShowOpen ? 0 : Fresh(look.Dealer, deal, seat);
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
                    PlaceDeal(back.rectTransform, px, py, 56f, 40f, i >= n - fresh);
                }
            }

            DrawMelds(sprite, font, look, seat, x > 0f ? x - 150f : x + 150f, top, false, turn);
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

        private void DrawHand(Sprite sprite, Font font, MjLook look, bool busy, int deal)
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

            if (deal >= 0)
            {
                var arrived = Shown(look, look.Self, deal, n);
                var step = 102f;
                var origin = n > 0 ? -(n - 1) * step * 0.5f : 0f;
                var fresh = Fresh(look.Dealer, deal, look.Self);
                for (var i = 0; i < arrived; i++)
                {
                    var tile = tiles[i];
                    var button = MjUi.Face(mBoard, sprite, font, tile, 98f, 134f, 40, null);
                    PlaceDeal(button.GetComponent<RectTransform>(), origin + i * step, -442f, 98f, 134f,
                        i >= arrived - fresh);
                }

                return;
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

        /// <summary>副露。自己和对家横排、单张竖放。左右两家顺着往下排，单张转成和手牌一样横放。</summary>
        private void DrawMelds(Sprite sprite, Font font, MjLook look, int seat, float x, float y, bool horizontal,
            float turn = 0f)
        {
            var cursor = horizontal ? x : y;
            var wide = horizontal ? 50f : 56f;
            var tall = horizontal ? 68f : 40f;
            var step = horizontal ? 54f : -44f;
            var pad = horizontal ? 16f : -16f;
            var n = look.MeldN[seat];
            for (var i = 0; i < n; i++)
            {
                var kind = look.MeldKind[seat * 4 + i];
                var tile = look.MeldTile[seat * 4 + i];
                var count = kind == MjClaim.MeldChow || kind == MjClaim.MeldPong ? 3 : 4;
                for (var k = 0; k < count; k++)
                {
                    var faceTile = kind == MjClaim.MeldChow ? (byte)(tile + k) : tile;
                    var button = MjUi.Face(mBoard, sprite, font, faceTile, wide, tall, horizontal ? 22 : 18, null,
                        turn);
                    var px = horizontal ? cursor : x;
                    var py = horizontal ? y : cursor;
                    MjUi.Place(button.GetComponent<RectTransform>(), px, py, wide, tall);
                    cursor += step;
                }

                cursor += pad;
            }
        }

        /// <summary>四面牌墙，每边十七墩、上下两张。先画底张再画上面那张。还在发牌时按已经发出的张数缩短。</summary>
        private void DrawWall(Sprite sprite, MjLook look, int deal)
        {
            var left = deal >= 0 ? MjTile.WallCount - deal : look.WallLeft;
            if (left < 0)
            {
                left = 0;
            }

            if (left > MjTile.WallCount)
            {
                left = MjTile.WallCount;
            }

            const int stacks = 17;
            const int perSide = stacks * 2;
            var skip = MjTile.WallCount - left;
            for (var pass = 0; pass < 2; pass++)
            {
                for (var slot = skip; slot < MjTile.WallCount; slot++)
                {
                    var side = slot / perSide;
                    var rem = slot % perSide;
                    var along = rem / 2;
                    var layer = (rem & 1) == 0 ? 1 : 0;
                    if (layer != pass)
                    {
                        continue;
                    }

                    float x;
                    float y;
                    float wide;
                    float tall;
                    float turn;
                    WallPlace(side, along, layer, out x, out y, out wide, out tall, out turn);
                    var back = MjUi.Hidden(mBoard, sprite, wide, tall, turn);
                    MjUi.Place(back.rectTransform, x, y, wide, tall);
                }
            }
        }

        /// <summary>一墩的位置。上面那张靠桌心，左右两家侧放。</summary>
        private static void WallPlace(int side, int along, int layer, out float x, out float y, out float wide,
            out float tall, out float turn)
        {
            var offset = (along - 8) * 18f;
            var lift = layer * 8f;
            wide = 16f;
            tall = 24f;
            turn = 0f;
            if (side == 1)
            {
                x = 518f - lift;
                y = offset;
                wide = 24f;
                tall = 16f;
                turn = -90f;
                return;
            }

            if (side == 2)
            {
                x = -offset;
                y = 286f - lift;
                return;
            }

            if (side == 3)
            {
                x = -518f + lift;
                y = -offset;
                wide = 24f;
                tall = 16f;
                turn = 90f;
                return;
            }

            x = offset;
            y = -358f + lift;
        }

        private void DrawRivers(Sprite sprite, Font font, MjLook look)
        {
            const float tileW = 60f;
            const float tileH = 80f;
            LayRiver(sprite, font, look, Seat(look, 0), 0f, -50f, 10, tileW, tileH, tileW, tileH, 28, 0f);
            LayRiver(sprite, font, look, Seat(look, 2), 0f, 210f, 10, tileW, tileH, tileW, tileH, 28, 0f);
            LaySide(sprite, font, look, Seat(look, 1), 630f, tileW, tileH);
            LaySide(sprite, font, look, Seat(look, 3), -630f, tileW, tileH);
        }

        /// <summary>左右两家的河牌和手牌同一个朝向。牌按竖的画好，再整张转 90 度，两列上下挨着排。</summary>
        private void LaySide(Sprite sprite, Font font, MjLook look, int seat, float x, float tileW, float tileH)
        {
            const int columns = 2;
            var n = look.RiverN[seat];
            var rows = n <= 0 ? 1 : (n + columns - 1) / columns;
            var down = tileW;
            var top = 20f + (rows - 1) * down * 0.5f;
            var turn = x > 0f ? 90f : -90f;
            LayRiver(sprite, font, look, seat, x, top, columns, tileH, down, tileW, tileH, 22, turn);
        }

        private void LayRiver(Sprite sprite, Font font, MjLook look, int seat, float x, float y, int columns,
            float across, float down, float wide, float tall, int size, float turn)
        {
            var count = look.RiverN[seat];
            var turned = Mathf.Abs(turn) > 0.1f;
            for (var i = 0; i < count; i++)
            {
                var button = MjUi.Face(mBoard, sprite, font, look.River[seat * MjLook.RiverMax + i], wide, tall, size,
                    null);
                var rect = button.GetComponent<RectTransform>();
                var col = i % columns;
                var row = i / columns;
                var px = x + (col - (columns - 1) * 0.5f) * across;
                var py = y - row * down;
                MjUi.Place(rect, px, py, wide, tall);
                if (turned)
                {
                    rect.localRotation = Quaternion.Euler(0f, 0f, turn);
                }
            }
        }

        private static int Shown(MjLook look, int seat, int deal, int full)
        {
            if (deal < 0 || full <= 0)
            {
                return full;
            }

            var n = Visible(look.Dealer, deal, seat);
            return n < full ? n : full;
        }

        /// <summary>发到第 dealt 张时，这一家手里有几张。顺序和牌墙发牌一样。</summary>
        private static int Visible(int dealer, int dealt, int seat)
        {
            if ((uint)seat >= MjTile.SeatCount || dealt <= 0)
            {
                return 0;
            }

            var count = 0;
            var left = dealt;
            for (var round = 0; round < 3 && left > 0; round++)
            {
                for (var step = 0; step < MjTile.SeatCount && left > 0; step++)
                {
                    var give = left >= 4 ? 4 : left;
                    if ((dealer + step) % MjTile.SeatCount == seat)
                    {
                        count += give;
                    }

                    left -= give;
                }
            }

            for (var step = 0; step < MjTile.SeatCount && left > 0; step++)
            {
                if ((dealer + step) % MjTile.SeatCount == seat)
                {
                    count++;
                }

                left--;
            }

            if (left > 0 && seat == dealer)
            {
                count++;
            }

            return count;
        }

        /// <summary>这一拍新落到这家的张数。不是这家就是 0。</summary>
        private static int Fresh(int dealer, int dealt, int seat)
        {
            if (dealt <= 0 || (uint)seat >= MjTile.SeatCount)
            {
                return 0;
            }

            int who;
            int give;
            if (dealt <= 48)
            {
                var index = dealt / 4 - 1;
                who = (dealer + index % MjTile.SeatCount) % MjTile.SeatCount;
                give = 4;
            }
            else if (dealt <= 52)
            {
                who = (dealer + dealt - 49) % MjTile.SeatCount;
                give = 1;
            }
            else
            {
                who = dealer;
                give = 1;
            }

            return who == seat ? give : 0;
        }

        private static void PlaceDeal(RectTransform rect, float x, float y, float width, float height, bool fresh)
        {
            if (fresh)
            {
                x *= 0.62f;
                y *= 0.62f;
            }

            MjUi.Place(rect, x, y, width, height);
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

        private static int FaceOf(MjLook look, int seat)
        {
            if (look == null || seat < 0 || seat >= look.Face.Length)
            {
                return 0;
            }

            return look.Face[seat];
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
