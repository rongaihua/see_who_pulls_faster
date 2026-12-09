//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 蹬墙用的人、墙和终点图。打开界面时读一次
//---

using UnityEngine;

namespace WallKick.Client
{

    /// <summary>
    /// 贴图引用。刺没有对应的原图，仍用色块。
    /// </summary>
    public static class WallArt
    {

        private static bool sReady;

        /// <summary>土墙。</summary>
        public static Sprite Wall { get; private set; }

        /// <summary>终点。</summary>
        public static Sprite Goal { get; private set; }

        /// <summary>人。</summary>
        public static Sprite Player { get; private set; }

        /// <summary>读一次。墙没读到就留着，下次打开再试。</summary>
        public static void Load()
        {
            if (sReady)
            {
                return;
            }

            Wall = Resources.Load<Sprite>("WallKick/wall");
            if (Wall == null)
            {
                return;
            }

            Goal = Resources.Load<Sprite>("WallKick/goal");
            Player = Resources.Load<Sprite>("WallKick/player");
            sReady = true;
        }
    }
}
