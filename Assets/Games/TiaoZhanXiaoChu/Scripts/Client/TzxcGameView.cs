//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》游戏界面：像素墙、车位、盒子队列、蚂蚁、道具、结算
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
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
        private const float QueueRowStep = 112f;
        private const float QueueColumnStep = 172f;
        private const float SpawnInterval = 0.24f;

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
        private float mHoleY = 1240f;
        private float mQueueTop = 1496f;
        private float mBoosterY = 1804f;
        private float mCanvasH = DesignH;
        private int mVisibleRows = 2;
        private readonly float[] mSlotY = { 1370f, 1370f, 1370f, 1370f, 1370f, 1240f, 1240f, 1240f, 1240f };

        private TzxcGameEntry mEntry;
        private TzxcLevel mLevel;
        private TzxcGame mGame;
        private byte[] mPalette;

        private RectTransform mRoot;
        private RectTransform mBoxRoot;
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

        private Text mLevelText;
        private readonly Text[] mBoosterCounts = new Text[4];

        private int mSpeed = 1;

        private bool mDroneMode;
        private bool mVacuumMode;
        private bool mPaused;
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

            mBoxRoot = TzxcUi.Rect("Boxes", stage);
            TzxcUi.Stretch(mBoxRoot);
            mAntRoot = TzxcUi.Rect("Ants", stage);
            TzxcUi.Stretch(mAntRoot);
            mFxRoot = TzxcUi.Rect("Fx", stage);
            TzxcUi.Stretch(mFxRoot);

            var hole = TzxcUi.Image("Hole", top, "hole", Color.white);
            TzxcUi.Center(hole.rectTransform, HoleX, 1240f, 138f, 118f);
            BuildSlots(top);

            var dockHeight = DesignH - 1712f;
            var dock = TzxcUi.Solid("Dock", bottom, new Color(0.82f, 0.72f, 0.63f));
            TzxcUi.TopLeft(dock.rectTransform, 0f, 1712f, 1080f, dockHeight);
            var line = TzxcUi.Solid("Line", bottom, new Color(0.68f, 0.57f, 0.47f));
            TzxcUi.TopLeft(line.rectTransform, 0f, 1712f, 1080f, 5f);
            MakeBooster(bottom, 0, 222f, 1804f, "booster_drone", "无人机");
            MakeBooster(bottom, 1, 429f, 1804f, "icon_speed", "加速");
            MakeBooster(bottom, 2, 640f, 1804f, "booster_shuffle", "洗牌");
            MakeBooster(bottom, 3, 854f, 1804f, "booster_vacuum", "吸尘器");

            var levelBar = TzxcUi.Image("LevelBar", front, "land", new Color(0.23f, 0.16f, 0.12f, 0.9f));
            TzxcUi.TopLeft(levelBar.rectTransform, 35f, 281f, 254f, 69f);
            var levelText = TzxcUi.OutlinedText("LevelText", front, "关卡", 42, Color.white);
            TzxcUi.TopLeft(levelText.rectTransform, 35f, 281f, 254f, 69f);
            var settings = TzxcUi.Button("Settings", front, "icon_settings", Color.white, null);
            TzxcUi.Center(settings.image.rectTransform, 86f, 202f, 101f, 101f);

            top.SetSiblingIndex(0);
            mBoxRoot.SetSiblingIndex(1);
            mAntRoot.SetSiblingIndex(2);
            mFxRoot.SetSiblingIndex(3);
            bottom.SetSiblingIndex(4);
            front.SetSiblingIndex(5);
            FitStage();
        }

        private void StretchRoot()
        {
            var full = (RectTransform)transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero;
            full.offsetMax = Vector2.zero;
            full.localScale = Vector3.one;
        }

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

        private void EnsurePattern(float width, float height)
        {
            if (transform.Find("PatternBg") != null)
            {
                return;
            }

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

        private void BindChrome()
        {
            mRoot = (RectTransform)transform.Find("Stage");
            mBoxRoot = (RectTransform)mRoot.Find("Boxes");
            mAntRoot = (RectTransform)mRoot.Find("Ants");
            mFxRoot = (RectTransform)mRoot.Find("Fx");
            var level = TzxcUi.FindNamed(mRoot, "LevelText");
            mLevelText = level != null ? level.GetComponent<Text>() : null;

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

        private void BindBooster(int index, UnityEngine.Events.UnityAction action)
        {
            var booster = TzxcUi.FindNamed(mRoot, "Booster" + index);
            TzxcUi.BindClick(booster != null ? booster.GetComponent<Button>() : null, action, true);
            var count = booster != null ? booster.Find("Count") : null;
            mBoosterCounts[index] = count != null ? count.GetComponent<Text>() : null;
        }

        /// <summary>
        /// 相框和车位钉在原版坐标上。更高的屏幕只把底栏贴到底，队列留在车位和底栏之间。
        /// </summary>
        private void ApplyLayout()
        {
            var shift = mCanvasH - DesignH;
            mFrameX = 65f;
            mFrameY = 57f;
            mFrameW = 950f;
            mFrameH = 1028f;
            mHoleY = 1240f;
            mQueueTop = 1496f;
            mBoosterY = 1804f + shift;
            for (var i = 0; i < mSlotY.Length; i++)
            {
                mSlotY[i] = i < 5 ? 1370f : 1240f;
            }

            var room = mBoosterY - 80f - mQueueTop;
            var rows = (int)(room / QueueRowStep);
            if (rows < 2)
            {
                rows = 2;
            }

            if (rows > 3)
            {
                rows = 3;
            }

            mVisibleRows = rows;
        }

        private void BuildLevel()
        {
            var top = mRoot.Find("Top");
            var innerX = mFrameX + 169f / 1080f * mFrameW;
            var innerY = mFrameY + 271f / 1296f * mFrameH;
            var innerW = 742f / 1080f * mFrameW;
            var innerH = 1025f / 1296f * mFrameH;

            mCell = Mathf.Min(innerW / mLevel.Width, innerH / mLevel.Height);
            mWallW = mCell * mLevel.Width;
            mWallH = mCell * mLevel.Height;
            mWallX = innerX + (innerW - mWallW) * 0.5f;
            mWallY = innerY + (innerH - mWallH) * 0.5f;

            var paper = TzxcUi.Image("Paper", top, "land", Color.white);
            TzxcUi.TopLeft(paper.rectTransform, innerX, innerY, innerW, innerH);

            mWall = new TzxcWallTexture(mLevel, mPalette);
            var raw = new GameObject("Wall", typeof(RectTransform), typeof(RawImage));
            var rawRect = (RectTransform)raw.transform;
            rawRect.SetParent(top, false);
            mWallRaw = raw.GetComponent<RawImage>();
            mWallRaw.texture = mWall.Texture;
            mWallRaw.raycastTarget = false;
            TzxcUi.TopLeft(rawRect, mWallX, mWallY, mWallW, mWallH);

            var frame = TzxcUi.Image("Frame", top, "wall_" + (mLevel.Number % 6).ToString("00"), Color.white);
            TzxcUi.TopLeft(frame.rectTransform, mFrameX, mFrameY, mFrameW, mFrameH);
            frame.raycastTarget = false;

            paper.rectTransform.SetAsFirstSibling();
            rawRect.SetSiblingIndex(1);
            frame.rectTransform.SetSiblingIndex(2);
        }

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
                }

                mSlotLocks[i].SetActive(!unlocked);
                if (!unlocked)
                {
                    var labels = mSlotLocks[i].GetComponentsInChildren<Text>();
                    foreach (var text in labels)
                    {
                        if (text.name == "Count")
                        {
                            text.text = TzxcPlayerData.AddSlots.ToString();
                        }
                    }
                }
            }
        }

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
            UpdateHud();
            mEntry.Toast("解锁一个车位");
        }

        private void BuildQueue()
        {
            foreach (var box in mGame.AllBoxes)
            {
                var view = CreateBoxView(box);
                mBoxViews[box] = view;
                mBoxViewList.Add(view);
            }
        }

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

            var cap = TzxcUi.OutlinedText("Cap", root, "0", 40, Color.white);
            TzxcUi.Center(cap.rectTransform, 74f, 78f, 120f, 50f);

            var mark = TzxcUi.OutlinedText("Mark", root, "?", 54, Color.white);
            TzxcUi.Center(mark.rectTransform, 74f, 58f, 100f, 80f);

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

        private static void MakeBooster(Transform parent, int index, float x, float y, string icon, string label)
        {
            var circle = TzxcUi.Image("Booster" + index, parent, "dot", new Color(1f, 0.94f, 0.83f));
            circle.raycastTarget = true;
            TzxcUi.Center(circle.rectTransform, x, y, 158f, 158f);
            var button = circle.gameObject.AddComponent<Button>();
            button.targetGraphic = circle;
            button.transition = Selectable.Transition.None;

            var image = TzxcUi.Image("Icon", circle.transform, icon, Color.white);
            TzxcUi.Center(image.rectTransform, 79f, 58f, 92f, 92f);

            var labelText = TzxcUi.OutlinedText("Label", circle.transform, label, 28, Color.white);
            TzxcUi.Center(labelText.rectTransform, 79f, 124f, 140f, 40f);

            var count = TzxcUi.OutlinedText("Count", circle.transform, "", 28, Color.white);
            TzxcUi.Center(count.rectTransform, 126f, 28f, 48f, 36f);
        }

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

        private void ToggleSpeed()
        {
            mSpeed = mSpeed == 1 ? 2 : 1;
            UpdateHud();
        }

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

            var placements = mGame.PlaceBox(box);
            if (placements == null)
            {
                TzxcAudio.PlayTapFail();
                mEntry.Toast(box.Row != 0 ? "只能点每列最前面的盒子" : "没有空车位");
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

            mStuckTimer = 0f;
            RefreshQueueLayout();
        }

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
            UpdateHud();
        }

        private void UseVacuum(byte color)
        {
            var removed = new List<TzxcGridPoint>();
            var count = mGame.VacuumColor(color, removed);
            TzxcPlayerData.TrySpendVacuum();
            TzxcAudio.PlayVacuum();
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
            UpdateHud();
            mEntry.Toast("吸尘器清掉 " + count + " 格");
        }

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

                SpawnAnt(box, target, color);
                if (box.Released)
                {
                    ReleaseView(box);
                }
            }
        }

        private void SpawnAnt(TzxcBox box, TzxcTarget target, byte color)
        {
            if (!mBoxViews.TryGetValue(box, out var view) || target == null || target.Path == null)
            {
                return;
            }

            var ant = RentAnt();
            ant.CellX = target.Cell.X;
            ant.CellY = target.Cell.Y;
            ant.Color = color;
            ant.Carry.color = TzxcUi.PaletteColor(mPalette, color);
            ant.ReservedKey = target.Cell.Y * mGame.Width + target.Cell.X;
            ant.Points.Clear();
            AddPoint(ant.Points, view.Center);
            AddPoint(ant.Points, new Vector2(HoleX, mHoleY));
            var entry = new Vector2(mWallX + (target.EntryX + 0.5f) * mCell, mWallY + mWallH);
            AddPoint(ant.Points, entry);
            for (var i = 0; i < target.Path.Count; i++)
            {
                var cell = target.Path[i];
                AddPoint(ant.Points, new Vector2(mWallX + (cell.X + 0.5f) * mCell, mWallY + (cell.Y + 0.5f) * mCell));
            }

            ant.Index = 0;
            ant.Position = ant.Points.Count > 0 ? ant.Points[0] : view.Center;
            ant.Speed = 980f;
            ant.Root.anchoredPosition = new Vector2(ant.Position.x, -ant.Position.y);
            ant.Root.SetAsLastSibling();
            mAnts.Add(ant);
        }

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
                pooled.Index = 0;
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
            antRoot.sizeDelta = new Vector2(64f, 64f);
            var group = antRoot.gameObject.AddComponent<CanvasGroup>();

            var pivot = TzxcUi.Rect("Pivot", antRoot);
            pivot.anchorMin = new Vector2(0.5f, 0.5f);
            pivot.anchorMax = new Vector2(0.5f, 0.5f);
            pivot.pivot = new Vector2(0.5f, 0.5f);
            pivot.sizeDelta = new Vector2(64f, 64f);

            var legs = new RectTransform[LegHip.Length];
            var legColor = new Color(0.36f, 0.2f, 0.1f);
            for (var i = 0; i < LegHip.Length; i++)
            {
                var leg = TzxcUi.Image("Leg" + i, pivot, "dot", legColor);
                var legRect = leg.rectTransform;
                legRect.anchorMin = new Vector2(0.5f, 0.5f);
                legRect.anchorMax = new Vector2(0.5f, 0.5f);
                legRect.pivot = new Vector2(0.5f, 1f);
                legRect.sizeDelta = new Vector2(4f, 18f);
                legRect.anchoredPosition = LegHip[i];
                legs[i] = legRect;
            }

            var body = TzxcUi.Image("Body", pivot, "ant", Color.white);
            var bodyRect = body.rectTransform;
            bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
            bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
            bodyRect.pivot = new Vector2(0.5f, 0.5f);
            bodyRect.sizeDelta = new Vector2(40f, 40f);
            bodyRect.anchoredPosition = Vector2.zero;

            var carry = TzxcUi.Image("Carry", pivot, "dot", Color.white);
            var carryRect = carry.rectTransform;
            carryRect.anchorMin = new Vector2(0.5f, 0.5f);
            carryRect.anchorMax = new Vector2(0.5f, 0.5f);
            carryRect.pivot = new Vector2(0.5f, 0.5f);
            carryRect.sizeDelta = new Vector2(16f, 16f);
            carryRect.anchoredPosition = new Vector2(0f, 18f);
            carry.gameObject.SetActive(false);
            return new TzxcAnt
            {
                Root = antRoot,
                Body = pivot,
                Back = body,
                Carry = carry,
                Legs = legs,
                Group = group,
                Points = new List<Vector2>(64)
            };
        }

        private void RecycleAnt(TzxcAnt ant)
        {
            if (ant.Root != null)
            {
                ant.Root.gameObject.SetActive(false);
            }

            ant.Points.Clear();
            mAntPool.Push(ant);
        }

        private void UpdateAnts(float dt)
        {
            for (var i = mAnts.Count - 1; i >= 0; i--)
            {
                var ant = mAnts[i];
                if (ant.Root == null)
                {
                    mAnts.RemoveAt(i);
                    continue;
                }

                if (ant.Returning && ant.Index >= ant.Points.Count)
                {
                    ant.Fade += dt * 2.6f;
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
                var step = ant.Speed * mSpeed * dt;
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
                ant.Phase += moved * (ant.Returning ? 0.42f : 0.55f);
            }

            var holeDistance = Vector2.Distance(ant.Position, new Vector2(HoleX, mHoleY));
            var hop = 0f;
            if (holeDistance < 90f)
            {
                hop = Mathf.Sin((1f - holeDistance / 90f) * Mathf.PI) * 42f;
            }

            ant.Root.anchoredPosition = new Vector2(ant.Position.x, -(ant.Position.y - hop));
            var step = Mathf.Sin(ant.Phase);
            ant.Body.localRotation = Quaternion.Euler(0f, 0f, ant.Facing + step * 8f);
            var stretch = 1f + hop / 220f;
            ant.Body.localScale = new Vector3((1f - step * 0.08f) / stretch, (1f + step * 0.08f) * stretch, 1f);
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
            var points = ant.Points;
            for (int left = 0, right = points.Count - 1; left < right; left++, right--)
            {
                var swap = points[left];
                points[left] = points[right];
                points[right] = swap;
            }

            ant.Index = points.Count > 1 ? 1 : 0;
            ant.Position = points.Count > 0 ? points[0] : ant.Position;
        }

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
        }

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

        private Vector2 SlotPoint(int slot)
        {
            return new Vector2(SlotX[slot], mSlotY[slot]);
        }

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

            var panel = TzxcUi.Image("Panel", overlay.transform, "panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, mCanvasH * 0.5f, 740f, 560f);
            var title = TzxcUi.OutlinedText("Title", panel.transform, "卡住了", 56, new Color(0.72f, 0.2f, 0.15f));
            TzxcUi.Center(title.rectTransform, 370f, 90f, 500f, 90f);
            var line = TzxcUi.Text("Line", panel.transform, "花 " + TzxcPlayerData.ReviveCost + " 金币，清掉下排右侧三格", 32,
                new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(line.rectTransform, 370f, 200f, 640f, 80f);

            var revive = TzxcUi.TextButton("Revive", panel.transform, "继续", TzxcUi.Green, 34, ConfirmRevive);
            TzxcUi.Center(revive.image.rectTransform, 370f, 340f, 360f, 92f);
            var giveUp = TzxcUi.TextButton("GiveUp", panel.transform, "放弃", TzxcUi.Red, 34, () => Finish(false));
            TzxcUi.Center(giveUp.image.rectTransform, 370f, 460f, 360f, 88f);
        }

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

        private void ShowResult(bool won, int coins)
        {
            TzxcAudio.PlayPopup();
            var overlay = TzxcUi.Image("Result", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            var panel = TzxcUi.Image("Panel", overlay.transform, "panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, mCanvasH * 0.5f, 740f, 620f);

            if (won)
            {
                var title = TzxcUi.Image("WinTitle", panel.transform, "win_title", Color.white);
                TzxcUi.Center(title.rectTransform, 370f, 110f, 460f, 165f);
            }
            else
            {
                var title = TzxcUi.OutlinedText("LoseTitle", panel.transform, "通关失败", 62, new Color(0.72f, 0.2f, 0.15f));
                TzxcUi.Center(title.rectTransform, 370f, 110f, 500f, 100f);
            }

            var line = TzxcUi.Text("Line", panel.transform,
                won ? "第 " + mLevel.Number + " 关通关" : "体力 -1，别灰心", 36, new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(line.rectTransform, 370f, 250f, 560f, 70f);

            if (won)
            {
                var reward = TzxcUi.Text("Reward", panel.transform, "+" + coins + " 金币", 36,
                    new Color(0.85f, 0.55f, 0.1f));
                TzxcUi.Center(reward.rectTransform, 370f, 330f, 500f, 60f);
            }

            if (won && mEntry.HasNextLevel())
            {
                var next = TzxcUi.TextButton("Next", panel.transform, "下一关", TzxcUi.Green, 34,
                    () => mEntry.NextLevel());
                TzxcUi.Center(next.image.rectTransform, 370f, 450f, 360f, 92f);
            }
            else if (!won)
            {
                var retry = TzxcUi.TextButton("Retry", panel.transform, "重试", TzxcUi.Green, 34,
                    () => mEntry.RestartLevel());
                TzxcUi.Center(retry.image.rectTransform, 370f, 450f, 360f, 92f);
            }

            var home = TzxcUi.TextButton("Home", panel.transform, "主页", TzxcUi.Blue, 34,
                () => mEntry.ShowHome());
            TzxcUi.Center(home.image.rectTransform, 370f, 555f, 360f, 84f);
        }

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

            var panel = TzxcUi.Image("Panel", overlay.transform, "panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, mCanvasH * 0.5f, 700f, 620f);
            var title = TzxcUi.OutlinedText("Title", panel.transform, "暂停", 52, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 350f, 90f, 400f, 80f);

            var resume = TzxcUi.TextButton("Resume", panel.transform, "继续", TzxcUi.Green, 34, Resume);
            TzxcUi.Center(resume.image.rectTransform, 350f, 250f, 360f, 88f);

            var restart = TzxcUi.TextButton("Restart", panel.transform, "重新开始", TzxcUi.Orange, 34,
                () => mEntry.RestartLevel());
            TzxcUi.Center(restart.image.rectTransform, 350f, 370f, 360f, 88f);

            var home = TzxcUi.TextButton("Home", panel.transform, "返回主页", TzxcUi.Blue, 34,
                () => mEntry.ShowHome());
            TzxcUi.Center(home.image.rectTransform, 350f, 490f, 360f, 88f);
        }

        private void Resume()
        {
            CloseOverlay();
            mPaused = false;
        }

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
            public Text Capacity;
            public Text Mark;
            public Text Link;
            public Vector2 Target;
            public Vector2 Center;
            public bool Released;
            public bool Positioned;
            public float ReleaseTimer;

            public void Refresh(byte[] palette)
            {
                if (Box == null || Can == null)
                {
                    return;
                }

                var hidden = Box.Hidden && Box.Row != 0;
                var color = hidden ? new Color(0.55f, 0.53f, 0.5f) : TzxcUi.PaletteColor(palette, Box.Color);
                Can.color = color;
                Capacity.text = hidden ? string.Empty : Box.Capacity.ToString();
                Mark.gameObject.SetActive(hidden);
                Link.gameObject.SetActive(!hidden && Box.LinkGroup != 0);
            }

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
            public CanvasGroup Group;
            public Image Back;
            public Image Carry;
            public float Phase;
            public float Facing;
            public byte Color;
            public int CellX;
            public int CellY;
            public List<Vector2> Points;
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
