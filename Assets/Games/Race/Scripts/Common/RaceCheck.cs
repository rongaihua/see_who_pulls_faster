//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 用和局内同一拍确认八条赛道都能跑完
//---

using System;

namespace Race.Common
{

    /// <summary>验证。不过时返回原因，过了返回空。</summary>
    public static class RaceCheck
    {

        /// <summary>加速、出界、车碰车，以及八条赛道。</summary>
        public static string Run()
        {
            var fail = Accel();
            if (fail != null)
            {
                return fail;
            }

            fail = Wall();
            if (fail != null)
            {
                return fail;
            }

            fail = Bump();
            if (fail != null)
            {
                return fail;
            }

            for (var i = 0; i < RaceTracks.Count; i++)
            {
                fail = Solo(i);
                if (fail != null)
                {
                    return fail;
                }

                fail = Field(i);
                if (fail != null)
                {
                    return fail;
                }
            }

            return null;
        }

        private static string Accel()
        {
            var track = RaceTracks.Get(1);
            var cars = One(out _);
            RaceSim.Grid(track, cars);
            ref var car = ref cars[0];
            var time = 0f;
            for (var i = 0; i < 90; i++)
            {
                time += RaceSim.TickDt;
                RaceSim.TickCar(track, ref car, 0f, 1f, RaceSim.MaxSpeed, time);
            }

            if (car.Speed < 120f || car.Speed > RaceSim.MaxSpeed + 1f)
            {
                return "油门没有把车加速到该有的速度";
            }

            if (float.IsNaN(car.X) || float.IsNaN(car.Y))
            {
                return "车的位置坏了";
            }

            return null;
        }

        private static string Wall()
        {
            var track = RaceTracks.Get(0);
            var cars = One(out _);
            RaceSim.Grid(track, cars);
            if (track.MaxX - track.MinX < track.MaxY - track.MinY)
            {
                cars[0].X += 400f;
            }
            else
            {
                cars[0].Y += 400f;
            }

            cars[0].Speed = 200f;
            var before = cars[0].Speed;
            RaceSim.TickCar(track, ref cars[0], 0f, 1f, RaceSim.MaxSpeed, RaceSim.TickDt);
            if (cars[0].Speed > before * 0.95f)
            {
                return "冲出赛道没有减速";
            }

            var limit = track.Width * 0.5f;
            var dx = cars[0].X - track.X[0];
            var dy = cars[0].Y - track.Y[0];
            if (dx * dx + dy * dy > (limit + 80f) * (limit + 80f))
            {
                return "冲出赛道没有被拉回来";
            }

            return null;
        }

        private static string Bump()
        {
            var track = RaceTracks.Get(0);
            var cars = new RaceCar[2];
            RaceSim.Grid(track, cars);
            cars[1].X = cars[0].X + 4f;
            cars[1].Y = cars[0].Y;
            cars[0].Speed = 40f;
            cars[1].Speed = 40f;
            RaceSim.Step(track, cars, 0f, 0f, RaceSim.TickDt);
            var dx = cars[0].X - cars[1].X;
            var dy = cars[0].Y - cars[1].Y;
            var min = RaceSim.Radius * 2f - 0.6f;
            if (dx * dx + dy * dy < min * min)
            {
                return "两辆车叠在一起没有分开";
            }

            return null;
        }

        private static string Solo(int index)
        {
            var track = RaceTracks.Get(index);
            var cars = One(out _);
            RaceSim.Grid(track, cars);
            var time = 0f;
            for (var i = 0; i < 14000 && !cars[0].Finished; i++)
            {
                time += RaceSim.TickDt;
                RaceDrive.Steer(track, cars[0], RaceSim.MaxSpeed, out var steer, out var throttle);
                RaceSim.TickCar(track, ref cars[0], steer, throttle, RaceSim.MaxSpeed, time);
                if (float.IsNaN(cars[0].X))
                {
                    return track.Name + " 车的位置坏了";
                }
            }

            if (!cars[0].Finished || cars[0].Lap < RaceTrack.Laps)
            {
                return track.Name + " 单车没跑完，停在第 " + cars[0].Lap + " 圈";
            }

            return null;
        }

        private static string Field(int index)
        {
            var track = RaceTracks.Get(index);
            var cars = new RaceCar[RaceSim.CarCount];
            RaceSim.Grid(track, cars);
            var time = 0f;
            for (var i = 0; i < 14000 && !cars[0].Finished; i++)
            {
                time += RaceSim.TickDt;
                RaceDrive.Steer(track, cars[0], RaceSim.MaxSpeed, out var steer, out var throttle);
                RaceSim.Step(track, cars, steer, throttle, time);
            }

            if (!cars[0].Finished)
            {
                return track.Name + " 四辆车一起跑时玩家没到终点";
            }

            return null;
        }

        private static RaceCar[] One(out RaceCar[] cars)
        {
            cars = new RaceCar[1];
            return cars;
        }
    }
}
