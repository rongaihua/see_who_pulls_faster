//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 验证总入口第三个按钮真的能进 BusJam（进 Play 后点一下按钮，看活动场景）
//---------------------------------------------------------------------------------------

using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BusJam.Editor
{
    /// <summary>
    /// 菜单：BusJam/测试总入口按钮。打开 Hub 进 Play，调用一次 BusJam 按钮的 onClick，
    /// 1.5 秒后看活动场景是不是 entry_BusJam。结果写 Editor.log 和工程根目录
    /// `busjam-hubtest-result.txt`。
    /// </summary>
    [InitializeOnLoad]
    public static class BusJamHubTest
    {
        private const string HubScenePath =
            "Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity";
        private const string RunningKey = "busjam.hubtest.running";
        private const string StartKey = "busjam.hubtest.startedat";
        private const string ResultFile = "busjam-hubtest-result.txt";

        static BusJamHubTest()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        [MenuItem("BusJam/测试总入口按钮 %#k")]
        public static void StartTest()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            var hub = AssetDatabase.LoadAssetAtPath<SceneAsset>(HubScenePath);
            if (hub == null)
            {
                Debug.LogError("[BusJam] HUBTEST 找不到 Hub 场景");
                return;
            }

            EditorPrefs.SetBool(RunningKey, true);
            EditorPrefs.SetFloat(StartKey, (float)EditorApplication.timeSinceStartup);
            EditorPrefs.SetInt("busjam.hubtest.phase", 0);
            EditorSceneManager.playModeStartScene = hub;
            EditorSceneManager.OpenScene(HubScenePath);
            EditorApplication.isPlaying = true;
            Debug.Log("[BusJam] HUBTEST 开始");
        }

        private static void Tick()
        {
            if (!EditorPrefs.GetBool(RunningKey, false) || !EditorApplication.isPlaying)
            {
                return;
            }

            var phase = EditorPrefs.GetInt("busjam.hubtest.phase", 0);
            var started = EditorPrefs.GetFloat(StartKey, 0f);
            var elapsed = EditorApplication.timeSinceStartup - started;

            if (phase == 0)
            {
                if (elapsed < 1.5f)
                {
                    return;
                }

                var canvas = GameObject.Find("EntryCanvas");
                var button = canvas != null ? FindNamed(canvas.transform, "BusJam") : null;
                var component = button != null ? button.GetComponent<Button>() : null;
                Debug.Log("[BusJam] HUBTEST 按钮=" + (component != null) + " 监听=" +
                          (component != null ? component.onClick.GetPersistentEventCount() : -1));
                if (component == null)
                {
                    Finish(2, "找不到 BusJam 按钮");
                    return;
                }

                component.onClick.Invoke();
                EditorPrefs.SetInt("busjam.hubtest.phase", 1);
                EditorPrefs.SetFloat(StartKey, (float)EditorApplication.timeSinceStartup);
                return;
            }

            if (elapsed < 1.5f)
            {
                return;
            }

            var active = SceneManager.GetActiveScene().name;
            Debug.Log("[BusJam] HUBTEST 活动场景=" + active);
            Finish(active == "entry_BusJam" ? 1 : 2, active);
        }

        /// <summary>
        /// 按钮进滚动列表后不再是画布的直接子节点。
        /// </summary>
        private static Transform FindNamed(Transform root, string name)
        {
            if (root.name == name)
            {
                return root;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                var found = FindNamed(root.GetChild(i), name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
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
                Debug.LogError("[BusJam] HUBTEST 写结果失败：" + e.Message);
            }

            Debug.Log("[BusJam] HUBTEST 结束：" + result + " " + message);
            var hub = AssetDatabase.LoadAssetAtPath<SceneAsset>(HubScenePath);
            if (hub != null)
            {
                EditorSceneManager.playModeStartScene = hub;
            }

            if (EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = false;
            }
        }
    }
}
