//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊局内。彩色箭头，底部缩放，放大后可拖动棋盘
//---

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WanBuGuo.Common;

namespace WanBuGuo.Client
{

    /// <summary>一关的画面。格子打开时生成，移走一条只拆这一条。</summary>
    public sealed class WanPlayView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
    {

        private WanEntry mEntry;
        private int mEpoch;
        private RectTransform mBoard;
        private RectTransform mWorld;
        private Text mStatus;
        private Text mTimer;
        private Text mLeft;
        private Text mComboText;
        private Image mComboPic;
        private Image[] mHearts;
        private Image mGuideIcon;
        private GameObject mHelp;
        private readonly Dictionary<int, SnakeView> mSnakeViews = new Dictionary<int, SnakeView>();
        private readonly List<SnakeAnim> mAnims = new List<SnakeAnim>();
        private readonly List<Image> mMarks = new List<Image>();
        private readonly List<HoleView> mHoles = new List<HoleView>();
        private readonly List<Image> mPortals = new List<Image>();
        private readonly List<int> mRay = new List<int>(64);
        private readonly List<Image> mRayViews = new List<Image>();
        private readonly List<Vector2> mPath = new List<Vector2>(64);
        private float mCell = 28f;
        private float mTime;
        private int mTimerShown = int.MinValue;
        private float mTimeLimit;
        private int mHeartsLeft;
        private int mHeartMax;
        private int mCrash;
        private int mHintUsed;
        private int mMoves;
        private bool mFirstClear;
        private int mCombo;
        private float mComboUntil;
        private bool mGuide;
        private bool mPaused;
        private bool mEnded;
        private bool mWinPending;
        private int mPressSnake = -1;
        private float mPressTime;
        private bool mHolding;
        private Vector2 mDragStart;
        private Vector2 mWorldStart;
        private bool mDragged;
        private float mPinch;
        private float mHoleClock;
        private int mHintSnake = -1;
        private float mHintUntil;
        private Slider mZoom;
        private const float ZoomMin = 1f;
        private const float ZoomMax = 3f;

        /// <summary>搭界面并画出这一关。</summary>
        public void Init(WanEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            var level = entry.Board.Level;
            var ease = !WanSave.IsCleared(entry.Index, WanLevels.Count);
            mHeartMax = ease ? level.Hearts * 3 : level.Hearts;
            mTime = ease ? level.TimeLimit * 3 : level.TimeLimit;
            mTimeLimit = mTime;
            mHeartsLeft = mHeartMax;
            mFirstClear = !WanSave.IsCleared(entry.Index, WanLevels.Count);
            var root = (RectTransform)transform;
            WanUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Art.ButtonDark != null ? entry.Art.ButtonDark : (entry.Art.Button != null ? entry.Art.Button : entry.Pixel);
            var backdrop = WanUi.Picture(root, entry.Pixel, new Color(0.24f, 0.27f, 0.38f), false);
            backdrop.raycastTarget = false;
            WanUi.Stretch(backdrop.rectTransform);

            if (entry.Art.Board != null)
            {
                var top = WanUi.Picture(root, entry.Art.Board, Color.white, false);
                WanUi.Place(top.rectTransform, 0f, 860f, 1080f, 220f);
            }

            var title = WanUi.Label(root, font, "关卡" + level.Stage + (level.Hard != 0 ? "  困难" : ""), 42);
            title.color = Color.white;
            WanUi.Place(title.rectTransform, 0f, 880f, 700f, 52f);

            mHearts = new Image[mHeartMax];
            var heartSize = mHeartMax > 5 ? 36f : 50f;
            var heartGap = mHeartMax > 5 ? 40f : 58f;
            var heartStart = mHeartMax > 5 ? -500f : -430f;
            for (var i = 0; i < mHearts.Length; i++)
            {
                var heart = WanUi.Picture(root, entry.Art.Heart != null ? entry.Art.Heart : entry.Pixel,
                    entry.Art.Heart != null ? Color.white : new Color(0.86f, 0.28f, 0.32f));
                WanUi.Place(heart.rectTransform, heartStart + i * heartGap, 812f, heartSize, heartSize);
                mHearts[i] = heart;
            }

            var timeBgSprite = entry.Art.TimeBgDark != null ? entry.Art.TimeBgDark : entry.Art.TimeBg;
            if (timeBgSprite != null)
            {
                var timeBg = WanUi.Picture(root, timeBgSprite, Color.white, false);
                WanUi.Place(timeBg.rectTransform, 340f, 812f, 210f, 56f);
            }

            var clockSprite = entry.Art.ClockDark != null ? entry.Art.ClockDark : entry.Art.Clock;
            if (clockSprite != null)
            {
                var clock = WanUi.Picture(root, clockSprite, Color.white);
                WanUi.Place(clock.rectTransform, 268f, 812f, 42f, 42f);
            }

            mTimer = WanUi.Label(root, font, FormatTime(mTime), 34);
            mTimer.color = Color.white;
            WanUi.Place(mTimer.rectTransform, 360f, 812f, 140f, 46f);

            if (entry.Art.CountBg != null)
            {
                var countBg = WanUi.Picture(root, entry.Art.CountBg, Color.white);
                WanUi.Place(countBg.rectTransform, -40f, 748f, 44f, 44f);
            }

            mLeft = WanUi.Label(root, font, "剩余 " + entry.Board.Left, 28);
            mLeft.color = Color.white;
            WanUi.Place(mLeft.rectTransform, 70f, 748f, 180f, 40f);

            mStatus = WanUi.Label(root, font, string.Empty, 28);
            mStatus.color = new Color(0.85f, 0.88f, 0.94f);
            WanUi.Place(mStatus.rectTransform, 0f, 708f, 800f, 40f);

            if (entry.Art.Combo != null)
            {
                mComboPic = WanUi.Picture(root, entry.Art.Combo, Color.white);
                WanUi.Place(mComboPic.rectTransform, -40f, 668f, 160f, 56f);
                mComboPic.enabled = false;
            }

            mComboText = WanUi.Label(root, font, string.Empty, 40);
            mComboText.color = new Color(0.92f, 0.42f, 0.18f);
            WanUi.Place(mComboText.rectTransform, 90f, 668f, 120f, 50f);

            var boardGo = new GameObject("Board", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image),
                typeof(RectMask2D));
            boardGo.transform.SetParent(root, false);
            mBoard = (RectTransform)boardGo.transform;
            WanUi.Place(mBoard, 0f, -30f, 1000f, 1280f);
            var boardImage = boardGo.GetComponent<Image>();
            boardImage.sprite = entry.Pixel;
            boardImage.color = new Color(0.24f, 0.27f, 0.38f, 0.01f);
            boardImage.raycastTarget = true;
            boardImage.type = Image.Type.Simple;
            boardImage.preserveAspect = false;
            var relay = boardGo.AddComponent<WanPlayRelay>();
            relay.Bind(this);

