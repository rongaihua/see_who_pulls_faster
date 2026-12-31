//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 开房后的三个人。空位开局时由电脑补上
//---

using UnityEngine;
using MyGame;

namespace DouDiZhu.Client
{

    /// <summary>房间。房主能开始，客人等着。</summary>
    public sealed class DdzRoomView : MonoBehaviour
    {

        private static readonly Color Felt = new Color(0.05f, 0.24f, 0.16f, 1f);

        /// <summary>把地址和三个座位摆出来。</summary>
        public void Init(DdzEntry entry)
        {
            var root = transform;
            DdzUi.Stretch((RectTransform)root);
            var bg = DdzUi.Block(root, entry.Sprite, Felt);
            DdzUi.Stretch(bg.rectTransform);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var title = DdzUi.Label(root, font, entry.IsHost ? "房间" : "等待开局", 64);
            DdzUi.Place(title.rectTransform, 0f, 400f, 800f, 80f);
            var address = LanAddress.LocalAddress(DouDiZhu.Common.DdzWire.Port);
            var ip = DdzUi.Label(root, font, entry.IsHost ? "地址 " + address : "已经坐下", 32);
            DdzUi.Place(ip.rectTransform, 0f, 300f, 1000f, 44f);
            if (entry.IsHost)
            {
                var tipText = address.StartsWith("127.")
                    ? "没找到 WiFi 地址，先连上 WiFi 再建房"
                    : "两台手机连同一个 WiFi，关掉 VPN；连不上多为路由器开了 AP 隔离";
                var tip = DdzUi.Label(root, font, tipText, 22);
                DdzUi.Place(tip.rectTransform, 0f, 240f, 1500f, 36f);
            }

            for (var seat = 0; seat < 3; seat++)
            {
                var x = -480f + seat * 480f;
                var face = entry.FaceOf(seat);
                if (face >= 0)
                {
                    DdzUi.Avatar(root, sprite, face, x, 150f, 96f, false);
                }

                var label = DdzUi.Label(root, font, entry.SeatLine(seat), 34);
                DdzUi.Place(label.rectTransform, x, 70f, 400f, 56f);
            }

            if (entry.IsHost)
            {
                var start = DdzUi.Button(root, sprite, font, "开始", 36, new Color(0.14f, 0.36f, 0.28f, 1f), entry.BeginMatch);
                DdzUi.Place(start.image.rectTransform, 0f, -80f, 480f, 84f);
                var wait = DdzUi.Label(root, font, "没来的座位由电脑打", 26);
                DdzUi.Place(wait.rectTransform, 0f, -180f, 800f, 40f);
            }

            var back = DdzUi.Button(root, sprite, font, "返回", 34, new Color(0.16f, 0.22f, 0.2f, 1f), entry.Leave);
            DdzUi.Place(back.image.rectTransform, 0f, -400f, 280f, 76f);
        }
    }
}
