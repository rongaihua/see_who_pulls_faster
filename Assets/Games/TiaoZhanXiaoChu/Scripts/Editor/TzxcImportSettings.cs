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

        /// <summary>
        /// 导入规则版本。改过九宫或压缩设置就加一，让 Unity 重新导入。
        /// </summary>
        public override uint GetVersion()
        {
            return 3;
        }

        /// <summary>
        /// 挑战消除 Resources 下的图改成无压缩 Sprite。会拉大的框按九宫切。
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
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100f;
            importer.maxTextureSize = 2048;
            if (TryBorder(assetPath, out var border))
            {
                importer.spriteBorder = border;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
            }
        }

        /// <summary>
        /// 原版 sizeGrid 是上、右、下、左。这里换成 Unity 的左、下、右、上。
        /// 只收会被拉大的框、底栏和圆角按钮。图标和整图不切。
        /// </summary>
        private static bool TryBorder(string assetPath, out Vector4 border)
        {
            var name = System.IO.Path.GetFileName(assetPath);
            switch (name)
            {
                case "dock_home.png":
                    border = new Vector4(177f, 0f, 264f, 0f);
                    return true;
                case "img_bottom_dock.png":
                    border = new Vector4(0f, 0f, 0f, 57f);
                    return true;
                case "settings_panel.png":
                    border = new Vector4(0f, 307f, 0f, 680f);
                    return true;
                case "revive_panel.png":
                    border = new Vector4(0f, 125f, 0f, 447f);
                    return true;
                case "btn_restart.png":
                case "btn_revive.png":
                    border = new Vector4(103f, 0f, 73f, 0f);
                    return true;
                case "btn.png":
                    border = new Vector4(56f, 36f, 56f, 36f);
                    return true;
                case "land.png":
                    border = new Vector4(58f, 50f, 57f, 49f);
                    return true;
                case "panel.png":
                    border = new Vector4(171f, 183f, 171f, 167f);
                    return true;
                default:
                    border = Vector4.zero;
                    return false;
            }
        }
    }

    /// <summary>
    /// 首次打开工程时把图重新导一遍，保证是 Sprite。
    /// </summary>
    public static class TzxcImportSettings
    {
        private static bool sChecked;

        /// <summary>
        /// 还不是 Sprite 的图强制重导一次。这一次编辑器会话里只查一遍。
        /// </summary>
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
        /// <summary>
        /// 编辑器加载完再检查导入，避免和资源刷新抢同一拍。
        /// </summary>
        private static void OnLoad()
        {
            EditorApplication.delayCall += Ensure;
        }
    }
}
