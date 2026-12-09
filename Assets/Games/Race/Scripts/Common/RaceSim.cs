//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 把一辆车推一拍。加速、转向、出界、车碰车都不分配
//---

using System;

namespace Race.Common
{

    /// <summary>赛道和车都由调用方拿着。这里只改车。</summary>
    public static class RaceSim
    {

        /// <summary>一拍的秒数。</summary>
        public const float TickDt = 1f / 60f;

        /// <summary>车身半径，碰车和出界都用它。</summary>
        public const float Radius = 12f;

        /// <summary>玩家的最高速。</summary>
        public const float MaxSpeed = 250f;

        /// <summary>车上有几辆。0 是玩家。</summary>
        public const int CarCount = 4;

        private const float Accel = 230f;
        private const float Brake = 400f;
        private const float Drag = 0.62f;
        private const float Coast = 48f;
        private const float TurnRate = 3.15f;
        private static readonly float[] AiCap = { 198f, 214f, 186f };

        /// <summary>把车摆到发车格。数组多长摆多少辆，第一辆在中线上。</summary>
        public static void Grid(RaceTrack track, RaceCar[] cars)
        {
            var n = cars.Length;
            var x0 = track.X[0];
            var y0 = track.Y[0];
            var x1 = track.X[1];
            var y1 = track.Y[1];
            var dx = x1 - x0;
            var dy = y1 - y0;
            var len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 0.001)
            {
                len = 1.0;
            }

            var fx = dx / len;
            var fy = dy / len;
            var lx = -fy;
            var ly = fx;
            var heading = Math.Atan2(fy, fx);
            for (var i = 0; i < n; i++)
            {
                float t;
                float side;
                if (n == 1 || i == 0)
                {
                    t = 0.82f;
                    side = 0f;
                }
                else
                {
                    t = 0.06f;
                    side = i == 1 ? -24f : i == 2 ? 24f : 0f;
                }
                cars[i].X = (float)(x0 + dx * t + lx * side);
                cars[i].Y = (float)(y0 + dy * t + ly * side);
                cars[i].Angle = (float)heading;
                cars[i].Speed = 0f;
                cars[i].Progress = t;
                cars[i].Lap = 0;
                cars[i].Finished = false;
                cars[i].FinishTime = 0f;
            }
        }

        /// <summary>
        /// 推一拍。steer 和 throttle 只给玩家，范围都是 -1 到 1。
        /// 另外三辆用和验证同一套看路，并且限速更低。
        /// </summary>
        public static void Step(RaceTrack track, RaceCar[] cars, float steer, float throttle, float time)
        {
            var n = cars.Length;
            if (n > 0 && !cars[0].Finished)
            {
                TickCar(track, ref cars[0], steer, throttle, MaxSpeed, time);
            }

            for (var i = 1; i < n; i++)
            {
                if (cars[i].Finished)
                {
                    continue;
                }

                var cap = AiCap[(i - 1) % AiCap.Length];
                RaceDrive.Steer(track, cars[i], cap, out var aiSteer, out var aiThrottle);
                TickCar(track, ref cars[i], aiSteer, aiThrottle, cap, time);
            }

            Bump(cars);
            for (var i = 0; i < n; i++)
            {
                if (!cars[i].Finished)
                {
                    Keep(track, ref cars[i], time);
                }
            }
        }

        /// <summary>只推一辆，验证单车跑完一圈时用。不碰别的车。</summary>
        public static void TickCar(RaceTrack track, ref RaceCar car, float steer, float throttle, float cap, float time)
        {
            if (car.Finished)
            {
                return;
            }

            if (steer > 1f)
            {
                steer = 1f;
            }
            else if (steer < -1f)
            {
                steer = -1f;
            }

            if (throttle > 1f)
            {
                throttle = 1f;
            }
            else if (throttle < -1f)
            {
                throttle = -1f;
            }

            var rate = TurnRate;
            var abs = car.Speed < 0f ? -car.Speed : car.Speed;
            if (abs < 36f)
            {
                rate *= 0.5f + 0.5f * (abs / 36f);
                if (rate < 1.5f)
                {
                    rate = 1.5f;
                }
            }

            car.Angle += steer * rate * TickDt;
            var accel = throttle >= 0f ? Accel * throttle : Brake * throttle;
            car.Speed += accel * TickDt;
            car.Speed -= car.Speed * Drag * TickDt;
            if (throttle < 0.15f && car.Speed > 0f)
            {
                car.Speed -= Coast * TickDt;
            }
            else if (throttle < 0.15f && car.Speed < 0f)
            {
                car.Speed += Coast * TickDt;
            }

            if (car.Speed > cap)
            {
                car.Speed = cap;
            }
            else if (car.Speed < -80f)
            {
                car.Speed = -80f;
            }

            car.X += (float)Math.Cos(car.Angle) * car.Speed * TickDt;
            car.Y += (float)Math.Sin(car.Angle) * car.Speed * TickDt;
            Keep(track, ref car, time);
        }

