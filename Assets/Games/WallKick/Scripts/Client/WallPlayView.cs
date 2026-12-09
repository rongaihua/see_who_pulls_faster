//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 蹬墙局内。格子搭一次，每拍只挪人和推身体
//---

using UnityEngine;
using UnityEngine.UI;
using WallKick.Common;

namespace WallKick.Client
{

    /// <summary>
    /// 一关的画面。格子在打开时生成，人的图每拍只改位置。
    /// 左、右、跳按住的状态在键上，不每拍分配。
    /// </summary>
    public sealed class WallPlayView : MonoBehaviour
    {

        private const float Stride = 64f;

        private static readonly Color WallColor = new Color(0.38f, 0.42f, 0.48f);
        private static readonly Color SpikeColor = new Color(0.75f, 0.24f, 0.22f);
        private static readonly Color GoalColor = new Color(0.92f, 0.76f, 0.22f);
        private static readonly Color PlayerColor = new Color(0.95f, 0.86f, 0.35f);
        private static readonly Color ButtonColor = new Color(0.22f, 0.28f, 0.36f);
        private static readonly Color JumpColor = new Color(0.25f, 0.45f, 0.62f);

        private WallEntry mEntry;
        private int mEpoch;
        private RectTransform mBoard;
        private RectTransform mPlayer;
        private WallHold mLeft;
        private WallHold mRight;
        private WallHold mJump;
        private Text mStatus;
        private Button mNext;
        private float mAccum;
        private float mLevelHeight;
        private int mPhase;

