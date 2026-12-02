//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 把《挑战消除》Resources 下的图按 Sprite 导入
//---------------------------------------------------------------------------------------

using System;
using UnityEditor;
using UnityEngine;

namespace Tzxc.Editor
{
    /// <summary>
    /// 工程默认是 3D 模式，新加的 PNG 要显式改成 Sprite，Resources.Load&lt;Sprite&gt; 才拿得到。
    /// </summary>
    public sealed class TzxcAssetPostprocessor : AssetPostprocessor
    {
        public const string Folder = "Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/";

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
        }
    }

    /// <summary>
    /// 首次打开工程时把图重新导一遍，保证是 Sprite。
    /// </summary>
    public static class TzxcImportSettings
    {
        private static bool sChecked;

        public static void Ensure()
        {
            if (sChecked)
            {
                return;
            }

            sChecked = true;
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { TzxcAssetPostprocessor.Folder.TrimEnd('/') });
            var reimported = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
                {
                    continue;
                }

                if (importer.textureType == TextureImporterType.Sprite && importer.spriteImportMode == SpriteImportMode.Single)
                {
                    continue;
                }

                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                reimported++;
            }

            if (reimported > 0)
            {
                Debug.Log("[Tzxc] 重新导入 " + reimported + " 张图为 Sprite");
            }
        }

        [InitializeOnLoadMethod]
        private static void OnLoad()
        {
            EditorApplication.delayCall += Ensure;
        }
    }
}
