//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 读原作导出的关卡（二进制包，一个文件装 2000 关）
//---------------------------------------------------------------------------------------

using System.IO;
using SeeWho.Common;
using SeeWho.Common.Balls;
using UnityEngine;

namespace SeeWho.Client
{
    /// <summary>
    /// 读 <c>Assets/Games/SeeWho/Res/Levels.bytes</c>：一个二进制包，带 id 索引。
    /// 编辑器走 libra 的 ResMgr，没有资源管理器时直接读工程文件。
    /// </summary>
    public static class LevelLoader
    {
        /// <summary>
        /// 关卡包路径
        /// </summary>
        private const string PackPath = "Assets/Games/SeeWho/Res/Levels.bytes";

        private static LevelPack sPack;
        private static bool sTriedLoad;

        /// <summary>
        /// 试试读原作关卡，读不到就返回 false，让调用方回退到程序生成
        /// </summary>
        /// <param name="number">第几关（界面上从 1 开始）</param>
        /// <param name="level">读到的关卡</param>
        /// <returns>读到了为 true</returns>
        public static bool TryLoad(int number, out BallLevel level)
        {
            level = null;

            var pack = EnsurePack();
            if (pack == null)
            {
                return false;
            }

            if (!pack.TryDecode(1000 + number, out var result) || result == null)
            {
                return false;
            }

            // 原作前几关是十几个球的小教程，铺到我们的全屏布局里太空，交给生成器
            var balls = 0;
            for (var i = 0; i < result.Cells.Length; i++)
            {
                if (result.Cells[i] >= 0)
                {
                    balls++;
                }
            }

            if (balls < 60)
            {
                return false;
            }

            // 导出时球是随机铺的，这里让每列先落到底（跳过跑道格），避免空位夹在中间
            Compact(result);

            if (!result.IsValid(out _))
            {
                return false;
            }

            level = result;
            return true;
        }

        /// <summary>
        /// 加载并缓存关卡包
        /// </summary>
        /// <returns>关卡包，读不到返回空</returns>
        private static LevelPack EnsurePack()
        {
            if (sTriedLoad)
            {
                return sPack;
            }

            sTriedLoad = true;

            var resMgr = MyGame.G.ResMgr;
            if (resMgr != null)
            {
                var handle = resMgr.LoadResSync<TextAsset>(PackPath);
                var asset = handle != null ? handle.Asset as TextAsset : null;
                if (asset != null)
                {
                    sPack = LevelPack.Parse(asset.bytes, out _);
                }

                resMgr.Release(handle);
            }

            if (sPack == null)
            {
                // 没有 libra 的场景（比如编辑器截图工具）直接读工程文件
                try
                {
                    var path = Path.Combine(Application.dataPath, "Games", "SeeWho", "Res", "Levels.bytes");
                    if (File.Exists(path))
                    {
                        sPack = LevelPack.Parse(File.ReadAllBytes(path), out _);
                    }
                }
                catch
                {
                    sPack = null;
                }
            }

            return sPack;
        }

        /// <summary>
        /// 让每列的人落到底：从上往下读，跳过跑道格，再按槽位填回去
        /// </summary>
        /// <param name="level">关卡（原地改 Cells）</param>
        private static void Compact(BallLevel level)
        {
            var cells = level.Cells;
            var buffer = new System.Collections.Generic.List<int>();

            for (var x = 0; x < level.Width; x++)
            {
                buffer.Clear();
                for (var y = 0; y < level.Height; y++)
                {
                    var index = level.Index(x, y);
                    if (!level.IsRoad(x, y) && cells[index] >= 0)
                    {
                        buffer.Add(cells[index]);
                    }
                }

                for (var y = 0; y < level.Height; y++)
                {
                    if (!level.IsRoad(x, y))
                    {
                        cells[level.Index(x, y)] = -1;
                    }
                }

                for (var i = 0; i < buffer.Count; i++)
                {
                    cells[level.Index(x, level.SlotY(x, i))] = buffer[i];
                }
            }
        }
    }
}
