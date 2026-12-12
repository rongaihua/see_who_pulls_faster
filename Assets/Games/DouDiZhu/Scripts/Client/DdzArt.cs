//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 战舰工程里的 54 张牌面和深色牌背
//---

using UnityEngine;
using DouDiZhu.Common;

namespace DouDiZhu.Client
{

    /// <summary>牌面图。打开牌桌时读一次。某张没有就退回画的字。</summary>
    public static class DdzArt
    {

        private static Sprite[] sFace;

        private static Sprite sBack;

        private static Sprite sTable;

        private static bool sReady;

        /// <summary>这一张的牌面。没有图就返回空。</summary>
        public static Sprite Face(int card)
        {
            Load();
            if (card < 0 || card >= DdzCard.Count)
            {
                return null;
            }

            return sFace[card];
        }

        /// <summary>扣着的牌背。</summary>
        public static Sprite Back()
        {
            Load();
            return sBack;
        }

        /// <summary>俯视的空牌桌。没有就返回空，界面退回色块。</summary>
        public static Sprite Table()
        {
            Load();
            return sTable;
        }

        private static void Load()
        {
            if (sReady)
            {
                return;
            }

            sReady = true;
            sFace = new Sprite[DdzCard.Count];
            for (var suit = 0; suit < 4; suit++)
            {
                for (var rank = 0; rank <= DdzCard.Two; rank++)
                {
                    var card = DdzCard.Make(rank, suit);
                    sFace[card] = Resources.Load<Sprite>("DouDiZhu/Cards/s" + suit + "_" + rank);
                }
            }

            sFace[DdzCard.JokerSmall] = Resources.Load<Sprite>("DouDiZhu/Cards/joker_s");
            sFace[DdzCard.JokerBig] = Resources.Load<Sprite>("DouDiZhu/Cards/joker_b");
            sBack = Resources.Load<Sprite>("DouDiZhu/Cards/back");
            sTable = Resources.Load<Sprite>("DouDiZhu/table");
        }
    }
}