            var worldGo = new GameObject("World", typeof(RectTransform));
            worldGo.transform.SetParent(mBoard, false);
            mWorld = (RectTransform)worldGo.transform;
            mWorld.anchorMin = new Vector2(0.5f, 0.5f);
            mWorld.anchorMax = new Vector2(0.5f, 0.5f);
            mWorld.pivot = new Vector2(0.5f, 0.5f);
            FitBoard(level);
            DrawBoard(level);

            MakeTool(root, font, -400f, "提示", entry.Art.Hint, UseHint);
            BuildZoom(root, font);
            var guide = MakeTool(root, font, 400f, "辅助线", entry.Art.GuideOff, ToggleGuide);
            mGuideIcon = guide;

            var pause = WanUi.Button(root, sprite, font, "暂停", 28, Color.white, TogglePause);
            WanUi.Place((RectTransform)pause.transform, -430f, 880f, 150f, 64f);
            var home = WanUi.Button(root, sprite, font, "主页", 28, Color.white, () =>
            {
                entry.Audio.Click();
                entry.ShowHome();
            });
            WanUi.Place((RectTransform)home.transform, 430f, 880f, 150f, 64f);

            var helpSprite = entry.Art.HelpDark != null ? entry.Art.HelpDark : entry.Art.Help;
            if (helpSprite != null)
            {
                var help = WanUi.Button(root, helpSprite, font, string.Empty, 22, Color.white, ToggleHelp);
                WanUi.Place((RectTransform)help.transform, 430f, 748f, 64f, 64f);
            }
        }

        private void BuildZoom(RectTransform root, Font font)
        {
            if (mEntry.Art.ZoomBg != null)
            {
                var zoomBg = WanUi.Picture(root, mEntry.Art.ZoomBg, Color.white, false);
                WanUi.Place(zoomBg.rectTransform, 0f, -800f, 520f, 104f);
            }

            var minusSprite = mEntry.Art.ZoomMinus != null ? mEntry.Art.ZoomMinus : mEntry.Pixel;
            var minus = WanUi.Button(root, minusSprite, font, mEntry.Art.ZoomMinus != null ? string.Empty : "－", 36,
                mEntry.Art.ZoomMinus != null ? Color.white : new Color(0.35f, 0.40f, 0.52f),
                () => SetZoom(mWorld.localScale.x - 0.25f));
            WanUi.Place((RectTransform)minus.transform, -210f, -800f, 64f, 64f);
            var plusSprite = mEntry.Art.ZoomPlus != null ? mEntry.Art.ZoomPlus : mEntry.Pixel;
            var plus = WanUi.Button(root, plusSprite, font, mEntry.Art.ZoomPlus != null ? string.Empty : "＋", 36,
                mEntry.Art.ZoomPlus != null ? Color.white : new Color(0.35f, 0.40f, 0.52f),
                () => SetZoom(mWorld.localScale.x + 0.25f));
            WanUi.Place((RectTransform)plus.transform, 210f, -800f, 64f, 64f);

            var go = new GameObject("Zoom", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
            go.transform.SetParent(root, false);
            WanUi.Place((RectTransform)go.transform, 0f, -800f, 280f, 28f);
            var track = go.GetComponent<Image>();
            track.sprite = mEntry.Art.ZoomTrack != null ? mEntry.Art.ZoomTrack : mEntry.Pixel;
            track.color = mEntry.Art.ZoomTrack != null ? Color.white : new Color(0.18f, 0.20f, 0.28f);
            track.raycastTarget = true;
            track.type = Image.Type.Simple;
            track.preserveAspect = false;
            var fillArea = new GameObject("Fill", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            WanUi.Stretch((RectTransform)fillArea.transform);
            var fill = WanUi.Picture(fillArea.transform, mEntry.Pixel, new Color(0.45f, 0.82f, 0.72f, 0.35f), false);
            WanUi.Stretch(fill.rectTransform);
            var handleSprite = mEntry.Art.ZoomHandle != null ? mEntry.Art.ZoomHandle : mEntry.Pixel;
            var handle = WanUi.Picture(go.transform, handleSprite, Color.white, false);
            handle.raycastTarget = true;
            WanUi.Place(handle.rectTransform, 0f, 0f, 38f, 38f);
            mZoom = go.GetComponent<Slider>();
            mZoom.targetGraphic = handle;
            mZoom.fillRect = fill.rectTransform;
            mZoom.handleRect = handle.rectTransform;
            mZoom.direction = Slider.Direction.LeftToRight;
            mZoom.minValue = ZoomMin;
            mZoom.maxValue = ZoomMax;
            mZoom.value = 1f;
            mZoom.onValueChanged.AddListener(SetZoom);
        }

        private Image MakeTool(RectTransform root, Font font, float x, string title, Sprite icon, UnityEngine.Events.UnityAction click)
        {
            var bgSprite = mEntry.Art.ToolBlue != null ? mEntry.Art.ToolBlue : (mEntry.Art.ToolBg != null ? mEntry.Art.ToolBg : mEntry.Pixel);
            var go = new GameObject(title, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(root, false);
            var bg = go.GetComponent<Image>();
            bg.sprite = bgSprite;
            bg.color = Color.white;
            bg.preserveAspect = true;
            var button = go.GetComponent<Button>();
            button.targetGraphic = bg;
            button.onClick.AddListener(click);
            WanUi.Place((RectTransform)go.transform, x, -800f, 118f, 118f);
            Image iconImage = null;
            if (icon != null)
            {
                iconImage = WanUi.Picture(go.transform, icon, Color.white);
                WanUi.Place(iconImage.rectTransform, 0f, 8f, 62f, 62f);
            }

            var label = WanUi.Label(go.transform, font, title, 22);
            label.color = Color.white;
            WanUi.Place(label.rectTransform, 0f, -78f, 140f, 32f);
            return iconImage;
        }

        private void ToggleHelp()
        {
            mEntry.Audio.Click();
            if (mHelp != null)
            {
                Destroy(mHelp);
                mHelp = null;
                return;
            }

            var root = (RectTransform)transform;
            var mask = new GameObject("Help", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            mask.transform.SetParent(root, false);
            WanUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.55f);
            mask.GetComponent<Button>().onClick.AddListener(ToggleHelp);
            mHelp = mask;

            var panelSprite = mEntry.Art.ResultItemBg != null ? mEntry.Art.ResultItemBg : (mEntry.Art.ResultBg != null ? mEntry.Art.ResultBg : mEntry.Pixel);
            var panel = WanUi.Picture(mask.transform, panelSprite, Color.white, false);
            panel.raycastTarget = true;
            WanUi.Place(panel.rectTransform, 0f, 40f, 760f, 760f);

            var title = WanUi.Label(panel.transform, mEntry.Font, "玩法", 44);
            WanUi.Place(title.rectTransform, 0f, 300f, 400f, 56f);

            if (mEntry.Art.HintDemo != null)
            {
                var hint = WanUi.Picture(panel.transform, mEntry.Art.HintDemo, Color.white);
                WanUi.Place(hint.rectTransform, 0f, 140f, 280f, 220f);
            }

            var hintText = WanUi.Label(panel.transform, mEntry.Font, "提示会标出一条现在能走的箭头", 28);
            WanUi.Place(hintText.rectTransform, 0f, 10f, 640f, 40f);

            if (mEntry.Art.GuideDemo != null)
            {
                var guide = WanUi.Picture(panel.transform, mEntry.Art.GuideDemo, Color.white);
                WanUi.Place(guide.rectTransform, 0f, -140f, 280f, 220f);
            }

            var guideText = WanUi.Label(panel.transform, mEntry.Font, "辅助线画出各条箭头的前方", 28);
            WanUi.Place(guideText.rectTransform, 0f, -280f, 640f, 40f);
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            TickAnims();
            TickIdle();
            if (mPaused || mEnded)
            {
                return;
            }

            mTime -= Time.deltaTime;
            if (mTime < 0f)
            {
                mTime = 0f;
            }

            var shown = Mathf.CeilToInt(mTime);
            if (shown != mTimerShown)
            {
                mTimerShown = shown;
                mTimer.text = FormatTime(mTime);
            }
            if (mTime <= 0f)
            {
                End(false, "没有时间了");
                return;
            }

            if (mComboPic != null && mComboPic.enabled && Time.unscaledTime > mComboUntil)
            {
                mComboPic.enabled = false;
                mComboText.text = string.Empty;
            }

            if (mHintSnake >= 0 && Time.unscaledTime > mHintUntil)
            {
                mHintSnake = -1;
            }

            if (mHolding && mPressSnake >= 0 && Time.unscaledTime - mPressTime >= 0.35f)
            {
                ShowRay(mPressSnake, new Color(0.95f, 0.55f, 0.20f, 0.9f));
                mHolding = false;
            }

            if (Input.touchCount == 2)
            {
                var a = Input.GetTouch(0).position;
                var b = Input.GetTouch(1).position;
                var dist = Vector2.Distance(a, b);
                if (mPinch > 1f)
                {
                    SetZoom(mWorld.localScale.x * (dist / mPinch));
                }

                mPinch = dist;
            }
            else
            {
                mPinch = 0f;
            }

            if (mWinPending && mAnims.Count == 0)
            {
                mWinPending = false;
                End(true, "胜利");
            }
        }

        /// <summary>按下。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (mPaused || mEnded)
            {
                return;
            }

            mDragged = false;
            mDragStart = eventData.position;
            mWorldStart = mWorld.anchoredPosition;
            mPressSnake = HitSnake(eventData);
            mPressTime = Time.unscaledTime;
            mHolding = mPressSnake >= 0;
        }

        /// <summary>拖动棋盘。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (mPaused || mEnded)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mBoard, eventData.position, eventData.pressEventCamera,
                    out var now)
                || !RectTransformUtility.ScreenPointToLocalPointInRectangle(mBoard, mDragStart, eventData.pressEventCamera,
                    out var start))
            {
                return;
            }

