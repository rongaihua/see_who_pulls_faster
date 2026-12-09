//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 编辑器里用和局内同一拍核对八条赛道都能跑完
//---

using Race.Common;
using UnityEditor;
using UnityEngine;

namespace Race.Editor
{

    /// <summary>菜单：Race/验证全部赛道。</summary>
    public static class RaceVerify
    {

        /// <summary>加速、出界、碰车，以及八条赛道。不过就报原因。</summary>
        [MenuItem("Race/验证全部赛道")]
        public static void Run()
        {
            var fail = RaceCheck.Run();
            if (fail != null)
            {
                Debug.LogError("[Race] " + fail);
                return;
            }

            Debug.Log("[Race] 加速、出界、碰车和八条赛道都过了");
        }
    }
}
