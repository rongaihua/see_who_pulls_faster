//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 弹幕局内。格子是色块，拖动只改入口上的瞄准，不另记一局
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DanMu.Common;

namespace DanMu.Client
{

    /// <summary>把这一局画出来。弹和人每帧只改位置。</summary>
    public sealed class DanMuPlayView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {

        private const float kScale = 3f;

        private static readonly Color ShotColor = new Color(1f, 0.92f, 0.35f, 1f);
        private static readonly Color BulletColor = new Color(0.95f, 0.28f, 0.38f, 1f);
        private static readonly Color EnemyColor = new Color(0.95f, 0.55f, 0.22f, 1f);
        private static readonly Color BossColor = new Color(0.72f, 0.35f, 0.88f, 1f);
        private static readonly Color ShipColor = new Color(0.35f, 0.72f, 0.98f, 1f);
        private static readonly Color ButtonColor = new Color(0.16f, 0.22f, 0.32f, 0.92f);

        private DanMuEntry mEntry;
        private int mEpoch;
        private Image[] mBullets;
        private Image[] mShots;
        private Image[] mEnemies;
        private RectTransform mShip;
        private RectTransform mCore;
        private Text mLives;
        private Text mGraze;
        private Text mScore;
        private Text mResult;
        private Button mNext;
        private Button mAgain;
        private int mShownLives = -1;
        private int mShownGraze = -1;
        private int mShownScore = -1;
        private int mShownPhase = -1;

        /// <summary>槽位只建一次。</summary>
        public void Init(DanMuEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            var image = gameObject.AddComponent<Image>();
            image.sprite = entry.Sprite;
            image.color = new Color(0.05f, 0.06f, 0.1f, 1f);
            image.raycastTarget = true;

            var font = entry.Font;
            var sprite = entry.Sprite;
            var game = entry.Game;
            mBullets = new Image[game.BulletSlots];
            for (var i = 0; i < mBullets.Length; i++)
            {
                mBullets[i] = DanMuUi.Block(transform, sprite, BulletColor);
                DanMuUi.Place(mBullets[i].rectTransform, 0f, 0f, 24f, 24f);
                mBullets[i].enabled = false;
            }

            mShots = new Image[game.ShotSlots];
            for (var i = 0; i < mShots.Length; i++)
            {
                mShots[i] = DanMuUi.Block(transform, sprite, ShotColor);
                DanMuUi.Place(mShots[i].rectTransform, 0f, 0f, 16f, 28f);
                mShots[i].enabled = false;
            }

            mEnemies = new Image[game.EnemySlots];
            for (var i = 0; i < mEnemies.Length; i++)
            {
                mEnemies[i] = DanMuUi.Block(transform, sprite, EnemyColor);
                DanMuUi.Place(mEnemies[i].rectTransform, 0f, 0f, 48f, 48f);
                mEnemies[i].enabled = false;
            }

            var ship = DanMuUi.Block(transform, sprite, ShipColor);
            DanMuUi.Place(ship.rectTransform, 0f, 0f, 42f, 52f);
            mShip = ship.rectTransform;
            var core = DanMuUi.Block(transform, sprite, Color.white);
            DanMuUi.Place(core.rectTransform, 0f, 0f, 24f, 24f);
            mCore = core.rectTransform;

            var title = DanMuUi.Label(transform, font, DanMuCatalog.Name(game.Stage), 40);
            DanMuUi.Place(title.rectTransform, 0f, 880f, 400f, 56f);
            mLives = DanMuUi.Label(transform, font, string.Empty, 32);
            DanMuUi.Place(mLives.rectTransform, -360f, 800f, 280f, 48f);
            mGraze = DanMuUi.Label(transform, font, string.Empty, 32);
            DanMuUi.Place(mGraze.rectTransform, 0f, 800f, 280f, 48f);
            mScore = DanMuUi.Label(transform, font, string.Empty, 32);
            DanMuUi.Place(mScore.rectTransform, 360f, 800f, 280f, 48f);

            var home = DanMuUi.Button(transform, sprite, font, "主页", 30, ButtonColor, entry.ShowHome);
            DanMuUi.Place(home.image.rectTransform, 400f, 880f, 160f, 64f);

            mResult = DanMuUi.Label(transform, font, string.Empty, 64);
            DanMuUi.Place(mResult.rectTransform, 0f, 80f, 800f, 90f);
            mResult.gameObject.SetActive(false);
            mNext = DanMuUi.Button(transform, sprite, font, "下一关", 34, ButtonColor, entry.NextStage);
            DanMuUi.Place(mNext.image.rectTransform, 0f, -60f, 360f, 90f);
            mNext.gameObject.SetActive(false);
            mAgain = DanMuUi.Button(transform, sprite, font, "重开", 34, ButtonColor, entry.Restart);
            DanMuUi.Place(mAgain.image.rectTransform, 0f, -180f, 360f, 90f);
            mAgain.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (mEntry == null || mEpoch != mEntry.Epoch || mEntry.Game == null)
            {
                return;
            }

            var game = mEntry.Game;
            Paint(game);
            PaintHud(game);
            if (game.Phase == mShownPhase)
            {
                return;
            }

            mShownPhase = game.Phase;
            if (game.Phase == DanMuGame.PhasePlay)
            {
                return;
            }

            mResult.gameObject.SetActive(true);
            mResult.text = game.Phase == DanMuGame.PhaseWon ? "过关" : "失手";
            mAgain.gameObject.SetActive(true);
            mNext.gameObject.SetActive(game.Phase == DanMuGame.PhaseWon && game.Stage + 1 < DanMuCatalog.StageCount);
        }

