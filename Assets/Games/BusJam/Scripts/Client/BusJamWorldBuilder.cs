//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 世界几何：环道、两股人流的路径、停车场底图，以及车辆的出入场路径
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;

namespace BusJam.Client
{
    /// <summary>一条折线路径，按弧长取点</summary>
    public sealed class BusJamPath2D
    {
        private readonly Vector2[] mPoints;
        private readonly float[] mCumulative;

        public BusJamPath2D(List<Vector2> points)
        {
            var clean = new List<Vector2>(points.Count);
            for (var i = 0; i < points.Count; i++)
            {
                if (clean.Count == 0 || Vector2.Distance(clean[clean.Count - 1], points[i]) > 0.0001f)
                {
                    clean.Add(points[i]);
                }
            }

            if (clean.Count == 0)
            {
                clean.Add(Vector2.zero);
            }

            mPoints = clean.ToArray();
            mCumulative = new float[mPoints.Length];
            for (var i = 1; i < mPoints.Length; i++)
            {
                mCumulative[i] = mCumulative[i - 1] + Vector2.Distance(mPoints[i - 1], mPoints[i]);
            }

            Length = mCumulative[mCumulative.Length - 1];
        }

        /// <summary>路径总长</summary>
        public float Length { get; }

        /// <summary>按弧长取点和方向</summary>
        public Vector2 Sample(float distance, out Vector2 direction)
        {
            if (mPoints.Length == 1)
            {
                direction = Vector2.up;
                return mPoints[0];
            }

            distance = Mathf.Clamp(distance, 0f, Length);
            var index = 1;
            while (index < mPoints.Length - 1 && mCumulative[index] < distance)
            {
                index++;
            }

            var a = mPoints[index - 1];
            var b = mPoints[index];
            var segment = mCumulative[index] - mCumulative[index - 1];
            var t = segment <= 0.0001f ? 0f : (distance - mCumulative[index - 1]) / segment;
            direction = (b - a).normalized;
            return Vector2.Lerp(a, b, t);
        }
    }

    /// <summary>
    /// 静态层和路径的生成。所有坐标都是世界坐标（x 向右、z 向下），
    /// 只有最后放进 BusJamStage 时才换成 Graphic 的局部坐标。
    /// </summary>
    public static class BusJamWorldBuilder
    {
        /// <summary>环道半宽</summary>
        public const float RingHalf = 0.62f;

        private const float StreamLaneOffset0 = -0.54f;
        private const float StreamLaneOffset1 = -0.18f;
        private const float StreamLaneOffset2 = 0.18f;
        private const float StreamLaneOffset3 = 0.54f;

        private static readonly List<Vector2>[] sStreamPaths = new List<Vector2>[2];
        private static readonly BusJamPath2D[] sStreamPathCache = new BusJamPath2D[2];
        private static readonly int[] sVisibleRows = new int[2];

        /// <summary>人流路径（从环的汇入点往外到屏幕上方）</summary>
        public static List<Vector2> StreamPath(int arm)
        {
            if (sStreamPaths[arm] != null)
            {
                return sStreamPaths[arm];
            }

            var side = arm == 0 ? -1f : 1f;
            BusJamConst.RingPoint(BusJamConst.CellU(BusJamConst.JoinCell[arm]), RingHalf - 0.05f,
                out var joinX, out var joinZ, out _, out _);
            var path = new List<Vector2>
            {
                new Vector2(joinX, joinZ),
                new Vector2(joinX, -13.3f),
                new Vector2(side * 4.75f, -15.1f),
                new Vector2(side * 4.75f, -16.4f),
            };
            sStreamPaths[arm] = path;
            sStreamPathCache[arm] = new BusJamPath2D(path);
            sVisibleRows[arm] = ComputeVisibleRows(path);
            return path;
        }

        /// <summary>屏幕上方多留几行，人走进画面时已经在动</summary>
        private const int StreamExtraRows = 4;

        /// <summary>人流里在屏幕内能看到几行</summary>
        public static int StreamVisibleRows(int arm)
        {
            StreamPath(arm);
            return sVisibleRows[arm];
        }

        /// <summary>需要摆位置、需要画的人数。再往队尾的人叠在最后一行，不必每帧更新。</summary>
        public static int StreamDrawnCount(int arm)
        {
            return (StreamVisibleRows(arm) + StreamExtraRows) * BusJamConst.Lanes;
        }

        private static int ComputeVisibleRows(List<Vector2> points)
        {
            var path = new BusJamPath2D(points);
            var rowLength = BusJamConst.RingLength / BusJamConst.Rows;
            var distance = 0f;
            while (distance < path.Length)
            {
                var point = path.Sample(distance, out _);
                if (point.y <= -15.2f)
                {
                    break;
                }

                distance += 0.05f;
            }

            return Mathf.FloorToInt(distance / rowLength);
        }

