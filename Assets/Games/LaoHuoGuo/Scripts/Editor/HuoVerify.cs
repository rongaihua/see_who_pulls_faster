//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 编辑器里确认捞火锅啊排出的关都能按同一套规则走完
//---

using System.Collections.Generic;
using LaoHuoGuo.Common;
using UnityEditor;
using UnityEngine;

namespace LaoHuoGuo.Editor
{

    /// <summary>菜单：LaoHuoGuo/验证全部关卡。</summary>
    public static class HuoVerify
    {

        /// <summary>每一关都要能走完。走不完的关记下来，不改规则。</summary>
        [MenuItem("LaoHuoGuo/验证全部关卡")]
        public static void RunAll()
        {
            var board = new HuoBoard(12, 7);
            var path = new List<int>(64);
            var bad = 0;
            var first = -1;
            var stages = string.Empty;
            for (var i = 0; i < HuoLevels.Count; i++)
            {
                var level = HuoLevels.Get(i);
                if (!HuoSolve.CanClear(level, board, path))
                {
                    Debug.LogError("[LaoHuoGuo] 第 " + level.Stage + " 关按当前规则走不完");
                    bad++;
                    if (first < 0)
                    {
                        first = level.Stage;
                    }

                    if (stages.Length > 0)
                    {
                        stages += ",";
                    }

                    stages += level.Stage;
                }
            }

            if (stages.Length > 0)
            {
                Debug.LogError("[LaoHuoGuo] 走不完的关 " + stages);
            }

            if (bad > 0)
            {
                Debug.LogError("[LaoHuoGuo] " + HuoLevels.Count + " 关里有 " + bad + " 关按当前规则走不完，先从第 " + first + " 关看");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                return;
            }

            Debug.Log("[LaoHuoGuo] " + HuoLevels.Count + " 关都能走完");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }
    }
}
