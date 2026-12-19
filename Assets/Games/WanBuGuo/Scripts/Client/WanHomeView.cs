//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊主页：继续、选关、设置、回总入口
//---

using UnityEngine;
using UnityEngine.UI;
using WanBuGuo.Common;

namespace WanBuGuo.Client
{

    /// <summary>主页。关卡按原作关卡号排列，缺盘的关不出现。</summary>
    public sealed class WanHomeView : MonoBehaviour
    {

        private static readonly Color PlayColor = new Color(0.95f, 0.78f, 0.42f);
        private static readonly Color ClearedColor = new Color(0.62f, 0.78f, 0.58f);
        private static readonly Color LockedColor = new Color(0.78f, 0.76f, 0.72f);
        private static readonly Color ButtonColor = new Color(0.93f, 0.90f, 0.82f);

        private WanEntry mEntry;

        /// <summary>搭一次。</summary>
        public void Init(WanEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;
            WanUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Art.Button != null ? entry.Art.Button : entry.Pixel;

            if (entry.Art.Logo != null)
            {
                var logo = WanUi.Picture(root, entry.Art.Logo, Color.white);
                WanUi.Place(logo.rectTransform, 0f, 800f, 720f, 220f);
            }
            else
            {
                var title = WanUi.Label(root, font, "玩不过你啊", 68);
                WanUi.Place(title.rectTransform, 0f, 800f, 800f, 80f);
            }

            var done = WanSave.ClearedCount(WanLevels.Count);
            var progress = WanUi.Label(root, font, "已通过 " + done + " / " + WanLevels.Count, 34);
            WanUi.Place(progress.rectTransform, 0f, 640f, 800f, 46f);

            var note = WanUi.Label(root, font, "点箭头，前方通了就能离开。中间缺的关卡包没有下到。", 26);
            note.color = new Color(0.42f, 0.38f, 0.32f);
            WanUi.Place(note.rectTransform, 0f, 585f, 960f, 40f);

            var resume = WanSave.ResumeIndex(WanLevels.Count);
            var stage = WanLevels.Count > 0 ? WanLevels.Get(resume).Stage : 1;
            var cont = WanUi.Button(root, sprite, font, "继续  第 " + stage + " 关", 40, Color.white, () =>
            {
                entry.Audio.Click();
                entry.StartLevel(resume);
            });
            WanUi.Place((RectTransform)cont.transform, 0f, 490f, 640f, 96f);

            BuildList(root, font, sprite);

            var settings = WanUi.Button(root, sprite, font, "设置", 34, Color.white, ShowSettings);
            var settingsIconSprite = entry.Art.SettingsLight != null ? entry.Art.SettingsLight : entry.Art.Settings;
            if (settingsIconSprite != null)
            {
                var settingsIcon = WanUi.Picture(settings.transform, settingsIconSprite, Color.white);
                WanUi.Place(settingsIcon.rectTransform, -90f, 0f, 40f, 40f);
            }
            WanUi.Place((RectTransform)settings.transform, -200f, -860f, 280f, 84f);
            var back = WanUi.Button(root, sprite, font, "回总入口", 34, Color.white, () =>
            {
                entry.Audio.Click();
                entry.LeaveHub();
            });
            WanUi.Place((RectTransform)back.transform, 200f, -860f, 280f, 84f);
        }

        private void BuildList(RectTransform root, Font font, Sprite sprite)
        {
            const int columns = 5;
            const float cell = 150f;
            const float gap = 16f;
            const float gridTop = 400f;
            const float gridBottom = -780f;
            var count = WanLevels.Count;
            var rowCount = (count + columns - 1) / columns;
            var gridW = columns * cell + (columns - 1) * gap;
            var gridH = rowCount * cell + (rowCount - 1) * gap;
            var viewH = gridTop - gridBottom;

            var viewportGo = new GameObject("Levels", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image),
                typeof(RectMask2D), typeof(ScrollRect));
            viewportGo.transform.SetParent(root, false);
            var viewport = (RectTransform)viewportGo.transform;
            WanUi.Place(viewport, 0f, (gridTop + gridBottom) * 0.5f, gridW + 40f, viewH);
            var panel = viewportGo.GetComponent<Image>();
            panel.sprite = mEntry.Pixel;
            panel.color = new Color(1f, 1f, 1f, 0f);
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
                var unlocked = WanSave.IsUnlocked(i);
                var cleared = WanSave.IsCleared(i, count);
                var color = !unlocked ? LockedColor : (cleared ? ClearedColor : Color.white);
                var level = WanLevels.Get(i);
                var label = level.Hard != 0 ? level.Stage + "难" : level.Stage.ToString();
                var button = WanUi.Button(content, sprite, font, label, 32, color, () =>
                {
                    if (!WanSave.IsUnlocked(index))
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
            WanUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.45f);

            var panelSprite = mEntry.Art.ResultItemBg != null ? mEntry.Art.ResultItemBg : (mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel);
            var panel = WanUi.Picture(mask.transform, panelSprite,
                mEntry.Art.ResultItemBg != null ? Color.white : new Color(0.98f, 0.96f, 0.90f));
            panel.raycastTarget = true;
            panel.preserveAspect = false;
            WanUi.Place(panel.rectTransform, 0f, 40f, 720f, 520f);

            var title = WanUi.Label(panel.transform, mEntry.Font, "设置", 48);
            WanUi.Place(title.rectTransform, 0f, 180f, 400f, 60f);

            var musicOn = WanSave.Data.music != 0;
            var music = WanUi.Button(panel.transform, mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel,
                mEntry.Font, musicOn ? "音乐 开" : "音乐 关", 34, PlayColor, () =>
                {
                    WanSave.Data.music = WanSave.Data.music != 0 ? 0 : 1;
                    WanSave.Save();
                    mEntry.Audio.ApplyMusic();
                    Destroy(mask);
                    ShowSettings();
                });
            WanUi.Place((RectTransform)music.transform, 0f, 70f, 420f, 80f);

            var soundOn = WanSave.Data.sound != 0;
            var sound = WanUi.Button(panel.transform, mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel,
                mEntry.Font, soundOn ? "音效 开" : "音效 关", 34, PlayColor, () =>
                {
                    WanSave.Data.sound = WanSave.Data.sound != 0 ? 0 : 1;
                    WanSave.Save();
                    mEntry.Audio.Click();
                    Destroy(mask);
                    ShowSettings();
                });
            WanUi.Place((RectTransform)sound.transform, 0f, -30f, 420f, 80f);

            var close = WanUi.Button(panel.transform, mEntry.Art.Button != null ? mEntry.Art.Button : mEntry.Pixel,
                mEntry.Font, "关闭", 34, ButtonColor, () =>
                {
                    mEntry.Audio.Click();
                    Destroy(mask);
                });
            WanUi.Place((RectTransform)close.transform, 0f, -150f, 280f, 76f);
        }
    }
}
