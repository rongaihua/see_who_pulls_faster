//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 蹬墙入口。身体在这里，主页和局内轮流换，进度只记解锁
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WallKick.Common;

namespace WallKick.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。这一关的身体只有这一份。
    /// 存档只记解锁到第几关，不抄一份位置。
    /// </summary>
    public sealed class WallEntry : MonoBehaviour
    {

        private WallBody mBody;
        private WallLevel mLevel;
        private int mIndex;
        private int mEpoch;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;

        /// <summary>这一关。主页上仍可能留着上一关，局内才读它。</summary>
        public WallLevel Level => mLevel;

        /// <summary>当前关的下标。</summary>
        public int Index => mIndex;

        /// <summary>换界面就加一。旧界面看到对不上就不再推身体。</summary>
        public int Epoch => mEpoch;

        /// <summary>身体中心，像素，向右。</summary>
        public float X => mBody.X;

        /// <summary>身体中心，像素，向上。</summary>
        public float Y => mBody.Y;

        /// <summary>掉下去或碰到刺。</summary>
        public bool Dead => mBody.Dead;

        /// <summary>碰到终点。</summary>
        public bool Won => mBody.Won;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

        private void Awake()
        {
            MyGame.HubEntry.UsePortrait();
            MyGame.G.Init();
            Font = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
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
            mPixel.Apply(false, true);
            Sprite = Sprite.Create(mPixel, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
            SetupCamera();
            SetupCanvas();
            WallSave.Load(WallLevels.Count);
            ShowHome();
        }

        private void OnDestroy()
        {
            if (Sprite != null)
            {
                Destroy(Sprite);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }

            MyGame.G.Destroy();
        }

        /// <summary>回主页。身体留在这一关的出生逻辑里，下次进关会重放。</summary>
        public void ShowHome()
        {
            OpenView("Home");
            mView.AddComponent<WallHomeView>().Init(this);
        }

        /// <summary>从这一关的出生点开始。没解锁就不动。</summary>
        public void StartLevel(int index)
        {
            if (!WallSave.IsUnlocked(index))
            {
                return;
            }

            mIndex = index;
            mLevel = WallLevels.Get(index);
            WallSim.Spawn(mLevel, ref mBody);
            OpenView("Play");
            mView.AddComponent<WallPlayView>().Init(this);
        }

        /// <summary>这一关重新从出生点开始。不改解锁。</summary>
        public void Restart()
        {
            if (mLevel == null)
            {
                return;
            }

            WallSim.Spawn(mLevel, ref mBody);
        }

        /// <summary>推一拍。调用方拿着方向和跳跃。</summary>
        public void Tick(int dir, bool jumpDown, bool jumpHeld)
        {
            if (mLevel == null)
            {
                return;
            }

            WallSim.Tick(mLevel, ref mBody, dir, jumpDown, jumpHeld);
        }

        /// <summary>到达终点。已经解锁的不会被拉回去。</summary>
        public void MarkCleared()
        {
            WallSave.MarkWin(mIndex, WallLevels.Count);
        }

        /// <summary>下一关已经解锁。</summary>
        public bool HasNext()
        {
            return mIndex + 1 < WallLevels.Count && WallSave.IsUnlocked(mIndex + 1);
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
            var rect = (RectTransform)mView.transform;
            WallUi.Stretch(rect);
        }

        private void SetupCamera()
        {
            mCamera = Camera.main;
            if (mCamera == null)
            {
                return;
            }

            mCamera.orthographic = true;
            mCamera.clearFlags = CameraClearFlags.SolidColor;
            mCamera.backgroundColor = new Color(0.10f, 0.12f, 0.16f);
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
            WallUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
