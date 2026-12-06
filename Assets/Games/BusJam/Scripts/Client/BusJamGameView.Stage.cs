//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 关卡表现：车、乘客、走路的人、尘土，以及规则事件到动画的映射
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;

namespace BusJam.Client
{
    public sealed partial class BusJamGameView
    {
        private enum VehicleMode
        {
            Lot,
            Drive,
            Parked,
            Depart,
            Gone,
        }

        private sealed class VehicleVisual
        {
            public int Vid;
            public VehicleMode Mode;
            public Vector2 Pos;
            public float Angle;
            public float Scale;
            public int Spot = -1;
            public int Filled;
            public float T0;
            public float T;
            public float GrowFrom;
            public float LastBoard;
            public float BumpAt = -9f;
            public bool WillDepart;
            public float DepartAt;
            public BusJamPath2D Path;
            public float DustAt;
        }

        private sealed class RingRider
        {
            public int Color;
            public Vector2 Pos;
            public Vector2 From;
            public float T0;
            public bool HasFrom;
        }

        private sealed class StreamRider
        {
            public int Color;
            public Vector2 Pos;
        }

        private sealed class Walker
        {
            public int Vid;
            public int Spot;
            public int Filled;
            public int Color;
            public Vector2 From;
            public Vector2 To;
            public float T0;
            public float T;
        }

        private sealed class Dust
        {
            public Vector2 Pos;
            public float T0;
            public float Life;
            public float Size;
        }

        private VehicleVisual[] mVehicles;
        private RingRider[] mRing;
        private List<StreamRider>[] mStreams;
        private const int DustCap = 160;

        private readonly List<Walker> mWalkers = new List<Walker>();
        private readonly List<Walker> mWalkerPool = new List<Walker>(32);
        private readonly List<Dust> mDust = new List<Dust>();
        private readonly List<Dust> mDustPool = new List<Dust>(DustCap);
        private float mNow;
        private float mTickAcc;

        /// <summary>按状态重建全部表现对象。开局、撤销、洗牌、排序后调用。</summary>
        private void SyncVisuals()
        {
            if (mState == null)
            {
                return;
            }

            mTickAcc = 0f;
            mWinShown = false;
            mEnded = false;
            mWinAt = -1f;
            mStuckTicks = 0;
            ReturnWalkers();
            ReturnDust();

            mVehicles = new VehicleVisual[mLevel.Vehicles.Length];
            for (var vid = 0; vid < mLevel.Vehicles.Length; vid++)
            {
                var v = mLevel.Vehicles[vid];
                var visual = new VehicleVisual
                {
                    Vid = vid,
                    Mode = VehicleMode.Gone,
                    Scale = ParkScale,
                };

                if (mState.InLot[vid])
                {
                    mJam.VehicleCenter(v, mLevel.W, mLevel.H, out var x, out var z);
                    visual.Mode = VehicleMode.Lot;
                    visual.Pos = new Vector2(x, z);
                    visual.Angle = mJam.VehicleAngle(v);
                    visual.Scale = mJam.Scale;
                }
                else
                {
                    for (var k = 0; k < mState.Parked.Length; k++)
                    {
                        var p = mState.Parked[k];
                        if (p == null || p.Vid != vid)
                        {
                            continue;
                        }

                        visual.Mode = VehicleMode.Parked;
                        visual.Spot = k;
                        visual.Pos = ParkedPosition(k, vid);
                        visual.Angle = 90f;
                        visual.Filled = p.Filled;
                        break;
                    }
                }

                mVehicles[vid] = visual;
            }

            mRing = new RingRider[BusJamConst.Capacity];
            var phase = mState.Rot + mTickAcc - 0.5f;
            for (var slot = 0; slot < mRing.Length; slot++)
            {
                if (mState.Ring[slot] >= 0)
                {
                    mRing[slot] = new RingRider
                    {
                        Color = mState.Ring[slot],
                        Pos = RingPosition(slot, phase),
                    };
                }
            }

            mStreams = new[] { new List<StreamRider>(), new List<StreamRider>() };
            for (var arm = 0; arm < 2; arm++)
            {
                for (var i = mState.Qi[arm]; i < mState.Streams[arm].Length; i++)
                {
                    var k = i - mState.Qi[arm];
                    mStreams[arm].Add(new StreamRider
                    {
                        Color = mState.Streams[arm][i],
                        Pos = BusJamWorldBuilder.StreamPoint(arm, k, i % 4),
                    });
                }
            }
        }

