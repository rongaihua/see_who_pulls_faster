//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇局内。格子生成一次，走子和对方行动只改颜色和字
//---

using UnityEngine;
using UnityEngine.UI;
using ZaoYu.Common;

namespace ZaoYu.Client
{

    /// <summary>点自己的兵，再点格子走，点敌人打。结束回合后对方立刻走完。</summary>
    public sealed class ZaoYuPlayView : MonoBehaviour
    {

        private const float Cell = 100f;
        private const float BoardX = -430f;
        private const float BoardY = 30f;

        private static readonly string[] Nums =
        {
            "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16"
        };

        private static readonly Color Plain = new Color(0.40f, 0.50f, 0.32f);
        private static readonly Color Forest = new Color(0.16f, 0.36f, 0.20f);
        private static readonly Color Hill = new Color(0.48f, 0.40f, 0.26f);
        private static readonly Color Wall = new Color(0.20f, 0.20f, 0.22f);
        private static readonly Color Reach = new Color(0.62f, 0.70f, 0.42f);
        private static readonly Color Aim = new Color(0.62f, 0.28f, 0.24f);
        private static readonly Color Mine = new Color(0.45f, 0.62f, 0.82f);
        private static readonly Color Theirs = new Color(0.78f, 0.38f, 0.32f);
        private static readonly Color ButtonColor = new Color(0.22f, 0.24f, 0.32f);
        private static readonly Color Flag = new Color(0.72f, 0.58f, 0.22f);
        private static readonly Color Exit = new Color(0.28f, 0.46f, 0.62f);

        private ZaoYuEntry mEntry;
        private int mEpoch;
        private ZaoYuGame mGame;
        private Image[] mCells;
        private Image[] mTokens;
        private Text[] mMarks;
        private Text[] mHits;
        private Text mStatus;
        private int mSelected = -1;

        /// <summary>按这一局把格子和按钮搭出来。</summary>
        public void Init(ZaoYuEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            mGame = entry.Game;
            var root = transform;
            ZaoYuUi.Stretch((RectTransform)root);
            var font = entry.Font;
            var sprite = entry.Sprite;
            var ground = ZaoYuUi.Block(root, sprite, new Color(0.10f, 0.11f, 0.14f));
            ZaoYuUi.Stretch(ground.rectTransform);

            var board = new GameObject("Board", typeof(RectTransform));
            board.transform.SetParent(root, false);
            ZaoYuUi.Place((RectTransform)board.transform, BoardX, BoardY, 10f, 10f);

            mCells = new Image[ZaoYuCatalog.CellCount];
            mTokens = new Image[ZaoYuCatalog.CellCount];
            mMarks = new Text[ZaoYuCatalog.CellCount];
            mHits = new Text[ZaoYuCatalog.CellCount];
            for (var y = 0; y < ZaoYuCatalog.Height; y++)
            {
                for (var x = 0; x < ZaoYuCatalog.Width; x++)
                {
                    var cell = y * ZaoYuCatalog.Width + x;
                    var captured = cell;
                    var button = ZaoYuUi.Button(board.transform, sprite, font, string.Empty, 28, Color.white,
                        () => OnCell(captured));
                    ZaoYuUi.Place(button.image.rectTransform, CellX(x), CellY(y), 92f, 92f);
                    mCells[cell] = button.image;
                    var token = ZaoYuUi.Block(button.transform, sprite, Color.white);
                    ZaoYuUi.Place(token.rectTransform, 0f, 8f, 64f, 64f);
                    mTokens[cell] = token;
                    var mark = ZaoYuUi.Label(button.transform, font, string.Empty, 32);
                    ZaoYuUi.Place(mark.rectTransform, 0f, 10f, 80f, 40f);
                    mMarks[cell] = mark;
                    var hp = ZaoYuUi.Label(button.transform, font, string.Empty, 22);
                    ZaoYuUi.Place(hp.rectTransform, 0f, -30f, 80f, 28f);
                    mHits[cell] = hp;
                }
            }

            var name = mGame != null ? mGame.MapName : "遭遇";
            var title = ZaoYuUi.Label(root, font, name, 48);
            ZaoYuUi.Place(title.rectTransform, 560f, 460f, 640f, 70f);
            var goal = ZaoYuUi.Label(root, font, GoalLine(), 28);
            ZaoYuUi.Place(goal.rectTransform, 560f, 390f, 700f, 48f);
            mStatus = ZaoYuUi.Label(root, font, string.Empty, 28);
            ZaoYuUi.Place(mStatus.rectTransform, 560f, 200f, 700f, 280f);
            var wait = ZaoYuUi.Button(root, sprite, font, "待命", 30, ButtonColor, OnWait);
            ZaoYuUi.Place(wait.image.rectTransform, 360f, -420f, 220f, 80f);
            var end = ZaoYuUi.Button(root, sprite, font, "结束回合", 30, ButtonColor, OnEnd);
            ZaoYuUi.Place(end.image.rectTransform, 620f, -420f, 260f, 80f);
            var home = ZaoYuUi.Button(root, sprite, font, "主页", 30, ButtonColor, entry.ShowHome);
            ZaoYuUi.Place(home.image.rectTransform, 900f, -420f, 220f, 80f);
            var note = ZaoYuUi.Label(root, font, "点自己的兵，再点亮格走，点红格打。枪克骑，丘上的弓更远。", 24);
            ZaoYuUi.Place(note.rectTransform, 560f, -320f, 780f, 40f);
            Paint();
        }

        private void OnCell(int cell)
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mGame == null || mGame.Phase != ZaoYuCatalog.PhasePlay ||
                mGame.Side != ZaoYuCatalog.TeamPlayer)
            {
                return;
            }

