//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 竖屏牌桌。自己的牌在下面，点一下抬起，提示在合法牌型里轮换
//---

using System.Text;
using UnityEngine;
using UnityEngine.UI;
using DouDiZhu.Common;

namespace DouDiZhu.Client
{

    /// <summary>一局的画面。数据在入口的快照里，这里只负责点选。</summary>
    public sealed class DdzPlayView : MonoBehaviour
    {

        private static readonly Color Felt = new Color(0.05f, 0.22f, 0.15f, 1f);

        private static readonly Color SeatColor = new Color(0.08f, 0.16f, 0.13f, 1f);

        private static readonly Color TurnColor = new Color(0.18f, 0.38f, 0.26f, 1f);

        private static readonly Color CardColor = new Color(0.96f, 0.95f, 0.9f, 1f);

        private static readonly Color PickColor = new Color(1f, 0.93f, 0.72f, 1f);

        private static readonly Color BackColor = new Color(0.12f, 0.22f, 0.4f, 1f);

        private static readonly string Suits = "黑红梅方";

        private DdzEntry mEntry;

        private int mEpoch = -1;

        private int mHint = -1;

        private readonly bool[] mOn = new bool[DdzCard.Count];

        /// <summary>按当前快照把牌桌铺出来。</summary>
        public void Init(DdzEntry entry)
        {
            mEntry = entry;
            Refresh();
        }

        /// <summary>快照变了就重铺。换了一轮发牌就清掉点选。</summary>
        public void Refresh()
        {
            if (mEntry == null)
            {
                return;
            }

            var snap = mEntry.Snap;
            if (snap.Epoch != mEpoch)
            {
                mEpoch = snap.Epoch;
                mHint = -1;
                for (var i = 0; i < mOn.Length; i++)
                {
                    mOn[i] = false;
                }
            }

            var keep = new bool[DdzCard.Count];
            for (var i = 0; i < snap.MineCount; i++)
            {
                var card = snap.Mine[i];
                if (card >= 0 && card < keep.Length)
                {
                    keep[card] = true;
                }
            }

            for (var i = 0; i < mOn.Length; i++)
            {
                if (!keep[i])
                {
                    mOn[i] = false;
                }
            }

            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }

            Build(snap);
        }

        private void Build(DdzSnapshot snap)
        {
            var root = transform;
            DdzUi.Stretch((RectTransform)root);
            var bg = DdzUi.Block(root, mEntry.Sprite, Felt);
            DdzUi.Stretch(bg.rectTransform);
            var font = mEntry.Font;
            var me = snap.MySeat >= 0 && snap.MySeat < 3 ? snap.MySeat : 0;
            var right = (me + 1) % 3;
            var left = (me + 2) % 3;
            SeatBox(root, font, snap, left, -270f, 780f);
            SeatBox(root, font, snap, right, 270f, 780f);

            var status = DdzUi.Label(root, font, Status(snap, me), 32);
            DdzUi.Place(status.rectTransform, 0f, 600f, 1000f, 70f);
            var seenTop = DdzUi.Label(root, font, SeenLine(snap, 0, 7), 24);
            DdzUi.Place(seenTop.rectTransform, 0f, 520f, 1020f, 36f);
            var seenLow = DdzUi.Label(root, font, SeenLine(snap, 8, 14), 24);
            DdzUi.Place(seenLow.rectTransform, 0f, 480f, 1020f, 36f);

            var bottomTitle = DdzUi.Label(root, font, "底牌", 24);
            DdzUi.Place(bottomTitle.rectTransform, 0f, 400f, 200f, 32f);
            for (var i = 0; i < 3; i++)
            {
                var card = snap.BottomOpen ? snap.Bottom[i] : -1;
                Face(root, font, card, (i - 1) * 86f, 320f, 76f, 104f, false, false);
            }

            if (snap.LastCount > 0)
            {
                var who = NameOf(snap, snap.LastSeat);
                var kind = 0;
                if (DdzPattern.TryParse(snap.Last, snap.LastCount, out var pattern))
                {
                    kind = pattern.Kind;
                }

                var last = DdzUi.Label(root, font, who + "  " + DdzPattern.NameOf(kind), 28);
                DdzUi.Place(last.rectTransform, 0f, 180f, 900f, 36f);
                Row(root, font, snap.Last, snap.LastCount, 40f, 68f, 92f, false);
            }

            var mine = DdzUi.Label(root, font, NameOf(snap, me) + "  " + Role(snap, me), 28);
            DdzUi.Place(mine.rectTransform, 0f, -400f, 800f, 36f);
            Hand(root, font, snap);

            if (snap.Phase == DdzTable.PhaseOver)
            {
                if (mEntry.CanAgain)
                {
                    var again = DdzUi.Button(root, mEntry.Sprite, font, "再来一局", 36,
                        new Color(0.42f, 0.32f, 0.14f, 1f), mEntry.Again);
                    DdzUi.Place(again.image.rectTransform, 0f, -760f, 420f, 90f);
                }
                else
                {
                    var wait = DdzUi.Label(root, font, "等待房主再开", 30);
                    DdzUi.Place(wait.rectTransform, 0f, -760f, 600f, 50f);
                }
            }
            else if (snap.Turn == me && snap.Phase == DdzTable.PhaseBid)
            {
                BidButtons(root, font, snap);
            }
            else if (snap.Turn == me && snap.Phase == DdzTable.PhasePlay)
            {
                PlayButtons(root, font, snap);
            }

            var back = DdzUi.Button(root, mEntry.Sprite, font, "返回", 32, new Color(0.16f, 0.22f, 0.2f, 1f), mEntry.Leave);
            DdzUi.Place(back.image.rectTransform, 0f, -880f, 280f, 76f);
        }

