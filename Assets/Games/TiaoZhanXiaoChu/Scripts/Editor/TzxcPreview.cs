//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》编辑器预览与自动打关自检
//---------------------------------------------------------------------------------------

using System;
using System.IO;
using System.Reflection;
using Tzxc.Client;
using Tzxc.Common;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Tzxc.Editor
{
    /// <summary>
    /// 不开显示器也能出截图；自动打关用于验证全部关卡都能通关。
    /// </summary>
    public static class TzxcPreview
    {
        private const string PreviewDir = "Preview/TiaoZhanXiaoChu";

        [MenuItem("TiaoZhanXiaoChu/截主页预览")]
        /// <summary>截主页。</summary>
        public static void CaptureHome()
        {
            Capture("home", 0, null);
        }

        [MenuItem("TiaoZhanXiaoChu/截游戏预览")]
        /// <summary>截第 100 关，并往前推一会儿让蚂蚁出场。</summary>
        public static void CaptureGame()
        {
            Capture("game_100", 100, null);
        }

        [MenuItem("TiaoZhanXiaoChu/截联动线预览")]
        /// <summary>截第 7 关，看联动线。</summary>
        public static void CaptureLink()
        {
            Capture("game_link", 7, null);
        }

        [MenuItem("TiaoZhanXiaoChu/截商店预览")]
        /// <summary>截商店。</summary>
        public static void CaptureShop()
        {
            Capture("shop", 0, "shop");
        }

        [MenuItem("TiaoZhanXiaoChu/截签到预览")]
        /// <summary>截签到。</summary>
        public static void CaptureDaily()
        {
            Capture("daily", 0, "daily");
        }

        [MenuItem("TiaoZhanXiaoChu/截图鉴预览")]
        /// <summary>截图鉴。</summary>
        public static void CaptureGallery()
        {
            Capture("gallery", 0, "gallery");
        }

        [MenuItem("TiaoZhanXiaoChu/截启动页预览")]
        /// <summary>截加载页。</summary>
        public static void CaptureLoading()
        {
            Capture("loading", 0, "loading");
        }

        [MenuItem("TiaoZhanXiaoChu/截复活预览")]
        /// <summary>截复活弹窗。</summary>
        public static void CaptureRevive()
        {
            Capture("revive", 1, "revive");
        }

        [MenuItem("TiaoZhanXiaoChu/截通关预览")]
        /// <summary>截胜利结算。</summary>
        public static void CaptureWin()
        {
            Capture("win", 1, "win");
        }

        [MenuItem("TiaoZhanXiaoChu/截失败预览")]
        /// <summary>截失败结算。</summary>
        public static void CaptureLose()
        {
            Capture("lose", 1, "lose");
        }

        [MenuItem("TiaoZhanXiaoChu/截暂停预览")]
        /// <summary>截暂停。</summary>
        public static void CapturePause()
        {
            Capture("pause", 1, "pause");
        }

        [MenuItem("TiaoZhanXiaoChu/截商店图鉴")]
        /// <summary>商店和图鉴各截一张。</summary>
        public static void CaptureTabs()
        {
            Capture("shop", 0, "shop");
            Capture("gallery", 0, "gallery");
        }

        [MenuItem("TiaoZhanXiaoChu/截蚂蚁出洞回洞")]
        /// <summary>蚂蚁出洞和回洞各截一张。</summary>
        public static void CaptureAnt()
        {
            Capture("ant_out", 100, "ant_out");
            Capture("ant_return", 100, "ant_return");
        }

        [MenuItem("TiaoZhanXiaoChu/截全部界面")]
        /// <summary>
        /// 先生成预制，再把加载、主页、商店、签到、图鉴和关卡各状态都截出来。
        /// </summary>
        public static void CaptureStates()
        {
            TzxcImportSettings.Ensure();
            TzxcPrefabBuilder.Build();
            Capture("loading", 0, "loading");
            Capture("home", 0, null);
            Capture("shop", 0, "shop");
            Capture("daily", 0, "daily");
            Capture("gallery", 0, "gallery");
            Capture("game_100", 100, null);
            Capture("revive", 1, "revive");
            Capture("win", 1, "win");
            Capture("lose", 1, "lose");
            Capture("pause", 1, "pause");
        }

        [MenuItem("TiaoZhanXiaoChu/自动打关自检")]
        /// <summary>
        /// 跑完全部关。批处理时有失败关就以非 0 退出。
        /// </summary>
        public static void PlayTest()
        {
            var failures = RunSimulation();
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(failures == 0 ? 0 : 1);
            }
        }

        /// <summary>
        /// 跑全部关卡的离线自动打关，返回失败关数。
        /// </summary>
        public static int RunSimulation()
        {
            var path = "Assets/Games/TiaoZhanXiaoChu/Res/Levels.bytes";
            if (!File.Exists(path))
            {
                Debug.LogError("[Tzxc] 找不到关卡包：" + path);
                return 1;
            }

            var pack = TzxcPack.Parse(File.ReadAllBytes(path), out var error);
            if (pack == null)
            {
                Debug.LogError("[Tzxc] 关卡包读取失败：" + error);
                return 1;
            }

            var failures = 0;
            var maxVacuums = 0;
            foreach (var level in pack.Levels)
            {
                var result = TzxcSimulator.Run(level);
                maxVacuums = Mathf.Max(maxVacuums, result.Vacuums);
                if (!result.Won)
                {
                    failures++;
                    Debug.Log("[Tzxc] L" + level.Number + " 未通关：剩 " + result.Remaining);
                }
            }

            Debug.Log("[Tzxc] 自动打关结束：" + (pack.Levels.Count - failures) + "/" + pack.Levels.Count +
                      "，最多吸尘器 " + maxVacuums + " 次");
            return failures;
        }

        /// <summary>
        /// 不开 Play，反射进 Awake 后摆好界面，渲到 1080×1920 再写成 PNG。
        /// </summary>
        private static void Capture(string name, int levelNumber, string state)
        {
            TzxcImportSettings.Ensure();
            TzxcPlayerData.Load();
            TzxcPlayerData.Hearts = TzxcPlayerData.MaxHearts;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("PreviewCamera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 960f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.82f, 0.72f, 0.63f);
            camera.transform.position = new Vector3(540f, 960f, -10f);

            var entryObject = new GameObject("Entry");
            var entry = entryObject.AddComponent<TzxcGameEntry>();
            var awake = typeof(TzxcGameEntry).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
            awake?.Invoke(entry, null);

            if (state == "loading")
            {
                entry.DebugShowLoading();
            }
            else if (levelNumber > 0)
            {
                entry.StartLevel(levelNumber);
                var gameView = Object.FindObjectOfType<TzxcGameView>();
                if (gameView != null)
                {
                    switch (state)
                    {
                        case "revive":
                            gameView.DebugShowRevive();
                            break;
                        case "win":
                            gameView.DebugShowWin();
                            break;
                        case "lose":
                            TzxcPlayerData.Hearts = 4;
                            gameView.DebugShowLose();
                            break;
                        case "pause":
                            gameView.DebugShowPause();
                            break;
                        case "ant_out":
                            gameView.DebugAutoPlay(1.0f);
                            break;
                        case "ant_return":
                            gameView.DebugAutoPlay(2.4f);
                            break;
                        default:
                            gameView.DebugAutoPlay(1.2f);
                            break;
                    }
                }
            }
            else
            {
                var homeView = Object.FindObjectOfType<TzxcHomeView>();
                if (homeView != null)
                {
                    switch (state)
                    {
                        case "shop":
                            homeView.DebugShowShop();
                            break;
                        case "daily":
                            homeView.DebugShowDaily();
                            break;
                        case "gallery":
                            homeView.DebugShowGallery();
                            break;
                    }
                }
            }

            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("[Tzxc] 没找到 Canvas");
                return;
            }

            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.scaleFactor = 1f;
            }

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5f;

            RenderTexture target = null;
            Texture2D texture = null;
            try
            {
                target = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                Canvas.ForceUpdateCanvases();
                camera.Render();

                texture = new Texture2D(1080, 1920, TextureFormat.RGB24, false);
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, 1080f, 1920f), 0, 0);
                texture.Apply();
                RenderTexture.active = null;

                Directory.CreateDirectory(PreviewDir);
                var path = Path.Combine(PreviewDir, name + ".png");
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Debug.Log("[Tzxc] 预览已输出：" + Path.GetFullPath(path));
            }
            finally
            {
                if (camera != null)
                {
                    camera.targetTexture = null;
                }

                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }

                if (texture != null)
                {
                    Object.DestroyImmediate(texture);
                }

                if (entryObject != null)
                {
                    Object.DestroyImmediate(entryObject);
                }

                if (cameraObject != null)
                {
                    Object.DestroyImmediate(cameraObject);
                }

                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }
    }
}
