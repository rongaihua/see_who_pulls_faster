//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 《挑战消除》客户端入口：场景里的加载页走完进度再进主页
//---

using System.Collections;
using System.IO;
using Tzxc.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 挂在 entry_TiaoZhanXiaoChu 场景的 Entry 物体上。场景里已经摆着加载页，进度走完再进主页。
    /// </summary>
    public sealed class TzxcGameEntry : MonoBehaviour
    {
        private static TzxcGameEntry sInstance;

        public static TzxcGameEntry Instance => sInstance;

        public static TzxcPack Pack { get; private set; }

        public RectTransform Root { get; private set; }
        public Canvas Canvas { get; private set; }

        /// <summary>
        /// 场景里的加载页。进度走完关掉，主页和关卡不挂在它下面。
        /// </summary>
        [SerializeField]
        private GameObject mLoadingCanvas;

        private TzxcHomeView mHome;
        private TzxcGameView mGame;
        private TzxcLoadingView mLoading;
        private int mLastLevel = 1;

        /// <summary>
        /// 运行时先走场景里的加载页。编辑器预览不播进度，直接搭主页。
        /// </summary>
        private void Awake()
        {
            sInstance = this;
            SetupCamera();
            if (Application.isPlaying)
            {
                FitLoadingScaler();
                PrepareSession(mLoadingCanvas == null);
                OpenLoading();
                TzxcAudio.PlayHome();
                StartCoroutine(Boot());
                return;
            }

            PrepareSession(true);
            ShowHome();
        }

        /// <summary>
        /// 读档、声音、关卡包。主页画布等加载页走完再搭，避免先露出纯色底。
        /// </summary>
        private void PrepareSession(bool createCanvas)
        {
            if (Application.isPlaying)
            {
                MyGame.G.Init();
            }

            TzxcPlayerData.Load();
            var audio = gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            TzxcAudio.Bind(audio);
            if (createCanvas)
            {
                SetupCanvas();
            }

            LoadPack();

            var level = Pack != null && Pack.Levels.Count > 0 ? Pack.Levels[TzxcPlayerData.MaxLevelIndex] : null;
            if (level != null)
            {
                mLastLevel = level.Number;
            }
        }

        /// <summary>
        /// 加载页和主画布同一套匹配：比 16:9 高锁宽度，更宽锁高度。
        /// </summary>
        private void FitLoadingScaler()
        {
            if (mLoadingCanvas == null)
            {
                return;
            }

            var scaler = mLoadingCanvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.matchWidthOrHeight = ScreenIsTall() ? 0f : 1f;
            }
        }

        /// <summary>
        /// 用场景里的加载页。场景只有画布时把预制挂上去。
        /// </summary>
        private void OpenLoading()
        {
            if (mLoadingCanvas != null)
            {
                mLoading = mLoadingCanvas.GetComponentInChildren<TzxcLoadingView>(true);
                if (mLoading == null)
                {
                    mLoading = SpawnView<TzxcLoadingView>("LoadingView", mLoadingCanvas.transform);
                }

                mLoading.Open(this);
                return;
            }

            ShowLoading();
        }

        /// <summary>
        /// 关卡包在 Awake 里已经读完。进度条把场景里的加载页留在屏幕上。
        /// </summary>
        private IEnumerator Boot()
        {
            var elapsed = 0f;
            const float duration = 0.7f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (mLoading == null)
                {
                    yield break;
                }

                mLoading.SetProgress(elapsed / duration);
                yield return null;
            }

            HideLoading();
            if (Root == null)
            {
                SetupCanvas();
            }

            ShowHome();
        }

        /// <summary>
        /// 关掉场景加载页。主页和关卡走 CloseViews，不拆这张画布。
        /// </summary>
        private void HideLoading()
        {
            mLoading = null;
            if (mLoadingCanvas != null)
            {
                mLoadingCanvas.SetActive(false);
            }
        }

        /// <summary>
        /// 编辑器预览用，直接打开加载页。
        /// </summary>
        public void DebugShowLoading()
        {
            ShowLoading();
        }

        /// <summary>
        /// 场景里没有加载画布时，在主画布上现搭一张。
        /// </summary>
        private void ShowLoading()
        {
            CloseViews();
            mLoading = SpawnView<TzxcLoadingView>("LoadingView");
            mLoading.Open(this);
        }

        /// <summary>
        /// 当前进度对应的关号。
        /// </summary>
        public int CurrentLevelNumber
        {
            get
            {
                if (Pack == null || Pack.Levels.Count == 0)
                {
                    return 1;
                }

                var index = Mathf.Clamp(TzxcPlayerData.MaxLevelIndex, 0, Pack.Levels.Count - 1);
                return Pack.Levels[index].Number;
            }
        }

        /// <summary>
        /// 按关号找在包里的下标，没有返回 -1。
        /// </summary>
        public int LevelIndex(int number)
        {
            if (Pack == null)
            {
                return -1;
            }

            for (var i = 0; i < Pack.Levels.Count; i++)
            {
                if (Pack.Levels[i].Number == number)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 下标不超过已解锁的最大关。
        /// </summary>
        public bool IsLevelUnlocked(int index)
        {
            return index >= 0 && index <= TzxcPlayerData.MaxLevelIndex;
        }

        /// <summary>
        /// 回到主页。
        /// </summary>
        public void ShowHome()
        {
            CloseViews();
            mHome = SpawnView<TzxcHomeView>("HomeView");
            mHome.Open(this);
            if (Application.isPlaying)
            {
                TzxcAudio.PlayHome();
            }
        }

        /// <summary>
        /// 开始某一关。
        /// </summary>
        public void StartLevel(int number)
        {
            if (Pack == null)
            {
                Toast("关卡包没读到");
                return;
            }

            if (!Pack.ByNumber.TryGetValue(number, out var level))
            {
                Toast("没有第 " + number + " 关");
                return;
            }

            TzxcPlayerData.ApplyRecover();
            if (TzxcPlayerData.Hearts <= 0)
            {
                Toast("体力不足");
                return;
            }

            TzxcAudio.PlayGame();
            TzxcAudio.PlayStart();
            mLastLevel = number;
            CloseViews();
            mGame = SpawnView<TzxcGameView>("GameView");
            mGame.Open(this, level, Pack.PaletteRgb);
        }

        /// <summary>
        /// 重开刚才那一关。
        /// </summary>
        public void RestartLevel()
        {
            StartLevel(mLastLevel);
        }

        /// <summary>
        /// 有下一关就开，没有就回主页。
        /// </summary>
        public void NextLevel()
        {
            if (Pack == null)
            {
                ShowHome();
                return;
            }

            var index = LevelIndex(mLastLevel);
            if (index >= 0 && index + 1 < Pack.Levels.Count)
            {
                StartLevel(Pack.Levels[index + 1].Number);
            }
            else
            {
                ShowHome();
            }
        }

        /// <summary>
        /// 当前关后面还有关。
        /// </summary>
        public bool HasNextLevel()
        {
            var index = LevelIndex(mLastLevel);
            return Pack != null && index >= 0 && index + 1 < Pack.Levels.Count;
        }

        /// <summary>
        /// 从 Resources/Tzxc/UI 拿出界面预制。没有预制时现场挂一个空物体，Open 会把架子搭出来。
        /// </summary>
        private T SpawnView<T>(string prefabName) where T : Component
        {
            return SpawnView<T>(prefabName, Root);
        }

        /// <summary>
        /// 挂到指定父节点。没有预制就建一个空物体，Open 会把架子搭出来。
        /// </summary>
        private T SpawnView<T>(string prefabName, Transform parent) where T : Component
        {
            var prefab = Resources.Load<T>("Tzxc/UI/" + prefabName);
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab.gameObject, parent);
            }
            else
            {
                go = new GameObject(prefabName, typeof(RectTransform));
                go.transform.SetParent(parent, false);
                go.AddComponent<T>();
            }

            go.name = prefabName;
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            return go.GetComponent<T>();
        }

        /// <summary>
        /// 拆掉主画布下的主页、关卡和临时加载页。场景里的加载画布不在这里。
        /// </summary>
        public void CloseViews()
        {
            mHome = null;
            mGame = null;
            mLoading = null;
            for (var i = Root.childCount - 1; i >= 0; i--)
            {
                Kill(Root.GetChild(i).gameObject);
            }
        }

        /// <summary>
        /// 屏幕下方弹一句提示。
        /// </summary>
        public void Toast(string message, float seconds = 1.8f)
        {
            StartCoroutine(ToastRoutine(message, seconds));
        }

        /// <summary>
        /// 提示条停一会儿再淡出。中途被拆掉就结束。
        /// </summary>
        private IEnumerator ToastRoutine(string message, float seconds)
        {
            var size = ReferenceSize();
            var bar = TzxcUi.Image("Toast", Root, "land", new Color(0.16f, 0.12f, 0.1f, 0.88f));
            TzxcUi.Center(bar.rectTransform, size.x * 0.5f, size.y - 280f, 620f, 84f);
            bar.transform.SetAsLastSibling();
            var label = TzxcUi.Text("Label", bar.transform, message, 34, Color.white);
            TzxcUi.Stretch(label.rectTransform);
            var group = bar.gameObject.AddComponent<CanvasGroup>();
            yield return new WaitForSeconds(seconds);
            var elapsed = 0f;
            while (elapsed < 0.35f && bar != null)
            {
                elapsed += Time.deltaTime;
                group.alpha = 1f - elapsed / 0.35f;
                yield return null;
            }

            if (bar != null)
            {
                Destroy(bar.gameObject);
            }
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

        private int mRecoverShown = int.MinValue;

        /// <summary>
        /// 体力回点或倒计时秒数变了就刷新主页。框架也在这里 Tick。
        /// </summary>
        private void Update()
        {
            if (TzxcPlayerData.ApplyRecover() || RecoverLabelChanged())
            {
                if (mHome != null)
                {
                    mHome.Refresh();
                }
            }

            if (MyGame.G.IsReady)
            {
                MyGame.G.App.Update(Mathf.RoundToInt(Time.deltaTime * 1000f));
            }
        }

        /// <summary>
        /// 距离下一点体力的秒数变了才刷新，避免每帧重画主页。
        /// </summary>
        private bool RecoverLabelChanged()
        {
            if (mHome == null)
            {
                return false;
            }

            var seconds = TzxcPlayerData.SecondsUntilRecover();
            if (seconds == mRecoverShown)
            {
                return false;
            }

            mRecoverShown = seconds;
            return true;
        }

        /// <summary>
        /// 清掉入口持有的声音、缩略图、描边材质和框架。
        /// </summary>
        private void OnDestroy()
        {
            sInstance = null;
            TzxcAudio.Clear();
            TzxcLevelTexture.Clear();
            TzxcUi.ReleaseRuntime();
            MyGame.G.Destroy();
        }

        /// <summary>
        /// 关卡包优先 Resources，再走资源管理器，最后读工程里的 Levels.bytes。
        /// </summary>
        private void LoadPack()
        {
            if (Pack != null)
            {
                return;
            }

            byte[] bytes = null;
            var embedded = Resources.Load<TextAsset>("Tzxc/Levels");
            if (embedded != null)
            {
                bytes = embedded.bytes;
            }

            var resMgr = MyGame.G.ResMgr;
            if (bytes == null && resMgr != null)
            {
                var handle = resMgr.LoadResSync<TextAsset>("Assets/Games/TiaoZhanXiaoChu/Res/Levels.bytes");
                var asset = handle != null ? handle.Asset as TextAsset : null;
                if (asset != null)
                {
                    bytes = asset.bytes;
                }

                resMgr.Release(handle);
            }

            if (bytes == null)
            {
                try
                {
                    var path = Path.Combine(Application.dataPath, "Games", "TiaoZhanXiaoChu", "Res", "Levels.bytes");
                    if (File.Exists(path))
                    {
                        bytes = File.ReadAllBytes(path);
                    }
                }
                catch
                {
                    bytes = null;
                }
            }

            string error = null;
            Pack = bytes == null ? null : TzxcPack.Parse(bytes, out error);
            if (Pack == null)
            {
                Debug.LogError("[Tzxc] 关卡包读取失败：" + (error ?? "找不到 Levels.bytes"));
            }
        }

        /// <summary>
        /// 画布在参考分辨率下的宽高。比 16:9 高时宽度固定 1080，高度按屏幕拉长。
        /// </summary>
        public Vector2 ReferenceSize()
        {
            var width = Mathf.Max(1, Screen.width);
            var height = Mathf.Max(1, Screen.height);
            if (height / (float)width >= 1920f / 1080f)
            {
                return new Vector2(1080f, 1080f * height / width);
            }

            return new Vector2(1920f * width / height, 1920f);
        }

        /// <summary>
        /// 比 16:9 更高，按高屏锁宽度。
        /// </summary>
        private static bool ScreenIsTall()
        {
            var width = Mathf.Max(1, Screen.width);
            return Screen.height / (float)width >= 1920f / 1080f;
        }

        /// <summary>
        /// 建覆盖全屏的主画布。高屏锁宽，宽屏锁高。没有 EventSystem 就补一个。
        /// </summary>
        private void SetupCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Canvas = go.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Canvas.sortingOrder = 10;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            // 比 16:9 高的屏幕锁宽度，多出来的高度留给棋盘和底栏；更宽的屏幕锁高度，左右留边
            scaler.matchWidthOrHeight = ScreenIsTall() ? 0f : 1f;

            Root = (RectTransform)go.transform;
            Root.anchorMin = Vector2.zero;
            Root.anchorMax = Vector2.one;
            Root.offsetMin = Vector2.zero;
            Root.offsetMax = Vector2.zero;

            if (FindObjectOfType<EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                eventSystem.transform.SetParent(transform, false);
            }
        }

        /// <summary>
        /// 保证有主相机。界面走 Overlay，相机只负责纯色底。
        /// </summary>
        private void SetupCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                camera = go.GetComponent<Camera>();
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.82f, 0.72f, 0.63f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
        }
    }
}
