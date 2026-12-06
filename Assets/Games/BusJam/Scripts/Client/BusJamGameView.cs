//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 《公交大堵车》关卡界面：搭界面、跑规则、处理点击和道具
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BusJam.Client
{
    /// <summary>
    /// 一关的界面和流程。规则在 BusJam.Common 里，这里只管表现和输入。
    /// 场地是 3D 分拣中心，界面仍是盖在上面的 uGUI。
    /// </summary>
    public sealed partial class BusJamGameView : MonoBehaviour
    {
        private const float DriveSpeed = 14f;
        private const float ParkScale = 0.95f;
        private const float DriveFade = 0.35f;

        private static readonly Color Ink = new Color(0.11f, 0.20f, 0.34f);
        private static readonly Color Navy = new Color(0.16f, 0.32f, 0.56f);
        private static readonly Color Yellow = new Color(0.95f, 0.72f, 0.12f);
        private static readonly Color Blue = new Color(0.20f, 0.46f, 0.86f);

        private BusJamGameEntry mEntry;
        private BusJamLevel mLevel;
        private BusJamState mState;
        private BusJamJamLayout mJam;
        private BusJamDepot mDepot;

        private RectTransform mStageRect;
        private Text mLevelText;
        private Text mSubText;
        private Text mHintText;
        private Button mUndoButton;
        private GameObject mWinPanel;
        private GameObject mStuckPanel;
        private Text mWinStars;
        private Text mWinText;
        private Button mWinNext;
        private Image[] mBadgeImages;
        private Text[] mBadgeTexts;
        private int[] mBadgeRemain;
        private int[] mBadgeColor;

        private readonly List<BusJamSnapshot> mUndo = new List<BusJamSnapshot>();
        private readonly List<BusJamEvent> mEventBuffer = new List<BusJamEvent>(64);

        private bool[] mRevealed;
        private bool mEnded;
        private bool mWinShown;
        private bool mHintHidden;
        private float mWinAt = -1f;
        private int mStuckTicks;
        private int mLastBuses = -1;
        private int mLastRiders = -1;

        /// <summary>当前关下标</summary>
        public int LevelIndex { get; private set; }

        /// <summary>当前规则状态（给编辑器的冒烟测试和调试用）</summary>
        public BusJamState State
        {
            get { return mState; }
        }

        /// <summary>点一辆车（给编辑器的冒烟测试和调试用）</summary>
        public void Tap(int vid)
        {
            TapVehicle(vid);
        }

        /// <summary>由入口调用</summary>
        public void Init(BusJamGameEntry entry, int index)
        {
            mEntry = entry;
            LevelIndex = index;
            mLevel = entry.Levels[index];
            mState = new BusJamState(mLevel);
            mJam = BusJamJamLayout.Create(mLevel);
            mRevealed = new bool[mLevel.Vehicles.Length];

            var root = (RectTransform)transform;
            BusJamUi.Stretch(root);

            mDepot = BusJamDepot.Create(mLevel, mJam);
            BuildStage(root);

            var hud = CreateOverlay(root, "Hud", BusJamUi.SortHud, true);
            BuildHud(hud);
            BuildToolbar(hud);
            BuildBadges(hud);
            BuildPanels(hud);

            SyncVisuals();
            UpdateReveals(false);
            BusJamAudio.Play(BusJamSfx.Go);
            if (index < 3)
            {
                ShowHint(HintFor(index));
            }

            UpdateHud(true);
        }

        private void Update()
        {
            if (mState == null)
            {
                return;
            }

            var dt = Mathf.Min(0.05f, Time.deltaTime);
            mNow += dt;

            if (!mEnded)
            {
                mTickAcc += dt * BusJamConst.TickRate;
                var guard = 0;
                while (mTickAcc >= 1f && guard++ < 12)
                {
                    mTickAcc -= 1f;
                    StepOnce();
                }
            }

            UpdateAnimations(dt);
            RenderDynamic();
            UpdateHud(false);
            CheckWin();
        }

        /// <summary>走一 tick，播事件，判卡死</summary>
        private void StepOnce()
        {
            mEventBuffer.Clear();
            mState.Step(mEventBuffer);
            ProcessEvents(mEventBuffer);

            if (mState.IsStuck())
            {
                if (++mStuckTicks == BusJamConst.Rows)
                {
                    ShowStuck();
                }
            }
            else
            {
                if (mStuckTicks >= BusJamConst.Rows)
                {
                    HideStuck();
                }

                mStuckTicks = 0;
            }
        }

        /// <summary>建两层画面和一个透明点击层</summary>
        private void BuildStage(RectTransform root)
        {
            var stage = new GameObject("Stage", typeof(RectTransform));
            mStageRect = (RectTransform)stage.transform;
            mStageRect.SetParent(root, false);
            mStageRect.anchorMin = Vector2.zero;
            mStageRect.anchorMax = Vector2.one;
            mStageRect.pivot = new Vector2(0f, 0f);
            mStageRect.offsetMin = Vector2.zero;
            mStageRect.offsetMax = Vector2.zero;

            var catcher = BusJamUi.Solid("TapCatcher", mStageRect, new Color(0f, 0f, 0f, 0f), true);
            BusJamUi.Stretch(catcher.rectTransform);
            var tap = catcher.gameObject.AddComponent<BusJamTapCatcher>();
            tap.Clicked = OnTap;
        }

        private void OnDestroy()
        {
            if (mDepot != null)
            {
                Destroy(mDepot.gameObject);
                mDepot = null;
            }
        }

        /// <summary>单独一张 Canvas 的全屏层。界面需要射线，点选取在透明层上。</summary>
        private static RectTransform CreateOverlay(RectTransform parent, string name, int sortOffset, bool raycaster)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            BusJamUi.SetOverlay(go, sortOffset);
            if (raycaster)
            {
                go.AddComponent<GraphicRaycaster>();
            }

            return rect;
        }

        private void BuildHud(RectTransform root)
        {
            var pill = BusJamUi.Image("LevelPill", root, BusJamArt.Round, new Color(1f, 1f, 1f, 0.88f));
            BusJamUi.TopCenter(pill.rectTransform, 16f, 560f, 124f);

            var level = BusJamUi.Text("Level", root, "第 1 关", 44, Ink, TextAnchor.MiddleCenter);
            BusJamUi.TopCenter(level.rectTransform, 26f, 700f, 60f);
            level.fontStyle = FontStyle.Bold;
            mLevelText = level;

            var sub = BusJamUi.Text("Sub", root, "0 辆货车 · 0 个包裹", 26, Navy);
            BusJamUi.TopCenter(sub.rectTransform, 88f, 700f, 40f);
            mSubText = sub;

            var menu = BusJamUi.Button("Menu", root, "主页", Navy, 24,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.ShowHome(); });
            BusJamUi.TopLeft(menu.image.rectTransform, 20f, 20f, 130f, 62f);

            Text soundLabel = null;
            var sound = BusJamUi.Button("Sound", root, BusJamSave.Sound ? "声音开" : "声音关",
                Navy, 22, () =>
                {
                    var on = mEntry.ToggleSound();
                    if (soundLabel != null)
                    {
                        soundLabel.text = on ? "声音开" : "声音关";
                    }

                    BusJamAudio.Play(BusJamSfx.Click);
                });
            soundLabel = sound.transform.Find("Label").GetComponent<Text>();
            BusJamUi.Place(sound.image.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-20f, -20f), new Vector2(170f, 62f));

            var hint = BusJamUi.Text("Hint", root, string.Empty, 24, Ink);
            BusJamUi.TopCenter(hint.rectTransform, 150f, 1000f, 110f);
            hint.horizontalOverflow = HorizontalWrapMode.Wrap;
            hint.gameObject.SetActive(false);
            AddShadow(hint.gameObject, new Color(0.05f, 0.10f, 0.18f, 0.85f));
            mHintText = hint;
        }

        private static void AddShadow(GameObject go, Color color)
        {
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = new Vector2(2f, -2f);
        }

        private void BuildToolbar(RectTransform root)
        {
            var bar = BusJamUi.Rect("Toolbar", root);
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = new Vector2(0.5f, 0f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(0f, 168f);
            var background = BusJamUi.Solid("Bg", bar, new Color(0.95f, 0.97f, 0.99f, 0.94f));
            BusJamUi.Stretch(background.rectTransform);

            var undo = MakeTool(bar, 0, "撤销", new Color(0.30f, 0.38f, 0.50f), () =>
            {
                BusJamAudio.Play(BusJamSfx.Click);
                DoUndo();
            });
            mUndoButton = undo;

            var shuffle = MakeTool(bar, 1, "重分拣", Yellow, () =>
            {
                BusJamAudio.Play(BusJamSfx.Click);
                DoShuffle();
            });
            shuffle.transform.Find("Label").GetComponent<Text>().color = new Color(0.28f, 0.18f, 0.02f);

            MakeTool(bar, 2, "优先", Blue, () =>
            {
                BusJamAudio.Play(BusJamSfx.Click);
                DoSort();
            });
            MakeTool(bar, 3, "重开", new Color(0.34f, 0.38f, 0.44f), () =>
            {
                BusJamAudio.Play(BusJamSfx.Click);
                mEntry.StartLevel(LevelIndex);
            });
        }

        private static Button MakeTool(RectTransform bar, int index, string caption, Color color,
            UnityEngine.Events.UnityAction action)
        {
            var button = BusJamUi.Button(caption, bar, caption, color, 26, action);
            var rect = button.image.rectTransform;
            rect.anchorMin = new Vector2(index * 0.25f, 0f);
            rect.anchorMax = new Vector2((index + 1) * 0.25f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 24f);
            rect.sizeDelta = new Vector2(-18f, 104f);
            return button;
        }

        private void BuildBadges(RectTransform root)
        {
            mBadgeImages = new Image[BusJamConst.Spots];
            mBadgeTexts = new Text[BusJamConst.Spots];
            mBadgeRemain = new int[BusJamConst.Spots];
            mBadgeColor = new int[BusJamConst.Spots];

            for (var k = 0; k < BusJamConst.Spots; k++)
            {
                var badge = BusJamUi.Image("Badge" + k, root, BusJamArt.Round, Color.white);
                BusJamUi.Place(badge.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(80f, 46f));
                var label = BusJamUi.Text("Label", badge.transform, "0", 26, Color.white);
                BusJamUi.Stretch(label.rectTransform);
                AddShadow(label.gameObject, new Color(0f, 0f, 0f, 0.35f));
                badge.gameObject.SetActive(false);
                mBadgeImages[k] = badge;
                mBadgeTexts[k] = label;
                mBadgeRemain[k] = -1;
                mBadgeColor[k] = -1;
            }
        }

        private void BuildPanels(RectTransform root)
        {
            mWinPanel = BuildWinPanel(root);
            mStuckPanel = BuildStuckPanel(root);
            mWinPanel.SetActive(false);
            mStuckPanel.SetActive(false);
        }

        private GameObject BuildWinPanel(RectTransform root)
        {
            var dim = BusJamUi.Solid("WinPanel", root, new Color(0.04f, 0.08f, 0.14f, 0.62f), true);
            BusJamUi.Stretch(dim.rectTransform);

            var card = BusJamUi.Image("Card", dim.transform, BusJamArt.Round, new Color(1f, 1f, 1f, 0.98f));
            BusJamUi.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(780f, 760f));

            var title = BusJamUi.Text("Title", card.transform, "今日送完了", 56, new Color(0.11f, 0.48f, 0.28f));
            BusJamUi.TopCenter(title.rectTransform, 46f, 700f, 80f);
            title.fontStyle = FontStyle.Bold;

            mWinStars = BusJamUi.Text("Stars", card.transform, "***", 58, new Color(0.95f, 0.62f, 0.05f));
            BusJamUi.TopCenter(mWinStars.rectTransform, 150f, 700f, 90f);

            mWinText = BusJamUi.Text("Text", card.transform, string.Empty, 28, new Color(0.24f, 0.30f, 0.38f));
            BusJamUi.TopCenter(mWinText.rectTransform, 270f, 700f, 100f);
            mWinText.horizontalOverflow = HorizontalWrapMode.Wrap;

            mWinNext = BusJamUi.Button("Next", card.transform, "下一关", Yellow, 34,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.NextLevel(); });
            BusJamUi.Place(mWinNext.image.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 210f), new Vector2(560f, 100f));
            mWinNext.transform.Find("Label").GetComponent<Text>().color = new Color(0.28f, 0.18f, 0.02f);

            var replay = BusJamUi.Button("Replay", card.transform, "再来一局", new Color(0.22f, 0.45f, 0.82f), 26,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.StartLevel(LevelIndex); });
            BusJamUi.Place(replay.image.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(110f, 100f), new Vector2(240f, 84f));

            var levels = BusJamUi.Button("Levels", card.transform, "选关", new Color(0.34f, 0.38f, 0.44f), 26,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.ShowHome(); });
            BusJamUi.Place(levels.image.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-110f, 100f), new Vector2(240f, 84f));

            return dim.gameObject;
        }

        private GameObject BuildStuckPanel(RectTransform root)
        {
            var dim = BusJamUi.Solid("StuckPanel", root, new Color(0.04f, 0.08f, 0.14f, 0.62f), true);
            BusJamUi.Stretch(dim.rectTransform);

            var card = BusJamUi.Image("Card", dim.transform, BusJamArt.Round, new Color(1f, 1f, 1f, 0.98f));
            BusJamUi.Place(card.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 120f), new Vector2(940f, 340f));

            var title = BusJamUi.Text("Title", card.transform, "月台满了", 44, new Color(0.70f, 0.16f, 0.16f));
            BusJamUi.TopCenter(title.rectTransform, 28f, 900f, 60f);
            title.fontStyle = FontStyle.Bold;

            var text = BusJamUi.Text("Text", card.transform,
                "8 个月台都占着，传送带上的包裹对不上车。\n重分拣不限次数，分完一定还能送完。",
                24, new Color(0.26f, 0.32f, 0.40f));
            BusJamUi.TopCenter(text.rectTransform, 100f, 860f, 80f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;

            var shuffle = BusJamUi.Button("Shuffle", card.transform, "重分拣", Yellow, 28,
                () => { BusJamAudio.Play(BusJamSfx.Click); DoShuffle(); });
            BusJamUi.Place(shuffle.image.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(30f, 30f), new Vector2(280f, 84f));
            shuffle.transform.Find("Label").GetComponent<Text>().color = new Color(0.28f, 0.18f, 0.02f);

            var undo = BusJamUi.Button("Undo", card.transform, "撤销", new Color(0.30f, 0.38f, 0.50f), 26,
                () => { BusJamAudio.Play(BusJamSfx.Click); DoUndo(); });
            BusJamUi.Place(undo.image.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 30f), new Vector2(280f, 84f));

            var restart = BusJamUi.Button("Restart", card.transform, "重开", new Color(0.34f, 0.38f, 0.44f), 26,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.StartLevel(LevelIndex); });
            BusJamUi.Place(restart.image.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-30f, 30f), new Vector2(280f, 84f));

            return dim.gameObject;
        }

        private static string HintFor(int index)
        {
            switch (index)
            {
                case 0:
                    return "点一辆前面没挡住的货车，开到下面的月台。同色包裹 4 个一排，整排颜色一样才装车。";
                case 1:
                    return "传送带上的空位从左右两条进货线补上。装满的车会开走，腾出月台。";
                default:
                    return "卡住了就重分拣。不限次数，分完保证还能送完。";
            }
        }

        private void ShowHint(string message)
        {
            if (mHintText == null)
            {
                return;
            }

            mHintText.text = message;
            mHintText.gameObject.SetActive(true);
            mHintHidden = false;
        }

        private void HideHint()
        {
            if (mHintText == null || mHintHidden)
            {
                return;
            }

            mHintHidden = true;
            mHintText.gameObject.SetActive(false);
        }

        /// <summary>点屏幕：换算到世界坐标再找车</summary>
        private void OnTap(PointerEventData eventData)
        {
            if (mState == null || mEnded || mWinShown)
            {
                return;
            }

            if (mDepot == null || !mDepot.TryGround(eventData.position, out var world))
            {
                return;
            }

            var vid = PickVehicle(world);
            if (vid >= 0)
            {
                TapVehicle(vid);
            }
        }

        private int PickVehicle(Vector2 world)
        {
            var grid = BusJamRules.BuildGrid(mLevel, mState.InLot);
            mJam.WorldToCell(world.x, world.y, mLevel.W, mLevel.H, out var ix, out var iy);
            if (ix >= 0 && iy >= 0 && ix < mLevel.W && iy < mLevel.H)
            {
                var id = grid[iy * mLevel.W + ix];
                if (id >= 0)
                {
                    return id;
                }
            }

            // 宽容一点：离某辆车的格子中心 0.8 格以内也算
            var best = 0.8f * mJam.Scale;
            var bestVid = -1;
            for (var vid = 0; vid < mLevel.Vehicles.Length; vid++)
            {
                if (!mState.InLot[vid])
                {
                    continue;
                }

                var v = mLevel.Vehicles[vid];
                for (var i = 0; i < v.Len; i++)
                {
                    var cx = BusJamRules.CellX(v, i);
                    var cy = BusJamRules.CellY(v, i);
                    var distance = BusJamWorldBuilder.CellWorldDistance(mJam, mLevel, cx, cy, world);
                    if (distance < best)
                    {
                        best = distance;
                        bestVid = vid;
                    }
                }
            }

            return bestVid;
        }

        /// <summary>点一辆车：先记快照，点成功再入撤销栈</summary>
        private void TapVehicle(int vid)
        {
            if (!mState.InLot[vid])
            {
                return;
            }

            HideHint();
            var snapshot = mState.Snapshot();
            var spot = mState.FreeSpot();
            var ready = mState.Tick;
            if (spot >= 0 && mState.FirstBlocker(vid) == -1)
            {
                var path = BusJamWorldBuilder.ExitPath(mLevel, mJam, vid, spot);
                ready = mState.Tick + Mathf.CeilToInt((path.Length / DriveSpeed + 0.3f) * BusJamConst.TickRate) + 1;
            }

            var result = mState.Tap(vid, ready);
            if (!result.Ok)
            {
                if (result.Reason == "blocked")
                {
                    var vis = mVehicles[vid];
                    if (vis != null)
                    {
                        vis.BumpAt = mNow;
                    }

                    BusJamAudio.Play(BusJamSfx.Honk);
                }
                else if (result.Reason == "full")
                {
                    mEntry.Toast("8 个月台都占满了");
                    BusJamAudio.Play(BusJamSfx.Honk);
                }

                return;
            }

            mUndo.Add(snapshot);
            if (mUndo.Count > 300)
            {
                mUndo.RemoveAt(0);
            }

            ProcessEvents(result.Events);
            UpdateReveals(true);
            mStuckTicks = 0;
            HideStuck();
            UpdateHud(true);
        }

        private void UpdateReveals(bool animated)
        {
            var grid = BusJamRules.BuildGrid(mLevel, mState.InLot);
            for (var vid = 0; vid < mLevel.Vehicles.Length; vid++)
            {
                var v = mLevel.Vehicles[vid];
                if (!v.Mystery || mRevealed[vid])
                {
                    continue;
                }

                if (!mState.InLot[vid] || BusJamRules.FirstBlocker(mLevel, mState.InLot, vid, grid) == -1)
                {
                    mRevealed[vid] = true;
                    if (animated)
                    {
                        BusJamAudio.Play(BusJamSfx.Reveal);
                    }
                }
            }
        }

        private void DoUndo()
        {
            if (mUndo.Count == 0)
            {
                mEntry.Toast("没有可以撤销的");
                return;
            }

            var snapshot = mUndo[mUndo.Count - 1];
            mUndo.RemoveAt(mUndo.Count - 1);
            mState.Restore(snapshot);
            mState.Undos++;
            HideWin();
            HideStuck();
            SyncVisuals();
            UpdateReveals(false);
            UpdateHud(true);
        }

        private void DoShuffle()
        {
            if (mState.IsWon())
            {
                return;
            }

            mUndo.Add(mState.Snapshot());
            if (mUndo.Count > 300)
            {
                mUndo.RemoveAt(0);
            }

            var ok = BusJamBoosters.Shuffle(mState, (uint)Random.Range(1, int.MaxValue));
            BusJamAudio.Play(BusJamSfx.Shuffle);
            SyncVisuals();
            UpdateReveals(false);
            HideStuck();
            HideWin();
            UpdateHud(true);
            mEntry.Toast(ok ? "分好了" : "已重分拣");
        }

        private void DoSort()
        {
            if (!BusJamBoosters.CanSort(mState))
            {
                mEntry.Toast("传送带上还没有能装上这些车的包裹");
                return;
            }

            mUndo.Add(mState.Snapshot());
            if (mUndo.Count > 300)
            {
                mUndo.RemoveAt(0);
            }

            BusJamBoosters.SortQueue(mState);
            BusJamAudio.Play(BusJamSfx.Shuffle);
            SyncVisuals();
            HideStuck();
            HideWin();
            UpdateHud(true);
            mEntry.Toast("能装车的包裹已经排到前面");
        }

        private void UpdateHud(bool force)
        {
            if (mLevelText == null)
            {
                return;
            }

            var buses = 0;
            for (var i = 0; i < mState.InLot.Length; i++)
            {
                if (mState.InLot[i])
                {
                    buses++;
                }
            }

            var riders = mState.Waiting();
            if (force || buses != mLastBuses)
            {
                mLastBuses = buses;
                mLevelText.text = "第 " + mLevel.Number + " 关";
                mSubText.text = buses + " 辆货车 · " + riders + " 个包裹";
            }

            if (force || riders != mLastRiders)
            {
                mLastRiders = riders;
                mSubText.text = buses + " 辆货车 · " + riders + " 个包裹";
            }

            if (mUndoButton != null)
            {
                mUndoButton.interactable = mUndo.Count > 0;
            }

            UpdateBadges();
        }

        private void UpdateBadges()
        {
            for (var k = 0; k < BusJamConst.Spots; k++)
            {
                var p = mState.Parked[k];
                var show = p != null && !p.Full;
                var badge = mBadgeImages[k];
                if (show)
                {
                    var colorIndex = mState.Colors[p.Vid];
                    var remain = mState.SeatsOf(p.Vid) - p.Filled;
                    if (mBadgeRemain[k] != remain || mBadgeColor[k] != colorIndex)
                    {
                        mBadgeRemain[k] = remain;
                        mBadgeColor[k] = colorIndex;
                        var color = BusJamUi.Palette(colorIndex);
                        badge.color = color;
                        mBadgeTexts[k].text = remain.ToString();
                        mBadgeTexts[k].color = Luminance(color) > 0.62f
                            ? new Color(0.11f, 0.13f, 0.16f)
                            : Color.white;
                    }

                    var world = new Vector3(BusJamConst.SpotX(k), 0.2f, BusJamConst.SpotFarZ + 0.15f);
                    if (mDepot != null && mDepot.BoardCamera != null)
                    {
                        var screen = mDepot.BoardCamera.WorldToScreenPoint(world);
                        var parent = badge.rectTransform.parent as RectTransform;
                        if (parent != null &&
                            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, null, out var local))
                        {
                            badge.rectTransform.anchoredPosition = local;
                        }
                    }

                    if (!badge.gameObject.activeSelf)
                    {
                        badge.gameObject.SetActive(true);
                    }
                }
                else if (badge.gameObject.activeSelf)
                {
                    badge.gameObject.SetActive(false);
                    mBadgeRemain[k] = -1;
                    mBadgeColor[k] = -1;
                }
            }
        }

        private static float Luminance(Color color)
        {
            return 0.2126f * color.r + 0.7152f * color.g + 0.0722f * color.b;
        }

        private void ShowStuck()
        {
            if (mStuckPanel == null || mWinShown)
            {
                return;
            }

            mStuckPanel.SetActive(true);
            BusJamAudio.Play(BusJamSfx.Stuck);
        }

        private void HideStuck()
        {
            if (mStuckPanel != null)
            {
                mStuckPanel.SetActive(false);
            }
        }

        private void CheckWin()
        {
            if (mEnded || mWinShown || !mState.IsWon())
            {
                return;
            }

            if (AnyBusy())
            {
                return;
            }

            if (mWinAt < 0f)
            {
                mWinAt = mNow;
                return;
            }

            if (mNow - mWinAt < 0.45f)
            {
                return;
            }

            ShowWin();
        }

        /// <summary>还有车在开、还有人在走就先不弹通关</summary>
        private bool AnyBusy()
        {
            for (var i = 0; i < mVehicles.Length; i++)
            {
                var vis = mVehicles[i];
                if (vis != null && (vis.Mode == VehicleMode.Drive || vis.Mode == VehicleMode.Depart))
                {
                    return true;
                }
            }

            return mWalkers.Count > 0;
        }

        private void ShowWin()
        {
            mWinShown = true;
            mEnded = true;
            HideStuck();

            var stars = mState.Boosters == 0 ? 3 : mState.Boosters <= 2 ? 2 : 1;
            mWinStars.text = stars == 3 ? "***" : stars == 2 ? "**-" : "*--";
            mWinText.text = "发出了 " + mState.Moves + " 辆货车 · " +
                            (mState.Boosters > 0 ? "用了 " + mState.Boosters + " 个道具" : "没用道具")
                            + (stars < 3 ? "\n不用重分拣和优先，可以拿 3 星" : string.Empty);
            mWinNext.gameObject.SetActive(mEntry.HasNextLevel());
            mWinPanel.SetActive(true);
            BusJamAudio.Play(BusJamSfx.Win);
            mEntry.MarkWin(LevelIndex, stars);
        }

        private void HideWin()
        {
            if (mWinPanel != null)
            {
                mWinPanel.SetActive(false);
            }

            mWinShown = false;
            mEnded = false;
            mWinAt = -1f;
        }
    }
}
