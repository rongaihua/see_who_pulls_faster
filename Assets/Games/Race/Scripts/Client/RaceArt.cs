//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 竞速的草地、沥青和车。打开界面时读一次
//---

using UnityEngine;

namespace Race.Client
{

    /// <summary>
    /// 贴图引用。车图车头朝右，和车上 Angle 为 0 的朝向一致。
    /// 某张没读到时，那一格仍用色块。
    /// </summary>
    public static class RaceArt
    {

        private static readonly string[] CarPath =
        {
            "Race/carRed",
            "Race/carBlue",
            "Race/carYellow",
            "Race/carGreen"
        };

        private static bool sReady;
        private static Sprite[] sCars;

        /// <summary>草地。</summary>
        public static Sprite Grass { get; private set; }

        /// <summary>路面。</summary>
        public static Sprite Asphalt { get; private set; }

        /// <summary>第几辆车的图。没有就是空。</summary>
        public static Sprite Car(int index)
        {
            if (sCars == null || index < 0 || index >= sCars.Length)
            {
                return null;
            }

            return sCars[index];
        }

        /// <summary>读一次。草地没读到就留着，下次打开再试。</summary>
        public static void Load()
        {
            if (sReady)
            {
                return;
            }

            Grass = Resources.Load<Sprite>("Race/grass");
            if (Grass == null)
            {
                return;
            }

            Asphalt = Resources.Load<Sprite>("Race/asphalt");
            sCars = new Sprite[CarPath.Length];
            for (var i = 0; i < CarPath.Length; i++)
            {
                sCars[i] = Resources.Load<Sprite>(CarPath[i]);
            }

            sReady = true;
        }
    }
}
