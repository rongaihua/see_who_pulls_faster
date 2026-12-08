//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 编辑器里批量验证若干种子都能从第一层走到第十层
//---

using LittleRogue.Common;
using UnityEditor;
using UnityEngine;

namespace LittleRogue.Editor
{

    /// <summary>
    /// 菜单：LittleRogue/验证地牢。高攻击走过 8 个种子的十层，确认楼梯是通的。
    /// </summary>
    public static class RogueVerify
    {

        /// <summary>验证 8 个种子。</summary>
        [MenuItem("LittleRogue/验证地牢")]
        public static void RunAll()
        {
            var broken = RogueGame.FirstBrokenSeed(8);
            if (broken != 0)
            {
                Debug.LogError("[LittleRogue] 种子 " + broken + " 没有走完十层");
                return;
            }

            Debug.Log("[LittleRogue] 8 个种子都走出了地牢");
        }
    }
}
