//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 生成《公交大堵车》入口场景并加入 Build Settings
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using BusJam.Client;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BusJam.Editor
{
    /// <summary>
    /// 菜单：BusJam/生成入口场景。场景只有相机、Entry 和 EventSystem，
    /// 画布和界面由 BusJamGameEntry 在运行时建。
    /// </summary>
    public static class BusJamEntrySceneBuilder
    {
        private const string ScenePath = "Assets/Games/BusJam/Scenes/entry_BusJam.unity";

        [MenuItem("BusJam/生成入口场景")]
        public static void Build()
        {
            var directory = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.874f, 0.89f, 0.914f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;

            var entryObject = new GameObject("Entry");
            entryObject.AddComponent<BusJamGameEntry>();

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[BusJam] 已生成入口场景：" + ScenePath);
        }

        private static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            var list = new List<EditorBuildSettingsScene>(scenes.Length + 1);
            var found = false;
            for (var i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == path)
                {
                    list.Add(new EditorBuildSettingsScene(path, true));
                    found = true;
                    continue;
                }

                list.Add(scenes[i]);
            }

            if (!found)
            {
                list.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
        }
    }
}
