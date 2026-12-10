//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 编辑器里确认五关，干站要输，稳妥要擦弹并过关
//---

using UnityEditor;
using UnityEngine;
using DanMu.Common;

namespace DanMu.Editor
{

    /// <summary>菜单：DanMu/验证全部关。用和局内同一拍打完五关。</summary>
    public static class DanMuVerify
    {

        /// <summary>稳妥要过，而且擦得到弹。干站要输。</summary>
        [MenuItem("DanMu/验证全部关")]
        public static void RunAll()
        {
            var text = DanMuCheck.Prove();
            if (text == null)
            {
                Debug.Log("[DanMu] 五关都对上了");
                return;
            }

            Debug.LogError("[DanMu] " + text);
        }
    }
}
