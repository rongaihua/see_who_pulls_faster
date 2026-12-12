//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 填房主 IP，连上之后等开局
//---

using UnityEngine;
using UnityEngine.UI;

namespace DouDiZhu.Client
{

    /// <summary>加入一桌。状态句子可以后改，不用把整页拆掉。</summary>
    public sealed class DdzJoinView : MonoBehaviour
    {

        private static readonly Color Felt = new Color(0.05f, 0.24f, 0.16f, 1f);

        private Text mStatus;

        /// <summary>摆 IP 和连接。</summary>
        public void Init(DdzEntry entry)
        {
            var root = transform;
            DdzUi.Stretch((RectTransform)root);
            var bg = DdzUi.Block(root, entry.Sprite, Felt);
            DdzUi.Stretch(bg.rectTransform);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var title = DdzUi.Label(root, font, "加入房间", 64);
            DdzUi.Place(title.rectTransform, 0f, 340f, 800f, 80f);
            var hint = DdzUi.Label(root, font, "房主屏幕上的地址", 30);
            DdzUi.Place(hint.rectTransform, 0f, 230f, 800f, 40f);
            var field = DdzUi.Field(root, sprite, font, "", "192.168.1.8", 36);
            DdzUi.Place(field.GetComponent<RectTransform>(), 0f, 110f, 680f, 84f);
            var go = DdzUi.Button(root, sprite, font, "连接", 36, new Color(0.14f, 0.36f, 0.28f, 1f),
                () => entry.JoinRoom(field.text));
            DdzUi.Place(go.image.rectTransform, 0f, -10f, 480f, 84f);
            mStatus = DdzUi.Label(root, font, entry.Note ?? "", 28);
            mStatus.color = new Color(1f, 0.86f, 0.62f, 1f);
            DdzUi.Place(mStatus.rectTransform, 0f, -130f, 1000f, 48f);
            var back = DdzUi.Button(root, sprite, font, "返回", 34, new Color(0.16f, 0.22f, 0.2f, 1f), entry.Leave);
            DdzUi.Place(back.image.rectTransform, 0f, -380f, 280f, 76f);
        }

        /// <summary>改下面那句，例如正在连接。</summary>
        public void SetStatus(string text)
        {
            if (mStatus != null)
            {
                mStatus.text = text ?? "";
            }
        }
    }
}
