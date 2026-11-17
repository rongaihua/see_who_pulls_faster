//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-17
// Desc: 入口页：背景图 + 标题 + 开始按钮，点开始再进“第 N 关”的主页
//---------------------------------------------------------------------------------------

using System;
using UnityEngine;
using UnityEngine.UI;

namespace SeeWho.Client
{
    /// <summary>
    /// 入口页。全屏背景用的是 <c>Assets/Res/ui_texture/loading_bg.jpeg</c>：
    /// 它是 Default 类型的贴图（不是 Sprite），所以从 ResMgr 读 Texture2D，再在运行时建 Sprite。
    /// 点“开始游戏”只负责把这一页收掉，后面切到哪个界面由调用方决定。
    /// </summary>
    public sealed class EntryView : MonoBehaviour
    {
        /// <summary>
        /// 背景图路径（工程路径，走 libra 的 ResMgr）
        /// </summary>
        private const string BackgroundPath = "Assets/Res/ui_texture/loading_bg.jpeg";

        private Font mFont;
        private Sprite mRoundSprite;
        private Sprite mBackgroundSprite;
        private GameObject mRoot;

        /// <summary>
        /// 背景图的持有。留着不释放，否则 ResMgr 空闲淘汰会把贴图卸掉，背景就白了。
        /// </summary>
        private MyGame.ResHandle mBackgroundHandle;

        /// <summary>
        /// 建界面
        /// </summary>
        /// <param name="onStart">点开始后的回调</param>
        public void Build(Action onStart)
        {
            mFont = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            if (mFont == null)
            {
                mFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            mRoundSprite = UiKit.CreateRoundedSprite(96, 24);
            mBackgroundSprite = LoadBackground();

            var canvasObject = new GameObject("EntryCanvas", typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            mRoot = canvasObject;

            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var root = (RectTransform)canvasObject.transform;

            // 背景：原图就是 9:16，直接铺满，不拉伸变形
            var background = UiKit.CreateImage(root, "Background", mBackgroundSprite, Color.white);
            UiKit.Stretch(background.rectTransform);
            background.raycastTarget = true;
            if (mBackgroundSprite == null)
            {
                background.color = new Color(0.36f, 0.72f, 0.93f);
            }

            // 标题压在天空那块空地上（顶部约 17%），别压到两角的彩旗
            var title = UiKit.CreateText(root, "Title", "看谁先上车", 104, Color.white,
                TextAnchor.MiddleCenter, mFont);
            UiKit.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -250f), new Vector2(980f, 170f));

            var outline = title.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.28f, 0.5f, 0.9f);
            outline.effectDistance = new Vector2(5f, -5f);

            var subtitle = UiKit.CreateText(root, "Subtitle", "点开始，看看谁先上车", 34,
                new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter, mFont);
            UiKit.Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -390f), new Vector2(900f, 60f));

            // 开始按钮放在画面下半部的马路上（约 80% 高度），下面正好是空的
            var start = UiKit.CreateButton(root, "Start", "开始游戏", 58,
                new Color(0.36f, 0.76f, 0.20f, 1f), mRoundSprite, Color.white, mFont,
                () => OnStart(onStart));
            UiKit.Place(start.transform as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 300f), new Vector2(560f, 156f));

            // 右下角盖住原图的“百度AI生成”水印，顺便标一下是非商业复刻练习
            var tag = UiKit.CreateImage(root, "Tag", mRoundSprite, new Color(0.10f, 0.13f, 0.20f, 0.92f));
            UiKit.Place(tag.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-14f, 12f), new Vector2(230f, 64f));

            var tagText = UiKit.CreateText(tag.transform, "Label", "复刻练习", 26,
                new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter, mFont);
            UiKit.Stretch(tagText.rectTransform);
        }

        /// <summary>
        /// 点开始：先收起入口页，再交给外面切到“第 N 关”主页
        /// </summary>
        /// <param name="onStart">回调</param>
        private void OnStart(Action onStart)
        {
            if (mRoot != null)
            {
                mRoot.SetActive(false);
                Destroy(mRoot, 0.1f);
                mRoot = null;
            }

            if (onStart != null)
            {
                onStart.Invoke();
            }
        }

        /// <summary>
        /// 读背景图：优先走 libra 的 ResMgr，读不到退到直接读工程文件（只在编辑器有效）
        /// </summary>
        /// <returns>背景 Sprite，读不到返回空</returns>
        private Sprite LoadBackground()
        {
            var resMgr = MyGame.G.ResMgr;
            if (resMgr != null)
            {
                mBackgroundHandle = resMgr.LoadResSync<Texture2D>(BackgroundPath);
                var texture = mBackgroundHandle != null ? mBackgroundHandle.Asset as Texture2D : null;
                if (texture != null)
                {
                    return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                        new Vector2(0.5f, 0.5f), 100f);
                }
            }

            return LoadBackgroundFromDisk();
        }

        /// <summary>
        /// 兜底：直接按工程目录读文件，免得没初始化 MyGame 的预览工具里背景是空的
        /// </summary>
        /// <returns>背景 Sprite，读不到返回空</returns>
        private static Sprite LoadBackgroundFromDisk()
        {
            try
            {
                var path = System.IO.Path.Combine(Application.dataPath, "Res", "ui_texture", "loading_bg.jpeg");
                if (!System.IO.File.Exists(path))
                {
                    return null;
                }

                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!texture.LoadImage(System.IO.File.ReadAllBytes(path)))
                {
                    return null;
                }

                return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 100f);
            }
            catch
            {
                return null;
            }
        }
    }
}
