//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》客户端入口：读关卡包、建画布、主页/游戏之间切换
//---------------------------------------------------------------------------------------

using System.Collections;
using System.IO;
using Tzxc.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 挂在 entry 场景的 Entry 物体上。
    /// </summary>
    public sealed class TzxcGameEntry : MonoBehaviour
    {
        private static TzxcGameEntry sInstance;

        public static TzxcGameEntry Instance => sInstance;

        public static TzxcPack Pack { get; private set; }

        public RectTransform Root { get; private set; }
        public Canvas Canvas { get; private set; }

        private TzxcHomeView mHome;
        private TzxcGameView mGame;
        private TzxcLoadingView mLoading;
        private int mLastLevel = 1;

        /// <summary>
        /// 初始化 libra、相机、画布。
        /// </summary>
        private void Awake()
        {
            sInstance = this;
            if (Application.isPlaying)
            {
                MyGame.G.Init();
            }

            TzxcPlayerData.Load();
            var audio = gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            TzxcAudio.Bind(audio);
            SetupCamera();
            SetupCanvas();
            LoadPack();

            var level = Pack != null && Pack.Levels.Count > 0 ? Pack.Levels[TzxcPlayerData.MaxLevelIndex] : null;
            if (level != null)
            {
                mLastLevel = level.Number;
            }

            if (Application.isPlaying)
            {
                ShowLoading();
                TzxcAudio.PlayHome();
                StartCoroutine(Boot());
            }
            else
            {
                ShowHome();
            }
        }

        /// <summary>
        /// 关卡包在 Awake 里已经读完。进度条只为把原版加载图留在屏幕上。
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

            if (mLoading != null)
            {
                ShowHome();
            }
        }

        public void DebugShowLoading()
        {
            ShowLoading();
        }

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

        public void RestartLevel()
        {
            StartLevel(mLastLevel);
        }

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
            var prefab = Resources.Load<T>("Tzxc/UI/" + prefabName);
            // Home/Game 的架子跟着代码走，避免旧预制缺少新控件或页签状态
            if (prefabName != "LoadingView")
            {
                prefab = null;
            }
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab.gameObject, Root);
            }
            else
            {
                go = new GameObject(prefabName, typeof(RectTransform));
                go.transform.SetParent(Root, false);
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

        private void OnDestroy()
        {
            sInstance = null;
            TzxcAudio.Clear();
            MyGame.G.Destroy();
        }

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

        private static bool ScreenIsTall()
        {
            var width = Mathf.Max(1, Screen.width);
            return Screen.height / (float)width >= 1920f / 1080f;
        }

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
