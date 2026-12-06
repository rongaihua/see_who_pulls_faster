//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 把一次点击转给游戏层
//---------------------------------------------------------------------------------------

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BusJam.Client
{
    /// <summary>
    /// 盖在游戏画面上的透明层，只负责把点击坐标交给 GameView。
    /// 底下的静态层和动态层都不接射线。
    /// </summary>
    public sealed class BusJamTapCatcher : MonoBehaviour, IPointerClickHandler
    {
        /// <summary>点到屏幕坐标时回调</summary>
        public Action<PointerEventData> Clicked;

        public void OnPointerClick(PointerEventData eventData)
        {
            Clicked?.Invoke(eventData);
        }
    }
}
