//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 编辑器里核对牌墙的张数、发牌和杠补
//---

using MaJiang.Common;
using UnityEditor;
using UnityEngine;

namespace MaJiang.Editor
{

    /// <summary>
    /// 菜单：MaJiang/验证牌墙。核对编号、洗牌、起手和墙尾补牌。
    /// </summary>
    public static class MjWallVerify
    {

        /// <summary>核对牌墙。</summary>
        [MenuItem("MaJiang/验证牌墙")]
        public static void Run()
        {
            var reason = MjWall.Verify();
            if (reason != null)
            {
                Debug.LogError("[MaJiang] " + reason);
                return;
            }

            Debug.Log("[MaJiang] 牌墙通过");
        }
    }
}
