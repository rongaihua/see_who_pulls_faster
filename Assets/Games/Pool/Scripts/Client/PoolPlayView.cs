//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 八球的一局。台面搭一次，拖动瞄准，球按入口的那一拍走
//---

using Pool.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pool.Client
{

    /// <summary>
    /// 一局的画面。球的位置只读入口那一张桌子，这里只挪图片。
    /// 换局时入口会拆掉这个界面。
    /// </summary>
    public sealed class PoolPlayView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {

        private const float Scale = 1.35f;
        private const float FullPull = 160f;
        private const float MinPull = 10f;
        private const float Grip = PoolTable.Radius * 3f;

        private static readonly Color[] BallColor =
        {
            Color.white,
            new Color(0.95f, 0.82f, 0.15f),
            new Color(0.2f, 0.38f, 0.86f),
            new Color(0.84f, 0.16f, 0.14f),
            new Color(0.52f, 0.22f, 0.68f),
            new Color(0.95f, 0.48f, 0.12f),
            new Color(0.16f, 0.58f, 0.28f),
            new Color(0.55f, 0.12f, 0.16f),
            new Color(0.08f, 0.08f, 0.08f)
        };

        private PoolEntry mEntry;
        private int mEpoch;
        private int mShown = -1;
        private float mAcc;
        private float mWait;
        private bool mDragging;
        private bool mPlacing;
        private float mDownX;
        private float mDownY;
        private float mGhostX;
        private float mGhostY;
        private RectTransform mFelt;
        private Image[] mBalls;
        private Image mAim;
        private Image mHit;
        private Text mStatus;

        /// <summary>按这一桌把台面和十六颗球摆好。</summary>
        public void Init(PoolEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            var font = entry.Font;
            var sprite = entry.Sprite;
            var circle = entry.Circle;

            var hit = gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            hit.raycastTarget = true;

            mStatus = PoolUi.Label(transform, font, string.Empty, 40);
            PoolUi.Place(mStatus.rectTransform, 0f, 480f, 1200f, 48f);
            var hint = PoolUi.Label(transform, font, "从球上往后拉。偏着按会旋转。", 28);
            PoolUi.Place(hint.rectTransform, 0f, 430f, 1200f, 36f);

            var feltGo = new GameObject("Felt", typeof(RectTransform));
            feltGo.transform.SetParent(transform, false);
            mFelt = (RectTransform)feltGo.transform;
            PoolUi.Place(mFelt, 0f, 10f, PoolTable.Width * Scale, PoolTable.Height * Scale);

            var rail = PoolUi.Block(mFelt, sprite, new Color(0.4f, 0.22f, 0.1f));
            PoolUi.Place(rail.rectTransform, 0f, 0f, PoolTable.Width * Scale + 36f, PoolTable.Height * Scale + 36f);
            var felt = PoolUi.Block(mFelt, sprite, new Color(0.1f, 0.42f, 0.28f));
            PoolUi.Stretch(felt.rectTransform);

            for (var p = 0; p < PoolTable.PocketCount; p++)
            {
                PoolTable.Pocket(p, out var px, out var py, out var capture);
                var pocket = PoolUi.Block(mFelt, circle, new Color(0.04f, 0.04f, 0.04f));
                SimToLocal(px, py, out var lx, out var ly);
                PoolUi.Place(pocket.rectTransform, lx, ly, capture * 2f * Scale, capture * 2f * Scale);
            }

            mBalls = new Image[PoolTable.Count];
            var ballSize = PoolTable.Radius * 2f * Scale;
            for (var i = 0; i < PoolTable.Count; i++)
            {
                var colorIndex = i <= 8 ? i : i - 8;
                var ball = PoolUi.Block(mFelt, circle, BallColor[colorIndex]);
                PoolUi.Place(ball.rectTransform, 0f, 0f, ballSize, ballSize);
                if (i >= 9)
                {
                    var stripe = PoolUi.Block(ball.transform, sprite, Color.white);
                    PoolUi.Place(stripe.rectTransform, 0f, 0f, ballSize * 0.42f, ballSize);
                }

                mBalls[i] = ball;
            }

            mAim = PoolUi.Block(mFelt, sprite, new Color(1f, 0.92f, 0.4f, 0.9f));
            mAim.rectTransform.pivot = new Vector2(0.5f, 0f);
            mAim.enabled = false;
            mHit = PoolUi.Block(mFelt, circle, new Color(0.9f, 0.15f, 0.12f, 0.95f));
            PoolUi.Place(mHit.rectTransform, 0f, 0f, 8f, 8f);
            mHit.enabled = false;

            var again = PoolUi.Button(transform, sprite, font, "再来一局", 32, new Color(0.12f, 0.38f, 0.32f), Again);
            PoolUi.Place(again.GetComponent<RectTransform>(), -280f, -470f, 280f, 80f);
            var home = PoolUi.Button(transform, sprite, font, "主页", 32, new Color(0.22f, 0.26f, 0.28f), entry.ShowHome);
            PoolUi.Place(home.GetComponent<RectTransform>(), 280f, -470f, 280f, 80f);

            mGhostX = PoolTable.Width * 0.22f;
            mGhostY = PoolTable.Height * 0.5f;
            PlaceBalls();
            Note();
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || !mEntry.Playing)
            {
                return;
            }

            var table = mEntry.Table;
            if (table.Phase == PoolRules.Roll)
            {
                mAcc += Time.deltaTime;
                var steps = 0;
                while (mAcc >= PoolSim.TickDt && steps < 4)
                {
                    mAcc -= PoolSim.TickDt;
                    mEntry.Tick();
                    steps++;
                }

                if (steps == 4 && mAcc > PoolSim.TickDt)
                {
                    mAcc = PoolSim.TickDt;
                }
            }
            else if (table.Phase == PoolRules.Place && table.Turn == PoolRules.Cpu)
            {
                mEntry.PlaceCpu();
            }
            else if (table.Phase == PoolRules.Aim && table.Turn == PoolRules.Cpu)
            {
                mEntry.PlanCpu();
                mWait += Time.deltaTime;
                if (mEntry.CpuReady && mWait >= 0.45f)
                {
                    mWait = 0f;
                    mAim.enabled = false;
                    mEntry.ShootCpu();
                }
            }
            else
            {
                mWait = 0f;
            }

            PlaceBalls();
            Note();
            ShowCpuAim();
        }

        /// <summary>按下：自由球开始拖，瞄准则记下击球点。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            mDragging = false;
            mPlacing = false;
            if (mEntry == null || mEntry.Epoch != mEpoch || !ToSim(eventData, out var x, out var y))
            {
                return;
            }

            var table = mEntry.Table;
            if (!mEntry.Playing || table.Turn != PoolRules.You || table.Phase == PoolRules.Over)
            {
                return;
            }

            if (table.Phase == PoolRules.Place)
            {
                mDragging = true;
                mPlacing = true;
                mGhostX = x;
                mGhostY = y;
                PlaceBalls();
                return;
            }

            if (table.Phase != PoolRules.Aim || table.Balls[0].Down)
            {
                return;
            }

            mDragging = true;
            mDownX = x;
            mDownY = y;
            mAim.enabled = true;
            mHit.enabled = true;
            ShowAim(x, y);
        }

        /// <summary>拖动时只改瞄准或白球的预览。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (!mDragging || !ToSim(eventData, out var x, out var y))
            {
                return;
            }

            if (mPlacing)
            {
                mGhostX = x;
                mGhostY = y;
                PlaceBalls();
                return;
            }

            ShowAim(x, y);
        }

        /// <summary>松开。自由球放下，瞄准则往反方向打出。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (!mDragging)
            {
                return;
            }

            mDragging = false;
            mAim.enabled = false;
            mHit.enabled = false;
            if (mEntry == null || mEntry.Epoch != mEpoch || !ToSim(eventData, out var x, out var y))
            {
                mPlacing = false;
                return;
            }

            if (mPlacing)
            {
                mPlacing = false;
                mGhostX = x;
                mGhostY = y;
                mEntry.TryPlace(x, y);
                PlaceBalls();
                Note();
                return;
            }

            var table = mEntry.Table;
            if (table.Phase != PoolRules.Aim || table.Turn != PoolRules.You)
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

            var speed = len * (PoolSim.MaxLaunch / FullPull);
            if (speed > PoolSim.MaxLaunch)
            {
                speed = PoolSim.MaxLaunch;
            }

            var angle = Mathf.Atan2(-dy, -dx);
            GripSpin(angle, out var side, out var follow);
            mEntry.Shoot(angle, speed, side, follow);
        }

        private void Again()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            mEntry.StartMatch();
        }

        private void PlaceBalls()
        {
            var balls = mEntry.Table.Balls;
            var placing = mPlacing || (mEntry.Table.Phase == PoolRules.Place && mEntry.Table.Turn == PoolRules.You);
            for (var i = 0; i < PoolTable.Count; i++)
            {
                var image = mBalls[i];
                if (i == 0 && balls[0].Down && placing)
                {
                    image.enabled = true;
                    SimToLocal(mGhostX, mGhostY, out var gx, out var gy);
                    image.rectTransform.anchoredPosition = new Vector2(gx, gy);
                    continue;
                }

                if (balls[i].Down)
                {
                    image.enabled = false;
                    continue;
                }

                image.enabled = true;
                SimToLocal(balls[i].X, balls[i].Y, out var lx, out var ly);
                image.rectTransform.anchoredPosition = new Vector2(lx, ly);
            }
        }

        private void Note()
        {
            var revision = mEntry.Table.Revision;
            if (revision == mShown)
            {
                return;
            }

            mShown = revision;
            mStatus.text = mEntry.Table.Note;
        }

        private void ShowCpuAim()
        {
            if (mDragging || !mEntry.CpuReady || mEntry.Table.Phase != PoolRules.Aim)
            {
                if (!mDragging)
                {
                    mAim.enabled = false;
                }

                return;
            }

            var cue = mEntry.Table.Balls[0];
            var pull = mEntry.PlanSpeed * (FullPull / PoolSim.MaxLaunch);
            if (pull > FullPull)
            {
                pull = FullPull;
            }

            SimToLocal(cue.X, cue.Y, out var lx, out var ly);
            var aim = mAim.rectTransform;
            aim.anchoredPosition = new Vector2(lx, ly);
            aim.sizeDelta = new Vector2(8f, pull * Scale);
            aim.localRotation = Quaternion.Euler(0f, 0f, mEntry.PlanAngle * Mathf.Rad2Deg - 90f);
            mAim.enabled = true;
        }

        private void ShowAim(float x, float y)
        {
            var dx = x - mDownX;
            var dy = y - mDownY;
            var len = Mathf.Sqrt(dx * dx + dy * dy);
            var cue = mEntry.Table.Balls[0];
            SimToLocal(cue.X, cue.Y, out var lx, out var ly);
            var pull = len > FullPull ? FullPull : len;
            var aim = mAim.rectTransform;
            aim.anchoredPosition = new Vector2(lx, ly);
            aim.sizeDelta = new Vector2(8f, pull * Scale);
            var angle = Mathf.Atan2(-dy, -dx);
            aim.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg - 90f);
            GripPoint(out var hx, out var hy);
            SimToLocal(cue.X + hx, cue.Y + hy, out var hitX, out var hitY);
            mHit.rectTransform.anchoredPosition = new Vector2(hitX, hitY);
        }

        private void GripSpin(float angle, out float side, out float follow)
        {
            GripOffset(out var ox, out var oy);
            var sx = Mathf.Cos(angle);
            var sy = Mathf.Sin(angle);
            follow = (ox * sx + oy * sy) / Grip;
            side = (sx * oy - sy * ox) / Grip;
            if (follow < -1f)
            {
                follow = -1f;
            }
            else if (follow > 1f)
            {
                follow = 1f;
            }

            if (side < -1f)
            {
                side = -1f;
            }
            else if (side > 1f)
            {
                side = 1f;
            }
        }

        private void GripPoint(out float x, out float y)
        {
            GripOffset(out x, out y);
            var len = Mathf.Sqrt(x * x + y * y);
            var limit = PoolTable.Radius * 0.8f;
            if (len > limit && len > 0.001f)
            {
                var scale = limit / len;
                x *= scale;
                y *= scale;
            }
        }

        private void GripOffset(out float x, out float y)
        {
            x = mDownX - mEntry.Table.Balls[0].X;
            y = mDownY - mEntry.Table.Balls[0].Y;
            var len = Mathf.Sqrt(x * x + y * y);
            if (len > Grip && len > 0.001f)
            {
                var scale = Grip / len;
                x *= scale;
                y *= scale;
            }
        }

        private void SimToLocal(float x, float y, out float lx, out float ly)
        {
            lx = (x - PoolTable.Width * 0.5f) * Scale;
            ly = (y - PoolTable.Height * 0.5f) * Scale;
        }

        private bool ToSim(PointerEventData eventData, out float x, out float y)
        {
            x = 0f;
            y = 0f;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mFelt, eventData.position,
                    eventData.pressEventCamera, out var local))
            {
                return false;
            }

            x = local.x / Scale + PoolTable.Width * 0.5f;
            y = local.y / Scale + PoolTable.Height * 0.5f;
            return true;
        }
    }
}
