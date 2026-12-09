//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 一辆车。位置和圈数都在这一份上
//---

namespace Race.Common
{

    /// <summary>一辆车。调用方拿着数组里的这一份。</summary>
    public struct RaceCar
    {

        /// <summary>位置。</summary>
        public float X;

        /// <summary>位置。</summary>
        public float Y;

        /// <summary>车头朝向，弧度，0 向右。</summary>
        public float Angle;

        /// <summary>沿车头的速度。倒车为负。</summary>
        public float Speed;

        /// <summary>沿中线走到哪。整数部分是段号，绕回一圈会进位到 Lap。</summary>
        public float Progress;

        /// <summary>已经跑完的圈数。</summary>
        public int Lap;

        /// <summary>跑完规定圈数。</summary>
        public bool Finished;

        /// <summary>跑完时的秒数。还没完是 0。</summary>
        public float FinishTime;
    }
}
