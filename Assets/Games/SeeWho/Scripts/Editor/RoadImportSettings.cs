//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-04
// Desc: 把看谁先上车的轨道图按 Sprite 导入
//---

using System;
using UnityEditor;
using UnityEngine;

namespace SeeWho.Editor
{
    /// <summary>
    /// 轨道图在 Roads 目录下。工程默认是 3D 导入，这里改成高质量压缩 Sprite，透明边用 CompressedHQ。
    /// </summary>
    public sealed class RoadAssetPostprocessor : AssetPostprocessor
    {
        /// <summary>
        /// 轨道图目录
        /// </summary>
        private const string Folder = "Assets/Games/SeeWho/Resources/SeeWho/Art/Roads/";

        /// <summary>
        /// 导入规则版本
        /// </summary>
        public override uint GetVersion()
        {
            return 2;
        }

        /// <summary>
        /// Roads 下的图改成 Sprite
        /// </summary>
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder, StringComparison.Ordinal))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100f;
            importer.maxTextureSize = 2048;
        }
    }
}