        /// <summary>按下或拖动都把自机往这个点靠。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            Aim(eventData);
        }

        /// <summary>拖动。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            Aim(eventData);
        }

        /// <summary>松开就交给键盘。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (mEntry != null && mEpoch == mEntry.Epoch)
            {
                mEntry.ClearAim();
            }
        }

        private void Aim(PointerEventData eventData)
        {
            if (mEntry == null || mEpoch != mEntry.Epoch)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, eventData.position,
                    eventData.pressEventCamera, out var local))
            {
                return;
            }

            mEntry.SetAim(local.x / kScale + DanMuCatalog.Width * 0.5f);
        }

        private void Paint(DanMuGame game)
        {
            var scale = (float)DanMuCatalog.Scale;
            for (var i = 0; i < mBullets.Length; i++)
            {
                var on = game.BulletOn(i) != 0;
                mBullets[i].enabled = on;
                if (!on)
                {
                    continue;
                }

                Put(mBullets[i].rectTransform, game.BulletX(i) / scale, game.BulletY(i) / scale);
            }

            for (var i = 0; i < mShots.Length; i++)
            {
                var on = game.ShotOn(i) != 0;
                mShots[i].enabled = on;
                if (!on)
                {
                    continue;
                }

                Put(mShots[i].rectTransform, game.ShotX(i) / scale, game.ShotY(i) / scale);
            }

            for (var i = 0; i < mEnemies.Length; i++)
            {
                var on = game.EnemyOn(i) != 0;
                var image = mEnemies[i];
                var was = image.enabled;
                image.enabled = on;
                if (!on)
                {
                    continue;
                }

                if (!was)
                {
                    var radius = game.EnemyRadius(i) * 2f * kScale;
                    image.rectTransform.sizeDelta = new Vector2(radius, radius);
                    image.color = game.EnemyKind(i) == DanMuCatalog.KindRing ||
                                  game.EnemyKind(i) == DanMuCatalog.KindFan
                        ? BossColor
                        : EnemyColor;
                }

                Put(image.rectTransform, game.EnemyX(i) / scale, game.EnemyY(i) / scale);
            }

            var px = game.PlayerX;
            var py = game.PlayerY;
            Put(mShip, px, py + 6f);
            Put(mCore, px, py);
        }

        private void PaintHud(DanMuGame game)
        {
            if (mShownLives != game.Lives)
            {
                mShownLives = game.Lives;
                mLives.text = "残机 " + mShownLives.ToString();
            }

            if (mShownGraze != game.StageGraze)
            {
                mShownGraze = game.StageGraze;
                mGraze.text = "擦弹 " + mShownGraze.ToString();
            }

            if (mShownScore != game.Score)
            {
                mShownScore = game.Score;
                mScore.text = mShownScore.ToString();
            }
        }

        private static void Put(RectTransform rect, float simX, float simY)
        {
            rect.anchoredPosition = new Vector2((simX - DanMuCatalog.Width * 0.5f) * kScale,
                (simY - DanMuCatalog.Height * 0.5f) * kScale);
        }
    }
}
