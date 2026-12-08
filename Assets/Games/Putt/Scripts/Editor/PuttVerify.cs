//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 编辑器里确认十八洞都能一杆进
//---

using Putt.Common;
using UnityEditor;
using UnityEngine;

namespace Putt.Editor
{

    /// <summary>
    /// 菜单：Putt/验证全部球洞。用和局内同一拍，从发球点找一杆能进的角度。
    /// </summary>
    public static class PuttVerify
    {

        /// <summary>有一洞打不进就报它的洞号。</summary>
        [MenuItem("Putt/验证全部球洞")]
        public static void RunAll()
        {
            var broken = PuttSolve.FirstBroken();
            if (broken >= 0)
            {
                Debug.LogError("[Putt] 第 " + (broken + 1) + " 洞没有一杆能进");
                return;
            }

            Debug.Log("[Putt] 十八洞都有一杆能进");
        }
    }
}