        private Vector2 ParkedPosition(int spot, int vid)
        {
            return new Vector2(BusJamConst.SpotX(spot), BusJamWorldBuilder.ParkedZ(mLevel, vid));
        }

        /// <summary>环上第 slot 个位置现在的世界坐标</summary>
        private Vector2 RingPosition(int slot, float phase)
        {
            var row = slot / BusJamConst.Lanes;
            var lane = slot % BusJamConst.Lanes;
            var u = BusJamConst.CellU(row + phase);
            BusJamConst.RingPoint(u, BusJamConst.LaneOffsets[lane], out var x, out var z, out _, out _);
            return new Vector2(x, z);
        }

        /// <summary>处理规则事件：出场、上车、汇入、满员离场、腾位</summary>
        private void ProcessEvents(List<BusJamEvent> events)
        {
            for (var i = 0; i < events.Count; i++)
            {
                var e = events[i];
                switch (e.Type)
                {
                    case BusJamEventType.Exit:
                    {
                        var vis = e.Vid >= 0 && e.Vid < mVehicles.Length ? mVehicles[e.Vid] : null;
                        if (vis == null)
                        {
                            break;
                        }

                        var path = BusJamWorldBuilder.ExitPath(mLevel, mJam, e.Vid, e.Spot);
                        vis.Mode = VehicleMode.Drive;
                        vis.Path = path;
                        vis.T = path.Length / DriveSpeed + 0.3f;
                        vis.T0 = mNow;
                        vis.LastBoard = mNow + vis.T;
                        vis.GrowFrom = path.Length * 0.35f;
                        vis.Spot = e.Spot;
                        vis.Filled = 0;
                        BusJamAudio.Play(BusJamSfx.Go);
                        break;
                    }

                    case BusJamEventType.Board:
                    {
                        var rider = e.Slot >= 0 && e.Slot < mRing.Length ? mRing[e.Slot] : null;
                        if (e.Slot >= 0 && e.Slot < mRing.Length)
                        {
                            mRing[e.Slot] = null;
                        }

                        var from = rider != null ? rider.Pos : RingPosition(e.Slot, mState.Rot + mTickAcc - 0.5f);
                        var to = new Vector2(BusJamConst.SpotX(e.Spot), BusJamConst.SpotNearZ + 0.05f);
                        var walker = RentWalker();
                        walker.Vid = e.Vid;
                        walker.Spot = e.Spot;
                        walker.Filled = e.Filled;
                        walker.Color = e.Color;
                        walker.From = from;
                        walker.To = to;
                        walker.T0 = mNow;
                        walker.T = 0.25f + Vector2.Distance(from, to) / 8f;
                        mWalkers.Add(walker);

                        var vis = e.Vid >= 0 && e.Vid < mVehicles.Length ? mVehicles[e.Vid] : null;
                        if (vis != null)
                        {
                            vis.LastBoard = Mathf.Max(vis.LastBoard, mNow + walker.T);
                        }

                        break;
                    }

                    case BusJamEventType.Depart:
                    {
                        var vis = e.Vid >= 0 && e.Vid < mVehicles.Length ? mVehicles[e.Vid] : null;
                        if (vis == null)
                        {
                            break;
                        }

                        vis.WillDepart = true;
                        vis.DepartAt = Mathf.Max(mNow, vis.LastBoard) + 0.15f;
                        vis.Filled = mState.SeatsOf(e.Vid);
                        break;
                    }

                    case BusJamEventType.Merge:
                    {
                        var arm = e.Arm;
                        var from = Vector2.zero;
                        if (mStreams[arm].Count > 0)
                        {
                            from = mStreams[arm][0].Pos;
                            mStreams[arm].RemoveAt(0);
                        }
                        else
                        {
                            from = BusJamWorldBuilder.StreamPoint(arm, 0, 0);
                        }

                        if (e.Slot >= 0 && e.Slot < mRing.Length)
                        {
                            mRing[e.Slot] = new RingRider
                            {
                                Color = e.Color,
                                Pos = from,
                                From = from,
                                T0 = mNow,
                                HasFrom = true,
                            };
                        }

                        break;
                    }

                    case BusJamEventType.Freed:
                    {
                        for (var vid = 0; vid < mVehicles.Length; vid++)
                        {
                            var vis = mVehicles[vid];
                            if (vis != null && vis.Spot == e.Spot && vis.Mode == VehicleMode.Parked)
                            {
                                vis.Mode = VehicleMode.Gone;
                            }
                        }

                        break;
                    }
                }
            }
        }