        /// <summary>人流第 k 个人（0 是队首）的位置</summary>
        public static Vector2 StreamPoint(int arm, int k, int laneIndex)
        {
            StreamPath(arm);
            var path = sStreamPathCache[arm];
            var rowLength = BusJamConst.RingLength / BusJamConst.Rows;
            var row = k / BusJamConst.Lanes;
            var maxRow = StreamVisibleRows(arm) + StreamExtraRows - 1;
            if (row > maxRow)
            {
                row = maxRow;
            }

            var distance = 0.12f + row * rowLength;
            var point = path.Sample(distance, out var direction);
            var lane = laneIndex % 4;
            var offset = lane == 0 ? StreamLaneOffset0
                : lane == 1 ? StreamLaneOffset1
                : lane == 2 ? StreamLaneOffset2
                : StreamLaneOffset3;
            var normal = new Vector2(-direction.y, direction.x);
            return point + normal * offset;
        }

        /// <summary>生成静态层：环道、人流道、停车场底、车位、地砖</summary>
        public static void BuildStatic(BusJamLevel level, BusJamJamLayout jam, BusJamLayout layout,
            List<BusJamQuad> quads)
        {
            quads.Clear();

            // 环道地面 + 内外两道矮墙
            var step = 0.25f;
            for (var u = 0f; u < BusJamConst.RingLength; u += step)
            {
                BusJamConst.RingPoint(u, -RingHalf, out var ax, out var az, out _, out _);
                BusJamConst.RingPoint(u + step, -RingHalf, out var bx, out var bz, out _, out _);
                BusJamConst.RingPoint(u + step, RingHalf, out var cx, out var cz, out _, out _);
                BusJamConst.RingPoint(u, RingHalf, out var dx, out var dz, out _, out _);
                AddWorldQuad(quads, layout, new Vector2(ax, az), new Vector2(bx, bz), new Vector2(cx, cz),
                    new Vector2(dx, dz), new Color(0.945f, 0.953f, 0.965f));
            }

            for (var u = 0f; u < BusJamConst.RingLength; u += step)
            {
                AddWall(quads, layout, u, step, -RingHalf - 0.07f);
                AddWall(quads, layout, u, step, RingHalf + 0.07f);
            }

            // 两股人流的地面
            for (var arm = 0; arm < 2; arm++)
            {
                var path = new BusJamPath2D(StreamPath(arm));
                var segments = Mathf.Max(1, Mathf.CeilToInt(path.Length / 0.3f));
                for (var i = 0; i < segments; i++)
                {
                    var d0 = path.Length * i / segments;
                    var d1 = path.Length * (i + 1) / segments;
                    var p0 = path.Sample(d0, out var dir0);
                    var p1 = path.Sample(d1, out var dir1);
                    var n0 = new Vector2(-dir0.y, dir0.x) * 0.76f;
                    var n1 = new Vector2(-dir1.y, dir1.x) * 0.76f;
                    AddWorldQuad(quads, layout, p0 - n0, p1 - n1, p1 + n1, p0 + n0,
                        new Color(0.945f, 0.953f, 0.965f));
                }
            }

            // 停车带
            AddWorldRect(quads, layout, -6.5f, BusJamConst.SpotNearZ - 0.5f, 6.5f,
                BusJamConst.SpotFarZ + 1.3f, new Color(0.357f, 0.380f, 0.424f));

            for (var k = 0; k < BusJamConst.Spots; k++)
            {
                var x = BusJamConst.SpotX(k);
                var color = k == 0 ? new Color(0.914f, 0.725f, 0.286f) : new Color(0.424f, 0.451f, 0.498f);
                AddWorldRect(quads, layout, x - 0.545f, BusJamConst.SpotNearZ, x + 0.545f,
                    BusJamConst.SpotFarZ, color);
            }

            // 停车场一格一格的地砖
            for (var y = 0; y < level.H; y++)
            {
                for (var x = 0; x < level.W; x++)
                {
                    if (jam.Mask[y * level.W + x] == 0)
                    {
                        continue;
                    }

                    jam.CellToWorld(x + 0.5f - level.W / 2f, y + 0.5f - level.H / 2f, out var wx, out var wz);
                    var center = layout.LocalWorld(wx, wz);
                    var size = jam.Scale * 1.06f * layout.Scale;
                    quads.Add(new BusJamQuad
                    {
                        Center = center,
                        Size = new Vector2(size, size),
                        Angle = 45f,
                        Color = new Color(0.827f, 0.847f, 0.875f),
                        Shape = BusJamShape.Solid,
                    });
                }
            }
        }

