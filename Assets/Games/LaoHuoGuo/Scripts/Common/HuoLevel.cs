//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊一关的盘子、订单和空位
//---

namespace LaoHuoGuo.Common
{

    /// <summary>一张订单。要三份同一种食材。</summary>
    public sealed class HuoOrder
    {

        /// <summary>食材编号。</summary>
        public int FoodId;

        /// <summary>还要几份。</summary>
        public int Need;
    }

    /// <summary>一关。盘子从底到顶，最后一份是面上能点的。</summary>
    public sealed class HuoLevel
    {

        /// <summary>关卡号，从 1 起。</summary>
        public int Stage;

        /// <summary>开局已开的空位。</summary>
        public int SlotCount;

        /// <summary>每个盘子上的食材，底在前。</summary>
        public int[][] Plates;

        /// <summary>按出现顺序的订单。</summary>
        public HuoOrder[] Orders;

        /// <summary>同时亮着的订单数。</summary>
        public int VisibleOrders;
    }
}