        private void SeatBox(Transform root, Font font, DdzSnapshot snap, int seat, float x, float y)
        {
            var on = snap.Turn == seat && snap.Phase != DdzTable.PhaseOver;
            var box = DdzUi.Block(root, mEntry.Sprite, on ? TurnColor : SeatColor);
            DdzUi.Place(box.rectTransform, x, y, 300f, 150f);
            var text = NameOf(snap, seat) + "\n" + Role(snap, seat) + "  " + snap.HandCount[seat] + "张";
            var label = DdzUi.Label(box.transform, font, text, 30);
            DdzUi.Stretch(label.rectTransform);
        }

        private void BidButtons(Transform root, Font font, DdzSnapshot snap)
        {
            var titles = new[] { "不叫", "1分", "2分", "3分" };
            for (var i = 0; i < 4; i++)
            {
                var score = i;
                var button = DdzUi.Button(root, mEntry.Sprite, font, titles[i], 32,
                    new Color(0.16f, 0.34f, 0.28f, 1f), () => mEntry.SubmitBid(score));
                if (score > 0 && score <= snap.Bid)
                {
                    button.interactable = false;
                }

                DdzUi.Place(button.image.rectTransform, -300f + i * 200f, -740f, 180f, 84f);
            }
        }

        private void PlayButtons(Transform root, Font font, DdzSnapshot snap)
        {
            var pass = DdzUi.Button(root, mEntry.Sprite, font, "不出", 32, new Color(0.28f, 0.28f, 0.3f, 1f),
                mEntry.SubmitPass);
            pass.interactable = snap.LastCount > 0;
            DdzUi.Place(pass.image.rectTransform, -250f, -740f, 200f, 84f);
            var hint = DdzUi.Button(root, mEntry.Sprite, font, "提示", 32, new Color(0.2f, 0.32f, 0.42f, 1f), Hint);
            DdzUi.Place(hint.image.rectTransform, 0f, -740f, 200f, 84f);
            var play = DdzUi.Button(root, mEntry.Sprite, font, "出牌", 32, new Color(0.16f, 0.38f, 0.26f, 1f), Play);
            DdzUi.Place(play.image.rectTransform, 250f, -740f, 200f, 84f);
        }

        private void Hand(Transform root, Font font, DdzSnapshot snap)
        {
            var n = snap.MineCount;
            if (n <= 0)
            {
                return;
            }

            var width = 78f;
            var step = n <= 1 ? 0f : (960f - width) / (n - 1);
            if (step > width + 6f)
            {
                step = width + 6f;
            }

            var origin = -((n - 1) * step) * 0.5f;
            var mine = snap.Turn == (snap.MySeat >= 0 ? snap.MySeat : 0) && snap.Phase == DdzTable.PhasePlay;
            for (var i = 0; i < n; i++)
            {
                var card = snap.Mine[i];
                var lift = card >= 0 && card < mOn.Length && mOn[card];
                Face(root, font, card, origin + i * step, lift ? -500f : -540f, width, 112f, lift, mine);
            }
        }

        private void Row(Transform root, Font font, int[] cards, int count, float y, float width, float height, bool clickable)
        {
            if (count <= 0)
            {
                return;
            }

            var step = count <= 1 ? 0f : (900f - width) / (count - 1);
            if (step > width + 4f)
            {
                step = width + 4f;
            }

            var origin = -((count - 1) * step) * 0.5f;
            for (var i = 0; i < count; i++)
            {
                Face(root, font, cards[i], origin + i * step, y, width, height, false, clickable);
            }
        }

