//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢入口。一局在这里，主页和局内轮流换，离开时把这一局写入存档
//---

using LittleRogue.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LittleRogue.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在打的那一局只有这一份。
    /// 存档里的 run 是离开时抄出去的快照，不是第二局。
    /// </summary>
    public sealed class RogueEntry : MonoBehaviour
    {

        private RogueGame mGame;
        private System.Random mRandom;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;
        private bool mSettled;
        private int mNotedFloor = -1;

        /// <summary>正在打的一局。主页上是 null。</summary>
        public RogueGame Game => mGame;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

        private void Awake()
        {
            MyGame.HubEntry.UseLandscape();
            MyGame.G.Init();
            mRandom = new System.Random();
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
            RogueSave.Load();
            ShowHome();
        }

        private void OnDestroy()
        {
            Persist();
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

        /// <summary>回主页。没死就先把这一局抄进存档。</summary>
        public void ShowHome()
        {
            Persist();
            mGame = null;
            OpenView("Home");
            mView.AddComponent<RogueHomeView>().Init(this);
        }

        /// <summary>丢掉没打完的进度，从第一层再开。</summary>
        public void StartNew()
        {
            mGame = new RogueGame(mRandom.Next(1, int.MaxValue));
            mSettled = false;
            mNotedFloor = mGame.FloorIndex;
            if (mGame.Dead)
            {
                Settle();
            }
            else
            {
                SaveRun();
            }

            OpenPlay();
        }

        /// <summary>接着存档里的那一局。没有存档就不动。</summary>
        public void ContinueRun()
        {
            var run = RogueSave.Data != null ? RogueSave.Data.run : null;
            if (run == null)
            {
                return;
            }

            mGame = new RogueGame(run);
            mSettled = false;
            mNotedFloor = mGame.FloorIndex;
            if (mGame.Dead || mGame.Won)
            {
                Settle();
            }

            OpenPlay();
        }

        /// <summary>走完一拍之后记层数。死了或通关就结算，换层才把整局写回去。</summary>
        public void Notify()
        {
            if (mGame == null)
            {
                return;
            }

            if (mGame.Dead || mGame.Won)
            {
                Settle();
                return;
            }

            if (mGame.FloorIndex != mNotedFloor)
            {
                mNotedFloor = mGame.FloorIndex;
                SaveRun();
            }
        }

        private void OpenPlay()
        {
            OpenView("Play");
            mView.AddComponent<RoguePlayView>().Init(this);
        }

        private void Persist()
        {
            if (mGame == null || RogueSave.Data == null)
            {
                return;
            }

            if (mGame.Dead || mGame.Won)
            {
                Settle();
                return;
            }

            SaveRun();
        }

        private void SaveRun()
        {
            var data = RogueSave.Data;
            if (data.run == null)
            {
                data.run = new RogueRun();
            }

            mGame.Fill(data.run);
            var depth = mGame.FloorIndex + 1;
            if (depth > data.best)
            {
                data.best = depth;
            }

            RogueSave.Save();
        }

        private void Settle()
        {
            if (mSettled || mGame == null || RogueSave.Data == null)
            {
                return;
            }

            mSettled = true;
            var data = RogueSave.Data;
            var depth = mGame.FloorIndex + 1;
            if (mGame.Won)
            {
                data.wins++;
                data.best = RogueCatalog.Floors;
            }
            else if (mGame.Dead)
            {
                data.deaths++;
                if (depth > data.best)
                {
                    data.best = depth;
                }
            }

            data.run = null;
            RogueSave.Save();
        }

        private void OpenView(string name)
        {
            if (mView != null)
            {
                Destroy(mView);
                mView = null;
            }

            mView = new GameObject(name, typeof(RectTransform));
            mView.transform.SetParent(mRoot, false);
            var rect = (RectTransform)mView.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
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
            mCamera.backgroundColor = new Color(0.08f, 0.07f, 0.06f);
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
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            mRoot = (RectTransform)go.transform;
            mRoot.anchorMin = Vector2.zero;
            mRoot.anchorMax = Vector2.one;
            mRoot.offsetMin = Vector2.zero;
            mRoot.offsetMax = Vector2.zero;
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
