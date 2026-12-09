//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 沿赛道往前看，给出转向和油门。玩家不用这套
//---

using System;

namespace Race.Common
{

    /// <summary>电脑和验证用同一套看路。只算这一拍的油门和方向，不改车。</summary>
    public static class RaceDrive
    {

        /// <summary>看前面这一点，偏差大就收油。</summary>
        public static void Steer(RaceTrack track, RaceCar car, float cap, out float steer, out float throttle)
        {
            var count = track.Count;
            var at = car.Progress + 4.2f;
            if (at >= count)
            {
                at -= count;
            }

            var i = (int)at;
            if (i >= count)
            {
                i = 0;
            }

            var j = i + 1;
            if (j >= count)
            {
                j = 0;
            }

            var t = at - i;
            var tx = track.X[i] + (track.X[j] - track.X[i]) * t;
            var ty = track.Y[i] + (track.Y[j] - track.Y[i]) * t;
            var want = Math.Atan2(ty - car.Y, tx - car.X);
            var diff = want - car.Angle;
            while (diff > Math.PI)
            {
                diff -= Math.PI * 2.0;
            }

            while (diff < -Math.PI)
            {
                diff += Math.PI * 2.0;
            }

            steer = (float)(diff / 0.48);
            if (steer > 1f)
            {
                steer = 1f;
            }
            else if (steer < -1f)
            {
                steer = -1f;
            }

            var ad = Math.Abs(diff);
            if (car.Speed > cap)
            {
                throttle = -0.4f;
            }
            else if (ad > 0.9)
            {
                throttle = -0.35f;
            }
            else if (ad > 0.42)
            {
                throttle = 0.2f;
            }
            else
            {
                throttle = 1f;
            }
        }
    }
}
