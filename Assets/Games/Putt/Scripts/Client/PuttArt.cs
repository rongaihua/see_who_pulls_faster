//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 推杆的草地和木墙贴图。打开一洞时读一次
//---

using UnityEngine;

namespace Putt.Client
{

    /// <summary>
    /// 贴图引用。球没有可用的正面图，仍是白块。
    /// </summary>
    public static class PuttArt
    {

        private static bool sReady;

        /// <summary>草地。</summary>
        public static Sprite Grass { get; private set; }

        /// <summary>木墙。</summary>
        public static Sprite Wood { get; private set; }

        /// <summary>读一次。草地没读到就留着，下次打开再试。</summary>
        public static void Load()
        {
            if (sReady)
            {
                return;
            }

            Grass = Resources.Load<Sprite>("Putt/grass");
            if (Grass == null)
            {
                return;
            }

            Wood = Resources.Load<Sprite>("Putt/wood");
            sReady = true;
        }
    }
}
