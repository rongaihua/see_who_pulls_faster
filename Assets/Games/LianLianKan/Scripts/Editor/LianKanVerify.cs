//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 编辑器里批量验证 50 关都能摆开，并且开局有一步可走
//---

using LianLianKan.Common;
using UnityEditor;
using UnityEngine;

namespace LianLianKan.Editor
{

    /// <summary>
    /// 菜单：LianLianKan/验证全部关卡。用同一盘把 50 关各发一次。
    /// </summary>
    public static class LianKanVerify
    {

        /// <summary>验证全部关卡。</summary>
        [MenuItem("LianLianKan/验证全部关卡")]
        public static void RunAll()
        {
            var board = new LianKanBoard();
            var failed = LianKanLevels.FirstFailure(board);
            if (failed >= 0)
            {
                var level = LianKanLevels.Get(failed);
                Debug.LogError("[LianLianKan] 第 " + (failed + 1) + " 关没通过。列 " + level.Cols +
                               " 行 " + level.Rows + " 图案 " + level.TypeCount + " 对 " + level.PairCount +
                               " 剩下 " + board.TileCount);
                return;
            }

            Debug.Log("[LianLianKan] " + LianKanLevels.Count + "/" + LianKanLevels.Count + " 关通过");
        }
    }
}
