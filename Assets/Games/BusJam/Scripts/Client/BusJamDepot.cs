//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 快递分拣中心。正交相机看一块 3D 场地：传送带、月台、纸箱和货车都是代码里的方块
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace BusJam.Client
{
    /// <summary>
    /// 关卡画面。规则坐标仍是 x 向右、z 向下，这里把 z 当成 Unity 的 z，y 朝上。
    /// 纸箱和货车按颜色实例绘制，场地只在开局建一次。
    /// </summary>
    public sealed class BusJamDepot : MonoBehaviour
    {
        private const int BatchCap = 1023;

        private static readonly Color Kraft = new Color(0.86f, 0.67f, 0.40f);
        private static readonly Color Mystery = new Color(0.78f, 0.80f, 0.84f);
        private static readonly Color Cab = new Color(0.94f, 0.96f, 0.98f);
        private static readonly Color Glass = new Color(0.16f, 0.22f, 0.30f);
        private static readonly Color Wheel = new Color(0.14f, 0.16f, 0.19f);
        private static readonly Color ArrowWhite = new Color(1f, 1f, 1f, 1f);
        private static readonly Color RailBlue = new Color(0.23f, 0.48f, 0.86f);
        private static readonly Color SafetyYellow = new Color(0.96f, 0.76f, 0.16f);
        private static readonly Color Dock = new Color(0.36f, 0.42f, 0.50f);
        private static readonly Color Bay = new Color(0.50f, 0.56f, 0.63f);
        private static readonly Color Tile = new Color(0.80f, 0.85f, 0.90f);
        private static readonly Color Belt = new Color(0.95f, 0.97f, 0.98f);
        private static readonly Color Island = new Color(0.82f, 0.86f, 0.91f);
        private static readonly Color Wall = new Color(0.78f, 0.86f, 0.94f);
        private static readonly Color ShelfColor = new Color(0.62f, 0.70f, 0.78f);

        private static BusJamDepot sCurrent;
        private static Mesh sCube;
        private static Mesh sCylinder;
        private static Mesh sSphere;
        private static Mesh sQuad;

        private readonly DrawBatch mStaticBox = new DrawBatch();
        private readonly DrawBatch mStaticCylinder = new DrawBatch();
        private readonly DrawBatch mBox = new DrawBatch();
        private readonly DrawBatch mWheel = new DrawBatch();
        private readonly DrawBatch mArrow = new DrawBatch();
        private readonly DrawBatch mMark = new DrawBatch();
        private readonly DrawBatch mDust = new DrawBatch();

        private readonly Matrix4x4[] mMatrices = new Matrix4x4[BatchCap];
        private readonly List<Object> mOwned = new List<Object>();
        private MaterialPropertyBlock mBlock;

        private static readonly int sInstanceColor = Shader.PropertyToID("_InstanceColor");

        private Material mLit;
        private Material mMeshLit;
        private Material mUnlit;
        private Material mMarkMat;
        private Camera mCamera;
        private readonly List<Vector4> mColorBatch = new List<Vector4>(BatchCap);
        private float mJamBottom;
        private Mesh mArrowMesh;
        private bool mReady;
        private int mFitWidth;
        private int mFitHeight;
        private float mFitJam;

        /// <summary>当前关卡的相机。点选和徽章用它把屏幕和世界对上。</summary>
        public Camera BoardCamera
        {
            get { return mCamera; }
        }

        /// <summary>拆掉上一关的场地，建这一关的。</summary>
        public static BusJamDepot Create(BusJamLevel level, BusJamJamLayout jam)
        {
            if (sCurrent != null)
            {
                sCurrent.gameObject.SetActive(false);
                Destroy(sCurrent.gameObject);
                sCurrent = null;
            }

            var go = new GameObject("BusJamDepot");
            var depot = go.AddComponent<BusJamDepot>();
            sCurrent = depot;
            depot.Build(level, jam);
            return depot;
        }

        /// <summary>清空这一帧的纸箱、货车和尘土。场地本身留着。</summary>
        public void ClearDynamic()
        {
            mBox.Clear();
            mWheel.Clear();
            mArrow.Clear();
            mMark.Clear();
            mDust.Clear();
        }

        /// <summary>一只纸箱。箱身是牛皮色，顶上的胶带是分区颜色。</summary>
        public void AddParcel(Vector2 pos, int colorIndex, float scale, float bob)
        {
            var baseY = 0.045f + bob;
            var origin = new Vector3(pos.x, baseY, pos.y);
            var color = BusJamUi.Palette(colorIndex);
            mBox.Add(Matrix4x4.TRS(origin + new Vector3(0f, 0.09f * scale, 0f), Quaternion.identity,
                new Vector3(0.24f, 0.16f, 0.22f) * scale), Kraft);
            mBox.Add(Matrix4x4.TRS(origin + new Vector3(0f, 0.09f * scale, 0f), Quaternion.identity,
                new Vector3(0.255f, 0.055f, 0.23f) * scale), color);
            mBox.Add(Matrix4x4.TRS(origin + new Vector3(0f, 0.175f * scale, 0f), Quaternion.identity,
                new Vector3(0.20f, 0.035f, 0.18f) * scale), Color.Lerp(color, Color.white, 0.25f));
        }

        /// <summary>
        /// 一辆货车。length 是未缩放的车长，scale 是停车场里的缩小。
        /// 车头朝 angle 的前方：0 度朝世界 +X，90 度朝世界 -Z（环的方向）。
        /// </summary>
        public void AddTruck(Vector2 pos, float angleDeg, float scale, int colorIndex, bool mystery, float length,
            int seats, int filled, bool showLoad, bool showArrow)
        {
            var cargo = mystery ? Mystery : BusJamUi.Palette(colorIndex);
            var rot = Facing(angleDeg);
            var world = Matrix4x4.TRS(new Vector3(pos.x, 0f, pos.y), rot, new Vector3(scale, scale, scale));

            var cabLen = 0.48f;
            var gap = 0.03f;
            var body = Mathf.Max(length, cabLen + gap + 0.55f);
            var cargoLen = body - cabLen - gap;
            var front = body * 0.5f;
            var cabZ = front - cabLen * 0.5f;
            var cargoZ = -body * 0.5f + cargoLen * 0.5f;
            var cargoH = seats >= 24 ? 0.78f : 0.46f;
            var cabH = 0.40f;
            var lift = 0.16f;
            var wide = 0.78f;

            AddPart(mBox, world, new Vector3(0f, lift + cargoH * 0.5f, cargoZ), Quaternion.identity,
                new Vector3(wide, cargoH, cargoLen), cargo);
            AddPart(mBox, world, new Vector3(0f, lift + cargoH + 0.02f, cargoZ), Quaternion.identity,
                new Vector3(wide - 0.06f, 0.035f, cargoLen - 0.08f), Color.Lerp(cargo, Color.white, 0.2f));
            AddPart(mBox, world, new Vector3(0f, lift + cabH * 0.5f, cabZ), Quaternion.identity,
                new Vector3(wide - 0.12f, cabH, cabLen), Cab);
            AddPart(mBox, world, new Vector3(0f, lift + cabH * 0.62f, cabZ + cabLen * 0.5f + 0.01f), Quaternion.identity,
                new Vector3(wide - 0.28f, cabH * 0.42f, 0.02f), Glass);
            AddPart(mBox, world, new Vector3(0f, lift + 0.08f, cabZ), Quaternion.identity,
                new Vector3(wide - 0.08f, 0.08f, cabLen * 0.7f), cargo);

            var axles = body >= 2.3f
                ? new[] { -body * 0.34f, -body * 0.02f, cabZ }
                : new[] { -body * 0.22f, cabZ * 0.15f };
            var wheelRot = Quaternion.Euler(0f, 0f, 90f);
            for (var i = 0; i < axles.Length; i++)
            {
                for (var side = -1; side <= 1; side += 2)
                {
                    AddPart(mWheel, world, new Vector3(side * (wide * 0.5f - 0.02f), 0.12f, axles[i]), wheelRot,
                        new Vector3(0.24f, 0.05f, 0.24f), Wheel);
                }
            }

            var roofY = lift + cargoH + 0.06f;
            if (mystery)
            {
                AddPart(mMark, world, new Vector3(0f, roofY, cargoZ), Quaternion.Euler(-90f, 0f, 0f),
                    new Vector3(0.42f, 0.42f, 1f), Color.white);
            }
            else if (showArrow)
            {
                AddPart(mArrow, world, new Vector3(0f, roofY, cargoZ), Quaternion.identity,
                    Vector3.one * (body >= 2.3f ? 1.05f : 0.85f), ArrowWhite);
            }

            if (!showLoad || filled < 4)
            {
                return;
            }

            var rows = Mathf.Max(1, Mathf.RoundToInt(seats / 4f));
            var lit = Mathf.Clamp(filled / 4, 0, rows);
            var pitch = cargoLen * 0.78f / rows;
            for (var row = 0; row < lit; row++)
            {
                var z = cargoZ + cargoLen * 0.36f - (row + 0.5f) * pitch;
                for (var lane = 0; lane < 4; lane++)
                {
                    var point = new Vector3((lane - 1.5f) * 0.15f, lift + cargoH + 0.07f, z);
                    AddPart(mBox, world, point, Quaternion.identity, new Vector3(0.11f, 0.08f, 0.10f), Kraft);
                    AddPart(mBox, world, point + new Vector3(0f, 0.045f, 0f), Quaternion.identity,
                        new Vector3(0.09f, 0.02f, 0.08f), cargo);
                }
            }
        }

        /// <summary>车轮后面的一团灰</summary>
        public void AddDust(Vector2 pos, float size, float alpha, float rise)
        {
            mDust.Add(Matrix4x4.TRS(new Vector3(pos.x, 0.06f + rise, pos.y), Quaternion.identity,
                Vector3.one * size), new Color(0.90f, 0.93f, 0.95f, alpha));
        }

        /// <summary>屏幕点落到地面上的世界坐标（x, z）</summary>
        public bool TryGround(Vector2 screen, out Vector2 world)
        {
            world = Vector2.zero;
            if (mCamera == null)
            {
                return false;
            }

            var ray = mCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.up, Vector3.zero);
            if (!plane.Raycast(ray, out var distance))
            {
                return false;
            }

            var point = ray.GetPoint(distance);
            world = new Vector2(point.x, point.z);
            return true;
        }

        private void LateUpdate()
        {
            if (!mReady)
            {
                return;
            }

            if (Screen.width != mFitWidth || Screen.height != mFitHeight || mJamBottom != mFitJam)
            {
                Fit();
            }

            Draw(mStaticBox, sCube, mLit, true);
            Draw(mStaticCylinder, sCylinder, mLit, true);
            Draw(mBox, sCube, mLit, true);
            Draw(mWheel, sCylinder, mLit, false);
            Draw(mArrow, mArrowMesh, mLit, false);
            Draw(mMark, sQuad, mMarkMat, false);
            Draw(mDust, sSphere, mUnlit, false);
        }

        private void OnDestroy()
        {
            if (sCurrent == this)
            {
                sCurrent = null;
            }

            for (var i = 0; i < mOwned.Count; i++)
            {
                if (mOwned[i] != null)
                {
                    Destroy(mOwned[i]);
                }
            }
        }

        private void Build(BusJamLevel level, BusJamJamLayout jam)
        {
            mBlock = new MaterialPropertyBlock();
            mJamBottom = jam.Bottom + 0.4f;
            EnsurePrimitives();
            mArrowMesh = BuildArrow();
            mOwned.Add(mArrowMesh);

            mLit = LoadMaterial("BusJam/Materials/BusJamLambert", "BusJam/Lambert");
            mUnlit = LoadMaterial("BusJam/Materials/BusJamUnlit", "BusJam/Unlit");
            if (mLit == null || mUnlit == null)
            {
                Debug.LogError("[BusJam] 找不到 BusJam/Lambert 或 BusJam/Unlit");
                return;
            }

            mLit.SetColor(sInstanceColor, Color.white);
            mMeshLit = Own(new Material(mLit));
            mMeshLit.enableInstancing = false;
            mUnlit.SetFloat("_Cutout", 0f);
            mMarkMat = Own(new Material(mUnlit));
            mMarkMat.SetFloat("_Cutout", 1f);
            mMarkMat.SetTexture("_MainTex", Own(QuestionTexture()));
            mMarkMat.renderQueue = 3000;

            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 60f;
            if (QualitySettings.pixelLightCount < 1)
            {
                QualitySettings.pixelLightCount = 1;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.93f, 0.96f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.70f, 0.76f, 0.82f);
            RenderSettings.ambientGroundColor = new Color(0.42f, 0.48f, 0.54f);

            var sunGo = new GameObject("Sun");
            sunGo.transform.SetParent(transform, false);
            sunGo.transform.rotation = Quaternion.LookRotation(new Vector3(7f, -18f, -6f));
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.98f, 0.94f);
            sun.intensity = 1.05f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.65f;
            sun.shadowBias = 0.025f;
            sun.shadowNormalBias = 0.35f;

            BuildFloor();
            BuildBelt();
            BuildStreams();
            BuildIsland();
            BuildDock();
            BuildTiles(level, jam);
            BuildDressing();
            mReady = true;
            Fit();
        }

        private void BuildFloor()
        {
            var tex = Own(GridTexture());
            var mat = Own(new Material(mMeshLit));
            mat.SetTexture("_MainTex", tex);
            mat.SetTextureScale("_MainTex", new Vector2(28f, 28f));
            mat.SetColor(sInstanceColor, Color.white);
            var go = new GameObject("Floor");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(0f, 0f, -4f);
            go.transform.localScale = new Vector3(4.2f, 1f, 4.2f);
            go.AddComponent<MeshFilter>().sharedMesh = PlaneMesh();
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = mat;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }

        private void BuildBelt()
        {
            var length = BusJamConst.RingLength;
            var mesh = Own(Ribbon(length, 96, (s, off) =>
            {
                BusJamConst.RingPoint(s, off, out var x, out var z, out _, out _);
                return new Vector2(x, z);
            }, -BusJamWorldBuilder.RingHalf, BusJamWorldBuilder.RingHalf, 0.04f));
            PlaceMesh("Belt", mesh, Belt, false);

            var step = 0.48f;
            for (var u = 0f; u < length; u += step)
            {
                AddRail(u, step, -BusJamWorldBuilder.RingHalf - 0.07f, 0.18f, RailBlue);
                BusJamConst.RingPoint(u + step * 0.5f, BusJamWorldBuilder.RingHalf, out _, out var z, out _, out _);
                var near = z > BusJamConst.RingCz + 0.35f;
                AddRail(u, step, BusJamWorldBuilder.RingHalf + 0.07f, near ? 0.07f : 0.18f,
                    near ? SafetyYellow : RailBlue);
            }
        }

        private void BuildStreams()
        {
            for (var arm = 0; arm < 2; arm++)
            {
                var path = new BusJamPath2D(BusJamWorldBuilder.StreamPath(arm));
                var mesh = Own(Ribbon(path.Length, 48, (s, off) =>
                {
                    var point = path.Sample(s, out var direction);
                    var normal = new Vector2(-direction.y, direction.x);
                    return point + normal * off;
                }, -0.76f, 0.76f, 0.045f));
                PlaceMesh("Stream" + arm, mesh, Belt, false);

                var step = 0.42f;
                for (var s = 0.2f; s < path.Length - 0.2f; s += step)
                {
                    for (var side = -1; side <= 1; side += 2)
                    {
                        var a = path.Sample(s, out var dirA);
                        var b = path.Sample(Mathf.Min(path.Length, s + step), out _);
                        var normal = new Vector2(-dirA.y, dirA.x) * (0.84f * side);
                        var mid = (a + b) * 0.5f + normal;
                        var delta = b - a;
                        if (delta.sqrMagnitude < 0.0001f)
                        {
                            continue;
                        }

                        var rot = Quaternion.LookRotation(new Vector3(delta.x, 0f, delta.y));
                        mStaticBox.Add(Matrix4x4.TRS(new Vector3(mid.x, 0.12f, mid.y), rot,
                            new Vector3(0.07f, 0.14f, delta.magnitude + 0.04f)), RailBlue);
                    }
                }
            }
        }

        private void BuildIsland()
        {
            const int n = 72;
            var top = new Vector3[n];
            for (var i = 0; i < n; i++)
            {
                BusJamConst.RingPoint(BusJamConst.RingLength * i / n, -BusJamWorldBuilder.RingHalf - 0.12f,
                    out var x, out var z, out _, out _);
                top[i] = new Vector3(x, 0.12f, z);
            }

            var center = new Vector3(0f, 0.12f, BusJamConst.RingCz);
            var verts = new List<Vector3>(n * 4);
            var tris = new List<int>(n * 12);
            verts.Add(center);
            for (var i = 0; i < n; i++)
            {
                verts.Add(top[i]);
            }

            for (var i = 0; i < n; i++)
            {
                tris.Add(0);
                tris.Add(1 + (i + 1) % n);
                tris.Add(1 + i);
            }

            var skirt = verts.Count;
            for (var i = 0; i < n; i++)
            {
                verts.Add(top[i]);
                verts.Add(new Vector3(top[i].x, 0.02f, top[i].z));
            }

            for (var i = 0; i < n; i++)
            {
                var a = skirt + i * 2;
                var b = skirt + ((i + 1) % n) * 2;
                tris.Add(a);
                tris.Add(b);
                tris.Add(a + 1);
                tris.Add(a + 1);
                tris.Add(b);
                tris.Add(b + 1);
            }

            var mesh = new Mesh { name = "Island" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (mesh.normals.Length > 0 && mesh.normals[0].y < 0f)
            {
                mesh.triangles = Flip(mesh.triangles);
                mesh.RecalculateNormals();
            }

            PlaceMesh("Island", Own(mesh), Island, true);
        }

        private void BuildDock()
        {
            var z = (BusJamConst.SpotNearZ + BusJamConst.SpotFarZ) * 0.5f;
            var depth = BusJamConst.SpotFarZ - BusJamConst.SpotNearZ + 1.5f;
            mStaticBox.Add(Matrix4x4.TRS(new Vector3(0f, 0.018f, z + 0.15f), Quaternion.identity,
                new Vector3(11.4f, 0.03f, depth)), Dock);
            for (var k = 0; k < BusJamConst.Spots; k++)
            {
                var color = k == 0 ? SafetyYellow : Bay;
                mStaticBox.Add(Matrix4x4.TRS(
                    new Vector3(BusJamConst.SpotX(k), 0.04f, z), Quaternion.identity,
                    new Vector3(BusJamConst.SpotWidth - 0.14f, 0.018f, BusJamConst.SpotFarZ - BusJamConst.SpotNearZ - 0.06f)),
                    color);
            }
        }

        private void BuildTiles(BusJamLevel level, BusJamJamLayout jam)
        {
            var rot = Quaternion.Euler(0f, 45f, 0f);
            var size = jam.Scale * 1.06f;
            for (var y = 0; y < level.H; y++)
            {
                for (var x = 0; x < level.W; x++)
                {
                    if (jam.Mask[y * level.W + x] == 0)
                    {
                        continue;
                    }

                    jam.CellToWorld(x + 0.5f - level.W / 2f, y + 0.5f - level.H / 2f, out var wx, out var wz);
                    mStaticBox.Add(Matrix4x4.TRS(new Vector3(wx, 0.028f, wz), rot, new Vector3(size, 0.025f, size)),
                        Tile);
                }
            }
        }

        private void BuildDressing()
        {
            mStaticBox.Add(Matrix4x4.TRS(new Vector3(0f, 1.35f, -17.15f), Quaternion.identity,
                new Vector3(16f, 2.7f, 0.16f)), Wall);
            mStaticBox.Add(Matrix4x4.TRS(new Vector3(0f, 0.28f, -17.05f), Quaternion.identity,
                new Vector3(16f, 0.14f, 0.04f)), SafetyYellow);

            Shelf(-6.05f, -13.7f);
            Shelf(6.05f, -13.7f);
            Bollard(-6.15f, -5.15f);
            Bollard(6.15f, -5.15f);
            Bollard(-6.15f, -8.7f);
            Bollard(6.15f, -8.7f);
        }

        private void Shelf(float x, float z)
        {
            mStaticBox.Add(Matrix4x4.TRS(new Vector3(x - 0.38f, 0.48f, z), Quaternion.identity,
                new Vector3(0.06f, 0.96f, 0.30f)), ShelfColor);
            mStaticBox.Add(Matrix4x4.TRS(new Vector3(x + 0.38f, 0.48f, z), Quaternion.identity,
                new Vector3(0.06f, 0.96f, 0.30f)), ShelfColor);
            for (var i = 0; i < 3; i++)
            {
                var y = 0.24f + i * 0.34f;
                mStaticBox.Add(Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity,
                    new Vector3(0.86f, 0.045f, 0.32f)), new Color(0.88f, 0.91f, 0.94f));
                var color = BusJamUi.Palette((i + (x > 0f ? 4 : 0)) % 9);
                var parcel = new Vector3(x, y + 0.1f, z);
                mStaticBox.Add(Matrix4x4.TRS(parcel, Quaternion.identity, new Vector3(0.22f, 0.14f, 0.18f)), Kraft);
                mStaticBox.Add(Matrix4x4.TRS(parcel + new Vector3(0f, 0.08f, 0f), Quaternion.identity,
                    new Vector3(0.18f, 0.03f, 0.14f)), color);
            }
        }

        private void Bollard(float x, float z)
        {
            mStaticCylinder.Add(Matrix4x4.TRS(new Vector3(x, 0.36f, z), Quaternion.identity,
                new Vector3(0.11f, 0.36f, 0.11f)), SafetyYellow);
            mStaticCylinder.Add(Matrix4x4.TRS(new Vector3(x, 0.74f, z), Quaternion.identity,
                new Vector3(0.15f, 0.045f, 0.15f)), Wheel);
        }

        private void AddRail(float u, float step, float offset, float height, Color color)
        {
            BusJamConst.RingPoint(u, offset, out var x0, out var z0, out _, out _);
            BusJamConst.RingPoint(u + step, offset, out var x1, out var z1, out _, out _);
            var delta = new Vector3(x1 - x0, 0f, z1 - z0);
            if (delta.sqrMagnitude < 0.0001f)
            {
                return;
            }

            var mid = new Vector3((x0 + x1) * 0.5f, height * 0.5f + 0.04f, (z0 + z1) * 0.5f);
            mStaticBox.Add(Matrix4x4.TRS(mid, Quaternion.LookRotation(delta),
                new Vector3(0.08f, height, delta.magnitude + 0.03f)), color);
        }

        private void PlaceMesh(string name, Mesh mesh, Color color, bool shadow)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = mMeshLit;
            renderer.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            var block = new MaterialPropertyBlock();
            block.SetColor(sInstanceColor, color);
            renderer.SetPropertyBlock(block);
        }

        private void Fit()
        {
            var camera = mCamera != null ? mCamera : Camera.main;
            if (camera == null)
            {
                return;
            }

            mCamera = camera;
            mFitWidth = Screen.width;
            mFitHeight = Screen.height;
            mFitJam = mJamBottom;
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.80f, 0.88f, 0.95f);
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 160f;

            var zMin = -17.3f;
            var zMax = Mathf.Max(mJamBottom, 8.5f);
            var focusZ = (zMin + zMax) * 0.5f;
            var pitch = 54f * Mathf.Deg2Rad;
            var focus = new Vector3(0f, 0.2f, focusZ);
            camera.transform.position = focus + new Vector3(0f, Mathf.Sin(pitch) * 52f, Mathf.Cos(pitch) * 52f);
            camera.transform.LookAt(focus, Vector3.up);

            var view = camera.worldToCameraMatrix;
            var minX = float.MaxValue;
            var maxX = float.MinValue;
            var minY = float.MaxValue;
            var maxY = float.MinValue;
            for (var ix = 0; ix < 2; ix++)
            {
                for (var iy = 0; iy < 2; iy++)
                {
                    for (var iz = 0; iz < 2; iz++)
                    {
                        var point = view.MultiplyPoint(new Vector3(ix == 0 ? -6.7f : 6.7f, iy == 0 ? 0f : 1.4f,
                            iz == 0 ? zMin : zMax));
                        minX = Mathf.Min(minX, point.x);
                        maxX = Mathf.Max(maxX, point.x);
                        minY = Mathf.Min(minY, point.y);
                        maxY = Mathf.Max(maxY, point.y);
                    }
                }
            }

            var contentW = Mathf.Max(0.01f, maxX - minX);
            var contentH = Mathf.Max(0.01f, maxY - minY);
            var centerX = (minX + maxX) * 0.5f;
            var centerY = (minY + maxY) * 0.5f;
            var canvasH = 1080f * Screen.height / Mathf.Max(1f, Screen.width);
            var marginTop = 150f / canvasH;
            var marginBottom = 188f / canvasH;
            var avail = Mathf.Clamp(1f - marginTop - marginBottom, 0.45f, 1f);
            var size = Mathf.Max(contentH / (2f * avail), contentW / (2f * Mathf.Max(0.1f, camera.aspect)));
            camera.orthographicSize = size * 1.03f;
            camera.ResetProjectionMatrix();
            var bandCenter = marginBottom + avail * 0.5f;
            var yBias = bandCenter * 2f - 1f;
            camera.transform.position += camera.transform.right * centerX
                + camera.transform.up * (centerY - yBias * camera.orthographicSize);
            camera.ResetCullingMatrix();
        }

        /// <summary>
        /// 优先读 Resources 里的材质，打包时着色器和实例变体跟着材质走。
        /// 读不到再按名字找，避免只靠 Shader.Find 在包里被裁掉。
        /// </summary>
        private Material LoadMaterial(string resourcePath, string shaderName)
        {
            var source = Resources.Load<Material>(resourcePath);
            Material mat;
            if (source != null)
            {
                mat = new Material(source);
            }
            else
            {
                var shader = Shader.Find(shaderName);
                if (shader == null)
                {
                    return null;
                }

                mat = new Material(shader);
            }

            mat.enableInstancing = true;
            return Own(mat);
        }

        private static Quaternion Facing(float angleDeg)
        {
            var radians = angleDeg * Mathf.Deg2Rad;
            var forward = new Vector3(Mathf.Cos(radians), 0f, -Mathf.Sin(radians));
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.forward;
            }

            return Quaternion.LookRotation(forward, Vector3.up);
        }

        private static void AddPart(DrawBatch batch, Matrix4x4 world, Vector3 localPos, Quaternion localRot,
            Vector3 localScale, Color color)
        {
            batch.Add(world * Matrix4x4.TRS(localPos, localRot, localScale), color);
        }

        private void Draw(DrawBatch batch, Mesh mesh, Material material, bool shadow)
        {
            if (mesh == null || material == null || batch.Matrices.Count == 0)
            {
                return;
            }

            var cast = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            var count = batch.Matrices.Count;
            for (var start = 0; start < count; start += BatchCap)
            {
                var n = Mathf.Min(BatchCap, count - start);
                for (var i = 0; i < n; i++)
                {
                    mMatrices[i] = batch.Matrices[start + i];
                }

                if (start == 0 && n == count)
                {
                    mBlock.Clear();
                    mBlock.SetVectorArray(sInstanceColor, batch.Colors);
                }
                else
                {
                    mColorBatch.Clear();
                    for (var i = 0; i < n; i++)
                    {
                        mColorBatch.Add(batch.Colors[start + i]);
                    }

                    mBlock.Clear();
                    mBlock.SetVectorArray(sInstanceColor, mColorBatch);
                }

                Graphics.DrawMeshInstanced(mesh, 0, material, mMatrices, n, mBlock, cast, true, 0, mCamera,
                    LightProbeUsage.Off, null);
            }
        }

        private void EnsurePrimitives()
        {
            sCube = Primitive(PrimitiveType.Cube, ref sCube);
            sCylinder = Primitive(PrimitiveType.Cylinder, ref sCylinder);
            sSphere = Primitive(PrimitiveType.Sphere, ref sSphere);
            sQuad = Primitive(PrimitiveType.Quad, ref sQuad);
        }

        private static Mesh Primitive(PrimitiveType type, ref Mesh cache)
        {
            if (cache != null)
            {
                return cache;
            }

            var go = GameObject.CreatePrimitive(type);
            cache = go.GetComponent<MeshFilter>().sharedMesh;
            Destroy(go);
            return cache;
        }

        private static Mesh PlaneMesh()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Plane);
            var mesh = go.GetComponent<MeshFilter>().sharedMesh;
            Destroy(go);
            return mesh;
        }

        private static Mesh Ribbon(float length, int segments, System.Func<float, float, Vector2> pointAt, float offA,
            float offB, float y)
        {
            var verts = new List<Vector3>((segments + 1) * 2);
            var tris = new List<int>(segments * 6);
            for (var i = 0; i <= segments; i++)
            {
                var s = length * i / Mathf.Max(1, segments);
                var a = pointAt(s, offA);
                var b = pointAt(s, offB);
                verts.Add(new Vector3(a.x, y, a.y));
                verts.Add(new Vector3(b.x, y, b.y));
            }

            for (var i = 0; i < segments; i++)
            {
                var v = i * 2;
                tris.Add(v);
                tris.Add(v + 1);
                tris.Add(v + 2);
                tris.Add(v + 1);
                tris.Add(v + 3);
                tris.Add(v + 2);
            }

            var mesh = new Mesh { name = "Ribbon" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (mesh.normals.Length > 0 && mesh.normals[0].y < 0f)
            {
                mesh.triangles = Flip(mesh.triangles);
                mesh.RecalculateNormals();
            }

            return mesh;
        }

        private static int[] Flip(int[] triangles)
        {
            var copy = (int[])triangles.Clone();
            for (var i = 0; i < copy.Length; i += 3)
            {
                var swap = copy[i + 1];
                copy[i + 1] = copy[i + 2];
                copy[i + 2] = swap;
            }

            return copy;
        }

        private static Mesh BuildArrow()
        {
            var verts = new[]
            {
                new Vector3(0f, 0f, 0.46f),
                new Vector3(-0.28f, 0f, 0.04f),
                new Vector3(0.28f, 0f, 0.04f),
                new Vector3(-0.10f, 0f, 0.04f),
                new Vector3(0.10f, 0f, 0.04f),
                new Vector3(0.10f, 0f, -0.36f),
                new Vector3(-0.10f, 0f, -0.36f),
            };
            var tris = new List<int>(24);
            AddDouble(tris, 0, 2, 1);
            AddDouble(tris, 3, 4, 5);
            AddDouble(tris, 3, 5, 6);
            var mesh = new Mesh { name = "Arrow" };
            mesh.vertices = verts;
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddDouble(List<int> tris, int a, int b, int c)
        {
            tris.Add(a);
            tris.Add(b);
            tris.Add(c);
            tris.Add(a);
            tris.Add(c);
            tris.Add(b);
        }

        private static Texture2D GridTexture()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "DepotGrid",
            };
            var fill = new Color32(228, 236, 244, 255);
            var line = new Color32(196, 208, 220, 255);
            var pixels = new Color32[n * n];
            for (var y = 0; y < n; y++)
            {
                for (var x = 0; x < n; x++)
                {
                    var edge = x < 2 || y < 2;
                    pixels[y * n + x] = edge ? line : fill;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            return tex;
        }

        private static Texture2D QuestionTexture()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                name = "Question",
            };
            var pixels = new Color32[n * n];
            var ink = new Color32(28, 36, 48, 255);
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(255, 255, 255, 0);
            }

            var cx = 32f;
            var cy = 40f;
            for (var y = 0; y < n; y++)
            {
                for (var x = 0; x < n; x++)
                {
                    var dx = x + 0.5f - cx;
                    var dy = y + 0.5f - cy;
                    var dist = Mathf.Sqrt(dx * dx + dy * dy);
                    var angle = Mathf.Atan2(dy, dx);
                    var hook = dist > 12f && dist < 20f && angle > -0.6f && angle < 2.6f;
                    var stem = Mathf.Abs(dx) < 4.2f && y < 30 && y > 16;
                    var dot = (x + 0.5f - 32f) * (x + 0.5f - 32f) + (y + 0.5f - 10f) * (y + 0.5f - 10f) < 18f;
                    if (hook || stem || dot)
                    {
                        pixels[y * n + x] = ink;
                    }
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            return tex;
        }

        private T Own<T>(T obj) where T : Object
        {
            mOwned.Add(obj);
            return obj;
        }

        private sealed class DrawBatch
        {
            public readonly List<Matrix4x4> Matrices = new List<Matrix4x4>(768);
            public readonly List<Vector4> Colors = new List<Vector4>(768);

            public void Clear()
            {
                Matrices.Clear();
                Colors.Clear();
            }

            public void Add(Matrix4x4 matrix, Color color)
            {
                Matrices.Add(matrix);
                Colors.Add(color);
            }
        }
    }
}
