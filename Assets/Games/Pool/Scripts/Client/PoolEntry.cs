//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 台球入口。这一局的桌子在这里，胜负只在分出结果时写
//---

using Pool.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pool.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在打的那张桌子只有这一份。
    /// 找杆用的副本也在这里，打完就覆盖，不另记一份胜负。
    /// </summary>
    public sealed class PoolEntry : MonoBehaviour
    {

        private readonly PoolTable mTable = new PoolTable();
        private readonly PoolTable mSearch = new PoolTable();
        private bool mPlaying;
        private bool mRecorded;
        private bool mPlanned;
        private float mPlanAngle;
        private float mPlanSpeed;
        private int mEpoch;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Texture2D mCircleTex;
        private Camera mCamera;

        /// <summary>正在打的桌子。主页上不算在打。</summary>
        public PoolTable Table => mTable;

        /// <summary>正在一局里。主页上是 false。</summary>
        public bool Playing => mPlaying;

        /// <summary>换界面就加一。旧界面看到对不上就不再推球。</summary>
        public int Epoch => mEpoch;

        /// <summary>对方这一杆已经找好了。</summary>
        public bool CpuReady => mPlanned;

        /// <summary>对方这一杆的角度。</summary>
        public float PlanAngle => mPlanAngle;

        /// <summary>对方这一杆的初速。</summary>
        public float PlanSpeed => mPlanSpeed;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

        /// <summary>球用的圆。离开时销毁。</summary>
        public Sprite Circle { get; private set; }

        private void Awake()
        {
            MyGame.HubEntry.UseLandscape();
            MyGame.G.Init();
            Font = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            if (Font == null)
            {
                Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            Sprite = MakeSprite(4, false, out mPixel);
            Circle = MakeSprite(32, true, out mCircleTex);
            SetupCamera();
            SetupCanvas();
            PoolSave.Load();
            ShowHome();
        }

        private void OnDestroy()
        {
            if (Sprite != null)
            {
                Destroy(Sprite);
            }

            if (Circle != null)
            {
                Destroy(Circle);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }

            if (mCircleTex != null)
            {
                Destroy(mCircleTex);
            }

            MyGame.G.Destroy();
        }

        /// <summary>回主页。没打完的这一局不记。</summary>
        public void ShowHome()
        {
            mPlaying = false;
            mPlanned = false;
            OpenView("Home");
            mView.AddComponent<PoolHomeView>().Init(this);
        }

        /// <summary>摆一盘新的，从开球开始。</summary>
        public void StartMatch()
        {
            mRecorded = false;
            mPlanned = false;
            mPlaying = true;
            PoolRack.Standard(mTable);
            OpenView("Play");
            mView.AddComponent<PoolPlayView>().Init(this);
        }

        /// <summary>推一拍。球停了就在这张桌子上结算。</summary>
        public void Tick()
        {
            if (!mPlaying || mTable.Phase != PoolRules.Roll)
            {
                return;
            }

            PoolSim.Tick(mTable);
            if (PoolSim.Moving(mTable))
            {
                return;
            }

            PoolRules.Resolve(mTable);
            mPlanned = false;
            if (mTable.Phase == PoolRules.Over)
            {
                Record();
            }
        }

        /// <summary>你的回合，停稳时击出。</summary>
        public bool Shoot(float angle, float speed, float side, float follow)
        {
            if (!mPlaying || mTable.Turn != PoolRules.You)
            {
                return false;
            }

            mPlanned = false;
            return PoolRules.Strike(mTable, angle, speed, side, follow);
        }

        /// <summary>自由球放到这个点。</summary>
        public bool TryPlace(float x, float y)
        {
            if (!mPlaying || mTable.Turn != PoolRules.You)
            {
                return false;
            }

            return PoolRules.PutCue(mTable, x, y);
        }

        /// <summary>对方的自由球，放在台面中间能放下的地方。</summary>
        public void PlaceCpu()
        {
            if (!mPlaying || mTable.Phase != PoolRules.Place || mTable.Turn != PoolRules.Cpu)
            {
                return;
            }

            PoolRules.PlaceFree(mTable);
        }

        /// <summary>对方瞄准。已经找过这一杆就不再找。</summary>
        public void PlanCpu()
        {
            if (!mPlaying || mPlanned || mTable.Phase != PoolRules.Aim || mTable.Turn != PoolRules.Cpu)
            {
                return;
            }

            var aim = PoolShot.Find(mTable, mSearch);
            mPlanAngle = aim.Angle;
            mPlanSpeed = aim.Speed;
            mPlanned = true;
        }

        /// <summary>打出已经找好的那一杆。</summary>
        public void ShootCpu()
        {
            if (!mPlaying || !mPlanned || mTable.Phase != PoolRules.Aim || mTable.Turn != PoolRules.Cpu)
            {
                return;
            }

            var angle = mPlanAngle;
            var speed = mPlanSpeed;
            mPlanned = false;
            PoolRules.Strike(mTable, angle, speed, 0f, 0f);
        }

        private void Record()
        {
            if (mRecorded || mTable.Winner < 0)
            {
                return;
            }

            mRecorded = true;
            PoolSave.Mark(mTable.Winner == PoolRules.You);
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
            PoolUi.Stretch((RectTransform)mView.transform);
        }

        private static Sprite MakeSprite(int size, bool circle, out Texture2D texture)
        {
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            var fill = new Color32(255, 255, 255, 255);
            var clear = new Color32(255, 255, 255, 0);
            var c = (size - 1) * 0.5f;
            var rad = c - 0.25f;
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var keep = true;
                    if (circle)
                    {
                        var dx = x - c;
                        var dy = y - c;
                        keep = dx * dx + dy * dy <= rad * rad;
                    }

                    pixels[y * size + x] = keep ? fill : clear;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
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
            mCamera.backgroundColor = new Color(0.07f, 0.16f, 0.13f);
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
            PoolUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
