//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 开房后的三个人。空位开局时由电脑补上
//---

using UnityEngine;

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
            var title = DdzUi.Label(root, font, entry.IsHost ? "房间" : "等待开局", 72);
            DdzUi.Place(title.rectTransform, 0f, 720f, 800f, 90f);
            var ip = DdzUi.Label(root, font, DdzEntry.LocalIp() + ":" + DouDiZhu.Common.DdzWire.Port, 32);
            DdzUi.Place(ip.rectTransform, 0f, 600f, 960f, 48f);
            if (!entry.IsHost)
            {
                ip.text = "已经坐下";
            }

            var top = 400f;
            for (var seat = 0; seat < 3; seat++)
            {
                var label = DdzUi.Label(root, font, entry.SeatLine(seat), 36);
                DdzUi.Place(label.rectTransform, 0f, top - seat * 120f, 800f, 80f);
            }

            if (entry.IsHost)
            {
                var start = DdzUi.Button(root, sprite, font, "开始", 40, new Color(0.14f, 0.36f, 0.28f, 1f), entry.BeginMatch);
                DdzUi.Place(start.image.rectTransform, 0f, -200f, 640f, 110f);
                var wait = DdzUi.Label(root, font, "没来的座位由电脑打", 28);
                DdzUi.Place(wait.rectTransform, 0f, -320f, 800f, 44f);
            }

            var back = DdzUi.Button(root, sprite, font, "返回", 36, new Color(0.16f, 0.22f, 0.2f, 1f), entry.Leave);
            DdzUi.Place(back.image.rectTransform, 0f, -820f, 320f, 90f);
        }
    }
}
