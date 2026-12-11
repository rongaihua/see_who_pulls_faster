//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营的建筑和地形图。打开对局时读一次
//---

using Town.Common;
using UnityEngine;

namespace Town.Client
{

    /// <summary>
    /// 贴图引用。来自 IsoCity，裁过仍用原来的许可证。
    /// 某张没读到时，那一格仍用色块。
    /// </summary>
    public static class TownArt
    {

        private static bool sReady;
        private static Sprite[] sKind;

        /// <summary>水面。菱形，铺在水格上。</summary>
        public static Sprite Water { get; private set; }

        /// <summary>林子。叠在草地菱形上。</summary>
        public static Sprite Tree { get; private set; }

        /// <summary>这种建筑的图。路和空地没有，返回空。</summary>
        public static Sprite ForKind(int kind)
        {
            if (sKind == null || kind < 0 || kind >= sKind.Length)
            {
                return null;
            }

            return sKind[kind];
        }

        /// <summary>读一次。没读到的留空，下次打开不再试。</summary>
        public static void Load()
        {
            if (sReady)
            {
                return;
            }

            sKind = new Sprite[TownCatalog.KindCount];
            sKind[TownCatalog.KindHouse] = Resources.Load<Sprite>("Town/house");
            sKind[TownCatalog.KindFarm] = Resources.Load<Sprite>("Town/farm");
            sKind[TownCatalog.KindWell] = Resources.Load<Sprite>("Town/well");
            sKind[TownCatalog.KindMarket] = Resources.Load<Sprite>("Town/market");
            sKind[TownCatalog.KindMill] = Resources.Load<Sprite>("Town/mill");
            sKind[TownCatalog.KindPark] = Resources.Load<Sprite>("Town/park");
            sKind[TownCatalog.KindBarn] = Resources.Load<Sprite>("Town/barn");
            Water = Resources.Load<Sprite>("Town/water");
            Tree = Resources.Load<Sprite>("Town/tree");
            sReady = true;
        }
    }
}
