//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-04
// Desc: 球堆玩法的主界面，全部用 uGUI 代码搭
//---

using System.Collections;
using System.Collections.Generic;
using SeeWho.Common;
using SeeWho.Common.Balls;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SeeWho.Client
{
    /// <summary>
    /// 游戏主界面：上面是堆满彩球的坑，下面是四列等着发车的巴士。
    /// 点每列最前面那辆车，它会把同色的球吸走，上面的球往下落。
    /// 美术取自小游戏缓存：背景、小人精灵、配色都按原作来。
    /// </summary>
    public sealed class GameView : MonoBehaviour
    {
        /// <summary>
        /// 小人颜色表，取的是缓存精灵里的鲜艳色
        /// </summary>
        private static readonly Color[] Palette =
        {
            new Color(0.967f, 0.393f, 0.019f),
            new Color(0.960f, 0.764f, 0.013f),
            new Color(0.398f, 0.791f, 0.197f),
            new Color(0.042f, 0.720f, 0.872f),
            new Color(0.011f, 0.427f, 0.947f),
            new Color(0.925f, 0.269f, 0.855f),
            new Color(0.899f, 0.208f, 0.246f),
            new Color(0.624f, 0.615f, 0.877f),
            new Color(0.451f, 0.271f, 0.180f),
        };

        /// <summary>
        /// 颜色编号到精灵编号的映射，挑的都是鲜艳的那几个
        /// </summary>
        private static readonly int[] SpriteMap = { 10, 17, 6, 4, 1, 11, 14, 9, 2 };

        private static readonly Color TextColor = new Color(0.96f, 0.97f, 0.99f);
        private static readonly Color WeakText = new Color(0.96f, 0.97f, 0.99f, 0.7f);
        private static readonly Color SandColor = new Color(0.96f, 0.84f, 0.62f);
        private static readonly Color GrassColor = new Color(0.42f, 0.74f, 0.25f);
        private static readonly Color WaterColor = new Color(0.62f, 0.83f, 0.92f, 0.5f);
        private static readonly Color ButtonColor = new Color(0.24f, 0.70f, 0.45f);
        private static readonly Color ButtonGray = new Color(0.25f, 0.28f, 0.34f, 0.9f);

        /// <summary>车位区节点在屏幕上的底边高度</summary>
        private const float BusRootBottom = 250f;

        /// <summary>车位上两辆车的纵向间距。最前面那辆排在最上面，紧挨着跑道</summary>
        private const float BusSpacing = 148f;

        /// <summary>车位上车身高度。车头朝上，对着跑道</summary>
        private const float BusHeight = 150f;

        /// <summary>车位区高度，三辆车加上缝，顶上留给 0/6 的牌子</summary>
        private const float BusAreaHeight = 470f;

        /// <summary>循环跑道外沿尺寸（画布坐标）</summary>
        private const float LoopWidthWide = 1010f;
        private const float LoopWidthMid = 880f;
        private const float LoopWidthNarrow = 740f;
        private const float LoopHeight = 230f;

        /// <summary>循环跑道外沿的顶部高度（画布坐标）。由球坑下沿算出来，不能写死</summary>
        private float mLoopTopCanvas = 1028f;

        /// <summary>路宽</summary>
        private const float RoadBand = 110f;

        /// <summary>车沿跑道开的速度（像素/秒）</summary>
        private const float RoadSpeed = 540f;

        /// <summary>盘面没铺满时的兜底高度</summary>
        private const float BoardHeightFallback = 780f;

        /// <summary>最多能拉几格以外的人</summary>
        private const float ReachCells = 3f;

        /// <summary>两次拉人的间隔</summary>
        private const float PickInterval = 0.05f;

        /// <summary>跑道上最多同时跑几辆车</summary>
        private const int MaxRoadBuses = 6;

        /// <summary>一共几关（和关卡包里的 1001–3000 对应）</summary>
        private const int MaxLevels = 2000;

        /// <summary>选关页一页显示多少关</summary>
        private const int SelectPerPage = 50;

        /// <summary>
        /// 跑道上一辆车：位置、剩余容量、这一圈拉了几个
        /// </summary>
        private sealed class RoadBus
        {
            public RectTransform Rect;
            public CanvasGroup Group;
            public Text Label;
            public int Color;
            public int Remaining;
            public float Distance;
            public float LapDistance;
            public int LapPicks;
            public bool Stalled;
            public float PickTimer;
            public bool Rising;
            public float RiseT;
            public Vector2 RiseFrom;
            public Vector2 RiseTo;
            public bool Exiting;
            public bool Full;
            public bool AtLight;
            public float LightWait;
            public float ExitT;
            public Vector2 ExitFrom;
            public Vector2 ExitTo;
            public float Angle;
            public float LaneOffset;
        }

        private Font mFont;
        private Sprite[] mPeople = new Sprite[0];
        private Sprite mCircleSprite;
        private Sprite mRoundSprite;
        private Sprite mSmallRoundSprite;
        private Sprite mBusSprite;
        private Sprite mBgSprite;
        private Sprite mHomeBgSprite;
        private Sprite mHomeBusSprite;
        private Sprite[] mPitMaps = new Sprite[0];

        /// <summary>
        /// 一张原作轨道图：皮肤是 bgStyle，跑道号是 road id
        /// </summary>
        private struct RoadArt
        {
            public int Skin;
            public int RoadId;
            public Sprite Sprite;
        }

        /// <summary>
        /// 缓存里下到了整张图的轨道。碎片（路肩、弯道块）对不上整条路，不放进来
        /// </summary>
        private RoadArt[] mRoadArt = new RoadArt[0];

        private BallLevel mLevel;
        private BallGame mGame;
        private int mNumber = 1;

        private RectTransform mBoardRoot;
        private RectTransform mBusRoot;
        private Text mTitleText;
        private Text mRemainText;
        private Text mToastText;

        private GameObject mOverlay;
        private Text mOverlayTitle;
        private Text mOverlayBody;
        private Button mOverlayButton;
        private Text mOverlayButtonLabel;

        private GameObject mHome;
        private Text mHomeLevelText;
        private Text mHomeButtonLabel;
        private RectTransform mRoot;
        private Text mRoadBadgeText;
        private int mStartLevel = 1;
        private Energy mEnergy;
        private Text mEnergyText;
        private float mEnergyTick;
        private int mEnergyShown = -1;
        private Wallet mWallet;
        private Text mCoinText;
        private GameObject mSelect;
        private RectTransform mSelectGrid;
        private Text mSelectPageText;
        private Text mSelectCoinText;
        private int mSelectPage;
        private bool mAwarded;
        private Button mTopSelect;
        private Button mExit;
        private bool mPaused;

        private float mToastTimer;
        private float mCellSize = 60f;
        private Vector2 mBoardOrigin;
        private float mBoardCenterCanvasY;
        private Vector2 mRoadMouthA;
        private Vector2 mRoadMouthB;
        private bool[] mReachMask = new bool[0];

        /// <summary>
        /// 每个能站人的格子最近的路面格。进关时算一次，拉人时只查这一格。
        /// </summary>
        private int[] mNearRoad = new int[0];

        /// <summary>
        /// 路面格下标，和 mNearRoad 一起在进关时填，避免每次拉人再扫整张盘
        /// </summary>
        private readonly List<int> mRoadIndex = new List<int>();
        private float mExitDistance;
        private float mLightGreenTimer;
        private Image mLightRed;
        private Image mLightYellow;
        private Image mLightGreen;
        private RectTransform mBarrierArm;
        private float mBarrierAngle;
        private float mStopDistance;
        private List<GameObject>[] mColumnViews = new List<GameObject>[0];
        private List<int>[] mColumnYs = new List<int>[0];
        private List<int>[] mColumnColors = new List<int>[0];

        /// <summary>
        /// 同步一列时按离跑道从近到远排好的目标行，反复用，不每次分配
        /// </summary>
        private readonly List<int> mSyncTargets = new List<int>();

        /// <summary>
        /// 和 mSyncTargets 对齐的颜色
        /// </summary>
        private readonly List<int> mSyncColors = new List<int>();
        private readonly List<RectTransform> mSlides = new List<RectTransform>();
        private readonly List<Vector2> mSlideTargets = new List<Vector2>();
        private RectTransform mLoopRoot;
        private RectTransform mFlierRoot;
        private RectTransform mRoadBusRoot;
        private readonly List<Vector2> mLoopPath = new List<Vector2>();
        private readonly List<float> mLoopStops = new List<float>();
        private float mLoopLength;
        private Vector2 mLoopCenter;
        private float mLoopWidth = LoopWidthWide;
        private float mRingWidth;
        private Sprite mRingEdgeSprite;
        private Sprite mRingFillSprite;
        private bool mFailed;
        private List<GameObject>[] mBusCards = new List<GameObject>[0];
        private readonly List<RectTransform> mColumnHits = new List<RectTransform>();
        private readonly List<RoadBus> mRoadBuses = new List<RoadBus>();

        /// <summary>
        /// 加载资源并搭界面
        /// </summary>
        private void Awake()
        {
            LoadAssets();
            mEnergy = LoadEnergy();
            mEnergyShown = mEnergy.Value;
            mWallet = new Wallet(PlayerPrefs.GetInt("seewho.coins", 0));
            BuildUi();
        }

        /// <summary>
        /// 开一关
        /// </summary>
        /// <param name="number">第几关</param>
        public void StartGame(int number)
        {
            mNumber = number;
            mLevel = CreateLevel(number);
            mGame = BallGame.Create(mLevel);
            mFailed = false;
            mAwarded = false;

            SetLevelButtons(true);

            if (mHome != null)
            {
                mHome.SetActive(false);
            }

            Refresh();
        }

        /// <summary>
        /// 回到开始界面：背景 + 游戏名 + 开始按钮
        /// </summary>
        public void ShowHome()
        {
            mStartLevel = Mathf.Max(1, PlayerPrefs.GetInt("seewho.level", 1));

            if (mHome == null)
            {
                BuildHome(mRoot);
            }

            CloseSelect();
            mGame = null;
            mLevel = null;
            mFailed = false;

            UiKit.Clear(mBoardRoot);
            UiKit.Clear(mBusRoot);
            UiKit.Clear(mLoopRoot);
            UiKit.Clear(mFlierRoot);
            UiKit.Clear(mRoadBusRoot);
            mColumnHits.Clear();
            mRoadBuses.Clear();
            mSlides.Clear();
            mLightRed = null;
            mLightYellow = null;
            mLightGreen = null;
            mBarrierArm = null;
            mLightGreenTimer = 0f;

            mTitleText.text = string.Empty;
            mTitleText.fontSize = 52;
            mRemainText.text = string.Empty;

            mHomeButtonLabel.text = "第 " + mStartLevel + " 关";
            mHomeLevelText.text = mStartLevel > 1 ? "继续上次的进度" : "点一下开始游戏";
            mHome.SetActive(true);
            mOverlay.SetActive(false);
            SetLevelButtons(false);
        }

        /// <summary>
        /// 预览工具用：按“吸得最多”的贪心走几步
        /// </summary>
        /// <param name="steps">步数</param>
        public void DebugAutoPlay(int steps)
        {
            for (var i = 0; i < steps && mGame != null && !mGame.IsWin; i++)
            {
                var best = BestColumn();
                if (best < 0)
                {
                    return;
                }

                mGame.Dispatch(best);
            }

            Refresh();
        }

        /// <summary>
        /// 预览工具用：发一辆车并直接把它摆到跑道上的指定弧长处（跳过上升动画）
        /// </summary>
        /// <param name="column">列</param>
        /// <param name="distance">弧长（像素）</param>
        public void DebugPlaceRoadBus(int column, float distance)
        {
            if (mGame == null || mLevel == null)
            {
                return;
            }

            Dispatch(column, false);
            if (mRoadBuses.Count == 0)
            {
                return;
            }

            var bus = mRoadBuses[mRoadBuses.Count - 1];
            bus.Rising = false;
            bus.Distance = mLoopLength > 0f ? Mathf.Repeat(distance, mLoopLength) : 0f;
            bus.LapDistance = 0f;
            bus.Angle = PathAngle(bus.Distance);
            ApplyBusRotation(bus);
            if (bus.Rect != null)
            {
                bus.Rect.anchoredPosition = BusPoint(bus);
            }
        }

        /// <summary>
        /// 预览工具用：在出口摆一辆拉满的车，顺便把灯打绿
        /// </summary>
        public void DebugPlaceFullBusAtLight()
        {
            if (mGame == null || mLevel == null || mExitDistance <= 0f)
            {
                return;
            }

            Dispatch(0, false);
            if (mRoadBuses.Count == 0)
            {
                return;
            }

            var bus = mRoadBuses[mRoadBuses.Count - 1];
            bus.Rising = false;
            bus.Distance = mStopDistance;
            bus.Remaining = 0;
            bus.Full = true;
            bus.AtLight = true;
            bus.LightWait = 0.5f;
            bus.Angle = PathAngle(bus.Distance);
            ApplyBusRotation(bus);
            if (bus.Rect != null)
            {
                bus.Rect.anchoredPosition = BusPoint(bus);
            }

            if (bus.Label != null)
            {
                bus.Label.text = "0";
            }

            SetTrafficLight(true);
            mBarrierAngle = -80f;
            if (mBarrierArm != null)
            {
                mBarrierArm.localEulerAngles = new Vector3(0f, 0f, mBarrierAngle);
            }
        }

        /// <summary>
        /// 离线自检用：这一局通关了吗
        /// </summary>
        public bool DebugIsWin => mGame != null && mGame.IsWin;

        /// <summary>
        /// 离线自检用：盘面上还剩几个人
        /// </summary>
        public int DebugRemaining => mGame != null ? mGame.Remaining() : 0;

        /// <summary>
        /// 离线自检用：还没拉完的容量（车位 + 未发 + 跑道上剩余）——应该永远等于盘面人数
        /// </summary>
        public int DebugCapacityLeft
        {
            get
            {
                if (mGame == null || mLevel == null)
                {
                    return 0;
                }

                var total = 0;
                for (var column = 0; column < mLevel.Columns; column++)
                {
                    var stack = mGame.Stacks[column];
                    for (var i = 0; i < stack.Count; i++)
                    {
                        total += stack[i].Capacity;
                    }
                }

                for (var i = mGame.DeckIndex; i < mLevel.Deck.Length; i++)
                {
                    total += mLevel.Deck[i].Capacity;
                }

                for (var i = 0; i < mRoadBuses.Count; i++)
                {
                    total += mRoadBuses[i].Remaining;
                }

                return total;
            }
        }

        /// <summary>
        /// 离线自检用：停车位上还停着几辆车（含还没补进车位的）
        /// </summary>
        public int DebugParkedBuses
        {
            get
            {
                if (mGame == null)
                {
                    return 0;
                }

                var count = mGame.Level.Deck.Length - mGame.DeckIndex;
                for (var i = 0; i < mGame.Stacks.Length; i++)
                {
                    count += mGame.Stacks[i].Count;
                }

                return count;
            }
        }

        /// <summary>
        /// 离线自检用：已经发了几辆车
        /// </summary>
        public int DebugDispatched => mGame != null ? mGame.Dispatched : 0;

        /// <summary>
        /// 离线自检用：这一局是不是已经判卡死了
        /// </summary>
        public bool DebugFailed => mFailed;

        /// <summary>
        /// 离线自检用：按提示的启发式挑一列（尽量发拉得到人的颜色）
        /// </summary>
        /// <returns>列号，没得发返回 -1</returns>
        public int DebugHintColumn()
        {
            return mGame != null ? BestColumn() : -1;
        }

        /// <summary>
        /// 离线自检用：还有没有能发的车
        /// </summary>
        /// <param name="column">列</param>
        /// <returns>有返回 true</returns>
        public bool DebugHasBus(int column)
        {
            return mGame != null && mGame.Front(column).HasValue;
        }

        /// <summary>
        /// 离线自检用：发一列车
        /// </summary>
        /// <param name="column">列</param>
        public void DebugDispatch(int column)
        {
            Dispatch(column, false);
        }

        /// <summary>
        /// 离线自检用：按固定步长把跑道上的车推进一段时间，不依赖 Update
        /// </summary>
        /// <param name="seconds">推进多少秒</param>
        public void DebugStepGame(float seconds)
        {
            const float step = 0.05f;
            for (var t = 0f; t < seconds; t += step)
            {
                UpdateRoadBuses(step);
                if (mGame != null && mGame.IsWin)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// 每帧处理提示淡出和点车。点车用屏幕矩形判定，不走 Button，避免射线被挡住时点不动
        /// </summary>
        private void Update()
        {
            if (mPaused)
            {
                return;
            }

            if (mToastTimer > 0f)
            {
                mToastTimer -= Time.deltaTime;
                var color = mToastText.color;
                color.a = Mathf.Clamp01(mToastTimer / 0.5f);
                mToastText.color = color;
            }

            // 体力每秒刷一次倒计时；Home 界面也照常回复
            mEnergyTick -= Time.deltaTime;
            if (mEnergyTick <= 0f)
            {
                mEnergyTick = 1f;
                mEnergy?.Refresh(Now);
                UpdateEnergyText();
            }

            UpdateSlides();
            UpdateRoadBuses(Time.deltaTime);

            if (mGame == null)
            {
                return;
            }

            // 通关 / 卡死：浮层只弹一次
            if (mGame.IsWin || mFailed || (mGame.IsStuck && mRoadBuses.Count == 0))
            {
                if (mOverlay != null && !mOverlay.activeSelf)
                {
                    Refresh();
                }

                return;
            }

            if (mOverlay != null && mOverlay.activeSelf)
            {
                return;
            }

            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }

            var pointer = (Vector2)Input.mousePosition;
            for (var column = 0; column < mColumnHits.Count; column++)
            {
                if (mColumnHits[column] != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(mColumnHits[column], pointer, null))
                {
                    Debug.Log("发车：第 " + (column + 1) + " 列");
                    Dispatch(column, false);
                    return;
                }
            }
        }

        /// <summary>
        /// 补位 / 掉下来的人每帧缓动到目标位置
        /// </summary>
        private void UpdateSlides()
        {
            for (var i = mSlides.Count - 1; i >= 0; i--)
            {
                var rect = mSlides[i];
                if (rect == null || rect.parent != mBoardRoot)
                {
                    mSlides.RemoveAt(i);
                    mSlideTargets.RemoveAt(i);
                    continue;
                }

                var target = mSlideTargets[i];
                var next = Vector2.Lerp(rect.anchoredPosition, target, Mathf.Clamp01(Time.deltaTime * 16f));
                if ((next - target).sqrMagnitude < 1f)
                {
                    rect.anchoredPosition = target;
                    mSlides.RemoveAt(i);
                    mSlideTargets.RemoveAt(i);
                    continue;
                }

                rect.anchoredPosition = next;
            }
        }

        /// <summary>
        /// 读字体和图片
        /// </summary>
        private void LoadAssets()
        {
            mFont = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            if (mFont == null)
            {
                mFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            mCircleSprite = LoadSprite("SeeWho/UI/circle");
            mRoundSprite = UiKit.CreateRoundedSprite(96, 24);
            mSmallRoundSprite = UiKit.CreateRoundedSprite(32, 9);
            mBusSprite = UiKit.CreateRoundedSprite(64, 6);
            mBgSprite = LoadSprite("SeeWho/Art/bg_level");
            mHomeBgSprite = LoadSprite("SeeWho/Art/bg_home");
            mHomeBusSprite = LoadSprite("SeeWho/Art/bus_home");

            var maps = new System.Collections.Generic.List<Sprite>();
            for (var i = 0; i < 12; i++)
            {
                var sprite = LoadSprite("SeeWho/Art/pitmap_" + i.ToString("00"));
                if (sprite == null)
                {
                    break;
                }

                maps.Add(sprite);
            }

            mPitMaps = maps.ToArray();
            mRoadArt = new[]
            {
                LoadRoad(1, 2),
                LoadRoad(1, 4),
                LoadRoad(1, 5),
                LoadRoad(1, 22),
                LoadRoad(3, 5),
                LoadRoad(3, 7),
                LoadRoad(4, 5),
            };

            mPeople = new Sprite[18];
            for (var i = 0; i < mPeople.Length; i++)
            {
                mPeople[i] = LoadSprite("SeeWho/Art/People/person_" + i.ToString("00"));
            }
        }

        /// <summary>
        /// 读一张图
        /// </summary>
        private static Sprite LoadSprite(string path)
        {
            var sprite = Resources.Load<Sprite>(path);
            if (sprite != null)
            {
                return sprite;
            }

            var texture = Resources.Load<Texture2D>(path);
            if (texture == null)
            {
                return null;
            }

            return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>
        /// 搭界面骨架
        /// </summary>
        private void BuildUi()
        {
            EnsureEventSystem();

            var canvasGo = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);

            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var root = (RectTransform)canvasGo.transform;
            mRoot = root;

            var background = UiKit.CreateImage(root, "Background", mBgSprite, Color.white);
            UiKit.Stretch(background.rectTransform);
            if (mBgSprite == null)
            {
                background.color = new Color(0.55f, 0.78f, 0.94f);
            }

            // 标题压在背景的蓝色木牌上
            mTitleText = UiKit.CreateText(root, "Title", "第 1 关", 52, TextColor, TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mTitleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -105f), new Vector2(520f, 90f));

            mRemainText = UiKit.CreateText(root, "Remain", "剩余 0", 34, new Color(0.28f, 0.22f, 0.12f, 0.85f),
                TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mRemainText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -200f), new Vector2(600f, 60f));

            mBoardRoot = UiKit.CreateNode(root, "Board");
            UiKit.Place(mBoardRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -260f), new Vector2(1040f, 780f));

            // 上路车辆数：N/6
            var badge = UiKit.CreateImage(root, "RoadBadge", mRoundSprite, new Color(1f, 0.86f, 0.48f, 1f));
            UiKit.Place(badge.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-30f, 745f), new Vector2(260f, 62f));

            mRoadBadgeText = UiKit.CreateText(badge.transform, "Label", "0/6", 34,
                new Color(0.35f, 0.22f, 0.10f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Stretch(mRoadBadgeText.rectTransform);

            var plus = UiKit.CreateButton(root, "Plus", "+", 40, new Color(0.36f, 0.76f, 0.20f, 1f),
                mRoundSprite, TextColor, mFont, OnPlusClicked);
            UiKit.Place(plus.transform as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(140f, 745f), new Vector2(64f, 64f));

            mBusRoot = UiKit.CreateNode(root, "Buses");
            UiKit.Place(mBusRoot, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, BusRootBottom), new Vector2(1060f, BusAreaHeight));

            // 循环跑道、飞行的小人、路上的车，三层依次盖在球坑上面
            mLoopRoot = UiKit.CreateNode(root, "Loop");
            UiKit.Stretch(mLoopRoot);

            mFlierRoot = UiKit.CreateNode(root, "Fliers");
            UiKit.Stretch(mFlierRoot);

            mRoadBusRoot = UiKit.CreateNode(root, "RoadBus");
            UiKit.Stretch(mRoadBusRoot);

            var hintButton = UiKit.CreateButton(root, "Hint", "提示", 40, new Color(0.28f, 0.66f, 0.36f, 1f),
                mRoundSprite, TextColor, mFont, OnHintClicked);
            UiKit.Place(hintButton.transform as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-160f, 95f), new Vector2(240f, 96f));

            var restartButton = UiKit.CreateButton(root, "Restart", "重开", 40, new Color(0.55f, 0.40f, 0.22f, 1f),
                mRoundSprite, TextColor, mFont, OnRestartClicked);
            UiKit.Place(restartButton.transform as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(160f, 95f), new Vector2(240f, 96f));

            BuildOverlay(root);
            BuildHome(root);
            BuildEnergy(root);
            BuildCoins(root);
            BuildTopSelect(root);
            BuildExit(root);

            // 提示放在最后：主页和浮层显示的时候也能看见
            mToastText = UiKit.CreateText(root, "Toast", string.Empty, 38, new Color(1f, 0.95f, 0.6f, 0f),
                TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mToastText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 60f), new Vector2(900f, 80f));
        }

        /// <summary>
        /// 左上角体力：显示当前体力 / 下一点倒计时，点一下当看广告补满
        /// </summary>
        /// <param name="root">画布根</param>
        private void BuildEnergy(RectTransform root)
        {
            var pill = UiKit.CreateButton(root, "Energy", "体力 " + Energy.Max + "/" + Energy.Max, 28,
                new Color(0.12f, 0.20f, 0.32f, 0.82f), mRoundSprite, TextColor, mFont, OnEnergyClicked);
            UiKit.Place(pill.transform as RectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -168f), new Vector2(300f, 64f));
            mEnergyText = pill.GetComponentInChildren<Text>();

            UpdateEnergyText();
        }

        /// <summary>
        /// 右上角金币：显示余额，点一下当看广告 +50
        /// </summary>
        /// <param name="root">画布根</param>
        private void BuildCoins(RectTransform root)
        {
            var pill = UiKit.CreateButton(root, "Coins", "金币 " + mWallet.Coins, 28,
                new Color(0.12f, 0.20f, 0.32f, 0.82f), mRoundSprite, TextColor, mFont, OnCoinClicked);
            UiKit.Place(pill.transform as RectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-20f, -168f), new Vector2(280f, 64f));
            mCoinText = pill.GetComponentInChildren<Text>();

            UpdateCoinText();
        }

        /// <summary>
        /// 左上角「选关」：游戏中随时打开选关页（打开时暂停）
        /// </summary>
        /// <param name="root">画布根</param>
        private void BuildTopSelect(RectTransform root)
        {
            mTopSelect = UiKit.CreateButton(root, "Select", "选关", 24,
                new Color(0.12f, 0.20f, 0.32f, 0.82f), mRoundSprite, TextColor, mFont, OnSelectClicked);
            UiKit.Place(mTopSelect.transform as RectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(20f, -80f), new Vector2(140f, 56f));
        }

        /// <summary>
        /// 右上角「退出」：离开这一局，回到本游戏主页。主页上已有返回总入口。
        /// </summary>
        /// <param name="root">画布根</param>
        private void BuildExit(RectTransform root)
        {
            mExit = UiKit.CreateButton(root, "Exit", "退出", 24,
                new Color(0.10f, 0.13f, 0.20f, 0.92f), mRoundSprite, TextColor, mFont, ShowHome);
            UiKit.Place(mExit.transform as RectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-20f, -80f), new Vector2(140f, 56f));
            mExit.gameObject.SetActive(false);
        }

        /// <summary>
        /// 选关和退出只在关卡里出现。
        /// </summary>
        /// <param name="playing">正在打一关</param>
        private void SetLevelButtons(bool playing)
        {
            if (mTopSelect != null)
            {
                mTopSelect.gameObject.SetActive(playing);
            }

            if (mExit != null)
            {
                mExit.gameObject.SetActive(playing);
            }
        }

        /// <summary>
        /// 画循环跑道：一个圆角环，球坑在它上面，车在环上绕圈。
        /// 顺手把跑道的中心线采样成折线，车的行驶位置就按这条线算。
        /// </summary>
        private void BuildLoop()
        {
            UiKit.Clear(mLoopRoot);

            var roadFill = new Color(0.74f, 0.90f, 0.98f, 1f);
            var roadEdge = new Color(0.40f, 0.72f, 0.88f, 1f);

            var centerY = mLoopTopCanvas - LoopHeight * 0.5f;
            mLoopCenter = new Vector2(0f, centerY - CanvasHeight * 0.5f);

            // 跑道宽度按关卡的 road id 分几种，至少让每关看起来不一样
            mLoopWidth = LoopWidthForRoad(mLevel.RoadId);

            if (mRingEdgeSprite == null || Mathf.Abs(mRingWidth - mLoopWidth) > 1f)
            {
                mRingWidth = mLoopWidth;
                mRingEdgeSprite = UiKit.CreateRingSprite((int)mLoopWidth, (int)LoopHeight, RoadBand,
                    LoopHeight * 0.5f);
                mRingFillSprite = UiKit.CreateRingSprite((int)mLoopWidth, (int)LoopHeight, RoadBand - 18f,
                    LoopHeight * 0.5f);
            }

            var edge = UiKit.CreateImage(mLoopRoot, "LoopEdge", mRingEdgeSprite, roadEdge);
            UiKit.Place(edge.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                mLoopCenter, new Vector2(mLoopWidth, LoopHeight));

            var fill = UiKit.CreateImage(mLoopRoot, "LoopFill", mRingFillSprite, roadFill);
            UiKit.Place(fill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                mLoopCenter, new Vector2(mLoopWidth, LoopHeight));

            // 中线采样 + 白色虚线
            BuildLoopPath();

            var dashStep = 110f;
            for (var s = 0f; s < mLoopLength; s += dashStep)
            {
                var dash = UiKit.CreateImage(mLoopRoot, "Dash" + Mathf.RoundToInt(s), mSmallRoundSprite,
                    new Color(1f, 1f, 1f, 0.9f));
                UiKit.Place(dash.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    PathPoint(s), new Vector2(20f, 40f));
            }
        }

        /// <summary>
        /// 按原作的 road id 给跑道分一档：原作 16 条环线形状不同，这里先按形态分宽/中/窄
        /// </summary>
        /// <param name="roadId">roadNCXHCfg 的 key</param>
        /// <returns>环线宽度</returns>
        private static float LoopWidthForRoad(int roadId)
        {
            switch (roadId)
            {
                case 8:
                case 9:
                case 13:
                    return LoopWidthNarrow;
                case 6:
                case 7:
                case 12:
                case 31:
                case 32:
                    return LoopWidthMid;
                default:
                    return LoopWidthWide;
            }
        }

        /// <summary>
        /// 把跑道的中心线采样成折线，算好每一段的累计长度
        /// </summary>
        private void BuildLoopPath()
        {
            mLoopPath.Clear();
            mLoopStops.Clear();
            mLoopLength = 0f;

            var hw = (mLoopWidth - RoadBand) * 0.5f;
            var hh = (LoopHeight - RoadBand) * 0.5f;
            var radius = hh;
            var straight = Mathf.Max(1f, hw - radius);
            const int arcSteps = 14;

            // 底边 → 右半圆 → 顶边 → 左半圆，顺时针
            SampleLine(new Vector2(-straight, -hh), new Vector2(straight, -hh));
            SampleArc(new Vector2(straight, 0f), radius, -90f, 90f, arcSteps);
            SampleLine(new Vector2(straight, hh), new Vector2(-straight, hh));
            SampleArc(new Vector2(-straight, 0f), radius, 90f, 270f, arcSteps);
        }

        /// <summary>
        /// 采样一段直线，加到跑道折线里
        /// </summary>
        private void SampleLine(Vector2 from, Vector2 to)
        {
            var length = Vector2.Distance(from, to);
            var steps = Mathf.Max(1, Mathf.RoundToInt(length / 24f));
            for (var i = 0; i < steps; i++)
            {
                var t = i / (float)steps;
                AppendPoint(mLoopCenter + Vector2.Lerp(from, to, t));
            }
        }

        /// <summary>
        /// 采样一段圆弧，加到跑道折线里
        /// </summary>
        private void SampleArc(Vector2 center, float radius, float fromDeg, float toDeg, int steps)
        {
            for (var i = 0; i < steps; i++)
            {
                var angle = Mathf.Lerp(fromDeg, toDeg, i / (float)steps) * Mathf.Deg2Rad;
                AppendPoint(mLoopCenter + center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }
        }

        /// <summary>
        /// 往折线里加一个点，并累计长度
        /// </summary>
        private void AppendPoint(Vector2 point)
        {
            if (mLoopPath.Count > 0)
            {
                mLoopLength += Vector2.Distance(mLoopPath[mLoopPath.Count - 1], point);
            }

            mLoopPath.Add(point);
            mLoopStops.Add(mLoopLength);
        }

        /// <summary>
        /// 按弧长取跑道上的点（自动绕回起点，所以是闭环）
        /// </summary>
        /// <param name="distance">弧长</param>
        /// <returns>跑道本地坐标</returns>
        private Vector2 PathPoint(float distance)
        {
            if (mLoopPath.Count == 0)
            {
                return Vector2.zero;
            }

            if (mLoopLength <= 0f)
            {
                return mLoopPath[0];
            }

            var d = Mathf.Repeat(distance, mLoopLength);
            for (var i = 1; i < mLoopPath.Count; i++)
            {
                if (mLoopStops[i] < d)
                {
                    continue;
                }

                var segment = mLoopStops[i] - mLoopStops[i - 1];
                var t = segment > 0f ? (d - mLoopStops[i - 1]) / segment : 0f;
                return Vector2.Lerp(mLoopPath[i - 1], mLoopPath[i], t);
            }

            return mLoopPath[mLoopPath.Count - 1];
        }

        /// <summary>
        /// 开始界面：照原作主页 —— 公交站背景 + 大巴士 + 底部绿色关卡按钮
        /// </summary>
        private void BuildHome(RectTransform root)
        {
            var home = UiKit.CreateNode(root, "Home");
            UiKit.Stretch(home);
            mHome = home.gameObject;

            var bg = UiKit.CreateImage(home, "Bg", mHomeBgSprite, Color.white);
            UiKit.Stretch(bg.rectTransform);
            if (mHomeBgSprite == null)
            {
                bg.color = new Color(0.55f, 0.82f, 0.96f);
            }

            var bus = UiKit.CreateImage(home, "Bus", mHomeBusSprite, Color.white);
            UiKit.Place(bus.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 150f), new Vector2(700f, 550f));
            bus.preserveAspect = true;

            var ring = UiKit.CreateImage(home, "StartRing", mRoundSprite, new Color(1f, 1f, 1f, 0.96f));
            UiKit.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -500f), new Vector2(660f, 178f));

            var start = UiKit.CreateButton(home, "Start", "第 1 关", 62, new Color(0.36f, 0.76f, 0.20f, 1f),
                mRoundSprite, TextColor, mFont, OnStartClicked);
            UiKit.Place(start.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -500f), new Vector2(640f, 158f));
            mHomeButtonLabel = start.GetComponentInChildren<Text>();

            mHomeLevelText = UiKit.CreateText(home, "Tip", "点一下开始游戏", 30,
                new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mHomeLevelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -640f), new Vector2(800f, 60f));

            var select = UiKit.CreateButton(home, "Select", "选关", 36, new Color(0.22f, 0.52f, 0.72f, 1f),
                mRoundSprite, TextColor, mFont, OnSelectClicked);
            UiKit.Place(select.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -745f), new Vector2(260f, 88f));

            var back = UiKit.CreateButton(home, "BackHub", "返回", 36, new Color(0.10f, 0.13f, 0.20f, 0.92f),
                mRoundSprite, TextColor, mFont, MyGame.HubEntry.OpenHub);
            UiKit.Place((RectTransform)back.transform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(120f, -80f), new Vector2(180f, 78f));
        }

        /// <summary>
        /// 开始 / 继续
        /// </summary>
        private void OnStartClicked()
        {
            if (!TryEnterLevel(mStartLevel))
            {
                return;
            }

            if (mHome != null)
            {
                mHome.SetActive(false);
            }

            StartGame(mStartLevel);
        }

        /// <summary>
        /// 打开选关页
        /// </summary>
        private void OnSelectClicked()
        {
            OpenSelect();
        }

        /// <summary>
        /// 打开选关页（默认停在上次玩的进度那一页）
        /// </summary>
        public void OpenSelect()
        {
            if (mSelect != null)
            {
                return;
            }

            mSelectPage = Mathf.Clamp((Mathf.Max(1, mStartLevel) - 1) / SelectPerPage, 0,
                (MaxLevels - 1) / SelectPerPage);
            mPaused = true;
            BuildSelect();
        }

        /// <summary>
        /// 搭选关页：一页 50 关（10×5），按进度解锁
        /// </summary>
        private void BuildSelect()
        {
            var node = UiKit.CreateNode(mRoot, "LevelSelect");
            UiKit.Stretch(node);
            mSelect = node.gameObject;
            mSelect.transform.SetAsLastSibling();

            var dim = UiKit.CreateImage(node, "Dim", null, new Color(0f, 0f, 0f, 0.62f));
            UiKit.Stretch(dim.rectTransform);
            dim.raycastTarget = true;
            var dimButton = dim.gameObject.AddComponent<Button>();
            dimButton.targetGraphic = dim;
            dimButton.onClick.AddListener(CloseSelect);

            var panel = UiKit.CreateImage(node, "Panel", mRoundSprite, SandColor);
            UiKit.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1000f, 1000f));
            panel.raycastTarget = true;

            var frame = UiKit.CreateImage(node, "Frame", mRoundSprite, GrassColor);
            UiKit.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1016f, 1016f));
            // dim(0) / frame(1) / panel(2)：框在面板下面，只露一圈边
            frame.transform.SetSiblingIndex(1);

            var title = UiKit.CreateText(panel.transform, "Title", "选择关卡", 56,
                new Color(0.35f, 0.22f, 0.10f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 430f), new Vector2(600f, 80f));

            mSelectCoinText = UiKit.CreateText(panel.transform, "Coins", "金币 " + mWallet.Coins, 28,
                new Color(0.42f, 0.30f, 0.16f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mSelectCoinText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 355f), new Vector2(400f, 50f));

            mSelectGrid = UiKit.CreateNode(panel.transform, "Grid");
            UiKit.Stretch(mSelectGrid);

            var prev = UiKit.CreateButton(panel.transform, "Prev", "上一页", 30, ButtonColor, mRoundSprite,
                TextColor, mFont, () => ChangeSelectPage(-1));
            UiKit.Place(prev.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-170f, -285f), new Vector2(150f, 70f));

            var next = UiKit.CreateButton(panel.transform, "Next", "下一页", 30, ButtonColor, mRoundSprite,
                TextColor, mFont, () => ChangeSelectPage(1));
            UiKit.Place(next.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(170f, -285f), new Vector2(150f, 70f));

            mSelectPageText = UiKit.CreateText(panel.transform, "Page", string.Empty, 28,
                new Color(0.42f, 0.30f, 0.16f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mSelectPageText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -285f), new Vector2(200f, 60f));

            var close = UiKit.CreateButton(panel.transform, "Close", "关闭", 30,
                new Color(0.42f, 0.36f, 0.30f, 1f), mRoundSprite, TextColor, mFont, CloseSelect);
            UiKit.Place(close.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -385f), new Vector2(200f, 70f));

            RebuildSelectGrid();
        }

        /// <summary>
        /// 重建当前页的 50 个关卡按钮：已通关绿色、能打黄色、没解锁灰色
        /// </summary>
        private void RebuildSelectGrid()
        {
            if (mSelectGrid == null)
            {
                return;
            }

            for (var i = mSelectGrid.childCount - 1; i >= 0; i--)
            {
                Kill(mSelectGrid.GetChild(i).gameObject);
            }

            var unlocked = Mathf.Max(1, mStartLevel);
            var first = mSelectPage * SelectPerPage + 1;

            for (var i = 0; i < SelectPerPage; i++)
            {
                var number = first + i;
                if (number > MaxLevels)
                {
                    break;
                }

                var cleared = PlayerPrefs.GetInt("seewho.cleared." + number, 0) == 1;
                var open = number <= unlocked;
                var color = !open
                    ? new Color(0.55f, 0.57f, 0.60f, 1f)
                    : cleared
                        ? new Color(0.36f, 0.70f, 0.30f, 1f)
                        : new Color(0.95f, 0.68f, 0.20f, 1f);

                var captured = number;
                var button = UiKit.CreateButton(mSelectGrid, "Level" + number, number.ToString(), 30, color,
                    mRoundSprite, TextColor, mFont, () => OnSelectLevel(captured));
                var column = i % 10;
                var row = i / 10;
                UiKit.Place(button.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-405f + column * 90f, 180f - row * 90f), new Vector2(82f, 82f));
                button.interactable = open;

                if (!open)
                {
                    var label = button.GetComponentInChildren<Text>();
                    if (label != null)
                    {
                        label.color = new Color(1f, 1f, 1f, 0.55f);
                    }
                }
            }

            if (mSelectPageText != null)
            {
                mSelectPageText.text = (mSelectPage + 1) + " / " +
                                       ((MaxLevels + SelectPerPage - 1) / SelectPerPage);
            }

            UpdateCoinText();
        }

        /// <summary>
        /// 选关页翻页
        /// </summary>
        /// <param name="delta">翻几页</param>
        private void ChangeSelectPage(int delta)
        {
            var pages = (MaxLevels + SelectPerPage - 1) / SelectPerPage;
            var page = Mathf.Clamp(mSelectPage + delta, 0, pages - 1);
            if (page == mSelectPage)
            {
                return;
            }

            mSelectPage = page;
            RebuildSelectGrid();
        }

        /// <summary>
        /// 选了一关：解锁的才让进，进去照样扣体力
        /// </summary>
        /// <param name="number">关号</param>
        private void OnSelectLevel(int number)
        {
            if (number < 1 || number > MaxLevels || number > mStartLevel)
            {
                return;
            }

            if (!TryEnterLevel(number))
            {
                return;
            }

            CloseSelect();
            if (mHome != null)
            {
                mHome.SetActive(false);
            }

            StartGame(number);
        }

        /// <summary>
        /// 关闭选关页
        /// </summary>
        public void CloseSelect()
        {
            if (mSelect == null)
            {
                return;
            }

            Kill(mSelect);
            mSelect = null;
            mSelectGrid = null;
            mSelectPageText = null;
            mSelectCoinText = null;
            mPaused = false;
        }

        /// <summary>
        /// 编辑模式下 Destroy 不生效，预览工具要用 DestroyImmediate
        /// </summary>
        /// <param name="go">要删的节点</param>
        private static void Kill(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(go);
            }
            else
            {
                Object.DestroyImmediate(go);
            }
        }

        /// <summary>
        /// 预览工具用：打开选关页
        /// </summary>
        public void DebugOpenSelect()
        {
            OpenSelect();
        }

        /// <summary>
        /// 通关 / 卡住的浮层
        /// </summary>
        private void BuildOverlay(RectTransform root)
        {
            var overlay = UiKit.CreateNode(root, "Overlay");
            UiKit.Stretch(overlay);
            mOverlay = overlay.gameObject;

            var dim = UiKit.CreateImage(overlay, "Dim", null, new Color(0f, 0f, 0f, 0.55f));
            UiKit.Stretch(dim.rectTransform);
            dim.raycastTarget = true;

            var panel = UiKit.CreateImage(overlay, "Panel", mRoundSprite, SandColor);
            UiKit.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(780f, 600f));

            var frame = UiKit.CreateImage(panel.transform, "Frame", mRoundSprite, GrassColor);
            UiKit.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(796f, 616f));
            frame.transform.SetAsFirstSibling();

            mOverlayTitle = UiKit.CreateText(panel.transform, "Title", "通关", 64,
                new Color(0.35f, 0.22f, 0.10f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mOverlayTitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 170f), new Vector2(700f, 110f));

            mOverlayBody = UiKit.CreateText(panel.transform, "Body", string.Empty, 40,
                new Color(0.42f, 0.30f, 0.16f, 1f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(mOverlayBody.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 50f), new Vector2(700f, 90f));

            mOverlayButton = UiKit.CreateButton(panel.transform, "Action", "下一关", 44, ButtonColor, mRoundSprite,
                TextColor, mFont, OnOverlayClicked);
            UiKit.Place(mOverlayButton.transform as RectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -170f), new Vector2(400f, 120f));
            mOverlayButtonLabel = mOverlayButton.GetComponentInChildren<Text>();

            mOverlay.SetActive(false);
        }

        /// <summary>
        /// 没有 EventSystem 就建一个
        /// </summary>
        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        /// <summary>
        /// 刷新整个界面
        /// </summary>
        private void Refresh()
        {
            if (mGame == null)
            {
                return;
            }

            mTitleText.text = "第 " + mNumber + " 关";
            mTitleText.fontSize = 52;
            mRemainText.text = "剩余 " + mGame.Remaining() + " 个";

            RefreshBoard();
            RefreshBuses();

            // 上一辆跑道的车和还在飞的小人清掉
            UiKit.Clear(mFlierRoot);
            UiKit.Clear(mRoadBusRoot);
            mRoadBuses.Clear();
            RefreshRoadBadge();

            if (mGame.IsWin)
            {
                var reward = AwardCoins();
                ShowOverlay("通关！",
                    "发了 " + mGame.Dispatched + " 辆车" + (reward > 0 ? "\n金币 +" + reward : string.Empty),
                    "下一关");
            }
            else if (mFailed)
            {
                ShowOverlay("卡住了", "跑道上 " + MaxRoadBuses + " 辆车都拉不到人", "重开");
            }
            else if (mGame.IsStuck && mRoadBuses.Count == 0)
            {
                ShowOverlay("卡住了", "没车了，还剩 " + mGame.Remaining() + " 个", "重开");
            }
            else
            {
                mOverlay.SetActive(false);
            }
        }

        /// <summary>
        /// 画球坑：外面一圈草绿边框，里面是沙地。有盘内跑道时，跑道也画在这里、垫在人下面
        /// </summary>
        private void RefreshBoard()
        {
            UiKit.Clear(mBoardRoot);

            var boardHeight = mBoardRoot.rect.height > 1f ? mBoardRoot.rect.height : BoardHeightFallback;
            // 盘内跑道铺满整个盘高（40x40 时一格大约 19px，人和人挨在一起）；老关卡沿用 600 的上限
            mCellSize = Mathf.Min(130f, 1000f / mLevel.Width,
                (mLevel.HasRoad ? boardHeight : 600f) / mLevel.Height);
            var width = mCellSize * mLevel.Width;
            var height = mCellSize * mLevel.Height;

            // 球坑贴着板子的顶边放
            var baseY = (boardHeight - (height + 32f)) * 0.5f;
            var origin = new Vector2(0f, baseY);
            mBoardOrigin = origin;

            // 球坑（绿框）下沿在画布上的高度。跑道要贴着这条边，所以必须现算，
            // 不能写死——屏幕一高，盘面是锚在顶上往下走的。
            var boardCenterCanvas = CanvasHeight + mBoardRoot.anchoredPosition.y -
                                    mBoardRoot.rect.height * 0.5f;
            mBoardCenterCanvasY = boardCenterCanvas;
            mLoopTopCanvas = boardCenterCanvas + origin.y - (height + 32f) * 0.5f;

            var frame = UiKit.CreateImage(mBoardRoot, "PitFrame", mRoundSprite, GrassColor);
            UiKit.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                origin, new Vector2(width + 32f, height + 32f));

            var mapSprite = mPitMaps.Length > 0 ? mPitMaps[Mathf.Abs(mNumber) % mPitMaps.Length] : null;
            var useMap = mapSprite != null && !mLevel.HasRoad;

            if (useMap)
            {
                // 原作盘面是 40x40 的点阵画，这里铺一张当底
                var map = UiKit.CreateImage(mBoardRoot, "PitMap", mapSprite, Color.white);
                UiKit.Place(map.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    origin, new Vector2(width + 16f, height + 16f));
            }
            else
            {
                // 盘内跑道关卡用干净的沙地：pixelMap 底图也是一格一个小人，
                // 铺在 20x20 上会让人以为空位上站满了人
                var sand = UiKit.CreateImage(mBoardRoot, "PitSand", mRoundSprite, SandColor);
                UiKit.Place(sand.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    origin, new Vector2(width + 16f, height + 16f));
            }

            if (mLevel.HasRoad)
            {
                // 有原作轨道图就铺在沙地上；没有的关卡仍用色块路面。车都沿 roadPath 开
                UiKit.Clear(mLoopRoot);
                if (!TryBuildRoadArt())
                {
                    BuildBoardRoad();
                }

                BuildRoadPath();
                BuildTrafficLight();
            }
            else
            {
                // 老关卡没有跑道数据，退回球坑下面那条圆角环
                BuildLoop();
            }

            BuildReachMask();

            mColumnViews = new List<GameObject>[mLevel.Width];
            mColumnYs = new List<int>[mLevel.Width];
            mColumnColors = new List<int>[mLevel.Width];
            mSlides.Clear();
            mSlideTargets.Clear();

            for (var x = 0; x < mLevel.Width; x++)
            {
                mColumnViews[x] = new List<GameObject>();
                mColumnYs[x] = new List<int>();
                mColumnColors[x] = new List<int>();

                for (var y = 0; y < mLevel.Height; y++)
                {
                    var color = mGame.Cells[mLevel.Index(x, y)];
                    if (color < 0)
                    {
                        continue;
                    }

                    mColumnViews[x].Add(CreatePerson(x, y, color, false));
                    mColumnYs[x].Add(y);
                    mColumnColors[x].Add(color);
                }
            }
        }

        /// <summary>
        /// 读一张轨道图。文件名是 track_皮肤_跑道号
        /// </summary>
        private static RoadArt LoadRoad(int skin, int roadId)
        {
            return new RoadArt
            {
                Skin = skin,
                RoadId = roadId,
                Sprite = LoadSprite("SeeWho/Art/Roads/track_" + skin + "_" + roadId),
            };
        }

        /// <summary>
        /// 按跑道号找轨道图。皮肤对上用那一张，对不上就用这条跑道已有的任意一套
        /// </summary>
        private Sprite FindRoadArt(int roadId, int skin)
        {
            Sprite fallback = null;
            for (var i = 0; i < mRoadArt.Length; i++)
            {
                if (mRoadArt[i].RoadId != roadId || mRoadArt[i].Sprite == null)
                {
                    continue;
                }

                if (mRoadArt[i].Skin == skin)
                {
                    return mRoadArt[i].Sprite;
                }

                if (fallback == null)
                {
                    fallback = mRoadArt[i].Sprite;
                }
            }

            return fallback;
        }

        /// <summary>
        /// 把原作轨道图铺满盘宽，底边贴着盘底，比例不变。
        /// 关卡里的路面格子是按同一种摆法从这张图采出来的，所以人洞和米色车道重合。
        /// 铺上了返回 true，调用方就不再画色块路面。
        /// </summary>
        private bool TryBuildRoadArt()
        {
            var sprite = FindRoadArt(mLevel.RoadId, mLevel.BgStyle);
            if (sprite == null || sprite.rect.width < 1f || sprite.rect.height < 1f)
            {
                return false;
            }

            var boardW = mCellSize * mLevel.Width;
            var boardH = mCellSize * mLevel.Height;
            var artW = boardW;
            var artH = artW * (sprite.rect.height / sprite.rect.width);
            var center = mBoardOrigin + new Vector2(0f, (artH - boardH) * 0.5f);
            var image = UiKit.CreateImage(mBoardRoot, "RoadArt", sprite, Color.white);
            UiKit.Place(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                center, new Vector2(artW, artH));
            return true;
        }

        /// <summary>
        /// 把盘内跑道铺成道路块：先铺一圈深色路肩，再铺浅色路面。
        /// 画在球坑底图之后、小人之前，所以人站在路两边，路上没人。
        /// </summary>
        private void BuildBoardRoad()
        {
            var roadFill = new Color(0.74f, 0.90f, 0.98f, 1f);
            var roadEdge = new Color(0.40f, 0.72f, 0.88f, 1f);
            var edgeSize = new Vector2(BoardPx(1.16f), BoardPx(1.16f));
            var fillSize = new Vector2(BoardPx(1.02f), BoardPx(1.02f));

            for (var pass = 0; pass < 2; pass++)
            {
                var color = pass == 0 ? roadEdge : roadFill;
                var size = pass == 0 ? edgeSize : fillSize;
                var prefix = pass == 0 ? "RoadEdge" : "Road";

                for (var y = 0; y < mLevel.Height; y++)
                {
                    for (var x = 0; x < mLevel.Width; x++)
                    {
                        if (!mLevel.IsRoad(x, y))
                        {
                            continue;
                        }

                        // 方块路面（不用圆角图，免得相邻块之间露出沙地的圆点）
                        var block = UiKit.CreateImage(mBoardRoot, prefix + x + "_" + y, null, color);
                        UiKit.Place(block.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                            BallPosition(x, y), size);
                    }
                }
            }
        }

        /// <summary>
        /// 提示用：标出“车在跑道上够得着”的格子（路面周围 3 格半）。
        /// 提示和自动打关都按这张图挑列，避免把车发到当前根本拉不到人的颜色上。
        /// </summary>
        private void BuildReachMask()
        {
            mReachMask = new bool[mLevel.CellCount];
            if (!mLevel.HasRoad)
            {
                BuildNearRoad();
                return;
            }

            // 3 格再加半格。12 会把正好 3.5 格的路肩剔掉（7×7=49）
            var reachCells = ReachCells + 0.5f;
            var radius = Mathf.CeilToInt(reachCells * BoardScale);
            var limit = reachCells * reachCells * BoardScale * BoardScale;
            for (var y = 0; y < mLevel.Height; y++)
            {
                for (var x = 0; x < mLevel.Width; x++)
                {
                    if (!mLevel.IsRoad(x, y))
                    {
                        continue;
                    }

                    for (var dy = -radius; dy <= radius; dy++)
                    {
                        for (var dx = -radius; dx <= radius; dx++)
                        {
                            if (dx * dx + dy * dy > limit)
                            {
                                continue;
                            }

                            var nx = x + dx;
                            var ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= mLevel.Width || ny >= mLevel.Height)
                            {
                                continue;
                            }

                            mReachMask[mLevel.Index(nx, ny)] = true;
                        }
                    }
                }
            }

            BuildNearRoad();
        }

        /// <summary>
        /// 每个能站人的格子记下离它最近的路面格。车走中心线，人贴着路肩，拉人时用这份换算。
        /// </summary>
        private void BuildNearRoad()
        {
            var count = mLevel.CellCount;
            if (mNearRoad.Length != count)
            {
                mNearRoad = new int[count];
            }

            for (var i = 0; i < count; i++)
            {
                mNearRoad[i] = -1;
            }

            mRoadIndex.Clear();
            if (!mLevel.HasRoad)
            {
                return;
            }

            var width = mLevel.Width;
            var height = mLevel.Height;
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (!mLevel.IsRoad(x, y))
                    {
                        continue;
                    }

                    var index = mLevel.Index(x, y);
                    mNearRoad[index] = index;
                    mRoadIndex.Add(index);
                }
            }

            var roads = mRoadIndex.Count;
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (!mLevel.CanStand(x, y))
                    {
                        continue;
                    }

                    var best = int.MaxValue;
                    var bestIndex = -1;
                    for (var i = 0; i < roads; i++)
                    {
                        var road = mRoadIndex[i];
                        var dx = road % width - x;
                        var dy = road / width - y;
                        var sqr = dx * dx + dy * dy;
                        if (sqr >= best)
                        {
                            continue;
                        }

                        best = sqr;
                        bestIndex = road;
                    }

                    mNearRoad[mLevel.Index(x, y)] = bestIndex;
                }
            }
        }

        /// <summary>
        /// 把关卡的跑道折线换成画布坐标，并把两端从盘底外面接起来，闭成一条环。
        /// 之后车的位置都按这条环的弧长算。
        /// </summary>
        private void BuildRoadPath()
        {
            mLoopPath.Clear();
            mLoopStops.Clear();
            mLoopLength = 0f;

            var raw = new List<Vector2>(mLevel.RoadPath.Length + 3);
            for (var i = 0; i < mLevel.RoadPath.Length; i++)
            {
                var point = mLevel.RoadPath[i];
                raw.Add(RoadLocal(point.X, point.Y));
            }

            mRoadMouthA = raw[0];
            mRoadMouthB = raw[raw.Count - 1];

            // 两端都在盘底：从出口绕到入口，接成闭环（这一段画在盘面下面）
            var bottom = Mathf.Min(mRoadMouthA.y, mRoadMouthB.y) - BoardPx(1.2f);
            raw.Add(new Vector2(mRoadMouthB.x, bottom));
            raw.Add(new Vector2(mRoadMouthA.x, bottom));
            raw.Add(mRoadMouthA);

            var dense = Resample(raw, 16f);
            Smooth(dense, 2);

            for (var i = 0; i < dense.Count; i++)
            {
                AppendPoint(dense[i]);
            }

            // 出口（roadPath 的最后一个点）在环上的弧长：车拉满后先开到这儿，等绿灯再出场
            mExitDistance = 0f;
            for (var i = 0; i < mLoopPath.Count; i++)
            {
                if (Vector2.Distance(mLoopPath[i], mRoadMouthB) <= BoardPx(0.6f))
                {
                    // 取最后一个匹配：入口和出口挨得很近时也不会取错
                    mExitDistance = mLoopStops[i];
                }
            }

            // 车停在闸机后面，等灯绿了再走过闸机
            mStopDistance = Mathf.Max(0f, mExitDistance - BoardPx(1.2f));
        }

        /// <summary>
        /// 出口的红绿灯：车拉满开到出口先停一下（红灯），过 0.45 秒转绿再开走
        /// </summary>
        private void BuildTrafficLight()
        {
            mLightGreenTimer = 0f;
            if (mLoopPath.Count == 0)
            {
                return;
            }

            // 灯就立在出口的路面上。出口是折线终点，双 U 那关落在左边竖道的底下。
            // 这里用格子像素，不再乘 BoardScale，不然灯会偏出路面一截。
            var center = mRoadMouthB + new Vector2(0f, mCellSize * 1.7f);

            var pole = UiKit.CreateImage(mLoopRoot, "LightPole", null, new Color(0.16f, 0.16f, 0.18f, 1f));
            UiKit.Place(pole.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                center + new Vector2(0f, -48f), new Vector2(8f, 28f));

            var box = UiKit.CreateImage(mLoopRoot, "LightBox", mRoundSprite, new Color(0.08f, 0.08f, 0.10f, 1f));
            UiKit.Place(box.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                center, new Vector2(32f, 74f));

            mLightRed = CreateLightLamp(box.transform, "Red", 22f);
            mLightYellow = CreateLightLamp(box.transform, "Yellow", 0f);
            mLightGreen = CreateLightLamp(box.transform, "Green", -22f);

            SetTrafficLight(false);
            BuildBarrier();
        }

        /// <summary>
        /// 出口的栏杆闸机：红灯时横在路面上，绿灯抬起
        /// </summary>
        private void BuildBarrier()
        {
            mBarrierAngle = 0f;

            // 栏杆从灯的左侧横过去，挡在出口车道上
            var center = mRoadMouthB + new Vector2(0f, mCellSize * 1.7f);
            var basePos = center + new Vector2(-14f, 0f);
            var length = mCellSize * 4.2f;

            var arm = UiKit.CreateNode(mLoopRoot, "BarrierArm");
            arm.anchorMin = new Vector2(0.5f, 0.5f);
            arm.anchorMax = new Vector2(0.5f, 0.5f);
            arm.pivot = new Vector2(1f, 0.5f);
            arm.anchoredPosition = basePos;
            arm.sizeDelta = new Vector2(length, 12f);
            mBarrierArm = arm;
            const int segments = 4;
            var segment = length / segments;
            for (var i = 0; i < segments; i++)
            {
                var color = i % 2 == 0
                    ? new Color(0.92f, 0.24f, 0.20f, 1f)
                    : new Color(0.96f, 0.95f, 0.92f, 1f);
                var piece = UiKit.CreateImage(arm, "Boom" + i, mRoundSprite, color);
                UiKit.Place(piece.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(-segment * (i + 0.5f), 0f), new Vector2(segment + 1f, 12f));
            }
        }

        /// <summary>
        /// 闸机抬杆 / 落杆
        /// </summary>
        /// <param name="green">绿灯就抬杆</param>
        /// <param name="dt">这一帧的时间</param>
        private void UpdateBarrier(bool green, float dt)
        {
            if (mBarrierArm == null)
            {
                return;
            }

            var target = green ? -80f : 0f;
            mBarrierAngle = Mathf.MoveTowards(mBarrierAngle, target, dt * 260f);
            mBarrierArm.localEulerAngles = new Vector3(0f, 0f, mBarrierAngle);
        }

        /// <summary>
        /// 造一个灯珠
        /// </summary>
        /// <param name="parent">灯箱</param>
        /// <param name="name">名字</param>
        /// <param name="y">竖直位置</param>
        /// <returns>灯珠</returns>
        private Image CreateLightLamp(Transform parent, string name, float y)
        {
            var lamp = UiKit.CreateImage(parent, name, mRoundSprite, Color.white);
            UiKit.Place(lamp.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, y), new Vector2(18f, 18f));
            return lamp;
        }

        /// <summary>
        /// 切换红绿灯
        /// </summary>
        /// <param name="green">true 绿灯，false 红灯</param>
        private void SetTrafficLight(bool green)
        {
            if (mLightRed == null || mLightYellow == null || mLightGreen == null)
            {
                return;
            }

            mLightRed.color = green
                ? new Color(0.22f, 0.08f, 0.08f, 1f)
                : new Color(0.95f, 0.26f, 0.22f, 1f);
            mLightYellow.color = new Color(0.42f, 0.34f, 0.10f, 1f);
            mLightGreen.color = green
                ? new Color(0.30f, 0.92f, 0.36f, 1f)
                : new Color(0.10f, 0.34f, 0.16f, 1f);
        }

        /// <summary>
        /// 每帧维护红绿灯状态：有车在出口等灯或刚开走时是绿灯
        /// </summary>
        /// <param name="dt">这一帧的时间</param>
        private void UpdateTrafficLight(float dt)
        {
            if (mLightGreenTimer > 0f)
            {
                mLightGreenTimer -= dt;
            }

            var green = mLightGreenTimer > 0f;
            if (!green)
            {
                for (var i = 0; i < mRoadBuses.Count; i++)
                {
                    if (mRoadBuses[i].AtLight && mRoadBuses[i].LightWait >= 0.45f)
                    {
                        green = true;
                        break;
                    }
                }
            }

            SetTrafficLight(green);
            UpdateBarrier(green, dt);
        }

        /// <summary>
        /// 跑道格坐标（x/y 是格子单位）换成跑道根节点的本地坐标。
        /// 这里不能用 TransformPoint：编辑模式下画布还没排版，盘面的世界坐标是错的。
        /// </summary>
        /// <param name="x">列，可以是小数</param>
        /// <param name="y">行，可以是小数</param>
        /// <returns>本地坐标</returns>
        private Vector2 RoadLocal(float x, float y)
        {
            var local = mBoardOrigin + new Vector2(
                (x - (mLevel.Width - 1) * 0.5f) * mCellSize,
                (y - (mLevel.Height - 1) * 0.5f) * mCellSize);

            var size = mRoot != null ? mRoot.rect.size : Vector2.zero;
            if (size.x < 1f || size.y < 1f)
            {
                size = new Vector2(1080f, 1920f);
            }

            return new Vector2(local.x, mBoardCenterCanvasY + local.y - size.y * 0.5f);
        }

        /// <summary>
        /// 按固定间距重采样一条折线
        /// </summary>
        /// <param name="points">原始点</param>
        /// <param name="step">间距（像素）</param>
        /// <returns>重采样后的点</returns>
        private static List<Vector2> Resample(List<Vector2> points, float step)
        {
            var result = new List<Vector2> { points[0] };
            var carry = 0f;

            for (var i = 1; i < points.Count; i++)
            {
                var a = points[i - 1];
                var b = points[i];
                var length = Vector2.Distance(a, b);
                if (length < 0.001f)
                {
                    continue;
                }

                var t = carry;
                while (t < length)
                {
                    result.Add(Vector2.Lerp(a, b, t / length));
                    t += step;
                }

                carry = t - length;
            }

            return result;
        }

        /// <summary>
        /// 三点滑动平均，把折线的尖角磨圆
        /// </summary>
        /// <param name="points">点（原地改）</param>
        /// <param name="passes">平滑几遍</param>
        private static void Smooth(List<Vector2> points, int passes)
        {
            for (var pass = 0; pass < passes && points.Count > 2; pass++)
            {
                var copy = new List<Vector2>(points);
                for (var i = 1; i < points.Count - 1; i++)
                {
                    points[i] = (copy[i - 1] + copy[i] + copy[i + 1]) / 3f;
                }

                points[points.Count - 1] = points[0];
            }
        }

        /// <summary>
        /// 造一个小人（球），摆在球坑的格子位置上
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <param name="color">颜色</param>
        /// <param name="dropIn">是不是从队伍末尾那一侧掉进来</param>
        /// <returns>小人</returns>
        private GameObject CreatePerson(int x, int y, int color, bool dropIn)
        {
            var person = PersonSprite(color);
            var go = person != null
                ? UiKit.CreateImage(mBoardRoot, "P" + x + "_" + y, person, Color.white)
                : UiKit.CreateImage(mBoardRoot, "P" + x + "_" + y, mCircleSprite,
                    Palette[color % Palette.Length]);

            var offset = Vector2.zero;
            if (dropIn)
            {
                offset = new Vector2(0f, DropSign(x, y) * mCellSize);
            }

            // 40 格盘上小人比一格大一圈，相邻的人叠在一起，和原作一样紧
            var personW = mLevel.HasRoad ? mCellSize * 1.72f : mCellSize * 0.94f;
            var personH = mLevel.HasRoad ? mCellSize * 1.96f : mCellSize * 1.12f;
            UiKit.Place(go.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                BallPosition(x, y) + offset,
                new Vector2(personW, personH));
            go.preserveAspect = true;

            SlideTo(go.rectTransform, BallPosition(x, y));
            return go.gameObject;
        }

        /// <summary>
        /// 让一个矩形滑到目标位置（每帧缓动，重叠的补位也不会打架）
        /// </summary>
        /// <param name="rect">矩形</param>
        /// <param name="target">目标坐标</param>
        private void SlideTo(RectTransform rect, Vector2 target)
        {
            if (rect == null)
            {
                return;
            }

            for (var i = 0; i < mSlides.Count; i++)
            {
                if (mSlides[i] == rect)
                {
                    mSlideTargets[i] = target;
                    return;
                }
            }

            mSlides.Add(rect);
            mSlideTargets.Add(target);
        }

        /// <summary>
        /// 画四列巴士：最前面那辆排在最上面（紧挨着跑道），后面的依次往下排
        /// </summary>
        private void RefreshBuses()
        {
            UiKit.Clear(mBusRoot);

            var columns = mLevel.Columns;
            var spacing = 1060f / columns;
            var slots = Mathf.Max(1, mLevel.Visible);
            mBusCards = new List<GameObject>[columns];
            mColumnHits.Clear();

            // 车位区铺一块浅蓝底，边框照缓存里的道路图块
            var floor = UiKit.CreateImage(mBusRoot, "Floor", mRoundSprite, new Color(0.58f, 0.83f, 0.96f, 1f));
            UiKit.Place(floor.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 0f), new Vector2(1040f, BusAreaHeight));

            var floorInner = UiKit.CreateImage(floor.transform, "Inner", mRoundSprite,
                new Color(0.84f, 0.95f, 1f, 1f));
            UiKit.Place(floorInner.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1020f, BusAreaHeight - 20f));

            for (var column = 0; column < columns; column++)
            {
                var centerX = (column - (columns - 1) * 0.5f) * spacing;

                // 整列的点击判定区，点到列里任何地方都算发这列的车
                var hit = UiKit.CreateNode(mBusRoot, "Hit" + column);
                UiKit.Place(hit, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(centerX, 0f), new Vector2(spacing, BusAreaHeight));
                mColumnHits.Add(hit);

                var stack = mGame.Stacks[column];
                mBusCards[column] = new List<GameObject>(stack.Count);

                for (var i = 0; i < stack.Count; i++)
                {
                    var card = stack[i];
                    var color = Palette[card.Color % Palette.Length];

                    // 下标 0（最前面那辆）占最上面的车位，发走后后面的车往上补
                    var slotY = (slots - 1 - i) * BusSpacing + 4f;

                    var bus = CreateBusBody(mBusRoot, "Bus" + column + "_" + i, color, card.Points,
                        centerX, slotY, BusHeight * 0.78f, BusHeight, 1f);
                    mBusCards[column].Add(bus);
                }
            }
        }

        /// <summary>
        /// 造一辆车：车头朝上（车窗在前），两侧两个轮子，中间是人数。车位和路上的小车共用。
        /// 原作是立体小巴，这里用同一套零件摆出俯视的车身。
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="name">名字</param>
        /// <param name="color">车身颜色</param>
        /// <param name="points">车身数字</param>
        /// <param name="x">锚点坐标 x（父节点底部居中锚点）</param>
        /// <param name="y">锚点坐标 y</param>
        /// <param name="width">宽</param>
        /// <param name="height">高</param>
        /// <param name="alpha">整体透明度</param>
        /// <param name="sprite">车身用的圆角图；路上的小车用圆角更小的那张</param>
        /// <returns>车</returns>
        private GameObject CreateBusBody(Transform parent, string name, Color color, int points,
            float x, float y, float width, float height, float alpha, Sprite sprite = null)
        {
            var bus = UiKit.CreateImage(parent, name, sprite != null ? sprite : mRoundSprite,
                WithAlpha(color, alpha));
            UiKit.Place(bus.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(x, y), new Vector2(width, height));

            var glass = UiKit.CreateImage(bus.transform, "Glass", mSmallRoundSprite,
                new Color(0.82f, 0.93f, 1f, alpha));
            UiKit.Place(glass.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, height * 0.26f), new Vector2(width * 0.62f, height * 0.22f));

            var wheel = Mathf.Min(width, height) * 0.22f;
            var wheelColor = new Color(0.16f, 0.16f, 0.18f, alpha);
            var leftWheel = UiKit.CreateImage(bus.transform, "WheelL", mCircleSprite, wheelColor);
            UiKit.Place(leftWheel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-width * 0.34f, -height * 0.06f), new Vector2(wheel, wheel));
            var rightWheel = UiKit.CreateImage(bus.transform, "WheelR", mCircleSprite, wheelColor);
            UiKit.Place(rightWheel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(width * 0.34f, -height * 0.06f), new Vector2(wheel, wheel));

            var label = UiKit.CreateText(bus.transform, "Label", points.ToString(),
                Mathf.RoundToInt(Mathf.Min(width, height) * 0.34f), new Color(1f, 1f, 1f, alpha),
                TextAnchor.MiddleCenter, mFont);
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -height * 0.08f), new Vector2(width * 0.9f, height * 0.42f));

            return bus.gameObject;
        }

        /// <summary>
        /// 点了一辆车（Button 走的入口，保留给以后的卡片点击用）
        /// </summary>
        private void OnBusClicked(int column)
        {
            Dispatch(column, false);
        }

        /// <summary>
        /// 发车：把最前面那辆车开上循环跑道，边绕边拉人。跑道上最多同时 6 辆
        /// </summary>
        /// <param name="column">列</param>
        /// <param name="fromHint">是不是提示按钮触发的</param>
        private void Dispatch(int column, bool fromHint)
        {
            if (mGame == null || mGame.IsWin || mFailed)
            {
                return;
            }

            if (mRoadBuses.Count >= MaxRoadBuses)
            {
                ShowToast("跑道上已经有 " + MaxRoadBuses + " 辆车了");
                return;
            }

            var front = mGame.PopBus(column);
            if (!front.HasValue)
            {
                return;
            }

            // 车位马上补位（只重建车位，不动跑道上的车）
            RefreshBuses();

            var columns = mLevel.Columns;
            var spacing = 1060f / columns;
            var columnX = (column - (columns - 1) * 0.5f) * spacing;
            var slots = Mathf.Max(1, mLevel.Visible);

            // ToCanvasLocal 要的是画布坐标（原点在左下角），columnX 是相对屏幕中线的，得加回半个画布宽
            var slotCanvas = new Vector2(CanvasWidth * 0.5f + columnX,
                BusRootBottom + (slots - 1) * BusSpacing + 8f + BusHeight * 0.5f);

            // 两条车道：偶数辆走左道，奇数辆走右道。40 格盘上 ±1 格，和原来 ±0.5 格一样宽
            var laneOffset = (mRoadBuses.Count % 2 == 0 ? 0.5f : -0.5f) * BoardScale;

            // 车头在本地 +Y。长度沿车头，宽度横着，和车位上那辆是同一个朝向
            var busWidth = BoardPx(1.15f);
            var busHeight = BoardPx(2.05f);
            var body = CreateBusBody(mRoadBusRoot, "RoadBus" + mRoadBuses.Count,
                Palette[front.Value.Color % Palette.Length], front.Value.Points, 0f, 0f, busWidth, busHeight, 1f,
                mBusSprite);
            var rect = (RectTransform)body.transform;
            UiKit.Place(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                ToCanvasLocal(slotCanvas), new Vector2(busWidth, busHeight));

            var bus = new RoadBus
            {
                Rect = rect,
                Group = body.AddComponent<CanvasGroup>(),
                Label = body.GetComponentInChildren<Text>(),
                Color = front.Value.Color,
                Remaining = front.Value.Capacity,
                Rising = true,
                LaneOffset = laneOffset,
                RiseFrom = ToCanvasLocal(slotCanvas),
                RiseTo = RisePointFor(columnX, laneOffset),
            };

            mRoadBuses.Add(bus);
            RefreshRoadBadge();

            ShowToast(fromHint ? "提示：发第 " + (column + 1) + " 列" : "发车：第 " + (column + 1) + " 列");

            TryMergeRoadBuses();
        }

        /// <summary>
        /// 车从车位升上来之后落在跑道的哪里：固定落在折线起点（入口）的对应车道上，
        /// 这样车一上来就是沿路往前开，不会先去走盘底的回程段
        /// </summary>
        /// <param name="columnX">车位列的画布 x（只有老关卡的圆角环用得上）</param>
        /// <param name="laneOffset">车道偏移（±0.5 格）</param>
        /// <returns>跑道本地坐标</returns>
        private Vector2 RisePointFor(float columnX, float laneOffset)
        {
            if (!mLevel.HasRoad || mLoopPath.Count == 0)
            {
                return ToCanvasLocal(new Vector2(columnX, mLoopTopCanvas - LoopHeight + RoadBand * 0.5f));
            }

            return mRoadMouthA + PathNormal(0f) * (laneOffset * mCellSize);
        }

        /// <summary>
        /// 跑道上同色的车凑够 3 辆就合成一辆，容量相加（原作的合车规则）
        /// </summary>
        private void TryMergeRoadBuses()
        {
            var merged = true;
            while (merged)
            {
                merged = false;

                for (var i = 0; i < mRoadBuses.Count && !merged; i++)
                {
                    var color = mRoadBuses[i].Color;
                    var same = new List<RoadBus>();
                    for (var j = 0; j < mRoadBuses.Count; j++)
                    {
                        var other = mRoadBuses[j];
                        if (other.Color == color && !other.Exiting)
                        {
                            same.Add(other);
                        }
                    }

                    if (same.Count < 3)
                    {
                        continue;
                    }

                    // 留第一辆，另外两辆的剩余容量并进去
                    var keep = same[0];
                    for (var k = 1; k <= 2; k++)
                    {
                        keep.Remaining += same[k].Remaining;
                        mRoadBuses.Remove(same[k]);
                        if (same[k].Rect != null)
                        {
                            Object.Destroy(same[k].Rect.gameObject);
                        }
                    }

                    // 合完重新算一圈；合进来的容量要是大于 0，就不能再当成“拉满/在等灯”
                    keep.LapPicks = 0;
                    keep.LapDistance = 0f;
                    keep.Stalled = false;
                    keep.Full = keep.Remaining <= 0;
                    if (!keep.Full)
                    {
                        keep.AtLight = false;
                        keep.LightWait = 0f;
                    }

                    if (keep.Label != null)
                    {
                        keep.Label.text = Mathf.Max(0, keep.Remaining * 10).ToString();
                    }

                    ShowToast("3 辆同色车合成 1 辆，容量 " + (keep.Remaining * 10));
                    merged = true;
                }
            }

            RefreshRoadBadge();
        }

        /// <summary>
        /// 跑道上的车每帧推进：上升 → 绕圈拉人 → 拉满开走
        /// </summary>
        /// <param name="dt">这一帧的时间（离线自检时手动传）</param>
        private void UpdateRoadBuses(float dt)
        {
            if (mRoadBuses.Count == 0)
            {
                UpdateTrafficLight(dt);
                return;
            }

            for (var i = mRoadBuses.Count - 1; i >= 0; i--)
            {
                var bus = mRoadBuses[i];
                if (bus.Rect == null)
                {
                    mRoadBuses.RemoveAt(i);
                    continue;
                }

                if (bus.Rising)
                {
                    bus.RiseT += dt;
                    var t = Mathf.Clamp01(bus.RiseT / 0.5f);
                    bus.Rect.anchoredPosition = Vector2.Lerp(bus.RiseFrom, bus.RiseTo, t * t * (3f - 2f * t));
                    if (t >= 1f)
                    {
                        bus.Rising = false;
                        bus.Distance = mLevel.HasRoad ? FindStartDistance(bus) : NearestDistance(bus.RiseTo);
                        bus.Angle = PathAngle(bus.Distance);
                        ApplyBusRotation(bus);
                    }

                    continue;
                }

                if (bus.Exiting)
                {
                    bus.ExitT += dt;
                    var t = Mathf.Clamp01(bus.ExitT / 0.55f);
                    bus.Rect.anchoredPosition = Vector2.Lerp(bus.ExitFrom, bus.ExitTo, t * t * (3f - 2f * t));
                    bus.Group.alpha = 1f - t;
                    if (t >= 1f)
                    {
                        Object.Destroy(bus.Rect.gameObject);
                        mRoadBuses.RemoveAt(i);
                        RefreshRoadBadge();
                    }

                    continue;
                }

                // 盘面拉空了，直接收工
                if (mGame.IsWin)
                {
                    StartExit(bus);
                    continue;
                }

                // 拉满的车不再拉人，先开到出口等绿灯
                if (bus.AtLight)
                {
                    bus.LightWait += dt;
                    bus.Rect.anchoredPosition = BusPoint(bus);
                    if (bus.LightWait >= 0.8f)
                    {
                        mLightGreenTimer = 0.7f;
                        StartExit(bus);
                    }

                    continue;
                }

                // 前车太近就跟着走（保持车距），不要叠成一串
                var step = RoadSpeed * dt;
                var gap = GapAhead(bus);
                if (gap < float.MaxValue)
                {
                    step = Mathf.Min(step, Mathf.Max(0f, gap - BusGap));
                }

                // 拉满的车要开到出口（roadPath 的最后一个点），到了就停下等灯
                if (bus.Full && mExitDistance > 0f)
                {
                    if (bus.Distance > mExitDistance + 0.5f)
                    {
                        // 已经开过出口（在回程段），就在这儿等灯开走
                        bus.AtLight = true;
                        bus.LightWait = 0.45f;
                        bus.Rect.anchoredPosition = BusPoint(bus);
                        continue;
                    }

                    step = Mathf.Min(step, Mathf.Max(0f, mStopDistance - bus.Distance));
                    if (mStopDistance - bus.Distance <= 0.01f)
                    {
                        bus.Distance = mStopDistance;
                        bus.AtLight = true;
                        bus.LightWait = 0f;
                        bus.Rect.anchoredPosition = BusPoint(bus);
                        continue;
                    }
                }

                bus.Distance = Mathf.Repeat(bus.Distance + step, mLoopLength);
                bus.LapDistance += step;

                var angle = PathAngle(bus.Distance);
                bus.Angle = Mathf.LerpAngle(bus.Angle, angle, Mathf.Clamp01(dt * 8f));
                ApplyBusRotation(bus);

                bus.Rect.anchoredPosition = BusPoint(bus);

                if (bus.LapDistance >= mLoopLength)
                {
                    bus.LapDistance -= mLoopLength;
                    bus.Stalled = bus.LapPicks == 0;
                    bus.LapPicks = 0;
                }

                bus.PickTimer -= dt;
                if (bus.PickTimer <= 0f && bus.Remaining > 0 && TryPick(bus))
                {
                    bus.Remaining--;
                    bus.LapPicks++;
                    bus.Stalled = false;
                    bus.PickTimer = PickInterval;
                    if (bus.Label != null)
                    {
                        bus.Label.text = Mathf.Max(0, bus.Remaining * 10).ToString();
                    }
                }

                if (bus.Remaining <= 0)
                {
                    bus.Full = true;
                }
            }

            UpdateTrafficLight(dt);

            // 车位上没车了（或者跑道满员），而且跑道上每辆车都绕完一圈没拉到人 —— 这局是真卡住了
            if (!mFailed && mRoadBuses.Count > 0 &&
                (mGame.IsStuck || mRoadBuses.Count >= MaxRoadBuses))
            {
                var allStalled = true;
                for (var i = 0; i < mRoadBuses.Count; i++)
                {
                    if (!mRoadBuses[i].Stalled)
                    {
                        allStalled = false;
                        break;
                    }
                }

                if (allStalled)
                {
                    mFailed = true;
                    Refresh();
                }
            }
        }

        /// <summary>
        /// 让一辆车开走并淡出
        /// </summary>
        /// <param name="bus">车</param>
        private static void StartExit(RoadBus bus)
        {
            bus.Exiting = true;
            bus.ExitT = 0f;
            bus.ExitFrom = bus.Rect.anchoredPosition;
            bus.ExitTo = bus.ExitFrom + new Vector2(760f, 0f);
        }

        /// <summary>
        /// 跑道上两辆车之间至少留的距离（车长再多一点）
        /// </summary>
        private float BusGap => BoardPx(2.2f);

        /// <summary>
        /// 这辆车前面最近那辆车还有多远（沿跑道方向）；前面没车返回无穷大
        /// </summary>
        /// <param name="bus">车</param>
        /// <returns>距离（像素）</returns>
        private float GapAhead(RoadBus bus)
        {
            if (mLoopLength <= 0f)
            {
                return float.MaxValue;
            }

            var gap = float.MaxValue;
            for (var i = 0; i < mRoadBuses.Count; i++)
            {
                var other = mRoadBuses[i];
                if (other == bus || other.Rising || other.Exiting || other.Rect == null ||
                    Mathf.Abs(other.LaneOffset - bus.LaneOffset) > 0.1f)
                {
                    continue;
                }

                var ahead = Mathf.Repeat(other.Distance - bus.Distance, mLoopLength);
                if (ahead > 0.01f && ahead < gap)
                {
                    gap = ahead;
                }
            }

            return gap;
        }

        /// <summary>
        /// 新车上路的位置：入口有空位就放在入口，否则退到入口前面那辆车后面排队
        /// </summary>
        /// <param name="self">刚上路的这辆车（别把它自己算成前车）</param>
        /// <returns>弧长</returns>
        private float FindStartDistance(RoadBus self)
        {
            if (mLoopLength <= 0f)
            {
                return 0f;
            }

            var gap = mLoopLength;
            for (var i = 0; i < mRoadBuses.Count; i++)
            {
                var other = mRoadBuses[i];
                if (other == self || other.Rising || other.Exiting || other.Rect == null ||
                    Mathf.Abs(other.LaneOffset - self.LaneOffset) > 0.1f)
                {
                    continue;
                }

                var ahead = Mathf.Repeat(other.Distance, mLoopLength);
                if (ahead < gap)
                {
                    gap = ahead;
                }
            }

            // 入口附近有车：放到它后面（负数会绕到回程段上排队）
            return gap >= BusGap ? 0f : Mathf.Repeat(gap - BusGap, mLoopLength);
        }

        /// <summary>
        /// 跑道在某个弧长处的方向（角度，度）
        /// </summary>
        /// <param name="distance">弧长</param>
        /// <returns>角度</returns>
        private float PathAngle(float distance)
        {
            if (mLoopPath.Count < 2)
            {
                return 0f;
            }

            var direction = PathPoint(distance + 12f) - PathPoint(distance);
            return direction.sqrMagnitude > 0.0001f
                ? Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg
                : 0f;
        }

        /// <summary>
        /// 跑道在某个弧长处的左法线（单位向量，本地坐标）
        /// </summary>
        /// <param name="distance">弧长</param>
        /// <returns>法线</returns>
        private Vector2 PathNormal(float distance)
        {
            if (mLoopPath.Count < 2)
            {
                return Vector2.up;
            }

            var direction = PathPoint(distance + 12f) - PathPoint(distance);
            if (direction.sqrMagnitude < 0.0001f)
            {
                return Vector2.up;
            }

            direction.Normalize();
            return new Vector2(-direction.y, direction.x);
        }

        /// <summary>
        /// 车在跑道上的实际位置（中心线 + 车道偏移）
        /// </summary>
        /// <param name="bus">车</param>
        /// <returns>本地坐标</returns>
        private Vector2 BusPoint(RoadBus bus)
        {
            return PathPoint(bus.Distance) + PathNormal(bus.Distance) * (bus.LaneOffset * mCellSize);
        }

        /// <summary>
        /// 让车头朝行驶方向；车身跟着转，数字反着转回来，保持可读
        /// </summary>
        /// <param name="bus">车</param>
        private static void ApplyBusRotation(RoadBus bus)
        {
            if (bus.Rect == null)
            {
                return;
            }

            // 路径角是让本地 +X 对准前进方向。车头画在 +Y，所以再转 -90 度
            var facing = bus.Angle - 90f;
            bus.Rect.localRotation = Quaternion.Euler(0f, 0f, facing);
            if (bus.Label != null)
            {
                bus.Label.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -facing);
            }
        }

        /// <summary>
        /// 跑道上离某个点最近的弧长（老关卡的圆角环用）
        /// </summary>
        /// <param name="point">跑道本地坐标</param>
        /// <returns>弧长</returns>
        private float NearestDistance(Vector2 point)
        {
            var best = 0f;
            var bestSqr = float.MaxValue;
            for (var i = 0; i < mLoopPath.Count; i++)
            {
                var sqr = (mLoopPath[i] - point).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = mLoopStops[i];
                }
            }

            return best;
        }

        /// <summary>
        /// 刷新“几辆车在路上”的小牌子
        /// </summary>
        private void RefreshRoadBadge()
        {
            if (mRoadBadgeText != null)
            {
                mRoadBadgeText.text = mRoadBuses.Count + "/" + MaxRoadBuses;
            }
        }

        /// <summary>
        /// 在车旁边找离得最近、同色、又没超过 3 格的人拉进来
        /// </summary>
        /// <param name="bus">车</param>
        /// <returns>拉到了返回 true</returns>
        private bool TryPick(RoadBus bus)
        {
            var busLocal = bus.Rect.anchoredPosition;
            var reach = BoardPx(ReachCells) + BoardPx(0.5f);
            var reachSqr = reach * reach;
            // 路肩上的人离中心线会再远一截，车道还会再偏一格。仍用车到人这一套距离。
            var sidewalkSqr = BoardPx(ReachCells + 2f) * BoardPx(ReachCells + 2f);
            var bestX = -1;
            var bestY = -1;
            var bestDistance = float.MaxValue;

            for (var x = 0; x < mLevel.Width; x++)
            {
                for (var y = 0; y < mLevel.Height; y++)
                {
                    var index = mLevel.Index(x, y);
                    if (mGame.Cells[index] != bus.Color)
                    {
                        continue;
                    }

                    var person = PersonLocal(x, y);
                    var busSqr = (person - busLocal).sqrMagnitude;
                    if (busSqr >= bestDistance)
                    {
                        continue;
                    }

                    var inRange = busSqr <= reachSqr;
                    if (!inRange && BesideRoad(index, x, y, busSqr, sidewalkSqr))
                    {
                        inRange = true;
                    }

                    if (!inRange)
                    {
                        continue;
                    }

                    bestX = x;
                    bestY = y;
                    bestDistance = busSqr;
                }
            }

            if (bestX < 0)
            {
                return false;
            }

            return Pick(bestX, bestY, bus.Rect);
        }

        /// <summary>
        /// 人贴着路肩时，离车会比 3 格半再远一两格。先确认人就在路面旁边，再用车到人的距离放宽一截。
        /// 不在路肩上的人不会因为放宽而被吸走。
        /// </summary>
        /// <param name="index">人的格子</param>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <param name="busSqr">车到人的距离平方，和直接吸附用的是同一套坐标</param>
        /// <param name="sidewalkSqr">路肩上允许的车到人距离平方</param>
        /// <returns>拉得到返回 true</returns>
        private bool BesideRoad(int index, int x, int y, float busSqr, float sidewalkSqr)
        {
            if (busSqr > sidewalkSqr || (uint)index >= (uint)mNearRoad.Length)
            {
                return false;
            }

            var road = mNearRoad[index];
            if (road < 0)
            {
                return false;
            }

            var width = mLevel.Width;
            var dx = road % width - x;
            var dy = road / width - y;
            var sidewalk = (ReachCells + 0.5f) * BoardScale;
            return dx * dx + dy * dy <= sidewalk * sidewalk;
        }

        /// <summary>
        /// 把某格的人从盘面上取下来，做成飞向车的动画，再把这一列补位
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <param name="bus">飞向的车</param>
        /// <returns>拉到了返回 true</returns>
        private bool Pick(int x, int y, RectTransform bus)
        {
            var index = mColumnYs[x].IndexOf(y);
            if (index < 0 || index >= mColumnViews[x].Count)
            {
                // 视图和模型对不上（正常不该发生）：按模型重建这一列，
                // 绝不能把模型里的人取走了却不给车算数——那样通关时车会剩下来
                Debug.LogWarning("列 " + x + " 第 " + y + " 格的视图对不上，按盘面重建");
                if (!RebuildColumn(x))
                {
                    return false;
                }

                index = mColumnYs[x].IndexOf(y);
            }

            if (index < 0 || index >= mColumnViews[x].Count)
            {
                return false;
            }

            var go = mColumnViews[x][index];

            // 模型先走一步（同帧可能被别的车抢走，抢走就不算）
            if (!mGame.Take(x, y))
            {
                return false;
            }

            mColumnViews[x].RemoveAt(index);
            mColumnYs[x].RemoveAt(index);
            mColumnColors[x].RemoveAt(index);

            if (mRemainText != null)
            {
                mRemainText.text = "剩余 " + mGame.Remaining() + " 个";
            }

            if (go != null)
            {
                if (Application.isPlaying)
                {
                    var world = go.transform.position;
                    go.transform.SetParent(mFlierRoot, false);
                    var rect = (RectTransform)go.transform;
                    rect.anchoredPosition = (Vector2)mFlierRoot.InverseTransformPoint(world);
                    StartCoroutine(FlyToBus(rect, bus));
                }
                else
                {
                    // 编辑器里的离线自检没有协程，直接删掉
                    Object.Destroy(go);
                }
            }

            SyncColumn(x);
            SyncOtherColumns(x);
            return true;
        }

        /// <summary>
        /// 按盘面数据重建某一列的小人视图（视图/模型对不上时的兜底）
        /// </summary>
        /// <param name="x">列</param>
        /// <returns>这一列还有没有视图（盘面上有人）</returns>
        private bool RebuildColumn(int x)
        {
            for (var i = mColumnViews[x].Count - 1; i >= 0; i--)
            {
                if (mColumnViews[x][i] != null)
                {
                    Object.Destroy(mColumnViews[x][i]);
                }
            }

            mColumnViews[x].Clear();
            mColumnYs[x].Clear();
            mColumnColors[x].Clear();

            for (var y = 0; y < mLevel.Height; y++)
            {
                var color = mGame.Cells[mLevel.Index(x, y)];
                if (color < 0)
                {
                    continue;
                }

                mColumnViews[x].Add(CreatePerson(x, y, color, false));
                mColumnYs[x].Add(y);
                mColumnColors[x].Add(color);
            }

            return mColumnViews[x].Count > 0;
        }

        /// <summary>
        /// 掉落队列也可能是补到别的列（盘面本来就有洞），那些列也要同步一下
        /// </summary>
        /// <param name="skip">刚同步过的那一列</param>
        private void SyncOtherColumns(int skip)
        {
            for (var x = 0; x < mColumnViews.Length; x++)
            {
                if (x == skip)
                {
                    continue;
                }

                SyncColumn(x);
            }
        }

        /// <summary>
        /// 一列的人被取走之后：剩下的靠向跑道，队尾补新人
        /// </summary>
        /// <param name="x">列</param>
        private void SyncColumn(int x)
        {
            var views = mColumnViews[x];
            var colors = mColumnColors[x];
            var ys = mColumnYs[x];

            SortColumnByDistance(x);

            mSyncTargets.Clear();
            mSyncColors.Clear();
            for (var y = 0; y < mLevel.Height; y++)
            {
                var color = mGame.Cells[mLevel.Index(x, y)];
                if (color < 0)
                {
                    continue;
                }

                var dist = CellDistance(x, y);
                var at = mSyncTargets.Count;
                while (at > 0)
                {
                    var prevY = mSyncTargets[at - 1];
                    var prevDist = CellDistance(x, prevY);
                    if (prevDist < dist || (prevDist == dist && prevY <= y))
                    {
                        break;
                    }

                    at--;
                }

                mSyncTargets.Insert(at, y);
                mSyncColors.Insert(at, color);
            }

            var i = 0;
            var j = 0;
            while (i < colors.Count || j < mSyncColors.Count)
            {
                if (i < colors.Count && j < mSyncColors.Count && colors[i] == mSyncColors[j])
                {
                    ys[i] = mSyncTargets[j];
                    if (views[i] != null)
                    {
                        SlideTo((RectTransform)views[i].transform, BallPosition(x, mSyncTargets[j]));
                    }

                    i++;
                    j++;
                    continue;
                }

                if (i < colors.Count)
                {
                    // 多出来的旧人（正常不会发生，兜底删掉）
                    if (views[i] != null)
                    {
                        Object.Destroy(views[i]);
                    }

                    views.RemoveAt(i);
                    colors.RemoveAt(i);
                    ys.RemoveAt(i);
                    continue;
                }

                // 新补进来的人从队尾那一侧掉进来
                var go = CreatePerson(x, mSyncTargets[j], mSyncColors[j], true);
                views.Add(go);
                colors.Add(mSyncColors[j]);
                ys.Add(mSyncTargets[j]);
                j++;
            }
        }

        /// <summary>
        /// 这一列的小人按离跑道从近到远排，和聚拢之后的盘面同一套顺序
        /// </summary>
        /// <param name="x">列</param>
        private void SortColumnByDistance(int x)
        {
            var views = mColumnViews[x];
            var colors = mColumnColors[x];
            var ys = mColumnYs[x];
            for (var i = 1; i < views.Count; i++)
            {
                var view = views[i];
                var color = colors[i];
                var y = ys[i];
                var dist = CellDistance(x, y);
                var j = i;
                while (j > 0)
                {
                    var prevY = ys[j - 1];
                    var prevDist = CellDistance(x, prevY);
                    if (prevDist < dist || (prevDist == dist && prevY <= y))
                    {
                        break;
                    }

                    views[j] = views[j - 1];
                    colors[j] = colors[j - 1];
                    ys[j] = prevY;
                    j--;
                }

                views[j] = view;
                colors[j] = color;
                ys[j] = y;
            }
        }

        /// <summary>
        /// 这一格离跑道多远。没有算过距离时就用行号，和没跑道的关卡一致。
        /// </summary>
        private int CellDistance(int x, int y)
        {
            var distance = mLevel.RoadDistance;
            if (distance == null || distance.Length != mLevel.CellCount)
            {
                return y;
            }

            return distance[mLevel.Index(x, y)];
        }

        /// <summary>
        /// 新人从哪一侧进：1 是从上面，-1 是从下面（跑道在这一段的上沿时）
        /// </summary>
        private float DropSign(int x, int y)
        {
            var here = CellDistance(x, y);
            var above = y + 1 < mLevel.Height && mLevel.CanStand(x, y + 1) ? CellDistance(x, y + 1) : -1;
            var below = y - 1 >= 0 && mLevel.CanStand(x, y - 1) ? CellDistance(x, y - 1) : -1;
            if (below > here)
            {
                return -1f;
            }

            if (above > here)
            {
                return 1f;
            }

            if (below < 0 && above >= 0)
            {
                return -1f;
            }

            return 1f;
        }

        /// <summary>
        /// 小人飞向车，最后缩成一点消失
        /// </summary>
        /// <param name="rect">小人</param>
        /// <param name="bus">车</param>
        private IEnumerator FlyToBus(RectTransform rect, RectTransform bus)
        {
            var from = rect.anchoredPosition;
            var image = rect.GetComponent<Image>();
            var startColor = image != null ? image.color : Color.white;
            var elapsed = 0f;
            const float duration = 0.32f;

            while (elapsed < duration && rect != null)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var ease = t * t * (3f - 2f * t);
                var target = bus != null ? (Vector2)mFlierRoot.InverseTransformPoint(bus.position) : from;
                var arc = Mathf.Sin(ease * Mathf.PI) * 40f;

                rect.anchoredPosition = Vector2.Lerp(from, target, ease) + new Vector2(0f, arc);
                var scale = Mathf.Lerp(1f, 0.3f, ease);
                rect.localScale = new Vector3(scale, scale, 1f);
                if (image != null)
                {
                    var color = startColor;
                    color.a = 1f - ease;
                    image.color = color;
                }

                yield return null;
            }

            if (rect != null)
            {
                Object.Destroy(rect.gameObject);
            }
        }

        /// <summary>
        /// 某个格子在跑道本地坐标里的位置
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>坐标</returns>
        private Vector2 PersonLocal(int x, int y)
        {
            var local = BallPosition(x, y);
            var world = mBoardRoot.TransformPoint(
                new Vector3(local.x, local.y - mBoardRoot.rect.height * 0.5f, 0f));
            return mLoopRoot.InverseTransformPoint(world);
        }

        /// <summary>
        /// 画布坐标转成跑道根节点的本地坐标（跑道根节点铺满屏幕、轴心居中）
        /// </summary>
        /// <param name="canvas">画布坐标，原点在左下角</param>
        /// <returns>本地坐标</returns>
        private Vector2 ToCanvasLocal(Vector2 canvas)
        {
            var size = mRoot != null ? mRoot.rect.size : Vector2.zero;
            if (size.x < 1f || size.y < 1f)
            {
                size = new Vector2(1080f, 1920f);
            }

            return canvas - size * 0.5f;
        }


        /// <summary>
        /// 画布宽度。界面刚搭好的那一帧可能还量不到，退回设计稿的 1080
        /// </summary>
        private float CanvasWidth
        {
            get
            {
                var width = mRoot != null ? mRoot.rect.width : 0f;
                return width > 1f ? width : 1080f;
            }
        }

        /// <summary>
        /// 画布高度。界面刚搭好的那一帧可能还量不到，退回设计稿的 1920
        /// </summary>
        private float CanvasHeight
        {
            get
            {
                var height = mRoot != null ? mRoot.rect.height : 0f;
                return height > 1f ? height : 1920f;
            }
        }

        /// <summary>
        /// 40 格盘相对原来 20 格盘的倍数。车和吸附范围按这个放大，屏幕上的尺寸不变。
        /// </summary>
        private float BoardScale
        {
            get
            {
                if (mLevel == null || !mLevel.HasRoad || mLevel.Width <= 20)
                {
                    return 1f;
                }

                return mLevel.Width / 20f;
            }
        }

        /// <summary>
        /// 把“20 格盘上的几格”换成现在的像素
        /// </summary>
        /// <param name="cellsAt20">20 格盘上的格数</param>
        /// <returns>像素</returns>
        private float BoardPx(float cellsAt20)
        {
            return mCellSize * cellsAt20 * BoardScale;
        }

        /// <summary>
        /// 某个格子的局部坐标
        /// </summary>
        /// <param name="x">列</param>
        /// <param name="y">行</param>
        /// <returns>坐标</returns>
        private Vector2 BallPosition(int x, int y)
        {
            return mBoardOrigin + new Vector2(
                (x - (mLevel.Width - 1) * 0.5f) * mCellSize,
                (y - (mLevel.Height - 1) * 0.5f) * mCellSize);
        }

        /// <summary>
        /// 点加号：原作里是看广告多放两辆车上路
        /// </summary>
        private void OnPlusClicked()
        {
            ShowToast("看广告加车（广告还没接）");
        }

        /// <summary>
        /// 当前时间戳（Unix 秒）
        /// </summary>
        private static long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        /// <summary>
        /// 从本地存档读体力
        /// </summary>
        /// <returns>补过离线回复的体力</returns>
        private static Energy LoadEnergy()
        {
            var value = PlayerPrefs.GetInt("seewho.energy", Energy.Max);
            var next = 0L;
            long.TryParse(PlayerPrefs.GetString("seewho.energy.next", "0"), out next);
            return Energy.FromSave(value, next, Now);
        }

        /// <summary>
        /// 存体力
        /// </summary>
        private void SaveEnergy()
        {
            if (mEnergy == null)
            {
                return;
            }

            PlayerPrefs.SetInt("seewho.energy", mEnergy.Value);
            PlayerPrefs.SetString("seewho.energy.next", mEnergy.NextAt.ToString());
            PlayerPrefs.Save();
            mEnergyShown = mEnergy.Value;
        }

        /// <summary>
        /// 刷新左上角的体力和倒计时；体力变了顺手存档
        /// </summary>
        private void UpdateEnergyText()
        {
            if (mEnergy == null || mEnergyText == null)
            {
                return;
            }

            if (mEnergy.Value >= Energy.Max)
            {
                mEnergyText.text = "体力 " + mEnergy.Value + "/" + Energy.Max;
            }
            else
            {
                var seconds = mEnergy.SecondsToNext(Now);
                mEnergyText.text = "体力 " + mEnergy.Value + "/" + Energy.Max +
                                   "  " + (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
            }

            if (mEnergy.Value != mEnergyShown)
            {
                SaveEnergy();
            }
        }

        /// <summary>
        /// 点体力：原作是看激励视频 +5，这里先直接给
        /// </summary>
        private void OnEnergyClicked()
        {
            if (mEnergy == null)
            {
                return;
            }

            mEnergy.Refresh(Now);
            mEnergy.Add(Energy.AdReward);
            SaveEnergy();
            UpdateEnergyText();
            ShowToast("看广告 +" + Energy.AdReward + " 体力（广告还没接）");
        }

        /// <summary>
        /// 点金币：原作是看广告 / 商店，这里先当看广告 +50
        /// </summary>
        private void OnCoinClicked()
        {
            if (mWallet == null)
            {
                return;
            }

            mWallet.Add(Wallet.AdReward);
            SaveCoins();
            UpdateCoinText();
            ShowToast("看广告 +" + Wallet.AdReward + " 金币（广告还没接）");
        }

        /// <summary>
        /// 存金币
        /// </summary>
        private void SaveCoins()
        {
            PlayerPrefs.SetInt("seewho.coins", mWallet.Coins);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 刷新金币显示（HUD 和选关页）
        /// </summary>
        private void UpdateCoinText()
        {
            if (mWallet == null)
            {
                return;
            }

            if (mCoinText != null)
            {
                mCoinText.text = "金币 " + mWallet.Coins;
            }

            if (mSelectCoinText != null)
            {
                mSelectCoinText.text = "金币 " + mWallet.Coins;
            }
        }

        /// <summary>
        /// 通关奖励：第一次 +50，重复 +10；顺便解锁下一关
        /// </summary>
        /// <returns>这局加了多少金币</returns>
        private int AwardCoins()
        {
            if (mAwarded)
            {
                return 0;
            }

            mAwarded = true;

            var key = "seewho.cleared." + mNumber;
            var first = PlayerPrefs.GetInt(key, 0) == 0;
            var reward = first ? Wallet.FirstClearReward : Wallet.ReplayReward;
            mWallet.Add(reward);
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.SetInt("seewho.level",
                Mathf.Max(PlayerPrefs.GetInt("seewho.level", 1), mNumber + 1));
            mStartLevel = Mathf.Max(mStartLevel, mNumber + 1);
            SaveCoins();
            UpdateCoinText();
            return reward;
        }

        /// <summary>
        /// 进关前扣体力：第 1 关免费，体力不够就提示
        /// </summary>
        /// <param name="number">要进的关</param>
        /// <returns>扣成功（或这关免费）返回 true</returns>
        private bool TryEnterLevel(int number)
        {
            if (mEnergy == null)
            {
                return true;
            }

            mEnergy.Refresh(Now);
            if (!mEnergy.Spend(number, Now))
            {
                UpdateEnergyText();
                ShowToast("体力不够了，点左上角看广告补充");
                return false;
            }

            SaveEnergy();
            UpdateEnergyText();
            return true;
        }

        /// <summary>
        /// 提示：直接走贪心认为最好的一列
        /// </summary>
        private void OnHintClicked()
        {
            if (mGame == null || mGame.IsWin || mFailed)
            {
                return;
            }

            var best = BestColumn();
            if (best < 0)
            {
                ShowToast("这局已经没救了，重开吧");
                return;
            }

            if (mRoadBuses.Count >= MaxRoadBuses)
            {
                ShowToast("跑道上的车满了，等一辆出去再提示");
                return;
            }

            if (mWallet != null && !mWallet.TrySpend(Wallet.HintCost))
            {
                ShowToast("金币不够（提示要 " + Wallet.HintCost + "），点右上角看广告 +" + Wallet.AdReward);
                return;
            }

            if (mWallet != null)
            {
                SaveCoins();
                UpdateCoinText();
            }

            Dispatch(best, true);
        }

        /// <summary>
        /// 重开
        /// </summary>
        private void OnRestartClicked()
        {
            StartGame(mNumber);
        }

        /// <summary>
        /// 浮层按钮
        /// </summary>
        private void OnOverlayClicked()
        {
            if (mGame == null)
            {
                return;
            }

            if (mGame.IsWin)
            {
                if (!TryEnterLevel(mNumber + 1))
                {
                    return;
                }

                PlayerPrefs.SetInt("seewho.level", mNumber + 1);
                PlayerPrefs.Save();
                StartGame(mNumber + 1);
                return;
            }

            StartGame(mNumber);
        }

        /// <summary>
        /// 哪一列的车现在拉得到最多人（按“车够得着”的格子算，不是只看底部几行）
        /// </summary>
        private int BestColumn()
        {
            var best = -1;
            var bestCount = 0;

            for (var column = 0; column < mLevel.Columns; column++)
            {
                var bus = mGame.Front(column);
                if (!bus.HasValue)
                {
                    continue;
                }

                var count = 0;
                if (mReachMask.Length == mLevel.CellCount)
                {
                    for (var i = 0; i < mLevel.CellCount; i++)
                    {
                        if (mReachMask[i] && mGame.Cells[i] == bus.Value.Color)
                        {
                            count++;
                        }
                    }
                }
                else
                {
                    var reachRows = Mathf.CeilToInt(ReachCells * BoardScale);
                    for (var y = 0; y < reachRows && y < mLevel.Height; y++)
                    {
                        for (var x = 0; x < mLevel.Width; x++)
                        {
                            if (mGame.Cells[mLevel.Index(x, y)] == bus.Value.Color)
                            {
                                count++;
                            }
                        }
                    }
                }

                if (count > bestCount)
                {
                    bestCount = count;
                    best = column;
                }
            }

            return best;
        }

        /// <summary>
        /// 显示浮层
        /// </summary>
        private void ShowOverlay(string title, string body, string action)
        {
            mOverlayTitle.text = title;
            mOverlayBody.text = body;
            mOverlayButtonLabel.text = action;
            mOverlay.SetActive(true);
        }

        /// <summary>
        /// 弹一行提示
        /// </summary>
        private void ShowToast(string message)
        {
            mToastText.text = message;
            mToastTimer = 1.4f;
            var color = mToastText.color;
            color.a = 1f;
            mToastText.color = color;
        }

        /// <summary>
        /// 换透明度
        /// </summary>
        private static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        /// <summary>
        /// 颜色编号对应的小人精灵
        /// </summary>
        /// <param name="color">颜色编号</param>
        /// <returns>精灵，没加载到返回空</returns>
        private Sprite PersonSprite(int color)
        {
            if (mPeople.Length == 0)
            {
                return null;
            }

            var index = SpriteMap[color % SpriteMap.Length] % mPeople.Length;
            return mPeople[index];
        }

        /// <summary>
        /// 按关号造一关：优先用原作导出的数据，没有再程序生成
        /// </summary>
        private static BallLevel CreateLevel(int number)
        {
            if (LevelLoader.TryLoad(number, out var real))
            {
                return real;
            }

            var difficulty = number <= 5
                ? BallDifficulty.Easy
                : number <= 12
                    ? BallDifficulty.Medium
                    : BallDifficulty.Hard;

            for (var attempt = 0; attempt < 6; attempt++)
            {
                var options = BallGeneratorOptions.For(difficulty, number * 97 + attempt * 31);
                var level = BallGenerator.Generate(options);
                if (level != null)
                {
                    return level;
                }
            }

            return BallGenerator.Build(BallGeneratorOptions.For(BallDifficulty.Easy, number), number);
        }
    }
}
