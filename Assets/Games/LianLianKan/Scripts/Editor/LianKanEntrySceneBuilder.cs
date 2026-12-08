//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 生成连连看入口场景并加入 Build Settings
//---

using System.Collections.Generic;
using System.IO;
using LianLianKan.Client;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LianLianKan.Editor
{

    /// <summary>
    /// 菜单：LianLianKan/生成入口场景。场景里只有相机、Entry 和 EventSystem。
    /// </summary>
    public static class LianKanEntrySceneBuilder
    {

        private const string ScenePath = "Assets/Games/LianLianKan/Scenes/entry_LianLianKan.unity";

        [MenuItem("LianLianKan/生成入口场景")]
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
            camera.backgroundColor = new Color(0.16f, 0.20f, 0.28f);

            var entryObject = new GameObject("Entry");
            entryObject.AddComponent<LianKanEntry>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            var scenes = EditorBuildSettings.scenes;
            var list = new List<EditorBuildSettingsScene>(scenes.Length + 1);
            var found = false;
            for (var i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == ScenePath)
                {
                    list.Add(new EditorBuildSettingsScene(ScenePath, true));
                    found = true;
                    continue;
                }

                list.Add(scenes[i]);
            }

            if (!found)
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
            }

            EditorBuildSettings.scenes = list.ToArray();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
