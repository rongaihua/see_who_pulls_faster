//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看入口：一盘牌、主页和局内来回切、离开时写进度
//---

using LianLianKan.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LianLianKan.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。这一局只有一盘牌，主页和局内界面轮流挂在画布上。
    /// 进度在 <see cref="LianKanSave"/>，这里不另记一份。
    /// </summary>
    public sealed class LianKanEntry : MonoBehaviour
    {

        private LianKanBoard mBoard;
        private System.Random mRandom;
        private RectTransform mRoot;
        private GameObject mView;
        private Texture2D mPixel;
        private string mNotice;
        private Camera mCamera;
        private LianKanTheme mTheme;

        /// <summary>这一局的牌。主页不读它。</summary>
        public LianKanBoard Board => mBoard;

        /// <summary>当前打开的关，从 0 开始。还在主页时是上一次的。</summary>
        public int LevelIndex { get; private set; }

        /// <summary>界面用的字体。入口创建，界面只借用。</summary>
        public Font Font { get; private set; }

        /// <summary>界面用的白块。入口创建，离开时销毁。</summary>
        public Sprite Sprite { get; private set; }

        /// <summary>当前主题。配色和牌面图在主题目录里，这里只指向读出来的那一份。</summary>
        public LianKanTheme Theme => mTheme;

        /// <summary>还有没有下一关。</summary>
        public bool HasNext => LevelIndex + 1 < LianKanLevels.Count;

        private void Awake()
        {
            MyGame.HubEntry.UseLandscape();
            MyGame.G.Init();
            mBoard = new LianKanBoard();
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
            LianKanThemes.Load();
            LianKanSave.Load(LianKanLevels.Count);
            mTheme = ResolveTheme();
            ApplyTheme();
            ShowHome();
        }

        private void OnDestroy()
        {
            if (LianKanSave.Data != null)
            {
                LianKanSave.Save();
            }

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

        /// <summary>打开主页。局内界面会卸掉，牌先留着，下次进关再重发。</summary>
        public void ShowHome()
        {
            OpenView("Home");
            mView.AddComponent<LianKanHomeView>().Init(this);
        }

        /// <summary>进一关。没解锁就不动。摆不开就回主页并留一句提示。</summary>
        public void StartLevel(int index)
        {
            if (!LianKanSave.IsUnlocked(index))
            {
                return;
            }

            var level = LianKanLevels.Get(index);
            if (!mBoard.Deal(level))
            {
                mNotice = "这一关没摆开";
                ShowHome();
                return;
            }

            LevelIndex = index;
            OpenView("Play");
            mView.AddComponent<LianKanPlayView>().Init(this);
        }

        /// <summary>用同一关的种子再发一次。</summary>
        public void RestartLevel()
        {
            StartLevel(LevelIndex);
        }

        /// <summary>洗剩下的牌。洗不开时牌面保持原样。</summary>
        public bool ShuffleLevel()
        {
            return mBoard.Shuffle(mRandom);
        }

        /// <summary>这一关消完了，记进进度。</summary>
        public void MarkCleared()
        {
            LianKanSave.MarkWin(LevelIndex, LianKanLevels.Count);
        }

        /// <summary>换成另一个主题目录，并重搭主页。选中的还是这一份就不重搭。</summary>
        public void UseTheme(string id)
        {
            if (mTheme != null && mTheme.Id == id)
            {
                return;
            }

            var next = LianKanThemes.Find(id);
            if (next == null)
            {
                return;
            }

            mTheme = next;
            LianKanSave.SetTheme(id);
            ApplyTheme();
            ShowHome();
        }

        /// <summary>取走主页上要显示的那一句，取完就没有了。</summary>
        public string TakeNotice()
        {
            var notice = mNotice;
            mNotice = null;
            return notice;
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
            LianKanUi.Stretch((RectTransform)mView.transform);
        }

        private LianKanTheme ResolveTheme()
        {
            var saved = LianKanSave.Data != null ? LianKanSave.Data.theme : null;
            LianKanTheme theme = null;
            if (!string.IsNullOrEmpty(saved))
            {
                theme = LianKanThemes.Find(saved);
            }

            if (theme != null)
            {
                return theme;
            }

            theme = LianKanThemes.Default;
            if (!string.IsNullOrEmpty(saved))
            {
                LianKanSave.SetTheme(theme.Id);
            }

            return theme;
        }

        private void ApplyTheme()
        {
            if (mCamera != null && mTheme != null)
            {
                mCamera.backgroundColor = mTheme.Background;
            }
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
            LianKanUi.Stretch(mRoot);

            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
