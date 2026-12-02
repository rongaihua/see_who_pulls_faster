//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-02
// Desc: 《挑战消除》主页：开始游戏、金币体力、选关、商店
//---

using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 主页。
    /// </summary>
    public sealed class TzxcHomeView : MonoBehaviour
    {
        private TzxcGameEntry mEntry;
        private Text mCoinText;
        private Text mHeartText;
        private Text mHeartFullText;
        private Text mStartSub;
        private GameObject mOverlay;
        private float mCanvasW = 1080f;
        private float mCanvasH = 1920f;

        /// <summary>
        /// 预制里已经有架子时只接线、铺底纹。没有架子时先搭出来。
        /// </summary>
        public void Open(TzxcGameEntry entry)
        {
            mEntry = entry;
            var canvas = entry.ReferenceSize();
            mCanvasW = canvas.x;
            mCanvasH = Mathf.Max(1920f, canvas.y);
            if (transform.Find("Stage") == null)
            {
                BuildShell();
            }

            FitStage();
            EnsurePattern();
            Bind();
            Refresh();
        }

        /// <summary>
        /// 搭主页架子。编辑器把它存成预制，运行时不再重搭。
        /// </summary>
        public void BuildShell()
        {
            StretchRoot();
            var stage = TzxcUi.Rect("Stage", transform);
            var top = TzxcUi.Sheet("Top", stage, false);
            var bottom = TzxcUi.Sheet("Bottom", stage, true);

            var topBar = TzxcUi.Image("TopBar", top, "land", new Color(1f, 0.92f, 0.8f, 0.68f));
            TzxcUi.TopLeft(topBar.rectTransform, 20f, 24f, 1040f, 104f);

            var settings = TzxcUi.Button("Settings", top, "icon_settings", Color.white, null);
            TzxcUi.Center(settings.image.rectTransform, 103f, 163f, 111f, 111f);

            var heartFull = TzxcUi.OutlinedText("HeartFull", top, "已满", 26, Color.white);
            TzxcUi.TopLeft(heartFull.rectTransform, 342f, 52f, 100f, 60f);

            var coin = TzxcUi.Image("CoinIcon", top, "icon_coin", Color.white);
            TzxcUi.TopLeft(coin.rectTransform, 548f, 44f, 78f, 78f);
            var coinText = TzxcUi.OutlinedText("CoinText", top, "1700", 42, Color.white);
            TzxcUi.TopLeft(coinText.rectTransform, 630f, 42f, 300f, 80f);

            var logo = TzxcUi.Image("Logo", top, "logo", Color.white);
            TzxcUi.Center(logo.rectTransform, 540f, 740f, 734f, 718f);

            // 原版中心：分享 (114, 1308)，签到 (974, 1307)。底层贴底，高屏不用再加偏移。
            MakeBadge(bottom, "ShareBadge", "btn_share", 114f, 1308f);
            MakeBadge(bottom, "DailyBadge", "btn_daily", 974f, 1307f);

            var start = TzxcUi.Button("Start", bottom, "btn_start", Color.white, null);
            TzxcUi.Center(start.image.rectTransform, 540f, 1425f, 544f, 284f);
            // 文字区在「开始游戏」下面。心挂在按钮左上 (452, -61)，数字写在心里。
            var sub = TzxcUi.OutlinedText("Sub", start.transform, "第 1 关", 52, Color.white);
            TzxcUi.TopLeft(sub.rectTransform, 25f, 72f, 494f, 200f);
            var subOutline = sub.GetComponent<Outline>();
            subOutline.effectColor = new Color(0.706f, 0.322f, 0.227f, 1f);

            var heart = TzxcUi.Image("HeartIcon", start.transform, "icon_heart", Color.white);
            TzxcUi.TopLeft(heart.rectTransform, 452f, -61f, 128f, 128f);
            var heartText = TzxcUi.OutlinedText("HeartText", heart.transform, "5", 44, Color.white);
            TzxcUi.TopLeft(heartText.rectTransform, 1f, 22f, 120f, 90f);

            var dock = TzxcUi.Image("Dock", bottom, "dock_home", Color.white);
            TzxcUi.TopLeft(dock.rectTransform, 0f, 1689f, 1080f, 231f);

            MakeTab(bottom, "Collect", "tab_collect", "图鉴", 180f, 1798f, 96f);
            MakeTab(bottom, "Home", "tab_home_on", "主页", 540f, 1760f, 160f);
            MakeTab(bottom, "Shop", "tab_shop", "商店", 900f, 1798f, 96f);
            FitStage();
        }

        private void FitStage()
        {
            var stage = transform.Find("Stage") as RectTransform;
            if (stage == null)
            {
                return;
            }

            stage.anchorMin = new Vector2(0.5f, 0.5f);
            stage.anchorMax = new Vector2(0.5f, 0.5f);
            stage.pivot = new Vector2(0.5f, 0.5f);
            stage.anchoredPosition = Vector2.zero;
            stage.sizeDelta = new Vector2(1080f, mCanvasH);
        }

        private void StretchRoot()
        {
            var full = (RectTransform)transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero;
            full.offsetMax = Vector2.zero;
            full.localScale = Vector3.one;
        }

        private void EnsurePattern()
        {
            if (transform.Find("PatternBg") != null)
            {
                return;
            }

            TzxcUi.PatternBackground(transform, mCanvasW, mCanvasH);
            var background = transform.Find("PatternBg");
            var tiles = transform.Find("Pattern");
            if (background != null)
            {
                background.SetAsFirstSibling();
            }

            if (tiles != null)
            {
                tiles.SetSiblingIndex(1);
            }
        }

        private void Bind()
        {
            mCoinText = FindText("CoinText");
            mHeartText = FindText("HeartText");
            mHeartFullText = FindText("HeartFull");
            mStartSub = FindText("Sub");
            BindButton("ShareBadge", ClaimShare);
            BindButton("DailyBadge", ClaimDaily);
            BindButton("Start", OnStartClicked);
            BindButton("Settings", ShowSettings);
            BindButton("Collect", ShowGallery);
            BindButton("Shop", ShowShop);
        }

        private Text FindText(string name)
        {
            var found = TzxcUi.FindNamed(transform, name);
            return found != null ? found.GetComponent<Text>() : null;
        }

        private void BindButton(string name, UnityEngine.Events.UnityAction action)
        {
            var found = TzxcUi.FindNamed(transform, name);
            TzxcUi.BindClick(found != null ? found.GetComponent<Button>() : null, action, true);
        }

        private static void MakeBadge(RectTransform root, string name, string sprite, float x, float y)
        {
            var button = TzxcUi.Button(name, root, sprite, Color.white, null);
            TzxcUi.Center(button.image.rectTransform, x, y, 168f, 203f);
        }

        private static void MakeTab(RectTransform root, string name, string sprite, string label, float x, float y,
            float size)
        {
            var button = TzxcUi.Button(name, root, sprite, Color.white, null);
            TzxcUi.Center(button.image.rectTransform, x, y, size, size);
            var text = TzxcUi.OutlinedText("Label", button.transform, label, 24, Color.white);
            TzxcUi.Center(text.rectTransform, size * 0.5f, size - 8f, 140f, 40f);
        }

        public void Refresh()
        {
            if (mCoinText != null)
            {
                mCoinText.text = TzxcPlayerData.Coins.ToString();
            }

            if (mHeartText != null)
            {
                mHeartText.text = TzxcPlayerData.Hearts.ToString();
            }

            if (mHeartFullText != null)
            {
                if (TzxcPlayerData.Hearts >= TzxcPlayerData.MaxHearts)
                {
                    mHeartFullText.text = "已满";
                }
                else
                {
                    var seconds = TzxcPlayerData.SecondsUntilRecover();
                    mHeartFullText.text = (seconds / 60).ToString() + ":" + (seconds % 60).ToString("00");
                }
            }

            if (mStartSub != null)
            {
                mStartSub.text = "第 " + mEntry.CurrentLevelNumber + " 关";
            }
        }

        private void OnStartClicked()
        {
            mEntry.StartLevel(mEntry.CurrentLevelNumber);
        }

        private void ClaimShare()
        {
            if (!TzxcPlayerData.TryClaimShare(out var coins))
            {
                mEntry.Toast("今天已经领过分享奖励了");
                return;
            }

            TzxcAudio.PlayCoin();
            mEntry.Toast("分享奖励 +" + coins + " 金币");
            Refresh();
        }

        private void ClaimDaily()
        {
            if (!TzxcPlayerData.TryClaimDaily(out var message))
            {
                mEntry.Toast(message);
                return;
            }

            TzxcAudio.PlayCoin();
            mEntry.Toast(message);
            Refresh();
        }

        private RectTransform CreateOverlay()
        {
            CloseOverlay();
            TzxcAudio.PlayPopup();
            var panel = TzxcUi.Image("Overlay", transform, null, new Color(0.08f, 0.05f, 0.04f, 0.55f));
            panel.raycastTarget = true;
            TzxcUi.Stretch(panel.rectTransform);
            mOverlay = panel.gameObject;
            return panel.rectTransform;
        }

        private RectTransform CreatePanel(RectTransform overlay, float width, float height)
        {
            var panel = TzxcUi.Image("Panel", overlay, "panel", Color.white);
            panel.raycastTarget = true;
            TzxcUi.Center(panel.rectTransform, mCanvasW * 0.5f, mCanvasH * 0.5f, width, height);
            return panel.rectTransform;
        }

        private void CloseOverlay()
        {
            if (mOverlay != null)
            {
                TzxcAudio.PlayPopupClose();
                Destroy(mOverlay);
                mOverlay = null;
            }
        }

        private void ShowSettings()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 700f, 700f);
            var title = TzxcUi.OutlinedText("Title", panel, "设置", 52, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 350f, 80f, 500f, 80f);

            var info = TzxcUi.Text("Info", panel, "进度自动保存\n体力每 15 分钟回 1 点", 30, new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(info.rectTransform, 350f, 180f, 600f, 90f);

            var sound = TzxcUi.TextButton("Sound", panel, SoundCaption(), TzxcUi.Orange, 32, null);
            TzxcUi.Center(sound.image.rectTransform, 350f, 300f, 280f, 84f);
            sound.onClick.AddListener(() =>
            {
                TzxcPlayerData.Sound = !TzxcPlayerData.Sound;
                TzxcPlayerData.Save();
                TzxcAudio.ApplySound();
                var label = sound.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = SoundCaption();
                }
            });

            var reset = TzxcUi.TextButton("Reset", panel, "重置进度", TzxcUi.Red, 32, () =>
            {
                TzxcPlayerData.ResetProgress();
                CloseOverlay();
                Refresh();
                mEntry.Toast("进度已重置");
            });
            TzxcUi.Center(reset.image.rectTransform, 350f, 420f, 280f, 84f);

            var close = TzxcUi.TextButton("Close", panel, "关闭", TzxcUi.Blue, 32, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 350f, 540f, 280f, 84f);
        }

        private static string SoundCaption()
        {
            return TzxcPlayerData.Sound ? "声音：开" : "声音：关";
        }

        private void ShowShop()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 820f, 1180f);
            var title = TzxcUi.OutlinedText("Title", panel, "商店", 52, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 410f, 70f, 500f, 80f);

            var coinText = TzxcUi.Text("Coins", panel, "当前金币：" + TzxcPlayerData.Coins, 32, new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(coinText.rectTransform, 410f, 140f, 700f, 50f);

            AddShopButton(panel, coinText, "无人机 x1    720", 230f, 720, 1, 0, 0, 0);
            AddShopButton(panel, coinText, "无人机 x2    1280", 340f, 1280, 2, 0, 0, 0);
            AddShopButton(panel, coinText, "洗牌 x1    1080", 450f, 1080, 0, 1, 0, 0);
            AddShopButton(panel, coinText, "洗牌 x2    1920", 560f, 1920, 0, 2, 0, 0);
            AddShopButton(panel, coinText, "吸尘器 x1    1260", 670f, 1260, 0, 0, 1, 0);
            AddShopButton(panel, coinText, "吸尘器 x2    2380", 780f, 2380, 0, 0, 2, 0);

            var close = TzxcUi.TextButton("Close", panel, "关闭", TzxcUi.Blue, 30, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 410f, 980f, 260f, 80f);
        }

        private void AddShopButton(RectTransform panel, Text coinText, string caption, float y, int price,
            int drones, int shuffles, int vacuums, int addSlots)
        {
            var button = TzxcUi.TextButton("Buy", panel, caption, TzxcUi.Green, 30, () =>
            {
                if (!TzxcPlayerData.SpendCoins(price))
                {
                    mEntry.Toast("金币不够");
                    return;
                }

                TzxcPlayerData.AddItems(drones, shuffles, vacuums, addSlots);
                TzxcAudio.PlayShop();
                coinText.text = "当前金币：" + TzxcPlayerData.Coins;
                Refresh();
                mEntry.Toast("购买成功");
            });
            TzxcUi.Center(button.image.rectTransform, 410f, y, 560f, 88f);
        }

        private void ShowGallery()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 940f, 1450f);
            var title = TzxcUi.OutlinedText("Title", panel, "图鉴", 48, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 470f, 70f, 500f, 70f);

            var close = TzxcUi.Button("Close", panel, "icon_close", Color.white, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 860f, 66f, 74f, 74f);

            var scrollRoot = TzxcUi.Rect("Scroll", panel);
            TzxcUi.TopLeft(scrollRoot, 50f, 130f, 840f, 1230f);
            var scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 40f;

            var viewport = TzxcUi.Rect("Viewport", scrollRoot);
            TzxcUi.Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = TzxcUi.Rect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0f, 0f);

            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(190f, 260f);
            grid.spacing = new Vector2(14f, 16f);
            grid.padding = new RectOffset(8, 8, 8, 8);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.UpperCenter;

            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;

            var levels = TzxcGameEntry.Pack != null ? TzxcGameEntry.Pack.Levels : null;
            if (levels == null)
            {
                return;
            }

            var palette = TzxcGameEntry.Pack.PaletteRgb;
            for (var i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                var unlocked = mEntry.IsLevelUnlocked(i);
                var cleared = TzxcPlayerData.Cleared.Contains(level.Number);
                var item = TzxcUi.Image("Level" + level.Number, content, "land",
                    unlocked ? new Color(1f, 0.95f, 0.86f) : new Color(0.72f, 0.68f, 0.64f));
                item.raycastTarget = true;

                var button = item.gameObject.AddComponent<Button>();
                button.targetGraphic = item;
                button.transition = Selectable.Transition.None;
                var capturedLevel = level;
                var canOpen = unlocked;
                var seen = cleared;
                button.onClick.AddListener(() =>
                {
                    if (!canOpen)
                    {
                        mEntry.Toast("还没解锁");
                        return;
                    }

                    if (seen)
                    {
                        ShowPicture(capturedLevel);
                        return;
                    }

                    CloseOverlay();
                    mEntry.StartLevel(capturedLevel.Number);
                });

                var number = TzxcUi.OutlinedText("Number", item.transform, level.Number.ToString(), 30, Color.white);
                TzxcUi.Center(number.rectTransform, 95f, 232f, 160f, 44f);

                if (cleared)
                {
                    var square = level.Width == level.Height;
                    var thumb = TzxcLevelTexture.Get(level, palette);
                    var raw = new GameObject("Thumb", typeof(RectTransform), typeof(RawImage));
                    var rawRect = (RectTransform)raw.transform;
                    rawRect.SetParent(item.transform, false);
                    var image = raw.GetComponent<RawImage>();
                    image.texture = thumb;
                    image.raycastTarget = false;
                    TzxcUi.Center(rawRect, 95f, 112f, square ? 160f : 160f, square ? 160f : 200f);
                }
                else if (unlocked)
                {
                    var play = TzxcUi.Text("Play", item.transform, "开始", 28, new Color(0.2f, 0.45f, 0.2f));
                    TzxcUi.Center(play.rectTransform, 95f, 120f, 160f, 40f);
                }
                else
                {
                    var lockLabel = TzxcUi.Text("LockLabel", item.transform, "未解锁", 24, new Color(0.35f, 0.28f, 0.22f));
                    TzxcUi.Center(lockLabel.rectTransform, 95f, 120f, 160f, 40f);
                }
            }
        }

        private void ShowPicture(Tzxc.Common.TzxcLevel level)
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 860f, 1280f);
            var title = TzxcUi.OutlinedText("Title", panel, "第 " + level.Number + " 关", 44, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 430f, 70f, 500f, 70f);

            var square = level.Width == level.Height;
            var raw = new GameObject("Thumb", typeof(RectTransform), typeof(RawImage));
            var rawRect = (RectTransform)raw.transform;
            rawRect.SetParent(panel, false);
            var image = raw.GetComponent<RawImage>();
            image.texture = TzxcLevelTexture.Get(level, TzxcGameEntry.Pack.PaletteRgb);
            image.raycastTarget = false;
            TzxcUi.Center(rawRect, 430f, 560f, square ? 640f : 520f, square ? 640f : 760f);

            var replay = TzxcUi.TextButton("Replay", panel, "再玩一次", TzxcUi.Green, 32, () =>
            {
                CloseOverlay();
                mEntry.StartLevel(level.Number);
            });
            TzxcUi.Center(replay.image.rectTransform, 430f, 1080f, 360f, 88f);

            var close = TzxcUi.TextButton("Close", panel, "关闭", TzxcUi.Blue, 32, ShowGallery);
            TzxcUi.Center(close.image.rectTransform, 430f, 1190f, 360f, 80f);
        }
    }
}
