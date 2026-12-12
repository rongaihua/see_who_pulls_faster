//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里核对胡牌、番和一桌行牌
//---

using MaJiang.Common;
using UnityEditor;
using UnityEngine;

namespace MaJiang.Editor
{

    /// <summary>
    /// 菜单：MaJiang/验证内核。
    /// </summary>
    public static class MjKernelVerify
    {

        /// <summary>核对内核。</summary>
        [MenuItem("MaJiang/验证内核")]
        public static void Run()
        {
            var reason = MjKernel.Verify();
            if (reason != null)
            {
                Debug.LogError("[MaJiang] " + reason);
                return;
            }

            Debug.Log("[MaJiang] 内核通过");
        }
    }
}
