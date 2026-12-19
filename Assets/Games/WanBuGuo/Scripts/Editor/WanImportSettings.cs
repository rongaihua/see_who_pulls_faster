//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊 Resources 下的图按 Sprite 导入
//---

using System;
using UnityEditor;
using UnityEngine;

namespace WanBuGuo.Editor
{

    /// <summary>工程默认是 3D，新加的 PNG 要改成 Sprite，Resources.Load 才拿得到。</summary>
    public sealed class WanImportSettings : AssetPostprocessor
    {

        private const string Folder = "Assets/Games/WanBuGuo/Resources/WanBuGuo/";

        /// <summary>导入规则版本。</summary>
        public override uint GetVersion()
        {
            return 2;
        }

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
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100f;
            importer.maxTextureSize = 2048;
            importer.isReadable = true;
        }
    }
}
