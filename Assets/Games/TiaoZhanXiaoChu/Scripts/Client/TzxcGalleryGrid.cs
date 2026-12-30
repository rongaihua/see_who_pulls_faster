//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-30
// Desc: 图鉴只铺看得见的格子，滑出屏幕的收回来再用
//---

using System.Collections.Generic;
using Tzxc.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 图鉴虚拟列表。830 关不再一次建完，只保留视口附近的格子。
    /// </summary>
    public sealed class TzxcGalleryGrid : MonoBehaviour
    {
        private const int Columns = 4;
        private const float CellW = 190f;
        private const float CellH = 260f;
        private const float GapX = 14f;
        private const float GapY = 16f;
        private const float Pad = 8f;
        private const int ExtraRows = 2;

        private TzxcHomeView mHome;
        private TzxcGameEntry mEntry;
        private IReadOnlyList<TzxcLevel> mLevels;
        private byte[] mPalette;
        private RectTransform mContent;
        private RectTransform mViewport;
        private ScrollRect mScroll;
        private readonly List<Cell> mPool = new List<Cell>();
        private int mFirst = -1;
        private float mStrideX;
        private float mStrideY;

        /// <summary>挂到已有的滚动内容上，按关卡数铺高度。</summary>
        public void Bind(TzxcHomeView home, TzxcGameEntry entry, ScrollRect scroll, RectTransform viewport,
            RectTransform content, IReadOnlyList<TzxcLevel> levels, byte[] palette)
        {
            mHome = home;
            mEntry = entry;
            mScroll = scroll;
            mViewport = viewport;
            mContent = content;
            mLevels = levels;
            mPalette = palette;
            mStrideX = CellW + GapX;
            mStrideY = CellH + GapY;
            var rows = (levels.Count + Columns - 1) / Columns;
            var height = Pad * 2f + rows * CellH + Mathf.Max(0, rows - 1) * GapY;
            content.sizeDelta = new Vector2(0f, height);
            var fitter = content.GetComponent<ContentSizeFitter>();
            if (fitter != null)
            {
                fitter.enabled = false;
            }

            var grid = content.GetComponent<GridLayoutGroup>();
            if (grid != null)
            {
                grid.enabled = false;
            }

            scroll.onValueChanged.AddListener(OnScroll);
            Rebuild(true);
        }

        private void OnScroll(Vector2 _)
        {
            Rebuild(false);
        }

        private void LateUpdate()
        {
            Rebuild(false);
        }

        /// <summary>按当前滚动位置重绑看得见的格子。</summary>
        private void Rebuild(bool force)
        {
            if (mLevels == null || mContent == null || mViewport == null)
            {
                return;
            }

            var viewH = mViewport.rect.height;
            if (viewH < 1f)
            {
                viewH = 840f;
            }

            var y = mContent.anchoredPosition.y;
            if (y < 0f)
            {
                y = 0f;
            }

            var firstRow = Mathf.FloorToInt(y / mStrideY) - 1;
            if (firstRow < 0)
            {
                firstRow = 0;
            }

            var visibleRows = Mathf.CeilToInt(viewH / mStrideY) + ExtraRows;
            var first = firstRow * Columns;
            if (!force && first == mFirst && mPool.Count > 0)
            {
                return;
            }

            mFirst = first;
            var need = visibleRows * Columns;
            while (mPool.Count < need)
            {
                mPool.Add(CreateCell());
            }

            for (var i = 0; i < mPool.Count; i++)
            {
                var index = first + i;
                if (i < need && index < mLevels.Count)
                {
                    BindCell(mPool[i], index);
                }
                else
                {
                    mPool[i].Root.gameObject.SetActive(false);
                }
            }
        }

        private Cell CreateCell()
        {
            var item = TzxcUi.Image("Level", mContent, "land", Color.white);
            item.raycastTarget = true;
            var rect = item.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(CellW, CellH);

            var button = item.gameObject.AddComponent<Button>();
            button.targetGraphic = item;
            button.transition = Selectable.Transition.None;
            var cell = new Cell
            {
                Root = rect,
                Image = item,
                Button = button
            };
            button.onClick.AddListener(() => OnClick(cell));

            cell.Number = TzxcUi.OutlinedText("Number", item.transform, string.Empty, 30, Color.white);
            TzxcUi.Center(cell.Number.rectTransform, 95f, 232f, 160f, 44f);

            var raw = new GameObject("Thumb", typeof(RectTransform), typeof(RawImage));
            cell.ThumbRect = (RectTransform)raw.transform;
            cell.ThumbRect.SetParent(item.transform, false);
            cell.Thumb = raw.GetComponent<RawImage>();
            cell.Thumb.raycastTarget = false;

            cell.Play = TzxcUi.Text("Play", item.transform, "开始", 28, new Color(0.2f, 0.45f, 0.2f));
            TzxcUi.Center(cell.Play.rectTransform, 95f, 120f, 160f, 40f);
            cell.LockLabel = TzxcUi.Text("LockLabel", item.transform, "未解锁", 24, new Color(0.35f, 0.28f, 0.22f));
            TzxcUi.Center(cell.LockLabel.rectTransform, 95f, 120f, 160f, 40f);
            return cell;
        }

        private void BindCell(Cell cell, int index)
        {
            var level = mLevels[index];
            var unlocked = mEntry.IsLevelUnlocked(index);
            var cleared = TzxcPlayerData.Cleared.Contains(level.Number);
            cell.Index = index;
            cell.Level = level;
            cell.Unlocked = unlocked;
            cell.Cleared = cleared;
            cell.Root.gameObject.SetActive(true);
            cell.Image.color = unlocked ? new Color(1f, 0.95f, 0.86f) : new Color(0.72f, 0.68f, 0.64f);
            cell.Number.text = level.Number.ToString();

            var col = index % Columns;
            var row = index / Columns;
            var x = Pad + CellW * 0.5f + col * mStrideX;
            var y = -(Pad + CellH * 0.5f + row * mStrideY);
            cell.Root.anchoredPosition = new Vector2(x, y);

            if (cleared)
            {
                var square = level.Width == level.Height;
                cell.Thumb.texture = TzxcLevelTexture.Get(level, mPalette);
                cell.Thumb.gameObject.SetActive(true);
                TzxcUi.Center(cell.ThumbRect, 95f, 112f, 160f, square ? 160f : 200f);
                cell.Play.gameObject.SetActive(false);
                cell.LockLabel.gameObject.SetActive(false);
            }
            else if (unlocked)
            {
                cell.Thumb.gameObject.SetActive(false);
                cell.Play.gameObject.SetActive(true);
                cell.LockLabel.gameObject.SetActive(false);
            }
            else
            {
                cell.Thumb.gameObject.SetActive(false);
                cell.Play.gameObject.SetActive(false);
                cell.LockLabel.gameObject.SetActive(true);
            }
        }

        private void OnClick(Cell cell)
        {
            if (cell.Level == null || mHome == null || mEntry == null)
            {
                return;
            }

            if (!cell.Unlocked)
            {
                mEntry.Toast("还没解锁");
                return;
            }

            if (cell.Cleared)
            {
                mHome.ShowPicture(cell.Level);
                return;
            }

            mHome.CloseGalleryAndStart(cell.Level.Number);
        }

        private sealed class Cell
        {
            public RectTransform Root;
            public Image Image;
            public Button Button;
            public TMPro.TextMeshProUGUI Number;
            public RawImage Thumb;
            public RectTransform ThumbRect;
            public TMPro.TextMeshProUGUI Play;
            public TMPro.TextMeshProUGUI LockLabel;
            public int Index;
            public TzxcLevel Level;
            public bool Unlocked;
            public bool Cleared;
        }
    }
}
