//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 自绘网格层：把一堆四边形画进一个 uGUI Graphic，游戏画面只占一个 draw call
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BusJam.Client
{
    /// <summary>图集里的一种形状</summary>
    public enum BusJamShape
    {
        Solid,
        Round,
        Circle,
        Arrow,
    }

    /// <summary>一个四边形。Center/Size/Angle 都在 Graphic 的局部坐标里（y 向上）。</summary>
    public struct BusJamQuad
    {
        public Vector2 Center;
        public Vector2 Size;
        public float Angle;
        public Color32 Color;
        public BusJamShape Shape;
    }

    /// <summary>
    /// 静态层和动态层都用它。每帧把四边形列表塞进来，Canvas 自己合批。
    /// 不接收点击，点击由 GameView 铺在最上面的透明层处理。
    /// 注意：建 GameObject 时要显式带 CanvasRenderer，否则 Graphic 不会注册重建。
    /// </summary>
    public sealed class BusJamStage : MaskableGraphic
    {
        private readonly List<BusJamQuad> mQuads = new List<BusJamQuad>(2048);
        private readonly UIVertex[] mVertices = new UIVertex[4];

        /// <summary>贴图集</summary>
        public override Texture mainTexture
        {
            get { return BusJamArt.Atlas; }
        }

        /// <summary>替换整层内容。静态层开局用一次。</summary>
        public void SetQuads(List<BusJamQuad> quads)
        {
            mQuads.Clear();
            if (quads != null)
            {
                mQuads.AddRange(quads);
            }

            SetVerticesDirty();
        }

        /// <summary>
        /// 开始重填这一层。返回的列表就是内部那份，填完调用 Commit，不再拷贝一份。
        /// </summary>
        public List<BusJamQuad> Begin()
        {
            mQuads.Clear();
            return mQuads;
        }

        /// <summary>Begin 填完之后标记网格要重建</summary>
        public void Commit()
        {
            SetVerticesDirty();
        }

        /// <summary>清空</summary>
        public void ClearQuads()
        {
            mQuads.Clear();
            SetVerticesDirty();
        }

        /// <summary>画四边形</summary>
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            for (var i = 0; i < mQuads.Count; i++)
            {
                AddQuad(vh, mQuads[i], mVertices);
            }
        }

        private static void AddQuad(VertexHelper vh, BusJamQuad quad, UIVertex[] vertices)
        {
            var uv = BusJamArt.Uv(quad.Shape);
            var half = quad.Size * 0.5f;
            var radians = quad.Angle * Mathf.Deg2Rad;
            var cos = Mathf.Cos(radians);
            var sin = Mathf.Sin(radians);

            SetVertex(vertices, 0, quad.Center, new Vector2(-half.x, -half.y), cos, sin, uv.x, uv.y, quad.Color);
            SetVertex(vertices, 1, quad.Center, new Vector2(-half.x, half.y), cos, sin, uv.x, uv.w, quad.Color);
            SetVertex(vertices, 2, quad.Center, new Vector2(half.x, half.y), cos, sin, uv.z, uv.w, quad.Color);
            SetVertex(vertices, 3, quad.Center, new Vector2(half.x, -half.y), cos, sin, uv.z, uv.y, quad.Color);
            vh.AddUIVertexQuad(vertices);
        }

        private static void SetVertex(UIVertex[] vertices, int index, Vector2 center, Vector2 corner, float cos,
            float sin, float u, float v, Color32 color)
        {
            var rotated = new Vector2(corner.x * cos - corner.y * sin, corner.x * sin + corner.y * cos);
            var vertex = UIVertex.simpleVert;
            vertex.position = new Vector3(center.x + rotated.x, center.y + rotated.y, 0f);
            vertex.color = color;
            vertex.uv0 = new Vector2(u, v);
            vertices[index] = vertex;
        }
    }
}
