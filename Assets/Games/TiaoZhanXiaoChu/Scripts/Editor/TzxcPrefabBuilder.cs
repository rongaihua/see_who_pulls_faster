//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-12-02
// Desc: 把加载页、主页、关卡页架子存成预制
//---------------------------------------------------------------------------------------

using System.IO;
using Tzxc.Client;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// 菜单：TiaoZhanXiaoChu/生成界面预制。
    /// </summary>
    public static class TzxcPrefabBuilder
    {
        private const string Dir = "Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/UI";

        [MenuItem("TiaoZhanXiaoChu/生成界面预制")]
        /// <summary>
        /// 字体就绪后再搭三张界面预制。
        /// </summary>
        public static void Build()
        {
            TzxcFontBuilder.EnsureThen(BuildViews);
        }

        /// <summary>
        /// 在空场景里生成加载页、主页、关卡页，存完再打开入口场景。
        /// </summary>
        private static void BuildViews()
        {
            TzxcImportSettings.Ensure();
            Directory.CreateDirectory(Dir);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SaveLoading();
            SaveHome();
            SaveGame();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (System.IO.File.Exists("Assets/Games/TiaoZhanXiaoChu/Scenes/entry_TiaoZhanXiaoChu.unity"))
            {
                EditorSceneManager.OpenScene("Assets/Games/TiaoZhanXiaoChu/Scenes/entry_TiaoZhanXiaoChu.unity");
            }

            Debug.Log("[Tzxc] 界面预制已生成：" + Dir);
        }

        /// <summary>把加载页架子存成预制。</summary>
        private static void SaveLoading()
        {
            var go = NewRoot("LoadingView");
            go.AddComponent<TzxcLoadingView>().BuildShell();
            Save(go, "LoadingView");
        }

        /// <summary>把主页架子和滚动底纹存成预制。</summary>
        private static void SaveHome()
        {
            var go = NewRoot("HomeView");
            var view = go.AddComponent<TzxcHomeView>();
            view.BuildShell();
            view.BuildPatternForEditor();
            Save(go, "HomeView");
        }

        /// <summary>把关卡页架子和滚动底纹存成预制。墙和盒子不进预制。</summary>
        private static void SaveGame()
        {
            var go = NewRoot("GameView");
            var view = go.AddComponent<TzxcGameView>();
            view.BuildShell();
            view.BuildPatternForEditor();
            Save(go, "GameView");
        }

        /// <summary>铺满父节点的空根，用来挂界面脚本。</summary>
        private static GameObject NewRoot(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            return go;
        }

        /// <summary>存成预制后立刻拆掉场景里的临时物体。</summary>
        private static void Save(GameObject go, string name)
        {
            var path = Dir + "/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }
    }
}
