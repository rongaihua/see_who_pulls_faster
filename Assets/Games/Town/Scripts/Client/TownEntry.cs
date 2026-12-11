//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营入口。一局在这里，离开时把建筑和库存写入存档，人的位置不另存
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Town.Common;

namespace Town.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在经营的那一局只有这一份。
    /// 存档里的 run 是离开时抄出去的建筑，不是第二局。
    /// </summary>
    public sealed class TownEntry : MonoBehaviour
    {

        private TownGame mGame;
        private int mEpoch;
        private bool mSettled;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Texture2D mDiamondTex;
        private Camera mCamera;

        /// <summary>正在经营的一局。主页上是 null。</summary>
        public TownGame Game => mGame;

        /// <summary>换界面就加一。旧界面看到对不上就不再推这一局。</summary>
        public int Epoch => mEpoch;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

        /// <summary>菱形地块。离开时销毁。</summary>
        public Sprite Diamond { get; private set; }

        private void Awake()
        {
            MyGame.HubEntry.UseLandscape();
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
            Diamond = MakeDiamond();
            SetupCamera();
            SetupCanvas();
            TownSave.Load();
            ShowHome();
        }

        private void OnDestroy()
        {
            Persist();
            if (Sprite != null)
            {
                Destroy(Sprite);
            }

            if (Diamond != null)
            {
                Destroy(Diamond);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }

            if (mDiamondTex != null)
            {
                Destroy(mDiamondTex);
            }

            MyGame.G.Destroy();
        }

        /// <summary>回主页。正经营到一半就把建筑留下。</summary>
        public void ShowHome()
        {
            Persist();
            mGame = null;
            OpenView("Home");
            mView.AddComponent<TownHomeView>().Init(this);
        }

        /// <summary>从这一张的空地开一局。正在经营的那张改走继续。</summary>
        public void StartMap(int index)
        {
            var data = TownSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= TownMaps.Count)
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

        /// <summary>丢掉没打完的布局，把这一张重新铺开。</summary>
        public void Restart()
        {
            var data = TownSave.Data;
            var index = data != null && data.run != null ? data.run.map : 0;
            Begin(index);
        }

        /// <summary>接着存档里的布局。没有就不动。</summary>
        public void ContinueRun()
        {
            var run = TownSave.Data != null ? TownSave.Data.run : null;
            if (run == null || run.map < 0 || run.map >= TownMaps.Count)
            {
                return;
            }

            if (run.kinds == null || run.hunger == null || run.level == null ||
                run.kinds.Length != TownGame.CellCount || run.hunger.Length != TownGame.CellCount ||
                run.level.Length != TownGame.CellCount)
            {
                return;
            }

            mGame = new TownGame(run.map);
            mGame.Read(run.kinds, run.hunger, run.level, run.gold, run.food, run.water, run.goods, run.timber,
                run.clay, run.trade, run.month);
            mSettled = false;
            OpenPlay();
        }

        /// <summary>居民走一步。界面按固定间隔来叫。</summary>
        public void Step()
        {
            if (mGame == null || mSettled)
            {
                return;
            }

            var closed = mGame.Step();
            if (mGame.Phase != TownGame.PhasePlay)
            {
                Settle();
                return;
            }

            if (closed)
            {
                SaveRun();
            }
        }

        /// <summary>在选中的格子上盖。盖上就写入存档。</summary>
        public bool Place(int cell, int kind)
        {
            if (mGame == null || !mGame.TryPlace(kind, cell))
            {
                return false;
            }

            SaveRun();
            return true;
        }

        /// <summary>卖掉这一格。卖掉就写入存档。</summary>
        public bool Sell(int cell)
        {
            if (mGame == null || !mGame.TrySell(cell))
            {
                return false;
            }

            SaveRun();
            return true;
        }

        private void Begin(int index)
        {
            var data = TownSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= TownMaps.Count)
            {
                return;
            }

            mGame = new TownGame(index);
            mSettled = false;
            SaveRun();
            OpenPlay();
        }

        private void OpenPlay()
        {
            OpenView("Play");
            mView.AddComponent<TownPlayView>().Init(this);
        }

        private void Persist()
        {
            if (mGame == null || mSettled)
            {
                return;
            }

            if (mGame.Phase != TownGame.PhasePlay)
            {
                Settle();
                return;
            }

            SaveRun();
        }

        private void SaveRun()
        {
            var data = TownSave.Data;
            if (data == null || mGame == null)
            {
                return;
            }

            if (data.run == null)
            {
                data.run = new TownRun();
            }

            var run = data.run;
            run.map = mGame.MapIndex;
            run.month = mGame.Month;
            run.gold = mGame.Gold;
            run.food = mGame.Food;
            run.water = mGame.Water;
            run.goods = mGame.Goods;
            run.timber = mGame.Timber;
            run.clay = mGame.Clay;
            run.trade = mGame.Trade;
            if (run.kinds == null || run.kinds.Length != TownGame.CellCount)
            {
                run.kinds = new int[TownGame.CellCount];
            }

            if (run.hunger == null || run.hunger.Length != TownGame.CellCount)
            {
                run.hunger = new int[TownGame.CellCount];
            }

            if (run.level == null || run.level.Length != TownGame.CellCount)
            {
                run.level = new int[TownGame.CellCount];
            }

            mGame.Write(run.kinds, run.hunger, run.level);
            TownSave.Save();
        }

        private void Settle()
        {
            if (mSettled || mGame == null || TownSave.Data == null)
            {
                return;
            }

            mSettled = true;
            var data = TownSave.Data;
            var map = mGame.MapIndex;
            if (mGame.Phase == TownGame.PhaseWon)
            {
                data.wins++;
                if (data.held != null && map >= 0 && map < data.held.Length)
                {
                    data.held[map] = 1;
                }

                if (data.unlocked < map + 2 && data.unlocked < TownMaps.Count)
                {
                    data.unlocked = map + 2;
                }
            }
            else
            {
                data.losses++;
            }

            data.run = null;
            TownSave.Save();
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
            TownUi.Stretch((RectTransform)mView.transform);
        }

        private Sprite MakeDiamond()
        {
            const int width = 64;
            const int height = 32;
            mDiamondTex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color32[width * height];
            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var nx = (x + 0.5f) / width * 2f - 1f;
                    var ny = (y + 0.5f) / height * 2f - 1f;
                    var inside = Mathf.Abs(nx) + Mathf.Abs(ny) <= 1f;
                    pixels[y * width + x] = inside
                        ? new Color32(255, 255, 255, 255)
                        : new Color32(0, 0, 0, 0);
                }
            }

            mDiamondTex.SetPixels32(pixels);
            mDiamondTex.Apply(false, true);
            return Sprite.Create(mDiamondTex, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 64f);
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
            mCamera.backgroundColor = new Color(0.10f, 0.14f, 0.12f);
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
            TownUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
