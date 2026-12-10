//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇入口。一局在这里，离开时把兵抄进存档
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ZaoYu.Common;

namespace ZaoYu.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在打的那一局只有这一份。
    /// 存档里的 run 是离开时抄出去的兵，不是第二局。
    /// </summary>
    public sealed class ZaoYuEntry : MonoBehaviour
    {

        private ZaoYuGame mGame;
        private int mEpoch;
        private bool mSettled;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;

        /// <summary>正在打的一局。主页上是 null。</summary>
        public ZaoYuGame Game => mGame;

        /// <summary>换界面就加一。旧界面看到对不上就不再推这一局。</summary>
        public int Epoch => mEpoch;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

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
            SetupCamera();
            SetupCanvas();
            ZaoYuSave.Load();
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

        /// <summary>回主页。正打到一半就把兵留下。</summary>
        public void ShowHome()
        {
            Persist();
            mGame = null;
            OpenView("Home");
            mView.AddComponent<ZaoYuHomeView>().Init(this);
        }

        /// <summary>从这一张的开局重打。正在打的那张改走继续。</summary>
        public void StartMap(int index)
        {
            var data = ZaoYuSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= ZaoYuMaps.Count)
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

        /// <summary>丢掉没打完的兵，把这一张重新摆开。</summary>
        public void Restart()
        {
            var data = ZaoYuSave.Data;
            var index = data != null && data.run != null ? data.run.map : 0;
            Begin(index);
        }

        /// <summary>接着存档里的兵。没有就不动。</summary>
        public void ContinueRun()
        {
            var run = ZaoYuSave.Data != null ? ZaoYuSave.Data.run : null;
            if (run == null || run.map < 0 || run.map >= ZaoYuMaps.Count)
            {
                return;
            }

            mGame = new ZaoYuGame(run.map);
            mGame.Read(run.turn, run.side, run.kind, run.team, run.x, run.y, run.hp, run.acted, run.moved, run.steps);
            mSettled = false;
            if (mGame.Side == ZaoYuCatalog.TeamEnemy && mGame.Phase == ZaoYuCatalog.PhasePlay)
            {
                RunEnemy();
            }

            if (mGame.Phase != ZaoYuCatalog.PhasePlay)
            {
                Settle();
            }
            else
            {
                SaveRun();
            }

            OpenPlay();
        }

        /// <summary>选中的这支走到这一格。</summary>
        public bool Move(int unit, int cell)
        {
            if (mGame == null || mGame.TryMove(unit, cell) != ZaoYuCatalog.ActOk)
            {
                return false;
            }

            AfterAct();
            return true;
        }

        /// <summary>选中的这支打那一支。</summary>
        public bool Attack(int unit, int target)
        {
            if (mGame == null || mGame.TryAttack(unit, target) != ZaoYuCatalog.ActOk)
            {
                return false;
            }

            AfterAct();
            return true;
        }

        /// <summary>选中的这支这一回合不再动。</summary>
        public bool Wait(int unit)
        {
            if (mGame == null || mGame.TryWait(unit) != ZaoYuCatalog.ActOk)
            {
                return false;
            }

            AfterAct();
            return true;
        }

        /// <summary>结束你的回合，对方立刻走完。</summary>
        public void FinishTurn()
        {
            if (mGame == null || mSettled || mGame.Phase != ZaoYuCatalog.PhasePlay ||
                mGame.Side != ZaoYuCatalog.TeamPlayer)
            {
                return;
            }

            mGame.EndTurn();
            RunEnemy();
            AfterAct();
        }

        private void Begin(int index)
        {
            var data = ZaoYuSave.Data;
            if (data == null || index < 0 || index >= data.unlocked || index >= ZaoYuMaps.Count)
            {
                return;
            }

            mGame = new ZaoYuGame(index);
            mSettled = false;
            SaveRun();
            OpenPlay();
        }

        private void RunEnemy()
        {
            var guard = 0;
            while (mGame != null && mGame.Phase == ZaoYuCatalog.PhasePlay &&
                   mGame.Side == ZaoYuCatalog.TeamEnemy && guard < 8)
            {
                guard++;
                ZaoYuAi.Act(mGame, ZaoYuAi.Careful);
                if (mGame.Phase != ZaoYuCatalog.PhasePlay)
                {
                    return;
                }

                mGame.EndTurn();
            }
        }

        private void AfterAct()
        {
            if (mGame == null || mSettled)
            {
                return;
            }

            if (mGame.Phase != ZaoYuCatalog.PhasePlay)
            {
                Settle();
                return;
            }

            SaveRun();
        }

        private void OpenPlay()
        {
            OpenView("Play");
            mView.AddComponent<ZaoYuPlayView>().Init(this);
        }

        private void Persist()
        {
            if (mGame == null || mSettled)
            {
                return;
            }

            if (mGame.Phase != ZaoYuCatalog.PhasePlay)
            {
                Settle();
                return;
            }

            SaveRun();
        }

        private void SaveRun()
        {
            var data = ZaoYuSave.Data;
            if (data == null || mGame == null || mGame.MapIndex < 0)
            {
                return;
            }

            if (data.run == null)
            {
                data.run = new ZaoYuRun();
            }

            var run = data.run;
            run.map = mGame.MapIndex;
            run.turn = mGame.Turn;
            run.side = mGame.Side;
            var count = mGame.UnitCount;
            if (run.kind == null || run.kind.Length != count)
            {
                run.kind = new int[count];
                run.team = new int[count];
                run.x = new int[count];
                run.y = new int[count];
                run.hp = new int[count];
                run.acted = new int[count];
                run.moved = new int[count];
                run.steps = new int[count];
            }

            mGame.Write(run.kind, run.team, run.x, run.y, run.hp, run.acted, run.moved, run.steps);
            ZaoYuSave.Save();
        }

        private void Settle()
        {
            if (mSettled || mGame == null || ZaoYuSave.Data == null)
            {
                return;
            }

            mSettled = true;
            var data = ZaoYuSave.Data;
            var map = mGame.MapIndex;
            if (mGame.Phase == ZaoYuCatalog.PhaseWon)
            {
                data.wins++;
                if (map >= 0 && data.held != null && map < data.held.Length)
                {
                    data.held[map] = 1;
                }

                if (map >= 0 && data.unlocked < map + 2 && data.unlocked < ZaoYuMaps.Count)
                {
                    data.unlocked = map + 2;
                }
            }
            else
            {
                data.losses++;
            }

            data.run = null;
            ZaoYuSave.Save();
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
            ZaoYuUi.Stretch((RectTransform)mView.transform);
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
            mCamera.backgroundColor = new Color(0.12f, 0.13f, 0.16f);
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
            ZaoYuUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
