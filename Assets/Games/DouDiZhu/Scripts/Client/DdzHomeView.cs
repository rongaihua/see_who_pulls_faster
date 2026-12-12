//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 斗地主主页。单机、开房、加入
//---

using UnityEngine;

namespace DouDiZhu.Client
{

    /// <summary>选单机还是局域网。</summary>
    public sealed class DdzHomeView : MonoBehaviour
    {

        private static readonly Color Felt = new Color(0.05f, 0.24f, 0.16f, 1f);

        private static readonly Color ButtonColor = new Color(0.14f, 0.36f, 0.28f, 1f);

        /// <summary>把胜负、名字和三个入口摆出来。</summary>
        public void Init(DdzEntry entry)
        {
            var root = transform;
            DdzUi.Stretch((RectTransform)root);
            var bg = DdzUi.Block(root, entry.Sprite, Felt);
            DdzUi.Stretch(bg.rectTransform);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var data = DdzSave.Data;
            var wins = data != null ? data.wins : 0;
            var losses = data != null ? data.losses : 0;
            var score = data != null ? data.score : 0;
            var name = data != null ? data.name : "玩家";

            var title = DdzUi.Label(root, font, "斗地主", 72);
            DdzUi.Place(title.rectTransform, 0f, 400f, 800f, 88f);
            var line = DdzUi.Label(root, font, "胜 " + wins + "    负 " + losses + "    分 " + score, 34);
            DdzUi.Place(line.rectTransform, 0f, 310f, 900f, 44f);
            if (!string.IsNullOrEmpty(entry.Note))
            {
                var note = DdzUi.Label(root, font, entry.Note, 28);
                note.color = new Color(1f, 0.82f, 0.55f, 1f);
                DdzUi.Place(note.rectTransform, 0f, 250f, 1100f, 40f);
            }

            var nameLabel = DdzUi.Label(root, font, "名字", 32);
            DdzUi.Place(nameLabel.rectTransform, -240f, 150f, 140f, 72f);
            var field = DdzUi.Field(root, sprite, font, name, "玩家", 32);
            DdzUi.Place(field.GetComponent<RectTransform>(), 140f, 150f, 480f, 72f);

            var solo = DdzUi.Button(root, sprite, font, "单机", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.StartSolo();
            });
            DdzUi.Place(solo.image.rectTransform, 0f, 30f, 520f, 80f);
            var host = DdzUi.Button(root, sprite, font, "创建房间", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.HostRoom();
            });
            DdzUi.Place(host.image.rectTransform, 0f, -70f, 520f, 80f);
            var join = DdzUi.Button(root, sprite, font, "加入房间", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.ShowJoin();
            });
            DdzUi.Place(join.image.rectTransform, 0f, -170f, 520f, 80f);
            var hint = DdzUi.Label(root, font, "单机对两个电脑。局域网输入房主的 IP。", 26);
            DdzUi.Place(hint.rectTransform, 0f, -270f, 1000f, 40f);
            var hub = DdzUi.Button(root, sprite, font, "返回", 34, new Color(0.16f, 0.22f, 0.2f, 1f), MyGame.HubEntry.OpenHub);
            DdzUi.Place(hub.image.rectTransform, 0f, -400f, 280f, 76f);
        }
    }
}
