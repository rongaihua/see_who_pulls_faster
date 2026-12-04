//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 一次性验证：生成场景、跑 54 关、出两张预览图
//---------------------------------------------------------------------------------------

using UnityEditor;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// batchmode 用的总入口：Unity.exe -executeMethod Tzxc.Editor.TzxcVerify.RunAll
    /// </summary>
    public static class TzxcVerify
    {
        /// <summary>
        /// 只出截图，不跑自动打关。
        /// </summary>
        public static void CaptureOnly()
        {
            TzxcImportSettings.Ensure();
            TzxcPreview.CaptureStates();
            Debug.Log("[Tzxc] 截图完成");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        /// <summary>
        /// 生成入口场景、跑完全部关、出截图。批处理按失败关数退出。
        /// </summary>
        public static void RunAll()
        {
            TzxcImportSettings.Ensure();
            TzxcEntrySceneBuilder.Build();

            var failures = TzxcPreview.RunSimulation();
            TzxcPreview.CaptureStates();

            Debug.Log("[Tzxc] 验证完成，失败 " + failures + " 关");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(failures == 0 ? 0 : 1);
            }
        }
    }
}
