//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 守塔局内。格子和敌人的图各生成一次，每拍只改位置和颜色
//---

using UnityEngine;
using UnityEngine.UI;
using ShouTa.Common;

namespace ShouTa.Client
{

    /// <summary>
    /// 这一局的画面。格子在打开时生成。敌人的图重复使用，不跟着出怪新建。
    /// </summary>
    public sealed class ShouTaPlayView : MonoBehaviour
    {

        private LineMap mMap;
        private float Cell = 58f;

        private static readonly Color BlockColor = new Color(0.12f, 0.13f, 0.15f);
        private static readonly Color PathColor = new Color(0.42f, 0.36f, 0.26f);
        private static readonly Color EmptyColor = new Color(0.24f, 0.30f, 0.32f);
        private static readonly Color SelectedColor = new Color(0.85f, 0.78f, 0.40f);
        private static readonly Color ButtonColor = new Color(0.20f, 0.24f, 0.28f);
        private static readonly Color PlayColor = new Color(0.18f, 0.42f, 0.40f);

        private static readonly Color[] TowerColors =
        {
            default,
            new Color(0.78f, 0.74f, 0.52f),
            new Color(0.86f, 0.52f, 0.28f),
            new Color(0.55f, 0.38f, 0.26f),
            new Color(0.72f, 0.28f, 0.22f),
            new Color(0.42f, 0.68f, 0.86f),
            new Color(0.38f, 0.64f, 0.34f),
            new Color(0.52f, 0.42f, 0.84f),
            new Color(0.88f, 0.82f, 0.42f),
            new Color(0.86f, 0.50f, 0.68f),
            new Color(0.90f, 0.72f, 0.28f),
        };

        private static readonly Color[] CreepColors =
        {
            default,
            new Color(0.90f, 0.90f, 0.86f),
            new Color(0.95f, 0.55f, 0.40f),
            new Color(0.62f, 0.66f, 0.72f),
            new Color(0.72f, 0.28f, 0.32f),
        };

        private ShouTaEntry mEntry;
        private int mEpoch;
        private Image[] mCells;
        private RectTransform[] mCreeps;
        private Image[] mCreepImages;
        private int[] mCreepKinds;
        private Text mWave;
        private Text mGold;
        private Text mLives;
        private Text mStatus;
        private Button mNext;
        private Button mSell;
        private Button[] mBuild;
        private float mAccum;
        private int mCell = -1;
        private int mShownGold = -1;
        private int mShownLives = -1;
        private int mShownWave = -1;
        private int mShownPhase = -1;

        /// <summary>由入口搭一次。</summary>
        public void Init(ShouTaEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            mMap = entry.Game.Map;
            var fitW = 960f / mMap.Width;
            var fitH = 820f / mMap.Height;
            Cell = fitW < fitH ? fitW : fitH;
            if (Cell > 68f)
            {
                Cell = 68f;
            }
            var root = (RectTransform)transform;
            ShouTaUi.Stretch(root);
            var font = entry.Font;
            var sprite = entry.Sprite;

            mWave = ShouTaUi.Label(root, font, string.Empty, 32);
            ShouTaUi.Place(mWave.rectTransform, -360f, 880f, 420f, 56f);
            mGold = ShouTaUi.Label(root, font, string.Empty, 32);
            ShouTaUi.Place(mGold.rectTransform, 40f, 880f, 180f, 56f);
            mLives = ShouTaUi.Label(root, font, string.Empty, 32);
            ShouTaUi.Place(mLives.rectTransform, 280f, 880f, 200f, 56f);

            var boardGo = new GameObject("Board", typeof(RectTransform));
            boardGo.transform.SetParent(root, false);
            var board = (RectTransform)boardGo.transform;
            ShouTaUi.Place(board, 0f, 240f, mMap.Width * Cell, mMap.Height * Cell);
            BuildCells(board, sprite);

            var creepGo = new GameObject("Creeps", typeof(RectTransform));
            creepGo.transform.SetParent(board, false);
            var creeps = (RectTransform)creepGo.transform;
            ShouTaUi.Stretch(creeps);
            BuildCreeps(creeps, sprite);

            mStatus = ShouTaUi.Label(root, font, "点一格空地，再选建筑。", 30);
            ShouTaUi.Place(mStatus.rectTransform, 0f, -280f, 960f, 44f);

            mBuild = new Button[LineCatalog.BuildCount];
            for (var kind = 1; kind <= LineCatalog.BuildCount; kind++)
            {
                var picked = kind;
                var build = LineCatalog.Build(kind);
                var button = ShouTaUi.Button(root, sprite, font, build.Name, 28, TowerColors[kind], () => Build(picked));
                var col = (kind - 1) % 5;
                var row = (kind - 1) / 5;
                var x = -360f + col * 180f;
                var y = -400f - row * 100f;
                ShouTaUi.Place(button.image.rectTransform, x, y, 168f, 88f);
                mBuild[kind - 1] = button;
            }

            mSell = ShouTaUi.Button(root, sprite, font, "卖掉", 32, ButtonColor, Sell);
            ShouTaUi.Place(mSell.image.rectTransform, -280f, -680f, 200f, 84f);
            mNext = ShouTaUi.Button(root, sprite, font, "出怪", 32, PlayColor, entry.SkipBreak);
            ShouTaUi.Place(mNext.image.rectTransform, 0f, -680f, 200f, 84f);
            var home = ShouTaUi.Button(root, sprite, font, "主页", 32, ButtonColor, entry.ShowHome);
            ShouTaUi.Place(home.image.rectTransform, 280f, -680f, 200f, 84f);

            Note(true);
            PlaceCreeps();
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mEntry.Game == null)
            {
                return;
            }

