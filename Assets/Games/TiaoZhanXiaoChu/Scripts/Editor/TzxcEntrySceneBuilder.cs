//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 生成《挑战消除》入口场景，场景里直接摆加载页
//---------------------------------------------------------------------------------------

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Tzxc.Editor
{
    /// <summary>
    /// 菜单：TiaoZhanXiaoChu/生成入口场景。场景里就是加载页，运行时走进度再进主页。
    /// </summary>
    public static class TzxcEntrySceneBuilder
    {
        private const string ScenePath = "Assets/Games/TiaoZhanXiaoChu/Scenes/entry_TiaoZhanXiaoChu.unity";
        private const string LoadingPrefabPath = "Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/UI/LoadingView.prefab";

        [MenuItem("TiaoZhanXiaoChu/生成入口场景")]
        /// <summary>
        /// 新建空场景，摆相机、入口和加载页，并写进 Build Settings。
        /// </summary>
        public static void Build()
        {
            TzxcImportSettings.Ensure();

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
            camera.backgroundColor = new Color(0.82f, 0.72f, 0.63f);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;

            var entryObject = new GameObject("Entry");
            var entry = entryObject.AddComponent<Tzxc.Client.TzxcGameEntry>();
            PlaceLoading(entry);

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[Tzxc] 已生成入口场景：" + ScenePath);
        }

        /// <summary>
        /// 整屏加载页：底图、标语、进度条都在场景里，运行时只播进度。
        /// </summary>
        private static void PlaceLoading(Tzxc.Client.TzxcGameEntry entry)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPrefabPath);
            if (prefab == null)
            {
                Debug.LogError("[Tzxc] 找不到加载页预制：" + LoadingPrefabPath);
                return;
            }

            var canvasObject = new GameObject("Loading", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
                | AdditionalCanvasShaderChannels.Normal
                | AdditionalCanvasShaderChannels.Tangent;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            var root = (RectTransform)canvasObject.transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;
            root.localScale = Vector3.one;

            var view = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root);
            view.name = "LoadingView";
            var rect = (RectTransform)view.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;

            var serialized = new SerializedObject(entry);
            serialized.FindProperty("mLoadingCanvas").objectReferenceValue = canvasObject;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// 入口场景加进构建设置。已经在列表里就打开它。
        /// </summary>
        private static void AddToBuildSettings(string path)
        {
            const string obsolete = "Assets/Games/TiaoZhanXiaoChu/Scenes/entry.unity";
            var scenes = EditorBuildSettings.scenes;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes.Length + 1);
            var found = false;
            for (var i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == obsolete)
                {
                    continue;
                }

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
