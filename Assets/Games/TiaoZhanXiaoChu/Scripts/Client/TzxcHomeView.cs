//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-02
// Desc: 《挑战消除》主页：开始游戏、金币体力、选关、商店
//---

using TMPro;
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
        private TextMeshProUGUI mHeartText;
        private TextMeshProUGUI mStartSub;
        private readonly GameObject[] mTabSelects = new GameObject[3];
        private readonly Image[] mTabBackgrounds = new Image[3];
        private static readonly string[] TabIdle = { "tab_home", "tab_collect", "tab_shop" };
        private static readonly string[] TabActive = { "tab_home_on", "tab_collect_on", "tab_shop_on" };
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
            EnsureHubBack();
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

            var settings = TzxcUi.Button("Settings", top, "icon_settings", Color.white, null);
            TzxcUi.Center(settings.image.rectTransform, 103f, 163f, 111f, 111f);

            var logo = TzxcUi.Image("Logo", top, "logo", Color.white);
            TzxcUi.Center(logo.rectTransform, 540f, 740f, 734f, 718f);

            // 原版中心：分享 (114, 1308)，签到 (974, 1307)。底层贴底，高屏不用再加偏移。
            MakeBadge(bottom, "ShareBadge", "btn_share", 114f, 1308f);
            MakeBadge(bottom, "DailyBadge", "btn_daily", 974f, 1307f);

            var start = TzxcUi.Button("Start", bottom, "btn_start", Color.white, null);
            TzxcUi.Center(start.image.rectTransform, 540f, 1425f, 544f, 284f);
            // 文字区在「开始游戏」下面。心挂在按钮左上 (452, -61)，数字写在心里。
            var sub = TzxcUi.OutlinedText("Sub", start.transform, "第 1 关", 52, Color.white, TzxcUi.OutlineSub);
            TzxcUi.TopLeft(sub.rectTransform, 25f, 72f, 494f, 200f);

            var heart = TzxcUi.Image("HeartIcon", start.transform, "icon_heart", Color.white);
            TzxcUi.TopLeft(heart.rectTransform, 452f, -61f, 128f, 128f);
            var heartText = TzxcUi.OutlinedText("HeartText", heart.transform, "5", 44, Color.white);
            TzxcUi.TopLeft(heartText.rectTransform, 1f, 22f, 120f, 90f);

            var dock = TzxcUi.Image("Dock", bottom, "dock_home", Color.white);
            TzxcUi.Center(dock.rectTransform, 540f, 1817.5f, 2200f, 257f);

            MakeTab(bottom, "Collect", "tab_collect", "tab_collect_on", "图鉴", 180f, 1798f, 1,
                ShowGallery);
            MakeTab(bottom, "Home", "tab_home", "tab_home_on", "主页", 540f, 1798f, 0,
                () => SetActiveTab(0));
            MakeTab(bottom, "Shop", "tab_shop", "tab_shop_on", "商店", 900f, 1798f, 2, ShowShop);
            FitStage();
            EnsureHubBack();
        }

        /// <summary>
        /// 舞台按当前画布高度居中。宽固定 1080，高屏把多出来的高度留在舞台里。
        /// </summary>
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

        /// <summary>
        /// 主页右上角回总入口。预制里已经有这颗按钮就不再补。
        /// </summary>
        private void EnsureHubBack()
        {
            if (TzxcUi.FindNamed(transform, "BackHub") != null)
            {
                return;
            }

            var top = transform.Find("Stage/Top");
            if (top == null)
            {
                return;
            }

            var back = TzxcUi.Button("BackHub", top, "btn_back_home", Color.white, null);
            TzxcUi.Center(back.image.rectTransform, 977f, 163f, 128f, 128f);
        }

        /// <summary>
        /// 根节点铺满父画布。
        /// </summary>
        private void StretchRoot()
        {
            var full = (RectTransform)transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero;
            full.offsetMax = Vector2.zero;
            full.localScale = Vector3.one;
        }

        /// <summary>预制生成时把滚动底纹也一起存进去。</summary>
        public void BuildPatternForEditor()
        {
            EnsurePattern();
        }

        /// <summary>
        /// 底纹不齐就拆掉重铺，渐变在下、滚动纹在上。
        /// </summary>
        private void EnsurePattern()
        {
            var pattern = transform.Find("Pattern");
            var oldBackground = transform.Find("PatternBg");
            if (pattern != null && pattern.GetComponent<TzxcPatternScroller>() != null && oldBackground != null)
            {
                return;
            }

            DestroyPatternChild(pattern);
            DestroyPatternChild(oldBackground);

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

        /// <summary>
        /// 先关掉再拆，避免编辑器里拆到一半还画一帧。
        /// </summary>
        private static void DestroyPatternChild(Transform child)
        {
            if (child == null)
            {
                return;
            }

            child.gameObject.SetActive(false);
            if (Application.isPlaying)
            {
                Object.Destroy(child.gameObject);
            }
            else
            {
                Object.DestroyImmediate(child.gameObject);
            }
        }

        /// <summary>
        /// 把预制上的按钮和文字接到这一次打开的入口上。
        /// </summary>
        private void Bind()
        {
            mHeartText = FindText("HeartText");
            mStartSub = FindText("Sub");
            BindButton("ShareBadge", ClaimShare);
            BindButton("DailyBadge", ClaimDaily);
            BindButton("Start", OnStartClicked);
            BindButton("Settings", ShowSettings);
            BindButton("BackHub", MyGame.HubEntry.OpenHub);
            BindButton("Collect", ShowGallery);
            BindButton("Home", () => SetActiveTab(0));
            BindButton("Shop", ShowShop);
            BindTabSelect(0, "Home");
            BindTabSelect(1, "Collect");
            BindTabSelect(2, "Shop");
            SetActiveTab(0);
        }

        /// <summary>
        /// 按名字找文字。没有就返回空。
        /// </summary>
        private TextMeshProUGUI FindText(string name)
        {
            var found = TzxcUi.FindNamed(transform, name);
            return found != null ? found.GetComponent<TextMeshProUGUI>() : null;
        }

        /// <summary>
        /// 记下底栏这一页的选中图和底图，后面切换只改这两份。
        /// </summary>
        private void BindTabSelect(int index, string name)
        {
            var holder = transform.Find("Stage/Bottom/" + name);
            if (holder == null)
            {
                holder = TzxcUi.FindNamed(transform, name);
            }

            var select = holder != null ? holder.Find("select") : null;
            var bg = holder != null ? holder.Find("bg") : null;
            mTabSelects[index] = select != null ? select.gameObject : null;
            mTabBackgrounds[index] = bg != null ? bg.GetComponent<Image>() : null;
        }

        /// <summary>
        /// 按名字给按钮重绑点击，并播点击音。
        /// </summary>
        private void BindButton(string name, UnityEngine.Events.UnityAction action)
        {
            var found = TzxcUi.FindNamed(transform, name);
            TzxcUi.BindClick(found != null ? found.GetComponent<Button>() : null, action, true);
        }

        /// <summary>
        /// 搭分享或签到那颗角标按钮。点击在 Bind 里再接。
        /// </summary>
        private static void MakeBadge(RectTransform root, string name, string sprite, float x, float y)
        {
            var button = TzxcUi.Button(name, root, sprite, Color.white, null);
            TzxcUi.Center(button.image.rectTransform, x, y, 168f, 203f);
        }

        /// <summary>
        /// 搭底栏一页：底图、选中图和文字叠在同一个按钮上。
        /// </summary>
        private void MakeTab(RectTransform root, string name, string bg, string selected, string label,
            float x, float y, int tab, UnityEngine.Events.UnityAction action)
        {
            var holder = TzxcUi.Rect(name, root);
            TzxcUi.Center(holder, x, y, 360f, 326f);

            var bgImage = TzxcUi.Image("bg", holder, bg, Color.white);
            bgImage.raycastTarget = true;
            TzxcUi.Center(bgImage.rectTransform, 180f, 163f, 365f, 326f);

            var select = TzxcUi.Image("select", holder, selected, Color.white);
            TzxcUi.Center(select.rectTransform, 180f, 163f, 365f, 326f);

            var text = TzxcUi.OutlinedText("Label", holder, label, 34, Color.white);
            TzxcUi.TopLeft(text.rectTransform, 105f, 207f, 166f, 91f);

            var button = holder.gameObject.AddComponent<Button>();
            button.targetGraphic = bgImage;
            button.transition = Selectable.Transition.None;
            if (action != null)
            {
                button.onClick.AddListener(() =>
                {
                    TzxcAudio.PlayClick();
                    action();
                });
            }

            select.gameObject.SetActive(tab == 0);
            mTabSelects[tab] = select.gameObject;
            mTabBackgrounds[tab] = bgImage;
        }

        /// <summary>
        /// 只亮当前这一页的选中图，其余换回未选底图。
        /// </summary>
        private void SetActiveTab(int tab)
        {
            var names = new[] { "Home", "Collect", "Shop" };
            for (var i = 0; i < mTabSelects.Length; i++)
            {
                if (mTabSelects[i] == null || mTabBackgrounds[i] == null)
                {
                    var holder = transform.Find("Stage/Bottom/" + names[i]);
                    if (holder == null)
                    {
                        holder = TzxcUi.FindNamed(transform, names[i]);
                    }

                    var select = holder != null ? holder.Find("select") : null;
                    var bg = holder != null ? holder.Find("bg") : null;
                    mTabSelects[i] = select != null ? select.gameObject : null;
                    mTabBackgrounds[i] = bg != null ? bg.GetComponent<Image>() : null;
                }

                if (mTabSelects[i] != null)
                {
                    mTabSelects[i].SetActive(i == tab);
                }

                if (mTabBackgrounds[i] != null)
                {
                    mTabBackgrounds[i].sprite = TzxcUi.Sprite(i == tab ? TabActive[i] : TabIdle[i]);
                }
            }

        }

        /// <summary>
        /// 刷新体力数字和开始按钮上的关号。
        /// </summary>
        public void Refresh()
        {
            if (mHeartText != null)
            {
                mHeartText.text = TzxcPlayerData.Hearts.ToString();
            }

            if (mStartSub != null)
            {
                mStartSub.text = "第 " + mEntry.CurrentLevelNumber + " 关";
            }
        }

        /// <summary>编辑器预览商店。</summary>
        public void DebugShowShop()
        {
            ShowShop();
        }

        /// <summary>编辑器预览签到。</summary>
        public void DebugShowDaily()
        {
            ShowDaily();
        }

        /// <summary>编辑器预览图鉴。</summary>
        public void DebugShowGallery()
        {
            ShowGallery();
        }

        /// <summary>
        /// 从当前进度的那一关开始。
        /// </summary>
        private void OnStartClicked()
        {
            mEntry.StartLevel(mEntry.CurrentLevelNumber);
        }

        /// <summary>
        /// 领今天的分享金币。领过就提示，不再加。
        /// </summary>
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

        /// <summary>
        /// 打开签到面板，领取发生在面板里。
        /// </summary>
        private void ClaimDaily()
        {
            ShowDaily();
        }

        /// <summary>
        /// 先关掉上一张弹窗，再铺一层挡住主页的遮罩。
        /// </summary>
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

        /// <summary>
        /// 在遮罩正中放一张面板底图。
        /// </summary>
        private RectTransform CreatePanel(RectTransform overlay, float width, float height)
        {
            var panel = TzxcUi.Image("Panel", overlay, "panel", Color.white);
            panel.raycastTarget = true;
            TzxcUi.Center(panel.rectTransform, mCanvasW * 0.5f, mCanvasH * 0.5f, width, height);
            return panel.rectTransform;
        }

        /// <summary>
        /// 关掉当前弹窗，底栏回到主页。
        /// </summary>
        private void CloseOverlay()
        {
            if (mOverlay != null)
            {
                TzxcAudio.PlayPopupClose();
                Destroy(mOverlay);
                mOverlay = null;
            }

            SetActiveTab(0);
        }

        /// <summary>
        /// 设置：声音开关和重置进度。
        /// </summary>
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
                var label = sound.GetComponentInChildren<TextMeshProUGUI>();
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

        /// <summary>声音按钮上的开/关文案。</summary>
        private static string SoundCaption()
        {
            return TzxcPlayerData.Sound ? "声音：开" : "声音：关";
        }

        /// <summary>
        /// 商店。六张卡，买的是无人机、洗牌、吸尘器。
        /// </summary>
        private void ShowShop()
        {
            SetActiveTab(2);
            var overlay = CreateOverlay();
            SetActiveTab(2);
            var title = TzxcUi.OutlinedText("Title", overlay, "商店", 54, Color.white);
            TzxcUi.Center(title.rectTransform, 540f, 90f, 400f, 80f);

            var coinText = TzxcUi.OutlinedText("Coins", overlay, "金币 " + TzxcPlayerData.Coins, 36, Color.white);
            TzxcUi.Center(coinText.rectTransform, 540f, 170f, 500f, 60f);

            var close = TzxcUi.Button("Close", overlay, "icon_close", Color.white, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 980f, 100f, 80f, 85f);

            AddShopCard(overlay, coinText, 210f, 557f, "booster_drone", "无人机", 1, 720, 1, 0, 0, 0);
            AddShopCard(overlay, coinText, 540f, 557f, "booster_shuffle", "洗牌", 1, 1080, 0, 1, 0, 0);
            AddShopCard(overlay, coinText, 870f, 557f, "booster_vacuum", "吸尘器", 1, 1260, 0, 0, 1, 0);
            AddShopCard(overlay, coinText, 210f, 1172f, "booster_drone", "无人机", 2, 1280, 2, 0, 0, 0);
            AddShopCard(overlay, coinText, 540f, 1172f, "booster_shuffle", "洗牌", 2, 1920, 0, 2, 0, 0);
            AddShopCard(overlay, coinText, 870f, 1172f, "booster_vacuum", "吸尘器", 2, 2380, 0, 0, 2, 0);
            SetActiveTab(2);
        }

        /// <summary>
        /// 一张商品卡。金币不够不扣，买成后刷新金币数字。
        /// </summary>
        private void AddShopCard(RectTransform overlay, TextMeshProUGUI coinText, float x, float y, string icon,
            string label, int count, int price, int drones, int shuffles, int vacuums, int addSlots)
        {
            var card = TzxcUi.Image(label + count, overlay, "store_card", Color.white);
            card.raycastTarget = true;
            TzxcUi.Center(card.rectTransform, x, y, 317f, 595f);

            var iconImage = TzxcUi.Image("Icon", card.transform, icon, Color.white);
            TzxcUi.Center(iconImage.rectTransform, 158f, 268f, 190f, 190f);

            var countText = TzxcUi.OutlinedText("Count", card.transform, "x" + count, 40, Color.white);
            TzxcUi.TopLeft(countText.rectTransform, 32f, 308f, 241f, 80f);

            var priceButton = TzxcUi.Button("Price", card.transform, "btn_price", Color.white, null);
            TzxcUi.Center(priceButton.image.rectTransform, 159f, 481f, 264f, 124f);
            var priceText = TzxcUi.OutlinedText("Label", priceButton.transform, price.ToString(), 34, Color.white);
            TzxcUi.Center(priceText.rectTransform, 132f, 62f, 200f, 60f);

            var capturedPrice = price;
            var capturedDrones = drones;
            var capturedShuffles = shuffles;
            var capturedVacuums = vacuums;
            var capturedAddSlots = addSlots;
            priceButton.onClick.AddListener(() =>
            {
                TzxcAudio.PlayClick();
                if (!TzxcPlayerData.SpendCoins(capturedPrice))
                {
                    mEntry.Toast("金币不够");
                    return;
                }

                TzxcPlayerData.AddItems(capturedDrones, capturedShuffles, capturedVacuums, capturedAddSlots);
                TzxcAudio.PlayShop();
                coinText.text = "金币 " + TzxcPlayerData.Coins;
                Refresh();
                mEntry.Toast("购买成功");
            });
        }

        /// <summary>
        /// 用一行文字按钮买道具。金币不够不扣。
        /// </summary>
        private void AddShopButton(RectTransform panel, TextMeshProUGUI coinText, string caption, float y, int price,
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

        /// <summary>
        /// 图鉴。通关的显示缩略图，解锁未通的可以开打，没解锁的点了只提示。
        /// </summary>
        private void ShowGallery()
        {
            SetActiveTab(1);
            var overlay = CreateOverlay();
            SetActiveTab(1);
            var panel = TzxcUi.Image("Panel", overlay, "collect_panel", Color.white);
            panel.raycastTarget = true;
            TzxcUi.Center(panel.rectTransform, 540f, 805f, 901f, 1243f);

            var close = TzxcUi.Button("Close", overlay, "icon_close", Color.white, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 930f, 320f, 101f, 108f);

            var scrollRoot = TzxcUi.Rect("Scroll", panel.transform);
            TzxcUi.TopLeft(scrollRoot, 50f, 310f, 800f, 840f);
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

            SetActiveTab(1);
        }

        /// <summary>
        /// 七天签到。今天领过显示已领，否则点领取后重开这一页。
        /// </summary>
        private void ShowDaily()
        {
            var overlay = CreateOverlay();
            var panel = TzxcUi.Image("DailyPanel", overlay, "daily_panel", Color.white);
            panel.raycastTarget = true;
            TzxcUi.Center(panel.rectTransform, 540f, 1059f, 972f, 1519f);

            var close = TzxcUi.Button("Close", panel.transform, "icon_close", Color.white, CloseOverlay);
            TzxcUi.Center(close.image.rectTransform, 912f, 109f, 101f, 108f);

            var current = TzxcPlayerData.DailyIndex;
            AddDailyCard(panel.transform, 0, 203f, 357f, 257f, 289f, "icon_coin", "x100", current > 0);
            AddDailyCard(panel.transform, 1, 483f, 357f, 257f, 289f, "icon_coin", "x200", current > 1);
            AddDailyCard(panel.transform, 2, 763f, 357f, 257f, 289f, "booster_shuffle", "x1", current > 2);
            AddDailyCard(panel.transform, 3, 203f, 660f, 257f, 289f, "booster_drone", "x1", current > 3);
            AddDailyCard(panel.transform, 4, 483f, 660f, 257f, 289f, "icon_coin", "x150", current > 4);
            AddDailyCard(panel.transform, 5, 763f, 660f, 257f, 289f, "icon_coin", "x200", current > 5);
            AddDailyCard(panel.transform, 6, 483f, 989f, 817f, 290f, "booster_vacuum", "x1", current > 6);

            if (TzxcPlayerData.DailyClaimedToday)
            {
                var got = TzxcUi.Image("Got", panel.transform, "btn_got", Color.white);
                TzxcUi.Center(got.rectTransform, 486f, 1327f, 547f, 186f);
            }
            else
            {
                var claim = TzxcUi.Button("Claim", panel.transform, "btn_claim", Color.white, null);
                TzxcUi.Center(claim.image.rectTransform, 486f, 1327f, 547f, 186f);
                claim.onClick.AddListener(() =>
                {
                    TzxcAudio.PlayClick();
                    if (!TzxcPlayerData.TryClaimDaily(out var message))
                    {
                        mEntry.Toast(message);
                        return;
                    }

                    TzxcAudio.PlayCoin();
                    mEntry.Toast(message);
                    Refresh();
                    CloseOverlay();
                    ShowDaily();
                });
            }
        }

        /// <summary>
        /// 一天的奖励卡。第七天是宽卡，并多一个加槽。已领过的盖上勾。
        /// </summary>
        private static void AddDailyCard(Transform parent, int index, float x, float y, float width, float height,
            string icon, string reward, bool claimed)
        {
            var card = TzxcUi.Image("Day" + (index + 1), parent,
                index == 6 ? "daily_card7" : "daily_card", Color.white);
            TzxcUi.Center(card.rectTransform, x, y, width, height);

            var iconImage = TzxcUi.Image("Icon", card.transform, icon, Color.white);
            TzxcUi.Center(iconImage.rectTransform, index == 6 ? 329f : 129f, index == 6 ? 171f : 170f, 150f, 150f);
            var rewardText = TzxcUi.OutlinedText("Reward", card.transform, reward, 34, Color.white);
            TzxcUi.Center(rewardText.rectTransform, index == 6 ? 360f : 159f, index == 6 ? 238f : 242f, 200f, 50f);
            var dayText = TzxcUi.OutlinedText("Day", card.transform, "第" + (index + 1) + "天", 28, Color.white);
            TzxcUi.Center(dayText.rectTransform, index == 6 ? 408f : 131f, 42f, 190f, 50f);

            if (index == 6)
            {
                var second = TzxcUi.Image("Icon2", card.transform, "booster_addslot", Color.white);
                TzxcUi.Center(second.rectTransform, 489f, 171f, 150f, 150f);
                var secondText = TzxcUi.OutlinedText("Reward2", card.transform, "x1", 34, Color.white);
                TzxcUi.Center(secondText.rectTransform, 520f, 238f, 200f, 50f);
            }

            if (claimed)
            {
                var tick = TzxcUi.Image("Tick", card.transform, "daily_tick", Color.white);
                TzxcUi.Center(tick.rectTransform, width * 0.5f, height * 0.55f, 89f, 69f);
            }
        }

        /// <summary>
        /// 看一关已经通关的图，也可以从这里再玩一次。
        /// </summary>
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
