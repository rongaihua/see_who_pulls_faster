//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 《挑战消除》游戏界面：像素墙、车位、盒子队列、蚂蚁、道具、结算
//---

using System.Collections.Generic;
using TMPro;
using Tzxc.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 一关的界面和表现。规则都在 TzxcGame / TzxcBoard 里。
    /// </summary>
    public sealed class TzxcGameView : MonoBehaviour
    {
        private const float DesignW = 1080f;
        private const float DesignH = 1920f;
        private const float HoleX = 542f;
        // 桶高 118，左右缝是 172-148=24。行距按同样的缝留，上下联动线才露在两桶之间。
        private const float QueueRowStep = 142f;
        private const float QueueColumnStep = 172f;
        private const float QueueBoxHeight = 118f;
        private const float QueueDesignTop = 1496f;
        /// <summary>底栏上最高那颗道具徽章的上沿，底栏本地坐标。</summary>
        private const float BoosterTop = 1708.5f;
        private const float SpawnInterval = 0.18f;

        // 和原版 MainPage 同一套：下排 198/370/542/714/886，上排把中间让给洞
        private static readonly float[] SlotX = { 198f, 370f, 542f, 714f, 886f, 198f, 370f, 714f, 886f };
        private static readonly Vector2[] LegHip =
        {
            new Vector2(-8f, 12f), new Vector2(-12f, 0f), new Vector2(-8f, -12f),
            new Vector2(8f, 12f), new Vector2(12f, 0f), new Vector2(8f, -12f)
        };

        private float mFrameX = 65f;
        private float mFrameY = 57f;
        private float mFrameW = 950f;
        private float mFrameH = 1028f;
        // wall_XX 是 1080×1296。直边开口到侧框消失为止，再往下是透明，纸和墙不能铺出去。
        private const float FrameSpriteW = 1080f;
        private const float FrameSpriteH = 1296f;
        private const float HoleSpriteX = 168f;
        private const float HoleSpriteY = 280f;
        private const float HoleSpriteW = 744f;
        private const float HoleSpriteH = 984f;
        private float mHoleY = 1240f;
        private float mQueueTop = 1496f;
        private float mCanvasH = DesignH;
        private int mVisibleRows = 2;
        private readonly float[] mSlotY = { 1370f, 1370f, 1370f, 1370f, 1370f, 1240f, 1240f, 1240f, 1240f };

        private TzxcGameEntry mEntry;
        private TzxcLevel mLevel;
        private TzxcGame mGame;
        private byte[] mPalette;

        private RectTransform mRoot;
        private RectTransform mBoxRoot;
        private RectTransform mLinkRoot;
        private readonly List<Image> mLinkLines = new List<Image>();
        private readonly List<int> mLinkGroupIds = new List<int>(8);
        private readonly List<TzxcBoxView>[] mLinkBuckets = new List<TzxcBoxView>[256];
        private int mLinkUsed;
        private RectTransform mAntRoot;
        private RectTransform mFxRoot;

        private float mWallX;
        private float mWallY;
        private float mWallW;
        private float mWallH;
        private float mCell;
        private TzxcWallTexture mWall;
        private RawImage mWallRaw;
        private bool mWallDirty;

        private readonly Dictionary<TzxcBox, TzxcBoxView> mBoxViews = new Dictionary<TzxcBox, TzxcBoxView>();
        private readonly List<TzxcBoxView> mBoxViewList = new List<TzxcBoxView>();
        private readonly List<TzxcAnt> mAnts = new List<TzxcAnt>();
        private readonly List<TzxcFx> mFx = new List<TzxcFx>();
        private readonly Stack<TzxcAnt> mAntPool = new Stack<TzxcAnt>();
        private readonly Stack<Image> mFxPool = new Stack<Image>();
        private readonly HashSet<int> mReserved = new HashSet<int>();
        private readonly Image[] mSlotBacks = new Image[TzxcGame.SlotCount];
        private readonly GameObject[] mSlotLocks = new GameObject[TzxcGame.SlotCount];
        private readonly TextMeshProUGUI[] mSlotLockCounts = new TextMeshProUGUI[TzxcGame.SlotCount];

        private TextMeshProUGUI mLevelText;
        private readonly TextMeshProUGUI[] mBoosterCounts = new TextMeshProUGUI[4];

        private int mSpeed = 1;

        private bool mDroneMode;
        private bool mVacuumMode;
        private bool mPaused;
        private bool mCapacityWarned;
        private bool mFinished;
        private float mSpawnTimer;
        private float mCheckTimer;
        private float mStuckTimer;
        private GameObject mOverlay;

        /// <summary>
        /// 预制里已经有架子时只接线，再按这一关铺墙和盒子。
        /// </summary>
        public void Open(TzxcGameEntry entry, TzxcLevel level, byte[] palette)
        {
            mEntry = entry;
            mLevel = level;
            mPalette = palette;
            mGame = new TzxcGame(level);
            mCapacityWarned = false;
            var canvas = entry.ReferenceSize();
            mCanvasH = Mathf.Max(DesignH, canvas.y);
            if (transform.Find("Stage") == null)
            {
                BuildShell();
            }

            FitStage();
            EnsurePattern(canvas.x, mCanvasH);
            ApplyLayout();
            BindChrome();
            BuildLevel();
            BuildQueue();
            RefreshQueueLayout();
            RefreshSlots();
            UpdateHud();
        }

        /// <summary>
        /// 搭关卡页架子：车位、底栏、道具。墙和盒子跟关卡走，不进预制。
        /// </summary>
        public void BuildShell()
        {
            StretchRoot();
            var stage = TzxcUi.Rect("Stage", transform);
            mRoot = stage;
            var top = TzxcUi.Sheet("Top", stage, false);
            var bottom = TzxcUi.Sheet("Bottom", stage, true);
            var front = TzxcUi.Sheet("Front", stage, false);

            mLinkRoot = TzxcUi.Rect("Links", stage);
            TzxcUi.Stretch(mLinkRoot);
            mBoxRoot = TzxcUi.Rect("Boxes", stage);
            TzxcUi.Stretch(mBoxRoot);
            mAntRoot = TzxcUi.Rect("Ants", stage);
            TzxcUi.Stretch(mAntRoot);
            mFxRoot = TzxcUi.Rect("Fx", stage);
            TzxcUi.Stretch(mFxRoot);

            var hole = TzxcUi.Image("Hole", top, "hole", Color.white);
            TzxcUi.Center(hole.rectTransform, HoleX, 1240f, 138f, 118f);
            BuildSlots(top);

            var bottomBg = TzxcUi.Image("BottomBg", top, "img_bottom", Color.white);
            TzxcUi.Center(bottomBg.rectTransform, 540f, 1894f, 1722f, 894f);

            var dock = TzxcUi.Image("BottomDock", bottom, "img_bottom_dock", Color.white);
            TzxcUi.Center(dock.rectTransform, 540f, 1867f, 1452f, 128f);

            MakeBooster(bottom, 0, 222f, 1804f, "badge_helicopter", "无人机");
            MakeBooster(bottom, 1, 429f, 1801f, "badge_speed", "加速");
            MakeBooster(bottom, 2, 640f, 1805f, "badge_primary", "洗牌");
            MakeBooster(bottom, 3, 854f, 1807f, "badge_quick", "吸尘器");

            var levelBar = TzxcUi.Image("LevelBar", front, "img_level_sign", Color.white);
            TzxcUi.TopLeft(levelBar.rectTransform, 35f, 281f, 254f, 69f);
            var levelText = TzxcUi.OutlinedText("LevelText", front, "关卡", 36, Color.white);
            TzxcUi.TopLeft(levelText.rectTransform, 35f, 281f, 254f, 69f);
            var settings = TzxcUi.Button("Settings", front, "icon_settings", Color.white, null);
            TzxcUi.Center(settings.image.rectTransform, 86f, 202f, 101f, 101f);

            top.SetSiblingIndex(0);
            mLinkRoot.SetSiblingIndex(1);
            mBoxRoot.SetSiblingIndex(2);
            mAntRoot.SetSiblingIndex(3);
            mFxRoot.SetSiblingIndex(4);
            bottom.SetSiblingIndex(5);
            front.SetSiblingIndex(6);
            FitStage();
        }

        /// <summary>根节点铺满父画布。</summary>
        private void StretchRoot()
        {
            var full = (RectTransform)transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero;
            full.offsetMax = Vector2.zero;
            full.localScale = Vector3.one;
        }

        /// <summary>
        /// 舞台按当前画布高度居中。宽固定 1080。
        /// </summary>
        private void FitStage()
        {
            mRoot = transform.Find("Stage") as RectTransform;
            if (mRoot == null)
            {
                return;
            }

            mRoot.anchorMin = new Vector2(0.5f, 0.5f);
            mRoot.anchorMax = new Vector2(0.5f, 0.5f);
            mRoot.pivot = new Vector2(0.5f, 0.5f);
            mRoot.anchoredPosition = Vector2.zero;
            mRoot.sizeDelta = new Vector2(DesignW, mCanvasH);
        }

        /// <summary>预制生成时把滚动底纹也一起存进去。</summary>
        public void BuildPatternForEditor()
        {
            EnsurePattern(1080f, 1920f);
        }

        /// <summary>
        /// 底纹不齐就拆掉重铺，渐变在下、滚动纹在上。
        /// </summary>
        private void EnsurePattern(float width, float height)
        {
            var pattern = transform.Find("Pattern");
            var oldBackground = transform.Find("PatternBg");
            if (pattern != null && pattern.GetComponent<TzxcPatternScroller>() != null && oldBackground != null)
            {
                return;
            }

            DestroyPatternChild(pattern);
            DestroyPatternChild(oldBackground);

            TzxcUi.PatternBackground(transform, width, height);
            var background = transform.Find("PatternBg");
            var tiles = transform.Find("Pattern");
            if (background != null)
            {
                background.SetAsFirstSibling();
            }

            if (tiles != null)
            {
                tiles.SetSiblingIndex(1);
            }
        }

        /// <summary>
        /// 先关掉再拆，避免编辑器里拆到一半还画一帧。
        /// </summary>
        private static void DestroyPatternChild(Transform child)
        {
            if (child == null)
            {
                return;
            }

            child.gameObject.SetActive(false);
            if (Application.isPlaying)
            {
                Object.Destroy(child.gameObject);
            }
            else
            {
                Object.DestroyImmediate(child.gameObject);
            }
        }

        /// <summary>
        /// 把预制上的关卡字、设置、道具和车位接到这一局。
        /// </summary>
        private void BindChrome()
        {
            mRoot = (RectTransform)transform.Find("Stage");
            mBoxRoot = (RectTransform)mRoot.Find("Boxes");
            mAntRoot = (RectTransform)mRoot.Find("Ants");
            mFxRoot = (RectTransform)mRoot.Find("Fx");
            mLinkRoot = (RectTransform)mRoot.Find("Links");
            if (mLinkRoot == null)
            {
                mLinkRoot = TzxcUi.Rect("Links", mRoot);
                TzxcUi.Stretch(mLinkRoot);
                mLinkRoot.SetSiblingIndex(mBoxRoot.GetSiblingIndex());
            }
            var level = TzxcUi.FindNamed(mRoot, "LevelText");
            mLevelText = level != null ? level.GetComponent<TextMeshProUGUI>() : null;

            var settings = TzxcUi.FindNamed(mRoot, "Settings");
            TzxcUi.BindClick(settings != null ? settings.GetComponent<Button>() : null, ShowSettings, true);
            BindBooster(0, ToggleDrone);
            BindBooster(1, ToggleSpeed);
            BindBooster(2, UseShuffle);
            BindBooster(3, ToggleVacuum);

            var top = mRoot.Find("Top");
            for (var i = 0; i < TzxcGame.SlotCount; i++)
            {
                var slot = top.Find("Slot" + i);
                mSlotBacks[i] = slot != null ? slot.GetComponent<Image>() : null;
                var button = slot != null ? slot.GetComponent<Button>() : null;
                var index = i;
                TzxcUi.BindClick(button, () => OnSlotClicked(index), false);
            }
        }

        /// <summary>
        /// 给一颗道具徽章绑点击，并记下数量文字。
        /// </summary>
        private void BindBooster(int index, UnityEngine.Events.UnityAction action)
        {
            var booster = TzxcUi.FindNamed(mRoot, "Booster" + index);
            TzxcUi.BindClick(booster != null ? booster.GetComponent<Button>() : null, action, true);
            var count = booster != null ? TzxcUi.FindNamed(booster, "Count") : null;
            mBoosterCounts[index] = count != null ? count.GetComponent<TextMeshProUGUI>() : null;
        }

        /// <summary>
        /// 相框、纸、像素墙贴在顶层开口上。底栏贴屏幕底，队列在车位和道具之间往下排，最后一排贴住道具上沿。
        /// </summary>
        private void ApplyLayout()
        {
            var shift = mCanvasH - DesignH;
            mFrameX = 65f;
            mFrameY = 57f;
            mFrameW = 950f;
            mFrameH = 1028f;
            mHoleY = 1240f;
            for (var i = 0; i < mSlotY.Length; i++)
            {
                mSlotY[i] = i < 5 ? 1370f : 1240f;
            }

            var lastCenter = shift + BoosterTop - QueueBoxHeight * 0.5f;
            var rows = (int)((lastCenter - QueueDesignTop) / QueueRowStep) + 1;
            if (rows < 2)
            {
                rows = 2;
            }

            mVisibleRows = rows;
            mQueueTop = lastCenter - (rows - 1) * QueueRowStep;
            StretchBottomSand();
        }

        /// <summary>
        /// 沙地从原版上沿铺到屏幕底，盖住加高后的队列。
        /// </summary>
        private void StretchBottomSand()
        {
            var sand = mRoot.Find("Top/BottomBg") as RectTransform;
            if (sand == null)
            {
                return;
            }

            const float sandTop = 1447f;
            var height = Mathf.Max(894f, mCanvasH - sandTop);
            TzxcUi.Center(sand, 540f, sandTop + height * 0.5f, 1722f, height);
        }

        /// <summary>
        /// 按这一关的宽高把纸、像素墙和相框铺进开口。墙不进预制。
        /// </summary>
        private void BuildLevel()
        {
            var top = mRoot.Find("Top");
            var innerX = mFrameX + HoleSpriteX / FrameSpriteW * mFrameW;
            var innerY = mFrameY + HoleSpriteY / FrameSpriteH * mFrameH;
            var innerW = HoleSpriteW / FrameSpriteW * mFrameW;
            var innerH = HoleSpriteH / FrameSpriteH * mFrameH;

            mCell = Mathf.Min(innerW / mLevel.Width, innerH / mLevel.Height);
            mWallW = mCell * mLevel.Width;
            mWallH = mCell * mLevel.Height;
            mWallX = innerX + (innerW - mWallW) * 0.5f;
            mWallY = innerY;

            var paper = TzxcUi.Image("Paper", top, "land", Color.white);
            paper.type = Image.Type.Sliced;
            TzxcUi.TopLeft(paper.rectTransform, innerX, innerY, innerW, innerH);

            mWall = new TzxcWallTexture(mLevel, mPalette);
            var raw = new GameObject("Wall", typeof(RectTransform), typeof(RawImage));
            var rawRect = (RectTransform)raw.transform;
            rawRect.SetParent(top, false);
            mWallRaw = raw.GetComponent<RawImage>();
            mWallRaw.texture = mWall.Texture;
            mWallRaw.raycastTarget = false;
            TzxcUi.TopLeft(rawRect, mWallX, mWallY, mWallW, mWallH);

            var wallIndex = mLevel.Number >= 100 ? (mLevel.Number - 100) % 6 : mLevel.Number % 6;
            var frame = TzxcUi.Image("Frame", top, "wall_" + wallIndex.ToString("00"), Color.white);
            TzxcUi.TopLeft(frame.rectTransform, mFrameX, mFrameY, mFrameW, mFrameH);
            frame.raycastTarget = false;

            paper.rectTransform.SetAsFirstSibling();
            rawRect.SetSiblingIndex(1);
            frame.rectTransform.SetSiblingIndex(2);
        }

        /// <summary>
        /// 搭 9 个车位底。点击在 BindChrome 里再接。
        /// </summary>
        private void BuildSlots(Transform parent)
        {
            for (var i = 0; i < TzxcGame.SlotCount; i++)
            {
                var back = TzxcUi.Image("Slot" + i, parent, "land", new Color(1f, 0.95f, 0.86f));
                back.raycastTarget = true;
                TzxcUi.Center(back.rectTransform, SlotX[i], i < 5 ? 1370f : 1240f, 138f, 118f);
                var button = back.gameObject.AddComponent<Button>();
                button.targetGraphic = back;
                button.transition = Selectable.Transition.None;
            }
        }

        /// <summary>
        /// 锁着的车位变灰并显示剩余加槽数。
        /// </summary>
        private void RefreshSlots()
        {
            for (var i = 0; i < TzxcGame.SlotCount; i++)
            {
                var unlocked = mGame.Unlocked[i];
                mSlotBacks[i].color = unlocked
                    ? new Color(1f, 0.95f, 0.86f)
                    : new Color(0.72f, 0.66f, 0.6f, 0.95f);

                if (mSlotLocks[i] == null)
                {
                    var lockRoot = TzxcUi.Rect("Lock" + i, mRoot.Find("Top"));
                    TzxcUi.Center(lockRoot, SlotX[i], mSlotY[i], 138f, 118f);
                    var icon = TzxcUi.Image("Icon", lockRoot, "icon_unlock", Color.white);
                    TzxcUi.Center(icon.rectTransform, 69f, 59f, 66f, 76f);
                    var count = TzxcUi.OutlinedText("Count", lockRoot, "", 24, new Color(1f, 0.95f, 0.5f));
                    TzxcUi.Center(count.rectTransform, 126f, 20f, 44f, 34f);
                    mSlotLocks[i] = lockRoot.gameObject;
                    mSlotLockCounts[i] = count;
                }

                mSlotLocks[i].SetActive(!unlocked);
                if (!unlocked && mSlotLockCounts[i] != null)
                {
                    mSlotLockCounts[i].text = TzxcPlayerData.AddSlots.ToString();
                }
            }
        }

        /// <summary>
        /// 点锁着的车位，花一个加槽道具打开它。已经开着的不响应。
        /// </summary>
        private void OnSlotClicked(int slot)
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (mGame.Unlocked[slot])
            {
                return;
            }

            if (TzxcPlayerData.AddSlots <= 0)
            {
                mEntry.Toast("没有加槽道具了");
                return;
            }

            if (!mGame.UnlockSlot(slot))
            {
                mEntry.Toast("这个车位已经开了");
                return;
            }

            TzxcPlayerData.TrySpendAddSlot();
            TzxcAudio.PlayItem();
            RefreshSlots();
            CheckCapacityWarning();
            UpdateHud();
            mEntry.Toast("解锁一个车位");
        }

        /// <summary>
        /// 同一联动组的罐子之间画线。用过的线留下，多出来的关掉。
        /// </summary>
        private void RefreshLinks()
        {
            if (mLinkRoot == null || mGame == null)
            {
                return;
            }

            for (var n = 0; n < mLinkGroupIds.Count; n++)
            {
                mLinkBuckets[mLinkGroupIds[n]].Clear();
            }

            mLinkGroupIds.Clear();
            mLinkUsed = 0;
            for (var i = 0; i < mBoxViewList.Count; i++)
            {
                var view = mBoxViewList[i];
                if (view.Box == null || view.Box.LinkGroup == 0 ||
                    view.Released || view.Root == null)
                {
                    continue;
                }

                var group = view.Box.LinkGroup;
                var bucket = mLinkBuckets[group];
                if (bucket == null)
                {
                    bucket = new List<TzxcBoxView>(2);
                    mLinkBuckets[group] = bucket;
                }

                if (bucket.Count == 0)
                {
                    mLinkGroupIds.Add(group);
                }

                bucket.Add(view);
            }

            // 联动就是联动：同一个 LinkGroup 的盆之间一直有线，方便一眼看到伙伴。
            // 能不能放仍然看队列位置，以及同一排有没有两个空车位。
            for (var g = 0; g < mLinkGroupIds.Count; g++)
            {
                var list = mLinkBuckets[mLinkGroupIds[g]];
                for (var i = 0; i + 1 < list.Count; i++)
                {
                    DrawLink(list[i].Center, list[i + 1].Center);
                }
            }

            for (var i = mLinkUsed; i < mLinkLines.Count; i++)
            {
                mLinkLines[i].gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 在两点之间拉一条线。y 向下为正，旋转时要把 y 反过来。
        /// </summary>
        private void DrawLink(Vector2 from, Vector2 to)
        {
            var line = RentLinkLine();
            var delta = to - from;
            var length = Mathf.Max(1f, delta.magnitude);
            var rect = line.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2((from.x + to.x) * 0.5f, -(from.y + to.y) * 0.5f);
            rect.sizeDelta = new Vector2(length, 6f);
            // Center 的 y 向下为正，UI 旋转的 y 向上为正。斜线若直接用 delta.y，会翻到另一条对角。
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-delta.y, delta.x) * Mathf.Rad2Deg);
            line.color = new Color(1f, 0.96f, 0.78f, 0.92f);
            line.gameObject.SetActive(true);
            line.transform.SetAsLastSibling();
        }

        /// <summary>
        /// 取一条闲置的联动线，不够再新建。
        /// </summary>
        private Image RentLinkLine()
        {
            if (mLinkUsed < mLinkLines.Count)
            {
                return mLinkLines[mLinkUsed++];
            }

            var image = TzxcUi.Image("LinkLine", mLinkRoot, "dot", Color.white);
            image.raycastTarget = false;
            mLinkLines.Add(image);
            mLinkUsed++;
            return image;
        }

        /// <summary>
        /// 这一关的每只盒子都建一个视图，位置等布局再摆。
        /// </summary>
        private void BuildQueue()
        {
            foreach (var box in mGame.AllBoxes)
            {
                var view = CreateBoxView(box);
                mBoxViews[box] = view;
                mBoxViewList.Add(view);
            }
        }

        /// <summary>
        /// 搭一只罐子：影子、罐身、数字、问号和联动标记。
        /// </summary>
        private TzxcBoxView CreateBoxView(TzxcBox box)
        {
            var root = TzxcUi.Rect("Box" + box.Id, mBoxRoot);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = new Vector2(148f, 118f);

            var shadow = TzxcUi.Image("Shadow", root, "dot", new Color(0.1f, 0.06f, 0.04f, 0.18f));
            TzxcUi.Center(shadow.rectTransform, 74f, 104f, 118f, 34f);

            var can = TzxcUi.Image("Can", root, "can", Color.white);
            can.raycastTarget = true;
            TzxcUi.Center(can.rectTransform, 74f, 59f, 148f, 118f);

            var rim = TzxcUi.Image("Rim", root, "can_rim", Color.white);
            rim.raycastTarget = false;
            TzxcUi.Center(rim.rectTransform, 74f, 59f, 148f, 118f);

            var cap = TzxcUi.OutlinedText("Cap", root, "0", 38, Color.white);
            TzxcUi.Center(cap.rectTransform, 74f, 86f, 104f, 46f);

            var mark = TzxcUi.OutlinedText("Mark", root, "?", 54, Color.white);
            TzxcUi.Center(mark.rectTransform, 74f, 86f, 100f, 80f);

            var link = TzxcUi.Text("Link", root, "∞", 30, new Color(1f, 1f, 1f, 0.9f));
            TzxcUi.Center(link.rectTransform, 122f, 18f, 40f, 40f);

            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = can;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => OnBoxClicked(box));

            var view = new TzxcBoxView
            {
                Box = box,
                Root = root,
                Can = can,
                Capacity = cap,
                Mark = mark,
                Link = link
            };
            view.Refresh(mPalette);
            return view;
        }

        /// <summary>
        /// 搭底栏一颗道具。数量文字留给开局再填。
        /// </summary>
        private static void MakeBooster(Transform parent, int index, float x, float y, string icon, string label)
        {
            var holder = TzxcUi.Rect("Booster" + index, parent);
            TzxcUi.Center(holder, x, y, 186f, 185f);
            var badge = TzxcUi.Image("Badge", holder, icon, Color.white);
            badge.raycastTarget = true;
            TzxcUi.Center(badge.rectTransform, 93f, 92.5f, 186f, 185f);

            var button = holder.gameObject.AddComponent<Button>();
            button.targetGraphic = badge;
            button.transition = Selectable.Transition.None;

            var labelText = TzxcUi.OutlinedText("Label", holder, label, 26, Color.white);
            TzxcUi.TopLeft(labelText.rectTransform, 33f, 101f, 120f, 61f);

            var countBg = TzxcUi.Image("CountBg", holder, "button_add2", Color.white);
            TzxcUi.TopLeft(countBg.rectTransform, 132f, 132f, 84f, 81f);
            var count = TzxcUi.OutlinedText("Count", countBg.transform, "", 30, Color.white);
            TzxcUi.Center(count.rectTransform, 42f, 40f, 80f, 60f);
        }

        /// <summary>
        /// 开关无人机。打开时关掉吸尘器，并让队列露出前两行。
        /// </summary>
        private void ToggleDrone()
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (TzxcPlayerData.Drones <= 0)
            {
                mEntry.Toast("没有无人机了");
                return;
            }

            mVacuumMode = false;
            mDroneMode = !mDroneMode;
            mEntry.Toast(mDroneMode ? "无人机：点队列里前两行的盒子" : "取消无人机");
            RefreshQueueLayout();
        }

        /// <summary>
        /// 蚂蚁和出兵在 1 倍和 2 倍之间切换。不消耗道具。
        /// </summary>
        private void ToggleSpeed()
        {
            mSpeed = mSpeed == 1 ? 2 : 1;
            UpdateHud();
        }

        /// <summary>
        /// 洗队列里的普通罐子，洗完刷新每只罐子的颜色和数字。
        /// </summary>
        private void UseShuffle()
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (TzxcPlayerData.Shuffles <= 0)
            {
                mEntry.Toast("没有洗牌道具了");
                return;
            }

            if (!mGame.Shuffle(new System.Random()))
            {
                mEntry.Toast("没有可以洗的盒子");
                return;
            }

            TzxcPlayerData.TrySpendShuffle();
            TzxcAudio.PlayItem();
            foreach (var view in mBoxViewList)
            {
                view.Refresh(mPalette);
            }

            UpdateHud();
            mEntry.Toast("洗牌完成");
        }

        /// <summary>
        /// 开关吸尘器。打开时关掉无人机，下一次点罐子才真正吸。
        /// </summary>
        private void ToggleVacuum()
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (TzxcPlayerData.Vacuums <= 0)
            {
                mEntry.Toast("没有吸尘器了");
                return;
            }

            mDroneMode = false;
            mVacuumMode = !mVacuumMode;
            mEntry.Toast(mVacuumMode ? "吸尘器：点一个盒子，清掉这个颜色" : "取消吸尘器");
            RefreshQueueLayout();
        }

        /// <summary>
        /// 点队列里的罐子。吸尘器、无人机优先；普通点击只放队首，联动要两个空位。
        /// </summary>
        private void OnBoxClicked(TzxcBox box)
        {
            if (mFinished || mPaused || box == null || box.Released)
            {
                return;
            }

            if (mVacuumMode)
            {
                UseVacuum(box.Color);
                return;
            }

            if (mDroneMode)
            {
                UseDrone(box);
                return;
            }

            if (box.LinkGroup != 0)
            {
                var partner = mGame.FindLinkedPartner(box);
                if (partner == null)
                {
                    TzxcAudio.PlayTapFail();
                    mEntry.Toast("联动盒子还在等同组伙伴到队首");
                    return;
                }

                if (partner.Row > 1)
                {
                    TzxcAudio.PlayTapFail();
                    mEntry.Toast("联动伙伴还在队列下面");
                    return;
                }
            }

            var placements = mGame.PlaceBox(box);
            if (placements == null)
            {
                TzxcAudio.PlayTapFail();
                mEntry.Toast(box.Row != 0
                    ? "只能点每列最前面的盒子"
                    : box.LinkGroup != 0
                        ? "联动盒子需要两个空车位"
                        : "没有空车位");
                return;
            }

            TzxcAudio.PlayTap();

            foreach (var placement in placements)
            {
                if (mBoxViews.TryGetValue(placement.Box, out var view))
                {
                    view.Target = SlotPoint(placement.Slot);
                }
            }

            if (placements.Count > 1)
            {
                TzxcAudio.PlayLinkedRemove();
            }

            mStuckTimer = 0f;
            CheckCapacityWarning();
            RefreshQueueLayout();
        }

        /// <summary>
        /// 无人机把前两行的普通罐子直接放到空车位。联动罐子不能拿。
        /// </summary>
        private void UseDrone(TzxcBox box)
        {
            if (box.Row > 1)
            {
                mEntry.Toast("无人机只能拿前两行");
                return;
            }

            if (box.LinkGroup != 0)
            {
                mEntry.Toast("联动盒子不能用无人机");
                return;
            }

            var placements = mGame.PlaceBoxDirect(box);
            if (placements == null)
            {
                mEntry.Toast("没有空车位");
                return;
            }

            mDroneMode = false;
            TzxcPlayerData.TrySpendDrone();
            TzxcAudio.PlayItem();
            foreach (var placement in placements)
            {
                if (mBoxViews.TryGetValue(placement.Box, out var view))
                {
                    view.Target = SlotPoint(placement.Slot);
                }
            }

            RefreshQueueLayout();
            CheckCapacityWarning();
            UpdateHud();
        }

        /// <summary>
        /// 清掉这个颜色的像素和罐子，墙的上传留到这一帧结束。
        /// </summary>
        private void UseVacuum(byte color)
        {
            var removed = new List<TzxcGridPoint>();
            var count = mGame.VacuumColor(color, removed);
            TzxcPlayerData.TrySpendVacuum();
            TzxcAudio.PlayVacuum();
            TzxcAudio.PlayVacuumRunning();
            if (removed.Count > 0)
            {
                TzxcAudio.PlayVacuumPixel();
            }

            mVacuumMode = false;
            mDroneMode = false;

            foreach (var point in removed)
            {
                mWall.Clear(point.X, point.Y);
            }

            mWallDirty = true;
            for (var i = mBoxViewList.Count - 1; i >= 0; i--)
            {
                var view = mBoxViewList[i];
                if (view.Box.Released)
                {
                    RemoveBoxView(view);
                }
            }

            RefreshQueueLayout();
            RefreshSlots();
            CheckCapacityWarning();
            UpdateHud();
            mEntry.Toast("吸尘器清掉 " + count + " 格");
        }

        /// <summary>
        /// 运行中 Destroy，编辑器里立刻拆。
        /// </summary>
        private static void Kill(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(go);
            }
            else
            {
                DestroyImmediate(go);
            }
        }

        /// <summary>编辑器预览复活弹窗。</summary>
        public void DebugShowRevive()
        {
            ShowRevive();
        }

        /// <summary>编辑器预览胜利结算。</summary>
        public void DebugShowWin()
        {
            ShowResult(true, 50);
        }

        /// <summary>编辑器预览失败结算。</summary>
        public void DebugShowLose()
        {
            ShowResult(false, 0);
        }

        /// <summary>编辑器预览暂停。</summary>
        public void DebugShowPause()
        {
            ShowSettings();
        }

        /// <summary>
        /// 暂停、结束或还没开局就不推时间。单帧最多按 0.05 秒算，避免卡顿一次走太远。
        /// </summary>
        private void Update()
        {
            if (mPaused || mFinished || mGame == null)
            {
                return;
            }

            Tick(Mathf.Min(Time.deltaTime, 0.05f));
        }

        /// <summary>
        /// 编辑器截图用：不开 Play 也能把时间往前推。
        /// </summary>
        public void DebugAdvance(float seconds)
        {
            var dt = 1f / 30f;
            var count = Mathf.CeilToInt(seconds / dt);
            for (var i = 0; i < count; i++)
            {
                if (mPaused || mFinished)
                {
                    break;
                }

                Tick(dt);
            }
        }

        /// <summary>
        /// 编辑器截图用：先随便放几只盒子到车位，再往前推几秒。
        /// </summary>
        public void DebugAutoPlay(float seconds)
        {
            for (var n = 0; n < TzxcGame.SlotCount; n++)
            {
                if (mGame.FirstFreeSlot() < 0)
                {
                    break;
                }

                TzxcBox pick = null;
                for (var c = 0; c < mGame.Queue.Length; c++)
                {
                    var box = mGame.Front(c);
                    if (box != null)
                    {
                        pick = box;
                        break;
                    }
                }

                if (pick == null)
                {
                    break;
                }

                var placements = mGame.PlaceBox(pick);
                if (placements == null)
                {
                    break;
                }

                foreach (var placement in placements)
                {
                    if (mBoxViews.TryGetValue(placement.Box, out var view))
                    {
                        view.Target = SlotPoint(placement.Slot);
                    }
                }
            }

            RefreshQueueLayout();
            UpdateHud();
            DebugAdvance(seconds);
        }

        /// <summary>
        /// 一帧：罐子归位、联动线、出蚂蚁、蚂蚁和闪光，脏了的墙只上传一次。
        /// </summary>
        private void Tick(float dt)
        {
            for (var i = mBoxViewList.Count - 1; i >= 0; i--)
            {
                var boxView = mBoxViewList[i];
                boxView.UpdateLerp(dt);
                if (boxView.Released && boxView.ReleaseTimer >= 0.3f)
                {
                    mBoxViewList.RemoveAt(i);
                    if (boxView.Root != null)
                    {
                        Kill(boxView.Root.gameObject);
                    }
                }
            }

            RefreshLinks();

            mSpawnTimer += dt * mSpeed;
            var guard = 0;
            while (mSpawnTimer >= SpawnInterval && guard++ < 8)
            {
                mSpawnTimer -= SpawnInterval;
                SpawnTick();
            }

            UpdateAnts(dt);
            UpdateFx(dt);

            if (mWallDirty)
            {
                mWall.Apply();
                mWallDirty = false;
            }

            mCheckTimer += dt;
            if (mCheckTimer >= 0.4f)
            {
                mCheckTimer = 0f;
                CheckState(0.4f);
            }
        }

        /// <summary>
        /// 每个车位上的罐子找一个目标并派出蚂蚁。目标格先预定，派出失败再还回去。
        /// </summary>
        private void SpawnTick()
        {
            for (var slot = 0; slot < TzxcGame.SlotCount; slot++)
            {
                var box = mGame.Slots[slot];
                if (box == null || box.Released || box.Capacity <= 0)
                {
                    continue;
                }

                if (!mGame.FindTarget(box, mReserved, out var target))
                {
                    continue;
                }

                var key = target.Cell.Y * mGame.Width + target.Cell.X;
                mReserved.Add(key);
                var color = box.Color;
                mGame.Consume(box);
                if (mBoxViews.TryGetValue(box, out var landView))
                {
                    landView.Refresh(mPalette);
                }

                if (!SpawnAnt(box, target, color))
                {
                    mReserved.Remove(key);
                }

                if (box.Released)
                {
                    ReleaseView(box);
                }
            }
        }

        /// <summary>
        /// 蚂蚁出现在自己所在槽位的上沿，经墙底入口走到目标。回程沿原路回到中间圆洞。
        /// </summary>
        private bool SpawnAnt(TzxcBox box, TzxcTarget target, byte color)
        {
            if (!mBoxViews.TryGetValue(box, out var view) || target == null || target.Path == null)
            {
                return false;
            }

            var ant = RentAnt();
            ant.CellX = target.Cell.X;
            ant.CellY = target.Cell.Y;
            ant.Color = color;
            ant.Carry.color = TzxcUi.PaletteColor(mPalette, color);
            ant.Back.color = TzxcUi.PaletteColor(mPalette, color);
            ant.Phase = Random.value * Mathf.PI * 2f;
            ant.ReservedKey = target.Cell.Y * mGame.Width + target.Cell.X;
            ant.Points.Clear();
            ant.ReturnPoints.Clear();

            // 槽高 118、蚂蚁身体 56。y 向下为正，中心再往上半个槽加半个身体，脚落在槽位上沿。
            var pot = view.Center;
            var above = new Vector2(pot.x, pot.y - 87f);
            AddPoint(ant.Points, above);
            var entry = new Vector2(mWallX + (target.EntryX + 0.5f) * mCell, mWallY + mWallH);
            AddPoint(ant.Points, entry);
            for (var i = 0; i < target.Path.Count; i++)
            {
                var cell = target.Path[i];
                AddPoint(ant.Points, new Vector2(mWallX + (cell.X + 0.5f) * mCell, mWallY + (cell.Y + 0.5f) * mCell));
            }

            // 回程：沿原路回到墙底入口，再回到中间圆洞消失，不再回盆位
            for (var i = target.Path.Count - 1; i >= 0; i--)
            {
                var cell = target.Path[i];
                AddPoint(ant.ReturnPoints, new Vector2(mWallX + (cell.X + 0.5f) * mCell, mWallY + (cell.Y + 0.5f) * mCell));
            }

            AddPoint(ant.ReturnPoints, entry);
            AddPoint(ant.ReturnPoints, new Vector2(HoleX, mHoleY));

            ant.Index = 0;
            ant.Position = ant.Points.Count > 0 ? ant.Points[0] : above;
            ant.Speed = 980f;
            ant.Root.anchoredPosition = new Vector2(ant.Position.x, -ant.Position.y);
            ant.Root.SetAsLastSibling();
            mAnts.Add(ant);
            return true;
        }

        /// <summary>
        /// 从池里取一只蚂蚁。没有就现做身体和脸，腿数组留空。
        /// </summary>
        private TzxcAnt RentAnt()
        {
            if (mAntPool.Count > 0)
            {
                var pooled = mAntPool.Pop();
                pooled.Root.gameObject.SetActive(true);
                pooled.Returning = false;
                pooled.Fade = 0f;
                pooled.Phase = 0f;
                pooled.Facing = 0f;
                pooled.Carry.gameObject.SetActive(false);
                pooled.Back.color = Color.white;
                if (pooled.Face != null)
                {
                    pooled.Face.color = Color.white;
                }

                pooled.Index = 0;
                pooled.ReturnPoints.Clear();
                if (pooled.Group != null)
                {
                    pooled.Group.alpha = 1f;
                }

                if (pooled.Body != null)
                {
                    pooled.Body.localScale = Vector3.one;
                    pooled.Body.localRotation = Quaternion.identity;
                }

                return pooled;
            }

            var antRoot = TzxcUi.Rect("Ant", mAntRoot);
            antRoot.anchorMin = new Vector2(0f, 1f);
            antRoot.anchorMax = new Vector2(0f, 1f);
            antRoot.pivot = new Vector2(0.5f, 0.5f);
            antRoot.sizeDelta = new Vector2(72f, 72f);
            var group = antRoot.gameObject.AddComponent<CanvasGroup>();

            var pivot = TzxcUi.Rect("Pivot", antRoot);
            pivot.anchorMin = new Vector2(0.5f, 0.5f);
            pivot.anchorMax = new Vector2(0.5f, 0.5f);
            pivot.pivot = new Vector2(0.5f, 0.5f);
            pivot.sizeDelta = new Vector2(72f, 72f);

            // 身体/表情用两张图：身体染成罐子颜色，脸部保留白眼睛和笑嘴
            var body = TzxcUi.Image("Body", pivot, "ant_body", Color.white);
            var bodyRect = body.rectTransform;
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.pivot = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(56f, 56f);
            bodyRect.anchoredPosition = Vector2.zero;

            var face = TzxcUi.Image("Face", pivot, "ant_face", Color.white);
            var faceRect = face.rectTransform;
            faceRect.anchorMin = new Vector2(0.5f, 0.5f);
            faceRect.anchorMax = new Vector2(0.5f, 0.5f);
            faceRect.pivot = new Vector2(0.5f, 0.5f);
            faceRect.sizeDelta = new Vector2(56f, 56f);
            faceRect.anchoredPosition = Vector2.zero;

            var carry = TzxcUi.Image("Carry", pivot, "dot", Color.white);
            var carryRect = carry.rectTransform;
            carryRect.anchorMin = new Vector2(0.5f, 0.5f);
            carryRect.anchorMax = new Vector2(0.5f, 0.5f);
            carryRect.pivot = new Vector2(0.5f, 0.5f);
            carryRect.sizeDelta = new Vector2(18f, 18f);
            carryRect.anchoredPosition = new Vector2(0f, 24f);
            carry.gameObject.SetActive(false);
            return new TzxcAnt
            {
                Root = antRoot,
                Body = pivot,
                Back = body,
                Carry = carry,
                Legs = new RectTransform[0],
                Face = face,
                Group = group,
                Points = new List<Vector2>(64),
                ReturnPoints = new List<Vector2>(64)
            };
        }

        /// <summary>
        /// 蚂蚁淡出后关节点并放回池，路径清空。
        /// </summary>
        private void RecycleAnt(TzxcAnt ant)
        {
            if (ant.Root != null)
            {
                ant.Root.gameObject.SetActive(false);
            }

            ant.Points.Clear();
            ant.ReturnPoints.Clear();
            mAntPool.Push(ant);
        }

        /// <summary>
        /// 沿路径走。走到终点开始回程，回到洞口后淡出并回收。
        /// </summary>
        private void UpdateAnts(float dt)
        {
            for (var i = mAnts.Count - 1; i >= 0; i--)
            {
                var ant = mAnts[i];
                if (ant.Root == null)
                {
                    if (!ant.Returning)
                    {
                        mReserved.Remove(ant.ReservedKey);
                    }

                    mAnts.RemoveAt(i);
                    continue;
                }

                if (ant.Returning && ant.Index >= ant.Points.Count)
                {
                    ant.Fade += dt * 2f;
                    if (ant.Fade >= 1f)
                    {
                        mAnts.RemoveAt(i);
                        RecycleAnt(ant);
                        continue;
                    }

                    if (ant.Group != null)
                    {
                        ant.Group.alpha = 1f - ant.Fade;
                    }

                    continue;
                }

                if (ant.Index >= ant.Points.Count)
                {
                    if (!ant.Returning)
                    {
                        BeginReturn(ant);
                    }

                    continue;
                }

                var target = ant.Points[ant.Index];
                var delta = target - ant.Position;
                var distance = delta.magnitude;
                // 回洞靠近洞口才放慢。出场若也算，下排正中的蚂蚁会在槽位上沿被当成过洞。
                var nearHole = ant.Returning && Vector2.Distance(ant.Position, new Vector2(HoleX, mHoleY)) < 120f;
                var speed = nearHole ? ant.Speed * 0.55f : ant.Speed;
                var step = speed * mSpeed * dt;
                if (distance <= step || distance <= 0.01f)
                {
                    ant.Position = target;
                    ant.Index++;
                }
                else
                {
                    ant.Position += delta / distance * step;
                }

                PoseAnt(ant, dt, delta, distance <= step ? distance : step);

                if (ant.Index >= ant.Points.Count && !ant.Returning)
                {
                    BeginReturn(ant);
                }
            }
        }

        /// <summary>
        /// 原版蚂蚁是 Walk / WalkHold：身体朝路转，六条腿交替迈，过洞时跳一下。
        /// </summary>
        private void PoseAnt(TzxcAnt ant, float dt, Vector2 delta, float moved)
        {
            if (ant.Body == null)
            {
                ant.Root.anchoredPosition = new Vector2(ant.Position.x, -ant.Position.y);
                return;
            }

            if (moved > 0.01f)
            {
                var angle = Mathf.Atan2(-delta.y, delta.x) * Mathf.Rad2Deg - 90f;
                ant.Facing = Mathf.LerpAngle(ant.Facing, angle, 1f - Mathf.Exp(-14f * dt));
                ant.Phase += dt * Mathf.PI * 2f / (ant.Returning ? 0.52f : 0.46f);
            }

            var hop = 0f;
            if (ant.Returning)
            {
                var holeDistance = Vector2.Distance(ant.Position, new Vector2(HoleX, mHoleY));
                if (holeDistance < 90f)
                {
                    hop = Mathf.Sin((1f - holeDistance / 90f) * Mathf.PI) * 42f;
                }
            }

            // 欢快的小碎跳：每只蚂蚁相位错开，走路时一直弹
            var bounce = Mathf.Abs(Mathf.Sin(ant.Phase)) * 18f;
            var lift = Mathf.Max(hop, bounce);
            var step = Mathf.Sin(ant.Phase * 2f);
            ant.Root.anchoredPosition = new Vector2(ant.Position.x, -(ant.Position.y - lift));
            ant.Body.localRotation = Quaternion.Euler(0f, 0f, ant.Facing + step * 9f);
            var stretch = 1f + lift / 240f;
            ant.Body.localScale = new Vector3((1f - step * 0.07f) / stretch, (1f + step * 0.07f) * stretch, 1f);
            ant.Body.anchoredPosition = new Vector2(step * 1.5f, Mathf.Abs(step) * 3f);
            var legRects = ant.Legs;
            if (legRects == null)
            {
                return;
            }

            for (var i = 0; i < legRects.Length; i++)
            {
                var side = i < 3 ? 1f : -1f;
                var swing = Mathf.Sin(ant.Phase + i * 2.094f) * 36f * side;
                legRects[i].localRotation = Quaternion.Euler(0f, 0f, swing);
            }
        }

        /// <summary>
        /// 吃掉目标格、闪一下，然后改走回程。预定的格子在这里还掉。
        /// </summary>
        private void BeginReturn(TzxcAnt ant)
        {
            if (ant.Returning)
            {
                return;
            }

            var x = ant.CellX;
            var y = ant.CellY;
            if (mGame.Board.RemoveAt(new TzxcGridPoint(x, y)))
            {
                mWall.Clear(x, y);
                mWallDirty = true;
                AddFlash(x, y, TzxcUi.PaletteColor(mPalette, ant.Color));
                TzxcAudio.PlayPop();
            }

            mReserved.Remove(ant.ReservedKey);

            ant.Returning = true;
            ant.Carry.gameObject.SetActive(true);
            ant.Carry.color = TzxcUi.PaletteColor(mPalette, ant.Color);
            ant.Points.Clear();
            ant.Points.AddRange(ant.ReturnPoints);
            ant.Index = ant.Points.Count > 1 ? 1 : 0;
            if (ant.Points.Count > 0)
            {
                ant.Position = ant.Points[0];
            }
        }

        /// <summary>
        /// 罐子容量用完。视图先缩小再拆，不立刻从列表里拿掉。
        /// </summary>
        private void ReleaseView(TzxcBox box)
        {
            TzxcAudio.PlayHole();
            if (!mBoxViews.TryGetValue(box, out var view))
            {
                return;
            }

            mBoxViews.Remove(box);
            mBoxViewList.Remove(view);
            view.Box = box;
            view.Released = true;
            view.ReleaseTimer = 0f;
            mBoxViewList.Add(view);
            RefreshSlotOverlay();
            CheckCapacityWarning();
        }

        /// <summary>
        /// 立刻拆掉一只罐子视图。吸尘器清颜色时用。
        /// </summary>
        private void RemoveBoxView(TzxcBoxView view)
        {
            mBoxViewList.Remove(view);
            if (view.Box != null)
            {
                mBoxViews.Remove(view.Box);
            }
            if (view.Root != null)
            {
                Kill(view.Root.gameObject);
            }
        }

        /// <summary>
        /// 队列按列居中往下排。普通模式只显示可见行，无人机模式显示前两行。队首问号在这里揭开。
        /// </summary>
        private void RefreshQueueLayout()
        {
            var columnCount = mGame.Queue.Length;
            var left = 540f - (columnCount - 1) * QueueColumnStep * 0.5f;
            for (var c = 0; c < columnCount; c++)
            {
                var column = mGame.Queue[c];
                for (var r = 0; r < column.Count; r++)
                {
                    var box = column[r];
                    if (box.Row == 0 && box.Hidden)
                    {
                        TzxcAudio.PlayHiddenRemove();
                        box.Hidden = false;
                    }

                    if (!mBoxViews.TryGetValue(box, out var view))
                    {
                        continue;
                    }

                    view.Target = new Vector2(left + c * QueueColumnStep, mQueueTop + r * QueueRowStep);
                    if (!view.Positioned)
                    {
                        view.Positioned = true;
                        view.Center = view.Target;
                        view.Root.anchoredPosition = new Vector2(view.Target.x, -view.Target.y);
                    }

                    view.Root.gameObject.SetActive(r < (mDroneMode ? 2 : mVisibleRows));
                    view.Refresh(mPalette);
                }
            }

            for (var slot = 0; slot < TzxcGame.SlotCount; slot++)
            {
                var box = mGame.Slots[slot];
                if (box != null && mBoxViews.TryGetValue(box, out var view))
                {
                    view.Target = SlotPoint(slot);
                    view.Root.gameObject.SetActive(true);
                }
            }

            RefreshSlotOverlay();
        }

        /// <summary>
        /// 车位底色：锁着发灰，占着偏暖，空着是米色。
        /// </summary>
        private void RefreshSlotOverlay()
        {
            for (var i = 0; i < TzxcGame.SlotCount; i++)
            {
                var occupied = mGame.Slots[i] != null;
                mSlotBacks[i].color = !mGame.Unlocked[i]
                    ? new Color(0.72f, 0.66f, 0.6f, 0.95f)
                    : occupied
                        ? new Color(1f, 0.9f, 0.78f)
                        : new Color(1f, 0.95f, 0.86f);
            }
        }

        /// <summary>车位中心，y 向下为正。</summary>
        private Vector2 SlotPoint(int slot)
        {
            return new Vector2(SlotX[slot], mSlotY[slot]);
        }

        /// <summary>
        /// 刷新关号和四颗道具上的数字。加速显示的是倍数。
        /// </summary>
        private void UpdateHud()
        {
            if (mLevelText != null)
            {
                mLevelText.text = "关卡" + mLevel.Number;
            }

            if (mBoosterCounts[0] != null)
            {
                mBoosterCounts[0].text = TzxcPlayerData.Drones.ToString();
            }

            if (mBoosterCounts[1] != null)
            {
                mBoosterCounts[1].text = "x" + mSpeed;
            }

            if (mBoosterCounts[2] != null)
            {
                mBoosterCounts[2].text = TzxcPlayerData.Shuffles.ToString();
            }

            if (mBoosterCounts[3] != null)
            {
                mBoosterCounts[3].text = TzxcPlayerData.Vacuums.ToString();
            }
        }

        /// <summary>
        /// 蚂蚁还在飞时不判负。走不动超过 2.5 秒，能复活就弹窗，否则失败。
        /// </summary>
        private void CheckState(float step)
        {
            if (mFinished)
            {
                return;
            }

            if (mGame.IsWon)
            {
                Finish(true);
                return;
            }

            // 容量在蚂蚁出发时就扣掉。最后几只还在飞时盒子数已经是 0，不能这时判负。
            if (mAnts.Count > 0)
            {
                mStuckTimer = 0f;
                return;
            }

            if (mGame.BoxesRemaining() == 0 && mGame.Remaining > 0)
            {
                Finish(false);
                return;
            }

            if (mGame.HasAnyMove(mReserved))
            {
                mStuckTimer = 0f;
                return;
            }

            mStuckTimer += step;
            if (mStuckTimer < 2.5f)
            {
                return;
            }

            mStuckTimer = 0f;
            if (mGame.CanRevive())
            {
                ShowRevive();
                return;
            }

            Finish(false);
        }

        /// <summary>
        /// 结算一次。首通 50 金，重复通关 10 金，失败扣一点体力。
        /// </summary>
        private void Finish(bool won)
        {
            if (mFinished)
            {
                return;
            }

            mFinished = true;
            mPaused = true;
            CloseOverlay();

            var levelIndex = mEntry.LevelIndex(mLevel.Number);
            var coins = 0;
            if (won)
            {
                var first = !TzxcPlayerData.Cleared.Contains(mLevel.Number);
                coins = first ? 50 : 10;
                TzxcPlayerData.MarkCleared(mLevel.Number, levelIndex);
                TzxcPlayerData.AddCoins(coins);
                TzxcAudio.PlayCoin();
                TzxcAudio.PlayWin();
            }
            else
            {
                TzxcPlayerData.LoseHeart();
                TzxcAudio.PlayLose();
            }

            ShowResult(won, coins);
        }

        /// <summary>
        /// 卡住时的复活窗。关掉或回主页都按失败结算。
        /// </summary>
        private void ShowRevive()
        {
            if (mFinished || mOverlay != null)
            {
                return;
            }

            mPaused = true;
            TzxcAudio.PlayPopup();
            var overlay = TzxcUi.Image("Revive", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            var panel = TzxcUi.Image("Panel", overlay.transform, "revive_panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, 1006f, 915f, 1267f);

            var title = TzxcUi.OutlinedText("Title", panel.transform, "卡住了", 52, new Color(0.72f, 0.2f, 0.15f));
            TzxcUi.Center(title.rectTransform, 457.5f, 190f, 600f, 80f);
            var line = TzxcUi.Text("Line", panel.transform, "花 " + TzxcPlayerData.ReviveCost + " 金币，清掉卡住的车位", 30,
                new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(line.rectTransform, 457.5f, 300f, 760f, 70f);

            var revive = TzxcUi.Button("CoinRevive", panel.transform, "btn_coin_revive", Color.white, ConfirmRevive);
            TzxcUi.Center(revive.image.rectTransform, 457.5f, 1032.5f, 547f, 186f);
            var cost = TzxcUi.OutlinedText("Cost", revive.transform, TzxcPlayerData.ReviveCost.ToString(), 36, Color.white);
            TzxcUi.Center(cost.rectTransform, 320f, 93f, 260f, 100f);

            var home = TzxcUi.Button("Home", overlay.transform, "btn_home_small", Color.white, () => Finish(false));
            TzxcUi.Center(home.image.rectTransform, 103f, 163f, 111f, 111f);
            var close = TzxcUi.Button("Close", overlay.transform, "icon_close", Color.white, () => Finish(false));
            TzxcUi.Center(close.image.rectTransform, 942f, 500f, 101f, 108f);
        }

        /// <summary>
        /// 花金币清掉卡住的车位。规则拒绝时把金币退回再判负。
        /// </summary>
        private void ConfirmRevive()
        {
            if (mFinished)
            {
                return;
            }

            if (!mGame.CanRevive())
            {
                Finish(false);
                return;
            }

            if (!TzxcPlayerData.SpendCoins(TzxcPlayerData.ReviveCost))
            {
                mEntry.Toast("金币不够");
                return;
            }

            TzxcAudio.PlayRevive();

            var removed = new List<TzxcGridPoint>();
            if (!mGame.ReviveFromStall(removed))
            {
                TzxcPlayerData.AddCoins(TzxcPlayerData.ReviveCost);
                Finish(false);
                return;
            }

            foreach (var point in removed)
            {
                mWall.Clear(point.X, point.Y);
            }

            mWallDirty = true;
            for (var i = mBoxViewList.Count - 1; i >= 0; i--)
            {
                var view = mBoxViewList[i];
                if (view.Box.Released)
                {
                    RemoveBoxView(view);
                }
            }

            mSpeed = 1;
            mStuckTimer = 0f;
            mPaused = false;
            CloseOverlay();
            RefreshQueueLayout();
            RefreshSlots();
            UpdateHud();
        }

        /// <summary>
        /// 关掉当前弹窗。没有弹窗就什么都不做。
        /// </summary>
        private void CloseOverlay()
        {
            if (mOverlay == null)
            {
                return;
            }

            TzxcAudio.PlayPopupClose();
            Kill(mOverlay);
            mOverlay = null;
        }

        /// <summary>
        /// 胜利给出下一关和回主页，失败给出重开和剩余体力。
        /// </summary>
        private void ShowResult(bool won, int coins)
        {
            TzxcAudio.PlayPopup();
            var overlay = TzxcUi.Image("Result", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.45f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            if (won)
            {
                var title = TzxcUi.Image("WinTitle", overlay.transform, "tittle_gxtg", Color.white);
                TzxcUi.Center(title.rectTransform, 540f, 771f, 857f, 388f);

                var rewardBg = TzxcUi.Image("RewardBg", overlay.transform, "land", new Color(0.23f, 0.16f, 0.12f, 0.75f));
                TzxcUi.Center(rewardBg.rectTransform, 540f, 1060f, 420f, 92f);
                var reward = TzxcUi.OutlinedText("Reward", overlay.transform, "+" + coins + " 金币", 42,
                    new Color(1f, 0.86f, 0.3f));
                TzxcUi.Center(reward.rectTransform, 540f, 1060f, 400f, 80f);

                var next = TzxcUi.Button("Next", overlay.transform, "btn_next_original", Color.white,
                    () => mEntry.NextLevel());
                TzxcUi.Center(next.image.rectTransform, 540f, 1580f, 433f, 221f);
                next.gameObject.SetActive(mEntry.HasNextLevel());

                var home = TzxcUi.Button("Home", overlay.transform, "btn_home_original", Color.white,
                    () => mEntry.ShowHome());
                TzxcUi.Center(home.image.rectTransform, 76f, 173f, 101f, 101f);
            }
            else
            {
                var panel = TzxcUi.Image("Panel", overlay.transform, "popup_gameover", Color.white);
                TzxcUi.Center(panel.rectTransform, 540f, 913f, 999f, 912f);

                var level = TzxcUi.OutlinedText("Level", panel.transform, "第 " + mLevel.Number + " 关", 40, Color.white);
                TzxcUi.Center(level.rectTransform, 499.5f, 198f, 360f, 80f);

                var hearts = TzxcPlayerData.Hearts;
                for (var i = 0; i < 5; i++)
                {
                    var heart = TzxcUi.Image("Heart" + i, panel.transform,
                        i < hearts ? "icon_heart_big" : "icon_heart_no", Color.white);
                    TzxcUi.Center(heart.rectTransform, 300f + i * 100f, 330f, 96f, 96f);
                }

                var restart = TzxcUi.Button("Restart", panel.transform, "btn_restart_gameover", Color.white,
                    () => mEntry.RestartLevel());
                TzxcUi.Center(restart.image.rectTransform, 499.5f, 702f, 547f, 186f);

                var close = TzxcUi.Button("Close", panel.transform, "icon_close", Color.white,
                    () => mEntry.ShowHome());
                TzxcUi.Center(close.image.rectTransform, 930f, 99f, 101f, 108f);
            }
        }

        /// <summary>
        /// 暂停。声音、回主页、重开、下一关。关掉只恢复，不结算。
        /// </summary>
        private void ShowSettings()
        {
            if (mFinished || mOverlay != null)
            {
                return;
            }

            mPaused = true;
            TzxcAudio.PlayPopup();
            var overlay = TzxcUi.Image("Pause", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            var panel = TzxcUi.Image("Panel", overlay.transform, "settings_panel_s", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, 766f, 915f, 784f);

            var sound = TzxcUi.Button("Sound", panel.transform,
                TzxcPlayerData.Sound ? "icon_sound" : "icon_sound_off", Color.white, null);
            TzxcUi.Center(sound.image.rectTransform, 457.5f, 428f, 190f, 199f);
            var soundLabel = TzxcUi.OutlinedText("Label", sound.transform, "音效", 30, Color.white);
            TzxcUi.Center(soundLabel.rectTransform, 95f, 220f, 190f, 50f);
            sound.onClick.AddListener(() =>
            {
                TzxcAudio.PlayClick();
                TzxcPlayerData.Sound = !TzxcPlayerData.Sound;
                TzxcPlayerData.Save();
                TzxcAudio.ApplySound();
                sound.image.sprite = TzxcUi.Sprite(TzxcPlayerData.Sound ? "icon_sound" : "icon_sound_off");
            });

            var back = TzxcUi.Button("Back", panel.transform, "btn_back_home", Color.white, () => mEntry.ShowHome());
            TzxcUi.Center(back.image.rectTransform, 167.5f, 748f, 168f, 182f);

            var restart = TzxcUi.Button("Restart", panel.transform, "btn_restart", Color.white, () => mEntry.RestartLevel());
            TzxcUi.Center(restart.image.rectTransform, 457.5f, 748f, 359f, 181f);

            var next = TzxcUi.Button("NextLevel", panel.transform, "btn_next_level", Color.white, () => mEntry.NextLevel());
            TzxcUi.Center(next.image.rectTransform, 757.5f, 734f, 188f, 208f);
            next.gameObject.SetActive(mEntry.HasNextLevel());

            var close = TzxcUi.Button("Close", panel.transform, "icon_close", Color.white, Resume);
            TzxcUi.Center(close.image.rectTransform, 838.5f, 147f, 101f, 108f);
        }

        /// <summary>
        /// 先摘掉 RawImage 上的纹理，再释放墙纹理。只清引用不会还显存。
        /// </summary>
        private void OnDestroy()
        {
            if (mWallRaw != null)
            {
                mWallRaw.texture = null;
                mWallRaw = null;
            }

            if (mWall != null)
            {
                mWall.Release();
                mWall = null;
            }
        }

        /// <summary>
        /// 关掉暂停并继续这一局。
        /// </summary>
        private void Resume()
        {
            CloseOverlay();
            mPaused = false;
        }

        /// <summary>
        /// 只剩一个空车位时响一次。这一局之后不再响。
        /// </summary>
        private void CheckCapacityWarning()
        {
            if (mCapacityWarned || mGame == null)
            {
                return;
            }

            if (mGame.FreeSlotCount() == 1)
            {
                mCapacityWarned = true;
                TzxcAudio.PlayCapacityWarning();
            }
        }

        /// <summary>
        /// 在吃掉的格子上放一团闪光。用过的光晕放回池。
        /// </summary>
        private void AddFlash(int gridX, int gridY, Color color)
        {
            Image glow;
            if (mFxPool.Count > 0)
            {
                glow = mFxPool.Pop();
                glow.gameObject.SetActive(true);
            }
            else
            {
                glow = TzxcUi.Image("Flash", mFxRoot, "glow", Color.white);
            }

            glow.color = new Color(color.r, color.g, color.b, 0.85f);
            glow.rectTransform.localScale = Vector3.one;
            TzxcUi.Center(glow.rectTransform, mWallX + (gridX + 0.5f) * mCell, mWallY + (gridY + 0.5f) * mCell,
                mCell * 2.4f, mCell * 2.4f);
            mFx.Add(new TzxcFx { Image = glow, Time = 0f });
        }

        /// <summary>
        /// 闪光放大并淡出，0.25 秒后回收。
        /// </summary>
        private void UpdateFx(float dt)
        {
            for (var i = mFx.Count - 1; i >= 0; i--)
            {
                var fx = mFx[i];
                fx.Time += dt;
                var t = fx.Time / 0.25f;
                if (t >= 1f)
                {
                    if (fx.Image != null)
                    {
                        fx.Image.gameObject.SetActive(false);
                        mFxPool.Push(fx.Image);
                    }

                    mFx.RemoveAt(i);
                    continue;
                }

                var scale = 0.6f + t * 1.1f;
                fx.Image.rectTransform.localScale = new Vector3(scale, scale, 1f);
                var color = fx.Image.color;
                color.a = (1f - t) * 0.85f;
                fx.Image.color = color;
            }
        }

        /// <summary>
        /// 路径点离上一个不到 1 像素就不加，避免零长度线段。
        /// </summary>
        private static void AddPoint(List<Vector2> points, Vector2 point)
        {
            if (points.Count > 0 && Vector2.Distance(points[points.Count - 1], point) < 1f)
            {
                return;
            }

            points.Add(point);
        }

        /// <summary>
        /// 队列/车位上的盒子视图。
        /// </summary>
        private sealed class TzxcBoxView
        {
            public TzxcBox Box;
            public RectTransform Root;
            public Image Can;
            public TextMeshProUGUI Capacity;
            public TextMeshProUGUI Mark;
            public TextMeshProUGUI Link;
            public Vector2 Target;
            public Vector2 Center;
            public bool Released;
            public bool Positioned;
            public float ReleaseTimer;
            private int mShownCapacity = int.MinValue;
            private bool mShownHidden;
            private bool mShownLinked;

            /// <summary>
            /// 按隐藏、联动和容量刷新罐子。这三项没变就不改文字。
            /// </summary>
            public void Refresh(byte[] palette)
            {
                if (Box == null || Can == null)
                {
                    return;
                }

                var hidden = Box.Hidden && Box.Row != 0;
                var color = hidden ? new Color(0.55f, 0.53f, 0.5f) : TzxcUi.PaletteColor(palette, Box.Color);
                Can.color = color;
                var luminance = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f;
                var darkText = luminance > 0.55f;
                Capacity.color = darkText ? new Color(0.12f, 0.1f, 0.14f) : Color.white;
                TzxcUi.SetOutline(Capacity, darkText ? TzxcUi.OutlinePaper : TzxcUi.OutlineInk);

                var linked = !hidden && Box.LinkGroup != 0;
                if (mShownHidden == hidden && mShownLinked == linked && mShownCapacity == Box.Capacity)
                {
                    return;
                }

                mShownHidden = hidden;
                mShownLinked = linked;
                mShownCapacity = Box.Capacity;
                Mark.color = Color.white;
                Capacity.text = hidden ? string.Empty : Box.Capacity.ToString();
                Mark.gameObject.SetActive(hidden);
                Link.gameObject.SetActive(linked);
            }

            /// <summary>
            /// 飞向目标。离场时改成缩小，不再跟随位置。
            /// </summary>
            public void UpdateLerp(float dt)
            {
                if (Root == null)
                {
                    return;
                }

                if (Released)
                {
                    ReleaseTimer += dt;
                    var scale = Mathf.Max(0f, 1f - ReleaseTimer / 0.28f);
                    Root.localScale = new Vector3(scale, scale, 1f);
                    return;
                }

                var current = Root.anchoredPosition;
                var target = new Vector2(Target.x, -Target.y);
                var next = Vector2.Lerp(current, target, 1f - Mathf.Exp(-16f * dt));
                Root.anchoredPosition = next;
                Center = new Vector2(next.x, -next.y);
            }
        }

        private sealed class TzxcAnt
        {
            public RectTransform Root;
            public RectTransform Body;
            public RectTransform[] Legs;
            public Image Face;
            public CanvasGroup Group;
            public Image Back;
            public Image Carry;
            public float Phase;
            public float Facing;
            public byte Color;
            public int CellX;
            public int CellY;
            public List<Vector2> Points;
            public List<Vector2> ReturnPoints;
            public int Index;
            public Vector2 Position;
            public float Speed;
            public int ReservedKey;
            public bool Returning;
            public float Fade;
        }

        private sealed class TzxcFx
        {
            public Image Image;
            public float Time;
        }
    }
}
