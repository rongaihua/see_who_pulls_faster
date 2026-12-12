//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里核对局域网包和断线托管
//---

using MaJiang.Common;
using UnityEditor;
using UnityEngine;

namespace MaJiang.Editor
{

    /// <summary>
    /// 菜单：MaJiang/验证联网。
    /// </summary>
    public static class MjNetVerify
    {

        /// <summary>核对包和跟局。</summary>
        [MenuItem("MaJiang/验证联网")]
        public static void Run()
        {
            var reason = MjWire.Verify();
            if (reason != null)
            {
                Debug.LogError("[MaJiang] " + reason);
                return;
            }

            Debug.Log("[MaJiang] 联网通过");
        }
    }
}
