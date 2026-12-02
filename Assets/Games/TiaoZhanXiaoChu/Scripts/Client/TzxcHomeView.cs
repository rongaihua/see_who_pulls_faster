//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》主页：开始游戏、金币体力、选关、商店
//---------------------------------------------------------------------------------------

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
        private bool mClaimedShare;
        private bool mClaimedDaily;

        public void Build(TzxcGameEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;

            var background = TzxcUi.Image("Background", root, "bg_home", Color.white);
            TzxcUi.Stretch(background.rectTransform);

            // 顶部胶囊
            var topBar = TzxcUi.Image("TopBar", root, "land", new Color(1f, 0.92f, 0.8f, 0.68f));
            TzxcUi.TopLeft(topBar.rectTransform, 20f, 24f, 1040f, 104f);

            var settings = TzxcUi.Button("Settings", root, "icon_settings", Color.white, ShowSettings);
            TzxcUi.TopLeft(settings.image.rectTransform, 40f, 38f, 84f, 84f);

            var heart = TzxcUi.Image("HeartIcon", root, "icon_heart", Color.white);
            TzxcUi.TopLeft(heart.rectTransform, 190f, 44f, 78f, 78f);
            mHeartText = TzxcUi.OutlinedText("HeartText", root, "5", 42, Color.white);
            TzxcUi.TopLeft(mHeartText.rectTransform, 272f, 42f, 90f, 80f);
            mHeartFullText = TzxcUi.OutlinedText("HeartFull", root, "已满", 26, Color.white);
            TzxcUi.TopLeft(mHeartFullText.rectTransform, 342f, 52f, 100f, 60f);

            var coin = TzxcUi.Image("CoinIcon", root, "icon_coin", Color.white);
            TzxcUi.TopLeft(coin.rectTransform, 548f, 44f, 78f, 78f);
            mCoinText = TzxcUi.OutlinedText("CoinText", root, "1700", 42, Color.white);
            TzxcUi.TopLeft(mCoinText.rectTransform, 630f, 42f, 300f, 80f);

            var logo = TzxcUi.Image("Logo", root, "logo", Color.white);
            TzxcUi.Center(logo.rectTransform, 540f, 610f, 620f, 606f);

            // 分享/签到
            var share = MakeBadge(root, "ShareBadge", "icon_share_badge", "分享奖励", 96f, 1230f, ClaimShare);
            var daily = MakeBadge(root, "DailyBadge", "icon_daily_badge", "签到奖励", 834f, 1230f, ClaimDaily);
            share.SetActive(true);
            daily.SetActive(true);

            // 开始按钮
            var start = TzxcUi.Button("Start", root, "btn", TzxcUi.Green, OnStartClicked);
            TzxcUi.Center(start.image.rectTransform, 540f, 1420f, 560f, 200f);
            var startLabel = TzxcUi.OutlinedText("Label", start.transform, "开始游戏", 68, Color.white);
            TzxcUi.Center(startLabel.rectTransform, 280f, 78f, 460f, 100f);
            mStartSub = TzxcUi.OutlinedText("Sub", start.transform, "第 1 关", 40, new Color(1f, 0.97f, 0.85f));
            TzxcUi.Center(mStartSub.rectTransform, 280f, 148f, 460f, 60f);

            var select = TzxcUi.TextButton("Select", root, "选关", TzxcUi.Blue, 36, ShowLevelSelect);
            TzxcUi.Center(select.image.rectTransform, 540f, 1600f, 220f, 80f);

            // 底部 dock
            var dock = TzxcUi.Image("Dock", root, "dock_home", Color.white);
            TzxcUi.TopLeft(dock.rectTransform, 0f, 1720f, 1080f, 200f);

            var collect = MakeTab(root, "Collect", "tab_collect", "图鉴", 160f, 1780f, 96f, ShowLevelSelect);
            var homeTab = MakeTab(root, "Home", "tab_home", "主页", 470f, 1740f, 140f, null);
            var shop = MakeTab(root, "Shop", "tab_shop", "商店", 820f, 1780f, 96f, ShowShop);

            collect.SetActive(true);
            homeTab.SetActive(true);
            shop.SetActive(true);

            Refresh();
        }

        private GameObject MakeBadge(RectTransform root, string name, string sprite, string label, float x, float y,
            UnityEngine.Events.UnityAction onClick)
        {
            var button = TzxcUi.Button(name, root, sprite, Color.white, onClick);
            TzxcUi.TopLeft(button.image.rectTransform, x, y, 150f, 180f);
            var text = TzxcUi.OutlinedText("Label", button.transform, label, 26, Color.white);
            TzxcUi.Center(text.rectTransform, 75f, 162f, 190f, 50f);
            return button.gameObject;
        }

        private GameObject MakeTab(RectTransform root, string name, string sprite, string label, float x, float y,
            float size, UnityEngine.Events.UnityAction onClick)
        {
            var button = TzxcUi.Button(name, root, sprite, Color.white, onClick);
            TzxcUi.Center(button.image.rectTransform, x, y, size, size);
            var text = TzxcUi.OutlinedText("Label", button.transform, label, 24, Color.white);
            TzxcUi.Center(text.rectTransform, size * 0.5f, size - 8f, 140f, 40f);
            return button.gameObject;
        }

        private void Refresh()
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
                mHeartFullText.text = TzxcPlayerData.Hearts >= TzxcPlayerData.MaxHearts ? "已满" : "";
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
            if (mClaimedShare)
            {
                mEntry.Toast("今天已经领过分享奖励了");
                return;
            }

            mClaimedShare = true;
            TzxcPlayerData.AddCoins(100);
            mEntry.Toast("分享奖励 +100 金币");
            Refresh();
        }

        private void ClaimDaily()
        {
            if (mClaimedDaily)
            {
                mEntry.Toast("今天已经签过到了");
                return;
            }

            mClaimedDaily = true;
            TzxcPlayerData.AddCoins(100);
            mEntry.Toast("签到奖励 +100 金币");
            Refresh();
        }

        private RectTransform CreateOverlay()
        {
            CloseOverlay();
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
            TzxcUi.Center(panel.rectTransform, 540f, 960f, width, height);
            return panel.rectTransform;
        }

        private void CloseOverlay()
        {
            if (mOverlay != null)
            {
                Destroy(mOverlay);
                mOverlay = null;
            }
        }

        private void ShowSettings()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 700f, 560f);
            var title = TzxcUi.OutlinedText("Title", panel, "设置", 52, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 350f, 80f, 500f, 80f);

            var info = TzxcUi.Text("Info", panel, "进度自动保存\n体力失败扣 1 点，上限 5 点", 30, new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(info.rectTransform, 350f, 190f, 600f, 100f);

            var reset = TzxcUi.TextButton("Reset", panel, "重置进度", TzxcUi.Red, 32, () =>
            {
                TzxcPlayerData.ResetProgress();
                CloseOverlay();
                Refresh();
                mEntry.Toast("进度已重置");
            });
            TzxcUi.Center(reset.image.rectTransform, 350f, 360f, 280f, 84f);

            var close = TzxcUi.TextButton("Close", panel, "关闭", TzxcUi.Blue, 32, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 350f, 470f, 280f, 84f);
        }

        private void ShowShop()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 760f, 640f);
            var title = TzxcUi.OutlinedText("Title", panel, "商店", 52, TzxcUi.Dark);
            TzxcUi.Center(title.rectTransform, 380f, 80f, 500f, 80f);

            var coinText = TzxcUi.Text("Coins", panel, "当前金币：" + TzxcPlayerData.Coins, 32, new Color(0.45f, 0.32f, 0.22f));
            TzxcUi.Center(coinText.rectTransform, 380f, 160f, 600f, 60f);

            var heart = TzxcUi.TextButton("BuyHeart", panel, "体力 +1（300 金币）", TzxcUi.Green, 30, () =>
            {
                if (TzxcPlayerData.Hearts >= TzxcPlayerData.MaxHearts)
                {
                    mEntry.Toast("体力已经满了");
                    return;
                }

                if (!TzxcPlayerData.SpendCoins(300))
                {
                    mEntry.Toast("金币不够");
                    return;
                }

                TzxcPlayerData.AddHeart(1);
                coinText.text = "当前金币：" + TzxcPlayerData.Coins;
                Refresh();
                mEntry.Toast("体力 +1");
            });
            TzxcUi.Center(heart.image.rectTransform, 380f, 300f, 460f, 88f);

            var full = TzxcUi.TextButton("BuyFull", panel, "补满体力（800 金币）", TzxcUi.Orange, 30, () =>
            {
                if (TzxcPlayerData.Hearts >= TzxcPlayerData.MaxHearts)
                {
                    mEntry.Toast("体力已经满了");
                    return;
                }

                if (!TzxcPlayerData.SpendCoins(800))
                {
                    mEntry.Toast("金币不够");
                    return;
                }

                TzxcPlayerData.AddHeart(TzxcPlayerData.MaxHearts);
                coinText.text = "当前金币：" + TzxcPlayerData.Coins;
                Refresh();
                mEntry.Toast("体力已补满");
            });
            TzxcUi.Center(full.image.rectTransform, 380f, 410f, 460f, 88f);

            var close = TzxcUi.TextButton("Close", panel, "关闭", TzxcUi.Blue, 30, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 380f, 540f, 260f, 80f);
        }

        private void ShowLevelSelect()
        {
            var overlay = CreateOverlay();
            var panel = CreatePanel(overlay, 940f, 1450f);
            var title = TzxcUi.OutlinedText("Title", panel, "选择关卡", 48, TzxcUi.Dark);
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
                var item = TzxcUi.Image("Level" + level.Number, content, "land",
                    unlocked ? new Color(1f, 0.95f, 0.86f) : new Color(0.72f, 0.68f, 0.64f));
                item.raycastTarget = true;

                var button = item.gameObject.AddComponent<Button>();
                button.targetGraphic = item;
                button.transition = Selectable.Transition.None;
                var captured = level.Number;
                var canOpen = unlocked;
                button.onClick.AddListener(() =>
                {
                    if (!canOpen)
                    {
                        mEntry.Toast("还没解锁");
                        return;
                    }

                    CloseOverlay();
                    mEntry.StartLevel(captured);
                });

                var square = level.Width == level.Height;
                var thumb = TzxcLevelTexture.Get(level, palette);
                var raw = new GameObject("Thumb", typeof(RectTransform), typeof(RawImage));
                var rawRect = (RectTransform)raw.transform;
                rawRect.SetParent(item.transform, false);
                var image = raw.GetComponent<RawImage>();
                image.texture = thumb;
                image.raycastTarget = false;
                if (square)
                {
                    TzxcUi.Center(rawRect, 95f, 112f, 160f, 160f);
                }
                else
                {
                    TzxcUi.Center(rawRect, 95f, 112f, 160f, 218f);
                }

                var number = TzxcUi.OutlinedText("Number", item.transform, level.Number.ToString(), 30,
                    unlocked ? Color.white : new Color(0.9f, 0.9f, 0.9f));
                TzxcUi.Center(number.rectTransform, 95f, 232f, 160f, 44f);

                if (!unlocked)
                {
                    var mask = TzxcUi.Image("LockMask", item.transform, null, new Color(0.15f, 0.12f, 0.1f, 0.35f));
                    TzxcUi.Stretch(mask.rectTransform);
                    var lockLabel = TzxcUi.Text("LockLabel", item.transform, "未解锁", 24, Color.white);
                    TzxcUi.Center(lockLabel.rectTransform, 95f, 120f, 160f, 40f);
                }
            }
        }
    }
}
