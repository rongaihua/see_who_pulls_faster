//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 生成小猪纹滚动材质球
//---------------------------------------------------------------------------------------

using System.IO;
using UnityEditor;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// 把 PatternScroll 材质存成 Resources 资产，供主页/关卡底的 RawImage 使用。
    /// </summary>
    public static class TzxcPatternAssetBuilder
    {
        private const string MaterialPath = "Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/Materials/PatternScroll.mat";

        [MenuItem("TiaoZhanXiaoChu/生成滚动底纹材质")]
        /// <summary>
        /// 生成或覆盖 PatternScroll 材质，并绑上重复贴图。
        /// </summary>
        public static void Build()
        {
            var shader = Resources.Load<Shader>("Tzxc/Shaders/PatternScroll");
            if (shader == null)
            {
                shader = Shader.Find("Tzxc/PatternScroll");
            }

            if (shader == null)
            {
                Debug.LogError("[Tzxc] 找不到 Tzxc/PatternScroll shader");
                return;
            }

            var texture = Resources.Load<Sprite>("Tzxc/Art/pattern_tile_repeat");
            var tex = texture != null ? texture.texture : Resources.Load<Texture2D>("Tzxc/Art/pattern_tile_repeat");
            Directory.CreateDirectory(Path.GetDirectoryName(MaterialPath) ?? "Assets");
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            else
            {
                material.shader = shader;
            }

            material.SetTexture("_MainTex", tex);
            material.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
            material.SetVector("_Scroll", Vector4.zero);
            material.SetFloat("_ScrollSpeed", 0.012f);
            material.SetFloat("_ScrollAngle", 45f);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            Debug.Log("[Tzxc] 滚动底纹材质已生成：" + MaterialPath);
        }
    }
}