            var game = mEntry.Game;
            if (game.Phase != LineGame.PhaseWon && game.Phase != LineGame.PhaseLost)
            {
                mAccum += Time.deltaTime;
                if (mAccum > 0.1f)
                {
                    mAccum = 0.1f;
                }

                var steps = 0;
                while (mAccum >= LineCatalog.TickDt && steps < 4)
                {
                    mEntry.Tick();
                    mAccum -= LineCatalog.TickDt;
                    steps++;
                    if (mEntry.Game == null || mEntry.Game.Phase == LineGame.PhaseWon ||
                        mEntry.Game.Phase == LineGame.PhaseLost)
                    {
                        break;
                    }
                }
            }

            if (mEntry.Game == null)
            {
                return;
            }

            PlaceCreeps();
            Note(false);
        }

        private void Build(int kind)
        {
            if (mCell < 0)
            {
                return;
            }

            var col = mCell % mMap.Width;
            var row = mCell / mMap.Width;
            if (!mEntry.Build(col, row, kind))
            {
                return;
            }

            Paint(mCell);
            Note(true);
        }

        private void Sell()
        {
            if (mCell < 0)
            {
                return;
            }

            var col = mCell % mMap.Width;
            var row = mCell / mMap.Width;
            if (!mEntry.Sell(col, row))
            {
                return;
            }

            Paint(mCell);
            Note(true);
        }

        private void Select(int cell)
        {
            var prev = mCell;
            mCell = cell;
            if (prev >= 0)
            {
                Paint(prev);
            }

            Paint(cell);
            Note(true);
        }

        private void Note(bool force)
        {
            var game = mEntry.Game;
            if (game == null)
            {
                return;
            }

            var changed = game.Gold != mShownGold || game.Lives != mShownLives || game.Wave != mShownWave ||
                          game.Phase != mShownPhase;
            if (!force && !changed)
            {
                return;
            }

            mShownGold = game.Gold;
            mShownLives = game.Lives;
            mShownWave = game.Wave;
            mShownPhase = game.Phase;
            mGold.text = "金币 " + mShownGold;
            mLives.text = "生命 " + mShownLives;
            var name = game.Map.Name;
            if (game.Phase == LineGame.PhaseWon)
            {
                mWave.text = name + "  守住了";
                mStatus.text = AllHeld() ? "八张图都守住了。" : "二十波都挡住了。回主页开下一张。";
            }
            else if (game.Phase == LineGame.PhaseLost)
            {
                mWave.text = name + "  失守";
                mStatus.text = "生命没了。回主页可以重开。";
            }
            else if (game.Phase == LineGame.PhaseBreak)
            {
                mWave.text = name + "  准备 第 " + (game.Wave + 1) + " 波";
                mStatus.text = Describe();
            }
            else
            {
                mWave.text = name + "  第 " + (game.Wave + 1) + " / " + LineCatalog.WaveCount + " 波";
                mStatus.text = Describe();
            }

            var open = game.Phase == LineGame.PhaseBreak;
            mNext.interactable = open;
            var selectedKind = mCell >= 0 ? game.KindAt(mCell) : 0;
            mSell.interactable = selectedKind > 0 && game.Phase != LineGame.PhaseWon && game.Phase != LineGame.PhaseLost;
            for (var i = 0; i < mBuild.Length; i++)
            {
                var cost = LineCatalog.Build(i + 1).Cost;
                mBuild[i].interactable = mCell >= 0 && selectedKind == 0 && game.Gold >= cost &&
                                         game.Phase != LineGame.PhaseWon && game.Phase != LineGame.PhaseLost;
            }
        }

