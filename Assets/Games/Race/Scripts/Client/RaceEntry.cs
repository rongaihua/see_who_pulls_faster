//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 竞速入口。这一场的四辆车在这里，成绩只在跑完或超时时写
//---

using Race.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Race.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。正在跑的四辆车只有这一份。
    /// 转向和刹车也在这里，赛道只读已经铺好的那一条。
    /// </summary>
    public sealed class RaceEntry : MonoBehaviour
    {

        /// <summary>一场最多跑这么多秒。到点还没完三圈就结束，不记成绩。</summary>
        public const float TimeLimit = 100f;

        private readonly RaceCar[] mCars = new RaceCar[RaceSim.CarCount];
        private RaceTrack mTrack;
        private int mTrackIndex;
        private float mTime;
        private bool mLeft;
        private bool mRight;
        private bool mBrake;
        private bool mPlaying;
        private bool mOver;
        private bool mRecorded;
        private int mEpoch;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private Camera mCamera;

        /// <summary>这一场的车。0 是玩家。主页上是上一场留下的，不在跑。</summary>
        public RaceCar[] Cars => mCars;

        /// <summary>这一场的赛道。主页上可能是空。</summary>
        public RaceTrack Track => mTrack;

        /// <summary>这一场已经走了多少秒。</summary>
        public float Time => mTime;

        /// <summary>正在一场里。主页上是 false。</summary>
        public bool Playing => mPlaying;

        /// <summary>这一场已经分出名次，或已经超时。</summary>
        public bool Over => mOver;

        /// <summary>换界面就加一。旧界面看到对不上就不再推车。</summary>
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

            Sprite = MakeSprite(out mPixel);
            SetupCamera();
            SetupCanvas();
            RaceSave.Load();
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

        /// <summary>回主页。没跑完的这一场不记。</summary>
        public void ShowHome()
        {
            mPlaying = false;
            mLeft = false;
            mRight = false;
            mBrake = false;
            OpenView("Home");
            mView.AddComponent<RaceHomeView>().Init(this);
        }

        /// <summary>从这一条的发车格重开。没开放的条不会开。</summary>
        public void StartRace(int index)
        {
            var data = RaceSave.Data;
            if (index < 0 || index >= RaceTracks.Count || data == null || index >= data.unlocked)
            {
                return;
            }

            mTrackIndex = index;
            mTrack = RaceTracks.Get(index);
            mTime = 0f;
            mLeft = false;
            mRight = false;
            mBrake = false;
            mOver = false;
            mRecorded = false;
            mPlaying = true;
            RaceSim.Grid(mTrack, mCars);
            OpenView("Play");
            mView.AddComponent<RacePlayView>().Init(this);
        }

        /// <summary>重开正在这一条。</summary>
        public void Restart()
        {
            StartRace(mTrackIndex);
        }

        /// <summary>按住左转。</summary>
        public void HoldLeft(bool down)
        {
            mLeft = down;
        }

        /// <summary>按住右转。</summary>
        public void HoldRight(bool down)
        {
            mRight = down;
        }

        /// <summary>按住刹车。松开后油门回到满。</summary>
        public void HoldBrake(bool down)
        {
            mBrake = down;
        }

        /// <summary>推一拍。玩家跑完三圈，或到了时限，这一场就结束并记一笔。</summary>
        public void Tick()
        {
            if (!mPlaying || mOver || mTrack == null)
            {
                return;
            }

            mTime += RaceSim.TickDt;
            var steer = 0f;
            if (mLeft && !mRight)
            {
                steer = -1f;
            }
            else if (mRight && !mLeft)
            {
                steer = 1f;
            }

            var throttle = mBrake ? -1f : 1f;
            RaceSim.Step(mTrack, mCars, steer, throttle, mTime);
            if (mCars[0].Finished || mTime >= TimeLimit)
            {
                mOver = true;
                Record();
            }
        }

        /// <summary>玩家前面还有几辆，名次从 1 开始。只读这一场的车。</summary>
        public int Place()
        {
            var ahead = 0;
            var me = mCars[0];
            for (var i = 1; i < mCars.Length; i++)
            {
                if (Ahead(mCars[i], me))
                {
                    ahead++;
                }
            }

            return ahead + 1;
        }

        private static bool Ahead(RaceCar other, RaceCar me)
        {
            if (other.Finished && me.Finished)
            {
                return other.FinishTime < me.FinishTime;
            }

            if (other.Finished)
            {
                return true;
            }

            if (me.Finished)
            {
                return false;
            }

            if (other.Lap != me.Lap)
            {
                return other.Lap > me.Lap;
            }

            return other.Progress > me.Progress;
        }

        private void Record()
        {
            if (mRecorded)
            {
                return;
            }

            mRecorded = true;
            RaceSave.Mark(mTrackIndex, Place(), mTime, mCars[0].Finished);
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
            RaceUi.Stretch((RectTransform)mView.transform);
        }

        private static Sprite MakeSprite(out Texture2D texture)
        {
            const int size = 4;
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            var fill = new Color32(255, 255, 255, 255);
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = fill;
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
            mCamera.backgroundColor = new Color(0.08f, 0.1f, 0.12f);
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
            RaceUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
