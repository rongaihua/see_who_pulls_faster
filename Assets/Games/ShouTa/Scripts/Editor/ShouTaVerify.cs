//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 编辑器里确认二十波守得住，并且一座不盖会失守
//---

using ShouTa.Common;
using UnityEditor;
using UnityEngine;

namespace ShouTa.Editor
{

    /// <summary>
    /// 菜单：ShouTa/验证全部波次。用和局内同一套出怪和攻击走完二十波。
    /// </summary>
    public static class ShouTaVerify
    {

        /// <summary>预定的布局要守住，空防要失守。</summary>
        [MenuItem("ShouTa/验证全部波次")]
        public static void RunAll()
        {
            var broken = LinePlan.FirstBroken();
            if (broken == -2)
            {
                Debug.LogError("[ShouTa] 这条路是断的");
                return;
            }

            if (broken == -3)
            {
                Debug.LogError("[ShouTa] 一座塔不盖也能守住");
                return;
            }

            if (broken >= 0)
            {
                Debug.LogError("[ShouTa] 第 " + (broken + 1) + " 波没有守住");
                return;
            }

            Debug.Log("[ShouTa] 二十波都守住了");
        }
    }
}