        private void Face(Transform root, Font font, int card, float x, float y, float width, float height, bool on, bool clickable)
        {
            var back = card < 0;
            var color = back ? BackColor : on ? PickColor : CardColor;
            var image = DdzUi.Block(root, mEntry.Sprite, color);
            image.raycastTarget = clickable;
            DdzUi.Place(image.rectTransform, x, y, width, height);
            if (back)
            {
                var hidden = DdzUi.Label(image.transform, font, "牌", 28);
                DdzUi.Stretch(hidden.rectTransform);
                return;
            }

            if (clickable)
            {
                var id = card;
                var button = image.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.onClick.AddListener(() => Toggle(id));
            }

            var rank = DdzCard.Rank(card);
            var red = DdzCard.IsRed(card);
            var ink = red ? new Color(0.72f, 0.12f, 0.16f, 1f) : new Color(0.1f, 0.1f, 0.12f, 1f);
            if (rank >= 13)
            {
                var joker = DdzUi.Label(image.transform, font, rank == 14 ? "大王" : "小王", 28);
                joker.color = ink;
                DdzUi.Stretch(joker.rectTransform);
                return;
            }

            var rankText = DdzUi.Label(image.transform, font, DdzCard.RankLabel(rank), 32);
            rankText.color = ink;
            DdzUi.Place(rankText.rectTransform, 0f, 16f, width, 40f);
            var suit = DdzCard.Suit(card);
            var suitText = DdzUi.Label(image.transform, font, suit >= 0 && suit < 4 ? Suits.Substring(suit, 1) : "", 26);
            suitText.color = ink;
            DdzUi.Place(suitText.rectTransform, 0f, -22f, width, 36f);
        }

        private void Toggle(int card)
        {
            if (card < 0 || card >= mOn.Length)
            {
                return;
            }

            mOn[card] = !mOn[card];
            Refresh();
        }

        private void Hint()
        {
            var snap = mEntry.Snap;
            var target = default(DdzPattern);
            if (snap.LastCount > 0)
            {
                DdzPattern.TryParse(snap.Last, snap.LastCount, out target);
            }

            var moves = new DdzMoves();
            DdzMoves.Collect(snap.Mine, snap.MineCount, target, moves);
            if (moves.Count == 0)
            {
                return;
            }

            mHint = (mHint + 1) % moves.Count;
            for (var i = 0; i < mOn.Length; i++)
            {
                mOn[i] = false;
            }

            var buf = new int[20];
            var n = moves.Copy(mHint, buf);
            for (var i = 0; i < n; i++)
            {
                var card = buf[i];
                if (card >= 0 && card < mOn.Length)
                {
                    mOn[card] = true;
                }
            }

            Refresh();
        }

        private void Play()
        {
            var snap = mEntry.Snap;
            var buf = new int[20];
            var n = 0;
            for (var i = 0; i < snap.MineCount; i++)
            {
                var card = snap.Mine[i];
                if (card >= 0 && card < mOn.Length && mOn[card])
                {
                    buf[n++] = card;
                }
            }

            mEntry.SubmitPlay(buf, n);
        }

        private static string Status(DdzSnapshot snap, int me)
        {
            if (snap.Phase == DdzTable.PhaseOver)
            {
                var who = snap.Winner == 1 ? "地主胜" : "农民胜";
                var extra = snap.Spring == 1 ? "  春天" : snap.Spring == 2 ? "  反春天" : "";
                var mine = me >= 0 && me < 3 ? snap.Delta[me] : 0;
                var sign = mine > 0 ? "+" : "";
                return who + extra + "    你 " + sign + mine;
            }

            if (!string.IsNullOrEmpty(snap.Note))
            {
                return snap.Note;
            }

            if (snap.Phase == DdzTable.PhaseBid)
            {
                var cur = snap.Bid == 0 ? "还没人叫" : snap.Bid + "分";
                if (snap.Turn == me)
                {
                    return "轮到你叫分    " + cur;
                }

                return NameOf(snap, snap.Turn) + " 叫分    " + cur;
            }

            if (snap.Turn == me)
            {
                return snap.LastCount == 0 ? "轮到你出牌" : "轮到你压牌";
            }

            return "等待  " + NameOf(snap, snap.Turn);
        }

        private static string SeenLine(DdzSnapshot snap, int from, int to)
        {
            var text = new StringBuilder();
            text.Append("已出");
            for (var r = from; r <= to && r < snap.Seen.Length; r++)
            {
                text.Append(' ');
                text.Append(DdzCard.RankLabel(r));
                text.Append(':');
                text.Append(snap.Seen[r]);
            }

            return text.ToString();
        }

        private static string NameOf(DdzSnapshot snap, int seat)
        {
            if (seat < 0 || seat >= snap.Names.Length || string.IsNullOrEmpty(snap.Names[seat]))
            {
                return "空位";
            }

            return snap.Names[seat];
        }

        private static string Role(DdzSnapshot snap, int seat)
        {
            if (snap.Landlord < 0)
            {
                return "";
            }

            return seat == snap.Landlord ? "地主" : "农民";
        }
    }
}
