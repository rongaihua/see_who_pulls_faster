//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-15
// Desc: 横屏牌桌。左右两家剩下的牌横过来竖着排，打出的牌竖着横排，底牌在中间，自己的牌竖着横排
//---

using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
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

        private static readonly Color ClockColor = new Color(0.62f, 0.42f, 0.1f, 0.94f);

        private static readonly Color ClockHot = new Color(0.62f, 0.16f, 0.12f, 0.94f);

        private static readonly string Suits = "黑红梅方";

        private DdzEntry mEntry;

        private int mEpoch = -1;

        private int mHint = -1;

        private readonly bool[] mOn = new bool[DdzCard.Count];

        private readonly RectTransform[] mRect = new RectTransform[20];

        private readonly Image[] mHandImage = new Image[20];

        private readonly int[] mHandId = new int[20];

        private readonly bool[] mKeep = new bool[DdzCard.Count];

        private int mHandN;

        private float mRestY;

        private float mLiftY;

        private bool mSliding;

        private int mSlideFrom;

        private int mSlideTo;

        private float mClock;

        private int mClockKey = -1;

        private int mShownSec = -1;

        private int mBeepSec = -1;

        private Text mClockText;

        private Image mClockPlate;

        /// <summary>按当前快照把牌桌铺出来。</summary>
        public void Init(DdzEntry entry)
        {
            mEntry = entry;
            DdzAudio.BeginTable();
            Refresh();
        }

        private void OnDestroy()
        {
            DdzAudio.EndTable();
        }

        private void Update()
        {
            if (mEntry == null)
            {
                return;
            }

            var snap = mEntry.Snap;
            AlignTurn(snap);
            var live = snap.Phase == DdzTable.PhaseBid || snap.Phase == DdzTable.PhasePlay;
            if (!live)
            {
                return;
            }

            mClock += Time.unscaledDeltaTime;
            var limit = snap.Phase == DdzTable.PhaseBid ? DdzEntry.BidLimit : DdzEntry.PlayLimit;
            var sec = LeftSec(snap);
            if (sec == mShownSec)
            {
                return;
            }

            mShownSec = sec;
            PaintClock(sec);
            if (sec <= 0 || sec == mBeepSec || sec >= Mathf.CeilToInt(limit))
            {
                mBeepSec = sec;
                return;
            }

            mBeepSec = sec;
            var me = snap.MySeat >= 0 && snap.MySeat < 3 ? snap.MySeat : 0;
            if (snap.Turn != me || sec <= 5)
            {
                DdzAudio.Hurry();
            }
        }

        /// <summary>换了发牌、阶段或座位。钟重新数，提示也从最小的一手重新轮。</summary>
        private void AlignTurn(DdzSnapshot snap)
        {
            var key = snap.Epoch * 8 + snap.Phase * 3 + snap.Turn;
            if (key == mClockKey)
            {
                return;
            }

            mClockKey = key;
            mClock = 0f;
            mShownSec = -1;
            mBeepSec = -1;
            mHint = -1;
        }

        private int LeftSec(DdzSnapshot snap)
        {
            var limit = snap.Phase == DdzTable.PhaseBid ? DdzEntry.BidLimit : DdzEntry.PlayLimit;
            var left = limit - mClock;
            if (left < 0f)
            {
                left = 0f;
            }

            return Mathf.CeilToInt(left);
        }

        private void PaintClock(int sec)
        {
            if (mClockText == null)
            {
                return;
            }

            mClockText.text = sec + "秒";
            if (mClockPlate != null)
            {
                mClockPlate.color = sec <= 5 ? ClockHot : ClockColor;
            }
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
                for (var i = 0; i < mOn.Length; i++)
                {
                    mOn[i] = false;
                }
            }

            for (var i = 0; i < mKeep.Length; i++)
            {
                mKeep[i] = false;
            }

            for (var i = 0; i < snap.MineCount; i++)
            {
                var card = snap.Mine[i];
                if (card >= 0 && card < mKeep.Length)
                {
                    mKeep[card] = true;
                }
            }

            for (var i = 0; i < mOn.Length; i++)
            {
                if (!mKeep[i])
                {
                    mOn[i] = false;
                }
            }

            DdzAudio.Hear(snap);
            mSliding = false;
            AlignTurn(snap);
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
            var table = DdzArt.Table();
            var bg = DdzUi.Block(root, table != null ? table : mEntry.Sprite, table != null ? Color.white : Felt);
            bg.preserveAspect = false;
            DdzUi.Stretch(bg.rectTransform);
            var font = mEntry.Font;
            var me = snap.MySeat >= 0 && snap.MySeat < 3 ? snap.MySeat : 0;
            var right = (me + 1) % 3;
            var left = (me + 2) % 3;
            SeatBox(root, font, snap, left, -810f, 250f);
            SeatBox(root, font, snap, right, 810f, 250f);

            var status = DdzUi.Label(root, font, Status(snap, me), 30);
            DdzUi.Place(status.rectTransform, -40f, 470f, 1200f, 48f);
            var seen = DdzUi.Label(root, font, SeenLine(snap, 0, 14), 22);
            DdzUi.Place(seen.rectTransform, 0f, 410f, 1600f, 30f);

            var bottomTitle = DdzUi.Label(root, font, "底牌", 24);
            DdzUi.Place(bottomTitle.rectTransform, 0f, 320f, 200f, 28f);
            for (var i = 0; i < 3; i++)
            {
                var card = snap.BottomOpen ? snap.Bottom[i] : -1;
                Face(root, font, card, (i - 1) * 100f, 240f, 78f, 108f, false, false);
            }

            SideShown(root, font, snap, left, -640f, 70f);
            SideShown(root, font, snap, right, 640f, 70f);
            SeatShown(root, font, snap, me, 0f, -28f, 920f, 64f, 88f);

            var mineTitle = NameOf(snap, me) + "  " + Role(snap, me);
            if (mEntry.Trustee)
            {
                mineTitle += "  托管中";
            }
            var mine = DdzUi.Label(root, font, mineTitle, 26);
            var mineW = mineTitle.Length * 28f;
            if (mineW < 120f)
            {
                mineW = 120f;
            }

            if (mineW > 640f)
            {
                mineW = 640f;
            }

            DdzUi.Place(mine.rectTransform, 0f, -145f, mineW, 32f);
            var mineFace = snap.Face[me];
            DdzUi.Avatar(root, mEntry.Sprite, mineFace, -mineW * 0.5f - 52f, -145f, 72f,
                snap.Turn == me && snap.Phase != DdzTable.PhaseOver);
            PlaceClock(root, font, snap, me, left, right, mineW);
            Hand(root, font, snap);

            if (snap.Phase == DdzTable.PhaseOver)
            {
                Result(root, font, snap, me);
            }
            else if (!mEntry.Trustee && snap.Turn == me && snap.Phase == DdzTable.PhaseBid)
            {
                BidButtons(root, font, snap);
            }
            else if (!mEntry.Trustee && snap.Turn == me && snap.Phase == DdzTable.PhasePlay)
            {
                PlayButtons(root, font, snap);
            }

            PlaceTrustee(root, font, snap);
            var back = DdzUi.Button(root, mEntry.Sprite, font, "返回", 28, new Color(0.16f, 0.22f, 0.2f, 1f), mEntry.Leave);
            DdzUi.Place(back.image.rectTransform, 820f, 470f, 180f, 56f);
        }

        private void SeatBox(Transform root, Font font, DdzSnapshot snap, int seat, float x, float y)
        {
            var on = snap.Turn == seat && snap.Phase != DdzTable.PhaseOver;
            var seatColor = on ? TurnColor : SeatColor;
            if (DdzArt.Table() != null)
            {
                seatColor.a = on ? 0.55f : 0.28f;
            }

            var face = seat >= 0 && seat < snap.Face.Length ? snap.Face[seat] : 0;
            DdzUi.Avatar(root, mEntry.Sprite, face, x, y + 28f, 88f, on);
            var box = DdzUi.Block(root, mEntry.Sprite, seatColor);
            DdzUi.Place(box.rectTransform, x, y - 52f, 250f, 72f);
            var text = NameOf(snap, seat) + "  " + Role(snap, seat) + "  " + snap.HandCount[seat] + "张";
            var label = DdzUi.Label(box.transform, font, text, 26);
            DdzUi.Stretch(label.rectTransform);
            BackColumn(root, font, snap.HandCount[seat], x, y - 88f);
        }

        /// <summary>这一家剩下的牌，从名字底下往下排，只露背面。top 是名字牌的底边。</summary>
        private void BackColumn(Transform root, Font font, int count, float x, float top)
        {
            if (count <= 0)
            {
                return;
            }

            var width = 56f;
            var height = 78f;
            var step = 15f;
            var n = count > 20 ? 20 : count;
            var y = top - 8f - width * 0.5f;
            for (var i = 0; i < n; i++)
            {
                Face(root, font, -1, x, y - i * step, width, height, false, false, SideTurn);
            }
        }

        /// <summary>倒计时贴在当前这一家旁边。顶上的提示不再带秒数。</summary>
        private void PlaceClock(Transform root, Font font, DdzSnapshot snap, int me, int left, int right, float mineW)
        {
            mClockText = null;
            mClockPlate = null;
            if (snap.Phase != DdzTable.PhaseBid && snap.Phase != DdzTable.PhasePlay)
            {
                return;
            }

            float x;
            float y;
            if (snap.Turn == left)
            {
                x = -810f + 44f + 14f + 44f;
                y = 278f;
            }
            else if (snap.Turn == right)
            {
                x = 810f - 44f - 14f - 44f;
                y = 278f;
            }
            else if (snap.Turn == me)
            {
                x = mineW * 0.5f + 14f + 44f;
                y = -145f;
            }
            else
            {
                return;
            }

            var sec = LeftSec(snap);
            var plate = DdzUi.Block(root, mEntry.Sprite, sec <= 5 ? ClockHot : ClockColor);
            DdzUi.Place(plate.rectTransform, x, y, 88f, 72f);
            mClockPlate = plate;
            mClockText = DdzUi.Label(plate.transform, font, sec + "秒", 30);
            mClockText.color = new Color(1f, 0.96f, 0.86f, 1f);
            DdzUi.Stretch(mClockText.rectTransform);
        }

        /// <summary>叫分和出牌时可以开托管。开了就盖住手牌，只留取消。</summary>
        private void PlaceTrustee(Transform root, Font font, DdzSnapshot snap)
        {
            if (snap.Phase != DdzTable.PhaseBid && snap.Phase != DdzTable.PhasePlay)
            {
                return;
            }

            if (!mEntry.Trustee)
            {
                var trustee = DdzUi.Button(root, mEntry.Sprite, font, "托管", 28, new Color(0.22f, 0.2f, 0.16f, 1f),
                    mEntry.ToggleTrustee);
                DdzUi.Place(trustee.image.rectTransform, -820f, 470f, 180f, 56f);
                return;
            }

            var mask = DdzUi.Block(root, mEntry.Sprite, new Color(0.02f, 0.06f, 0.05f, 0.55f));
            mask.raycastTarget = true;
            DdzUi.Place(mask.rectTransform, 0f, -300f, 1680f, 300f);
            var cancel = DdzUi.Button(root, mEntry.Sprite, font, "取消托管", 30, new Color(0.42f, 0.28f, 0.12f, 1f),
                mEntry.ToggleTrustee);
            DdzUi.Place(cancel.image.rectTransform, 0f, -250f, 240f, 72f);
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

                DdzUi.Place(button.image.rectTransform, -330f + i * 220f, -460f, 190f, 72f);
            }
        }

        private void PlayButtons(Transform root, Font font, DdzSnapshot snap)
        {
            var pass = DdzUi.Button(root, mEntry.Sprite, font, "不出", 32, new Color(0.28f, 0.28f, 0.3f, 1f),
                Pass);
            pass.interactable = snap.LastCount > 0;
            DdzUi.Place(pass.image.rectTransform, -280f, -460f, 200f, 72f);
            var hint = DdzUi.Button(root, mEntry.Sprite, font, "提示", 32, new Color(0.2f, 0.32f, 0.42f, 1f), Hint);
            DdzUi.Place(hint.image.rectTransform, 0f, -460f, 200f, 72f);
            var play = DdzUi.Button(root, mEntry.Sprite, font, "出牌", 32, new Color(0.16f, 0.38f, 0.26f, 1f), Play);
            DdzUi.Place(play.image.rectTransform, 280f, -460f, 200f, 72f);
        }

        private void Hand(Transform root, Font font, DdzSnapshot snap)
        {
            mHandN = 0;
            var n = snap.MineCount;
            if (n <= 0)
            {
                return;
            }

            var width = 86f;
            var height = 118f;
            mRestY = -318f;
            mLiftY = -268f;
            var step = n <= 1 ? 0f : (1520f - width) / (n - 1);
            if (step > width + 4f)
            {
                step = width + 4f;
            }

            var origin = -((n - 1) * step) * 0.5f;
            var canPick = !mEntry.Trustee && (snap.Phase == DdzTable.PhaseBid || snap.Phase == DdzTable.PhasePlay);
            for (var i = 0; i < n && i < mRect.Length; i++)
            {
                var card = snap.Mine[i];
                var lift = card >= 0 && card < mOn.Length && mOn[card];
                var image = Face(root, font, card, origin + i * step, lift ? mLiftY : mRestY, width, height, lift, canPick);
                mRect[i] = image.rectTransform;
                mHandImage[i] = image;
                mHandId[i] = card;
                if (canPick)
                {
                    var press = image.gameObject.AddComponent<DdzCardPress>();
                    press.View = this;
                    press.Index = i;
                }
            }

            mHandN = n < mRect.Length ? n : mRect.Length;
        }

        /// <summary>左右两家这一轮打出的牌，单张竖着，整排横着。间距保持 28。多了就再往下加一行。不出也放在这一排上。</summary>
        private void SideShown(Transform root, Font font, DdzSnapshot snap, int seat, float x, float y)
        {
            if (seat < 0 || seat >= snap.ShownCount.Length)
            {
                return;
            }

            if (snap.ShownPass[seat])
            {
                var pass = DdzUi.Label(root, font, "不出", 32);
                DdzUi.Place(pass.rectTransform, x, y, 160f, 40f);
                return;
            }

            var count = snap.ShownCount[seat];
            if (count <= 0)
            {
                return;
            }

            var kind = 0;
            if (DdzPattern.TryParse(snap.Shown[seat], count, out var pattern))
            {
                kind = pattern.Kind;
            }

            var width = 56f;
            var height = 78f;
            var wrap = 10;
            var rows = count > wrap ? 2 : 1;
            var titleY = y + height * 0.5f + 18f;
            if (rows == 2)
            {
                titleY = y + height * 0.42f + height * 0.5f + 18f;
            }

            var title = DdzUi.Label(root, font, DdzPattern.NameOf(kind), 22);
            DdzUi.Place(title.rectTransform, x, titleY, 180f, 28f);
            if (count <= wrap)
            {
                SideRow(root, font, snap.Shown[seat], 0, count, x, y, width, height);
                return;
            }

            var first = (count + 1) / 2;
            SideRow(root, font, snap.Shown[seat], 0, first, x, y + height * 0.42f, width, height);
            SideRow(root, font, snap.Shown[seat], first, count - first, x, y - height * 0.42f, width, height);
        }

        /// <summary>一排从左往右叠。单张竖着，间距保持 28。整排避开旁边剩下的牌背。</summary>
        private void SideRow(Transform root, Font font, int[] cards, int from, int count, float x, float y, float width,
            float height)
        {
            if (count <= 0)
            {
                return;
            }

            var step = 28f;
            var span = (count - 1) * step;
            var origin = x - span * 0.5f;
            var half = width * 0.5f;
            var minX = -760f + half;
            var maxX = 760f - half;
            if (origin < minX)
            {
                origin = minX;
            }

            if (origin + span > maxX)
            {
                origin = maxX - span;
            }

            for (var i = 0; i < count; i++)
            {
                Face(root, font, cards[from + i], origin + i * step, y, width, height, false, false);
            }
        }

        /// <summary>这一轮这一家打出的牌或不出，放在这一家旁边。两家都不要之后桌上会收掉。</summary>
        private void SeatShown(Transform root, Font font, DdzSnapshot snap, int seat, float x, float y, float span,
            float width, float height)
        {
            if (seat < 0 || seat >= snap.ShownCount.Length)
            {
                return;
            }

            if (snap.ShownPass[seat])
            {
                var pass = DdzUi.Label(root, font, "不出", 32);
                DdzUi.Place(pass.rectTransform, x, y, 160f, 40f);
                return;
            }

            var count = snap.ShownCount[seat];
            if (count <= 0)
            {
                return;
            }

            var kind = 0;
            if (DdzPattern.TryParse(snap.Shown[seat], count, out var pattern))
            {
                kind = pattern.Kind;
            }

            var wrap = span < 700f ? 10 : 14;
            var titleY = y + height * 0.5f + 18f;
            if (count > wrap)
            {
                titleY = y + height * 0.42f + height * 0.5f + 18f;
            }

            var title = DdzUi.Label(root, font, DdzPattern.NameOf(kind), 22);
            DdzUi.Place(title.rectTransform, x, titleY, span, 28f);
            if (count <= wrap)
            {
                Row(root, font, snap.Shown[seat], 0, count, x, y, span, width, height);
                return;
            }

            var first = (count + 1) / 2;
            Row(root, font, snap.Shown[seat], 0, first, x, y + height * 0.42f, span, width, height);
            Row(root, font, snap.Shown[seat], first, count - first, x, y - height * 0.42f, span, width, height);
        }

        private void Row(Transform root, Font font, int[] cards, int from, int count, float x, float y, float span,
            float width, float height)
        {
            if (count <= 0)
            {
                return;
            }

            var step = count <= 1 ? 0f : (span - width) / (count - 1);
            if (step > width + 4f)
            {
                step = width + 4f;
            }

            var origin = x - ((count - 1) * step) * 0.5f;
            for (var i = 0; i < count; i++)
            {
                Face(root, font, cards[from + i], origin + i * step, y, width, height, false, false);
            }
        }

        /// <summary>左右两家剩下的牌背顺时针横过来，竖着叠时还能看出是一张牌。</summary>
        private const float SideTurn = -90f;

        private Image Face(Transform root, Font font, int card, float x, float y, float width, float height, bool on,
            bool clickable)
        {
            return Face(root, font, card, x, y, width, height, on, clickable, 0f);
        }

        private Image Face(Transform root, Font font, int card, float x, float y, float width, float height, bool on,
            bool clickable, float turn)
        {
            var back = card < 0;
            var art = back ? DdzArt.Back() : DdzArt.Face(card);
            var color = art != null ? Color.white : back ? BackColor : on ? PickColor : CardColor;
            var image = DdzUi.Block(root, art != null ? art : mEntry.Sprite, color);
            image.preserveAspect = art != null;
            image.raycastTarget = clickable;
            DdzUi.Place(image.rectTransform, x, y, width, height);
            if (art == null && !(back && DdzArt.Back() != null))
            {
                PaintFace(image, font, card, width, back);
            }

            if (Mathf.Abs(turn) > 0.1f)
            {
                image.rectTransform.localEulerAngles = new Vector3(0f, 0f, turn);
            }

            return image;
        }

        private void PaintFace(Image image, Font font, int card, float width, bool back)
        {
            if (back)
            {
                var hidden = DdzUi.Label(image.transform, font, "牌", 28);
                DdzUi.Stretch(hidden.rectTransform);
                return;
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

        /// <summary>按住一张牌。</summary>
        public void PressDown(int index)
        {
            if (index < 0 || index >= mHandN)
            {
                return;
            }

            mSliding = true;
            mSlideFrom = index;
            mSlideTo = index;
            LiftRange();
        }

        /// <summary>划到另一张牌上。</summary>
        public void PressEnter(int index)
        {
            if (!mSliding || index < 0 || index >= mHandN)
            {
                return;
            }

            mSlideTo = index;
            LiftRange();
        }

        /// <summary>松手。没划开就点选这一张，划开了就按牌型抬起。</summary>
        public void PressUp()
        {
            if (!mSliding)
            {
                return;
            }

            mSliding = false;
            if (mSlideFrom == mSlideTo)
            {
                Toggle(mHandId[mSlideFrom]);
                return;
            }

            var lo = mSlideFrom < mSlideTo ? mSlideFrom : mSlideTo;
            var hi = mSlideFrom > mSlideTo ? mSlideFrom : mSlideTo;
            var buf = new int[20];
            var n = 0;
            for (var i = lo; i <= hi; i++)
            {
                buf[n++] = mHandId[i];
            }

            var target = default(DdzPattern);
            var snap = mEntry.Snap;
            if (snap.LastCount > 0)
            {
                DdzPattern.TryParse(snap.Last, snap.LastCount, out target);
            }

            var picked = new int[20];
            var count = DdzSlide.Pick(buf, n, target, picked);
            for (var i = 0; i < mOn.Length; i++)
            {
                mOn[i] = false;
            }

            for (var i = 0; i < count; i++)
            {
                var card = picked[i];
                if (card >= 0 && card < mOn.Length)
                {
                    mOn[card] = true;
                }
            }

            DdzAudio.Select();
            ApplyLift();
        }

        private void LiftRange()
        {
            var lo = mSlideFrom < mSlideTo ? mSlideFrom : mSlideTo;
            var hi = mSlideFrom > mSlideTo ? mSlideFrom : mSlideTo;
            for (var i = 0; i < mHandN; i++)
            {
                var image = mHandImage[i];
                if (image == null)
                {
                    continue;
                }

                image.color = i >= lo && i <= hi ? PickColor : Color.white;
            }
        }

        private void Toggle(int card)
        {
            if (card < 0 || card >= mOn.Length)
            {
                return;
            }

            mOn[card] = !mOn[card];
            DdzAudio.Select();
            ApplyLift();
        }

        /// <summary>只改手里牌的抬起和颜色，不拆整桌。</summary>
        private void ApplyLift()
        {
            for (var i = 0; i < mHandN; i++)
            {
                var rect = mRect[i];
                if (rect == null)
                {
                    continue;
                }

                var card = mHandId[i];
                var lift = card >= 0 && card < mOn.Length && mOn[card];
                var pos = rect.anchoredPosition;
                pos.y = lift ? mLiftY : mRestY;
                rect.anchoredPosition = pos;
                var image = mHandImage[i];
                if (image != null && DdzArt.Face(card) == null)
                {
                    image.color = lift ? PickColor : CardColor;
                }
                else if (image != null)
                {
                    image.color = Color.white;
                }
            }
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
                if (snap.LastCount > 0)
                {
                    Pass();
                }

                return;
            }

            mHint = target.Kind == 0 ? (mHint + 1) % moves.Count : moves.NextFollow(mHint);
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

            ApplyLift();
        }

        /// <summary>不出。已经抬起的牌先落回原位。</summary>
        private void Pass()
        {
            ClearPick();
            Refresh();
            mEntry.SubmitPass();
        }

        private void ClearPick()
        {
            for (var i = 0; i < mOn.Length; i++)
            {
                mOn[i] = false;
            }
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

        /// <summary>结束时盖在牌桌中间。三家的胜负和分数用快照里已经算好的。</summary>
        private void Result(Transform root, Font font, DdzSnapshot snap, int me)
        {
            var plate = DdzUi.Block(root, mEntry.Sprite, new Color(0.05f, 0.12f, 0.09f, 0.94f));
            DdzUi.Place(plate.rectTransform, 0f, 20f, 780f, 540f);
            var mine = me >= 0 && me < snap.Delta.Length ? snap.Delta[me] : 0;
            var titleText = mine > 0 ? "你赢了" : mine < 0 ? "你输了" : "平局";
            var title = DdzUi.Label(root, font, titleText, 72);
            title.color = mine > 0 ? new Color(1f, 0.86f, 0.35f) : mine < 0 ? new Color(1f, 0.48f, 0.4f) : Color.white;
            DdzUi.Place(title.rectTransform, 0f, 220f, 700f, 90f);
            var sub = DdzUi.Label(root, font, ResultLine(snap), 28);
            DdzUi.Place(sub.rectTransform, 0f, 150f, 700f, 40f);
            var y = 78f;
            for (var step = 0; step < 3; step++)
            {
                var seat = (me + step) % 3;
                var delta = seat >= 0 && seat < snap.Delta.Length ? snap.Delta[seat] : 0;
                var mark = delta > 0 ? "胜" : delta < 0 ? "负" : "平";
                var sign = delta > 0 ? "+" : "";
                var name = NameOf(snap, seat);
                if (seat == me)
                {
                    name += "（你）";
                }

                var face = seat >= 0 && seat < snap.Face.Length ? snap.Face[seat] : 0;
                DdzUi.Avatar(root, mEntry.Sprite, face, -280f, y, 48f, false);
                var line = DdzUi.Label(root, font,
                    name + "    " + Role(snap, seat) + "    " + mark + "    " + sign + delta, 36);
                line.color = delta > 0 ? new Color(1f, 0.86f, 0.35f) : delta < 0 ? new Color(1f, 0.55f, 0.42f) : Color.white;
                DdzUi.Place(line.rectTransform, 40f, y, 620f, 48f);
                y -= 64f;
            }

            if (mEntry.CanAgain)
            {
                var again = DdzUi.Button(root, mEntry.Sprite, font, "再来一局", 32,
                    new Color(0.42f, 0.32f, 0.14f, 1f), mEntry.Again);
                DdzUi.Place(again.image.rectTransform, 0f, -175f, 320f, 72f);
            }
            else
            {
                var wait = DdzUi.Label(root, font, "等待房主再开", 28);
                DdzUi.Place(wait.rectTransform, 0f, -175f, 500f, 44f);
            }
        }

        private static string ResultLine(DdzSnapshot snap)
        {
            var text = snap.Winner == 1 ? "地主胜" : "农民胜";
            if (snap.Spring == 1)
            {
                text += "    春天";
            }
            else if (snap.Spring == 2)
            {
                text += "    反春天";
            }

            text += "    " + snap.Bid + "分";
            if (snap.Bombs > 0)
            {
                text += "    " + snap.Bombs + "个炸弹";
            }

            return text;
        }

        private static string Status(DdzSnapshot snap, int me)
        {
            if (snap.Phase == DdzTable.PhaseOver)
            {
                return "";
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

    /// <summary>手牌上的按下、划过和松开。</summary>
    public sealed class DdzCardPress : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler
    {

        /// <summary>哪一桌。</summary>
        public DdzPlayView View;

        /// <summary>从左数第几张。</summary>
        public int Index;

        /// <summary>按住。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (View != null)
            {
                View.PressDown(Index);
            }
        }

        /// <summary>划过这张。没按住时不算。</summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (View == null || eventData.pointerPress == null)
            {
                return;
            }

            View.PressEnter(Index);
        }

        /// <summary>松开。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (View != null)
            {
                View.PressUp();
            }
        }
    }
}
