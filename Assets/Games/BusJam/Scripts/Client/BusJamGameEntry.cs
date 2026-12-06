//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 《公交大堵车》客户端入口：建画布、读关卡、切主页和关卡
//---------------------------------------------------------------------------------------

using System.Collections;
using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BusJam.Client
{
    /// <summary>
    /// 挂在 entry_BusJam 场景的 Entry 物体上。和 SeeWho / 挑战消除 一样，
    /// 入口自己建画布和界面，场景里只有相机、Entry、EventSystem。
    /// </summary>
    public sealed class BusJamGameEntry : MonoBehaviour
    {
        private static BusJamGameEntry sInstance;

        public static BusJamGameEntry Instance => sInstance;

        /// <summary>全部关卡</summary>
        public List<BusJamLevel> Levels { get; private set; } = new List<BusJamLevel>();

        /// <summary>主画布</summary>
        public Canvas Canvas { get; private set; }

        /// <summary>画布根节点</summary>
        public RectTransform Root { get; private set; }

        /// <summary>当前主页</summary>
        public BusJamHomeView Home { get; private set; }

        /// <summary>当前关卡界面</summary>
        public BusJamGameView Game { get; private set; }

        private AudioSource mSfx;
        private AudioSource mBgm;

        private void Awake()
        {
            sInstance = this;
            MyGame.G.Init();
            SetupCamera();
            SetupCanvas();

            Levels = BusJamLevelLoader.LoadAll();
            BusJamSave.Load(Levels.Count);
            if (Levels.Count == 0)
            {
                Debug.LogError("[BusJam] 没有读到关卡，检查 Resources/BusJam/Levels/levels.json");
                return;
            }

            SetupAudio();
            ShowHome();
        }

        private void Update()
        {
            if (MyGame.G.IsReady)
            {
                MyGame.G.App.Update(Mathf.RoundToInt(Time.deltaTime * 1000f));
            }
        }

        private void OnDestroy()
        {
            sInstance = null;
            if (BusJamSave.Data != null)
            {
                BusJamSave.Save();
            }

            BusJamAudio.Bind(null, null);
            MyGame.G.Destroy();
        }

        /// <summary>打开主页</summary>
        public void ShowHome()
        {
            CloseViews();
            var go = new GameObject("HomeView", typeof(RectTransform));
            go.transform.SetParent(Root, false);
            Home = go.AddComponent<BusJamHomeView>();
            Home.Init(this);
        }

        /// <summary>开第 index 关（从 0 开始）</summary>
        public void StartLevel(int index)
        {
            if (Levels.Count == 0)
            {
                return;
            }

            index = Mathf.Clamp(index, 0, Levels.Count - 1);
            BusJamSave.SetLast(index);
            CloseViews();
            var go = new GameObject("GameView", typeof(RectTransform));
            go.transform.SetParent(Root, false);
            Game = go.AddComponent<BusJamGameView>();
            Game.Init(this, index);
        }

        /// <summary>重开当前关</summary>
        public void RestartLevel()
        {
            if (Game != null)
            {
                StartLevel(Game.LevelIndex);
            }
        }

        /// <summary>下一关</summary>
        public void NextLevel()
        {
            if (Game == null)
            {
                ShowHome();
                return;
            }

            if (Game.LevelIndex + 1 < Levels.Count)
            {
                StartLevel(Game.LevelIndex + 1);
            }
            else
            {
                ShowHome();
            }
        }

        /// <summary>还有没有下一关</summary>
        public bool HasNextLevel()
        {
            return Game != null && Game.LevelIndex + 1 < Levels.Count;
        }

        /// <summary>通关记进度</summary>
        public void MarkWin(int index, int stars)
        {
            BusJamSave.MarkWin(index, stars, Levels.Count);
        }

        /// <summary>主入口按钮用：继续最近一关</summary>
        public void PlayLast()
        {
            if (Levels.Count == 0)
            {
                return;
            }

            var index = BusJamSave.Data != null ? BusJamSave.Data.last : 0;
            index = Mathf.Clamp(index, 0, BusJamSave.Data != null ? BusJamSave.Data.unlocked - 1 : 0);
            StartLevel(index);
        }

        /// <summary>声音开关，返回开后的状态</summary>
        public bool ToggleSound()
        {
            var on = !BusJamSave.Sound;
            BusJamSave.SetSound(on);
            BusJamAudio.SetEnabled(on);
            return on;
        }

        /// <summary>屏幕下方提示，过一会儿自己消失</summary>
        public void Toast(string message, float seconds = 1.6f)
        {
            StartCoroutine(ToastRoutine(message, seconds));
        }

        private IEnumerator ToastRoutine(string message, float seconds)
        {
            var background = BusJamUi.Image("Toast", Root, BusJamArt.Round, new Color(0.10f, 0.14f, 0.20f, 0.9f));
            BusJamUi.SetOverlay(background.gameObject, BusJamUi.SortToast);
            BusJamUi.Place(background.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 260f), new Vector2(720f, 84f));
            var text = BusJamUi.Text("Label", background.transform, message, 32, Color.white);
            BusJamUi.Stretch(text.rectTransform);
            var group = background.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            yield return new WaitForSeconds(Mathf.Max(0.2f, seconds - 0.3f));
            var elapsed = 0f;
            while (elapsed < 0.3f && background != null)
            {
                elapsed += Time.deltaTime;
                group.alpha = 1f - elapsed / 0.3f;
                yield return null;
            }

            if (background != null)
            {
                Destroy(background.gameObject);
            }
        }

        /// <summary>拆掉 Root 下所有界面</summary>
        public void CloseViews()
        {
            Home = null;
            Game = null;
            for (var i = Root.childCount - 1; i >= 0; i--)
            {
                Destroy(Root.GetChild(i).gameObject);
            }
        }

        /// <summary>比 16:9 高的屏幕用锁宽度，多出来的高度给画面</summary>
        private void SetupCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Canvas = go.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Canvas.sortingOrder = 10;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            Root = (RectTransform)go.transform;
            Root.anchorMin = Vector2.zero;
            Root.anchorMax = Vector2.one;
            Root.offsetMin = Vector2.zero;
            Root.offsetMax = Vector2.zero;
            Root.localScale = Vector3.one;

            if (FindObjectOfType<EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                eventSystem.transform.SetParent(transform, false);
            }
        }

        /// <summary>相机只负责清底色，界面走 Overlay</summary>
        private void SetupCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                camera = go.GetComponent<Camera>();
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.80f, 0.88f, 0.95f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
        }

        /// <summary>两个声源：音效和背景音乐。背景音乐借总入口的随机曲目。</summary>
        private void SetupAudio()
        {
            mSfx = gameObject.AddComponent<AudioSource>();
            mSfx.playOnAwake = false;
            mSfx.spatialBlend = 0f;

            mBgm = gameObject.AddComponent<AudioSource>();
            mBgm.playOnAwake = false;
            mBgm.loop = true;
            mBgm.spatialBlend = 0f;

            BusJamAudio.Bind(mSfx, mBgm);
            BusJamAudio.SetEnabled(BusJamSave.Sound);
            var clip = MyGame.HubBgm.RandomClip();
            if (clip != null)
            {
                BusJamAudio.PlayBgm(clip);
            }
        }
    }
}
