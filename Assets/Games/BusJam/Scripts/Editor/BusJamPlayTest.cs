//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 编辑器 Play 冒烟测试的触发器。项目根目录出现 busjam-playtest.flag 时自动跑一次。
//---------------------------------------------------------------------------------------

using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BusJam.Editor
{
    /// <summary>
    /// 用法：在工程根目录放一个空文件 `busjam-playtest.flag`，回到 Unity 等它编译/刷新。
    /// 它会打开 entry_BusJam 进 Play，运行 BusJamPlayTestRunner，结果写到
    /// 工程根目录 `busjam-playtest-result.txt` 和 Editor.log。
    /// 也可以手动跑菜单 BusJam/Play 冒烟测试（把标记文件换成直接调用 Start）。
    /// </summary>
    [InitializeOnLoad]
    public static class BusJamPlayTest
    {
        private const string ScenePath = "Assets/Games/BusJam/Scenes/entry_BusJam.unity";
        private const string MarkerFile = "busjam-playtest.flag";
        private const string ResultFile = "busjam-playtest-result.txt";
        private const string RunningKey = "busjam.playtest.running";
        private const string ResultKey = "busjam.playtest.result";
        private const string StartKey = "busjam.playtest.startedat";

        static BusJamPlayTest()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            if (!EditorPrefs.GetBool(RunningKey, false))
            {
                EditorApplication.delayCall += MaybeStart;
            }
        }

        [MenuItem("BusJam/Play 本关 %#b")]
        public static void PlayNow()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null)
            {
                Debug.LogError("[BusJam] 找不到场景：" + ScenePath);
                return;
            }

            // HubPlayMode 默认从总入口开始，这里临时改成 BusJam，方便直接试玩。
            EditorSceneManager.playModeStartScene = scene;
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("BusJam/Play 冒烟测试 %#t")]
        public static void StartNow()
        {
            Begin();
        }

        private static void MaybeStart()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorPrefs.GetBool(RunningKey, false))
            {
                return;
            }

            var marker = Path.Combine(Directory.GetCurrentDirectory(), MarkerFile);
            if (!File.Exists(marker))
            {
                return;
            }

            File.Delete(marker);
            Begin();
        }

        private static void Begin()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[BusJam] PLAYTEST 已经在 Play 中，忽略这次开始");
                return;
            }

            if (!File.Exists(ScenePath))
            {
                Debug.LogError("[BusJam] PLAYTEST 找不到场景：" + ScenePath);
                return;
            }

            PlayerPrefs.SetInt("busjam.playtest.pending", 1);
            PlayerPrefs.SetInt(ResultKey, 0);
            PlayerPrefs.Save();
            EditorPrefs.SetBool(RunningKey, true);
            EditorPrefs.SetFloat(StartKey, (float)EditorApplication.timeSinceStartup);

            // HubPlayMode 会把 Play 的起始场景设成总入口，这里临时改成 BusJam 入口。
            var startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (startScene != null)
            {
                EditorSceneManager.playModeStartScene = startScene;
            }

            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
            Debug.Log("[BusJam] PLAYTEST 开始");
        }

        private static void Tick()
        {
            if (!EditorPrefs.GetBool(RunningKey, false))
            {
                return;
            }

            var result = PlayerPrefs.GetInt(ResultKey, 0);
            var elapsed = EditorApplication.timeSinceStartup - EditorPrefs.GetFloat(StartKey, 0f);
            if (result == 0)
            {
                if (elapsed > 180f)
                {
                    Finish(3, "超时");
                }

                return;
            }

            Finish(result, result == 1 ? "OK" : "FAIL");
        }

        private static void Finish(int result, string message)
        {
            EditorPrefs.SetBool(RunningKey, false);
            EditorApplication.update -= Tick;
            try
            {
                File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), ResultFile),
                    result + " " + message + " " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            catch (Exception e)
            {
                Debug.LogError("[BusJam] PLAYTEST 写结果失败：" + e.Message);
            }

            Debug.Log("[BusJam] PLAYTEST 结束：" + result + " " + message);
            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }

            // 交还给 HubPlayMode：下一次点 Play 仍然从总入口进。
            var hub = AssetDatabase.LoadAssetAtPath<SceneAsset>(
                "Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity");
            if (hub != null)
            {
                EditorSceneManager.playModeStartScene = hub;
            }
        }
    }
}
