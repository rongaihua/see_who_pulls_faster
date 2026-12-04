//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 生成入口场景（入口页直接摆在场景里，不运行时加载）
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using SeeWho.Client;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SeeWho.Editor
{
    /// <summary>
    /// 生成入口场景。菜单在 SeeWho/生成入口场景，也可以命令行 -executeMethod 调用。
    /// 场景里直接摆好入口页：背景图、标题、开始按钮都序列化在 entry_SeeWho.unity 里。
    /// </summary>
    public static class EntrySceneBuilder
    {
        /// <summary>
        /// 入口场景路径
        /// </summary>
        private const string ScenePath = "Assets/Games/SeeWho/Scenes/entry_SeeWho.unity";

        /// <summary>
        /// 背景图（已经按 Sprite 导入）
        /// </summary>
        private const string BackgroundPath = "Assets/Games/SeeWho/Res/ui_texture/loading_bg.jpeg";

        /// <summary>
        /// 圆角九宫格图
        /// </summary>
        private const string RoundedPath = "Assets/Games/SeeWho/Resources/SeeWho/UI/rounded_rect.png";

        /// <summary>
        /// 新建场景，摆好入口页（背景 + 标题 + 开始按钮），存成 entry_SeeWho.unity 并加进 Build Settings
        /// </summary>
        [MenuItem("SeeWho/生成入口场景")]
        public static void Build()
        {
            var background = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);
            if (background == null)
            {
                Debug.LogError("入口页背景不是 Sprite，先检查导入设置：" + BackgroundPath);
                return;
            }

            var rounded = AssetDatabase.LoadAssetAtPath<Sprite>(RoundedPath);
            var font = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 相机：进入 Play 时 GameEntry.SetupCamera 会接着用这一台
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.07f, 0.08f, 0.11f);

            var entryObject = new GameObject("Entry");
            var entry = entryObject.AddComponent<GameEntry>();

            var canvasObject = new GameObject("EntryCanvas", typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var root = (RectTransform)canvasObject.transform;

            // 背景：1080x1920 正好是 9:16，直接铺满
            var backgroundImage = CreateImage(root, "Background", background, Color.white, true);
            Stretch(backgroundImage.rectTransform);

            // 标题压在顶部天空那块空地上
            var title = CreateText(root, "Title", "看谁先上车", 104, Color.white,
                TextAnchor.MiddleCenter, font);
            Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -250f), new Vector2(980f, 170f));

            var outline = title.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.28f, 0.5f, 0.9f);
            outline.effectDistance = new Vector2(5f, -5f);

            var subtitle = CreateText(root, "Subtitle", "点开始，看看谁先上车", 34,
                new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter, font);
            Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -390f), new Vector2(900f, 60f));

            // 开始按钮放在下半部的马路上
            var startImage = CreateImage(root, "Start", rounded, new Color(0.36f, 0.76f, 0.20f, 1f), true);
            Place(startImage.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 300f), new Vector2(560f, 156f));

            var button = startImage.gameObject.AddComponent<Button>();
            button.targetGraphic = startImage;
            UnityEventTools.AddPersistentListener(button.onClick, entry.OnStartClicked);

            var startLabel = CreateText(startImage.transform, "Label", "开始游戏", 58, Color.white,
                TextAnchor.MiddleCenter, font);
            Stretch(startLabel.rectTransform);

            // 右下角盖住原图的水印
            var tagImage = CreateImage(root, "Tag", rounded, new Color(0.10f, 0.13f, 0.20f, 0.92f), false);
            Place(tagImage.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-14f, 12f), new Vector2(230f, 64f));

            var tagLabel = CreateText(tagImage.transform, "Label", "复刻练习", 26,
                new Color(1f, 1f, 1f, 0.92f), TextAnchor.MiddleCenter, font);
            Stretch(tagLabel.rectTransform);

            // EventSystem 放在场景根上：入口画布关掉之后，游戏界面还要接着用它
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            // 把入口画布挂到 GameEntry 上，点开始时好收起来
            var serialized = new SerializedObject(entry);
            serialized.FindProperty("mEntryCanvas").objectReferenceValue = canvasObject;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EnsureInBuildSettings(ScenePath);
            Debug.Log("已生成入口场景：" + ScenePath);
        }

        /// <summary>
        /// 把本游戏场景放进 Build Settings，不挤掉总入口和其他游戏。
        /// </summary>
        private static void EnsureInBuildSettings(string path)
        {
            const string obsolete = "Assets/Games/SeeWho/Scenes/entry.unity";
            var scenes = EditorBuildSettings.scenes;
            var list = new List<EditorBuildSettingsScene>(scenes.Length + 1);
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
        }

        /// <summary>
        /// 建一张图
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="name">名字</param>
        /// <param name="sprite">图</param>
        /// <param name="color">颜色</param>
        /// <param name="raycast">挡不挡点击</param>
        /// <returns>Image</returns>
        private static Image CreateImage(Transform parent, string name, Sprite sprite, Color color, bool raycast)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            var image = gameObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            if (sprite != null && sprite.border != Vector4.zero)
            {
                image.type = Image.Type.Sliced;
            }

            return image;
        }

        /// <summary>
        /// 建一个文字
        /// </summary>
        /// <param name="parent">父节点</param>
        /// <param name="name">名字</param>
        /// <param name="content">内容</param>
        /// <param name="size">字号</param>
        /// <param name="color">颜色</param>
        /// <param name="anchor">对齐</param>
        /// <param name="font">字体</param>
        /// <returns>Text</returns>
        private static Text CreateText(Transform parent, string name, string content, int size, Color color,
            TextAnchor anchor, Font font)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            gameObject.transform.SetParent(parent, false);
            var text = gameObject.GetComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        /// <summary>
        /// 摆位置
        /// </summary>
        /// <param name="rect">矩形</param>
        /// <param name="anchor">锚点</param>
        /// <param name="pivot">轴心</param>
        /// <param name="position">位置</param>
        /// <param name="size">尺寸</param>
        private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position,
            Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>
        /// 铺满父节点
        /// </summary>
        /// <param name="rect">矩形</param>
        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
