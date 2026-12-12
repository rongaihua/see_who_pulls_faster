//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里确认牌型、春天，以及三十个种子能打完
//---

using UnityEditor;
using UnityEngine;
using DouDiZhu.Common;

namespace DouDiZhu.Editor
{

    /// <summary>菜单：DouDiZhu/验证一局。用和局内同一套出牌。</summary>
    public static class DdzVerify
    {

        /// <summary>牌型、叫分、电脑对打、局域网一包。</summary>
        [MenuItem("DouDiZhu/验证一局")]
        public static void RunAll()
        {
            var text = DdzCheck.Prove();
            if (text == null)
            {
                Debug.Log("[DouDiZhu] 牌型和三十局都对上了");
                return;
            }

            Debug.LogError("[DouDiZhu] " + text);
        }
    }
}
