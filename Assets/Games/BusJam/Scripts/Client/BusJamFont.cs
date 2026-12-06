//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 指向 Libra 的阿里妈妈方圆体。字体文件在 Libra，这里只留引用
//---------------------------------------------------------------------------------------

using UnityEngine;

namespace BusJam.Client
{
    /// <summary>
    /// 放在 Resources 里，运行时从这里拿字体。
    /// </summary>
    public sealed class BusJamFont : ScriptableObject
    {
        public Font Font;
    }
}
