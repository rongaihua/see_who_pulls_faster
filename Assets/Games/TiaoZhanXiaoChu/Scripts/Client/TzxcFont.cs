//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-03
// Desc: 指向 Libra 的阿里妈妈方圆体，挑战消除只持有这份引用和描边材质
//---

using TMPro;
using UnityEngine;

namespace Tzxc.Client
{
    /// <summary>
    /// 放在 Resources 里，运行时从这里拿到字体。字体文件本身在 Libra。
    /// </summary>
    public sealed class TzxcFont : ScriptableObject
    {
        public TMP_FontAsset Font;
    }
}
