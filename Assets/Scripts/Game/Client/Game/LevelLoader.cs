//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-11-13
// Desc: 读原作导出的关卡数据
//---------------------------------------------------------------------------------------

using SeeWho.Common.Balls;
using UnityEngine;

namespace SeeWho.Client
{
    /// <summary>
    /// 原作关卡 JSON 的结构。字段名和导出脚本里的一致。
    /// </summary>
    [System.Serializable]
    public sealed class LevelData
    {
        /// <summary>
        /// 原作关卡 id，比如 1022
        /// </summary>
        public int id;

        /// <summary>
        /// 球盘宽
        /// </summary>
        public int width;

        /// <summary>
        /// 球盘高
        /// </summary>
        public int height;

        /// <summary>
        /// 原作跑道 id（roadNCXHCfg 的 key，1~32 共 16 种）
        /// </summary>
        public int road;

        /// <summary>
        /// 每个格子的颜色，-1 是空
        /// </summary>
        public int[] cells;

        /// <summary>
        /// 后续从顶部掉下来补位的人
        /// </summary>
        public int[] refill;

        /// <summary>
        /// 跑道路面，1 是跑道格、0 是能站人的格子（没有跑道数据时是 null）
        /// </summary>
        public int[] roadCells;

        /// <summary>
        /// 车沿跑道开的折线，两端在盘底
        /// </summary>
        public RoadPointEntry[] roadPath;

        /// <summary>
        /// 车队
        /// </summary>
        public DeckEntry[] deck;
    }

    /// <summary>
    /// 跑道折线点的序列化形式（格坐标，y 向上）
    /// </summary>
    [System.Serializable]
    public sealed class RoadPointEntry
    {
        /// <summary>
        /// 列
        /// </summary>
        public float x;

        /// <summary>
        /// 行
        /// </summary>
        public float y;
    }

    /// <summary>
    /// 一辆车的序列化形式
    /// </summary>
    [System.Serializable]
    public sealed class DeckEntry
    {
        /// <summary>
        /// 颜色
        /// </summary>
        public int color;

        /// <summary>
        /// 容量
        /// </summary>
        public int capacity;
    }

    /// <summary>
    /// 读 Resources/SeeWho/Levels/level_XXXX.json
    /// </summary>
    public static class LevelLoader
    {
        /// <summary>
        /// 试试读原作关卡，读不到就返回 false，让调用方回退到程序生成
        /// </summary>
        /// <param name="number">第几关（界面上从 1 开始）</param>
        /// <param name="level">读到的关卡</param>
        /// <returns>读到了为 true</returns>
        public static bool TryLoad(int number, out BallLevel level)
        {
            level = null;

            var id = 1000 + number;
            var resMgr = MyGame.G.ResMgr;

            // 关卡 JSON 放在 Assets/Res 下，走 libra 的资源加载器
            var relative = "SeeWho/Levels/level_" + id + ".json";
            string json = null;

            if (resMgr != null)
            {
                var handle = resMgr.LoadResSync<TextAsset>("Assets/Res/" + relative);
                var asset = handle != null ? handle.Asset as TextAsset : null;
                json = asset != null ? asset.text : null;
                resMgr.Release(handle);
            }

            if (json == null)
            {
                // 没有 libra 的场景（比如编辑器截图工具）直接读文件
                json = ReadFromDisk(relative);
            }

            if (json == null)
            {
                return false;
            }

            LevelData data;
            try
            {
                data = JsonUtility.FromJson<LevelData>(json);
            }
            catch
            {
                return false;
            }

            if (data == null || data.cells == null || data.deck == null || data.deck.Length == 0)
            {
                return false;
            }

            if (data.width < 1 || data.height < 1 || data.cells.Length != data.width * data.height)
            {
                return false;
            }

            var deck = new BusCard[data.deck.Length];
            for (var i = 0; i < data.deck.Length; i++)
            {
                deck[i] = new BusCard(data.deck[i].color, data.deck[i].capacity);
            }

            // 跑道数据：长度对不上就当没有，整关回退到程序生成
            int[] roadCells = null;
            RoadPoint[] roadPath = null;
            if (data.roadCells != null && data.roadCells.Length == data.width * data.height)
            {
                roadCells = data.roadCells;

                for (var i = 0; i < roadCells.Length; i++)
                {
                    if (roadCells[i] != 0 && data.cells[i] >= 0)
                    {
                        // 人站在跑道上，数据不对
                        return false;
                    }
                }

                if (data.roadPath != null && data.roadPath.Length >= 3)
                {
                    roadPath = new RoadPoint[data.roadPath.Length];
                    for (var i = 0; i < roadPath.Length; i++)
                    {
                        roadPath[i] = new RoadPoint(data.roadPath[i].x, data.roadPath[i].y);
                    }
                }
            }

            var result = new BallLevel
            {
                Id = "real-" + id,
                RoadId = data.road,
                Width = data.width,
                Height = data.height,
                ColorCount = 2,
                Columns = 4,
                Visible = 3,
                Cells = (int[])data.cells.Clone(),
                Refill = data.refill ?? new int[0],
                Deck = deck,
                RoadCells = roadCells ?? new int[0],
                RoadPath = roadPath ?? new RoadPoint[0],
            };

            // 导出时球是随机铺的，这里让每列先落到底（跳过跑道格），避免空位夹在中间
            Compact(result);

            var colorCount = 2;
            var balls = 0;
            for (var i = 0; i < result.Cells.Length; i++)
            {
                if (result.Cells[i] >= 0)
                {
                    balls++;
                }

                if (result.Cells[i] + 1 > colorCount)
                {
                    colorCount = result.Cells[i] + 1;
                }
            }

            for (var i = 0; i < deck.Length; i++)
            {
                if (deck[i].Color + 1 > colorCount)
                {
                    colorCount = deck[i].Color + 1;
                }
            }

            // 原作前几关是 13 个球的小教程，铺到我们的全屏布局里太空，交给生成器
            if (balls < 60)
            {
                return false;
            }

            result.ColorCount = colorCount;

            if (!result.IsValid(out _))
            {
                return false;
            }

            level = result;
            return true;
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

        /// <summary>
        /// 兜底：没有资源管理器时，直接从工程目录读文件（只编辑器里有效）
        /// </summary>
        /// <param name="relative">相对 Assets/Res 的路径</param>
        /// <returns>文件内容，读不到返回空</returns>
        private static string ReadFromDisk(string relative)
        {
            try
            {
                var path = System.IO.Path.Combine(Application.dataPath, "Res", relative);
                return System.IO.File.Exists(path) ? System.IO.File.ReadAllText(path) : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
