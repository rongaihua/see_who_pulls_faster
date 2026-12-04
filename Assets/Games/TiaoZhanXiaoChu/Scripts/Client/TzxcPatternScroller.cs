//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-04
// Desc: 《挑战消除》滚动底纹：一张 RawImage，材质改 UV，每次出现随机图案
//---

using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 铺满的 RawImage。图案从目录里随机一张。速度和角度读 PatternScroll 材质，不写死。
    /// 运行时材质由本组件持有，OnDestroy 销毁。贴图和材质资源是 Resources，目录缓存，不销毁。
    /// </summary>
    public sealed class TzxcPatternScroller : MonoBehaviour
    {
        private static readonly int SpeedId = Shader.PropertyToID("_ScrollSpeed");
        private static readonly int AngleId = Shader.PropertyToID("_ScrollAngle");
        private static readonly int TimeId = Shader.PropertyToID("_UnscaledTime");
        private static readonly int MainTexStId = Shader.PropertyToID("_MainTex_ST");
        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

        /// <summary>小猪、植物、蚂蚁、小车、小动物。缺的文件会跳过。</summary>
        private static readonly string[] PatternPaths =
        {
            "Tzxc/Art/pattern_tile_repeat",
            "Tzxc/Art/pattern_coconut",
            "Tzxc/Art/pattern_flower",
            "Tzxc/Art/pattern_ant",
            "Tzxc/Art/pattern_car",
            "Tzxc/Art/pattern_bear",
            "Tzxc/Art/pattern_rabbit",
            "Tzxc/Art/pattern_bird",
        };

        private static Texture[] sPatterns;
        private static int sPatternCount;
        private static bool sMissingWarned;

        private RawImage mTarget;
        private Material mShared;
        private Material mMaterial;
        private Texture mTexture;
        private Vector2 mLastSize;
        private float mAppliedSpeed = float.NaN;
        private float mAppliedAngle = float.NaN;
        private bool mBound;

        /// <summary>
        /// 预制上的 RawImage 进 Play 时换一张随机图案。编辑器里用已经摆上的图，没有就用小猪。
        /// </summary>
        private void Awake()
        {
            if (mBound)
            {
                return;
            }

            var raw = GetComponent<RawImage>();
            if (raw == null)
            {
                return;
            }

            var texture = Application.isPlaying
                ? PickPattern()
                : raw.texture != null ? raw.texture : DefaultPattern();
            if (texture == null)
            {
                return;
            }

            Bind(raw, texture);
        }

        /// <summary>
        /// 绑定 RawImage。运行时复制材质，编辑器直接用 Resources 里的材质。
        /// </summary>
        public void Bind(RawImage target, Texture texture)
        {
            mBound = true;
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
                    mShared = asset;
                    mMaterial = asset;
                    asset.SetTexture(MainTexId, texture);
                    mTarget.material = asset;
                    ApplyTiling();
                    return;
                }
            }

            EnsureMaterial();
            if (mMaterial != null)
            {
                mMaterial.SetTexture(MainTexId, texture);
                mTarget.material = mMaterial;
            }

            ApplyTiling();
        }

        /// <summary>
        /// 目录只读一次。小猪排在第一张，编辑器缺图时用它。
        /// </summary>
        private static Texture DefaultPattern()
        {
            EnsurePatterns();
            return sPatternCount > 0 ? sPatterns[0] : null;
        }

        /// <summary>
        /// 这一层出现时抽一张。主页、关卡、加载页各自抽，互不影响。
        /// </summary>
        private static Texture PickPattern()
        {
            EnsurePatterns();
            if (sPatternCount <= 0)
            {
                return null;
            }

            return sPatterns[Random.Range(0, sPatternCount)];
        }

        /// <summary>
        /// 把能读到的底纹收进缓存。一张都没有就警告一次。
        /// </summary>
        private static void EnsurePatterns()
        {
            if (sPatterns != null)
            {
                return;
            }

            sPatterns = new Texture[PatternPaths.Length];
            for (var i = 0; i < PatternPaths.Length; i++)
            {
                var texture = LoadPattern(PatternPaths[i]);
                if (texture == null)
                {
                    continue;
                }

                texture.wrapMode = TextureWrapMode.Repeat;
                sPatterns[sPatternCount] = texture;
                sPatternCount++;
            }

            if (sPatternCount == 0 && !sMissingWarned)
            {
                sMissingWarned = true;
                Debug.LogWarning("[Tzxc] 没有可用的滚动底纹");
            }
        }

        /// <summary>
        /// 先当 Sprite 读，没有再当 Texture。
        /// </summary>
        private static Texture LoadPattern(string path)
        {
            var sprite = Resources.Load<Sprite>(path);
            if (sprite != null)
            {
                return sprite.texture;
            }

            return Resources.Load<Texture2D>(path);
        }

        /// <summary>
        /// 运行时复制 Resources 材质，避免改到资源本身。没有材质就按 Shader 建一个。
        /// </summary>
        private void EnsureMaterial()
        {
            if (mMaterial != null)
            {
                return;
            }

            var source = Resources.Load<Material>("Tzxc/Materials/PatternScroll");
            if (source != null)
            {
                mShared = source;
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

        /// <summary>
        /// 把材质上的速度、角度抄到运行时材质，并写入未缩放时间。0 度往上，90 度往左。
        /// </summary>
        private void Update()
        {
            if (mTarget == null || mTexture == null || mMaterial == null)
            {
                return;
            }

            ApplyTiling();
            var settings = mShared != null ? mShared : mMaterial;
            var speed = settings.GetFloat(SpeedId);
            var angle = settings.GetFloat(AngleId);
            if (speed != mAppliedSpeed)
            {
                mAppliedSpeed = speed;
                mMaterial.SetFloat(SpeedId, speed);
            }

            if (angle != mAppliedAngle)
            {
                mAppliedAngle = angle;
                mMaterial.SetFloat(AngleId, angle);
            }

            if (mMaterial != mShared)
            {
                mMaterial.SetFloat(TimeId, Time.unscaledTime);
            }
        }

        /// <summary>
        /// 按控件尺寸除贴图尺寸算出重复次数。尺寸没变就跳过。
        /// </summary>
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
            mMaterial.SetVector(MainTexStId, new Vector4(
                size.x / mTexture.width,
                size.y / mTexture.height,
                0f,
                0f));
        }

        /// <summary>
        /// 只销毁运行时克隆的材质。编辑器里用的 Resources 材质不碰。
        /// </summary>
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
