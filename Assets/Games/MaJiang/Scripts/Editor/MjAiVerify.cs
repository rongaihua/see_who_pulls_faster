//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里核对电脑出牌
//---

using MaJiang.Common;
using UnityEditor;
using UnityEngine;

namespace MaJiang.Editor
{

    /// <summary>
    /// 菜单：MaJiang/验证电脑。
    /// </summary>
    public static class MjAiVerify
    {

        /// <summary>核对电脑。</summary>
        [MenuItem("MaJiang/验证电脑")]
        public static void Run()
        {
            var reason = MjAi.Verify();
            if (reason != null)
            {
                Debug.LogError("[MaJiang] " + reason);
                return;
            }

            Debug.Log("[MaJiang] 电脑通过");
        }
    }
}
