//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 在总入口场景里加《公交大堵车》的第三个按钮
//---------------------------------------------------------------------------------------

using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BusJam.Editor
{
    /// <summary>
    /// 菜单：BusJam/接入总入口（第三个按钮）。
    /// 复制《挑战消除》的按钮，改名字、文字、位置和点击方法，然后保存 Hub 场景。
    /// Hub 场景在 my-game-libra 子模块里，改完要把子模块和本工程一起提交。
    /// </summary>
    public static class BusJamHubButtonInstaller
    {
        private const string HubScenePath =
            "Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity";

       private const string ButtonName = "BusJam";
        private const string Label = "疯狂捡快递";
        private const float ButtonY = -400f;

        [MenuItem("BusJam/接入总入口（第三个按钮） %#h")]
        public static void Install()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[BusJam] Play 中不能改总入口场景");
                return;
            }

            var scene = EditorSceneManager.OpenScene(HubScenePath, OpenSceneMode.Single);
            var canvas = UnityEngine.GameObject.Find("EntryCanvas");
            if (canvas == null)
            {
                Debug.LogError("[BusJam] Hub 场景里找不到 EntryCanvas");
                return;
            }

            var sample = canvas.transform.Find("TiaoZhanXiaoChu");
            if (sample == null)
            {
                Debug.LogError("[BusJam] Hub 场景里找不到 TiaoZhanXiaoChu 按钮");
                return;
            }

            var existing = canvas.transform.Find(ButtonName);
            UnityEngine.GameObject target;
            if (existing != null)
            {
                target = existing.gameObject;
            }
            else
            {
                target = Object.Instantiate(sample.gameObject, sample.parent);
                target.name = ButtonName;
                target.transform.SetSiblingIndex(sample.GetSiblingIndex() + 1);
                var sampleRect = sample.GetComponent<RectTransform>();
                var rect = target.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(sampleRect.anchoredPosition.x, ButtonY);
                rect.sizeDelta = sampleRect.sizeDelta;
            }

            var title = target.transform.Find("Label");
            var text = title != null ? title.GetComponent<Text>() : null;
            if (text != null)
            {
                text.text = Label;
            }

            var button = target.GetComponent<Button>();
            if (button == null)
            {
                Debug.LogError("[BusJam] 复制出来的按钮没有 Button 组件");
                return;
            }

            var serialized = new SerializedObject(button);
            var calls = serialized.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            if (calls != null && calls.arraySize > 0)
            {
                var call = calls.GetArrayElementAtIndex(0);
                call.FindPropertyRelative("m_TargetAssemblyTypeName").stringValue =
                    "MyGame.HubEntry, MyGame.Client";
                call.FindPropertyRelative("m_MethodName").stringValue = "OpenBusJam";
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                var hub = Object.FindObjectOfType<MyGame.HubEntry>();
                if (hub == null)
                {
                    Debug.LogError("[BusJam] Hub 场景里找不到 HubEntry");
                    return;
                }

                UnityEventTools.AddPersistentListener(button.onClick, (UnityAction)hub.OpenBusJam);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.Refresh();
            Debug.Log("[BusJam] 已把第三个按钮写入总入口：" + HubScenePath);
        }
    }
}