        private static void Keep(RaceTrack track, ref RaceCar car, float time)
        {
            var hint = (int)car.Progress;
            Project(track, car.X, car.Y, hint, out var seg, out var along, out var dist, out var cx, out var cy);
            var limit = track.Width * 0.5f - Radius;
            if (dist > limit && dist > 0.001f)
            {
                var nx = (car.X - cx) / dist;
                var ny = (car.Y - cy) / dist;
                car.X = cx + nx * limit;
                car.Y = cy + ny * limit;
                var vx = (float)Math.Cos(car.Angle) * car.Speed;
                var vy = (float)Math.Sin(car.Angle) * car.Speed;
                var outward = vx * nx + vy * ny;
                if (outward > 0f)
                {
                    vx -= outward * nx;
                    vy -= outward * ny;
                    var c = (float)Math.Cos(car.Angle);
                    var s = (float)Math.Sin(car.Angle);
                    car.Speed = vx * c + vy * s;
                }

                if (car.Speed > 60f)
                {
                    car.Speed *= 0.62f;
                }
                else if (car.Speed < 18f && car.Speed > -8f)
                {
                    var next = seg + 1;
                    if (next >= track.Count)
                    {
                        next = 0;
                    }

                    var road = Math.Atan2(track.Y[next] - track.Y[seg], track.X[next] - track.X[seg]);
                    var diff = road - car.Angle;
                    while (diff > Math.PI)
                    {
                        diff -= Math.PI * 2.0;
                    }

                    while (diff < -Math.PI)
                    {
                        diff += Math.PI * 2.0;
                    }

                    car.Angle += (float)diff * 0.12f;
                }
            }

            var progress = seg + along;
            var delta = progress - car.Progress;
            var count = track.Count;
            if (delta > count * 0.5f)
            {
                delta -= count;
            }
            else if (delta < -count * 0.5f)
            {
                delta += count;
            }

            if (delta > 1.8f)
            {
                delta = 1.8f;
            }
            else if (delta < -1.8f)
            {
                delta = -1.8f;
            }

            car.Progress += delta;
            if (car.Progress >= count)
            {
                car.Progress -= count;
                car.Lap++;
                if (car.Lap >= RaceTrack.Laps)
                {
                    car.Finished = true;
                    car.FinishTime = time;
                    car.Speed *= 0.4f;
                }
            }
            else if (car.Progress < 0f)
            {
                car.Progress += count;
                if (car.Lap > 0)
                {
                    car.Lap--;
                }
            }
        }

        private static void Project(RaceTrack track, float x, float y, int hint, out int seg, out float along,
            out float dist, out float cx, out float cy)
        {
            var count = track.Count;
            if (hint < 0 || hint >= count)
            {
                hint = 0;
            }

            Measure(track, hint, x, y, out along, out dist, out cx, out cy);
            seg = hint;
            for (var k = -8; k <= 8; k++)
            {
                if (k == 0)
                {
                    continue;
                }

                var i = hint + k;
                if (i < 0)
                {
                    i += count;
                }
                else if (i >= count)
                {
                    i -= count;
                }

                Measure(track, i, x, y, out var t, out var d, out var px, out var py);
                if (d + 1.5f < dist)
                {
                    seg = i;
                    along = t;
                    dist = d;
                    cx = px;
                    cy = py;
                }
            }

            if (dist <= track.Width)
            {
                return;
            }

            for (var i = 0; i < count; i++)
            {
                Measure(track, i, x, y, out var t, out var d, out var px, out var py);
                if (d + 0.01f < dist)
                {
                    seg = i;
                    along = t;
                    dist = d;
                    cx = px;
                    cy = py;
                }
            }
        }

        private static void Measure(RaceTrack track, int i, float x, float y, out float along, out float dist,
            out float cx, out float cy)
        {
            var j = i + 1;
            if (j >= track.Count)
            {
                j = 0;
            }

            var dx = track.X[j] - track.X[i];
            var dy = track.Y[j] - track.Y[i];
            var len2 = dx * dx + dy * dy;
            var t = 0f;
            if (len2 > 0.0001f)
            {
                t = ((x - track.X[i]) * dx + (y - track.Y[i]) * dy) / len2;
                if (t < 0f)
                {
                    t = 0f;
                }
                else if (t > 1f)
                {
                    t = 1f;
                }
            }

            cx = track.X[i] + dx * t;
            cy = track.Y[i] + dy * t;
            var ox = x - cx;
            var oy = y - cy;
            dist = (float)Math.Sqrt(ox * ox + oy * oy);
            along = t;
        }

        private static void Bump(RaceCar[] cars)
        {
            var n = cars.Length;
            var min = Radius * 2f;
            var min2 = min * min;
            for (var pass = 0; pass < 2; pass++)
            {
                for (var i = 0; i < n; i++)
                {
                    for (var j = i + 1; j < n; j++)
                    {
                        var dx = cars[j].X - cars[i].X;
                        var dy = cars[j].Y - cars[i].Y;
                        var d2 = dx * dx + dy * dy;
                        if (d2 >= min2 || d2 < 0.000001f)
                        {
                            continue;
                        }

                        var dist = (float)Math.Sqrt(d2);
                        var nx = dx / dist;
                        var ny = dy / dist;
                        var push = (min - dist) * 0.5f;
                        cars[i].X -= nx * push;
                        cars[i].Y -= ny * push;
                        cars[j].X += nx * push;
                        cars[j].Y += ny * push;
                        var ivx = (float)Math.Cos(cars[i].Angle) * cars[i].Speed;
                        var ivy = (float)Math.Sin(cars[i].Angle) * cars[i].Speed;
                        var jvx = (float)Math.Cos(cars[j].Angle) * cars[j].Speed;
                        var jvy = (float)Math.Sin(cars[j].Angle) * cars[j].Speed;
                        var closing = (ivx - jvx) * nx + (ivy - jvy) * ny;
                        if (closing > 8f)
                        {
                            Soft(ref cars[i], 0.72f);
                            Soft(ref cars[j], 0.96f);
                        }
                        else if (closing < -8f)
                        {
                            Soft(ref cars[i], 0.96f);
                            Soft(ref cars[j], 0.72f);
                        }
                        else
                        {
                            Soft(ref cars[i], 0.9f);
                            Soft(ref cars[j], 0.9f);
                        }
                    }
                }
            }
        }

        private static void Soft(ref RaceCar car, float keep)
        {
            if (car.Finished)
            {
                return;
            }

            car.Speed *= keep;
        }
    }
}
