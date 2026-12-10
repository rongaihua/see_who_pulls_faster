//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 编辑器里确认八张图都能过，拆掉关键建筑就过不了
//---

using Town.Common;
using UnityEditor;
using UnityEngine;

namespace Town.Editor
{

    /// <summary>
    /// 菜单：Town/验证全部图。用和局内同一套收支走完八张图。
    /// </summary>
    public static class TownVerify
    {

        /// <summary>预定盖法要过关，空镇和拆掉桥、作坊、园子、粮仓要失败。</summary>
        [MenuItem("Town/验证全部图")]
        public static void RunAll()
        {
            var text = TownCheck.Prove();
            if (text == null)
            {
                Debug.Log("[Town] 八张图都守住了");
                return;
            }

            Debug.LogError("[Town] " + text);
        }
    }
}
