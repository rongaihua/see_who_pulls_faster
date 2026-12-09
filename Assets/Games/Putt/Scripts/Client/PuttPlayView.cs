//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 推杆的一洞。场地搭一次，拖动瞄准，球按入口的那一拍走
//---

using Putt.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Putt.Client
{

    /// <summary>
    /// 一洞的画面。球的位置只读入口那一份，这里只挪图片。
    /// 换洞时入口会拆掉这个界面。
    /// </summary>
    public sealed class PuttPlayView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {

        private const float Scale = 2f;
        private const float FullPull = 150f;
        private const float MinPull = 12f;

        private PuttEntry mEntry;
        private int mEpoch;
        private float mAcc;
        private RectTransform mCourse;
        private Image mBall;
        private Image mAim;
        private Text mStatus;
        private Button mNext;
        private bool mDragging;
        private float mDownX;
        private float mDownY;
        private int mShownStroke = -2;
        private int mShownPhase = -1;

        /// <summary>按这一洞把草地、挡板、洞和球摆好。</summary>
        public void Init(PuttEntry entry)
        {
            PuttArt.Load();
            mEntry = entry;
            mEpoch = entry.Epoch;
            var hole = entry.Hole;
            var font = entry.Font;
            var sprite = entry.Sprite;

            var hit = gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;

            var title = PuttUi.Label(transform, font, "第 " + (entry.HoleIndex + 1) + " 洞 · 标准 " + hole.Par + " 杆", 40);
            PuttUi.Place(title.rectTransform, 0f, 860f, 900f, 64f);
            mStatus = PuttUi.Label(transform, font, string.Empty, 36);
            PuttUi.Place(mStatus.rectTransform, 0f, 780f, 900f, 52f);

            var courseGo = new GameObject("Course", typeof(RectTransform));
            courseGo.transform.SetParent(transform, false);
            mCourse = (RectTransform)courseGo.transform;
            PuttUi.Place(mCourse, 0f, 36f, hole.Width * Scale, hole.Height * Scale);

            var grass = PuttUi.Block(mCourse, PuttArt.Grass != null ? PuttArt.Grass : sprite,
                PuttArt.Grass != null ? Color.white : new Color(0.22f, 0.55f, 0.28f));
            if (PuttArt.Grass != null)
            {
                grass.type = Image.Type.Tiled;
            }

            PuttUi.Stretch(grass.rectTransform);

            SimToLocal(hole.TeeX, hole.TeeY, out var teeX, out var teeY);
            var tee = PuttUi.Block(mCourse, sprite, new Color(0.85f, 0.86f, 0.7f, 0.85f));
            PuttUi.Place(tee.rectTransform, teeX, teeY, 22f, 22f);

            var wallColor = new Color(0.52f, 0.34f, 0.16f);
            var wallSprite = PuttArt.Wood != null ? PuttArt.Wood : sprite;
            if (PuttArt.Wood != null)
            {
                wallColor = Color.white;
            }

            var walls = hole.Walls;
            for (var i = 0; i < walls; i++)
            {
                hole.Wall(i, out var x, out var y, out var w, out var h);
                var block = PuttUi.Block(mCourse, wallSprite, wallColor);
                SimToLocal(x + w * 0.5f, y + h * 0.5f, out var lx, out var ly);
                PuttUi.Place(block.rectTransform, lx, ly, w * Scale, h * Scale);
            }

            SimToLocal(hole.CupX, hole.CupY, out var cupX, out var cupY);
            var cup = PuttUi.Block(mCourse, sprite, new Color(0.05f, 0.05f, 0.05f));
            var cupSize = PuttSim.CupRadius * 2f * Scale;
            PuttUi.Place(cup.rectTransform, cupX, cupY, cupSize, cupSize);

            mBall = PuttUi.Block(mCourse, sprite, Color.white);
            var ballSize = PuttSim.Radius * 2f * Scale;
            PuttUi.Place(mBall.rectTransform, 0f, 0f, ballSize, ballSize);

            mAim = PuttUi.Block(mCourse, sprite, new Color(1f, 0.9f, 0.35f, 0.9f));
            mAim.rectTransform.pivot = new Vector2(0.5f, 0f);
            mAim.enabled = false;

            var again = PuttUi.Button(transform, sprite, font, "重打这一洞", 32, new Color(0.36f, 0.32f, 0.2f), Restart);
            PuttUi.Place(again.GetComponent<RectTransform>(), -280f, -700f, 250f, 110f);
            var nextTitle = entry.HoleIndex + 1 < PuttHoles.Count ? "下一洞" : "记分卡";
            mNext = PuttUi.Button(transform, sprite, font, nextTitle, 32, new Color(0.16f, 0.46f, 0.24f), entry.NextHole);
            mNext.interactable = false;
            PuttUi.Place(mNext.GetComponent<RectTransform>(), 0f, -700f, 250f, 110f);
            var home = PuttUi.Button(transform, sprite, font, "主页", 32, new Color(0.22f, 0.26f, 0.28f), entry.ShowHome);
            PuttUi.Place(home.GetComponent<RectTransform>(), 280f, -700f, 250f, 110f);

            PlaceBall();
            Note();
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || !mEntry.Playing)
            {
                return;
            }

            mAcc += Time.deltaTime;
            var steps = 0;
            while (mAcc >= PuttSim.TickDt && steps < 4)
            {
                mAcc -= PuttSim.TickDt;
                mEntry.Tick();
                steps++;
            }

            if (steps == 4 && mAcc > PuttSim.TickDt)
            {
                mAcc = PuttSim.TickDt;
            }

            PlaceBall();
            Note();
        }

        /// <summary>按下开始量这一杆。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            mDragging = false;
            if (!CanAim() || !ToSim(eventData, out mDownX, out mDownY))
            {
                return;
            }

            mDragging = true;
            mAim.enabled = true;
            ShowAim(mDownX, mDownY);
        }

        /// <summary>拖动时只改瞄准线。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (!mDragging || !CanAim() || !ToSim(eventData, out var x, out var y))
            {
                return;
            }

            ShowAim(x, y);
        }

        /// <summary>松开，往反方向把球打出去。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (!mDragging)
            {
                return;
            }

            mDragging = false;
            mAim.enabled = false;
            if (!CanAim() || !ToSim(eventData, out var x, out var y))
            {
                return;
            }

            var dx = x - mDownX;
            var dy = y - mDownY;
            var len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len < MinPull)
            {
                return;
            }

            var speed = len * (PuttSim.MaxLaunch / FullPull);
            if (speed > PuttSim.MaxLaunch)
            {
                speed = PuttSim.MaxLaunch;
            }

            mEntry.Shoot(Mathf.Atan2(-dy, -dx), speed);
        }

        private void Restart()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            mDragging = false;
            mAim.enabled = false;
            mEntry.RestartHole();
            mShownPhase = -1;
            mShownStroke = -2;
            PlaceBall();
            Note();
        }

        private bool CanAim()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || !mEntry.Playing || mEntry.Closed)
            {
                return false;
            }

            var ball = mEntry.Ball;
            return ball.Stopped && !ball.Sunk && mEntry.Strokes < PuttHoles.StrokeCap;
        }

        private void ShowAim(float x, float y)
        {
            var dx = x - mDownX;
            var dy = y - mDownY;
            var len = Mathf.Sqrt(dx * dx + dy * dy);
            var ball = mEntry.Ball;
            SimToLocal(ball.X, ball.Y, out var lx, out var ly);
            var pull = len > FullPull ? FullPull : len;
            var aim = mAim.rectTransform;
            aim.anchoredPosition = new Vector2(lx, ly);
            aim.sizeDelta = new Vector2(8f, pull * Scale);
            aim.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-dy, -dx) * Mathf.Rad2Deg - 90f);
        }

        private void PlaceBall()
        {
            var ball = mEntry.Ball;
            SimToLocal(ball.X, ball.Y, out var x, out var y);
            mBall.rectTransform.anchoredPosition = new Vector2(x, y);
        }

        private void Note()
        {
            var ball = mEntry.Ball;
            int phase;
            if (mEntry.Closed)
            {
                phase = ball.Sunk ? 2 : 3;
            }
            else
            {
                phase = ball.Stopped ? 0 : 1;
            }

            if (phase == mShownPhase && mEntry.Strokes == mShownStroke)
            {
                return;
            }

            mShownPhase = phase;
            mShownStroke = mEntry.Strokes;
            if (phase == 2)
            {
                mStatus.text = "进洞，" + mShownStroke + " 杆";
            }
            else if (phase == 3)
            {
                mStatus.text = "收杆，记 " + PuttHoles.StrokeCap + " 杆";
            }
            else if (phase == 1)
            {
                mStatus.text = "第 " + mShownStroke + " 杆";
            }
            else if (mShownStroke <= 0)
            {
                mStatus.text = "往后拉，松手击球";
            }
            else
            {
                mStatus.text = "第 " + mShownStroke + " 杆，再拉一次";
            }

            mNext.interactable = mEntry.Closed;
        }

        private void SimToLocal(float x, float y, out float localX, out float localY)
        {
            var hole = mEntry.Hole;
            localX = (x - hole.Width * 0.5f) * Scale;
            localY = (y - hole.Height * 0.5f) * Scale;
        }

        private bool ToSim(PointerEventData eventData, out float x, out float y)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mCourse, eventData.position,
                    eventData.pressEventCamera, out var local))
            {
                x = 0f;
                y = 0f;
                return false;
            }

            var hole = mEntry.Hole;
            x = local.x / Scale + hole.Width * 0.5f;
            y = local.y / Scale + hole.Height * 0.5f;
            return true;
        }
    }
}
