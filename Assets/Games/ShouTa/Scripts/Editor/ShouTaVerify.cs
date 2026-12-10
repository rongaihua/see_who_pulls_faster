//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 编辑器里确认八张图都能守住，并且一座不盖会失守
//---

using ShouTa.Common;
using UnityEditor;
using UnityEngine;

namespace ShouTa.Editor
{

    /// <summary>
    /// 菜单：ShouTa/验证全部波次。用和局内同一套出怪和攻击走完八张图。
    /// </summary>
    public static class ShouTaVerify
    {

        /// <summary>预定的布局要守住，空防要失守。</summary>
        [MenuItem("ShouTa/验证全部波次")]
        public static void RunAll()
        {
            if (LinePlan.Holds(out var map, out var code))
            {
                Debug.Log("[ShouTa] 八张图都守住了");
                return;
            }

            var name = map >= 0 && map < LineMaps.Count ? LineMaps.Get(map).Name : "这张图";
            if (code == -2)
            {
                Debug.LogError("[ShouTa] " + name + " 的路是断的");
                return;
            }

            if (code == -3)
            {
                Debug.LogError("[ShouTa] " + name + " 一座塔不盖也能守住");
                return;
            }

            Debug.LogError("[ShouTa] " + name + " 第 " + (code + 1) + " 波没有守住");
        }
    }
}