        private static bool AllHeld()
        {
            var data = ShouTaSave.Data;
            if (data == null || data.held == null)
            {
                return false;
            }

            for (var i = 0; i < LineMaps.Count; i++)
            {
                if (i >= data.held.Length || data.held[i] == 0)
                {
                    return false;
                }
            }

            return true;
        }

        private string Describe()
        {
            if (mCell < 0)
            {
                return "点一格空地，再选建筑。";
            }

            var kind = mEntry.Game.KindAt(mCell);
            if (kind > 0)
            {
                var build = LineCatalog.Build(kind);
                return build.Name + "  卖掉退回 " + build.Cost / 2;
            }

            var col = mCell % mMap.Width;
            var row = mCell / mMap.Width;
            if (!mMap.CanBuild(col, row))
            {
                return "这里不能盖。";
            }

            return "选一种建筑。";
        }

        private void PlaceCreeps()
        {
            var game = mEntry.Game;
            var width = mMap.Width * Cell;
            var height = mMap.Height * Cell;
            var count = game.CreepCount;
            for (var i = 0; i < mCreeps.Length; i++)
            {
                if (i >= count)
                {
                    if (mCreepKinds[i] != 0)
                    {
                        mCreepKinds[i] = 0;
                        mCreeps[i].sizeDelta = Vector2.zero;
                    }

                    continue;
                }

                var creep = game.Creep(i);
                if (mCreepKinds[i] != creep.Kind)
                {
                    mCreepKinds[i] = creep.Kind;
                    var tint = creep.Kind > 0 && creep.Kind < CreepColors.Length ? CreepColors[creep.Kind] : Color.white;
                    mCreepImages[i].color = tint;
                }

                var foe = LineCatalog.Foe(creep.Kind);
                var hp = foe.Hp > 0f ? creep.Hp / foe.Hp : 0f;
                if (hp < 0f)
                {
                    hp = 0f;
                }

                if (hp > 1f)
                {
                    hp = 1f;
                }

                mCreeps[i].anchoredPosition = new Vector2(creep.X / LineMap.Tile * Cell - width * 0.5f,
                    creep.Y / LineMap.Tile * Cell - height * 0.5f);
                mCreeps[i].sizeDelta = new Vector2(Cell * 0.46f * hp + Cell * 0.12f, Cell * 0.46f);
            }
        }

        private void BuildCells(RectTransform board, Sprite sprite)
        {
            mCells = new Image[mMap.CellCount];
            var width = mMap.Width * Cell;
            var height = mMap.Height * Cell;
            for (var row = 0; row < mMap.Height; row++)
            {
                for (var col = 0; col < mMap.Width; col++)
                {
                    var cell = row * mMap.Width + col;
                    var go = new GameObject("Cell", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    go.transform.SetParent(board, false);
                    var image = go.GetComponent<Image>();
                    image.sprite = sprite;
                    var button = go.AddComponent<Button>();
                    button.targetGraphic = image;
                    var picked = cell;
                    button.onClick.AddListener(() => Select(picked));
                    var rect = image.rectTransform;
                    rect.anchorMin = new Vector2(0.5f, 0.5f);
                    rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.sizeDelta = new Vector2(Cell - 3f, Cell - 3f);
                    var fromBottom = mMap.Height - 1 - row;
                    rect.anchoredPosition = new Vector2((col + 0.5f) * Cell - width * 0.5f,
                        (fromBottom + 0.5f) * Cell - height * 0.5f);
                    mCells[cell] = image;
                    Paint(cell);
                }
            }
        }

        private void BuildCreeps(RectTransform parent, Sprite sprite)
        {
            var count = LineGame.MaxCreeps;
            mCreeps = new RectTransform[count];
            mCreepImages = new Image[count];
            mCreepKinds = new int[count];
            for (var i = 0; i < count; i++)
            {
                var go = new GameObject("Creep", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(parent, false);
                var image = go.GetComponent<Image>();
                image.sprite = sprite;
                image.raycastTarget = false;
                var rect = image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = Vector2.zero;
                mCreeps[i] = rect;
                mCreepImages[i] = image;
            }
        }

        private void Paint(int cell)
        {
            var image = mCells[cell];
            if (cell == mCell && mEntry.Game.KindAt(cell) == 0)
            {
                image.color = SelectedColor;
                return;
            }

            var kind = mEntry.Game.KindAt(cell);
            if (kind > 0 && kind < TowerColors.Length)
            {
                image.color = TowerColors[kind];
                return;
            }

            var col = cell % mMap.Width;
            var row = cell / mMap.Width;
            var mark = mMap.At(col, row);
            if (mark == '.')
            {
                image.color = EmptyColor;
            }
            else if (mark == '#' )
            {
                image.color = BlockColor;
            }
            else
            {
                image.color = PathColor;
            }
        }
    }
}
