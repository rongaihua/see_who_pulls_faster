//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-11
// Desc: 经营局内。贴图读一次，拖动平移，滚轮或双指缩放
//---

using Town.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Town.Client
{

    /// <summary>点一格，再选要盖的建筑。人按入口的那一步走。</summary>
    public sealed class TownPlayView : MonoBehaviour
    {

        private const float Hw = 30f;
        private const float Hh = 15f;
        private const float BoardX = -300f;
        private const float BoardY = 70f;
        private const float ZoomMin = 0.55f;
        private const float ZoomMax = 2.5f;

        private static readonly Color[] GroundColors =
        {
            new Color(0.36f, 0.55f, 0.28f),
            new Color(0.20f, 0.45f, 0.68f),
            new Color(0.16f, 0.38f, 0.18f),
            new Color(0.45f, 0.43f, 0.40f),
            new Color(0.72f, 0.62f, 0.34f),
            new Color(0.28f, 0.62f, 0.58f)
        };

        private static readonly Color[] KindColors =
        {
            new Color(0f, 0f, 0f, 0f),
            new Color(0.55f, 0.46f, 0.30f),
            new Color(0.75f, 0.38f, 0.28f),
            new Color(0.78f, 0.70f, 0.26f),
            new Color(0.32f, 0.62f, 0.82f),
            new Color(0.78f, 0.42f, 0.52f),
            new Color(0.55f, 0.34f, 0.22f),
            new Color(0.28f, 0.70f, 0.40f),
            new Color(0.62f, 0.48f, 0.26f),
            new Color(0.48f, 0.40f, 0.62f),
            new Color(0.42f, 0.28f, 0.16f),
            new Color(0.62f, 0.42f, 0.28f),
            new Color(0.28f, 0.42f, 0.55f),
            new Color(0.82f, 0.84f, 0.86f),
            new Color(0.72f, 0.62f, 0.28f),
            new Color(0.35f, 0.48f, 0.72f),
            new Color(0.72f, 0.32f, 0.48f)
        };

        private static readonly Color ButtonColor = new Color(0.18f, 0.28f, 0.24f);
        private static readonly Color PersonColor = new Color(0.98f, 0.92f, 0.55f);

        private TownEntry mEntry;
        private int mEpoch;
        private TownGame mGame;
        private RectTransform mBoard;
        private float mZoom = 1f;
        private float mPinchDist;
        private Image[] mCells;
        private Image[] mMarks;
        private Image[] mPeople;
        private Text mMonth;
        private Text mGold;
        private Text mFood;
        private Text mPeopleText;
        private Text mStock;
        private Text mTrade;
        private Text mStatus;
        private int mSelected = -1;
        private int mShownMonth = -1;
        private int mShownGold = int.MinValue;
        private int mShownFood = int.MinValue;
        private int mShownWater = int.MinValue;
        private int mShownPeople = int.MinValue;
        private int mShownGoods = int.MinValue;
        private int mShownTimber = int.MinValue;
        private int mShownClay = int.MinValue;
        private int mShownTrade = int.MinValue;
        private int mShownEmployed = int.MinValue;
        private int mShownLevel = int.MinValue;
        private int mShownPhase = -1;
        private float mAcc;

        /// <summary>按这一局把地块和按钮搭出来。</summary>
        public void Init(TownEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            mGame = entry.Game;
            var root = transform;
            TownUi.Stretch((RectTransform)root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var map = mGame != null ? mGame.Map : null;
            var ground = TownUi.Block(root, sprite, new Color(0.12f, 0.16f, 0.14f));
            TownUi.Stretch(ground.rectTransform);

            TownArt.Load();
            var board = new GameObject("Board", typeof(RectTransform));
            board.transform.SetParent(root, false);
            mBoard = (RectTransform)board.transform;
            TownUi.Place(mBoard, BoardX, BoardY, 10f, 10f);
            mZoom = 1f;
            mBoard.localScale = Vector3.one;

            var hit = TownUi.Block(board.transform, sprite, new Color(0f, 0f, 0f, 0f));
            hit.raycastTarget = true;
            TownUi.Place(hit.rectTransform, 0f, 0f, 1200f, 760f);
            var boardClick = hit.gameObject.AddComponent<TownBoard>();
            boardClick.View = this;
            boardClick.Board = mBoard;

            mCells = new Image[TownGame.CellCount];
            mMarks = new Image[TownGame.CellCount];
            for (var sum = 0; sum < TownGame.Width + TownGame.Height - 1; sum++)
            {
                for (var col = 0; col <= sum; col++)
                {
                    var row = sum - col;
                    if (col >= TownGame.Width || row >= TownGame.Height)
                    {
                        continue;
                    }

                    var cell = row * TownGame.Width + col;
                    var image = TownUi.Block(board.transform, entry.Diamond, Color.white);
                    TownUi.Place(image.rectTransform, CellX(col, row), CellY(col, row), Hw * 2f, Hh * 2f);
                    mCells[cell] = image;
                    var mark = TownUi.Block(board.transform, sprite, Color.white);
                    mark.gameObject.SetActive(false);
                    mMarks[cell] = mark;
                }
            }

            mPeople = new Image[mGame != null ? mGame.PersonSlots : 0];
            for (var i = 0; i < mPeople.Length; i++)
            {
                var dot = TownUi.Block(board.transform, sprite, PersonColor);
                TownUi.Place(dot.rectTransform, 0f, 0f, 14f, 14f);
                dot.gameObject.SetActive(false);
                mPeople[i] = dot;
            }

            var name = map != null ? map.Name : "经营";
            var title = TownUi.Label(root, font, name, 40);
            TownUi.Place(title.rectTransform, 680f, 470f, 420f, 56f);
            var goal = map != null ? map.GoalLine() : string.Empty;
            var goalLabel = TownUi.Label(root, font, goal, 24);
            goalLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            TownUi.Place(goalLabel.rectTransform, 700f, 390f, 500f, 80f);
            mMonth = TownUi.Label(root, font, string.Empty, 30);
            TownUi.Place(mMonth.rectTransform, 700f, 300f, 460f, 44f);
            mGold = TownUi.Label(root, font, string.Empty, 30);
            TownUi.Place(mGold.rectTransform, 700f, 250f, 460f, 44f);
            mFood = TownUi.Label(root, font, string.Empty, 28);
            TownUi.Place(mFood.rectTransform, 700f, 200f, 460f, 40f);
            mPeopleText = TownUi.Label(root, font, string.Empty, 28);
            TownUi.Place(mPeopleText.rectTransform, 700f, 155f, 460f, 40f);
            mStock = TownUi.Label(root, font, string.Empty, 28);
            TownUi.Place(mStock.rectTransform, 700f, 110f, 460f, 40f);
            mTrade = TownUi.Label(root, font, string.Empty, 28);
            TownUi.Place(mTrade.rectTransform, 700f, 65f, 460f, 40f);
            mStatus = TownUi.Label(root, font, "点一格，再选建筑。人先上班，再去市场。拖动平移，滚轮或双指缩放。", 24);
            mStatus.horizontalOverflow = HorizontalWrapMode.Wrap;
            TownUi.Place(mStatus.rectTransform, 700f, -10f, 500f, 80f);

            var kinds = new[]
            {
                TownCatalog.KindRoad, TownCatalog.KindHouse, TownCatalog.KindFarm, TownCatalog.KindWell,
                TownCatalog.KindMarket, TownCatalog.KindMill, TownCatalog.KindPark, TownCatalog.KindBarn,
                TownCatalog.KindWarehouse, TownCatalog.KindTimber, TownCatalog.KindClay, TownCatalog.KindDock,
                TownCatalog.KindClinic, TownCatalog.KindTemple, TownCatalog.KindSchool, TownCatalog.KindTheater
            };
            for (var i = 0; i < kinds.Length; i++)
            {
                var kind = kinds[i];
                var color = KindColors[kind];
                var button = TownUi.Button(root, sprite, font,
                    TownCatalog.KindName(kind) + " " + TownCatalog.Cost(kind), 22, color, () => Build(kind));
                var col = i % 8;
                var row = i / 8;
                TownUi.Place(button.image.rectTransform, -860f + col * 168f, -400f - row * 82f, 160f, 74f);
            }

            var sell = TownUi.Button(root, sprite, font, "卖掉", 28, ButtonColor, Sell);
            TownUi.Place(sell.image.rectTransform, 560f, -120f, 180f, 70f);
            var home = TownUi.Button(root, sprite, font, "主页", 28, ButtonColor, entry.ShowHome);
            TownUi.Place(home.image.rectTransform, 820f, -120f, 180f, 70f);
            Paint();
            Note(true);
        }

        /// <summary>按菱形反算点中的格子。</summary>
        public void Pick(Vector2 local)
        {
            var a = (local.x + 60f) / Hw;
            var b = -(local.y - 165f) / Hh;
            var col = (int)Mathf.Floor((a + b) * 0.5f + 0.5f);
            var row = (int)Mathf.Floor((b - a) * 0.5f + 0.5f);
            if (col < 0 || row < 0 || col >= TownGame.Width || row >= TownGame.Height)
            {
                return;
            }

            Select(row * TownGame.Width + col);
        }

        /// <summary>点中这一格。</summary>
        public void Select(int cell)
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mGame == null)
            {
                return;
            }

            mSelected = cell;
            Paint();
            var kind = mGame.KindAt(cell);
            if (kind == TownCatalog.KindNone)
            {
                mStatus.text = GroundName(mGame.Map, cell) + "。选下面的建筑盖上。";
            }
            else if (kind == TownCatalog.KindHouse)
            {
                var level = mGame.LevelAt(cell);
                mStatus.text = "住房 · " + TownCatalog.LevelName(level) + "，" + TownCatalog.HeadsOf(level) +
                               " 人。可以卖掉，退回一半。";
            }
            else
            {
                mStatus.text = TownCatalog.KindName(kind) + "。可以卖掉，退回一半。";
            }
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mEntry.Game == null)
            {
                return;
            }

            var game = mEntry.Game;
            if (game.Phase == TownGame.PhasePlay)
            {
                mAcc += Time.deltaTime;
                if (mAcc > TownCatalog.StepDt)
                {
                    mAcc = TownCatalog.StepDt;
                }

                var steps = 0;
                while (mAcc >= TownCatalog.StepDt && steps < 4)
                {
                    mEntry.Step();
                    mAcc -= TownCatalog.StepDt;
                    steps++;
                    if (mEntry.Game == null || mEntry.Game.Phase != TownGame.PhasePlay)
                    {
                        break;
                    }
                }
            }

            if (mEntry.Game == null)
            {
                return;
            }

            MovePeople();
            Note(false);
            Pinch();
        }

        private void Build(int kind)
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mGame == null || mSelected < 0)
            {
                if (mStatus != null)
                {
                    mStatus.text = "先点一格空地。";
                }

                return;
            }

            var code = mGame.CanPlace(kind, mSelected);
            if (code != TownGame.CanOk)
            {
                mStatus.text = Why(code);
                return;
            }

            if (!mEntry.Place(mSelected, kind))
            {
                return;
            }

            Paint();
            mStatus.text = "盖了" + TownCatalog.KindName(kind) + "。";
        }

        private void Sell()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mGame == null || mSelected < 0)
            {
                return;
            }

            if (mGame.KindAt(mSelected) == TownCatalog.KindNone)
            {
                mStatus.text = "这格是空的。";
                return;
            }

            if (!mEntry.Sell(mSelected))
            {
                return;
            }

            Paint();
            mStatus.text = "卖掉了。";
        }

        private void Paint()
        {
            if (mGame == null || mCells == null)
            {
                return;
            }

            var map = mGame.Map;
            var diamond = mEntry != null ? mEntry.Diamond : null;
            for (var i = 0; i < mCells.Length; i++)
            {
                var kind = mGame.KindAt(i);
                var ground = map != null ? map.GroundAt(i) : TownCatalog.GroundGrass;
                var tile = diamond;
                var color = GroundColor(map, i);
                var textured = false;
                Sprite markSprite = null;
                var tree = false;
                if (kind == TownCatalog.KindRoad)
                {
                    if (TownArt.Road != null)
                    {
                        tile = TownArt.Road;
                        color = Color.white;
                        textured = true;
                    }
                    else
                    {
                        color = KindColors[kind];
                    }
                }
                else
                {
                    var groundSprite = TownArt.ForGround(ground);
                    if (groundSprite != null)
                    {
                        tile = groundSprite;
                        color = Color.white;
                        textured = true;
                    }

                    if (kind != TownCatalog.KindNone)
                    {
                        markSprite = TownArt.ForKind(kind);
                        if (markSprite == null)
                        {
                            tile = diamond;
                            color = KindColors[kind];
                            textured = false;
                        }
                    }
                    else if (ground == TownCatalog.GroundForest)
                    {
                        markSprite = TownArt.Tree;
                        tree = markSprite != null;
                    }
                }

                if (i == mSelected)
                {
                    color = textured
                        ? new Color(1f, 0.96f, 0.72f)
                        : Color.Lerp(color, Color.white, 0.4f);
                }

                var cellImage = mCells[i];
                if (tile != null && cellImage.sprite != tile)
                {
                    cellImage.sprite = tile;
                }

                cellImage.color = color;
                var mark = mMarks[i];
                if (markSprite == null)
                {
                    if (mark.gameObject.activeSelf)
                    {
                        mark.gameObject.SetActive(false);
                    }

                    continue;
                }

                if (mark.sprite != markSprite)
                {
                    mark.sprite = markSprite;
                    PlaceMark(mark, i, markSprite, tree);
                }

                if (!mark.gameObject.activeSelf)
                {
                    mark.gameObject.SetActive(true);
                }

                mark.color = i == mSelected ? new Color(1f, 0.96f, 0.72f) : Color.white;
            }
        }

        /// <summary>建筑脚落在格子中心。林子贴着草地菱形。</summary>
        private static void PlaceMark(Image mark, int cell, Sprite sprite, bool tree)
        {
            var rect = mark.rectTransform;
            var aspect = sprite.rect.height / Mathf.Max(1f, sprite.rect.width);
            var width = tree ? 46f : (aspect > 1.35f ? 52f : 68f);
            var foot = tree ? 0.1f : Mathf.Clamp(0.25f / aspect, 0.05f, 0.45f);
            var col = cell % TownGame.Width;
            var row = cell / TownGame.Width;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, foot);
            rect.sizeDelta = new Vector2(width, width * aspect);
            rect.anchoredPosition = new Vector2(CellX(col, row), CellY(col, row));
        }

        /// <summary>绕手指缩放。原作滚轮大约 0.3 到 2.5，这里收到还能看清整张图。</summary>
        public void ZoomAt(Vector2 screen, Camera camera, float factor)
        {
            if (mBoard == null || factor <= 0f)
            {
                return;
            }

            var parent = mBoard.parent as RectTransform;
            if (parent == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, camera, out var point))
            {
                return;
            }

            var next = Mathf.Clamp(mZoom * factor, ZoomMin, ZoomMax);
            if (Mathf.Abs(next - mZoom) < 0.0001f)
            {
                return;
            }

            var pos = mBoard.anchoredPosition;
            var local = (point - pos) / mZoom;
            mZoom = next;
            mBoard.localScale = new Vector3(next, next, 1f);
            mBoard.anchoredPosition = point - local * next;
            ClampBoard();
        }

        /// <summary>平移。位移是画布坐标。</summary>
        public void Pan(Vector2 delta)
        {
            if (mBoard == null)
            {
                return;
            }

            mBoard.anchoredPosition += delta;
            ClampBoard();
        }

        private void ClampBoard()
        {
            var pos = mBoard.anchoredPosition;
            var extraX = 380f * mZoom;
            var extraY = 260f * mZoom;
            pos.x = Mathf.Clamp(pos.x, BoardX - extraX, BoardX + extraX);
            pos.y = Mathf.Clamp(pos.y, BoardY - extraY, BoardY + extraY);
            mBoard.anchoredPosition = pos;
        }

        private void Pinch()
        {
            if (Input.touchCount < 2)
            {
                mPinchDist = 0f;
                return;
            }

            var a = Input.GetTouch(0).position;
            var b = Input.GetTouch(1).position;
            var dist = Vector2.Distance(a, b);
            if (mPinchDist > 1f && dist > 1f)
            {
                ZoomAt((a + b) * 0.5f, null, dist / mPinchDist);
            }

            mPinchDist = dist;
        }

        private void MovePeople()
        {
            var game = mEntry.Game;
            if (game == null || mPeople == null)
            {
                return;
            }

            for (var i = 0; i < mPeople.Length; i++)
            {
                var dot = mPeople[i];
                if (!game.PersonAt(i, out var cell))
                {
                    if (dot.gameObject.activeSelf)
                    {
                        dot.gameObject.SetActive(false);
                    }

                    continue;
                }

                if (!dot.gameObject.activeSelf)
                {
                    dot.gameObject.SetActive(true);
                }

                var col = cell % TownGame.Width;
                var row = cell / TownGame.Width;
                var rect = dot.rectTransform;
                var pos = rect.anchoredPosition;
                var x = CellX(col, row);
                var y = CellY(col, row) + 8f;
                if (pos.x != x || pos.y != y)
                {
                    rect.anchoredPosition = new Vector2(x, y);
                }
            }
        }

        private void Note(bool force)
        {
            var game = mEntry.Game;
            if (game == null)
            {
                return;
            }

            var level = game.TopLevel;
            if (!force && mShownMonth == game.Month && mShownGold == game.Gold && mShownFood == game.Food &&
                mShownWater == game.Water && mShownPeople == game.People && mShownGoods == game.Goods &&
                mShownTimber == game.Timber && mShownClay == game.Clay && mShownTrade == game.Trade &&
                mShownEmployed == game.Employed && mShownLevel == level && mShownPhase == game.Phase)
            {
                return;
            }

            mShownMonth = game.Month;
            mShownGold = game.Gold;
            mShownFood = game.Food;
            mShownWater = game.Water;
            mShownPeople = game.People;
            mShownGoods = game.Goods;
            mShownTimber = game.Timber;
            mShownClay = game.Clay;
            mShownTrade = game.Trade;
            mShownEmployed = game.Employed;
            mShownLevel = level;
            mShownPhase = game.Phase;
            var limit = game.Map != null ? game.Map.MonthLimit : 0;
            mMonth.text = "第 " + game.Month + " / " + limit + " 月";
            mGold.text = "钱 " + game.Gold;
            mFood.text = "粮 " + game.Food + "    水 " + game.Water;
            mPeopleText.text = "人 " + game.People + "    在职 " + game.Employed;
            mStock.text = "货 " + game.Goods + "    木 " + game.Timber + "    泥 " + game.Clay;
            mTrade.text = "售 " + game.Sold + "    出口 " + game.Trade + "    " + TownCatalog.LevelName(level);
            if (game.Phase == TownGame.PhaseWon)
            {
                mStatus.text = "守住了。";
            }
            else if (game.Phase == TownGame.PhaseLost)
            {
                mStatus.text = "月数用完，这一张没守住。";
            }
        }

        private static float CellX(int col, int row)
        {
            return (col - row) * Hw - 60f;
        }

        private static float CellY(int col, int row)
        {
            return -(col + row) * Hh + 165f;
        }

        private static Color GroundColor(TownMap map, int cell)
        {
            var ground = map != null ? map.GroundAt(cell) : TownCatalog.GroundGrass;
            if (ground < 0 || ground >= GroundColors.Length)
            {
                return GroundColors[0];
            }

            return GroundColors[ground];
        }

        private static string GroundName(TownMap map, int cell)
        {
            var ground = map != null ? map.GroundAt(cell) : TownCatalog.GroundGrass;
            switch (ground)
            {
                case TownCatalog.GroundWater:
                    return "水。只能修路当桥";
                case TownCatalog.GroundForest:
                    return "林子。作坊挨着它才出货";
                case TownCatalog.GroundRock:
                    return "石头。盖不了";
                case TownCatalog.GroundSand:
                    return "沙地。田和井都比较瘦";
                case TownCatalog.GroundSpring:
                    return "泉眼。适合打井";
                default:
                    return "草地";
            }
        }

        private static string Why(int code)
        {
            switch (code)
            {
                case TownGame.CanGold:
                    return "钱不够。";
                case TownGame.CanBusy:
                    return "这格已经有东西。";
                case TownGame.CanGround:
                    return "这种地盖不了。";
                case TownGame.CanTimber:
                    return "伐木要挨着林子。";
                case TownGame.CanDock:
                    return "码头要挨着水。";
                case TownGame.CanClay:
                    return "泥场只能盖在沙地上。";
                case TownGame.CanFull:
                    return "人已经住满了。";
                default:
                    return "这里盖不了。";
            }
        }
    }

    /// <summary>整张图的点击、拖动和滚轮。点在哪一格按菱形换算，不给每格再挂一份逻辑。</summary>
    public sealed class TownBoard : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IScrollHandler
    {

        /// <summary>局内画面。</summary>
        public TownPlayView View;

        /// <summary>格子的父节点。点的位置相对它。</summary>
        public RectTransform Board;

        private bool mDragged;
        private float mMoved;

        /// <summary>按下时清掉上一次的拖动。</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            mDragged = false;
            mMoved = 0f;
        }

        /// <summary>拖过一点才平移，免得手抖把点击吃掉。</summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (View == null || Board == null || Input.touchCount >= 2)
            {
                return;
            }

            var parent = Board.parent as RectTransform;
            if (parent == null)
            {
                return;
            }

            var cam = eventData.pressEventCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position, cam, out var now))
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position - eventData.delta, cam,
                    out var was))
            {
                return;
            }

            var delta = now - was;
            mMoved += delta.magnitude;
            if (mMoved < 14f)
            {
                return;
            }

            mDragged = true;
            View.Pan(delta);
        }

        /// <summary>没有拖动才算点中一格。</summary>
        public void OnPointerUp(PointerEventData eventData)
        {
            if (mDragged || View == null || Board == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Board, eventData.position, eventData.pressEventCamera,
                    out var local))
            {
                return;
            }

            View.Pick(local);
        }

        /// <summary>滚轮缩放。原作就是这样看整张图。</summary>
        public void OnScroll(PointerEventData eventData)
        {
            if (View == null)
            {
                return;
            }

            var y = eventData.scrollDelta.y;
            if (y > 0.01f)
            {
                View.ZoomAt(eventData.position, eventData.pressEventCamera, 1.12f);
            }
            else if (y < -0.01f)
            {
                View.ZoomAt(eventData.position, eventData.pressEventCamera, 1f / 1.12f);
            }
        }
    }
}