        private static void AddWall(List<BusJamQuad> quads, BusJamLayout layout, float u, float step, float offset)
        {
            BusJamConst.RingPoint(u, offset, out var ax, out var az, out _, out _);
            BusJamConst.RingPoint(u + step, offset, out var bx, out var bz, out _, out _);
            var n = new Vector2(-(bz - az), bx - ax);
            n = n.sqrMagnitude < 0.0001f ? new Vector2(0f, 0.06f) : n.normalized * 0.06f;
            AddWorldQuad(quads, layout, new Vector2(ax, az) - n, new Vector2(bx, bz) - n,
                new Vector2(bx, bz) + n, new Vector2(ax, az) + n, new Color(1f, 1f, 1f, 0.95f));
        }

        private static void AddWorldRect(List<BusJamQuad> quads, BusJamLayout layout, float x0, float z0, float x1,
            float z1, Color color)
        {
            AddWorldQuad(quads, layout, new Vector2(x0, z0), new Vector2(x1, z0), new Vector2(x1, z1),
                new Vector2(x0, z1), color);
        }

        /// <summary>把世界坐标的四个角变成一个局部坐标的四边形</summary>
        public static void AddWorldQuad(List<BusJamQuad> quads, BusJamLayout layout, Vector2 a, Vector2 b, Vector2 c,
            Vector2 d, Color color, BusJamShape shape = BusJamShape.Solid)
        {
            var la = layout.LocalWorld(a.x, a.y);
            var lb = layout.LocalWorld(b.x, b.y);
            var lc = layout.LocalWorld(c.x, c.y);
            var ld = layout.LocalWorld(d.x, d.y);
            var center = (la + lb + lc + ld) * 0.25f;
            var length = Vector2.Distance(la, lb);
            var width = Vector2.Distance(la, ld);
            if (length < 0.01f || width < 0.01f)
            {
                return;
            }

            var direction = (lb - la).normalized;
            quads.Add(new BusJamQuad
            {
                Center = center,
                Size = new Vector2(length, width),
                Angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg,
                Color = color,
                Shape = shape,
            });
        }

        /// <summary>车停进车位后的中心 z</summary>
        public static float ParkedZ(BusJamLevel level, int vid)
        {
            var length = BusJamJamLayout.VehicleLength(level.Vehicles[vid]);
            return BusJamConst.SpotNearZ + 0.12f + length * 0.95f * 0.5f;
        }

        /// <summary>出场路径：从停车场到车位，先竖直往上，再横着走，再进车位</summary>
        public static BusJamPath2D ExitPath(BusJamLevel level, BusJamJamLayout jam, int vid, int spot)
        {
            jam.VehicleCenter(level.Vehicles[vid], level.W, level.H, out var startX, out var startZ);
            var spotX = BusJamConst.SpotX(spot);
            var parkZ = ParkedZ(level, vid);
            var points = new List<Vector2>
            {
                new Vector2(startX, startZ),
                new Vector2(startX, BusJamConst.RoadZ),
                new Vector2(spotX, BusJamConst.RoadZ),
                new Vector2(spotX, parkZ),
            };
            return new BusJamPath2D(points);
        }

        /// <summary>离场路径：从车位往前开，再横着开出屏幕</summary>
        public static BusJamPath2D DepartPath(BusJamLevel level, int vid, int spot)
        {
            var spotX = BusJamConst.SpotX(spot);
            var parkZ = ParkedZ(level, vid);
            var dir = spot < 4 ? -1f : 1f;
            var points = new List<Vector2>
            {
                new Vector2(spotX, parkZ),
                new Vector2(spotX, BusJamConst.RoadZ),
                new Vector2(spotX + dir * 24f, BusJamConst.RoadZ),
            };
            return new BusJamPath2D(points);
        }

        /// <summary>轮询：这条路径上第一个挡路的格子（给点选宽容用）</summary>
        public static float CellWorldDistance(BusJamJamLayout jam, BusJamLevel level, int x, int y, Vector2 world)
        {
            jam.CellToWorld(x + 0.5f - level.W / 2f, y + 0.5f - level.H / 2f, out var cx, out var cz);
            return Vector2.Distance(new Vector2(cx, cz), world);
        }

        /// <summary>角度换方向向量（局部坐标，y 向上）</summary>
        public static Vector2 Direction(float angleDegrees)
        {
            var radians = angleDegrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        /// <summary>世界方向转画布局部角度（度）</summary>
        public static float AngleOfWorldDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                return 90f;
            }

            return Mathf.Atan2(-direction.y, direction.x) * Mathf.Rad2Deg;
        }
    }
}
