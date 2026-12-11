//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 十二张图各一份能过关的盖法，验证和局内用同一套收支
//---

namespace Town.Common
{

    /// <summary>预定盖法。高 16 位是种类，接着是行和列。</summary>
    public static class TownPlan
    {

        /// <summary>这一张的盖法。没有就返回 null。</summary>
        public static int[] For(int index)
        {
            switch (index)
            {
                case 0:
                    return Pack(
                        At(TownCatalog.KindWell, 5, 3),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindRoad, 4, 4),
                        At(TownCatalog.KindRoad, 6, 4),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindRoad, 8, 4),
                        At(TownCatalog.KindMarket, 5, 5),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 3, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindFarm, 4, 6),
                        At(TownCatalog.KindFarm, 6, 6),
                        At(TownCatalog.KindHouse, 3, 6),
                        At(TownCatalog.KindHouse, 2, 5),
                        At(TownCatalog.KindHouse, 7, 6),
                        At(TownCatalog.KindHouse, 8, 5));
                case 1:
                    return Pack(
                        At(TownCatalog.KindWell, 2, 5),
                        At(TownCatalog.KindRoad, 3, 5),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindRoad, 9, 5),
                        At(TownCatalog.KindMarket, 10, 5),
                        At(TownCatalog.KindFarm, 10, 4),
                        At(TownCatalog.KindFarm, 11, 5),
                        At(TownCatalog.KindRoad, 9, 6),
                        At(TownCatalog.KindRoad, 10, 6),
                        At(TownCatalog.KindRoad, 11, 6),
                        At(TownCatalog.KindRoad, 12, 6),
                        At(TownCatalog.KindHouse, 9, 7),
                        At(TownCatalog.KindHouse, 10, 7),
                        At(TownCatalog.KindHouse, 11, 7),
                        At(TownCatalog.KindHouse, 12, 7));
                case 2:
                    return Pack(
                        At(TownCatalog.KindMill, 3, 2),
                        At(TownCatalog.KindRoad, 3, 3),
                        At(TownCatalog.KindRoad, 4, 3),
                        At(TownCatalog.KindRoad, 5, 3),
                        At(TownCatalog.KindWell, 4, 4),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindMarket, 6, 6),
                        At(TownCatalog.KindFarm, 5, 6),
                        At(TownCatalog.KindFarm, 7, 6),
                        At(TownCatalog.KindRoad, 6, 7),
                        At(TownCatalog.KindRoad, 7, 7),
                        At(TownCatalog.KindRoad, 8, 7),
                        At(TownCatalog.KindHouse, 8, 6),
                        At(TownCatalog.KindHouse, 9, 7));
                case 3:
                    return Pack(
                        At(TownCatalog.KindWell, 4, 4),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindRoad, 6, 4),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindMarket, 6, 3),
                        At(TownCatalog.KindFarm, 5, 3),
                        At(TownCatalog.KindFarm, 7, 4),
                        At(TownCatalog.KindRoad, 6, 6),
                        At(TownCatalog.KindRoad, 6, 7),
                        At(TownCatalog.KindRoad, 6, 8),
                        At(TownCatalog.KindRoad, 4, 8),
                        At(TownCatalog.KindRoad, 5, 8),
                        At(TownCatalog.KindRoad, 7, 8),
                        At(TownCatalog.KindRoad, 8, 8),
                        At(TownCatalog.KindHouse, 4, 9),
                        At(TownCatalog.KindHouse, 5, 9),
                        At(TownCatalog.KindHouse, 6, 9),
                        At(TownCatalog.KindHouse, 7, 9));
                case 4:
                    return Pack(
                        At(TownCatalog.KindWell, 5, 4),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 3, 5),
                        At(TownCatalog.KindMarket, 6, 6),
                        At(TownCatalog.KindFarm, 4, 6),
                        At(TownCatalog.KindFarm, 7, 6),
                        At(TownCatalog.KindFarm, 8, 6),
                        At(TownCatalog.KindRoad, 4, 7),
                        At(TownCatalog.KindRoad, 5, 7),
                        At(TownCatalog.KindRoad, 6, 7),
                        At(TownCatalog.KindRoad, 7, 7),
                        At(TownCatalog.KindRoad, 8, 7),
                        At(TownCatalog.KindHouse, 4, 8),
                        At(TownCatalog.KindHouse, 6, 8),
                        At(TownCatalog.KindHouse, 7, 8),
                        At(TownCatalog.KindHouse, 8, 8));
                case 5:
                    return Pack(
                        At(TownCatalog.KindWell, 2, 2),
                        At(TownCatalog.KindRoad, 3, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindRoad, 5, 2),
                        At(TownCatalog.KindRoad, 6, 2),
                        At(TownCatalog.KindRoad, 7, 2),
                        At(TownCatalog.KindRoad, 8, 2),
                        At(TownCatalog.KindRoad, 9, 2),
                        At(TownCatalog.KindRoad, 10, 2),
                        At(TownCatalog.KindMill, 11, 2),
                        At(TownCatalog.KindRoad, 10, 3),
                        At(TownCatalog.KindRoad, 11, 3),
                        At(TownCatalog.KindMarket, 10, 4),
                        At(TownCatalog.KindFarm, 9, 3),
                        At(TownCatalog.KindFarm, 8, 3),
                        At(TownCatalog.KindRoad, 9, 4),
                        At(TownCatalog.KindRoad, 11, 4),
                        At(TownCatalog.KindRoad, 12, 4),
                        At(TownCatalog.KindHouse, 9, 5),
                        At(TownCatalog.KindHouse, 12, 5));
                case 6:
                    return Pack(
                        At(TownCatalog.KindDock, 2, 1),
                        At(TownCatalog.KindRoad, 3, 1),
                        At(TownCatalog.KindRoad, 4, 1),
                        At(TownCatalog.KindRoad, 5, 1),
                        At(TownCatalog.KindRoad, 6, 1),
                        At(TownCatalog.KindRoad, 6, 2),
                        At(TownCatalog.KindRoad, 5, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindMill, 3, 2),
                        At(TownCatalog.KindRoad, 7, 2),
                        At(TownCatalog.KindRoad, 7, 3),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindWell, 6, 3),
                        At(TownCatalog.KindRoad, 6, 4),
                        At(TownCatalog.KindMarket, 6, 5),
                        At(TownCatalog.KindFarm, 5, 5),
                        At(TownCatalog.KindFarm, 7, 5),
                        At(TownCatalog.KindRoad, 8, 4),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindRoad, 8, 6),
                        At(TownCatalog.KindRoad, 7, 6),
                        At(TownCatalog.KindHouse, 9, 5),
                        At(TownCatalog.KindHouse, 9, 6));
                case 7:
                    return Pack(
                        At(TownCatalog.KindWell, 4, 3),
                        At(TownCatalog.KindWell, 9, 3),
                        At(TownCatalog.KindBarn, 5, 3),
                        At(TownCatalog.KindRoad, 4, 4),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindRoad, 6, 4),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindRoad, 8, 4),
                        At(TownCatalog.KindRoad, 9, 4),
                        At(TownCatalog.KindMarket, 6, 5),
                        At(TownCatalog.KindRoad, 6, 6),
                        At(TownCatalog.KindFarm, 5, 6),
                        At(TownCatalog.KindFarm, 7, 6),
                        At(TownCatalog.KindFarm, 8, 6),
                        At(TownCatalog.KindRoad, 3, 7),
                        At(TownCatalog.KindRoad, 4, 7),
                        At(TownCatalog.KindRoad, 5, 7),
                        At(TownCatalog.KindRoad, 6, 7),
                        At(TownCatalog.KindRoad, 7, 7),
                        At(TownCatalog.KindRoad, 8, 7),
                        At(TownCatalog.KindRoad, 9, 7),
                        At(TownCatalog.KindRoad, 10, 7),
                        At(TownCatalog.KindHouse, 3, 8),
                        At(TownCatalog.KindHouse, 4, 8),
                        At(TownCatalog.KindHouse, 5, 8),
                        At(TownCatalog.KindHouse, 6, 8),
                        At(TownCatalog.KindHouse, 7, 8),
                        At(TownCatalog.KindHouse, 8, 8),
                        At(TownCatalog.KindHouse, 9, 8),
                        At(TownCatalog.KindHouse, 10, 8));
                case 8:
                    return Pack(
                        At(TownCatalog.KindTimber, 3, 1),
                        At(TownCatalog.KindRoad, 4, 1),
                        At(TownCatalog.KindRoad, 5, 1),
                        At(TownCatalog.KindRoad, 6, 1),
                        At(TownCatalog.KindRoad, 7, 1),
                        At(TownCatalog.KindWell, 8, 1),
                        At(TownCatalog.KindRoad, 3, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindWarehouse, 5, 2),
                        At(TownCatalog.KindMill, 6, 2),
                        At(TownCatalog.KindRoad, 7, 2),
                        At(TownCatalog.KindBarn, 8, 2),
                        At(TownCatalog.KindWell, 4, 3),
                        At(TownCatalog.KindRoad, 5, 3),
                        At(TownCatalog.KindRoad, 6, 3),
                        At(TownCatalog.KindRoad, 7, 3),
                        At(TownCatalog.KindMarket, 8, 3),
                        At(TownCatalog.KindHouse, 9, 3),
                        At(TownCatalog.KindHouse, 10, 3),
                        At(TownCatalog.KindTheater, 11, 3),
                        At(TownCatalog.KindRoad, 4, 4),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindRoad, 8, 4),
                        At(TownCatalog.KindRoad, 9, 4),
                        At(TownCatalog.KindRoad, 10, 4),
                        At(TownCatalog.KindRoad, 11, 4),
                        At(TownCatalog.KindClay, 3, 5),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindFarm, 9, 5),
                        At(TownCatalog.KindFarm, 10, 5),
                        At(TownCatalog.KindRoad, 7, 6),
                        At(TownCatalog.KindRoad, 7, 7),
                        At(TownCatalog.KindRoad, 7, 8),
                        At(TownCatalog.KindDock, 6, 8));
                case 9:
                    return Pack(
                        At(TownCatalog.KindMill, 3, 1),
                        At(TownCatalog.KindRoad, 3, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindRoad, 5, 2),
                        At(TownCatalog.KindRoad, 6, 2),
                        At(TownCatalog.KindRoad, 7, 2),
                        At(TownCatalog.KindRoad, 8, 2),
                        At(TownCatalog.KindRoad, 9, 2),
                        At(TownCatalog.KindWell, 4, 3),
                        At(TownCatalog.KindWell, 9, 3),
                        At(TownCatalog.KindBarn, 5, 3),
                        At(TownCatalog.KindRoad, 6, 3),
                        At(TownCatalog.KindRoad, 7, 3),
                        At(TownCatalog.KindRoad, 8, 3),
                        At(TownCatalog.KindFarm, 4, 4),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindMarket, 6, 4),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindFarm, 8, 4),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindRoad, 3, 5),
                        At(TownCatalog.KindRoad, 3, 6),
                        At(TownCatalog.KindRoad, 3, 7),
                        At(TownCatalog.KindHouse, 5, 6),
                        At(TownCatalog.KindPark, 6, 6),
                        At(TownCatalog.KindHouse, 7, 6),
                        At(TownCatalog.KindClinic, 4, 6),
                        At(TownCatalog.KindTemple, 8, 6),
                        At(TownCatalog.KindSchool, 4, 7),
                        At(TownCatalog.KindFarm, 9, 5));
                case 10:
                    return Pack(
                        At(TownCatalog.KindMill, 3, 1),
                        At(TownCatalog.KindRoad, 3, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindRoad, 5, 2),
                        At(TownCatalog.KindRoad, 6, 2),
                        At(TownCatalog.KindWell, 4, 3),
                        At(TownCatalog.KindRoad, 5, 3),
                        At(TownCatalog.KindRoad, 6, 3),
                        At(TownCatalog.KindRoad, 6, 4),
                        At(TownCatalog.KindMarket, 6, 5),
                        At(TownCatalog.KindFarm, 5, 5),
                        At(TownCatalog.KindFarm, 7, 5),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindRoad, 8, 4),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindHouse, 9, 5),
                        At(TownCatalog.KindRoad, 8, 6),
                        At(TownCatalog.KindRoad, 7, 6),
                        At(TownCatalog.KindHouse, 9, 6),
                        At(TownCatalog.KindDock, 6, 6));
                case 11:
                    return Pack(
                        At(TownCatalog.KindMill, 3, 1),
                        At(TownCatalog.KindRoad, 3, 2),
                        At(TownCatalog.KindRoad, 4, 2),
                        At(TownCatalog.KindRoad, 5, 2),
                        At(TownCatalog.KindRoad, 6, 2),
                        At(TownCatalog.KindRoad, 7, 2),
                        At(TownCatalog.KindRoad, 8, 2),
                        At(TownCatalog.KindRoad, 9, 2),
                        At(TownCatalog.KindWell, 4, 3),
                        At(TownCatalog.KindWell, 9, 3),
                        At(TownCatalog.KindBarn, 5, 3),
                        At(TownCatalog.KindRoad, 6, 3),
                        At(TownCatalog.KindRoad, 7, 3),
                        At(TownCatalog.KindRoad, 8, 3),
                        At(TownCatalog.KindFarm, 4, 4),
                        At(TownCatalog.KindRoad, 5, 4),
                        At(TownCatalog.KindMarket, 6, 4),
                        At(TownCatalog.KindRoad, 7, 4),
                        At(TownCatalog.KindFarm, 8, 4),
                        At(TownCatalog.KindRoad, 4, 5),
                        At(TownCatalog.KindRoad, 5, 5),
                        At(TownCatalog.KindRoad, 6, 5),
                        At(TownCatalog.KindRoad, 7, 5),
                        At(TownCatalog.KindRoad, 8, 5),
                        At(TownCatalog.KindRoad, 3, 5),
                        At(TownCatalog.KindRoad, 3, 6),
                        At(TownCatalog.KindHouse, 5, 6),
                        At(TownCatalog.KindPark, 6, 6),
                        At(TownCatalog.KindHouse, 7, 6),
                        At(TownCatalog.KindClinic, 4, 6),
                        At(TownCatalog.KindTemple, 8, 6),
                        At(TownCatalog.KindSchool, 2, 6),
                        At(TownCatalog.KindFarm, 10, 5),
                        At(TownCatalog.KindRoad, 9, 5),
                        At(TownCatalog.KindRoad, 9, 6),
                        At(TownCatalog.KindRoad, 9, 7),
                        At(TownCatalog.KindRoad, 8, 7),
                        At(TownCatalog.KindRoad, 7, 7),
                        At(TownCatalog.KindDock, 6, 7));
                default:
                    return null;
            }
        }

        /// <summary>拆开一条盖法。</summary>
        public static void Unpack(int packed, out int kind, out int col, out int row)
        {
            kind = packed >> 16;
            row = (packed >> 8) & 255;
            col = packed & 255;
        }

        private static int At(int kind, int col, int row)
        {
            return (kind << 16) | (row << 8) | col;
        }

        private static int[] Pack(params int[] cells)
        {
            return cells;
        }
    }
}
