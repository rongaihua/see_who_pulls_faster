//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 确认挑战消除引用的是 Libra 的阿里妈妈方圆体，并带好描边材质
//---

using System;
using System.IO;
using TMPro;
using Tzxc.Client;
using UnityEditor;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// 菜单：TiaoZhanXiaoChu/生成 TMP 字体。界面预制生成前也会走这里。
    /// 字体用 Libra 的阿里妈妈方圆体，这里只确认引用还在。
    /// </summary>
    public static class TzxcFontBuilder
    {
        private const string LibraFontPath =
            "Packages/my-game-libra/Res/libra_font/AlimamaFangYuanTiVF_Thin SDF.asset";

        private const string SetPath = "Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/Fonts/TzxcFont.asset";

        private const string MobileSdf = "TextMeshPro/Mobile/Distance Field";
        private const string MobileSdfPath = "Assets/TextMesh Pro/Shaders/TMP_SDF-Mobile.shader";

        private static bool sImporting;
        private static Action sAfterResources;

        [MenuItem("TiaoZhanXiaoChu/生成 TMP 字体")]
        /// <summary>
        /// 菜单入口：只确认字体，没有后续动作。
        /// </summary>
        public static void Ensure()
        {
            EnsureThen(null);
        }

        /// <summary>
        /// 字体就绪后执行 next。缺着色器时先导入 TMP 基础资源，导入完成再继续。
        /// </summary>
        public static void EnsureThen(Action next)
        {
            if (!ShaderReady())
            {
                if (File.Exists(MobileSdfPath))
                {
                    Debug.LogError("[Tzxc] TMP 着色器已在工程里，但没能加载");
                    return;
                }

                ImportResources(next);
                return;
            }

            if (CreateFont())
            {
                next?.Invoke();
            }
        }

        /// <summary>
        /// 确认 TzxcFont 仍指向 Libra 字体，并且带描边材质。不在这里生成字库。
        /// </summary>
        private static bool CreateFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(LibraFontPath);
            var set = AssetDatabase.LoadAssetAtPath<TzxcFont>(SetPath);
            if (font == null || set == null || set.Font != font)
            {
                Debug.LogError("[Tzxc] 找不到 Libra 字体或 TzxcFont 引用");
                return false;
            }

            if (!HasOutline(SetPath))
            {
                Debug.LogError("[Tzxc] TzxcFont 缺少描边材质");
                return false;
            }

            return true;
        }

        /// <summary>
        /// TMP Mobile SDF 着色器能不能加载。
        /// </summary>
        private static bool ShaderReady()
        {
            if (Shader.Find(MobileSdf) != null)
            {
                return true;
            }

            var shader = AssetDatabase.LoadAssetAtPath<Shader>(MobileSdfPath);
            return shader != null && Shader.Find(MobileSdf) != null;
        }

        /// <summary>
        /// 导入 TMP 基础资源包。正在导时只记下 next，完成回调里再继续。
        /// </summary>
        private static void ImportResources(Action next)
        {
            sAfterResources = next;
            if (sImporting)
            {
                return;
            }

            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(TMP_FontAsset).Assembly);
            var file = info == null
                ? null
                : Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
            if (string.IsNullOrEmpty(file) || !File.Exists(file))
            {
                Debug.LogError("[Tzxc] 找不到 TMP 基础资源包");
                sAfterResources = null;
                return;
            }

            sImporting = true;
            AssetDatabase.importPackageCompleted += OnResourcesImported;
            AssetDatabase.importPackageFailed += OnResourcesFailed;
            Debug.Log("[Tzxc] 缺少 TMP 着色器，正在导入基础资源");
            AssetDatabase.ImportPackage(file, false);
        }

        /// <summary>
        /// 导入成功后摘掉回调，下一帧再走 EnsureThen。
        /// </summary>
        private static void OnResourcesImported(string packageName)
        {
            UnsubscribeImport();
            var next = sAfterResources;
            sAfterResources = null;
            EditorApplication.delayCall += () => EnsureThen(next);
        }

        /// <summary>
        /// 导入失败就丢掉排队的 next，避免后面在没字体的情况下继续。
        /// </summary>
        private static void OnResourcesFailed(string packageName, string errorMessage)
        {
            UnsubscribeImport();
            sAfterResources = null;
            Debug.LogError("[Tzxc] TMP 基础资源导入失败：" + errorMessage);
        }

        /// <summary>
        /// 摘掉导入成功和失败的回调。
        /// </summary>
        private static void UnsubscribeImport()
        {
            sImporting = false;
            AssetDatabase.importPackageCompleted -= OnResourcesImported;
            AssetDatabase.importPackageFailed -= OnResourcesFailed;
        }

        /// <summary>
        /// 这份字体资源里有没有描边宽度大于 0 的材质。
        /// </summary>
        private static bool HasOutline(string assetPath)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (var i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Material material
                    && material.HasProperty(ShaderUtilities.ID_OutlineWidth)
                    && material.GetFloat(ShaderUtilities.ID_OutlineWidth) >= 0.05f)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
