//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 客户端入口
//---------------------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

namespace SeeWho.Client
{
    /// <summary>
    /// 客户端入口，挂在 entry_SeeWho 场景的 Entry 物体上。
    /// 目前只负责初始化 libra 的 App 和准备相机，玩法后面再挂到 Main 模块上。
    /// </summary>
    public class GameEntry : MonoBehaviour
    {
        /// <summary>
        /// 当前实例
        /// </summary>
        private static GameEntry sInstance;

        /// <summary>
        /// 当前实例
        /// </summary>
        public static GameEntry Instance => sInstance;

        /// <summary>
        /// 主相机
        /// </summary>
        public Camera MainCamera { get; private set; }

        /// <summary>
        /// 游戏界面
        /// </summary>
        public GameView View { get; private set; }

        /// <summary>
        /// 入口页的画布（背景、标题、开始按钮都摆在这上面，序列化在 entry_SeeWho.unity 里）
        /// </summary>
        [SerializeField]
        private GameObject mEntryCanvas;

        /// <summary>
        /// 唤醒：入口页本身就在场景里，这里只初始化 libra 和相机
        /// </summary>
        private void Awake()
        {
            sInstance = this;
            MyGame.HubEntry.UsePortrait();
            MyGame.G.Init();
            FitEntryCanvas();
            SetupCamera();
            EnsureHubBack();
            PlayBgm();
        }

        /// <summary>
        /// 车运的背景音乐。有选择用选择，没有就随机。声源跟着这个入口拆掉。
        /// </summary>
        private void PlayBgm()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.clip = MyGame.HubBgm.Clip(MyGame.HubBgm.Game.SeeWho);
            if (source.clip != null)
            {
                source.Play();
            }
        }

        /// <summary>
        /// 入口页左上角的返回。场景里没有这颗按钮时补一颗，点了回总入口。
        /// </summary>
        private void EnsureHubBack()
        {
            if (mEntryCanvas == null || mEntryCanvas.transform.Find("BackHub") != null)
            {
                return;
            }

            var start = mEntryCanvas.transform.Find("Start");
            var startImage = start != null ? start.GetComponent<Image>() : null;
            var sample = start != null ? start.GetComponentInChildren<Text>() : null;
            var button = UiKit.CreateButton(mEntryCanvas.transform, "BackHub", "返回", 36,
                new Color(0.10f, 0.13f, 0.20f, 0.92f),
                startImage != null ? startImage.sprite : null,
                Color.white,
                sample != null ? sample.font : null,
                MyGame.HubEntry.OpenHub);
            UiKit.Place((RectTransform)button.transform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(120f, -90f), new Vector2(180f, 78f));
        }

        /// <summary>
        /// 入口页点“开始游戏”：收起入口页，建游戏界面，停在“第 N 关”主页
        /// </summary>
        public void OnStartClicked()
        {
            if (mEntryCanvas != null)
            {
                mEntryCanvas.SetActive(false);
            }

            CreateView();
            View.ShowHome();
        }

        /// <summary>
        /// 建界面，重复调用直接返回
        /// </summary>
        private void CreateView()
        {
            if (View != null)
            {
                return;
            }

            var viewObject = new GameObject("GameView");
            viewObject.transform.SetParent(transform, false);
            View = viewObject.AddComponent<GameView>();
        }

        /// <summary>
        /// 开第几关
        /// </summary>
        /// <param name="number">关号</param>
        public void StartGame(int number)
        {
            CreateView();
            View.StartGame(number);
        }

        /// <summary>
        /// 每帧
        /// </summary>
        private void Update()
        {
            if (MyGame.G.IsReady)
            {
                MyGame.G.App.Update(Mathf.RoundToInt(Time.deltaTime * 1000f));
            }
        }

        /// <summary>
        /// 销毁
        /// </summary>
        private void OnDestroy()
        {
            sInstance = null;
            MyGame.G.Destroy();
        }

        /// <summary>
        /// 入口页按竖屏参考分辨率扩展。场景里原来按宽高各一半匹配，横屏会裁掉两侧。
        /// </summary>
        private void FitEntryCanvas()
        {
            if (mEntryCanvas == null)
            {
                return;
            }

            var scaler = mEntryCanvas.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                return;
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        /// <summary>
        /// 准备正交相机
        /// </summary>
        private void SetupCamera()
        {
            var mainCamera = Camera.main;
            if (!mainCamera)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            mainCamera.orthographic = true;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.07f, 0.08f, 0.11f);
            mainCamera.nearClipPlane = 0.1f;
            mainCamera.farClipPlane = 100f;
            MainCamera = mainCamera;
        }
    }
}
