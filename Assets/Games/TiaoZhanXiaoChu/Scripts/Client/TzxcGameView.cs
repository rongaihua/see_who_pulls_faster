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
        private const float FrameX = 160f;
        private const float FrameY = 80f;
        private const float FrameW = 760f;
        private const float FrameH = 912f;

        private const float SlotBottomY = 1245f;
        private const float SlotTopY = 1105f;
        private const float HoleX = 540f;
        private const float HoleY = 1105f;
        private const float QueueTop = 1360f;
        private const float QueueRowStep = 122f;
        private const float QueueColumnStep = 172f;
        private const float SpawnInterval = 0.24f;
        private const int VisibleQueueRows = 3;

        private static readonly float[] SlotX = { 190f, 365f, 540f, 715f, 890f, 190f, 365f, 715f, 890f };
        private static readonly float[] SlotY = { SlotBottomY, SlotBottomY, SlotBottomY, SlotBottomY, SlotBottomY, SlotTopY, SlotTopY, SlotTopY, SlotTopY };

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
        private readonly HashSet<int> mReserved = new HashSet<int>();
        private readonly Image[] mSlotBacks = new Image[TzxcGame.SlotCount];
        private readonly GameObject[] mSlotLocks = new GameObject[TzxcGame.SlotCount];

        private Text mLevelText;
        private Text mRemainText;
        private Text mSpeedText;
        private readonly Text[] mBoosterCounts = new Text[4];

        private int mDrone = 2;
        private int mShuffle = 2;
        private int mVacuum = 5;
        private int mAddSlot = 2;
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
        /// 建界面并开始这一关。
        /// </summary>
        public void Build(TzxcGameEntry entry, TzxcLevel level, byte[] palette)
        {
            mEntry = entry;
            mLevel = level;
            mPalette = palette;
            mGame = new TzxcGame(level);
            mRoot = (RectTransform)transform;

            var background = TzxcUi.Image("Background", mRoot, "bg_game", Color.white);
            TzxcUi.Stretch(background.rectTransform);

            BuildWall();
            BuildSlots();
            BuildQueue();

            // 盒子和蚂蚁要盖在车位底图上面
            mBoxRoot.SetAsLastSibling();
            mAntRoot.SetAsLastSibling();
            mFxRoot.SetAsLastSibling();

            BuildHud();
            BuildDock();
            BuildSettingsButton();

            RefreshQueueLayout();
            RefreshSlots();
            UpdateHud();
        }

        private void BuildWall()
        {
            var innerX = FrameX + 169f / 1080f * FrameW;
            var innerY = FrameY + 271f / 1296f * FrameH;
            var innerW = 742f / 1080f * FrameW;
            var innerH = 1025f / 1296f * FrameH;

            mCell = Mathf.Min(innerW / mLevel.Width, innerH / mLevel.Height);
            mWallW = mCell * mLevel.Width;
            mWallH = mCell * mLevel.Height;
            mWallX = innerX + (innerW - mWallW) * 0.5f;
            mWallY = innerY + (innerH - mWallH) * 0.5f;

            var paper = TzxcUi.Image("Paper", mRoot, "land", Color.white);
            TzxcUi.TopLeft(paper.rectTransform, innerX, innerY, innerW, innerH);

            mWall = new TzxcWallTexture(mLevel, mPalette);
            var raw = new GameObject("Wall", typeof(RectTransform), typeof(RawImage));
            var rawRect = (RectTransform)raw.transform;
            rawRect.SetParent(mRoot, false);
            mWallRaw = raw.GetComponent<RawImage>();
            mWallRaw.texture = mWall.Texture;
            mWallRaw.raycastTarget = false;
            TzxcUi.TopLeft(rawRect, mWallX, mWallY, mWallW, mWallH);

            var frame = TzxcUi.Image("Frame", mRoot, "wall_" + (mLevel.Number % 5).ToString("00"), Color.white);
            TzxcUi.TopLeft(frame.rectTransform, FrameX, FrameY, FrameW, FrameH);
            frame.raycastTarget = false;

            var hole = TzxcUi.Image("Hole", mRoot, "hole", Color.white);
            TzxcUi.Center(hole.rectTransform, HoleX, HoleY, 122f, 95f);

            mBoxRoot = TzxcUi.Rect("Boxes", mRoot);
            TzxcUi.Stretch(mBoxRoot);

            mAntRoot = TzxcUi.Rect("Ants", mRoot);
            TzxcUi.Stretch(mAntRoot);

            mFxRoot = TzxcUi.Rect("Fx", mRoot);
            TzxcUi.Stretch(mFxRoot);
        }

        private void BuildSlots()
        {
            for (var i = 0; i < TzxcGame.SlotCount; i++)
            {
                var back = TzxcUi.Image("Slot" + i, mRoot, "land", new Color(1f, 0.95f, 0.86f));
                back.raycastTarget = true;
                TzxcUi.Center(back.rectTransform, SlotX[i], SlotY[i], 150f, 128f);
                mSlotBacks[i] = back;

                var button = back.gameObject.AddComponent<Button>();
                button.targetGraphic = back;
                button.transition = Selectable.Transition.None;
                var slot = i;
                button.onClick.AddListener(() => OnSlotClicked(slot));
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
                    var lockRoot = TzxcUi.Rect("Lock" + i, mRoot);
                    TzxcUi.Center(lockRoot, SlotX[i], SlotY[i], 150f, 128f);
                    var icon = TzxcUi.Image("Icon", lockRoot, "icon_unlock", Color.white);
                    TzxcUi.Center(icon.rectTransform, 75f, 64f, 66f, 76f);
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
                            text.text = mAddSlot.ToString();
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

            if (mAddSlot <= 0)
            {
                mEntry.Toast("没有加槽道具了");
                return;
            }

            if (!mGame.UnlockNextSlot())
            {
                mEntry.Toast("车位已经全开");
                return;
            }

            mAddSlot--;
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

        private void BuildHud()
        {
            var levelBar = TzxcUi.Image("LevelBar", mRoot, "land", new Color(0.23f, 0.16f, 0.12f, 0.9f));
            TzxcUi.TopLeft(levelBar.rectTransform, 30f, 34f, 270f, 78f);
            mLevelText = TzxcUi.OutlinedText("LevelText", mRoot, "关卡 " + mLevel.Number, 34, Color.white);
            TzxcUi.TopLeft(mLevelText.rectTransform, 52f, 42f, 240f, 64f);

            var remainBar = TzxcUi.Image("RemainBar", mRoot, "land", new Color(0.23f, 0.16f, 0.12f, 0.9f));
            TzxcUi.TopLeft(remainBar.rectTransform, 620f, 38f, 300f, 72f);
            mRemainText = TzxcUi.OutlinedText("RemainText", mRoot, "", 28, Color.white);
            TzxcUi.TopLeft(mRemainText.rectTransform, 640f, 46f, 262f, 58f);
        }

        private void BuildSettingsButton()
        {
            var settings = TzxcUi.Button("Settings", mRoot, "icon_settings", Color.white, ShowSettings);
            TzxcUi.TopLeft(settings.image.rectTransform, 960f, 30f, 82f, 82f);
        }

        private void BuildDock()
        {
            var dock = TzxcUi.Solid("Dock", mRoot, new Color(0.82f, 0.72f, 0.63f));
            TzxcUi.TopLeft(dock.rectTransform, 0f, 1712f, 1080f, 208f);
            var line = TzxcUi.Solid("Line", mRoot, new Color(0.68f, 0.57f, 0.47f));
            TzxcUi.TopLeft(line.rectTransform, 0f, 1712f, 1080f, 5f);

            MakeBooster(0, 180f, "booster_drone", "无人机", () => ToggleDrone());
            MakeBooster(1, 420f, "icon_speed", "加速", () => ToggleSpeed());
            MakeBooster(2, 660f, "booster_shuffle", "洗牌", () => UseShuffle());
            MakeBooster(3, 900f, "booster_vacuum", "吸尘器", () => ToggleVacuum());
        }

        private void MakeBooster(int index, float x, string icon, string label, UnityEngine.Events.UnityAction onClick)
        {
            var circle = TzxcUi.Image("Booster" + index, mRoot, "dot", new Color(1f, 0.94f, 0.83f));
            circle.raycastTarget = true;
            TzxcUi.Center(circle.rectTransform, x, 1798f, 122f, 122f);
            var button = circle.gameObject.AddComponent<Button>();
            button.targetGraphic = circle;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(onClick);

            var image = TzxcUi.Image("Icon", circle.transform, icon, Color.white);
            TzxcUi.Center(image.rectTransform, 61f, 61f, 92f, 92f);

            var labelText = TzxcUi.Text("Label", mRoot, label, 22, new Color(0.42f, 0.3f, 0.2f));
            TzxcUi.Center(labelText.rectTransform, x, 1882f, 150f, 36f);

            var count = TzxcUi.OutlinedText("Count", circle.transform, "", 22, Color.white);
            TzxcUi.Center(count.rectTransform, 100f, 22f, 44f, 34f);
            mBoosterCounts[index] = count;
        }

        private void ToggleDrone()
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (mDrone <= 0)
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
            if (mSpeedText != null)
            {
                mSpeedText.text = "x" + mSpeed;
            }

            UpdateHud();
        }

        private void UseShuffle()
        {
            if (mFinished || mPaused)
            {
                return;
            }

            if (mShuffle <= 0)
            {
                mEntry.Toast("没有洗牌道具了");
                return;
            }

            if (!mGame.Shuffle(new System.Random()))
            {
                mEntry.Toast("没有可以洗的盒子");
                return;
            }

            mShuffle--;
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

            if (mVacuum <= 0)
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
                mEntry.Toast(box.Row != 0 ? "只能点每列最前面的盒子" : "没有空车位");
                return;
            }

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

            mDrone--;
            mDroneMode = false;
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
            mVacuum--;
            mVacuumMode = false;
            mDroneMode = false;

            foreach (var point in removed)
            {
                mWall.Clear(point.X, point.Y);
                AddFlash(point.X, point.Y, TzxcUi.PaletteColor(mPalette, color));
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

            if (mRemainText != null)
            {
                mRemainText.text = "剩余 " + mGame.Remaining;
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
            if (!mBoxViews.TryGetValue(box, out var view))
            {
                // 盒子刚被释放，用它的最后一个位置兜底
                return;
            }

            var points = new List<Vector2>();
            AddPoint(points, view.Center);
            AddPoint(points, new Vector2(HoleX, HoleY));
            var entry = new Vector2(mWallX + (target.EntryX + 0.5f) * mCell, mWallY + mWallH);
            AddPoint(points, entry);
            for (var i = 0; i < target.Path.Count; i++)
            {
                var cell = target.Path[i];
                AddPoint(points, new Vector2(mWallX + (cell.X + 0.5f) * mCell, mWallY + (cell.Y + 0.5f) * mCell));
            }

            var antRoot = TzxcUi.Rect("Ant", mAntRoot);
            antRoot.anchorMin = new Vector2(0f, 1f);
            antRoot.anchorMax = new Vector2(0f, 1f);
            antRoot.pivot = new Vector2(0.5f, 0.5f);
            antRoot.sizeDelta = new Vector2(46f, 46f);

            var body = TzxcUi.Image("Body", antRoot, "ant", Color.white);
            TzxcUi.Center(body.rectTransform, 23f, 23f, 46f, 46f);
            var carry = TzxcUi.Image("Carry", antRoot, "dot", TzxcUi.PaletteColor(mPalette, color));
            TzxcUi.Center(carry.rectTransform, 23f, 6f, 18f, 18f);
            carry.gameObject.SetActive(false);

            var ant = new TzxcAnt
            {
                Root = antRoot,
                Back = body,
                Carry = carry,
                Target = target,
                Color = color,
                Points = points,
                Index = 0,
                Position = points[0],
                Speed = 980f,
                ReservedKey = target.Cell.Y * mGame.Width + target.Cell.X
            };
            antRoot.anchoredPosition = new Vector2(ant.Position.x, -ant.Position.y);
            antRoot.SetAsLastSibling();
            mAnts.Add(ant);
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
                        Kill(ant.Root.gameObject);
                        mAnts.RemoveAt(i);
                        continue;
                    }

                    var fade = 1f - ant.Fade;
                    ant.Back.color = new Color(1f, 1f, 1f, fade);
                    ant.Carry.color = new Color(ant.Carry.color.r, ant.Carry.color.g, ant.Carry.color.b, fade);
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

                ant.Root.anchoredPosition = new Vector2(ant.Position.x, -ant.Position.y);
                if (distance > 0.01f)
                {
                    var angle = Mathf.Atan2(-delta.y, delta.x) * Mathf.Rad2Deg - 90f;
                    ant.Back.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
                }

                if (ant.Index >= ant.Points.Count && !ant.Returning)
                {
                    BeginReturn(ant);
                }
            }
        }

        private void BeginReturn(TzxcAnt ant)
        {
            if (ant.Returning)
            {
                return;
            }

            if (ant.Target != null)
            {
                var x = ant.Target.Cell.X;
                var y = ant.Target.Cell.Y;
                if (mGame.Pickup(ant.Target))
                {
                    mWall.Clear(x, y);
                    mWallDirty = true;
                    AddFlash(x, y, TzxcUi.PaletteColor(mPalette, ant.Color));
                }

                mReserved.Remove(ant.ReservedKey);
                ant.Target = null;
            }

            ant.Returning = true;
            ant.Carry.gameObject.SetActive(true);
            var back = new List<Vector2>();
            for (var i = ant.Points.Count - 1; i >= 0; i--)
            {
                back.Add(ant.Points[i]);
            }

            ant.Points = back;
            ant.Index = 0;
            ant.Position = back.Count > 0 ? back[0] : ant.Position;
        }

        private void ReleaseView(TzxcBox box)
        {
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

                    view.Target = new Vector2(left + c * QueueColumnStep, QueueTop + r * QueueRowStep);
                    if (!view.Positioned)
                    {
                        view.Positioned = true;
                        view.Center = view.Target;
                        view.Root.anchoredPosition = new Vector2(view.Target.x, -view.Target.y);
                    }

                    view.Root.gameObject.SetActive(r < (mDroneMode ? 2 : VisibleQueueRows));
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
            return new Vector2(SlotX[slot], SlotY[slot]);
        }

        private void UpdateHud()
        {
            if (mLevelText != null)
            {
                mLevelText.text = "关卡 " + mLevel.Number;
            }

            if (mRemainText != null)
            {
                mRemainText.text = "剩余 " + mGame.Remaining;
            }

            if (mBoosterCounts[0] != null)
            {
                mBoosterCounts[0].text = mDrone.ToString();
            }

            if (mBoosterCounts[1] != null)
            {
                mBoosterCounts[1].text = "x" + mSpeed;
            }

            if (mBoosterCounts[2] != null)
            {
                mBoosterCounts[2].text = mShuffle.ToString();
            }

            if (mBoosterCounts[3] != null)
            {
                mBoosterCounts[3].text = mVacuum.ToString();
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

            if (mGame.BoxesRemaining() == 0 && mGame.Remaining > 0)
            {
                Finish(false);
                return;
            }

            if (mAnts.Count > 0)
            {
                mStuckTimer = 0f;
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

            if (mVacuum > 0)
            {
                mStuckTimer = 0f;
                mEntry.Toast("卡住了：用吸尘器清掉一个颜色");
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

            var levelIndex = mEntry.LevelIndex(mLevel.Number);
            var coins = 0;
            if (won)
            {
                var first = !TzxcPlayerData.Cleared.Contains(mLevel.Number);
                coins = first ? 50 : 10;
                TzxcPlayerData.MarkCleared(mLevel.Number, levelIndex);
                TzxcPlayerData.AddCoins(coins);
            }
            else
            {
                TzxcPlayerData.LoseHeart();
            }

            ShowResult(won, coins);
        }

        private void ShowResult(bool won, int coins)
        {
            var overlay = TzxcUi.Image("Result", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            var panel = TzxcUi.Image("Panel", overlay.transform, "panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, 950f, 740f, 620f);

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
            if (mFinished)
            {
                return;
            }

            mPaused = true;
            var overlay = TzxcUi.Image("Pause", mRoot, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            overlay.raycastTarget = true;
            TzxcUi.Stretch(overlay.rectTransform);
            mOverlay = overlay.gameObject;

            var panel = TzxcUi.Image("Panel", overlay.transform, "panel", Color.white);
            TzxcUi.Center(panel.rectTransform, 540f, 950f, 700f, 620f);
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
            if (mOverlay != null)
            {
                Kill(mOverlay);
                mOverlay = null;
            }

            mPaused = false;
        }

        private void AddFlash(int gridX, int gridY, Color color)
        {
            var glow = TzxcUi.Image("Flash", mFxRoot, "glow", new Color(color.r, color.g, color.b, 0.85f));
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
                        Kill(fx.Image.gameObject);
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
            public Image Back;
            public Image Carry;
            public TzxcTarget Target;
            public byte Color;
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
