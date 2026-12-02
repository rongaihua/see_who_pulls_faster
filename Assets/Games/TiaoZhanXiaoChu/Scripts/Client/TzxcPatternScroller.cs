//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》主页/关卡底的小猪纹：单张 RawImage + 材质滚动 UV
//---------------------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 一张 RawImage 铺满 Pattern，材质球负责 Tiling/Offset，运行时只改 _Scroll。
    /// 不再为每一行/每一列生成 Tile GameObject。
    /// </summary>
    public sealed class TzxcPatternScroller : MonoBehaviour
    {
        private const float ScrollSpeed = 0.012f;

        private RawImage mTarget;
        private Material mMaterial;
        private Texture mTexture;
        private Vector2 mLastSize;
        private float mOffset;

        private void Awake()
        {
            if (mTarget != null)
            {
                return;
            }

            mTarget = GetComponent<RawImage>();
            if (mTarget == null)
            {
                return;
            }

            var texture = mTarget.texture;
            if (texture == null)
            {
                var sprite = Resources.Load<Sprite>("Tzxc/Art/pattern_tile_repeat");
                texture = sprite != null ? sprite.texture : Resources.Load<Texture2D>("Tzxc/Art/pattern_tile_repeat");
            }

            if (texture != null)
            {
                Bind(mTarget, texture);
            }
        }

        /// <summary>
        /// 绑定 RawImage 和重复纹理；材质从 Resources 读，读不到就按 Shader 建一个。
        /// </summary>
        public void Bind(RawImage target, Texture texture)
        {
            mTarget = target;
            mTexture = texture;
            if (mTarget == null)
            {
                return;
            }

            mTarget.texture = texture;
            mTarget.color = Color.white;
            mTarget.raycastTarget = false;
            mTarget.uvRect = new Rect(0f, 0f, 1f, 1f);
            if (texture != null)
            {
                texture.wrapMode = TextureWrapMode.Repeat;
            }

            if (!Application.isPlaying)
            {
                var asset = Resources.Load<Material>("Tzxc/Materials/PatternScroll");
                if (asset != null)
                {
                    mMaterial = asset;
                    asset.SetTexture("_MainTex", texture);
                    mTarget.material = asset;
                    ApplyTiling();
                    return;
                }
            }

            EnsureMaterial();
            if (mMaterial != null)
            {
                mMaterial.SetTexture("_MainTex", texture);
                mTarget.material = mMaterial;
            }

            ApplyTiling();
        }

        private void EnsureMaterial()
        {
            if (mMaterial != null)
            {
                return;
            }

            var source = Resources.Load<Material>("Tzxc/Materials/PatternScroll");
            if (source != null)
            {
                mMaterial = new Material(source) { name = "PatternScroll (Runtime)" };
                return;
            }

            var shader = Resources.Load<Shader>("Tzxc/Shaders/PatternScroll");
            if (shader == null)
            {
                shader = Shader.Find("Tzxc/PatternScroll");
            }

            if (shader != null)
            {
                mMaterial = new Material(shader) { name = "PatternScroll (Runtime)" };
            }
        }

        private void Update()
        {
            if (mTarget == null || mTexture == null || mMaterial == null)
            {
                return;
            }

            ApplyTiling();
            mOffset -= ScrollSpeed * Time.unscaledDeltaTime;
            mMaterial.SetVector("_Scroll", new Vector4(0f, mOffset, 0f, 0f));
        }

        private void ApplyTiling()
        {
            if (mTarget == null || mTexture == null || mMaterial == null)
            {
                return;
            }

            var size = mTarget.rectTransform.rect.size;
            if (size.x <= 0f || size.y <= 0f || size == mLastSize)
            {
                return;
            }

            mLastSize = size;
            mMaterial.SetVector("_MainTex_ST", new Vector4(
                size.x / mTexture.width,
                size.y / mTexture.height,
                0f,
                0f));
        }

        private void OnDestroy()
        {
            if (Application.isPlaying && mMaterial != null)
            {
                Destroy(mMaterial);
                mMaterial = null;
            }
        }
    }
}
