//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 连连看主页：继续、选关、换主题、回总入口
//---

using LianLianKan.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LianLianKan.Client
{

    /// <summary>
    /// 主页。进度从存档读，点哪一关由入口去发牌。颜色从当前主题读。这个界面关掉就销毁。
    /// </summary>
    public sealed class LianKanHomeView : MonoBehaviour
    {

        /// <summary>由入口搭一次。</summary>
        public void Init(LianKanEntry entry)
        {
            var root = (RectTransform)transform;
            LianKanUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var theme = entry.Theme;

            var title = LianKanUi.Label("Title", root, font, "连连看", 72, TextAnchor.MiddleCenter);
            title.color = theme.Text;
            Place(title.rectTransform, 0f, 490f, 800f, 56f);

            var done = LianKanSave.ClearedCount(LianKanLevels.Count);
            var progress = LianKanUi.Label("Progress", root, font, "已通过 " + done + " / " + LianKanLevels.Count, 36,
                TextAnchor.MiddleCenter);
            progress.color = theme.Text;
            Place(progress.rectTransform, 0f, 420f, 800f, 36f);

            var resume = LianKanSave.ResumeIndex(LianKanLevels.Count);
            var cont = LianKanUi.Button("Continue", root, sprite, font, "继续  第 " + (resume + 1) + " 关", 42,
                theme.Continue, () => entry.StartLevel(resume), theme.Mark);
            Place(cont.image.rectTransform, 0f, 345f, 640f, 72f);

            BuildThemes(root, entry, sprite, font);
            BuildLevels(root, entry, sprite, font, theme);

            var notice = entry.TakeNotice();
            if (!string.IsNullOrEmpty(notice))
            {
                var line = LianKanUi.Label("Notice", root, font, notice, 32, TextAnchor.MiddleCenter);
                line.color = theme.Notice;
                Place(line.rectTransform, -360f, -460f, 700f, 40f);
            }

            var hub = LianKanUi.Button("Hub", root, sprite, font, "返回", 36, theme.Button, MyGame.HubEntry.OpenHub,
                theme.Mark);
            Place(hub.image.rectTransform, 620f, -460f, 240f, 80f);
        }

        private static void BuildThemes(RectTransform root, LianKanEntry entry, Sprite sprite, Font font)
        {
            var count = LianKanThemes.Count;
            if (count <= 0)
            {
                return;
            }

            const float gap = 16f;
            var width = 280f;
            var total = count * width + (count - 1) * gap;
            if (total > 1680f)
            {
                width = (1680f - (count - 1) * gap) / count;
                total = 1680f;
            }

            var current = entry.Theme;
            for (var i = 0; i < count; i++)
            {
                var theme = LianKanThemes.At(i);
                var id = theme.Id;
                var selected = current != null && current.Id == id;
                var face = selected ? theme.Current : theme.Open;
                var x = -total * 0.5f + width * 0.5f + i * (width + gap);
                var button = LianKanUi.Button("Theme" + id, root, sprite, font, theme.Name, 32, face,
                    () => entry.UseTheme(id), theme.Mark);
                Place(button.image.rectTransform, x, 255f, width, 60f);
                var art = theme.TileSprite(1, 0);
                if (art != null)
                {
                    var icon = LianKanUi.Icon("Art", button.transform, art, Color.white);
                    icon.raycastTarget = false;
                    var iconRect = icon.rectTransform;
                    iconRect.anchorMin = new Vector2(1f, 0.5f);
                    iconRect.anchorMax = new Vector2(1f, 0.5f);
                    iconRect.pivot = new Vector2(1f, 0.5f);
                    iconRect.anchoredPosition = new Vector2(-8f, 0f);
                    iconRect.sizeDelta = new Vector2(48f, 48f);
                }
            }
        }

        private static void BuildLevels(RectTransform root, LianKanEntry entry, Sprite sprite, Font font,
            LianKanTheme theme)
        {
            var scrollGo = new GameObject("Levels", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollGo.transform.SetParent(root, false);
            var scrollRect = (RectTransform)scrollGo.transform;
            Place(scrollRect, 0f, -50f, 1600f, 520f);
            var background = scrollGo.GetComponent<Image>();
            background.sprite = sprite;
            background.color = theme.Panel;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;

            var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewportGo.transform.SetParent(scrollRect, false);
            var viewport = (RectTransform)viewportGo.transform;
            LianKanUi.Stretch(viewport);
            var maskImage = viewportGo.GetComponent<Image>();
            maskImage.sprite = sprite;
            maskImage.color = Color.white;
            viewportGo.GetComponent<Mask>().showMaskGraphic = false;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(viewport, false);
            var content = (RectTransform)contentGo.transform;
            content.anchorMin = new Vector2(0.5f, 1f);
            content.anchorMax = new Vector2(0.5f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = new Vector2(0f, -16f);

            const int columns = 10;
            const float cell = 140f;
            const float gap = 18f;
            var rows = (LianKanLevels.Count + columns - 1) / columns;
            var gridW = columns * cell + (columns - 1) * gap;
            var gridH = rows * cell + (rows - 1) * gap + 32f;
            content.sizeDelta = new Vector2(gridW, gridH);

            scroll.viewport = viewport;
            scroll.content = content;

            var resume = LianKanSave.ResumeIndex(LianKanLevels.Count);
            for (var i = 0; i < LianKanLevels.Count; i++)
            {
                var index = i;
                var col = index % columns;
                var row = index / columns;
                var x = -gridW * 0.5f + cell * 0.5f + col * (cell + gap);
                var y = -cell * 0.5f - row * (cell + gap);
                var unlocked = LianKanSave.IsUnlocked(index);
                var cleared = LianKanSave.IsCleared(index, LianKanLevels.Count);
                Color color;
                if (!unlocked)
                {
                    color = theme.Locked;
                }
                else if (index == resume)
                {
                    color = theme.Current;
                }
                else if (cleared)
                {
                    color = theme.Cleared;
                }
                else
                {
                    color = theme.Open;
                }

                var button = LianKanUi.Button("Level" + (index + 1), content, sprite, font, (index + 1).ToString(), 40,
                    color, () => entry.StartLevel(index), theme.Mark);
                button.interactable = unlocked;
                var rect = button.image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(x, y);
                rect.sizeDelta = new Vector2(cell, cell);
            }
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
