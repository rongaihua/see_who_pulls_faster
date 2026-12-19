//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊入口。竖屏，主页和局内轮流换
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WanBuGuo.Common;

namespace WanBuGuo.Client
{

    /// <summary>挂在入口场景。关卡文本打开时读一次，局面留在这一份盘面上。</summary>
    public sealed class WanEntry : MonoBehaviour
    {

        private readonly WanArt mArt = new WanArt();
        private readonly WanAudio mAudio = new WanAudio();
        private WanBoard mBoard;
        private int mIndex;
        private int mEpoch;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Texture2D mCircle;

        /// <summary>字体。</summary>
        public Font Font { get; private set; }

        /// <summary>白块。缺图时用。</summary>
        public Sprite Pixel { get; private set; }

        /// <summary>圆角接头。</summary>
        public Sprite Circle { get; private set; }

        /// <summary>图。</summary>
        public WanArt Art => mArt;

        /// <summary>声音。</summary>
        public WanAudio Audio => mAudio;

        /// <summary>当前盘面。</summary>
        public WanBoard Board => mBoard;

        /// <summary>当前关下标。</summary>
        public int Index => mIndex;

        /// <summary>换界面加一。</summary>
        public int Epoch => mEpoch;

        private void Awake()
        {
            MyGame.HubEntry.UsePortrait();
            MyGame.G.Init();
            Font = Resources.Load<Font>("WanBuGuo/Font/Game012");
            if (Font == null)
            {
                Font = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            }

            if (Font == null)
            {
                Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            mPixel = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var fill = new Color32(255, 255, 255, 255);
            var pixels = new Color32[16];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = fill;
            }

            mPixel.SetPixels32(pixels);
            mPixel.filterMode = FilterMode.Point;
            mPixel.Apply(false, true);
            Pixel = Sprite.Create(mPixel, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
            mCircle = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var circlePixels = new Color32[64 * 64];
            for (var y = 0; y < 64; y++)
            {
                for (var x = 0; x < 64; x++)
                {
                    var dx = x + 0.5f - 32f;
                    var dy = y + 0.5f - 32f;
                    var d = Mathf.Sqrt(dx * dx + dy * dy);
                    var a = Mathf.Clamp01(31.2f - d);
                    circlePixels[y * 64 + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }

            mCircle.SetPixels32(circlePixels);
            mCircle.filterMode = FilterMode.Bilinear;
            mCircle.Apply(false, true);
            Circle = Sprite.Create(mCircle, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 64f);
            mArt.Load();
            var text = Resources.Load<TextAsset>("WanBuGuo/levels");
            WanLevels.Load(text == null ? string.Empty : text.text);
            mBoard = new WanBoard(280, 80 * 80);
            SetupCamera();
            SetupCanvas();
            mAudio.Bind(gameObject);
            WanSave.Load(WanLevels.Count);
            mAudio.ApplyMusic();
            ShowHome();
        }

        private void OnDestroy()
        {
            if (Pixel != null)
            {
                Destroy(Pixel);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }

            if (Circle != null)
            {
                Destroy(Circle);
            }

            if (mCircle != null)
            {
                Destroy(mCircle);
            }

            MyGame.G.Destroy();
        }

        /// <summary>回主页。</summary>
        public void ShowHome()
        {
            OpenView("Home");
            mView.AddComponent<WanHomeView>().Init(this);
        }

        /// <summary>开一关。</summary>
        public void StartLevel(int index)
        {
            if (!WanSave.IsUnlocked(index) || index < 0 || index >= WanLevels.Count)
            {
                return;
            }

            mIndex = index;
            if (!mBoard.Load(WanLevels.Get(index)))
            {
                Debug.LogError("[WanBuGuo] 关卡展不开：" + WanLevels.Get(index).Stage);
                return;
            }

            OpenView("Play");
            mView.AddComponent<WanPlayView>().Init(this);
        }

        /// <summary>重开这一关。</summary>
        public void Restart()
        {
            StartLevel(mIndex);
        }

        /// <summary>通过后记下进度。</summary>
        public void MarkCleared()
        {
            WanSave.MarkWin(mIndex, WanLevels.Count);
        }

        /// <summary>还有下一关并且已解锁。</summary>
        public bool HasNext()
        {
            return mIndex + 1 < WanLevels.Count && WanSave.IsUnlocked(mIndex + 1);
        }

        /// <summary>回总入口。</summary>
        public void LeaveHub()
        {
            MyGame.HubEntry.UsePortrait();
            SceneManager.LoadScene(MyGame.HubEntry.HubScene, LoadSceneMode.Single);
        }

        private void OpenView(string name)
        {
            mEpoch++;
            if (mView != null)
            {
                Destroy(mView);
                mView = null;
            }

            mView = new GameObject(name, typeof(RectTransform));
            mView.transform.SetParent(mRoot, false);
            WanUi.Stretch((RectTransform)mView.transform);
        }

        private void SetupCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.965f, 0.945f, 0.886f);
        }

        private void SetupCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            mRoot = (RectTransform)go.transform;
            WanUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
