//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 小地牢局内。格子建一次，每回合只改颜色和图；背包关掉就销毁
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
        private static readonly Color GlyphDim = new Color(0.45f, 0.45f, 0.45f, 1f);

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

        private const float Stride = 40f;

        private RogueEntry mEntry;
        private Image[] mCells;
        private Image[] mGlyphs;
        private Text[] mMarks;
        private Text mStatus;
        private Text mLog;
        private GameObject mBag;
        private bool mBagOpen;

        /// <summary>入口已经有一局之后调用。</summary>
        public void Init(RogueEntry entry)
        {
            RogueArt.Load();
            mEntry = entry;
            var root = (RectTransform)transform;
            Stretch(root);
            mStatus = MakeLabel(root, 32);
            Place(mStatus.rectTransform, 0f, 485f, 1400f, 40f);
            mLog = MakeLabel(root, 28);
            mLog.color = new Color(0.95f, 0.82f, 0.55f);
            Place(mLog.rectTransform, 0f, 440f, 1400f, 36f);

            var board = new GameObject("Board", typeof(RectTransform));
            board.transform.SetParent(root, false);
            var boardRect = (RectTransform)board.transform;
            Place(boardRect, 0f, 0f, RogueMap.Width * Stride, RogueMap.Height * Stride);
            var count = RogueMap.CellCount;
            mCells = new Image[count];
            mGlyphs = new Image[count];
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
                var glyph = MakeImage(image.transform, Color.white);
                glyph.raycastTarget = false;
                glyph.preserveAspect = true;
                glyph.enabled = false;
                Stretch(glyph.rectTransform);
                mCells[i] = image;
                mGlyphs[i] = glyph;
                mMarks[i] = mark;
            }

            MakeAction(root, "等待", -640f, () => Act(entry.Game.Wait));
            MakeAction(root, "拾取", -320f, () => Act(entry.Game.Pickup));
            MakeAction(root, "背包", 0f, ToggleBag);
            MakeAction(root, "下楼", 320f, () => Act(entry.Game.Descend));
            MakeAction(root, "主页", 640f, entry.ShowHome);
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
            Place(panel.rectTransform, 0f, 0f, 980f, 860f);
            var title = MakeLabel(mBag.transform, 36);
            title.text = "背包";
            Place(title.rectTransform, 0f, 380f, 700f, 48f);
            var count = game.BagCount;
            if (count == 0)
            {
                var empty = MakeLabel(mBag.transform, 32);
                empty.text = "空的";
                Place(empty.rectTransform, 0f, 40f, 700f, 48f);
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
                Place(button.image.rectTransform, 0f, 300f - i * 68f, 720f, 60f);
            }

            var close = MakeButton(mBag.transform, "关闭", ButtonColor, CloseBag);
            Place(close.image.rectTransform, 0f, -370f, 240f, 64f);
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
                    Paint(game, map, x, y, mCells[cell], mGlyphs[cell], mMarks[cell]);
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

        private static void Paint(RogueGame game, RogueMap map, int x, int y, Image image, Image glyph, Text mark)
        {
            mark.text = "";
            mark.color = Color.white;
            glyph.enabled = false;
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
                if (!floor)
                {
                    Show(glyph, RogueArt.Wall, GlyphDim);
                    return;
                }

                if (x == map.DownX && y == map.DownY && !Show(glyph, RogueArt.Stair, GlyphDim))
                {
                    image.color = Stair;
                    mark.text = "梯";
                }

                return;
            }

            image.color = floor ? Floor : Wall;
            if (!floor)
            {
                Show(glyph, RogueArt.Wall, Color.white);
                return;
            }

            if (x == game.X && y == game.Y)
            {
                if (!Show(glyph, RogueArt.Player, Color.white))
                {
                    image.color = Player;
                    mark.text = "你";
                }

                return;
            }

            var monster = map.MonsterOn(x, y);
            if (monster >= 0)
            {
                var kind = map.MonsterAt(monster).Kind;
                if (!Show(glyph, RogueArt.Monster(kind), Color.white))
                {
                    image.color = kind < MonsterColors.Length ? MonsterColors[kind] : Floor;
                    mark.text = kind < MonsterGlyph.Length ? MonsterGlyph[kind] : "";
                }

                return;
            }

            var item = map.ItemOn(x, y);
            if (item >= 0)
            {
                if (!Show(glyph, RogueArt.Item(map.ItemAt(item).Kind), Color.white))
                {
                    image.color = Item;
                    mark.text = "物";
                }

                return;
            }

            if ((x == map.UpX && y == map.UpY) || (x == map.DownX && y == map.DownY))
            {
                if (!Show(glyph, RogueArt.Stair, Color.white))
                {
                    image.color = Stair;
                    mark.text = "梯";
                }
            }
        }

        private static bool Show(Image glyph, Sprite sprite, Color tint)
        {
            if (sprite == null)
            {
                return false;
            }

            glyph.sprite = sprite;
            glyph.color = tint;
            glyph.enabled = true;
            return true;
        }

        private void MakeAction(Transform parent, string title, float x, UnityEngine.Events.UnityAction click)
        {
            var button = MakeButton(parent, title, ButtonColor, click);
            Place(button.image.rectTransform, x, -475f, 240f, 72f);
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
