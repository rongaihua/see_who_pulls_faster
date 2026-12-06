//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 读 Resources/BusJam/Levels/levels.json
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;

namespace BusJam.Client
{
    /// <summary>JSON 里的关卡包</summary>
    [Serializable]
    public sealed class BusJamLevelPackDto
    {
        public BusJamLevelDto[] levels;
    }

    /// <summary>JSON 里的一关</summary>
    [Serializable]
    public sealed class BusJamLevelDto
    {
        public int number;
        public int w;
        public int h;
        public string shape;
        public string ring;
        public string[] streams;
        public BusJamVehicleDto[] vehicles;
    }

    /// <summary>JSON 里的一辆车</summary>
    [Serializable]
    public sealed class BusJamVehicleDto
    {
        public int x;
        public int y;
        public int len;
        public int seats;
        public int color;
        public int mystery;
        public string dir;
    }

    /// <summary>
    /// 关卡数据从网页版 levels.js 导出，格式见 Tools/BusJam/export-levels.mjs（本次随工程放在 Resources 下）。
    /// </summary>
    public static class BusJamLevelLoader
    {
        /// <summary>Resources 里的路径</summary>
        public const string ResourcePath = "BusJam/Levels/levels";

        /// <summary>读全部关卡。失败时返回空列表并打错误日志。</summary>
        public static List<BusJamLevel> LoadAll()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError("[BusJam] 找不到关卡：" + ResourcePath);
                return new List<BusJamLevel>();
            }

            BusJamLevelPackDto pack;
            try
            {
                pack = JsonUtility.FromJson<BusJamLevelPackDto>(asset.text);
            }
            catch (Exception e)
            {
                Debug.LogError("[BusJam] 关卡 JSON 解析失败：" + e.Message);
                return new List<BusJamLevel>();
            }

            var levels = new List<BusJamLevel>();
            if (pack == null || pack.levels == null)
            {
                Debug.LogError("[BusJam] 关卡包是空的");
                return levels;
            }

            for (var i = 0; i < pack.levels.Length; i++)
            {
                var level = Convert(pack.levels[i]);
                if (level != null)
                {
                    levels.Add(level);
                }
            }

            Debug.Log("[BusJam] 读到 " + levels.Count + " 关");
            return levels;
        }

        private static BusJamLevel Convert(BusJamLevelDto dto)
        {
            if (dto == null || dto.vehicles == null || dto.ring == null)
            {
                return null;
            }

            var level = new BusJamLevel
            {
                Number = dto.number,
                W = dto.w,
                H = dto.h,
                Shape = string.IsNullOrEmpty(dto.shape) ? "diamond" : dto.shape,
                Blockers = new int[0],
                Ring = new int[BusJamConst.Capacity],
                Vehicles = new BusJamVehicle[dto.vehicles.Length],
                Streams = new int[2][],
            };

            for (var i = 0; i < level.Ring.Length; i++)
            {
                var ch = i < dto.ring.Length ? dto.ring[i] : '.';
                level.Ring[i] = ch == '.' ? -1 : ch - '0';
            }

            for (var arm = 0; arm < 2; arm++)
            {
                var text = dto.streams != null && arm < dto.streams.Length ? dto.streams[arm] : string.Empty;
                var stream = new int[text.Length];
                for (var i = 0; i < text.Length; i++)
                {
                    stream[i] = text[i] - '0';
                }

                level.Streams[arm] = stream;
            }

            for (var i = 0; i < dto.vehicles.Length; i++)
            {
                var v = dto.vehicles[i];
                level.Vehicles[i] = new BusJamVehicle
                {
                    X = v.x,
                    Y = v.y,
                    Dir = ParseDir(v.dir),
                    Len = v.len,
                    Seats = v.seats,
                    Color = v.color,
                    Mystery = v.mystery != 0,
                };
            }

            return level;
        }

        private static BusJamDir ParseDir(string dir)
        {
            switch (dir)
            {
                case "N":
                    return BusJamDir.N;
                case "S":
                    return BusJamDir.S;
                case "E":
                    return BusJamDir.E;
                default:
                    return BusJamDir.W;
            }
        }
    }
}
