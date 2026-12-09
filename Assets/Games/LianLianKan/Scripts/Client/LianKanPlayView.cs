//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看一局的点选界面。牌在入口那一盘上，这里只负责画和点
//---

using LianLianKan.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LianLianKan.Client
{

    /// <summary>
    /// 一局的棋盘和按钮。关掉这个界面时，格子跟着销毁。牌面留在入口上。
    /// </summary>
    public sealed class LianKanPlayView : MonoBehaviour
    {

        private const float BoardWidth = 1480f;
        private const float BoardHeight = 720f;
        private const float MaxStride = 150f;

        private LianKanEntry mEntry;
        private RectTransform mTiles;
        private Text mStatus;
        private Button mShuffle;
        private Button mNext;
        private bool mHasSelection;
        private int mSelX;
        private int mSelY;
        private bool mReported;
        private float mStride;
        private float mTileSize;

        /// <summary>入口发完牌之后调用。</summary>
        public void Init(LianKanEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;
            LianKanUi.Stretch(root);
            var board = entry.Board;
            mStride = Mathf.Min(MaxStride, BoardWidth / board.Cols, BoardHeight / board.Rows);
            mTileSize = mStride * 0.86f;

            mStatus = LianKanUi.Label("Status", root, entry.Font, string.Empty, 44, TextAnchor.MiddleCenter);
            mStatus.color = entry.Theme.Text;
            Place(mStatus.rectTransform, 0f, 480f, 1200f, 56f);

            var tiles = new GameObject("Tiles", typeof(RectTransform));
            tiles.transform.SetParent(root, false);
            mTiles = (RectTransform)tiles.transform;
            mTiles.anchorMin = new Vector2(0.5f, 0.5f);
            mTiles.anchorMax = new Vector2(0.5f, 0.5f);
            mTiles.pivot = new Vector2(0.5f, 0.5f);
            mTiles.anchoredPosition = new Vector2(0f, 16f);
            mTiles.sizeDelta = new Vector2(mStride * board.Cols, mStride * board.Rows);

            var theme = entry.Theme;
            mShuffle = MakeButton("Shuffle", "洗牌", -450f, theme.Button, OnShuffle);
            MakeButton("Restart", "重开", -150f, theme.Button, () => mEntry.RestartLevel());
            mNext = MakeButton("Next", "下一关", 150f, theme.Disabled, OnNext);
            MakeButton("Home", "主页", 450f, theme.Button, () => mEntry.ShowHome());
            Rebuild();
        }

        private Button MakeButton(string name, string title, float x, Color color, UnityEngine.Events.UnityAction click)
        {
            var button = LianKanUi.Button(name, transform, mEntry.Sprite, mEntry.Font, title, 34, color, click,
                mEntry.Theme.Mark);
            Place(button.image.rectTransform, x, -470f, 260f, 72f);
            return button;
        }

        private void OnShuffle()
        {
            if (mEntry.Board.IsWon)
            {
                return;
            }

            if (!mEntry.ShuffleLevel())
            {
                mStatus.text = "洗不开";
                return;
            }

            mHasSelection = false;
            Rebuild();
        }

        private void OnNext()
        {
            if (!mEntry.Board.IsWon || !mEntry.HasNext)
            {
                return;
            }

            mEntry.StartLevel(mEntry.LevelIndex + 1);
        }

        private void Select(int x, int y)
        {
            var board = mEntry.Board;
            if (board.IsWon || board.Top(x, y) == 0)
            {
                return;
            }

            if (!mHasSelection || (mSelX == x && mSelY == y))
            {
                mHasSelection = !(mHasSelection && mSelX == x && mSelY == y);
                mSelX = x;
                mSelY = y;
                Rebuild();
                return;
            }

            if (board.TryRemove(mSelX, mSelY, x, y))
            {
                mHasSelection = false;
                Rebuild();
                return;
            }

            mSelX = x;
            mSelY = y;
            mHasSelection = true;
            Rebuild();
        }

        private void Rebuild()
        {
            ClearTiles();
            var board = mEntry.Board;
            var theme = mEntry.Theme;
            var originX = (board.Cols - 1) * 0.5f;
            var originY = (board.Rows - 1) * 0.5f;
            for (var y = 0; y < board.Rows; y++)
            {
                for (var x = 0; x < board.Cols; x++)
                {
                    var height = board.HeightAt(x, y);
                    if (height == 0)
                    {
                        continue;
                    }

                    var type = board.Top(x, y);
                    var selected = mHasSelection && mSelX == x && mSelY == y;
                    var pos = new Vector2((x - originX) * mStride, (originY - y) * mStride);
                    var art = theme.TileSprite(type, mEntry.LevelIndex);
                    if (art != null)
                    {
                        DrawArt(pos, art, height, selected, theme, x, y);
                        continue;
                    }

                    var color = theme.Tile(type);
                    if (height > 1)
                    {
                        var shadow = LianKanUi.Panel("Shadow", mTiles, mEntry.Sprite,
                            new Color(color.r * 0.45f, color.g * 0.45f, color.b * 0.45f));
                        shadow.raycastTarget = false;
                        var shadowRect = shadow.rectTransform;
                        shadowRect.anchoredPosition = pos + new Vector2(mStride * 0.1f, -mStride * 0.1f);
                        shadowRect.sizeDelta = new Vector2(mTileSize, mTileSize);
                    }

                    var tile = LianKanUi.Panel("Tile", mTiles, mEntry.Sprite, selected ? theme.Selected : color);
                    PlaceTile(tile, pos, mTileSize, x, y);
                    var mark = LianKanUi.Label("Mark", tile.transform, mEntry.Font, type.ToString(), 42,
                        TextAnchor.MiddleCenter);
                    mark.color = selected ? theme.SelectedMark : theme.Mark;
                    mark.raycastTarget = false;
                    LianKanUi.Stretch(mark.rectTransform);
                }
            }

            var won = board.IsWon;
            if (won && !mReported)
            {
                mReported = true;
                mEntry.MarkCleared();
            }

            mShuffle.interactable = !won;
            ((Image)mShuffle.targetGraphic).color = won ? theme.Disabled : theme.Button;
            mNext.interactable = won && mEntry.HasNext;
            ((Image)mNext.targetGraphic).color = mNext.interactable ? theme.Next : theme.Disabled;

            var title = "第 " + (mEntry.LevelIndex + 1) + " 关";
            if (won)
            {
                mStatus.text = mEntry.HasNext ? title + "  过关" : title + "  全部过关";
            }
            else if (board.IsStuck())
            {
                mStatus.text = title + "  死局";
            }
            else
            {
                mStatus.text = title + "  剩余 " + board.TileCount;
            }
        }

        private void DrawArt(Vector2 pos, Sprite art, int height, bool selected, LianKanTheme theme, int x, int y)
        {
            if (height > 1)
            {
                var shadow = LianKanUi.Icon("Shadow", mTiles, art, new Color(0.72f, 0.72f, 0.72f, 1f));
                shadow.raycastTarget = false;
                var shadowRect = shadow.rectTransform;
                shadowRect.anchoredPosition = pos + new Vector2(mStride * 0.08f, -mStride * 0.08f);
                shadowRect.sizeDelta = new Vector2(mTileSize, mTileSize);
            }

            if (selected)
            {
                var ring = LianKanUi.Panel("Ring", mTiles, mEntry.Sprite, theme.Selected);
                ring.raycastTarget = false;
                var ringRect = ring.rectTransform;
                ringRect.anchoredPosition = pos;
                var ringSize = mTileSize * 1.1f;
                ringRect.sizeDelta = new Vector2(ringSize, ringSize);
            }

            var tile = LianKanUi.Icon("Tile", mTiles, art, Color.white);
            var size = selected ? mTileSize * 1.04f : mTileSize;
            PlaceTile(tile, pos, size, x, y);
        }

        private void PlaceTile(Image tile, Vector2 pos, float size, int x, int y)
        {
            var rect = tile.rectTransform;
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(size, size);
            var button = tile.gameObject.AddComponent<Button>();
            button.targetGraphic = tile;
            var capturedX = x;
            var capturedY = y;
            button.onClick.AddListener(() => Select(capturedX, capturedY));
        }

        private void ClearTiles()
        {
            for (var i = mTiles.childCount - 1; i >= 0; i--)
            {
                Destroy(mTiles.GetChild(i).gameObject);
            }
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
