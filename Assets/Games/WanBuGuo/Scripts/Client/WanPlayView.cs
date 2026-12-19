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
        private Text mComboText;
        private Image mComboPic;
        private Image[] mHearts;
        private Image mGuideIcon;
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
        private int mHeartsLeft;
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
            mTime = level.TimeLimit;
            mHeartsLeft = level.Hearts;
            var root = (RectTransform)transform;
            WanUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Art.Button != null ? entry.Art.Button : entry.Pixel;
            var backdrop = WanUi.Picture(root, entry.Pixel, new Color(0.24f, 0.27f, 0.38f), false);
            backdrop.raycastTarget = false;
            WanUi.Stretch(backdrop.rectTransform);

            var title = WanUi.Label(root, font, "关卡" + level.Stage + (level.Hard != 0 ? "  困难" : ""), 42);
            title.color = Color.white;
            WanUi.Place(title.rectTransform, 0f, 880f, 700f, 52f);

            mHearts = new Image[level.Hearts];
            for (var i = 0; i < mHearts.Length; i++)
            {
                var heart = WanUi.Picture(root, entry.Art.Heart != null ? entry.Art.Heart : entry.Pixel,
                    entry.Art.Heart != null ? Color.white : new Color(0.86f, 0.28f, 0.32f));
                WanUi.Place(heart.rectTransform, -430f + i * 58f, 812f, 50f, 50f);
                mHearts[i] = heart;
            }

            if (entry.Art.TimeBg != null)
            {
                var timeBg = WanUi.Picture(root, entry.Art.TimeBg, Color.white, false);
                WanUi.Place(timeBg.rectTransform, 340f, 812f, 210f, 56f);
            }

            if (entry.Art.Clock != null)
            {
                var clock = WanUi.Picture(root, entry.Art.Clock, Color.white);
                WanUi.Place(clock.rectTransform, 268f, 812f, 42f, 42f);
            }

            mTimer = WanUi.Label(root, font, FormatTime(mTime), 34);
            mTimer.color = Color.white;
            WanUi.Place(mTimer.rectTransform, 360f, 812f, 140f, 46f);

            mStatus = WanUi.Label(root, font, string.Empty, 28);
            mStatus.color = new Color(0.85f, 0.88f, 0.94f);
            WanUi.Place(mStatus.rectTransform, 0f, 748f, 800f, 40f);

            if (entry.Art.Combo != null)
            {
                mComboPic = WanUi.Picture(root, entry.Art.Combo, Color.white);
                WanUi.Place(mComboPic.rectTransform, -40f, 690f, 160f, 56f);
                mComboPic.enabled = false;
            }

            mComboText = WanUi.Label(root, font, string.Empty, 40);
            mComboText.color = new Color(0.92f, 0.42f, 0.18f);
            WanUi.Place(mComboText.rectTransform, 90f, 690f, 120f, 50f);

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
        }

        private void BuildZoom(RectTransform root, Font font)
        {
            var minus = WanUi.Button(root, mEntry.Pixel, font, "－", 36, new Color(0.35f, 0.40f, 0.52f), () => SetZoom(mWorld.localScale.x - 0.25f));
            WanUi.Place((RectTransform)minus.transform, -210f, -800f, 64f, 64f);
            var plus = WanUi.Button(root, mEntry.Pixel, font, "＋", 36, new Color(0.35f, 0.40f, 0.52f), () => SetZoom(mWorld.localScale.x + 0.25f));
            WanUi.Place((RectTransform)plus.transform, 210f, -800f, 64f, 64f);

            var go = new GameObject("Zoom", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
            go.transform.SetParent(root, false);
            WanUi.Place((RectTransform)go.transform, 0f, -800f, 280f, 36f);
            var track = go.GetComponent<Image>();
            track.sprite = mEntry.Pixel;
            track.color = new Color(0.18f, 0.20f, 0.28f);
            track.raycastTarget = true;
            var fillArea = new GameObject("Fill", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            WanUi.Stretch((RectTransform)fillArea.transform);
            var fill = WanUi.Picture(fillArea.transform, mEntry.Pixel, new Color(0.45f, 0.82f, 0.72f), false);
            WanUi.Stretch(fill.rectTransform);
            var handle = WanUi.Picture(go.transform, mEntry.Pixel, Color.white, false);
            handle.raycastTarget = true;
            WanUi.Place(handle.rectTransform, 0f, 0f, 28f, 28f);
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
            var bgSprite = mEntry.Art.ToolBg != null ? mEntry.Art.ToolBg : mEntry.Pixel;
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
            WanUi.Place(label.rectTransform, 0f, -78f, 140f, 32f);
            return iconImage;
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

            mTimer.text = FormatTime(mTime);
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

                mStatus.text = "剩余 " + board.Left;
                if (board.Left == 0)
                {
                    mWinPending = true;
                }
            }
            else
            {
                mCombo = 0;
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
            image.color = new Color(0f, 0f, 0f, 0.45f);
            var sprite = mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel;
            if (win && mHeartsLeft >= mEntry.Board.Level.Hearts && mEntry.Art.ResultPerfect != null)
            {
                var perfect = WanUi.Picture(mask.transform, mEntry.Art.ResultPerfect, Color.white);
                WanUi.Place(perfect.rectTransform, 0f, 220f, 560f, 140f);
            }
            else
            {
                Sprite badge = null;
                if (!win)
                {
                    badge = text.IndexOf("时间") >= 0 ? mEntry.Art.ResultClock : mEntry.Art.ResultHeart;
                }

                if (badge != null)
                {
                    var pic = WanUi.Picture(mask.transform, badge, Color.white);
                    WanUi.Place(pic.rectTransform, 0f, 240f, 160f, 160f);
                }

                var title = WanUi.Label(mask.transform, mEntry.Font, win ? "胜利" : text, 56);
                title.color = Color.white;
                WanUi.Place(title.rectTransform, 0f, 120f, 600f, 70f);
            }

            if (win && mEntry.HasNext())
            {
                var next = WanUi.Button(mask.transform, sprite, mEntry.Font, "下一关", 36, Color.white,
                    () =>
                    {
                        mEntry.Audio.Click();
                        mEntry.StartLevel(mEntry.Index + 1);
                    });
                WanUi.Place((RectTransform)next.transform, 0f, 20f, 360f, 84f);
            }

            var again = WanUi.Button(mask.transform, sprite, mEntry.Font, "重玩本关", 36, Color.white,
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.Restart();
                });
            WanUi.Place((RectTransform)again.transform, 0f, -80f, 360f, 84f);
            var home = WanUi.Button(mask.transform, sprite, mEntry.Font, "返回主页", 36, Color.white,
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.ShowHome();
                });
            WanUi.Place((RectTransform)home.transform, 0f, -180f, 360f, 84f);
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
            var board = mEntry.Board;
            for (var y = 0; y < level.Height; y++)
            {
                for (var x = 0; x < level.Width; x++)
                {
                    var dot = WanUi.Picture(mWorld, mEntry.Art.Dot != null ? mEntry.Art.Dot : mEntry.Pixel,
                        mEntry.Art.Dot != null ? new Color(1f, 1f, 1f, 0.16f) : new Color(0.75f, 0.72f, 0.64f, 0.2f));
                    PlaceCell(dot.rectTransform, x, y, mCell * 0.22f);
                }
            }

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

            var bodySprite = red
                ? (mEntry.Art.BodyRed != null ? mEntry.Art.BodyRed : mEntry.Art.Body)
                : mEntry.Art.Body;
            var headSprite = HeadSprite(snake, giant, red);
            var thick = giant ? mCell * 0.78f : mCell * 0.56f;
            for (var i = 0; i < view.Points.Count - 1; i++)
            {
                var image = WanUi.Picture(mWorld, bodySprite != null ? bodySprite : mEntry.Pixel, Color.white, false);
                view.Bodies.Add(image);
            }

            for (var i = 1; i < view.Points.Count - 1; i++)
            {
                var dotSprite = mEntry.Art.SnakeDot != null ? mEntry.Art.SnakeDot : bodySprite;
                var image = WanUi.Picture(mWorld, dotSprite != null ? dotSprite : mEntry.Pixel, Color.white);
                view.Dots.Add(image);
            }

            view.Head = WanUi.Picture(mWorld, headSprite != null ? headSprite : mEntry.Pixel, Color.white);
            view.Color = SnakeColor(snake);
            ApplyTint(view, red ? new Color(0.95f, 0.28f, 0.32f) : view.Color);
            LayoutSnake(view, view.Points, thick);
            return view;
        }

        private static Color SnakeColor(int snake)
        {
            var hue = Mathf.Repeat(0.02f + snake * 0.618034f, 1f);
            return Color.HSVToRGB(hue, 0.48f, 0.98f);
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

        private Sprite HeadSprite(int snake, bool giant, bool red)
        {
            if (red && mEntry.Art.HeadRed != null)
            {
                return mEntry.Art.HeadRed;
            }

            if (giant && mEntry.Art.Giant != null)
            {
                return mEntry.Art.Giant;
            }

            if (snake % 3 == 1 && mEntry.Art.HeadB != null)
            {
                return mEntry.Art.HeadB;
            }

            if (snake % 3 == 2 && mEntry.Art.HeadC != null)
            {
                return mEntry.Art.HeadC;
            }

            return mEntry.Art.Head;
        }

        private void LayoutSnake(SnakeView view, List<Vector2> points, float thick)
        {
            if (points.Count < 2)
            {
                return;
            }

            for (var i = 0; i < view.Bodies.Count && i < points.Count - 1; i++)
            {
                PlaceSegment(view.Bodies[i].rectTransform, points[i], points[i + 1], thick);
            }

            for (var i = 0; i < view.Dots.Count && i + 1 < points.Count - 1; i++)
            {
                WanUi.Place(view.Dots[i].rectTransform, points[i + 1].x, points[i + 1].y, thick * 1.05f, thick * 1.05f);
            }

            var head = points[points.Count - 1];
            var neck = points[points.Count - 2];
            var dx = head.x - neck.x;
            var dy = head.y - neck.y;
            var size = view.Giant ? mCell * 1.22f : mCell * 0.96f;
            if (mHintSnake == view.Snake)
            {
                size *= 1.08f + 0.06f * Mathf.Sin(Time.unscaledTime * 10f);
            }

            WanUi.Place(view.Head.rectTransform, head.x, head.y, size, size);
            view.Head.rectTransform.localEulerAngles = new Vector3(0f, 0f, AngleVec(dx, dy));
        }

        private void PlaceSegment(RectTransform rect, Vector2 a, Vector2 b, float thick)
        {
            var mid = (a + b) * 0.5f;
            var delta = b - a;
            var len = delta.magnitude + thick * 0.35f;
            WanUi.Place(rect, mid.x, mid.y, len, thick);
            rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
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
                        LayoutSnake(anim.View, anim.Home, anim.View.Giant ? mCell * 0.78f : mCell * 0.56f);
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
            var thick = anim.View.Giant ? mCell * 0.78f : mCell * 0.56f;
            anim.View.Points.Clear();
            for (var i = 0; i < count; i++)
            {
                anim.View.Points.Add(SamplePath(path, i + travel));
            }

            LayoutSnake(anim.View, anim.View.Points, thick);
        }

        private void SampleCrash(SnakeAnim anim, float t)
        {
            var wave = t < 0.45f ? t / 0.45f : 1f - (t - 0.45f) / 0.55f;
            var thick = anim.View.Giant ? mCell * 0.78f : mCell * 0.56f;
            anim.View.Points.Clear();
            for (var i = 0; i < anim.Home.Count; i++)
            {
                var push = i == anim.Home.Count - 1 ? 1f : 0.35f;
                anim.View.Points.Add(anim.Home[i] + anim.Lunge * (wave * push));
            }

            LayoutSnake(anim.View, anim.View.Points, thick);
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
                LayoutSnake(hintView, hintView.Points, hintView.Giant ? mCell * 0.78f : mCell * 0.56f);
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
                    mHearts[i].sprite = mEntry.Art.HeartOff != null ? mEntry.Art.HeartOff : mEntry.Pixel;
                    mHearts[i].color = mEntry.Art.HeartOff != null ? Color.white : new Color(0.55f, 0.52f, 0.48f);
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

        private static float AngleVec(float dx, float dy)
        {
            if (Mathf.Abs(dx) < 0.01f && Mathf.Abs(dy) < 0.01f)
            {
                return 0f;
            }

            return Mathf.Atan2(dy, dx) * Mathf.Rad2Deg - 90f;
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