        /// <summary>由入口搭一次。格子按这一关生成。</summary>
        public void Init(WallEntry entry)
        {
            WallArt.Load();
            mEntry = entry;
            mEpoch = entry.Epoch;
            var root = (RectTransform)transform;
            WallUi.Stretch(root);
            var level = entry.Level;
            var font = entry.Font;
            var sprite = entry.Sprite;

            var title = WallUi.Label(root, font, "第 " + (entry.Index + 1) + " 关", 48);
            WallUi.Place(title.rectTransform, 0f, 860f, 800f, 64f);

            mStatus = WallUi.Label(root, font, string.Empty, 36);
            WallUi.Place(mStatus.rectTransform, 0f, 790f, 800f, 48f);

            var boardGo = new GameObject("Board", typeof(RectTransform));
            boardGo.transform.SetParent(root, false);
            mBoard = (RectTransform)boardGo.transform;
            mLevelHeight = level.Height * Stride;
            WallUi.Place(mBoard, 0f, 40f, level.Width * Stride, mLevelHeight);
            BuildTiles(level, sprite);

            var playerGo = new GameObject("Player", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            playerGo.transform.SetParent(mBoard, false);
            var player = playerGo.GetComponent<Image>();
            player.sprite = WallArt.Player != null ? WallArt.Player : sprite;
            player.color = WallArt.Player != null ? Color.white : PlayerColor;
            player.preserveAspect = WallArt.Player != null;
            player.raycastTarget = false;
            mPlayer = player.rectTransform;
            var pw = WallSim.HalfW * 2f / WallLevel.Tile * Stride;
            var ph = WallSim.HalfH * 2f / WallLevel.Tile * Stride;
            mPlayer.sizeDelta = new Vector2(pw, ph);

            mNext = WallUi.Button(root, sprite, font, "下一关", 36, JumpColor, () => entry.StartLevel(entry.Index + 1));
            mNext.interactable = false;
            WallUi.Place(mNext.image.rectTransform, 0f, -560f, 360f, 90f);

            var restart = WallUi.Button(root, sprite, font, "重开", 36, ButtonColor, Restart);
            WallUi.Place(restart.image.rectTransform, -200f, -700f, 240f, 90f);
            var home = WallUi.Button(root, sprite, font, "主页", 36, ButtonColor, entry.ShowHome);
            WallUi.Place(home.image.rectTransform, 200f, -700f, 240f, 90f);

            mLeft = WallUi.Hold(root, sprite, font, "左", 40, ButtonColor);
            WallUi.Place(mLeft.GetComponent<Image>().rectTransform, -340f, -860f, 220f, 130f);
            mRight = WallUi.Hold(root, sprite, font, "右", 40, ButtonColor);
            WallUi.Place(mRight.GetComponent<Image>().rectTransform, 0f, -860f, 220f, 130f);
            mJump = WallUi.Hold(root, sprite, font, "跳", 40, JumpColor);
            WallUi.Place(mJump.GetComponent<Image>().rectTransform, 340f, -860f, 220f, 130f);

            PlacePlayer();
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            mAccum += Time.deltaTime;
            if (mAccum > 0.1f)
            {
                mAccum = 0.1f;
            }

            var steps = 0;
            var first = true;
            while (mAccum >= WallSim.TickDt && steps < 4 && !mEntry.Dead && !mEntry.Won)
            {
                var down = first && mJump.Pressed;
                if (down)
                {
                    mJump.Pressed = false;
                }

                first = false;
                var dir = 0;
                if (mLeft.Held && !mRight.Held)
                {
                    dir = -1;
                }
                else if (mRight.Held && !mLeft.Held)
                {
                    dir = 1;
                }

                mEntry.Tick(dir, down, mJump.Held);
                mAccum -= WallSim.TickDt;
                steps++;
            }

            PlacePlayer();
            NotePhase();
        }

        private void Restart()
        {
            mEntry.Restart();
            mPhase = 0;
            mStatus.text = string.Empty;
            mNext.interactable = false;
            mAccum = 0f;
            PlacePlayer();
        }

        private void NotePhase()
        {
            if (mEntry.Won)
            {
                if (mPhase == 1)
                {
                    return;
                }

                mPhase = 1;
                mStatus.text = "到了";
                mEntry.MarkCleared();
                mNext.interactable = mEntry.HasNext();
                return;
            }

            if (!mEntry.Dead || mPhase == 2)
            {
                return;
            }

            mPhase = 2;
            mStatus.text = mEntry.Y < 0f ? "掉下去了" : "扎到了";
        }

        private void PlacePlayer()
        {
            var level = mEntry.Level;
            var width = level.Width * Stride;
            var px = mEntry.X / WallLevel.Tile * Stride - width * 0.5f;
            var py = mEntry.Y / WallLevel.Tile * Stride - mLevelHeight * 0.5f;
            mPlayer.anchoredPosition = new Vector2(px, py);
        }

        private void BuildTiles(WallLevel level, Sprite sprite)
        {
            var width = level.Width * Stride;
            for (var row = 0; row < level.Height; row++)
            {
                for (var col = 0; col < level.Width; col++)
                {
                    var cell = level.At(col, row);
                    if (cell != '#' && cell != '^' && cell != 'G')
                    {
                        continue;
                    }

                    var go = new GameObject("Tile", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    go.transform.SetParent(mBoard, false);
                    var image = go.GetComponent<Image>();
                    image.sprite = sprite;
                    image.raycastTarget = false;
                    if (cell == '#')
                    {
                        if (WallArt.Wall != null)
                        {
                            image.sprite = WallArt.Wall;
                            image.color = Color.white;
                        }
                        else
                        {
                            image.color = WallColor;
                        }
                    }
                    else if (cell == '^')
                    {
                        image.color = SpikeColor;
                    }
                    else if (WallArt.Goal != null)
                    {
                        image.sprite = WallArt.Goal;
                        image.color = Color.white;
                    }
                    else
                    {
                        image.color = GoalColor;
                    }

                    var rect = image.rectTransform;
                    rect.anchorMin = new Vector2(0.5f, 0.5f);
                    rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.sizeDelta = new Vector2(Stride - 2f, Stride - 2f);
                    rect.anchoredPosition = new Vector2((col + 0.5f) * Stride - width * 0.5f,
                        (row + 0.5f) * Stride - mLevelHeight * 0.5f);
                }
            }
        }
    }
}