        /// <summary>每帧推进动画：环的位置、人流排队、开车、走路、尘土</summary>
        private void UpdateAnimations(float dt)
        {
            if (mState == null || mRing == null)
            {
                return;
            }

            var phase = mState.Rot + mTickAcc - 0.5f;
            for (var slot = 0; slot < mRing.Length; slot++)
            {
                var rider = mRing[slot];
                if (rider == null)
                {
                    continue;
                }

                var target = RingPosition(slot, phase);
                if (rider.HasFrom)
                {
                    var k = (mNow - rider.T0) / DriveFade;
                    if (k >= 1f)
                    {
                        rider.HasFrom = false;
                        rider.Pos = target;
                    }
                    else
                    {
                        rider.Pos = Vector2.Lerp(rider.From, target, Mathf.Clamp01(k));
                    }
                }
                else
                {
                    rider.Pos = target;
                }
            }

            var lerp = 1f - Mathf.Exp(-dt * 10f);
            for (var arm = 0; arm < 2; arm++)
            {
                var line = mStreams[arm];
                var drawn = VisibleStreamCount(arm);
                for (var k = 0; k < drawn; k++)
                {
                    var target = BusJamWorldBuilder.StreamPoint(arm, k, (mState.Qi[arm] + k) % 4);
                    line[k].Pos = Vector2.Lerp(line[k].Pos, target, lerp);
                }
            }

            for (var vid = 0; vid < mVehicles.Length; vid++)
            {
                var vis = mVehicles[vid];
                if (vis == null)
                {
                    continue;
                }

                if (vis.Mode == VehicleMode.Drive)
                {
                    var k = Mathf.Clamp01((mNow - vis.T0) / Mathf.Max(0.01f, vis.T));
                    var eased = k * k * (3f - 2f * k);
                    var distance = vis.Path.Length * eased;
                    vis.Pos = vis.Path.Sample(distance, out var direction);
                    vis.Angle = BusJamWorldBuilder.AngleOfWorldDirection(direction);
                    var grow = Mathf.Clamp01((distance - vis.GrowFrom) /
                                             Mathf.Max(0.5f, vis.Path.Length - vis.GrowFrom));
                    vis.Scale = Mathf.Lerp(mJam.Scale, ParkScale, grow);
                    if (k >= 1f)
                    {
                        vis.Mode = VehicleMode.Parked;
                        vis.Pos = ParkedPosition(vis.Spot, vid);
                        vis.Angle = 90f;
                        vis.Scale = ParkScale;
                        vis.LastBoard = Mathf.Max(vis.LastBoard, mNow);
                        UpdateBadges();
                    }

                    if (mNow - vis.DustAt > 0.03f && k < 0.95f)
                    {
                        vis.DustAt = mNow;
                        SpawnDust(vis.Pos, vis.Angle, vis.Scale);
                    }
                }
                else if (vis.Mode == VehicleMode.Parked && vis.WillDepart && mNow >= vis.DepartAt)
                {
                    vis.WillDepart = false;
                    vis.Mode = VehicleMode.Depart;
                    vis.Path = BusJamWorldBuilder.DepartPath(mLevel, vid, vis.Spot);
                    vis.T0 = mNow;
                    vis.T = 1.4f;
                    BusJamAudio.Play(BusJamSfx.Full);
                    BusJamAudio.Play(BusJamSfx.Depart);
                }
                else if (vis.Mode == VehicleMode.Depart)
                {
                    var t = (mNow - vis.T0) / vis.T;
                    var distance = Mathf.Min(vis.Path.Length, Mathf.Max(0f, t) * DriveSpeed * 1.8f);
                    vis.Pos = vis.Path.Sample(distance, out var direction);
                    vis.Angle = BusJamWorldBuilder.AngleOfWorldDirection(direction);
                    if (mNow - vis.DustAt > 0.03f && t < 0.9f)
                    {
                        vis.DustAt = mNow;
                        SpawnDust(vis.Pos, vis.Angle, vis.Scale);
                    }

                    if (t >= 1f)
                    {
                        vis.Mode = VehicleMode.Gone;
                        UpdateBadges();
                    }
                }
            }

            for (var i = mWalkers.Count - 1; i >= 0; i--)
            {
                var walker = mWalkers[i];
                var k = Mathf.Clamp01((mNow - walker.T0) / Mathf.Max(0.01f, walker.T));
                if (k < 1f)
                {
                    continue;
                }

                var vis = walker.Vid >= 0 && walker.Vid < mVehicles.Length ? mVehicles[walker.Vid] : null;
                if (vis != null)
                {
                    vis.Filled = Mathf.Max(vis.Filled, walker.Filled);
                }

                BusJamAudio.Play(BusJamSfx.Board);
                ReturnWalkerAt(i);
                UpdateBadges();
            }

            for (var i = mDust.Count - 1; i >= 0; i--)
            {
                if (mNow - mDust[i].T0 > mDust[i].Life)
                {
                    ReturnDustAt(i);
                }
            }
        }