            var delta = now - start;
            if (delta.sqrMagnitude > 36f)
            {
                mDragged = true;
                mHolding = false;
                if (!mGuide)
                {
                    ClearRay();
                }
            }

            mWorld.anchoredPosition = ClampPan(mWorldStart + delta);
        }

        /// <summary>松开。没拖动就点箭头。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            mHolding = false;
            if (!mGuide)
            {
                ClearRay();
            }

            if (mPaused || mEnded || mDragged || mPressSnake < 0)
            {
                mPressSnake = -1;
                return;
            }

            Tap(mPressSnake);
            mPressSnake = -1;
        }

        /// <summary>滚轮缩放。</summary>
        public void OnScroll(PointerEventData eventData)
        {
            SetZoom(mWorld.localScale.x * (eventData.scrollDelta.y > 0f ? 1.08f : 0.92f));
        }

        private void Tap(int snake)
        {
            var board = mEntry.Board;
            if (!board.Alive(snake) || IsBusy(snake))
            {
                return;
            }

            mRay.Clear();
            var can = board.TraceRay(snake, mRay);
            if (can)
            {
                var cells = new List<int>(board.Cells(snake));
                var ray = new List<int>(mRay);
                var giant = board.IsGiant(snake);
                if (!board.TryExit(snake))
                {
                    return;
                }

                mCombo++;
                mMoves++;
                if (giant)
                {
                    mEntry.Audio.GiantMove();
                }
                else if (board.Left == 0)
                {
                    mEntry.Audio.KeyMove();
                }
                else
                {
                    mEntry.Audio.Move();
                }

                mEntry.Audio.Combo(mCombo);
                ShowCombo();
                StartSlide(snake, cells, ray, giant);
                RefreshMarks();
                if (mGuide)
                {
                    DrawGuide();
                }

                RefreshLeft();
                mStatus.text = "剩余 " + board.Left;
                if (board.Left == 0)
                {
                    mWinPending = true;
                }
            }
            else
            {
                mCombo = 0;
                mCrash++;
                mHeartsLeft--;
                mEntry.Audio.Error();
                RefreshHearts();
                StartCrash(snake);
                mStatus.text = "前面挡住了";
                if (mHeartsLeft <= 0)
                {
                    End(false, "没有血量了");
                }
            }
        }

        private void UseHint()
        {
            if (mPaused || mEnded)
            {
                return;
            }

            mEntry.Audio.Click();
            var hint = mEntry.Board.FindHint();
            if (hint < 0)
            {
                mStatus.text = "现在没有能走的箭头";
                return;
            }

            mHintUsed++;
            mHintSnake = hint;
            mHintUntil = Time.unscaledTime + 1.4f;
            ShowRay(hint, new Color(0.25f, 0.55f, 0.92f, 0.9f));
            mStatus.text = "提示：这一条可以走";
        }

        private void ToggleGuide()
        {
            mEntry.Audio.Click();
            mGuide = !mGuide;
            if (mGuideIcon != null)
            {
                var icon = mGuide ? mEntry.Art.GuideOn : mEntry.Art.GuideOff;
                if (icon != null)
                {
                    mGuideIcon.sprite = icon;
                }
            }

            if (mGuide)
            {
                DrawGuide();
            }
            else
            {
                ClearRay();
            }
        }

        private void TogglePause()
        {
            mEntry.Audio.Click();
            mPaused = !mPaused;
            mStatus.text = mPaused ? "已暂停" : "点箭头移动";
        }

        private void End(bool win, string text)
        {
            if (mEnded)
            {
                return;
            }

            mEnded = true;
            mStatus.text = text;
            var firstClear = win && mFirstClear;
            if (win)
            {
                mEntry.Audio.Win();
                mEntry.MarkCleared();
            }
            else
            {
                mEntry.Audio.Fail();
            }

            var root = (RectTransform)transform;
            var mask = new GameObject("Result", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mask.transform.SetParent(root, false);
            WanUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.55f);

            if (win)
            {
                PlaceScatter(mask.transform);
            }

            var panelSprite = mEntry.Art.ResultBg != null ? mEntry.Art.ResultBg : (mEntry.Art.ResultItemBg != null ? mEntry.Art.ResultItemBg : mEntry.Pixel);
            var panel = WanUi.Picture(mask.transform, panelSprite, mEntry.Art.ResultBg != null ? Color.white : new Color(0.93f, 0.95f, 0.98f), false);
            panel.raycastTarget = true;
            WanUi.Place(panel.rectTransform, 0f, 90f, 820f, 628f);

            var closeCall = win && mTime <= Mathf.Max(15f, mTimeLimit * 0.1f);
            var perfect = win && mHeartsLeft >= mHeartMax;
            Sprite titleBadge = null;
            if (perfect)
            {
                titleBadge = mEntry.Art.ResultPerfect;
            }
            else if (closeCall)
            {
                titleBadge = mEntry.Art.ResultClose;
            }

            if (titleBadge != null)
            {
                var badge = WanUi.Picture(mask.transform, titleBadge, Color.white);
                WanUi.Place(badge.rectTransform, 0f, 470f, 560f, 140f);
            }
            else
            {
                var title = WanUi.Label(mask.transform, mEntry.Font, win ? "胜利" : text, 52);
                title.color = Color.white;
                WanUi.Place(title.rectTransform, 0f, 470f, 600f, 64f);
            }

            if (win && mEntry.Art.ResultTrophyGlow != null)
            {
                var glow = WanUi.Picture(panel.transform, mEntry.Art.ResultTrophyGlow, new Color(1f, 1f, 1f, 0.9f));
                WanUi.Place(glow.rectTransform, 0f, 70f, 280f, 280f);
            }
            else if (win && mEntry.Art.GlowBall != null)
            {
                var glow = WanUi.Picture(panel.transform, mEntry.Art.GlowBall, Color.white);
                WanUi.Place(glow.rectTransform, 0f, 70f, 260f, 260f);
            }

            Sprite center = null;
            if (win)
            {
                center = perfect && mEntry.Art.ResultTrophy2 != null ? mEntry.Art.ResultTrophy2 : mEntry.Art.ResultTrophy;
            }
            else if (text.IndexOf("时间") >= 0)
            {
                center = mEntry.Art.RebornTime != null ? mEntry.Art.RebornTime : mEntry.Art.ResultClock;
            }
            else
            {
                center = mEntry.Art.RebornHeart != null ? mEntry.Art.RebornHeart : mEntry.Art.ResultHeart;
            }

            if (center != null)
            {
                var pic = WanUi.Picture(panel.transform, center, Color.white);
                WanUi.Place(pic.rectTransform, 0f, 78f, win ? 250f : 180f, win ? 200f : 180f);
            }

            if (firstClear && mEntry.Art.ResultRecord != null)
            {
                var record = WanUi.Picture(panel.transform, mEntry.Art.ResultRecord, Color.white);
                WanUi.Place(record.rectTransform, 250f, 210f, 150f, 56f);
            }

            if (win && mEntry.Art.ResultLike != null)
            {
                var like = WanUi.Picture(panel.transform, mEntry.Art.ResultLike, Color.white);
                WanUi.Place(like.rectTransform, -250f, 200f, 78f, 74f);
            }

            var stars = 0;
            if (win)
            {
                stars = perfect ? 3 : (mHeartsLeft * 2 >= mHeartMax ? 2 : 1);
            }

            for (var i = 0; i < 3; i++)
            {
                var on = i < stars;
                var starSprite = on ? mEntry.Art.ResultStar : mEntry.Art.ResultStarOff;
                if (starSprite == null)
                {
                    continue;
                }

                var star = WanUi.Picture(panel.transform, starSprite, Color.white);
                WanUi.Place(star.rectTransform, (i - 1) * 92f, -168f, 64f, 62f);
            }

            var attempts = mMoves + mCrash;
            var accuracy = attempts <= 0 ? 100 : Mathf.RoundToInt(100f * mMoves / attempts);
            PlaceStat(panel.transform, -220f, -70f, mEntry.Art.ResultAccuracy, accuracy + "%");
            PlaceStat(panel.transform, 0f, -70f, mEntry.Art.ResultCrash, mCrash.ToString());
            PlaceStat(panel.transform, 220f, -70f, mEntry.Art.ResultHint, mHintUsed.ToString());

            if (win)
            {
                var timeSprite = mEntry.Art.ResultTimeBg != null ? mEntry.Art.ResultTimeBg : mEntry.Art.TimeBgDark;
                if (timeSprite != null)
                {
                    var timeBg = WanUi.Picture(panel.transform, timeSprite, Color.white, false);
                    WanUi.Place(timeBg.rectTransform, 0f, 230f, 180f, 48f);
                }

                var leftTime = WanUi.Label(panel.transform, mEntry.Font, "剩余 " + FormatTime(mTime), 26);
                leftTime.color = Color.white;
                WanUi.Place(leftTime.rectTransform, 0f, 230f, 170f, 40f);
            }

            var sprite = mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel;
            var buttonY = win && mEntry.HasNext() ? -280f : -320f;
            if (win && mEntry.HasNext())
            {
                var next = WanUi.Button(mask.transform, sprite, mEntry.Font, "下一关", 36, Color.white,
                    () =>
                    {
                        mEntry.Audio.Click();
                        mEntry.StartLevel(mEntry.Index + 1);
                    });
                WanUi.Place((RectTransform)next.transform, 0f, buttonY, 360f, 84f);
                buttonY -= 100f;
            }

            var again = WanUi.Button(mask.transform, sprite, mEntry.Font, "重玩本关", 36, Color.white,
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.Restart();
                });
            WanUi.Place((RectTransform)again.transform, 0f, buttonY, 360f, 84f);
            var home = WanUi.Button(mask.transform, sprite, mEntry.Font, "返回主页", 36, Color.white,
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.ShowHome();
                });
            WanUi.Place((RectTransform)home.transform, 0f, buttonY - 100f, 360f, 84f);
        }

        private void PlaceScatter(Transform parent)
        {
            var confetti = mEntry.Art.ResultConfetti;
            if (confetti != null)
            {
                var left = WanUi.Picture(parent, confetti, Color.white);
                WanUi.Place(left.rectTransform, -280f, 520f, 180f, 122f);
                var right = WanUi.Picture(parent, confetti, Color.white);
                WanUi.Place(right.rectTransform, 280f, 500f, 180f, 122f);
                right.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            }

            PlaceSpark(parent, mEntry.Art.FireworkStarYellow, -360f, 360f, 54f);
            PlaceSpark(parent, mEntry.Art.FireworkStar, 350f, 340f, 48f);
            PlaceSpark(parent, mEntry.Art.ResultLikeStar, -300f, 180f, 36f);
            PlaceSpark(parent, mEntry.Art.GlowBall, 320f, 200f, 42f);
            PlaceSpark(parent, mEntry.Art.GlowFade, 0f, 560f, 160f);
        }

        private static void PlaceSpark(Transform parent, Sprite sprite, float x, float y, float size)
        {
            if (sprite == null)
            {
                return;
            }

            var pic = WanUi.Picture(parent, sprite, Color.white);
            WanUi.Place(pic.rectTransform, x, y, size, size);
        }

        private void PlaceStat(Transform parent, float x, float y, Sprite icon, string value)
        {
            if (icon != null)
            {
                var pic = WanUi.Picture(parent, icon, Color.white);
                WanUi.Place(pic.rectTransform, x - 36f, y, 36f, 36f);
            }

            var label = WanUi.Label(parent, mEntry.Font, value, 28);
            WanUi.Place(label.rectTransform, x + 28f, y, 90f, 36f);
        }

        private void RefreshLeft()
        {
            if (mLeft != null)
            {
                mLeft.text = "剩余 " + mEntry.Board.Left;
            }
        }

        private void FitBoard(WanLevel level)
        {
            var maxW = 960f / Mathf.Max(1, level.Width);
            var maxH = 1200f / Mathf.Max(1, level.Height);
            mCell = Mathf.Clamp(Mathf.Min(maxW, maxH), 10f, 42f);
            mWorld.sizeDelta = new Vector2(level.Width * mCell, level.Height * mCell);
            mWorld.anchoredPosition = Vector2.zero;
            mWorld.localScale = Vector3.one;
        }

        private void DrawBoard(WanLevel level)
        {
            RefreshMarks();
            for (var i = 0; i < level.Snakes.Count; i++)
            {
                DrawSnake(i);
            }
        }

        private void DrawSnake(int snake)
        {
            var board = mEntry.Board;
            var cells = board.Cells(snake);
            var view = BuildSnake(snake, cells, board.IsGiant(snake), false);
            mSnakeViews[snake] = view;
        }

        private SnakeView BuildSnake(int snake, List<int> cells, bool giant, bool red)
        {
            var view = new SnakeView();
            view.Snake = snake;
            view.Giant = giant;
            view.Points = new List<Vector2>(cells.Count);
            var width = mEntry.Board.Level.Width;
            for (var i = cells.Count - 1; i >= 0; i--)
            {
                view.Points.Add(CellPos(cells[i] % width, cells[i] / width));
            }

            var headSprite = HeadSprite(giant);
            var thick = LineThick(giant);
            var bodyCount = view.Points.Count + 1;
            for (var i = 0; i < bodyCount; i++)
            {
                var image = WanUi.Picture(mWorld, mEntry.Pixel, Color.white, false);
                view.Bodies.Add(image);
            }

            var joinSprite = mEntry.Circle != null ? mEntry.Circle : mEntry.Pixel;
            for (var i = 0; i < view.Points.Count; i++)
            {
                var image = WanUi.Picture(mWorld, joinSprite, Color.white);
                view.Dots.Add(image);
            }

            view.Head = WanUi.Picture(mWorld, headSprite != null ? headSprite : mEntry.Pixel, Color.white);
            view.Color = SnakeColor(snake);
            ApplyTint(view, red ? new Color(0.95f, 0.22f, 0.28f) : view.Color);
            LayoutSnake(view, view.Points, thick);
            return view;
        }

        private float LineThick(bool giant)
        {
            return giant ? mCell * 0.40f : mCell * 0.28f;
        }

        private static readonly Color[] Palette =
        {
            new Color(1.00f, 0.48f, 0.22f),
            new Color(0.98f, 0.84f, 0.18f),
            new Color(0.42f, 0.86f, 0.28f),
            new Color(0.22f, 0.82f, 0.78f),
            new Color(0.28f, 0.62f, 0.98f),
            new Color(0.62f, 0.42f, 1.00f),
            new Color(0.96f, 0.38f, 0.72f),
            new Color(0.28f, 0.90f, 0.48f),
            new Color(0.78f, 0.92f, 0.22f),
            new Color(0.38f, 0.78f, 1.00f),
            new Color(1.00f, 0.42f, 0.52f),
            new Color(0.86f, 0.48f, 1.00f)
        };

        private static Color SnakeColor(int snake)
        {
            return Palette[snake % Palette.Length];
        }

        private static void ApplyTint(SnakeView view, Color color)
        {
            for (var i = 0; i < view.Bodies.Count; i++)
            {
                view.Bodies[i].color = color;
            }

            for (var i = 0; i < view.Dots.Count; i++)
            {
                view.Dots[i].color = color;
            }

            if (view.Head != null)
            {
                view.Head.color = color;
            }
        }

        private Sprite HeadSprite(bool giant)
        {
            if (giant && mEntry.Art.Giant != null)
            {
                return mEntry.Art.Giant;
            }

            if (mEntry.Art.Arrow != null)
            {
                return mEntry.Art.Arrow;
            }

            return mEntry.Art.Giant != null ? mEntry.Art.Giant : mEntry.Art.Head;
        }

        private void LayoutSnake(SnakeView view, List<Vector2> points, float thick)
        {
            if (points.Count < 2)
            {
                return;
            }

            for (var i = 0; i < view.Bodies.Count; i++)
            {
                var on = i < points.Count - 1;
                view.Bodies[i].enabled = on;
                if (!on)
                {
                    continue;
                }

                var padStart = i == 0 ? thick * 0.5f : 0f;
                PlaceSegment(view.Bodies[i].rectTransform, points[i], points[i + 1], thick, padStart, 0f);
            }

            var join = 0;
            for (var i = 1; i < points.Count - 1 && join < view.Dots.Count; i++)
            {
                if (!IsTurn(points[i - 1], points[i], points[i + 1]))
                {
                    continue;
                }

                view.Dots[join].enabled = true;
                WanUi.Place(view.Dots[join].rectTransform, points[i].x, points[i].y, thick, thick);
                join++;
            }

            for (var i = join; i < view.Dots.Count; i++)
            {
                view.Dots[i].enabled = false;
            }

            var head = points[points.Count - 1];
            var neck = points[points.Count - 2];
            var dx = head.x - neck.x;
            var dy = head.y - neck.y;
            var size = view.Giant ? mCell * 0.78f : mCell * 0.52f;
            if (mHintSnake == view.Snake)
            {
                size *= 1.08f + 0.06f * Mathf.Sin(Time.unscaledTime * 10f);
            }

            WanUi.Place(view.Head.rectTransform, head.x, head.y, size, size);
            view.Head.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg - 90f);
        }

        private void PlaceSegment(RectTransform rect, Vector2 a, Vector2 b, float thick, float padStart, float padEnd)
        {
            var delta = b - a;
            var dist = delta.magnitude;
            var len = dist + padStart + padEnd;
            var mid = (a + b) * 0.5f;
            if (dist > 0.01f && (padStart > 0f || padEnd > 0f))
            {
                mid += delta / dist * ((padEnd - padStart) * 0.5f);
            }

            WanUi.Place(rect, mid.x, mid.y, Mathf.Max(len, thick * 0.2f), thick);
            rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        }

        private static bool IsTurn(Vector2 a, Vector2 b, Vector2 c)
        {
            var ax = b.x - a.x;
            var ay = b.y - a.y;
            var bx = c.x - b.x;
            var by = c.y - b.y;
            return Mathf.Abs(ax * by - ay * bx) > 0.01f;
        }

        private void StartSlide(int snake, List<int> cells, List<int> ray, bool giant)
        {
            if (!mSnakeViews.TryGetValue(snake, out var view))
            {
                view = BuildSnake(snake, cells, giant, false);
            }
            else
            {
                mSnakeViews.Remove(snake);
            }

            BuildPath(cells, ray, mPath);
            var anim = new SnakeAnim();
            anim.View = view;
            anim.Path = new List<Vector2>(mPath);
            anim.Count = view.Points.Count;
            anim.Slide = true;
            anim.Duration = Mathf.Clamp(0.07f * (ray.Count + cells.Count + 2), 0.28f, 0.95f);
            mAnims.Add(anim);
        }

        private void StartCrash(int snake)
        {
            if (!mSnakeViews.TryGetValue(snake, out var view) || IsBusy(snake))
            {
                return;
            }

            Recolor(view, true);
            var anim = new SnakeAnim();
            anim.View = view;
            anim.Crash = true;
            anim.Count = view.Points.Count;
            anim.Home = new List<Vector2>(view.Points);
            anim.Duration = 0.32f;
            WanPath.Face(mEntry.Board.Cells(snake), mEntry.Board.Level.Width, out var dx, out var dy);
            anim.Lunge = new Vector2(dx, dy) * (mCell * 0.42f);
            mAnims.Add(anim);
        }

        private void Recolor(SnakeView view, bool red)
        {
            ApplyTint(view, red ? new Color(0.95f, 0.28f, 0.32f) : view.Color);
        }

        private void BuildPath(List<int> cells, List<int> ray, List<Vector2> path)
        {
            path.Clear();
            var width = mEntry.Board.Level.Width;
            var height = mEntry.Board.Level.Height;
            for (var i = cells.Count - 1; i >= 0; i--)
            {
                path.Add(CellPos(cells[i] % width, cells[i] / width));
            }

            for (var i = 0; i < ray.Count; i++)
            {
                path.Add(CellPos(ray[i] % width, ray[i] / width));
            }

            WanPath.Face(cells, width, out var dx, out var dy);
            var last = path[path.Count - 1];
            var extra = cells.Count + 2;
            for (var i = 1; i <= extra; i++)
            {
                path.Add(last + new Vector2(dx, dy) * (mCell * i));
            }

            if (ray.Count == 0)
            {
                var head = cells[0];
                var x = head % width + dx;
                var y = head / width + dy;
                path.Add(CellPos(x, y));
            }
        }

        private void TickAnims()
        {
            for (var i = mAnims.Count - 1; i >= 0; i--)
            {
                var anim = mAnims[i];
                anim.Time += Time.deltaTime;
                var t = Mathf.Clamp01(anim.Time / anim.Duration);
                if (anim.Slide)
                {
                    SampleSlide(anim, t);
                    if (t >= 1f)
                    {
                        DestroySnake(anim.View);
                        mAnims.RemoveAt(i);
                    }
                }
                else if (anim.Crash)
                {
                    SampleCrash(anim, t);
                    if (t >= 1f)
                    {
                        Recolor(anim.View, false);
                        LayoutSnake(anim.View, anim.Home, LineThick(anim.View.Giant));
                        mAnims.RemoveAt(i);
                    }
                }
            }
        }

        private void SampleSlide(SnakeAnim anim, float t)
        {
            var path = anim.Path;
            var count = anim.Count;
            var travel = (path.Count - count) * t;
            var thick = LineThick(anim.View.Giant);
            FillSlidePoints(path, travel, count, anim.View.Points);
            LayoutSnake(anim.View, anim.View.Points, thick);
        }

        private void SampleCrash(SnakeAnim anim, float t)
        {
            var wave = t < 0.45f ? t / 0.45f : 1f - (t - 0.45f) / 0.55f;
            var thick = LineThick(anim.View.Giant);
            anim.View.Points.Clear();
            for (var i = 0; i < anim.Home.Count; i++)
            {
                var push = i == anim.Home.Count - 1 ? 1f : 0.35f;
                anim.View.Points.Add(anim.Home[i] + anim.Lunge * (wave * push));
            }

            LayoutSnake(anim.View, anim.View.Points, thick);
        }

        private static void FillSlidePoints(List<Vector2> path, float travel, int count, List<Vector2> points)
        {
            points.Clear();
            var tail = travel;
            var head = travel + count - 1;
            points.Add(SamplePath(path, tail));
            var first = Mathf.FloorToInt(tail) + 1;
            var last = Mathf.CeilToInt(head) - 1;
            for (var i = first; i <= last && i < path.Count; i++)
            {
                if (i > tail + 0.001f && i < head - 0.001f)
                {
                    points.Add(path[i]);
                }
            }

            points.Add(SamplePath(path, head));
        }

        private static Vector2 SamplePath(List<Vector2> path, float index)
        {
            if (path.Count == 0)
            {
                return Vector2.zero;
            }

            if (index <= 0f)
            {
                return path[0];
            }

            var last = path.Count - 1;
            if (index >= last)
            {
                return path[last];
            }

            var i = Mathf.FloorToInt(index);
            var f = index - i;
            return Vector2.Lerp(path[i], path[i + 1], f);
        }

        private void TickIdle()
        {
            mHoleClock += Time.deltaTime;
            var frame = Mathf.FloorToInt(mHoleClock / 0.12f) % 4;
            var pulse = 0.92f + 0.08f * Mathf.Sin(Time.unscaledTime * 3.2f);
            for (var i = 0; i < mHoles.Count; i++)
            {
                var hole = mHoles[i];
                if (hole.Swirl != null && mEntry.Art.HoleFrames[frame] != null)
                {
                    hole.Swirl.sprite = mEntry.Art.HoleFrames[frame];
                    hole.Swirl.rectTransform.localEulerAngles = new Vector3(0f, 0f, mHoleClock * 40f);
                }

                if (hole.Glow != null)
                {
                    hole.Glow.rectTransform.localScale = new Vector3(pulse, pulse, 1f);
                }
            }

            var portalPulse = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 4.4f);
            for (var i = 0; i < mPortals.Count; i++)
            {
                mPortals[i].rectTransform.localScale = new Vector3(portalPulse, portalPulse, 1f);
            }

            if (mHintSnake >= 0 && mSnakeViews.TryGetValue(mHintSnake, out var hintView))
            {
                LayoutSnake(hintView, hintView.Points, LineThick(hintView.Giant));
            }
        }

        private void DestroySnake(SnakeView view)
        {
            for (var i = 0; i < view.Bodies.Count; i++)
            {
                Destroy(view.Bodies[i].gameObject);
            }

            for (var i = 0; i < view.Dots.Count; i++)
            {
                Destroy(view.Dots[i].gameObject);
            }

            if (view.Head != null)
            {
                Destroy(view.Head.gameObject);
            }
        }

        private bool IsBusy(int snake)
        {
            for (var i = 0; i < mAnims.Count; i++)
            {
                if (mAnims[i].Crash && mAnims[i].View.Snake == snake)
                {
                    return true;
                }
            }

            return false;
        }

        private void RefreshMarks()
        {
            for (var i = 0; i < mMarks.Count; i++)
            {
                Destroy(mMarks[i].gameObject);
            }

            mMarks.Clear();
            mHoles.Clear();
            mPortals.Clear();
            var board = mEntry.Board;
            var level = board.Level;
            for (var i = 0; i < level.BlockIndex.Count; i++)
            {
                if (!board.BlockAlive(i, out var left))
                {
                    continue;
                }

                Sprite sprite = mEntry.Art.Block;
                if (left <= 1 && mEntry.Art.BlockGlow != null)
                {
                    sprite = mEntry.Art.BlockGlow;
                }
                else if (left <= 2 && mEntry.Art.BlockRed != null)
                {
                    sprite = mEntry.Art.BlockRed;
                }

                AddMark(level.BlockIndex[i], sprite, new Color(0.22f, 0.22f, 0.24f), left.ToString(), mCell * 0.86f);
            }

            for (var i = 0; i < level.Holes.Count; i++)
            {
                AddHole(level.Holes[i]);
            }

            for (var i = 0; i < level.Pipes.Count; i++)
            {
                if (!board.PipeAlive(i))
                {
                    continue;
                }

                AddPipe(level.Pipes[i]);
            }

            for (var i = 0; i < level.PortalA.Count; i++)
            {
                AddPortal(level.PortalA[i], mEntry.Art.Portal);
                AddPortal(level.PortalB[i], mEntry.Art.PortalB != null ? mEntry.Art.PortalB : mEntry.Art.Portal);
            }
        }

        private void AddHole(int cell)
        {
            var x = cell % mEntry.Board.Level.Width;
            var y = cell / mEntry.Board.Level.Width;
            var hole = new HoleView();
            if (mEntry.Art.HoleGlow != null)
            {
                hole.Glow = WanUi.Picture(mWorld, mEntry.Art.HoleGlow, Color.white);
                PlaceCell(hole.Glow.rectTransform, x, y, mCell * 1.15f);
                mMarks.Add(hole.Glow);
            }

            var swirl = mEntry.Art.HoleFrames[0] != null ? mEntry.Art.HoleFrames[0] : mEntry.Art.Hole;
            hole.Swirl = WanUi.Picture(mWorld, swirl != null ? swirl : mEntry.Pixel,
                swirl != null ? Color.white : new Color(0.18f, 0.08f, 0.28f));
            PlaceCell(hole.Swirl.rectTransform, x, y, mCell * 0.92f);
            mMarks.Add(hole.Swirl);
            mHoles.Add(hole);
        }

        private void AddPipe(int[] path)
        {
            var width = mEntry.Board.Level.Width;
            for (var c = 0; c < path.Length; c++)
            {
                var cell = path[c];
                var x = cell % width;
                var y = cell / width;
                var prev = c > 0 ? path[c - 1] : cell;
                var next = c + 1 < path.Length ? path[c + 1] : cell;
                var dx1 = c > 0 ? x - prev % width : next % width - x;
                var dy1 = c > 0 ? y - prev / width : next / width - y;
                var dx2 = c + 1 < path.Length ? next % width - x : dx1;
                var dy2 = c + 1 < path.Length ? next / width - y : dy1;
                var turn = c > 0 && c + 1 < path.Length && (dx1 != dx2 || dy1 != dy2);
                var sprite = turn
                    ? (mEntry.Art.PipeL != null ? mEntry.Art.PipeL : mEntry.Art.Pipe)
                    : mEntry.Art.Pipe;
                var image = WanUi.Picture(mWorld, sprite != null ? sprite : mEntry.Pixel,
                    sprite != null ? Color.white : new Color(0.35f, 0.55f, 0.78f));
                PlaceCell(image.rectTransform, x, y, mCell * 0.92f);
                image.rectTransform.localEulerAngles = new Vector3(0f, 0f, PipeAngle(dx1, dy1, dx2, dy2, turn));
                mMarks.Add(image);
            }
        }

        private void AddPortal(int cell, Sprite sprite)
        {
            var image = WanUi.Picture(mWorld, sprite != null ? sprite : mEntry.Pixel,
                sprite != null ? Color.white : new Color(0.55f, 0.32f, 0.78f));
            var x = cell % mEntry.Board.Level.Width;
            var y = cell / mEntry.Board.Level.Width;
            PlaceCell(image.rectTransform, x, y, mCell * 0.95f);
            mMarks.Add(image);
            mPortals.Add(image);
        }

        private void AddMark(int cell, Sprite sprite, Color color, string text, float size)
        {
            var image = WanUi.Picture(mWorld, sprite != null ? sprite : mEntry.Pixel,
                sprite != null ? Color.white : color);
            var x = cell % mEntry.Board.Level.Width;
            var y = cell / mEntry.Board.Level.Width;
            PlaceCell(image.rectTransform, x, y, size);
            mMarks.Add(image);
            if (!string.IsNullOrEmpty(text))
            {
                var label = WanUi.Label(image.transform, mEntry.Font, text, Mathf.Max(14, Mathf.RoundToInt(mCell * 0.42f)));
                label.color = Color.white;
                WanUi.Stretch(label.rectTransform);
            }
        }

        private void ShowRay(int snake, Color color)
        {
            if (!mGuide)
            {
                ClearRay();
            }

            mRay.Clear();
            TraceAny(snake, mRay);
            DrawRay(mRay, color, mCell * 0.28f);
        }

        private void DrawGuide()
        {
            ClearRay();
            var board = mEntry.Board;
            for (var s = 0; s < board.Level.Snakes.Count; s++)
            {
                if (!board.Alive(s))
                {
                    continue;
                }

                mRay.Clear();
                TraceAny(s, mRay);
                DrawRay(mRay, new Color(0.55f, 0.55f, 0.55f, 0.7f), mCell * 0.16f);
            }
        }

        private void DrawRay(List<int> ray, Color color, float size)
        {
            var mark = mEntry.Art.ArrowMark;
            for (var i = 0; i < ray.Count; i++)
            {
                var sprite = mark != null ? mark : (mEntry.Art.Dot != null ? mEntry.Art.Dot : mEntry.Pixel);
                var image = WanUi.Picture(mWorld, sprite, mark != null ? color : color);
                var cell = ray[i];
                PlaceCell(image.rectTransform, cell % mEntry.Board.Level.Width, cell / mEntry.Board.Level.Width, size);
                mRayViews.Add(image);
            }
        }

        private void TraceAny(int snake, List<int> ray)
        {
            ray.Clear();
            var board = mEntry.Board;
            if (!board.Alive(snake))
            {
                return;
            }

            var width = board.Level.Width;
            var height = board.Level.Height;
            WanPath.Face(board.Cells(snake), width, out var dx, out var dy);
            var head = board.Cells(snake)[0];
            var x = head % width + dx;
            var y = head / width + dy;
            var steps = 0;
            while (x >= 0 && y >= 0 && x < width && y < height && steps < width * height)
            {
                steps++;
                var cell = y * width + x;
                ray.Add(cell);
                if (board.IsHole(cell) || board.PipeAt(cell) >= 0 || board.PortalOther(cell) >= 0
                    || board.IsBlock(cell) || board.OwnerAt(cell) >= 0)
                {
                    return;
                }

                x += dx;
                y += dy;
            }
        }

        private void ClearRay()
        {
            for (var i = 0; i < mRayViews.Count; i++)
            {
                Destroy(mRayViews[i].gameObject);
            }

            mRayViews.Clear();
        }

        private int HitSnake(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mWorld, eventData.position, eventData.pressEventCamera,
                    out var local))
            {
                return -1;
            }

            var level = mEntry.Board.Level;
            var x = Mathf.FloorToInt(local.x / mCell + level.Width * 0.5f);
            var y = Mathf.FloorToInt(local.y / mCell + level.Height * 0.5f);
            if (x < 0 || y < 0 || x >= level.Width || y >= level.Height)
            {
                return -1;
            }

            return mEntry.Board.SnakeAt(y * level.Width + x);
        }

        private Vector2 CellPos(int x, int y)
        {
            var level = mEntry.Board.Level;
            var px = (x + 0.5f - level.Width * 0.5f) * mCell;
            var py = (y + 0.5f - level.Height * 0.5f) * mCell;
            return new Vector2(px, py);
        }

        private void PlaceCell(RectTransform rect, int x, int y, float size)
        {
            var pos = CellPos(x, y);
            WanUi.Place(rect, pos.x, pos.y, size, size);
        }

        private void SetZoom(float scale)
        {
            scale = Mathf.Clamp(scale, ZoomMin, ZoomMax);
            mWorld.localScale = new Vector3(scale, scale, 1f);
            mWorld.anchoredPosition = ClampPan(mWorld.anchoredPosition);
            if (mZoom != null && !Mathf.Approximately(mZoom.value, scale))
            {
                mZoom.SetValueWithoutNotify(scale);
            }
        }

        private Vector2 ClampPan(Vector2 pos)
        {
            var scale = mWorld.localScale.x;
            var board = mBoard.rect.size;
            var world = mWorld.sizeDelta * scale;
            var limitX = Mathf.Max(0f, (world.x - board.x) * 0.5f + 24f);
            var limitY = Mathf.Max(0f, (world.y - board.y) * 0.5f + 24f);
            pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
            pos.y = Mathf.Clamp(pos.y, -limitY, limitY);
            return pos;
        }

        private void RefreshHearts()
        {
            for (var i = 0; i < mHearts.Length; i++)
            {
                var on = i < mHeartsLeft;
                if (on)
                {
                    mHearts[i].sprite = mEntry.Art.Heart != null ? mEntry.Art.Heart : mEntry.Pixel;
                    mHearts[i].color = mEntry.Art.Heart != null ? Color.white : new Color(0.86f, 0.28f, 0.32f);
                }
                else
                {
                    var off = mEntry.Art.HeartBreak != null ? mEntry.Art.HeartBreak : mEntry.Art.HeartOff;
                    mHearts[i].sprite = off != null ? off : mEntry.Pixel;
                    mHearts[i].color = off != null ? Color.white : new Color(0.55f, 0.52f, 0.48f);
                }
            }
        }

        private void ShowCombo()
        {
            if (mCombo < 2)
            {
                return;
            }

            if (mComboPic != null)
            {
                mComboPic.enabled = true;
            }

            mComboText.text = "x" + mCombo;
            mComboUntil = Time.unscaledTime + 0.9f;
        }

        private static float PipeAngle(int dx1, int dy1, int dx2, int dy2, bool turn)
        {
            if (!turn)
            {
                if (dx1 != 0)
                {
                    return 0f;
                }

                return 90f;
            }

            if ((dx1 > 0 && dy2 > 0) || (dy1 < 0 && dx2 < 0))
            {
                return 0f;
            }

            if ((dx1 > 0 && dy2 < 0) || (dy1 > 0 && dx2 < 0))
            {
                return 90f;
            }

            if ((dx1 < 0 && dy2 < 0) || (dy1 > 0 && dx2 > 0))
            {
                return 180f;
            }

            return -90f;
        }

        private static string FormatTime(float seconds)
        {
            var total = Mathf.CeilToInt(seconds);
            var m = total / 60;
            var s = total % 60;
            return m + ":" + (s < 10 ? "0" : "") + s;
        }

        private sealed class SnakeView
        {
            public int Snake;
            public bool Giant;
            public Color Color = Color.white;
            public Image Head;
            public readonly List<Image> Bodies = new List<Image>();
            public readonly List<Image> Dots = new List<Image>();
            public List<Vector2> Points;
        }

        private sealed class SnakeAnim
        {
            public SnakeView View;
            public List<Vector2> Path;
            public List<Vector2> Home;
            public Vector2 Lunge;
            public int Count;
            public float Time;
            public float Duration;
            public bool Slide;
            public bool Crash;
        }

        private sealed class HoleView
        {
            public Image Glow;
            public Image Swirl;
        }
    }

    /// <summary>把棋盘上的指针事件转给局内。</summary>
    public sealed class WanPlayRelay : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
    {

        private WanPlayView mView;

        /// <summary>绑到局内。</summary>
        public void Bind(WanPlayView view)
        {
            mView = view;
        }

        /// <summary>按下。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            mView.OnPointerDown(eventData);
        }

        /// <summary>拖动。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            mView.OnDrag(eventData);
        }

        /// <summary>松开。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            mView.OnPointerUp(eventData);
        }

        /// <summary>滚轮。</summary>
        public void OnScroll(PointerEventData eventData)
        {
            mView.OnScroll(eventData);
        }
    }
}
