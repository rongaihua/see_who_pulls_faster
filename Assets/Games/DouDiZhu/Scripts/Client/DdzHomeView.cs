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
            DdzUi.Place(title.rectTransform, 0f, 430f, 800f, 80f);
            var line = DdzUi.Label(root, font, "胜 " + wins + "    负 " + losses + "    分 " + score, 34);
            DdzUi.Place(line.rectTransform, 0f, 350f, 900f, 40f);
            if (!string.IsNullOrEmpty(entry.Note))
            {
                var note = DdzUi.Label(root, font, entry.Note, 28);
                note.color = new Color(1f, 0.82f, 0.55f, 1f);
                DdzUi.Place(note.rectTransform, 0f, 305f, 1100f, 36f);
            }

            var nameLabel = DdzUi.Label(root, font, "名字", 32);
            DdzUi.Place(nameLabel.rectTransform, -240f, 230f, 140f, 56f);
            var field = DdzUi.Field(root, sprite, font, name, "玩家", 32);
            DdzUi.Place(field.GetComponent<RectTransform>(), 140f, 230f, 480f, 56f);
            PaintFaces(root, sprite, entry, field);

            var solo = DdzUi.Button(root, sprite, font, "单机", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.StartSolo();
            });
            DdzUi.Place(solo.image.rectTransform, 0f, -70f, 520f, 72f);
            var host = DdzUi.Button(root, sprite, font, "创建房间", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.HostRoom();
            });
            DdzUi.Place(host.image.rectTransform, 0f, -155f, 520f, 72f);
            var join = DdzUi.Button(root, sprite, font, "加入房间", 36, ButtonColor, () =>
            {
                entry.SetName(field.text);
                entry.ShowJoin();
            });
            DdzUi.Place(join.image.rectTransform, 0f, -240f, 520f, 72f);
            var hint = DdzUi.Label(root, font, "单机对两个电脑。局域网输入房主的 IP。", 26);
            DdzUi.Place(hint.rectTransform, 0f, -320f, 1000f, 40f);
            var hub = DdzUi.Button(root, sprite, font, "返回", 34, new Color(0.16f, 0.22f, 0.2f, 1f), MyGame.HubEntry.OpenHub);
            DdzUi.Place(hub.image.rectTransform, 0f, -420f, 280f, 72f);
        }

        /// <summary>十六张头像，点一张就记下。换头像前先把名字写回去。</summary>
        private static void PaintFaces(Transform root, Sprite sprite, DdzEntry entry, UnityEngine.UI.InputField field)
        {
            var pick = DdzSave.Face;
            const int cols = 8;
            const float size = 64f;
            const float gap = 12f;
            var span = cols * size + (cols - 1) * gap;
            var origin = -span * 0.5f + size * 0.5f;
            for (var i = 0; i < DdzArt.AvatarCount; i++)
            {
                var col = i % cols;
                var row = i / cols;
                var x = origin + col * (size + gap);
                var y = 145f - row * (size + gap);
                var face = i;
                var button = DdzUi.Button(root, sprite, entry.Font, "", 8, new Color(0f, 0f, 0f, 0f), () =>
                {
                    entry.SetName(field.text);
                    entry.SetFace(face);
                });
                DdzUi.Place(button.image.rectTransform, x, y, size + 8f, size + 8f);
                DdzUi.Avatar(button.transform, sprite, face, 0f, 0f, size, face == pick);
            }
        }
    }
}
