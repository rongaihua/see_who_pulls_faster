//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里核对吃碰杠的合法性和谁先要到
//---

using MaJiang.Common;
using UnityEditor;
using UnityEngine;

namespace MaJiang.Editor
{

    /// <summary>
    /// 菜单：MaJiang/验证吃碰杠。核对吃只吃上家，以及胡、碰杠、吃的先后。
    /// </summary>
    public static class MjClaimVerify
    {

        /// <summary>核对吃碰杠。</summary>
        [MenuItem("MaJiang/验证吃碰杠")]
        public static void Run()
        {
            var reason = MjClaim.Verify();
            if (reason != null)
            {
                Debug.LogError("[MaJiang] " + reason);
                return;
            }

            Debug.Log("[MaJiang] 吃碰杠通过");
        }
    }
}
