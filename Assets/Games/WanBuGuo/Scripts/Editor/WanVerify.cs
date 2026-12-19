//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 编辑器里确认已收入的关卡都能按同一套规则走完
//---

using UnityEditor;
using UnityEngine;
using WanBuGuo.Common;

namespace WanBuGuo.Editor
{

    /// <summary>菜单：WanBuGuo/验证全部关卡。</summary>
    public static class WanVerify
    {

        /// <summary>每一关都要能走完。走不完的关记下来，不改规则。</summary>
        [MenuItem("WanBuGuo/验证全部关卡")]
        public static void RunAll()
        {
            var text = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Games/WanBuGuo/Resources/WanBuGuo/levels.txt");
            if (text == null)
            {
                Debug.LogError("[WanBuGuo] 没有关卡文本");
                return;
            }

            WanLevels.Load(text.text);
            var board = new WanBoard(280, 80 * 80);
            var bad = 0;
            var first = -1;
            var stages = string.Empty;
            for (var i = 0; i < WanLevels.Count; i++)
            {
                var level = WanLevels.Get(i);
                if (!board.Load(level))
                {
                    Debug.LogError("[WanBuGuo] 展不开 第 " + level.Stage + " 关");
                }

                if (!WanSolve.CanClear(level, board))
                {
                    board.Load(level);
                    var guard = 0;
                    while (board.Left > 0 && guard < 8000)
                    {
                        var hint = board.FindHint();
                        if (hint < 0 || !board.TryExit(hint))
                        {
                            break;
                        }

                        guard++;
                    }

                    Debug.LogError("[WanBuGuo] 第 " + level.Stage + " 关提示顺序走完后还剩 " + board.Left
                        + " 宽 " + level.Width + " 高 " + level.Height + " 箭头 " + level.Snakes.Count);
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
                Debug.LogError("[WanBuGuo] 走不完的关 " + stages);
            }

            if (bad > 0)
            {
                Debug.LogError("[WanBuGuo] " + WanLevels.Count + " 关里有 " + bad + " 关按当前规则走不完，先从第 " + first + " 关看");
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                return;
            }

            Debug.Log("[WanBuGuo] " + WanLevels.Count + " 关都能走完");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }
    }
}