        private int VisibleStreamCount(int arm)
        {
            var drawn = BusJamWorldBuilder.StreamDrawnCount(arm);
            var count = mStreams[arm].Count;
            return count < drawn ? count : drawn;
        }

        private void SpawnDust(Vector2 pos, float angle, float scale)
        {
            Dust dust;
            if (mDust.Count >= DustCap)
            {
                var oldest = 0;
                var oldestAt = mDust[0].T0;
                for (var i = 1; i < mDust.Count; i++)
                {
                    if (mDust[i].T0 < oldestAt)
                    {
                        oldestAt = mDust[i].T0;
                        oldest = i;
                    }
                }

                dust = mDust[oldest];
            }
            else
            {
                dust = RentDust();
                mDust.Add(dust);
            }

            var radians = angle * Mathf.Deg2Rad;
            var forward = new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians));
            var back = pos - forward * (0.55f * scale);
            dust.Pos = back + new Vector2(Random.Range(-0.18f, 0.18f), Random.Range(-0.18f, 0.18f));
            dust.T0 = mNow;
            dust.Life = 0.55f + Random.value * 0.35f;
            dust.Size = 0.6f + Random.value * 0.8f;
        }

        /// <summary>把当前状态交给分拣中心画出来。每帧都画，实例网格不会自己留在屏幕上。</summary>
        private void RenderDynamic()
        {
            if (mDepot == null || mVehicles == null)
            {
                return;
            }

            mDepot.ClearDynamic();

            for (var vid = 0; vid < mVehicles.Length; vid++)
            {
                var vis = mVehicles[vid];
                if (vis == null || vis.Mode == VehicleMode.Gone)
                {
                    continue;
                }

                var v = mLevel.Vehicles[vid];
                var pos = vis.Pos;
                if (vis.Mode == VehicleMode.Lot && mNow - vis.BumpAt < 0.24f)
                {
                    var k = (mNow - vis.BumpAt) / 0.24f;
                    var offset = Mathf.Sin(Mathf.PI * k) * 0.22f * mJam.Scale;
                    var radians = vis.Angle * Mathf.Deg2Rad;
                    pos += new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians)) * offset;
                }

                var mystery = v.Mystery && !mRevealed[vid];
                var parked = vis.Mode == VehicleMode.Parked || vis.Mode == VehicleMode.Depart;
                var showArrow = vis.Mode == VehicleMode.Lot || vis.Mode == VehicleMode.Drive;
                mDepot.AddTruck(pos, vis.Angle, vis.Scale, mState.Colors[vid], mystery,
                    BusJamJamLayout.VehicleLength(v), v.Seats, vis.Filled, parked, showArrow);
            }

            for (var slot = 0; slot < mRing.Length; slot++)
            {
                var rider = mRing[slot];
                if (rider == null)
                {
                    continue;
                }

                var bob = Mathf.Abs(Mathf.Sin(mNow * 7f + slot * 0.35f)) * 0.02f;
                mDepot.AddParcel(rider.Pos, rider.Color, 1f, bob);
            }

            for (var arm = 0; arm < 2; arm++)
            {
                var drawn = VisibleStreamCount(arm);
                for (var k = 0; k < drawn; k++)
                {
                    var rider = mStreams[arm][k];
                    var bob = Mathf.Abs(Mathf.Sin(mNow * 7f + k * 0.4f + arm)) * 0.015f;
                    mDepot.AddParcel(rider.Pos, rider.Color, 1f, bob);
                }
            }

            for (var i = 0; i < mWalkers.Count; i++)
            {
                var walker = mWalkers[i];
                var k = Mathf.Clamp01((mNow - walker.T0) / Mathf.Max(0.01f, walker.T));
                var pos = Vector2.Lerp(walker.From, walker.To, k * k * (3f - 2f * k));
                var bob = Mathf.Abs(Mathf.Sin(mNow * 14f + walker.T0)) * 0.04f;
                mDepot.AddParcel(pos, walker.Color, 0.92f, bob);
            }

            for (var i = 0; i < mDust.Count; i++)
            {
                var dust = mDust[i];
                var k = (mNow - dust.T0) / dust.Life;
                var size = 0.16f * dust.Size * (0.6f + k * 1.2f) * (1f - k * k);
                mDepot.AddDust(dust.Pos, size, (1f - k) * 0.45f, k * 0.2f);
            }
        }

        private Walker RentWalker()
        {
            var n = mWalkerPool.Count;
            if (n == 0)
            {
                return new Walker();
            }

            var walker = mWalkerPool[n - 1];
            mWalkerPool.RemoveAt(n - 1);
            return walker;
        }

        private void ReturnWalkers()
        {
            for (var i = 0; i < mWalkers.Count; i++)
            {
                mWalkerPool.Add(mWalkers[i]);
            }

            mWalkers.Clear();
        }

        /// <summary>倒序删除时把末尾换上来。末尾那个人这一轮已经看过了。</summary>
        private void ReturnWalkerAt(int index)
        {
            var last = mWalkers.Count - 1;
            mWalkerPool.Add(mWalkers[index]);
            mWalkers[index] = mWalkers[last];
            mWalkers.RemoveAt(last);
        }

        private Dust RentDust()
        {
            var n = mDustPool.Count;
            if (n == 0)
            {
                return new Dust();
            }

            var dust = mDustPool[n - 1];
            mDustPool.RemoveAt(n - 1);
            return dust;
        }

        private void ReturnDust()
        {
            for (var i = 0; i < mDust.Count; i++)
            {
                mDustPool.Add(mDust[i]);
            }

            mDust.Clear();
        }

        private void ReturnDustAt(int index)
        {
            var last = mDust.Count - 1;
            mDustPool.Add(mDust[index]);
            mDust[index] = mDust[last];
            mDust.RemoveAt(last);
        }
    }
}
