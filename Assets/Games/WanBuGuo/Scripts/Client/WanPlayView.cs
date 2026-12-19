//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊局内。点箭头离开，长按看方向，提示和辅助线免费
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

        private static readonly Color[] Palette =
        {
            new Color(0.18f, 0.45f, 0.86f),
            new Color(0.86f, 0.42f, 0.18f),
            new Color(0.22f, 0.62f, 0.38f),
            new Color(0.72f, 0.28f, 0.55f),
            new Color(0.20f, 0.20f, 0.22f),
            new Color(0.85f, 0.65f, 0.18f)
        };

        private WanEntry mEntry;
        private int mEpoch;
        private RectTransform mBoard;
        private RectTransform mWorld;
        private Text mStatus;
        private Text mTimer;
        private Image[] mHearts;
        private Image mGuideIcon;
        private readonly Dictionary<int, List<Image>> mSnakeViews = new Dictionary<int, List<Image>>();
        private readonly List<Image> mMarks = new List<Image>();
        private readonly List<int> mRay = new List<int>(64);
        private readonly List<Image> mRayViews = new List<Image>();
        private float mCell = 28f;
        private float mTime;
        private int mHeartsLeft;
        private int mCombo;
        private bool mGuide;
        private bool mPaused;
        private bool mEnded;
        private int mPressSnake = -1;
        private float mPressTime;
        private bool mHolding;
        private Vector2 mDragStart;
        private Vector2 mWorldStart;
        private bool mDragged;
        private float mPinch;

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

            var title = WanUi.Label(root, font, "第 " + level.Stage + " 关" + (level.Hard != 0 ? "  困难" : ""), 40);
            WanUi.Place(title.rectTransform, 0f, 880f, 700f, 50f);

            mHearts = new Image[level.Hearts];
            for (var i = 0; i < mHearts.Length; i++)
            {
                var heart = WanUi.Picture(root, entry.Art.Heart != null ? entry.Art.Heart : entry.Pixel,
                    entry.Art.Heart != null ? Color.white : new Color(0.86f, 0.28f, 0.32f));
                WanUi.Place(heart.rectTransform, -420f + i * 56f, 810f, 48f, 48f);
                mHearts[i] = heart;
            }

            if (entry.Art.Clock != null)
            {
                var clock = WanUi.Picture(root, entry.Art.Clock, Color.white);
                WanUi.Place(clock.rectTransform, 300f, 810f, 44f, 44f);
            }

            mTimer = WanUi.Label(root, font, FormatTime(mTime), 36);
            WanUi.Place(mTimer.rectTransform, 400f, 810f, 140f, 46f);

            mStatus = WanUi.Label(root, font, "点箭头移动", 28);
            mStatus.color = new Color(0.40f, 0.36f, 0.30f);
            WanUi.Place(mStatus.rectTransform, 0f, 750f, 800f, 40f);

            var boardGo = new GameObject("Board", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            boardGo.transform.SetParent(root, false);
            mBoard = (RectTransform)boardGo.transform;
            WanUi.Place(mBoard, 0f, -20f, 1000f, 1280f);
            var boardImage = boardGo.GetComponent<Image>();
            boardImage.sprite = entry.Art.Board != null ? entry.Art.Board : entry.Pixel;
            boardImage.color = entry.Art.Board != null ? Color.white : new Color(0.976f, 0.976f, 0.906f, 1f);
            boardImage.raycastTarget = true;
            boardImage.type = Image.Type.Simple;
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

            var hint = WanUi.Button(root, sprite, font, "提示", 32, new Color(0.95f, 0.86f, 0.55f), UseHint);
            WanUi.Place((RectTransform)hint.transform, -300f, -820f, 200f, 84f);
            if (entry.Art.Hint != null)
            {
                var hintIcon = WanUi.Picture(hint.transform, entry.Art.Hint, Color.white);
                WanUi.Place(hintIcon.rectTransform, -62f, 0f, 48f, 48f);
            }

            var guide = WanUi.Button(root, sprite, font, "辅助线", 32, new Color(0.78f, 0.88f, 0.95f), ToggleGuide);
            WanUi.Place((RectTransform)guide.transform, -70f, -820f, 200f, 84f);
            mGuideIcon = null;
            if (entry.Art.GuideOff != null)
            {
                mGuideIcon = WanUi.Picture(guide.transform, entry.Art.GuideOff, Color.white);
                WanUi.Place(mGuideIcon.rectTransform, -62f, 0f, 48f, 48f);
            }
            var pause = WanUi.Button(root, sprite, font, "暂停", 32, new Color(0.90f, 0.88f, 0.82f), TogglePause);
            WanUi.Place((RectTransform)pause.transform, 160f, -820f, 180f, 84f);
            var home = WanUi.Button(root, sprite, font, "主页", 32, new Color(0.90f, 0.88f, 0.82f), () =>
            {
                entry.Audio.Click();
                entry.ShowHome();
            });
            WanUi.Place((RectTransform)home.transform, 370f, -820f, 160f, 84f);
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mPaused || mEnded)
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

            if (mHolding && mPressSnake >= 0 && Time.unscaledTime - mPressTime >= 0.35f)
            {
                ShowRay(mPressSnake);
                mHolding = false;
            }

            if (Input.touchCount == 2)
            {
                var a = Input.GetTouch(0).position;
                var b = Input.GetTouch(1).position;
                var dist = Vector2.Distance(a, b);
                if (mPinch > 1f)
                {
                    Zoom(dist / mPinch);
                }

                mPinch = dist;
            }
            else
            {
                mPinch = 0f;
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

            if ((eventData.position - mDragStart).sqrMagnitude > 80f)
            {
                mDragged = true;
                mHolding = false;
                ClearRay();
            }

            mWorld.anchoredPosition = mWorldStart + (eventData.position - mDragStart);
        }

        /// <summary>松开。没拖动就点箭头。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            mHolding = false;
            ClearRay();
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
            Zoom(eventData.scrollDelta.y > 0f ? 1.08f : 0.92f);
        }

        private void Tap(int snake)
        {
            var board = mEntry.Board;
            if (!board.Alive(snake))
            {
                return;
            }

            if (board.TryExit(snake))
            {
                mCombo++;
                mEntry.Audio.Move();
                mEntry.Audio.Combo(mCombo);
                RemoveSnakeView(snake);
                RefreshMarks();
                if (mGuide)
                {
                    DrawGuide();
                }

                mStatus.text = "剩余 " + board.Left;
                if (board.Left == 0)
                {
                    End(true, "胜利");
                }
            }
            else
            {
                mCombo = 0;
                mHeartsLeft--;
                mEntry.Audio.Error();
                RefreshHearts();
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

            ShowRay(hint);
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
            image.color = new Color(0f, 0f, 0f, 0.40f);
            var sprite = mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel;
            if (win && mHeartsLeft >= mEntry.Board.Level.Hearts && mEntry.Art.ResultPerfect != null)
            {
                var perfect = WanUi.Picture(mask.transform, mEntry.Art.ResultPerfect, Color.white);
                WanUi.Place(perfect.rectTransform, 0f, 180f, 520f, 120f);
            }
            else
            {
                var title = WanUi.Label(mask.transform, mEntry.Font, win ? "胜利" : text, 56);
                title.color = Color.white;
                WanUi.Place(title.rectTransform, 0f, 160f, 600f, 70f);
            }

            if (win && mEntry.HasNext())
            {
                var next = WanUi.Button(mask.transform, sprite, mEntry.Font, "下一关", 36, new Color(0.95f, 0.78f, 0.42f),
                    () =>
                    {
                        mEntry.Audio.Click();
                        mEntry.StartLevel(mEntry.Index + 1);
                    });
                WanUi.Place((RectTransform)next.transform, 0f, 40f, 360f, 84f);
            }

            var again = WanUi.Button(mask.transform, sprite, mEntry.Font, "重玩本关", 36, new Color(0.90f, 0.88f, 0.82f),
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.Restart();
                });
            WanUi.Place((RectTransform)again.transform, 0f, -60f, 360f, 84f);
            var home = WanUi.Button(mask.transform, sprite, mEntry.Font, "返回主页", 36, new Color(0.90f, 0.88f, 0.82f),
                () =>
                {
                    mEntry.Audio.Click();
                    mEntry.ShowHome();
                });
            WanUi.Place((RectTransform)home.transform, 0f, -160f, 360f, 84f);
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
                        mEntry.Art.Dot != null ? Color.white : new Color(0.75f, 0.72f, 0.64f));
                    PlaceCell(dot.rectTransform, x, y, mCell * 0.28f);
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
            var views = new List<Image>(cells.Count);
            var color = Palette[snake % Palette.Length];
            var giant = board.IsGiant(snake);
            for (var i = cells.Count - 1; i >= 0; i--)
            {
                var cell = cells[i];
                var x = cell % board.Level.Width;
                var y = cell / board.Level.Width;
                Sprite sprite;
                float angle;
                if (i == 0)
                {
                    sprite = giant && mEntry.Art.Giant != null ? mEntry.Art.Giant :
                        (mEntry.Art.Head != null ? mEntry.Art.Head : mEntry.Pixel);
                    WanPath.Face(cells, board.Level.Width, out var dx, out var dy);
                    angle = Angle(dx, dy);
                }
                else
                {
                    sprite = mEntry.Art.Body != null ? mEntry.Art.Body : mEntry.Pixel;
                    var prev = cells[i - 1];
                    var dx = prev % board.Level.Width - x;
                    var dy = prev / board.Level.Width - y;
                    angle = Angle(dx, dy) - 90f;
                }

                var image = WanUi.Picture(mWorld, sprite, sprite == mEntry.Pixel ? color : Color.white);
                if (sprite != mEntry.Pixel)
                {
                    image.color = color;
                }

                var size = giant ? mCell * 1.15f : mCell * 0.92f;
                PlaceCell(image.rectTransform, x, y, size);
                image.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);
                views.Add(image);
            }

            mSnakeViews[snake] = views;
        }

        private void RemoveSnakeView(int snake)
        {
            if (!mSnakeViews.TryGetValue(snake, out var views))
            {
                return;
            }

            for (var i = 0; i < views.Count; i++)
            {
                Destroy(views[i].gameObject);
            }

            mSnakeViews.Remove(snake);
        }

        private void RefreshMarks()
        {
            for (var i = 0; i < mMarks.Count; i++)
            {
                Destroy(mMarks[i].gameObject);
            }

            mMarks.Clear();
            var board = mEntry.Board;
            var level = board.Level;
            for (var i = 0; i < level.BlockIndex.Count; i++)
            {
                if (!board.BlockAlive(i, out var left))
                {
                    continue;
                }

                AddMark(level.BlockIndex[i], mEntry.Art.Block, new Color(0.55f, 0.38f, 0.22f), left.ToString());
            }

            for (var i = 0; i < level.Holes.Count; i++)
            {
                AddMark(level.Holes[i], mEntry.Art.Hole, new Color(0.12f, 0.12f, 0.14f), string.Empty);
            }

            for (var i = 0; i < level.Pipes.Count; i++)
            {
                if (!board.PipeAlive(i))
                {
                    continue;
                }

                var path = level.Pipes[i];
                for (var c = 0; c < path.Length; c++)
                {
                    AddMark(path[c], mEntry.Art.Pipe, new Color(0.35f, 0.55f, 0.78f), string.Empty);
                }
            }

            for (var i = 0; i < level.PortalA.Count; i++)
            {
                AddMark(level.PortalA[i], mEntry.Art.Portal, new Color(0.55f, 0.32f, 0.78f), string.Empty);
                AddMark(level.PortalB[i], mEntry.Art.PortalB != null ? mEntry.Art.PortalB : mEntry.Art.Portal,
                    new Color(0.55f, 0.32f, 0.78f), string.Empty);
            }
        }

        private void AddMark(int cell, Sprite sprite, Color color, string text)
        {
            var image = WanUi.Picture(mWorld, sprite != null ? sprite : mEntry.Pixel,
                sprite != null ? Color.white : color);
            var x = cell % mEntry.Board.Level.Width;
            var y = cell / mEntry.Board.Level.Width;
            PlaceCell(image.rectTransform, x, y, mCell * 0.7f);
            mMarks.Add(image);
            if (!string.IsNullOrEmpty(text))
            {
                var label = WanUi.Label(image.transform, mEntry.Font, text, 18);
                label.color = Color.white;
                WanUi.Stretch(label.rectTransform);
            }
        }

        private void ShowRay(int snake)
        {
            ClearRay();
            if (!mEntry.Board.TraceRay(snake, mRay))
            {
                mEntry.Board.CanExit(snake);
            }

            // 挡住时也把已经走出的格子画出来
            mRay.Clear();
            TraceAny(snake, mRay);
            for (var i = 0; i < mRay.Count; i++)
            {
                var image = WanUi.Picture(mWorld, mEntry.Art.Dot != null ? mEntry.Art.Dot : mEntry.Pixel,
                    mEntry.Art.Dot != null ? new Color(0.95f, 0.55f, 0.20f, 0.85f) : new Color(0.95f, 0.55f, 0.20f, 0.55f));
                var cell = mRay[i];
                PlaceCell(image.rectTransform, cell % mEntry.Board.Level.Width, cell / mEntry.Board.Level.Width,
                    mCell * 0.35f);
                mRayViews.Add(image);
            }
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
                for (var i = 0; i < mRay.Count; i++)
                {
                    var image = WanUi.Picture(mWorld, mEntry.Art.Dot != null ? mEntry.Art.Dot : mEntry.Pixel,
                        mEntry.Art.Dot != null ? new Color(0.30f, 0.55f, 0.85f, 0.55f) : new Color(0.30f, 0.55f, 0.85f, 0.28f));
                    var cell = mRay[i];
                    PlaceCell(image.rectTransform, cell % board.Level.Width, cell / board.Level.Width, mCell * 0.22f);
                    mRayViews.Add(image);
                }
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

        private void PlaceCell(RectTransform rect, int x, int y, float size)
        {
            var level = mEntry.Board.Level;
            var px = (x + 0.5f - level.Width * 0.5f) * mCell;
            var py = (y + 0.5f - level.Height * 0.5f) * mCell;
            WanUi.Place(rect, px, py, size, size);
        }

        private void Zoom(float factor)
        {
            var scale = Mathf.Clamp(mWorld.localScale.x * factor, 0.55f, 2.4f);
            mWorld.localScale = new Vector3(scale, scale, 1f);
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

        private static float Angle(int dx, int dy)
        {
            if (dx == 0 && dy > 0)
            {
                return 0f;
            }

            if (dx > 0 && dy == 0)
            {
                return -90f;
            }

            if (dx == 0 && dy < 0)
            {
                return 180f;
            }

            if (dx < 0 && dy == 0)
            {
                return 90f;
            }

            if (dx > 0 && dy > 0)
            {
                return -45f;
            }

            if (dx < 0 && dy > 0)
            {
                return 45f;
            }

            if (dx > 0 && dy < 0)
            {
                return -135f;
            }

            return 135f;
        }

        private static string FormatTime(float seconds)
        {
            var total = Mathf.CeilToInt(seconds);
            var m = total / 60;
            var s = total % 60;
            return m + ":" + (s < 10 ? "0" : "") + s;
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
