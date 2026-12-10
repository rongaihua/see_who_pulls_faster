//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 弹幕入口。一局只在这里，主页和局内轮流换，存档抄的是这一关开头
//---

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DanMu.Common;

namespace DanMu.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。这一局只有 mGame。
    /// 存档是 SaveRun / Settle 抄出去的关卡和残机，继续时读回这一关开头。
    /// </summary>
    public sealed class DanMuEntry : MonoBehaviour
    {

        private const float kStep = 1f / 60f;

        private const int kNoAim = -10000;

        private DanMuGame mGame;
        private int mEpoch;
        private bool mPlaying;
        private bool mSettled;
        private float mAcc;
        private int mAim = kNoAim;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;

        /// <summary>这一局。主页上不往前推。</summary>
        public DanMuGame Game => mGame;

        /// <summary>换界面就加一。旧界面看到对不上就不再推。</summary>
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
            DanMuSave.Load();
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

        private void Update()
        {
            if (!mPlaying || mGame == null)
            {
                return;
            }

            if (mGame.Phase == DanMuGame.PhasePlay)
            {
                mAcc += Time.unscaledDeltaTime;
                if (mAcc > 0.25f)
                {
                    mAcc = 0.25f;
                }

                var steps = 0;
                while (mAcc >= kStep && steps < 4)
                {
                    mAcc -= kStep;
                    steps++;
                    mGame.Step(ReadDx());
                }
            }

            if (mGame.Phase != DanMuGame.PhasePlay && !mSettled)
            {
                mSettled = true;
                Settle();
            }
        }

        /// <summary>回主页。这一关的弹不留，存档仍是开头那一份。</summary>
        public void ShowHome()
        {
            mPlaying = false;
            mAim = kNoAim;
            OpenView("Home");
            mView.AddComponent<DanMuHomeView>().Init(this);
        }

        /// <summary>从这一关、满残机开始。没解锁就不动。</summary>
        public void StartStage(int index)
        {
            if (DanMuSave.Data == null || index < 0 || index >= DanMuSave.Data.unlocked)
            {
                return;
            }

            mGame = new DanMuGame(index);
            SaveRun();
            OpenPlay();
        }

        /// <summary>按存档里的残机，从那一关开头再打。</summary>
        public void ContinueRun()
        {
            var run = DanMuSave.Data != null ? DanMuSave.Data.run : null;
            if (run == null)
            {
                return;
            }

            mGame = new DanMuGame(run.stage);
            mGame.Begin(run.stage, run.lives, run.score, run.graze);
            OpenPlay();
        }

        /// <summary>这一关用满残机重开。</summary>
        public void Restart()
        {
            if (mGame == null)
            {
                return;
            }

            mGame.Begin(mGame.Stage, DanMuCatalog.StartLives, 0, 0);
            SaveRun();
            OpenPlay();
        }

        /// <summary>过关之后进下一关。残机留着。</summary>
        public void NextStage()
        {
            if (mGame == null || !mGame.Advance())
            {
                return;
            }

            SaveRun();
            OpenPlay();
        }

        /// <summary>手指拖到的横坐标，像素。松手就清掉。</summary>
        public void SetAim(float simX)
        {
            var x = (int)(simX + (simX >= 0f ? 0.5f : -0.5f));
            if (x < 0)
            {
                x = 0;
            }

            if (x > DanMuCatalog.Width)
            {
                x = DanMuCatalog.Width;
            }

            mAim = x;
        }

        /// <summary>松开手指，改回键盘。</summary>
        public void ClearAim()
        {
            mAim = kNoAim;
        }

        private void OpenPlay()
        {
            mPlaying = true;
            mSettled = false;
            mAcc = 0f;
            mAim = kNoAim;
            OpenView("Play");
            mView.AddComponent<DanMuPlayView>().Init(this);
        }

        private void SaveRun()
        {
            if (DanMuSave.Data == null || mGame == null)
            {
                return;
            }

            DanMuSave.Data.run = new DanMuRun
            {
                stage = mGame.Stage,
                lives = mGame.Lives,
                score = mGame.Score,
                graze = mGame.Graze,
            };
            DanMuSave.Save();
        }

        private void Settle()
        {
            var data = DanMuSave.Data;
            if (data == null || mGame == null)
            {
                return;
            }

            if (mGame.Phase == DanMuGame.PhaseWon)
            {
                data.wins++;
                var stage = mGame.Stage;
                if (data.cleared != null && stage >= 0 && stage < data.cleared.Length)
                {
                    data.cleared[stage] = 1;
                }

                if (data.bestGraze != null && stage >= 0 && stage < data.bestGraze.Length &&
                    mGame.StageGraze > data.bestGraze[stage])
                {
                    data.bestGraze[stage] = mGame.StageGraze;
                }

                var next = stage + 2;
                if (next > data.unlocked)
                {
                    data.unlocked = next > DanMuCatalog.StageCount ? DanMuCatalog.StageCount : next;
                }

                if (stage + 1 >= DanMuCatalog.StageCount)
                {
                    data.run = null;
                }
                else
                {
                    data.run = new DanMuRun
                    {
                        stage = stage + 1,
                        lives = mGame.Lives,
                        score = mGame.Score,
                        graze = mGame.Graze,
                    };
                }
            }
            else
            {
                data.losses++;
                data.run = null;
            }

            DanMuSave.Save();
        }

        private int ReadDx()
        {
            if (mAim != kNoAim)
            {
                var dx = mAim - mGame.PlayerX;
                if (dx > DanMuCatalog.PlayerSpeed)
                {
                    dx = DanMuCatalog.PlayerSpeed;
                }

                if (dx < -DanMuCatalog.PlayerSpeed)
                {
                    dx = -DanMuCatalog.PlayerSpeed;
                }

                return dx;
            }

            var key = 0;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                key -= DanMuCatalog.PlayerSpeed;
            }

            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                key += DanMuCatalog.PlayerSpeed;
            }

            return key;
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
            DanMuUi.Stretch((RectTransform)mView.transform);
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
            camera.backgroundColor = new Color(0.05f, 0.06f, 0.09f);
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
            DanMuUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
