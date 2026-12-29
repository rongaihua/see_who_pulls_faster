//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊主页：继续、选关、设置、回总入口
//---

using LaoHuoGuo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LaoHuoGuo.Client
{

    /// <summary>主页。用原作主页底和开始按钮。</summary>
    public sealed class HuoHomeView : MonoBehaviour
    {

        private static readonly Color PlayColor = new Color(0.95f, 0.78f, 0.42f);
        private static readonly Color ClearedColor = new Color(0.62f, 0.78f, 0.58f);
        private static readonly Color LockedColor = new Color(0.78f, 0.76f, 0.72f);
        private static readonly Color ButtonColor = new Color(0.93f, 0.90f, 0.82f);

        private HuoEntry mEntry;

        /// <summary>搭一次。</summary>
        public void Init(HuoEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;
            HuoUi.Stretch(root);
            var font = entry.Font;
            var bgSprite = entry.Art.HomeBg != null ? entry.Art.HomeBg : entry.Pixel;
            var bg = HuoUi.Picture(root, bgSprite, entry.Art.HomeBg != null ? Color.white : new Color(0.55f, 0.18f, 0.12f), false);
            HuoUi.Stretch(bg.rectTransform);

            var title = HuoUi.Label(root, font, "捞火锅啊", 72);
            title.color = new Color(1f, 0.93f, 0.78f);
            HuoUi.Place(title.rectTransform, 0f, 820f, 800f, 90f);

            var done = HuoSave.ClearedCount(HuoLevels.Count);
            var progress = HuoUi.Label(root, font, "已通过 " + done + " / " + HuoLevels.Count, 34);
            progress.color = new Color(1f, 0.92f, 0.80f);
            HuoUi.Place(progress.rectTransform, 0f, 740f, 800f, 46f);

            var resume = HuoSave.ResumeIndex(HuoLevels.Count);
            var stage = HuoLevels.Get(resume).Stage;
            var startSprite = entry.Art.Start != null ? entry.Art.Start : entry.Pixel;
            var cont = HuoUi.Button(root, startSprite, font, entry.Art.Start != null ? string.Empty : "继续  第 " + stage + " 关",
                40, entry.Art.Start != null ? Color.white : PlayColor, () =>
                {
                    entry.Audio.Click();
                    entry.StartLevel(resume);
                });
            HuoUi.Place((RectTransform)cont.transform, 0f, 520f, 420f, 140f);
            if (entry.Art.Start != null)
            {
                var startLabel = HuoUi.Label(cont.transform, font, "继续  第 " + stage + " 关", 32);
                startLabel.color = Color.white;
                HuoUi.Place(startLabel.rectTransform, 0f, -90f, 420f, 40f);
            }

            BuildList(root, font);

            var settingsSprite = entry.Art.HomeSettings != null ? entry.Art.HomeSettings : entry.Pixel;
            var settings = HuoUi.Button(root, settingsSprite, font, entry.Art.HomeSettings != null ? string.Empty : "设置", 34,
                entry.Art.HomeSettings != null ? Color.white : ButtonColor, ShowSettings);
            HuoUi.Place((RectTransform)settings.transform, -200f, -860f, 120f, 120f);
            var back = HuoUi.Button(root, entry.Pixel, font, "回总入口", 34, ButtonColor, () =>
            {
                entry.Audio.Click();
                entry.LeaveHub();
            });
            HuoUi.Place((RectTransform)back.transform, 200f, -860f, 280f, 84f);
        }

        private void BuildList(RectTransform root, Font font)
        {
            const int columns = 5;
            const float cell = 140f;
            const float gap = 14f;
            const float gridTop = 400f;
            const float gridBottom = -760f;
            var count = HuoLevels.Count;
            var rowCount = (count + columns - 1) / columns;
            var gridW = columns * cell + (columns - 1) * gap;
            var gridH = rowCount * cell + (rowCount - 1) * gap;
            var viewH = gridTop - gridBottom;

            var viewportGo = new GameObject("Levels", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image),
                typeof(RectMask2D), typeof(ScrollRect));
            viewportGo.transform.SetParent(root, false);
            var viewport = (RectTransform)viewportGo.transform;
            HuoUi.Place(viewport, 0f, (gridTop + gridBottom) * 0.5f, gridW + 40f, viewH);
            var panel = viewportGo.GetComponent<Image>();
            panel.sprite = mEntry.Pixel;
            panel.color = new Color(0f, 0f, 0f, 0.18f);
            panel.raycastTarget = true;

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(viewport, false);
            var content = (RectTransform)contentGo.transform;
            content.anchorMin = new Vector2(0.5f, 1f);
            content.anchorMax = new Vector2(0.5f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(gridW, Mathf.Max(gridH, viewH));

            var scroll = viewportGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = gridH > viewH;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;

            for (var i = 0; i < count; i++)
            {
                var index = i;
                var col = i % columns;
                var row = i / columns;
                var unlocked = HuoSave.IsUnlocked(i);
                var cleared = HuoSave.IsCleared(i, count);
                var color = !unlocked ? LockedColor : (cleared ? ClearedColor : Color.white);
                var button = HuoUi.Button(content, mEntry.Pixel, font, HuoLevels.Get(i).Stage.ToString(), 32, color, () =>
                {
                    if (!HuoSave.IsUnlocked(index))
                    {
                        return;
                    }

                    mEntry.Audio.Click();
                    mEntry.StartLevel(index);
                });
                var rect = (RectTransform)button.transform;
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.sizeDelta = new Vector2(cell, cell);
                var x = -gridW * 0.5f + cell * 0.5f + col * (cell + gap);
                var y = -row * (cell + gap);
                rect.anchoredPosition = new Vector2(x, y);
            }
        }

        private void ShowSettings()
        {
            mEntry.Audio.Click();
            var root = (RectTransform)transform;
            var mask = new GameObject("Settings", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mask.transform.SetParent(root, false);
            HuoUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.45f);

            var panelSprite = mEntry.Art.SettingsBg != null ? mEntry.Art.SettingsBg : mEntry.Pixel;
            var panel = HuoUi.Picture(mask.transform, panelSprite,
                mEntry.Art.SettingsBg != null ? Color.white : new Color(0.98f, 0.96f, 0.90f));
            panel.raycastTarget = true;
            panel.preserveAspect = false;
            HuoUi.Place(panel.rectTransform, 0f, 40f, 720f, 560f);

            var title = HuoUi.Label(panel.transform, mEntry.Font, "设置", 48);
            HuoUi.Place(title.rectTransform, 0f, 180f, 400f, 60f);

            var musicOn = HuoSave.Data.music != 0;
            var music = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, musicOn ? "音乐 开" : "音乐 关", 34, PlayColor, () =>
            {
                HuoSave.Data.music = HuoSave.Data.music != 0 ? 0 : 1;
                HuoSave.Save();
                mEntry.Audio.ApplyMusic();
                Destroy(mask);
                ShowSettings();
            });
            HuoUi.Place((RectTransform)music.transform, 0f, 70f, 420f, 80f);

            var soundOn = HuoSave.Data.sound != 0;
            var sound = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, soundOn ? "音效 开" : "音效 关", 34, PlayColor, () =>
            {
                HuoSave.Data.sound = HuoSave.Data.sound != 0 ? 0 : 1;
                HuoSave.Save();
                mEntry.Audio.Click();
                Destroy(mask);
                ShowSettings();
            });
            HuoUi.Place((RectTransform)sound.transform, 0f, -30f, 420f, 80f);

            var close = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "关闭", 34, ButtonColor, () =>
            {
                mEntry.Audio.Click();
                Destroy(mask);
            });
            HuoUi.Place((RectTransform)close.transform, 0f, -150f, 280f, 76f);
        }
    }
}
