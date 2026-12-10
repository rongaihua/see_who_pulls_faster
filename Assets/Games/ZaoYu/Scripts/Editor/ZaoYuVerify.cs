//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 编辑器里确认八张图的走法，平推和干站要输，骑不去贴枪
//---

using UnityEditor;
using UnityEngine;
using ZaoYu.Common;

namespace ZaoYu.Editor
{

    /// <summary>菜单：ZaoYu/验证全部图。用和局内同一套走法打完八张图。</summary>
    public static class ZaoYuVerify
    {

        /// <summary>稳妥要过。干站要输。标明了的图，平推要输。</summary>
        [MenuItem("ZaoYu/验证全部图")]
        public static void RunAll()
        {
            var text = ZaoYuCheck.Prove();
            if (text == null)
            {
                Debug.Log("[ZaoYu] 八张图都对上了");
                return;
            }

            Debug.LogError("[ZaoYu] " + text);
        }
    }
}
