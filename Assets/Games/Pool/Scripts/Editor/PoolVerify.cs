//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 编辑器里用和局内同一拍核对八球能打完
//---

using Pool.Common;
using UnityEditor;
using UnityEngine;

namespace Pool.Editor
{

    /// <summary>菜单：Pool/验证一局能打完。</summary>
    public static class PoolVerify
    {

        /// <summary>物理、胜负、摆好的一局。不过就报原因。</summary>
        [MenuItem("Pool/验证一局能打完")]
        public static void Run()
        {
            var fail = PoolCheck.Run();
            if (fail != null)
            {
                Debug.LogError("[Pool] " + fail);
                return;
            }

            Debug.Log("[Pool] 物理、胜负和一局打完都过了");
        }
    }
}
