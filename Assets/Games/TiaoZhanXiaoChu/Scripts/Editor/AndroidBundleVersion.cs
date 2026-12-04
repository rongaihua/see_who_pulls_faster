//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-04
// Desc: Android 玩家包打成功后，把工程里的 versionCode 加一
//---

using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// 下次 Android 安装包用的版本号是工程 <c>ProjectSettings</c> 里的 <c>AndroidBundleVersionCode</c>。
    /// 玩家包打成功后加一。失败不加。只打资源包不会进到这里。
    /// 用旧接口是因为带报告的回调里，成功时结果仍是 Unknown，按 Succeeded 判断会把加一跳过。
    /// </summary>
#pragma warning disable 618
    public sealed class AndroidBundleVersion : IPostprocessBuild
#pragma warning restore 618
    {
        /// <summary>
        /// 排在其它构建回调后面。这个接口只在玩家包成功时调用。
        /// </summary>
        public int callbackOrder => 1100;

        /// <summary>
        /// Android 玩家包成功才把工程里的 versionCode 加一，并写回工程。
        /// </summary>
        /// <param name="target">这次玩家包的平台。</param>
        /// <param name="path">安装包路径。</param>
        public void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.Android || string.IsNullOrEmpty(path))
            {
                return;
            }

            var used = PlayerSettings.Android.bundleVersionCode;
            var next = used + 1;
            PlayerSettings.Android.bundleVersionCode = next;
            AssetDatabase.SaveAssets();
            Debug.Log("[Android] 这次安装包 versionCode=" + used + "，下次打包用 " + next);
        }
    }
}
