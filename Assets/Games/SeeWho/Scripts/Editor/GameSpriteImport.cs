//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-30
// Desc: 小游戏 Resources 图按 Sprite 压缩导入，关掉 mipmap 和可读
//---

using System;
using UnityEditor;
using UnityEngine;

namespace SeeWho.Editor
{
    /// <summary>
    /// 各游戏 Resources 下的图统一压缩。字体目录不动。游戏自己的导入脚本仍负责九宫和 Sprite 类型。
    /// </summary>
    public sealed class GameSpriteImport : AssetPostprocessor
    {
        /// <summary>导入规则版本。改压缩或 mipmap 就加一。</summary>
        public override uint GetVersion()
        {
            return 1;
        }

        private void OnPreprocessTexture()
        {
            if (!IsGameResourceTexture(assetPath))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            if (importer.textureType == TextureImporterType.Default)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
            }

            importer.mipmapEnabled = false;
            importer.isReadable = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            if (assetPath.IndexOf("/SeeWho/Art/Roads/", StringComparison.Ordinal) >= 0)
            {
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
            }
            else
            {
                importer.textureCompression = TextureImporterCompression.Compressed;
            }
        }

        private static bool IsGameResourceTexture(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/Games/", StringComparison.Ordinal))
            {
                return false;
            }

            if (path.IndexOf("/Resources/", StringComparison.Ordinal) < 0)
            {
                return false;
            }

            if (path.IndexOf("/Fonts/", StringComparison.Ordinal) >= 0)
            {
                return false;
            }

            return path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase);
        }
    }
}
