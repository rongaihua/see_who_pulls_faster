//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢局内。格子建一次，每回合只改颜色；背包关掉就销毁
//---

using LittleRogue.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LittleRogue.Client
{

    /// <summary>
    /// 一局的地图和按钮。地图格子跟着这个界面，局面留在入口上。
    /// </summary>
    public sealed class RoguePlayView : MonoBehaviour
    {

        private static readonly Color Unseen = new Color(0.05f, 0.05f, 0.06f);
        private static readonly Color SeenWall = new Color(0.16f, 0.15f, 0.14f);
        private static readonly Color SeenFloor = new Color(0.28f, 0.24f, 0.20f);
        private static readonly Color Wall = new Color(0.24f, 0.22f, 0.20f);
        private static readonly Color Floor = new Color(0.62f, 0.52f, 0.36f);
        private static readonly Color Player = new Color(0.95f, 0.82f, 0.28f);
        private static readonly Color Stair = new Color(0.36f, 0.66f, 0.40f);
        private static readonly Color Item = new Color(0.30f, 0.58f, 0.82f);
        private static readonly Color ButtonColor = new Color(0.22f, 0.20f, 0.18f);

        private static readonly Color[] MonsterColors =
        {
            Color.white,
            new Color(0.72f, 0.62f, 0.48f),
            new Color(0.55f, 0.45f, 0.70f),
            new Color(0.40f, 0.70f, 0.32f),
            new Color(0.82f, 0.82f, 0.78f),
            new Color(0.55f, 0.28f, 0.62f),
            new Color(0.62f, 0.36f, 0.24f),
            new Color(0.48f, 0.55f, 0.28f),
            new Color(0.75f, 0.22f, 0.18f),
        };

        private static readonly string[] MonsterGlyph = { "", "鼠", "蝠", "哥", "骷", "蛛", "兽", "魔", "龙" };

        private const float Stride = 34f;

        private RogueEntry mEntry;
        private Image[] mCells;
        private Text[] mMarks;
        private Text mStatus;
        private Text mLog;
        private GameObject mBag;
        private bool mBagOpen;

        /// <summary>入口已经有一局之后调用。</summary>
        public void Init(RogueEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;
            Stretch(root);
            mStatus = MakeLabel(root, 32);
            Place(mStatus.rectTransform, 0f, 860f, 1000f, 48f);
            mLog = MakeLabel(root, 28);
            mLog.color = new Color(0.95f, 0.82f, 0.55f);
            Place(mLog.rectTransform, 0f, 800f, 1000f, 44f);

            var board = new GameObject("Board", typeof(RectTransform));
            board.transform.SetParent(root, false);
            var boardRect = (RectTransform)board.transform;
            Place(boardRect, 0f, 80f, RogueMap.Width * Stride, RogueMap.Height * Stride);
            var count = RogueMap.CellCount;
            mCells = new Image[count];
            mMarks = new Text[count];
            var originX = (RogueMap.Width - 1) * 0.5f;
            var originY = (RogueMap.Height - 1) * 0.5f;
            for (var i = 0; i < count; i++)
            {
                var x = i % RogueMap.Width;
                var y = i / RogueMap.Width;
                var image = MakeImage(board.transform, Unseen);
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(Stride - 2f, Stride - 2f);
                rect.anchoredPosition = new Vector2((x - originX) * Stride, (originY - y) * Stride);
                var button = image.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                var captured = i;
                button.onClick.AddListener(() => OnCell(captured));
                var mark = MakeLabel(image.transform, 18);
                mark.raycastTarget = false;
                Stretch(mark.rectTransform);
                mCells[i] = image;
                mMarks[i] = mark;
            }

            MakeAction(root, "等待", -380f, () => Act(entry.Game.Wait));
            MakeAction(root, "拾取", -190f, () => Act(entry.Game.Pickup));
            MakeAction(root, "背包", 0f, ToggleBag);
            MakeAction(root, "下楼", 190f, () => Act(entry.Game.Descend));
            MakeAction(root, "主页", 380f, entry.ShowHome);
            Refresh();
        }

        private void OnCell(int index)
        {
            var game = mEntry.Game;
            if (game == null || game.Dead || game.Won || mBagOpen)
            {
                return;
            }

            var x = index % RogueMap.Width;
            var y = index / RogueMap.Width;
            var dx = x - game.X;
            var dy = y - game.Y;
            if (dx == 0 && dy == 0)
            {
                Act(game.Wait);
                return;
            }

            if (game.TryMove(dx, dy))
            {
                AfterAct();
            }
        }

        private void Act(System.Func<bool> action)
        {
            var game = mEntry.Game;
            if (game == null || game.Dead || game.Won)
            {
                return;
            }

            if (action())
            {
                AfterAct();
            }
            else
            {
                Refresh();
            }
        }

        private void AfterAct()
        {
            CloseBag();
            mEntry.Notify();
            Refresh();
        }

        private void ToggleBag()
        {
            if (mBagOpen)
            {
                CloseBag();
                return;
            }

            var game = mEntry.Game;
            if (game == null || game.Dead || game.Won)
            {
                return;
            }

            mBagOpen = true;
            mBag = new GameObject("Bag", typeof(RectTransform), typeof(Image));
            mBag.transform.SetParent(transform, false);
            var panel = mBag.GetComponent<Image>();
            panel.sprite = mEntry.Sprite;
            panel.color = new Color(0.10f, 0.09f, 0.08f, 0.94f);
            Place(panel.rectTransform, 0f, 40f, 860f, 980f);
            var title = MakeLabel(mBag.transform, 36);
            title.text = "背包";
            Place(title.rectTransform, 0f, 420f, 700f, 60f);
            var count = game.BagCount;
            if (count == 0)
            {
                var empty = MakeLabel(mBag.transform, 32);
                empty.text = "空的";
                Place(empty.rectTransform, 0f, 80f, 700f, 50f);
            }

            for (var i = 0; i < count; i++)
            {
                var index = i;
                var kind = game.BagKind(i);
                var button = MakeButton(mBag.transform, RogueCatalog.ItemName(kind), ButtonColor, () =>
                {
                    if (mEntry.Game != null && mEntry.Game.Use(index))
                    {
                        AfterAct();
                    }
                });
                Place(button.image.rectTransform, 0f, 300f - i * 88f, 640f, 76f);
            }

            var close = MakeButton(mBag.transform, "关闭", ButtonColor, CloseBag);
            Place(close.image.rectTransform, 0f, -420f, 280f, 76f);
        }

        private void CloseBag()
        {
            mBagOpen = false;
            if (mBag != null)
            {
                Destroy(mBag);
                mBag = null;
            }
        }

        private void Refresh()
        {
            var game = mEntry.Game;
            if (game == null)
            {
                return;
            }

            var map = game.Map;
            for (var y = 0; y < RogueMap.Height; y++)
            {
                for (var x = 0; x < RogueMap.Width; x++)
                {
                    var cell = y * RogueMap.Width + x;
                    Paint(game, map, x, y, mCells[cell], mMarks[cell]);
                }
            }

            var weapon = RogueCatalog.ItemName(game.Weapon);
            var armor = RogueCatalog.ItemName(game.Armor);
            if (weapon.Length == 0)
            {
                weapon = "无";
            }

            if (armor.Length == 0)
            {
                armor = "无";
            }

            mStatus.text = "第 " + (game.FloorIndex + 1) + "/" + RogueCatalog.Floors + " 层  生命 " + game.Hp + "/" +
                           game.MaxHp + "  攻 " + game.Attack + "  防 " + game.Defense;
            mLog.text = game.Won ? "你走出了地牢" : game.Dead ? "你死了，回到主页再来" : game.Log;
        }

        private static void Paint(RogueGame game, RogueMap map, int x, int y, Image image, Text mark)
        {
            mark.text = "";
            mark.color = Color.white;
            if (!map.Seen(x, y))
            {
                image.color = Unseen;
                return;
            }

            var visible = map.InView(x, y);
            var floor = map.IsFloor(x, y);
            if (!visible)
            {
                image.color = floor ? SeenFloor : SeenWall;
                if (floor && x == map.DownX && y == map.DownY)
                {
                    image.color = Stair;
                    mark.text = "梯";
                }

                return;
            }

            image.color = floor ? Floor : Wall;
            if (!floor)
            {
                return;
            }

            if (x == game.X && y == game.Y)
            {
                image.color = Player;
                mark.text = "你";
                return;
            }

            var monster = map.MonsterOn(x, y);
            if (monster >= 0)
            {
                var kind = map.MonsterAt(monster).Kind;
                image.color = kind < MonsterColors.Length ? MonsterColors[kind] : Floor;
                mark.text = kind < MonsterGlyph.Length ? MonsterGlyph[kind] : "";
                return;
            }

            if (map.ItemOn(x, y) >= 0)
            {
                image.color = Item;
                mark.text = "物";
                return;
            }

            if ((x == map.UpX && y == map.UpY) || (x == map.DownX && y == map.DownY))
            {
                image.color = Stair;
                mark.text = "梯";
            }
        }

        private void MakeAction(Transform parent, string title, float x, UnityEngine.Events.UnityAction click)
        {
            var button = MakeButton(parent, title, ButtonColor, click);
            Place(button.image.rectTransform, x, -820f, 176f, 88f);
        }

        private Button MakeButton(Transform parent, string title, Color color, UnityEngine.Events.UnityAction click)
        {
            var image = MakeImage(parent, color);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(click);
            var label = MakeLabel(image.transform, 30);
            label.text = title;
            label.color = Color.white;
            label.raycastTarget = false;
            Stretch(label.rectTransform);
            return button;
        }

        private Image MakeImage(Transform parent, Color color)
        {
            var go = new GameObject("Cell", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = mEntry.Sprite;
            image.color = color;
            return image;
        }

        private Text MakeLabel(Transform parent, int size)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = mEntry.Font;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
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
