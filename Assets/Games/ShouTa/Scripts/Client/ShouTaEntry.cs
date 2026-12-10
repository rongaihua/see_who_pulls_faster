//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔入口。一局在这里，休息时把布局写入存档，路上的敌人不另存
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ShouTa.Common;

namespace ShouTa.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在打的那一局只有这一份。
    /// 存档里的 run 是休息时抄出去的布局，不是第二局。
    /// </summary>
    public sealed class ShouTaEntry : MonoBehaviour
    {

        private LineGame mGame;
        private int mEpoch;
        private int mNotedWave = -1;
        private bool mSettled;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;

        /// <summary>正在打的一局。主页上是 null。</summary>
        public LineGame Game => mGame;

        /// <summary>换界面就加一。旧界面看到对不上就不再推这一局。</summary>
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
            ShouTaSave.Load();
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

        /// <summary>回主页。正打到一半就留着上一波休息时的布局。</summary>
        public void ShowHome()
        {
            Persist();
            mGame = null;
            OpenView("Home");
            mView.AddComponent<ShouTaHomeView>().Init(this);
        }

        /// <summary>从这一张的第一波开一局。正在打的那张改走继续。</summary>
        public void StartMap(int index)
        {
            var data = ShouTaSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= LineMaps.Count)
            {
                return;
            }

            if (data.run != null && data.run.map == index)
            {
                ContinueRun();
                return;
            }

            Begin(index);
        }

        /// <summary>丢掉没打完的布局，把这一张从第一波再开。</summary>
        public void Restart()
        {
            var data = ShouTaSave.Data;
            var index = data != null && data.run != null ? data.run.map : 0;
            Begin(index);
        }

        /// <summary>接着存档里的布局。没有就不动。</summary>
        public void ContinueRun()
        {
            var run = ShouTaSave.Data != null ? ShouTaSave.Data.run : null;
            if (run == null || run.map < 0 || run.map >= LineMaps.Count)
            {
                return;
            }

            if (run.kinds == null || run.kinds.Length != LineMaps.Get(run.map).CellCount)
            {
                return;
            }

            mGame = new LineGame(run.map);
            mGame.Gold = run.gold;
            mGame.Lives = run.lives;
            mGame.RestAt(run.wave);
            var kinds = run.kinds;
            for (var i = 0; i < kinds.Length; i++)
            {
                mGame.PlaceSaved(i, kinds[i]);
            }

            mSettled = false;
            mNotedWave = mGame.Wave;
            OpenPlay();
        }

        private void Begin(int index)
        {
            var data = ShouTaSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= LineMaps.Count)
            {
                return;
            }

            mGame = new LineGame(index);
            mSettled = false;
            mNotedWave = mGame.Wave;
            SaveRun();
            OpenPlay();
        }

        /// <summary>推一拍。调用方在界面里按固定间隔来叫。</summary>
        public void Tick()
        {
            if (mGame == null)
            {
                return;
            }

            mGame.Tick();
            if (mGame.Phase == LineGame.PhaseWon || mGame.Phase == LineGame.PhaseLost)
            {
                Settle();
                return;
            }

            if (mGame.Phase == LineGame.PhaseBreak && mGame.Wave != mNotedWave)
            {
                mNotedWave = mGame.Wave;
                SaveRun();
            }
        }

        /// <summary>盖一座。休息时才把布局写回去。</summary>
        public bool Build(int col, int row, int kind)
        {
            if (mGame == null || !mGame.TryBuild(col, row, kind))
            {
                return false;
            }

            if (mGame.Phase == LineGame.PhaseBreak)
            {
                SaveRun();
            }

            return true;
        }

        /// <summary>拆掉一座。休息时才把布局写回去。</summary>
        public bool Sell(int col, int row)
        {
            if (mGame == null || !mGame.TrySell(col, row))
            {
                return false;
            }

            if (mGame.Phase == LineGame.PhaseBreak)
            {
                SaveRun();
            }

            return true;
        }

        /// <summary>休息时提前出下一波。</summary>
        public void SkipBreak()
        {
            if (mGame == null)
            {
                return;
            }

            mGame.SkipBreak();
        }

        private void OpenPlay()
        {
            OpenView("Play");
            mView.AddComponent<ShouTaPlayView>().Init(this);
        }

        private void Persist()
        {
            if (mGame == null || mSettled)
            {
                return;
            }

            if (mGame.Phase == LineGame.PhaseWon || mGame.Phase == LineGame.PhaseLost)
            {
                Settle();
                return;
            }

            if (mGame.Phase == LineGame.PhaseBreak)
            {
                SaveRun();
            }
        }

        private void SaveRun()
        {
            var data = ShouTaSave.Data;
            if (data == null || mGame == null)
            {
                return;
            }

            if (data.run == null)
            {
                data.run = new ShouTaRun();
            }

            var run = data.run;
            var map = mGame.MapIndex;
            run.map = map;
            run.wave = mGame.Wave;
            run.gold = mGame.Gold;
            run.lives = mGame.Lives;
            var cells = mGame.Map.CellCount;
            if (run.kinds == null || run.kinds.Length != cells)
            {
                run.kinds = new int[cells];
            }

            for (var i = 0; i < run.kinds.Length; i++)
            {
                run.kinds[i] = mGame.KindAt(i);
            }

            if (data.far != null && map >= 0 && map < data.far.Length && mGame.Reached > data.far[map])
            {
                data.far[map] = mGame.Reached;
            }

            ShouTaSave.Save();
        }

        private void Settle()
        {
            if (mSettled || mGame == null || ShouTaSave.Data == null)
            {
                return;
            }

            mSettled = true;
            var data = ShouTaSave.Data;
            var map = mGame.MapIndex;
            if (mGame.Phase == LineGame.PhaseWon)
            {
                data.wins++;
                if (data.held != null && map >= 0 && map < data.held.Length)
                {
                    data.held[map] = 1;
                }

                if (data.far != null && map >= 0 && map < data.far.Length)
                {
                    data.far[map] = LineCatalog.WaveCount;
                }

                if (data.unlocked == map + 1 && data.unlocked < LineMaps.Count)
                {
                    data.unlocked++;
                }
            }
            else if (data.far != null && map >= 0 && map < data.far.Length && mGame.Reached > data.far[map])
            {
                data.far[map] = mGame.Reached;
                data.losses++;
            }
            else
            {
                data.losses++;
            }

            data.run = null;
            ShouTaSave.Save();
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
            ShouTaUi.Stretch((RectTransform)mView.transform);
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
            mCamera.backgroundColor = new Color(0.08f, 0.10f, 0.12f);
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
            ShouTaUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
