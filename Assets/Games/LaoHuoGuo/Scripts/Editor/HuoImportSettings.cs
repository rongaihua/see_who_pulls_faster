//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊 Resources 下的图按 Sprite 导入
//---

using System;
using UnityEditor;
using UnityEngine;

namespace LaoHuoGuo.Editor
{

    /// <summary>工程默认是 3D，新加的 PNG 要改成 Sprite，Resources.Load 才拿得到。</summary>
    public sealed class HuoImportSettings : AssetPostprocessor
    {

        private const string Folder = "Assets/Games/LaoHuoGuo/Resources/LaoHuoGuo/";

        /// <summary>导入规则版本。</summary>
        public override uint GetVersion()
        {
            return 1;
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
