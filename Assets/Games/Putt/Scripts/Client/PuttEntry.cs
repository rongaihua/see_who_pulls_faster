//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 推杆入口。球在这里，记分卡只在打完一洞时写，中途离开这一洞重开
//---

using Putt.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Putt.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在打的那颗球只有这一份。
    /// 存档是记分卡，不另存一份球。
    /// </summary>
    public sealed class PuttEntry : MonoBehaviour
    {

        private PuttBall mBall;
        private PuttHole mCourse;
        private int mHole;
        private int mStrokes;
        private bool mPlaying;
        private bool mClosed;
        private int mEpoch;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;

        /// <summary>正在打的球。主页上不算在打。</summary>
        public PuttBall Ball => mBall;

        /// <summary>当前洞。主页上可能还留着上一洞，用 Playing 判断。</summary>
        public PuttHole Hole => mCourse;

        /// <summary>从 0 开始的洞号。</summary>
        public int HoleIndex => mHole;

        /// <summary>这一洞已经打出的杆数。</summary>
        public int Strokes => mStrokes;

        /// <summary>正在一洞里。主页上是 false。</summary>
        public bool Playing => mPlaying;

        /// <summary>这一洞已经进了，或者收杆了。</summary>
        public bool Closed => mClosed;

        /// <summary>换界面就加一。旧界面看到对不上就不再推这颗球。</summary>
        public int Epoch => mEpoch;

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
            PuttSave.Load();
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

        /// <summary>回记分卡。没打完的这一洞不记，下次重开。</summary>
        public void ShowHome()
        {
            mPlaying = false;
            mClosed = false;
            OpenView("Home");
            mView.AddComponent<PuttHomeView>().Init(this);
        }

        /// <summary>从发球点打这一洞。还没解开就不动。</summary>
        public void OpenHole(int index)
        {
            var data = PuttSave.Data;
            if (data == null || index < 0 || index >= data.unlocked)
            {
                return;
            }

            mHole = index;
            mCourse = PuttHoles.Get(index);
            mStrokes = 0;
            mClosed = false;
            mPlaying = true;
            PuttSim.Tee(mCourse, ref mBall);
            OpenView("Play");
            mView.AddComponent<PuttPlayView>().Init(this);
        }

        /// <summary>同一洞放回发球点。已经记下的杆数不改。</summary>
        public void RestartHole()
        {
            if (!mPlaying || mCourse == null)
            {
                return;
            }

            mStrokes = 0;
            mClosed = false;
            PuttSim.Tee(mCourse, ref mBall);
        }

        /// <summary>打完了才去下一洞。最后一洞回到记分卡。</summary>
        public void NextHole()
        {
            if (!mClosed)
            {
                return;
            }

            var next = mHole + 1;
            var data = PuttSave.Data;
            if (next < PuttHoles.Count && data != null && next < data.unlocked)
            {
                OpenHole(next);
                return;
            }

            ShowHome();
        }

        /// <summary>推一拍。调用方按固定间隔来叫。</summary>
        public void Tick()
        {
            if (!mPlaying || mClosed || mCourse == null)
            {
                return;
            }

            PuttSim.Tick(mCourse, ref mBall);
            if (mBall.Sunk)
            {
                Close(mStrokes);
                return;
            }

            if (mStrokes >= PuttHoles.StrokeCap && mBall.Stopped)
            {
                Close(PuttHoles.StrokeCap);
            }
        }

        /// <summary>停稳时击出。角度是弧度，0 向右。球已经在走就不动。</summary>
        public bool Shoot(float angle, float speed)
        {
            if (!mPlaying || mClosed || mCourse == null || mBall.Sunk || !mBall.Stopped)
            {
                return false;
            }

            if (mStrokes >= PuttHoles.StrokeCap)
            {
                return false;
            }

            if (speed > PuttSim.MaxLaunch)
            {
                speed = PuttSim.MaxLaunch;
            }

            PuttSim.Launch(ref mBall, angle, speed);
            if (mBall.Stopped)
            {
                return false;
            }

            mStrokes++;
            return true;
        }

        private void Close(int strokes)
        {
            if (mClosed)
            {
                return;
            }

            mClosed = true;
            PuttSave.Mark(mHole, strokes);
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
            PuttUi.Stretch((RectTransform)mView.transform);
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
            mCamera.backgroundColor = new Color(0.06f, 0.14f, 0.09f);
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
            PuttUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