            var unit = mGame.UnitAt(cell);
            if (unit >= 0 && mGame.Team(unit) == ZaoYuCatalog.TeamPlayer && !mGame.Acted(unit))
            {
                mSelected = unit;
                Paint();
                return;
            }

            if (mSelected < 0 || !mGame.Alive(mSelected) || mGame.Acted(mSelected))
            {
                return;
            }

            if (unit >= 0 && mGame.Team(unit) == ZaoYuCatalog.TeamEnemy &&
                mGame.CanAttack(mSelected, mGame.Cell(mSelected), unit))
            {
                if (mEntry.Attack(mSelected, unit))
                {
                    mSelected = -1;
                }

                Paint();
                return;
            }

            if (!mGame.Moved(mSelected))
            {
                mGame.Prepare(mSelected);
                if (mGame.CostAt(cell) != 255 && mGame.UnitAt(cell) < 0)
                {
                    if (mEntry.Move(mSelected, cell))
                    {
                        if (!mGame.Alive(mSelected) || mGame.Acted(mSelected) || mGame.Phase != ZaoYuCatalog.PhasePlay)
                        {
                            mSelected = -1;
                        }
                    }

                    Paint();
                }
            }
        }

        private void OnWait()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || mSelected < 0)
            {
                return;
            }

            if (mEntry.Wait(mSelected))
            {
                mSelected = -1;
                Paint();
            }
        }

        private void OnEnd()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            mSelected = -1;
            mEntry.FinishTurn();
            Paint();
        }

        private void Paint()
        {
            if (mGame == null)
            {
                return;
            }

            var showReach = mSelected >= 0 && mGame.Alive(mSelected) && !mGame.Moved(mSelected) &&
                             !mGame.Acted(mSelected) && mGame.Phase == ZaoYuCatalog.PhasePlay &&
                             mGame.Side == ZaoYuCatalog.TeamPlayer;
            if (showReach)
            {
                mGame.Prepare(mSelected);
            }

            for (var cell = 0; cell < ZaoYuCatalog.CellCount; cell++)
            {
                var color = GroundColor(mGame.GroundAt(cell));
                if (cell == mGame.Flag)
                {
                    color = Flag;
                }
                else if (cell == mGame.Exit)
                {
                    color = Exit;
                }

                var unit = mGame.UnitAt(cell);
                var aimed = false;
                if (mSelected >= 0 && mGame.Alive(mSelected) && unit >= 0 &&
                    mGame.CanAttack(mSelected, mGame.Cell(mSelected), unit))
                {
                    aimed = true;
                    color = Aim;
                }
                else if (showReach && unit < 0 && mGame.CostAt(cell) != 255)
                {
                    color = Reach;
                }

                if (unit == mSelected && unit >= 0)
                {
                    color = Color.Lerp(color, Color.white, 0.35f);
                }

                mCells[cell].color = color;
                if (unit < 0)
                {
                    mTokens[cell].gameObject.SetActive(false);
                    mMarks[cell].text = string.Empty;
                    mHits[cell].text = string.Empty;
                    continue;
                }

                mTokens[cell].gameObject.SetActive(true);
                mTokens[cell].color = mGame.Team(unit) == ZaoYuCatalog.TeamPlayer ? Mine : Theirs;
                mMarks[cell].text = ZaoYuCatalog.KindName(mGame.Kind(unit));
                var hp = mGame.Hp(unit);
                mHits[cell].text = hp >= 0 && hp < Nums.Length ? Nums[hp] : string.Empty;
                if (aimed)
                {
                    mMarks[cell].color = new Color(1f, 0.85f, 0.75f);
                }
                else
                {
                    mMarks[cell].color = Color.white;
                }
            }

            mStatus.text = StatusLine();
        }

        private string GoalLine()
        {
            if (mGame == null)
            {
                return string.Empty;
            }

            if (mGame.Goal == ZaoYuCatalog.GoalFlag)
            {
                return "占住旗子，再撑过对方的回合";
            }

            if (mGame.Goal == ZaoYuCatalog.GoalExit)
            {
                return "走到蓝色出口";
            }

            if (mGame.Goal == ZaoYuCatalog.GoalHold)
            {
                return "守到第 " + (mGame.HoldTurn + 1) + " 回合";
            }

            return "在第 " + mGame.MaxTurn + " 回合前消灭对方";
        }

        private string StatusLine()
        {
            if (mGame.Phase == ZaoYuCatalog.PhaseWon)
            {
                return "这一张过了";
            }

            if (mGame.Phase == ZaoYuCatalog.PhaseLost)
            {
                return "这一张没过";
            }

            var text = "第 " + mGame.Turn + " 回合";
            if (mSelected >= 0 && mGame.Alive(mSelected))
            {
                var kind = mGame.Kind(mSelected);
                text = text + "\n" + ZaoYuCatalog.KindName(kind) + "  生命 " + mGame.Hp(mSelected) + "/" +
                       ZaoYuCatalog.MaxHp(kind);
                text = text + "\n移动 " + ZaoYuCatalog.Move(kind) + "  攻击 " + ZaoYuCatalog.Attack(kind);
            }
            else
            {
                text = text + "\n点一支还没动的兵";
            }

            return text;
        }

        private static Color GroundColor(int ground)
        {
            if (ground == ZaoYuCatalog.GroundForest)
            {
                return Forest;
            }

            if (ground == ZaoYuCatalog.GroundHill)
            {
                return Hill;
            }

            if (ground == ZaoYuCatalog.GroundWall)
            {
                return Wall;
            }

            return Plain;
        }

        private static float CellX(int x)
        {
            return (x - 3.5f) * Cell;
        }

        private static float CellY(int y)
        {
            return (y - 2.5f) * Cell;
        }
    }
}
