//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 不开编辑器也能把界面渲染成 PNG，用来检查排版
//---------------------------------------------------------------------------------------

using System.IO;
using System.Reflection;
using SeeWho.Client;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SeeWho.Editor
{
    /// <summary>
    /// 把 GameView 的界面渲染成 1080x1920 的 PNG。
    /// 菜单在 SeeWho/截界面预览，也可以命令行调用，方便没有显示器时检查排版。
    /// </summary>
    public static class UiPreview
    {
        /// <summary>
        /// 预览图输出目录（按游戏分目录，方便以后工程拆分时整目录带走）
        /// </summary>
        private const string PreviewDir = "Preview/SeeWho";

        /// <summary>
        /// 渲染入口页：直接把 entry_SeeWho.unity 里的 EntryCanvas 渲染出来
        /// </summary>
        [MenuItem("SeeWho/截入口页预览")]
        public static void CaptureEntry()
        {
            const string scenePath = "Assets/Games/SeeWho/Scenes/entry_SeeWho.unity";
            var existing = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(scenePath);
            var opened = !existing.IsValid();
            var scene = opened ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive) : existing;
            Camera camera = null;
            RenderTexture target = null;

            try
            {
                Canvas canvas = null;
                foreach (var item in Object.FindObjectsOfType<Canvas>())
                {
                    if (item.name == "EntryCanvas")
                    {
                        canvas = item;
                        break;
                    }
                }

                if (canvas == null)
                {
                    Debug.LogError("入口页：entry_SeeWho.unity 里没找到 EntryCanvas");
                    return;
                }

                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor = 1f;
                }

                var cameraObject = new GameObject("EntryCamera");
                camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 960f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.10f, 0.12f, 0.18f);
                camera.transform.position = new Vector3(540f, 960f, -10f);

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;

                target = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                Canvas.ForceUpdateCanvases();
                camera.Render();

                var texture = new Texture2D(1080, 1920, TextureFormat.RGBA32, false);
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, 1080f, 1920f), 0, 0);
                texture.Apply();
                RenderTexture.active = null;

                Directory.CreateDirectory(PreviewDir);
                File.WriteAllBytes(PreviewDir + "/ui_entry.png", texture.EncodeToPNG());
                Object.DestroyImmediate(texture);

                Debug.Log("入口页预览已输出：" + Path.GetFullPath(PreviewDir + "/ui_entry.png"));
            }
            finally
            {
                if (camera != null)
                {
                    camera.targetTexture = null;
                    Object.DestroyImmediate(camera.gameObject);
                }

                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }

                if (scene.IsValid())
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        /// <summary>
        /// 渲染三张预览图
        /// </summary>
        [MenuItem("SeeWho/截界面预览")]
        public static void Capture()
        {
            Render(1, PreviewDir + "/ui_easy.png", false);
            Render(13, PreviewDir + "/ui_hard.png", false);
            Render(6, PreviewDir + "/ui_mid.png", true);
            Render(50, PreviewDir + "/ui_color9.png", true);
        }

        /// <summary>
        /// 自动打关：验证“通关时车位上一辆车都不剩、盘面一个人都不剩”。
        /// 车队总容量和球数是严格相等的，所以通关必须把所有车都发完、发满。
        /// </summary>
        [MenuItem("SeeWho/自动打关自检")]
        public static void PlayTest()
        {
            var failures = 0;

            for (var level = 1; level <= 6; level++)
            {
                failures += RunPlayTest(level) ? 0 : 1;
            }

            // 101 以后没有导出数据，走程序生成，顺便验一下生成的关卡也严格相等
            failures += RunPlayTest(120) ? 0 : 1;

            // 9 色关卡（1050）和最后一关（3000=界面第 2000 关）
            failures += RunPlayTest(50) ? 0 : 1;
            failures += RunPlayTest(23) ? 0 : 1;
            failures += RunPlayTest(24) ? 0 : 1;
            failures += RunPlayTest(2000) ? 0 : 1;

            Debug.Log("自动打关结束，失败 " + failures + " 关");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(failures == 0 ? 0 : 1);
            }
        }

        /// <summary>
        /// 自动打一关：轮流点有车的列，按固定步长推进跑道，看看通关时还剩什么
        /// </summary>
        /// <param name="level">关号</param>
        /// <returns>过关且车位/盘面都清空返回 true</returns>
        private static bool RunPlayTest(int level)
        {
            var root = new GameObject("PlayTestLevel" + level);
            Camera camera = null;
            RenderTexture target = null;

            try
            {
                var view = root.AddComponent<GameView>();
                var awake = typeof(GameView).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
                if (awake != null)
                {
                    awake.Invoke(view, null);
                }

                var canvas = root.GetComponentInChildren<Canvas>(true);
                if (canvas == null)
                {
                    Debug.LogError("自动打关：没找到 Canvas");
                    return false;
                }

                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor = 1f;
                }

                var cameraObject = new GameObject("PlayTestCamera");
                camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 960f;
                camera.transform.position = new Vector3(540f, 960f, -10f);

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;

                target = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                Canvas.ForceUpdateCanvases();

                view.StartGame(level);

                var guard = 0;
                while (!view.DebugIsWin && !view.DebugFailed && guard++ < 400)
                {
                    // 优先发提示挑的那一列（拉得到人的颜色），其次随便找一列有车的
                    var best = view.DebugHintColumn();
                    for (var tries = 0; tries < 4; tries++)
                    {
                        var column = tries == 0 && best >= 0 ? best : (best + tries + 4) % 4;
                        if (view.DebugHasBus(column))
                        {
                            view.DebugDispatch(column);
                            break;
                        }
                    }

                    view.DebugStepGame(5f);

                    // 剩余容量应该永远等于盘面人数；对不上就是有车没拉满就开走了
                    if (view.DebugCapacityLeft != view.DebugRemaining)
                    {
                        Debug.LogError("容量对不上 L" + level + "：剩余容量=" + view.DebugCapacityLeft +
                                       " 盘面=" + view.DebugRemaining);
                        break;
                    }
                }

                var ok = view.DebugIsWin && view.DebugParkedBuses == 0 && view.DebugRemaining == 0;
                Debug.Log("自动打关 L" + level + "：过关=" + view.DebugIsWin +
                          " 发车=" + view.DebugDispatched +
                          " 车位剩=" + view.DebugParkedBuses +
                          " 盘面剩=" + view.DebugRemaining +
                          " 卡死=" + view.DebugFailed +
                          (ok ? "  OK" : "  FAIL"));
                return ok;
            }
            finally
            {
                if (camera != null)
                {
                    camera.targetTexture = null;
                    Object.DestroyImmediate(camera.gameObject);
                }

                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }

                Object.DestroyImmediate(root);
            }
        }

        /// <summary>
        /// 渲染选关页
        /// </summary>
        [MenuItem("SeeWho/截选关页预览")]
        public static void CaptureSelect()
        {
            RenderSelect(PreviewDir + "/ui_select.png");
        }

        /// <summary>
        /// 渲染选关页：先生成主界面，再点开选关浮层
        /// </summary>
        /// <param name="path">输出路径，相对工程根目录</param>
        private static void RenderSelect(string path)
        {
                // 批量出图时铺一点进度，选关页的颜色（已通关/可打/上锁）才好看；
                // 手动点菜单不改本地存档
                if (Application.isBatchMode)
                {
                    PlayerPrefs.SetInt("seewho.level", 23);
                    PlayerPrefs.SetInt("seewho.coins", 180);
                    for (var i = 1; i <= 12; i++)
                    {
                        PlayerPrefs.SetInt("seewho.cleared." + i, 1);
                    }

                    PlayerPrefs.Save();
                }


            var root = new GameObject("PreviewRoot");
            Camera camera = null;
            RenderTexture target = null;

            try
            {
                var view = root.AddComponent<GameView>();

                // GameView 的 Awake 是私有的，编辑模式下不会自己跑，这里手动调一次
                var awake = typeof(GameView).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
                if (awake != null)
                {
                    awake.Invoke(view, null);
                }

                var canvas = root.GetComponentInChildren<Canvas>(true);
                if (canvas == null)
                {
                    Debug.LogError("没找到 Canvas");
                    return;
                }

                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor = 1f;
                }

                var cameraObject = new GameObject("PreviewCamera");
                camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 960f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.10f, 0.12f, 0.18f);
                camera.transform.position = new Vector3(540f, 960f, -10f);

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;

                target = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                Canvas.ForceUpdateCanvases();

                view.ShowHome();
                view.DebugOpenSelect();
                Canvas.ForceUpdateCanvases();
                camera.Render();

                var texture = new Texture2D(1080, 1920, TextureFormat.RGBA32, false);
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, 1080f, 1920f), 0, 0);
                texture.Apply();
                RenderTexture.active = null;

                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);

                Debug.Log("选关页预览已输出：" + Path.GetFullPath(path));
            }
            finally
            {
                if (camera != null)
                {
                    camera.targetTexture = null;
                    Object.DestroyImmediate(camera.gameObject);
                }

                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }

                Object.DestroyImmediate(root);
            }
        }

        /// <summary>
        /// 渲染指定关卡的界面
        /// </summary>
        /// <param name="level">关号</param>
        /// <param name="path">输出路径，相对工程根目录</param>
        /// <param name="playMoves">是否先走几步，用来检查中途状态</param>
        private static void Render(int level, string path, bool playMoves)
        {
            var root = new GameObject("PreviewRoot");
            Camera camera = null;
            RenderTexture target = null;

            try
            {
                var view = root.AddComponent<GameView>();

                // GameView 的 Awake 是私有的，编辑模式下不会自己跑，这里手动调一次
                var awake = typeof(GameView).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic);
                if (awake != null)
                {
                    awake.Invoke(view, null);
                }

                var canvas = root.GetComponentInChildren<Canvas>(true);
                if (canvas == null)
                {
                    Debug.LogError("没找到 Canvas");
                    return;
                }

                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor = 1f;
                }

                // 先把相机和画布弄好，等画布尺寸稳定了再开一关：
                // 跑道折线的坐标是按画布尺寸算的，先算再改尺寸的话车会跑到屏幕外面
                var cameraObject = new GameObject("PreviewCamera");
                camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = 960f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.10f, 0.12f, 0.18f);
                camera.transform.position = new Vector3(540f, 960f, -10f);

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;

                // 先按目标分辨率渲染一帧，画布尺寸才会变成 1080x1920；
                // 跑道折线是按画布尺寸算的，必须等尺寸定下来再开一关
                target = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
                target.Create();
                camera.targetTexture = target;
                camera.Render();
                Canvas.ForceUpdateCanvases();

                view.StartGame(level);

                if (playMoves)
                {
                    view.DebugAutoPlay(6);

                    // 顺便把两辆车摆到盘内跑道上（一左一右两条车道），检查车距和车道
                    view.DebugPlaceRoadBus(0, 300f);
                    view.DebugPlaceRoadBus(2, 340f);

                    // 出口摆一辆拉满的车，检查红灯转绿灯
                    view.DebugPlaceFullBusAtLight();
                }

                Canvas.ForceUpdateCanvases();
                camera.Render();

                var texture = new Texture2D(1080, 1920, TextureFormat.RGBA32, false);
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0f, 0f, 1080f, 1920f), 0, 0);
                texture.Apply();
                RenderTexture.active = null;

                var directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);

                Debug.Log("界面预览已输出：" + Path.GetFullPath(path));
            }
            finally
            {
                if (camera != null)
                {
                    camera.targetTexture = null;
                    Object.DestroyImmediate(camera.gameObject);
                }

                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }

                Object.DestroyImmediate(root);
            }
        }
    }
}
