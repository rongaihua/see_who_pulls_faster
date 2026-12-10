//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 编辑器里确认每一关都能蹬到终点
//---

using UnityEditor;
using UnityEngine;
using WallKick.Common;

namespace WallKick.Editor
{

    /// <summary>
    /// 菜单：WallKick/验证全部关卡。用和局内同一套跳跃，看每关能不能到终点。
    /// </summary>
    public static class WallVerify
    {

        /// <summary>每一关都要能到。</summary>
        [MenuItem("WallKick/验证全部关卡")]
        public static void RunAll()
        {
            var broken = WallSolve.FirstBroken();
            if (broken >= 0)
            {
                Debug.LogError("[WallKick] 第 " + (broken + 1) + " 关到不了终点");
                return;
            }

            Debug.Log("[WallKick] " + WallLevels.Count + " 关都能到达终点");
        }
    }
}
