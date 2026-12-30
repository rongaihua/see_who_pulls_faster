//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊局内。盘子从灶台后面落下，灶台以上裁掉。点食材，空盘消失后其余盘子再落下
//---

using LaoHuoGuo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LaoHuoGuo.Client
{

    /// <summary>一关的画面。盘子留在场上，点一份拿走一份。</summary>
    public sealed class HuoPlayView : MonoBehaviour
    {

        private static readonly float[] PotX = { -390f, -130f, 130f, 390f };
        private static readonly float[] PlateX =
        {
            -400f, -140f, 130f, 400f,
            -390f, -40f, 300f,
            -250f, 40f, 360f,
            -390f, -40f, 300f
        };
        private static readonly int[] PlateKind =
        {
            0, 0, 2, 0,
            0, 2, 0,
            2, 0, 0,
            0, 2, 0
        };
        private static readonly float[] FoodX = { -40f, 38f, -12f, 42f, -44f, 10f, 8f, -28f };
        private static readonly float[] FoodY = { 20f, 24f, -26f, -20f, -6f, 32f, -8f, 8f };

        private const int SlotCap = 8;
        private const float Gravity = -3200f;
        private const float Bounce = 0.34f;
        private const float BounceMin = 120f;
        private const float Damp = 0.97f;
        private const float FloorY = -690f;
        private const float CeilY = 900f;
        private const float WallX = 500f;
        private const float SleepSpeed = 26f;
        private const float Slop = 1.2f;
        private const int SolvePasses = 5;
        private const float ClipY = 248f;
        private const float DropStartY = 400f;
        private const float CanvasHalfH = 960f;

        private HuoEntry mEntry;
        private int mEpoch;
        private RectTransform mRoot;
        private RectTransform mPlateLayer;
        private RectTransform mPotLayer;
        private RectTransform mHoleLayer;
        private RectTransform mPropLayer;
        private RectTransform mHudLayer;
        private RectTransform mFlyLayer;
        private int mCombo;
        private bool mEnded;
        private readonly RectTransform[] mPlates = new RectTransform[16];
        private readonly Image[] mPlateImages = new Image[16];
        private readonly Button[] mFoodButtons = new Button[16 * SlotCap];
        private readonly float[] mPosX = new float[16];
        private readonly float[] mPosY = new float[16];
        private readonly float[] mVelX = new float[16];
        private readonly float[] mVelY = new float[16];
        private readonly float[] mRadius = new float[16];
        private readonly bool[] mAlive = new bool[16];
        private readonly bool[] mClearing = new bool[16];
        private readonly float[] mClearT = new float[16];
        private readonly int[] mSlotIndex = new int[16 * SlotCap];
        private readonly bool[] mSlotReady = new bool[16];
        private int mPlateCount;
        private bool mPhysics;
        private float mHitCool;
        private int mPotAnim = -1;
        private float mPotAnimT;
        private int mDoneBefore;
        private bool mFlying;
        private MyGame.ActionSpawn mFlyAction;
        private RectTransform mFlyIcon;
        private Vector2 mFlyFrom;
        private Vector2 mFlyTo;
        private int mFlyPlate;
        private int mFlyOrder;
        private int mFlyBefore;
        private HuoClickResult mFlyResult;
        private readonly int[] mVisibleOrder = new int[4];
        private readonly int[] mVisibleFood = new int[4];
        private readonly RectTransform[] mBroth = new RectTransform[4];
        private readonly RectTransform[] mGarnish = new RectTransform[4];
        private readonly float[] mGarnishX = new float[4];
        private readonly float[] mGarnishY = new float[4];
        private readonly float[] mBrothX = new float[4];
        private readonly float[] mBrothY = new float[4];
        private readonly float[] mBrothW = new float[4];
        private readonly float[] mBrothH = new float[4];

        /// <summary>搭界面并画出这一关。</summary>
        public void Init(HuoEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            mRoot = (RectTransform)transform;
            HuoUi.Stretch(mRoot);
            mCombo = 0;
            mEnded = false;
            mPhysics = true;
            mPotAnim = -1;
            mFlying = false;
            mFlyAction = null;
            mFlyIcon = null;
            BuildStage();
            entry.Audio.NewPlate();
            entry.Audio.Guide(entry.Board.Level.Stage);
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            var dt = Time.deltaTime;
            if (dt > 0.05f)
            {
                dt = 0.05f;
            }

            if (mHitCool > 0f)
            {
                mHitCool -= dt;
            }

            StepClear(dt);
            StepPotAnim(dt);
            StepBoil();
            if (mPhysics && !mEnded)
            {
                StepPhysics(dt);
            }
        }

        private void BuildStage()
        {
            var board = mEntry.Board;
            var bgSprite = mEntry.Art.PlayBg != null ? mEntry.Art.PlayBg : mEntry.Pixel;
            var bg = HuoUi.Picture(mRoot, bgSprite, mEntry.Art.PlayBg != null ? Color.white : new Color(0.35f, 0.14f, 0.10f), false);
            HuoUi.Stretch(bg.rectTransform);

            mPlateLayer = MakePlateLayer();
            mHudLayer = MakeLayer("Hud");
            mPotLayer = MakeLayer("Pots");
            mHoleLayer = MakeLayer("Holes");
            mPropLayer = MakeLayer("Props");
            mFlyLayer = MakeLayer("Fly");
            DrawHeader(board);
            DrawPots(board);
            BuildPlates(board);
            DrawHoles(board);
            DrawProps(board);
            DrawTip(board);
            if (board.Won || board.Lost)
            {
                ShowResult(board.Won);
            }
        }

        private RectTransform MakeLayer(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(mRoot, false);
            var rect = (RectTransform)go.transform;
            HuoUi.Stretch(rect);
            return rect;
        }

        private RectTransform MakePlateLayer()
        {
            var go = new GameObject("Plates", typeof(RectTransform), typeof(RectMask2D));
            go.transform.SetParent(mRoot, false);
            var rect = (RectTransform)go.transform;
            HuoUi.Stretch(rect);
            var mask = go.GetComponent<RectMask2D>();
            mask.padding = new Vector4(0f, 0f, 0f, CanvasHalfH - ClipY);
            return rect;
        }

        private void ClearLayer(RectTransform layer)
        {
            for (var i = layer.childCount - 1; i >= 0; i--)
            {
                Destroy(layer.GetChild(i).gameObject);
            }
        }

        private void DrawHeader(HuoBoard board)
        {
            ClearLayer(mHudLayer);
            var font = mEntry.Font;
            var settingsSprite = mEntry.Art.PlaySettings != null ? mEntry.Art.PlaySettings : mEntry.Pixel;
            var settings = HuoUi.Button(mHudLayer, settingsSprite, font, mEntry.Art.PlaySettings != null ? string.Empty : "设置", 28,
                mEntry.Art.PlaySettings != null ? Color.white : new Color(0.93f, 0.90f, 0.82f), ShowSettings);
            HuoUi.Place((RectTransform)settings.transform, -455f, 848f, 100f, 110f);

            if (mEntry.Art.StageBg != null)
            {
                var stageBg = HuoUi.Picture(mHudLayer, mEntry.Art.StageBg, Color.white);
                HuoUi.Place(stageBg.rectTransform, 20f, 838f, 360f, 100f);
            }

            var stage = HuoUi.Label(mHudLayer, font, "第" + board.Level.Stage + "关", 40);
            stage.color = new Color(0.42f, 0.18f, 0.10f);
            HuoUi.Place(stage.rectTransform, 20f, 868f, 280f, 48f);

            var total = board.OrderCount < 1 ? 1 : board.OrderCount;
            var percent = board.DoneOrders * 100 / total;
            var fillW = 250f * percent / 100f;
            if (fillW > 0f)
            {
                var fillSprite = mEntry.Art.StageFill != null ? mEntry.Art.StageFill : mEntry.Pixel;
                var fill = HuoUi.Picture(mHudLayer, fillSprite, mEntry.Art.StageFill != null ? Color.white : new Color(0.45f, 0.24f, 0.12f), false);
                var rect = fill.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0f, 0.5f);
                rect.anchoredPosition = new Vector2(-105f, 808f);
                rect.sizeDelta = new Vector2(fillW, 22f);
            }

            var progress = HuoUi.Label(mHudLayer, font, percent + "%", 22);
            progress.color = Color.white;
            HuoUi.Place(progress.rectTransform, 20f, 808f, 160f, 28f);
        }

        private void DrawPots(HuoBoard board)
        {
            ClearLayer(mPotLayer);
            var font = mEntry.Font;
            for (var i = 0; i < 4; i++)
            {
                mVisibleOrder[i] = -1;
                mVisibleFood[i] = 0;
                mBroth[i] = null;
                mGarnish[i] = null;
            }

            for (var pot = 0; pot < 4; pot++)
            {
                var order = board.PotOrder(pot);
                if (order < 0 || board.OrderLeft(order) <= 0)
                {
                    DrawLockedPot(font, pot);
                    continue;
                }

                mVisibleOrder[pot] = order;
                mVisibleFood[pot] = board.OrderFood(order);
                DrawOpenPot(board, font, pot, order);
            }
        }

        private void DrawOpenPot(HuoBoard board, Font font, int pot, int order)
        {
            var x = PotX[pot];
            DrawStovePot(x, false, pot);

            var cardSprite = mEntry.Art.Order(pot);
            var card = HuoUi.Picture(mPotLayer, cardSprite != null ? cardSprite : mEntry.Pixel,
                cardSprite != null ? Color.white : new Color(0.96f, 0.90f, 0.78f));
            HuoUi.Place(card.rectTransform, x, 668f, 148f, 132f);

            var food = board.OrderFood(order);
            var foodSprite = mEntry.Art.Food(food);
            var icon = HuoUi.Picture(mPotLayer, foodSprite != null ? foodSprite : mEntry.Circle,
                foodSprite != null ? Color.white : FoodColor(food));
            HuoUi.Place(icon.rectTransform, x - 10f, 686f, 78f, 78f);

            var left = HuoUi.Label(mPotLayer, font, "x" + board.OrderLeft(order), 28);
            left.color = new Color(0.35f, 0.16f, 0.08f);
            HuoUi.Place(left.rectTransform, x + 32f, 642f, 70f, 36f);
        }

        private void DrawLockedPot(Font font, int pot)
        {
            var x = PotX[pot];
            DrawStovePot(x, true, pot);
            if (mEntry.Art.UnlockTxt != null)
            {
                var txt = HuoUi.Picture(mPotLayer, mEntry.Art.UnlockTxt, Color.white);
                HuoUi.Place(txt.rectTransform, x, 500f, 88f, 32f);
            }
            else
            {
                var label = HuoUi.Label(mPotLayer, font, "解锁", 24);
                label.color = Color.white;
                HuoUi.Place(label.rectTransform, x, 500f, 88f, 32f);
            }
        }

        private void DrawStovePot(float x, bool locked, int pot)
        {
            var stoveSprite = mEntry.Art.Stove != null ? mEntry.Art.Stove : mEntry.Pixel;
            var stove = HuoUi.Picture(mPotLayer, stoveSprite, mEntry.Art.Stove != null ? Color.white : new Color(0.25f, 0.25f, 0.25f));
            HuoUi.Place(stove.rectTransform, x, 478f, 200f, 168f);

            var potSprite = mEntry.Art.PotSmall != null ? mEntry.Art.PotSmall : mEntry.Art.PotPlain;
            var potPic = HuoUi.Picture(mPotLayer, potSprite != null ? potSprite : mEntry.Pixel,
                potSprite != null ? Color.white : new Color(0.7f, 0.7f, 0.72f));
            HuoUi.Place(potPic.rectTransform, x, 522f, 236f, 168f);

            if (!locked)
            {
                var broth = (pot % 2 == 0) ? mEntry.Art.BrothHot : mEntry.Art.BrothWhite;
                if (broth != null)
                {
                    var soup = HuoUi.Picture(mPotLayer, broth, Color.white);
                    HuoUi.Place(soup.rectTransform, x, 532f, 168f, 124f);
                    mBroth[pot] = soup.rectTransform;
                    mBrothX[pot] = x;
                    mBrothY[pot] = 532f;
                    mBrothW[pot] = 168f;
                    mBrothH[pot] = 124f;
                }

                var garnishId = pot % 2 == 0 ? 249 : 165;
                var garnish = mEntry.Art.Food(garnishId);
                if (garnish != null)
                {
                    var food = HuoUi.Picture(mPotLayer, garnish, Color.white);
                    var gx = x + (pot % 2 == 0 ? 8f : 4f);
                    var gy = 530f;
                    var size = pot % 2 == 0 ? 64f : 58f;
                    HuoUi.Place(food.rectTransform, gx, gy, size, size);
                    mGarnish[pot] = food.rectTransform;
                    mGarnishX[pot] = gx;
                    mGarnishY[pot] = gy;
                }
            }
            else
            {
                var lidSprite = mEntry.Art.PotLid != null ? mEntry.Art.PotLid : mEntry.Pixel;
                var lid = HuoUi.Picture(mPotLayer, lidSprite, mEntry.Art.PotLid != null ? Color.white : new Color(0.75f, 0.75f, 0.76f));
                HuoUi.Place(lid.rectTransform, x, 548f, 200f, 172f);
            }
        }

        private void BuildPlates(HuoBoard board)
        {
            mPlateCount = board.PlateCount;
            if (mPlateCount > mPlates.Length)
            {
                mPlateCount = mPlates.Length;
            }

            for (var i = 0; i < mPlateCount; i++)
            {
                var kind = i < PlateKind.Length ? PlateKind[i] : (i % 3);
                var wide = kind == 2;
                var plateSprite = mEntry.Art.PlateByKind(kind, i);
                var go = new GameObject("Plate" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(mPlateLayer, false);
                var image = go.GetComponent<Image>();
                image.sprite = plateSprite != null ? plateSprite : mEntry.Circle;
                image.color = plateSprite != null ? Color.white : new Color(0.92f, 0.88f, 0.80f);
                image.preserveAspect = true;
                image.raycastTarget = false;
                var rect = (RectTransform)go.transform;
                var w = wide ? 268f : 228f;
                var h = wide ? 200f : 204f;
                var dropY = DropStartY + (i % 4) * 18f;
                HuoUi.Place(rect, PlateX[i], dropY, w, h);
                mPlates[i] = rect;
                mPlateImages[i] = image;
                mPosX[i] = PlateX[i];
                mPosY[i] = dropY;
                mVelX[i] = 0f;
                mVelY[i] = -120f;
                mRadius[i] = wide ? 118f : 104f;
                mAlive[i] = board.PlateSize(i) > 0;
                mClearing[i] = false;
                mClearT[i] = 0f;
                mSlotReady[i] = false;
                if (!mAlive[i])
                {
                    go.SetActive(false);
                }

                AssignSlots(board, i);
                FillPlateFoods(board, i);
            }
        }

        private void AssignSlots(HuoBoard board, int plate)
        {
            var size = board.PlateSize(plate);
            var show = size < SlotCap ? size : SlotCap;
            var start = size - show;
            var baseAt = plate * SlotCap;
            for (var s = 0; s < SlotCap; s++)
            {
                mSlotIndex[baseAt + s] = s < show ? start + s : -1;
            }

            mSlotReady[plate] = true;
        }

        private void FillPlateFoods(HuoBoard board, int plate)
        {
            var root = mPlates[plate];
            if (root == null)
            {
                return;
            }

            if (!mSlotReady[plate])
            {
                AssignSlots(board, plate);
            }

            var baseAt = plate * SlotCap;
            for (var s = 0; s < SlotCap; s++)
            {
                var foodIndex = mSlotIndex[baseAt + s];
                var food = foodIndex >= 0 ? board.PlateFood(plate, foodIndex) : 0;
                var button = mFoodButtons[baseAt + s];
                if (food <= 0)
                {
                    if (button != null)
                    {
                        button.gameObject.SetActive(false);
                    }

                    continue;
                }

                var sprite = mEntry.Art.Food(food);
                if (button == null)
                {
                    var capturedPlate = plate;
                    var capturedSlot = s;
                    button = HuoUi.Button(root, sprite != null ? sprite : mEntry.Circle, mEntry.Font, string.Empty, 20,
                        sprite != null ? Color.white : FoodColor(food), () => OnFood(capturedPlate, capturedSlot));
                    HuoUi.Place((RectTransform)button.transform, FoodX[s], FoodY[s], 100f, 100f);
                    mFoodButtons[baseAt + s] = button;
                }
                else
                {
                    var image = button.image;
                    image.sprite = sprite != null ? sprite : mEntry.Circle;
                    image.color = sprite != null ? Color.white : FoodColor(food);
                    button.gameObject.SetActive(true);
                    HuoUi.Place((RectTransform)button.transform, FoodX[s], FoodY[s], 100f, 100f);
                }
            }
        }

        private void TakeSlot(int plate, int slot, int foodIndex)
        {
            var baseAt = plate * SlotCap;
            var shown = 0;
            for (var s = 0; s < SlotCap; s++)
            {
                var idx = mSlotIndex[baseAt + s];
                if (s == slot)
                {
                    mSlotIndex[baseAt + s] = -1;
                    continue;
                }

                if (idx < 0)
                {
                    continue;
                }

                if (idx > foodIndex)
                {
                    idx--;
                }

                mSlotIndex[baseAt + s] = idx;
                shown++;
            }

            var size = mEntry.Board.PlateSize(plate);
            if (shown >= size || shown >= SlotCap)
            {
                return;
            }

            for (var food = 0; food < size; food++)
            {
                var used = false;
                for (var s = 0; s < SlotCap; s++)
                {
                    if (mSlotIndex[baseAt + s] == food)
                    {
                        used = true;
                        break;
                    }
                }

                if (used)
                {
                    continue;
                }

                mSlotIndex[baseAt + slot] = food;
                break;
            }
        }

        private void DrawHoles(HuoBoard board)
        {
            ClearLayer(mHoleLayer);
            var slots = board.HoleCap;
            for (var i = 0; i < slots; i++)
            {
                var x = (i - (slots - 1) * 0.5f) * 144f;
                var locked = i >= board.SlotCount;
                if (locked)
                {
                    var holeSprite = mEntry.Art.Holes[1] != null ? mEntry.Art.Holes[1] : mEntry.Circle;
                    var lockedHole = HuoUi.Button(mHoleLayer, holeSprite, mEntry.Font, string.Empty, 20,
                        mEntry.Art.Holes[1] != null ? Color.white : new Color(0.28f, 0.28f, 0.30f), UseUnlock);
                    HuoUi.Place((RectTransform)lockedHole.transform, x, 308f, 120f, 116f);
                    if (mEntry.Art.UnlockTxt != null)
                    {
                        var unlock = HuoUi.Picture(mHoleLayer, mEntry.Art.UnlockTxt, Color.white);
                        HuoUi.Place(unlock.rectTransform, x, 278f, 72f, 26f);
                    }

                    continue;
                }

                var openSprite = mEntry.Art.Holes[0] != null ? mEntry.Art.Holes[0] : mEntry.Circle;
                var hole = HuoUi.Picture(mHoleLayer, openSprite, mEntry.Art.Holes[0] != null ? Color.white : new Color(0.85f, 0.80f, 0.72f));
                HuoUi.Place(hole.rectTransform, x, 308f, 120f, 116f);

                var food = board.HoleFood(i);
                if (food <= 0)
                {
                    continue;
                }

                var sprite = mEntry.Art.Food(food);
                var icon = HuoUi.Picture(mHoleLayer, sprite != null ? sprite : mEntry.Circle,
                    sprite != null ? Color.white : FoodColor(food));
                HuoUi.Place(icon.rectTransform, x, 308f, 88f, 88f);
            }
        }

        private void DrawProps(HuoBoard board)
        {
            ClearLayer(mPropLayer);
            var font = mEntry.Font;
            DrawProp(-360f, mEntry.Art.PropUnlock, mEntry.Art.PropUnlockTxt, "解锁空位", board.UnlockLeft, font, UseUnlock);
            DrawProp(-120f, mEntry.Art.PropClear, mEntry.Art.PropClearTxt, "清空空位", board.ClearLeft, font, UseClear);
            DrawProp(120f, mEntry.Art.PropShuffle, mEntry.Art.PropShuffleTxt, "重新随机", board.ShuffleLeft, font, UseShuffle);
            DrawProp(360f, mEntry.Art.PropFinish, mEntry.Art.PropFinishTxt, "完成订单", board.FinishLeft, font, UseFinish);
        }

        private void DrawProp(float x, Sprite sprite, Sprite titleSprite, string title, int left, Font font,
            UnityEngine.Events.UnityAction click)
        {
            var button = HuoUi.Button(mPropLayer, sprite != null ? sprite : mEntry.Pixel, font, sprite != null ? string.Empty : title, 22,
                left > 0 ? (sprite != null ? Color.white : new Color(0.93f, 0.82f, 0.55f)) : new Color(0.7f, 0.7f, 0.7f, 0.8f), click);
            HuoUi.Place((RectTransform)button.transform, x, -820f, 148f, 148f);
            if (titleSprite != null)
            {
                var txt = HuoUi.Picture(mPropLayer, titleSprite, left > 0 ? Color.white : new Color(1f, 1f, 1f, 0.55f));
                HuoUi.Place(txt.rectTransform, x, -910f, 156f, 44f);
            }
            else
            {
                var label = HuoUi.Label(mPropLayer, font, title, 22);
                label.color = Color.white;
                HuoUi.Place(label.rectTransform, x, -910f, 160f, 30f);
            }
        }

        private void DrawTip(HuoBoard board)
        {
            var old = mRoot.Find("Tip");
            if (old != null)
            {
                Destroy(old.gameObject);
            }

            if (board.HoleUsed >= board.SlotCount - 1 && !board.Won && !board.Lost)
            {
                var tip = HuoUi.Label(mRoot, mEntry.Font, "只剩一个空位了", 28);
                tip.gameObject.name = "Tip";
                tip.color = new Color(1f, 0.94f, 0.82f);
                HuoUi.Place(tip.rectTransform, 0f, -740f, 960f, 36f);
            }
        }

        private void StepPhysics(float dt)
        {
            for (var i = 0; i < mPlateCount; i++)
            {
                if (!mAlive[i] || mClearing[i])
                {
                    continue;
                }

                mVelY[i] += Gravity * dt;
                mVelX[i] *= Damp;
                mVelY[i] *= Damp;
                mPosX[i] += mVelX[i] * dt;
                mPosY[i] += mVelY[i] * dt;
                ClampWalls(i);
            }

            for (var pass = 0; pass < SolvePasses; pass++)
            {
                for (var i = 0; i < mPlateCount; i++)
                {
                    if (!mAlive[i] || mClearing[i])
                    {
                        continue;
                    }

                    for (var j = i + 1; j < mPlateCount; j++)
                    {
                        if (!mAlive[j] || mClearing[j])
                        {
                            continue;
                        }

                        ResolvePair(i, j);
                    }

                    ClampWalls(i);
                }
            }

            var moving = false;
            for (var i = 0; i < mPlateCount; i++)
            {
                if (!mAlive[i] || mClearing[i] || mPlates[i] == null)
                {
                    continue;
                }

                var speedSq = mVelX[i] * mVelX[i] + mVelY[i] * mVelY[i];
                if (!PlateSupported(i) || speedSq > SleepSpeed * SleepSpeed)
                {
                    moving = true;
                }
                else
                {
                    mVelX[i] = 0f;
                    mVelY[i] = 0f;
                }

                mPlates[i].anchoredPosition = new Vector2(mPosX[i], mPosY[i]);
            }

            if (!moving)
            {
                mPhysics = false;
            }
        }

        private bool PlateSupported(int i)
        {
            if (mPosY[i] <= FloorY + mRadius[i] + 4f)
            {
                return true;
            }

            for (var j = 0; j < mPlateCount; j++)
            {
                if (j == i || !mAlive[j] || mClearing[j] || mPosY[j] >= mPosY[i])
                {
                    continue;
                }

                var dx = mPosX[j] - mPosX[i];
                var dy = mPosY[j] - mPosY[i];
                var min = mRadius[i] + mRadius[j] + 3f;
                if (dx * dx + dy * dy <= min * min)
                {
                    return true;
                }
            }

            return false;
        }

        private void ClampWalls(int i)
        {
            var r = mRadius[i];
            if (mPosX[i] < -WallX + r)
            {
                mPosX[i] = -WallX + r;
                RestOrBounce(ref mVelX[i], true);
            }
            else if (mPosX[i] > WallX - r)
            {
                mPosX[i] = WallX - r;
                RestOrBounce(ref mVelX[i], false);
            }

            if (mPosY[i] < FloorY + r)
            {
                mPosY[i] = FloorY + r;
                if (mVelY[i] < 0f)
                {
                    if (mVelY[i] < -BounceMin)
                    {
                        mVelY[i] = -mVelY[i] * Bounce;
                        HitSound();
                    }
                    else
                    {
                        mVelY[i] = 0f;
                    }
                }
            }
            else if (mPosY[i] > CeilY - r)
            {
                mPosY[i] = CeilY - r;
                RestOrBounce(ref mVelY[i], false);
            }
        }

        private static void RestOrBounce(ref float vel, bool hitMin)
        {
            if (hitMin)
            {
                if (vel < -BounceMin)
                {
                    vel = -vel * Bounce;
                }
                else if (vel < 0f)
                {
                    vel = 0f;
                }
            }
            else if (vel > BounceMin)
            {
                vel = -vel * Bounce;
            }
            else if (vel > 0f)
            {
                vel = 0f;
            }
        }

        private void ResolvePair(int i, int j)
        {
            var dx = mPosX[j] - mPosX[i];
            var dy = mPosY[j] - mPosY[i];
            var min = mRadius[i] + mRadius[j];
            var distSq = dx * dx + dy * dy;
            if (distSq >= min * min)
            {
                return;
            }

            var dist = Mathf.Sqrt(distSq);
            if (dist < 0.001f)
            {
                dx = 0.01f;
                dy = 0.01f;
                dist = 0.014f;
            }

            var nx = dx / dist;
            var ny = dy / dist;
            var overlap = min - dist - Slop;
            if (overlap > 0f)
            {
                mPosX[i] -= nx * overlap * 0.5f;
                mPosY[i] -= ny * overlap * 0.5f;
                mPosX[j] += nx * overlap * 0.5f;
                mPosY[j] += ny * overlap * 0.5f;
            }

            var rvx = mVelX[j] - mVelX[i];
            var rvy = mVelY[j] - mVelY[i];
            var velN = rvx * nx + rvy * ny;
            if (velN >= 0f)
            {
                return;
            }

            var bounce = velN < -BounceMin ? Bounce : 0f;
            var impulse = -(1f + bounce) * velN * 0.5f;
            mVelX[i] -= impulse * nx;
            mVelY[i] -= impulse * ny;
            mVelX[j] += impulse * nx;
            mVelY[j] += impulse * ny;
            if (bounce > 0f)
            {
                HitSound();
            }
        }

        private void StepBoil()
        {
            var t = Time.time;
            for (var pot = 0; pot < 4; pot++)
            {
                var broth = mBroth[pot];
                if (broth != null)
                {
                    var wave = Mathf.Sin(t * 5.2f + pot * 1.3f);
                    var pulse = 1f + 0.10f * wave;
                    broth.sizeDelta = new Vector2(mBrothW[pot] * pulse, mBrothH[pot] * (1f + 0.14f * wave));
                    broth.anchoredPosition = new Vector2(mBrothX[pot], mBrothY[pot] + 7f * Mathf.Sin(t * 4.4f + pot));
                }

                var garnish = mGarnish[pot];
                if (garnish == null)
                {
                    continue;
                }

                var bob = 16f * Mathf.Sin(t * 5.6f + pot * 1.7f);
                var sway = 10f * Mathf.Sin(t * 3.4f + pot * 0.9f);
                garnish.anchoredPosition = new Vector2(mGarnishX[pot] + sway, mGarnishY[pot] + bob);
                var tilt = (pot % 2 == 0 ? -22f : 12f) + 18f * Mathf.Sin(t * 3.1f + pot);
                garnish.localRotation = Quaternion.Euler(0f, 0f, tilt);
                var scale = 1f + 0.12f * Mathf.Sin(t * 6.2f + pot * 1.1f);
                garnish.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private void HitSound()
        {
            if (mHitCool > 0f)
            {
                return;
            }

            mHitCool = 0.08f;
            mEntry.Audio.PlateHit();
        }

        private void StepClear(float dt)
        {
            for (var i = 0; i < mPlateCount; i++)
            {
                if (!mClearing[i] || mPlates[i] == null)
                {
                    continue;
                }

                mClearT[i] += dt;
                var t = mClearT[i] / 0.28f;
                if (t > 1f)
                {
                    t = 1f;
                }

                var scale = 1f - t;
                mPlates[i].localScale = new Vector3(scale, scale, 1f);
                var image = mPlateImages[i];
                if (image != null)
                {
                    var c = image.color;
                    c.a = 1f - t;
                    image.color = c;
                }

                if (t < 1f)
                {
                    continue;
                }

                mClearing[i] = false;
                mAlive[i] = false;
                mPlates[i].gameObject.SetActive(false);
                mPhysics = true;
            }
        }

        private void StepPotAnim(float dt)
        {
            if (mPotAnim < 0)
            {
                return;
            }

            mPotAnimT += dt;
            if (mPotAnimT < 0.42f)
            {
                return;
            }

            mPotAnim = -1;
            DrawPots(mEntry.Board);
            DrawHeader(mEntry.Board);
            if (mEntry.Board.Won || mEntry.Board.Lost)
            {
                ShowResult(mEntry.Board.Won);
            }
        }

        private void BeginPotAnim(int pot)
        {
            if (pot < 0 || pot > 3)
            {
                DrawPots(mEntry.Board);
                DrawHeader(mEntry.Board);
                return;
            }

            mPotAnim = pot;
            mPotAnimT = 0f;
            var x = PotX[pot];
            if (mEntry.Art.OrderDone != null)
            {
                var done = HuoUi.Picture(mPotLayer, mEntry.Art.OrderDone, Color.white);
                HuoUi.Place(done.rectTransform, x, 668f, 120f, 120f);
            }

            if (mEntry.Art.Star != null)
            {
                var star = HuoUi.Picture(mPotLayer, mEntry.Art.Star, Color.white);
                HuoUi.Place(star.rectTransform, x, 530f, 160f, 160f);
            }

            var lidSprite = mEntry.Art.PotLid != null ? mEntry.Art.PotLid : mEntry.Pixel;
            var lid = HuoUi.Picture(mPotLayer, lidSprite, mEntry.Art.PotLid != null ? Color.white : new Color(0.75f, 0.75f, 0.76f));
            HuoUi.Place(lid.rectTransform, x, 548f, 200f, 172f);
        }

        private int FindPotOfOrder(int order)
        {
            for (var i = 0; i < 4; i++)
            {
                if (mVisibleOrder[i] == order)
                {
                    return i;
                }
            }

            return -1;
        }

        private void OnFood(int plate, int slot)
        {
            if (mEnded || mEntry.Epoch != mEpoch || mPotAnim >= 0 || mFlying)
            {
                return;
            }

            if (plate < 0 || plate >= mPlateCount || mClearing[plate] || !mAlive[plate])
            {
                return;
            }

            if (slot < 0 || slot >= SlotCap)
            {
                return;
            }

            var foodIndex = mSlotIndex[plate * SlotCap + slot];
            if (foodIndex < 0)
            {
                return;
            }

            var board = mEntry.Board;
            var before = board.HoleUsed;
            mDoneBefore = board.DoneOrders;
            var foodId = board.PlateFood(plate, foodIndex);
            var order = -1;
            for (var i = 0; i < board.OrderCount; i++)
            {
                if (board.OrderVisible(i) && board.OrderFood(i) == foodId)
                {
                    order = i;
                    break;
                }
            }

            var result = board.ClickFood(plate, foodIndex);
            if (result == HuoClickResult.None)
            {
                mEntry.Audio.Plate();
                return;
            }

            mEntry.Audio.Food();
            if (result == HuoClickResult.ToPot || result == HuoClickResult.Win)
            {
                mCombo++;
                mEntry.Audio.Pot();
                mEntry.Audio.Combo(mCombo);
                if (result != HuoClickResult.Win)
                {
                    mEntry.Audio.OrderDone();
                }
            }
            else
            {
                mCombo = 0;
            }

            if (board.HoleUsed == board.SlotCount - 1 && board.HoleUsed > before)
            {
                mEntry.Audio.LastHole();
            }

            var platePos = mPlates[plate].anchoredPosition;
            mFlyFrom = new Vector2(platePos.x + FoodX[slot], platePos.y + FoodY[slot]);
            TakeSlot(plate, slot, foodIndex);
            FillPlateFoods(board, plate);
            BeginFly(foodId, result, plate, order, before);
        }

        private void BeginFly(int foodId, HuoClickResult result, int plate, int order, int before)
        {
            StopFly();
            mFlying = true;
            mFlyPlate = plate;
            mFlyOrder = order;
            mFlyBefore = before;
            mFlyResult = result;
            if (order >= 0)
            {
                var pot = FindPotOfOrder(order);
                if (pot < 0)
                {
                    pot = 0;
                }

                mFlyTo = new Vector2(PotX[pot], 530f);
            }
            else
            {
                var slots = mEntry.Board.HoleCap;
                var hole = before;
                if (hole < 0)
                {
                    hole = 0;
                }

                if (hole >= slots)
                {
                    hole = slots - 1;
                }

                var x = (hole - (slots - 1) * 0.5f) * 144f;
                mFlyTo = new Vector2(x, 308f);
            }

            var sprite = mEntry.Art.Food(foodId);
            var icon = HuoUi.Picture(mFlyLayer, sprite != null ? sprite : mEntry.Circle,
                sprite != null ? Color.white : FoodColor(foodId));
            HuoUi.Place(icon.rectTransform, mFlyFrom.x, mFlyFrom.y, 100f, 100f);
            icon.rectTransform.localScale = new Vector3(1.18f, 1.18f, 1f);
            mFlyIcon = icon.rectTransform;

            var spawn = MyGame.G.ActionMgr.CreateAction<MyGame.ActionSpawn>("HuoFly", true);
            var move = MyGame.G.ActionMgr.CreateAction<MyGame.TweenActionUIJump>("HuoFlyMove");
            move.SetTarget(mFlyIcon);
            move.SetJump(90f);
            move.FromTo(mFlyFrom, mFlyTo, MyGame.EEaseType.InQuad, 0.38f);
            spawn.AddAction(move);
            var scale = MyGame.G.ActionMgr.CreateAction<MyGame.TweenActionScale>("HuoFlyScale");
            scale.SetTarget(mFlyIcon);
            scale.FromTo(new Vector3(1.18f, 1.18f, 1f), new Vector3(0.46f, 0.46f, 1f), MyGame.EEaseType.InQuad, 0.38f);
            spawn.AddAction(scale);
            spawn.OnComplete += OnFlyComplete;
            mFlyAction = spawn;
            spawn.Run();
        }

        private void OnFlyComplete()
        {
            mFlyAction = null;
            if (mFlyIcon != null)
            {
                Destroy(mFlyIcon.gameObject);
                mFlyIcon = null;
            }

            mFlying = false;
            if (mEntry == null || mEntry.Epoch != mEpoch)
            {
                return;
            }

            FinishFoodMove();
        }

        private void StopFly()
        {
            if (mFlyAction != null)
            {
                mFlyAction.ClearOnComplete();
                MyGame.G.ActionMgr.DestroyAction(ref mFlyAction);
            }

            if (mFlyIcon != null)
            {
                Destroy(mFlyIcon.gameObject);
                mFlyIcon = null;
            }

            mFlying = false;
        }

        private void OnDestroy()
        {
            StopFly();
        }

        private void FinishFoodMove()
        {
            var board = mEntry.Board;
            DrawHoles(board);
            DrawTip(board);
            DrawHeader(board);

            if (board.PlateSize(mFlyPlate) <= 0 && mAlive[mFlyPlate] && !mClearing[mFlyPlate])
            {
                mClearing[mFlyPlate] = true;
                mClearT[mFlyPlate] = 0f;
                mEntry.Audio.PlateClear();
            }

            if (board.DoneOrders > mDoneBefore)
            {
                BeginPotAnim(FindPotOfOrder(mFlyOrder));
            }
            else
            {
                DrawPots(board);
            }

            if (mFlyResult == HuoClickResult.Win)
            {
                mEnded = true;
                mEntry.MarkCleared();
                mEntry.Audio.Win();
                if (board.DoneOrders <= mDoneBefore)
                {
                    ShowResult(true);
                }
            }
            else if (mFlyResult == HuoClickResult.Lose)
            {
                mEnded = true;
                mEntry.Audio.Fail();
                ShowResult(false);
            }
        }

        private void RefreshBoardViews()
        {
            var board = mEntry.Board;
            DrawHeader(board);
            DrawPots(board);
            DrawHoles(board);
            DrawProps(board);
            DrawTip(board);
            for (var i = 0; i < mPlateCount; i++)
            {
                var has = board.PlateSize(i) > 0;
                if (has && !mAlive[i] && mPlates[i] != null)
                {
                    mAlive[i] = true;
                    mClearing[i] = false;
                    mPlates[i].gameObject.SetActive(true);
                    mPlates[i].localScale = Vector3.one;
                    var image = mPlateImages[i];
                    if (image != null)
                    {
                        image.color = Color.white;
                    }
                }

                if (mPlates[i] != null && mAlive[i])
                {
                    AssignSlots(board, i);
                    FillPlateFoods(board, i);
                }

                if (board.PlateSize(i) <= 0 && mAlive[i] && !mClearing[i])
                {
                    mClearing[i] = true;
                    mClearT[i] = 0f;
                    mEntry.Audio.PlateClear();
                }
            }
        }

        private void UseUnlock()
        {
            if (mEnded || mFlying)
            {
                return;
            }

            if (mEntry.Board.UnlockSlot())
            {
                mEntry.Audio.Item();
                mEntry.Audio.Unlock();
                DrawHoles(mEntry.Board);
                DrawProps(mEntry.Board);
            }
        }

        private void UseClear()
        {
            if (mEnded || mFlying)
            {
                return;
            }

            if (mEntry.Board.ClearHoles())
            {
                mEntry.Audio.Item();
                mEntry.Audio.Clear();
                RefreshBoardViews();
            }
        }

        private void UseShuffle()
        {
            if (mEnded || mFlying)
            {
                return;
            }

            if (mEntry.Board.ShufflePlates(mEntry.Board.Level.Stage * 31 + mEntry.Epoch))
            {
                mEntry.Audio.Item();
                mEntry.Audio.Boom();
                RefreshBoardViews();
            }
        }

        private void UseFinish()
        {
            if (mEnded || mFlying)
            {
                return;
            }

            var board = mEntry.Board;
            mDoneBefore = board.DoneOrders;
            var order = -1;
            for (var i = 0; i < board.OrderCount; i++)
            {
                if (board.OrderVisible(i))
                {
                    order = i;
                    break;
                }
            }

            if (board.FinishOrder())
            {
                mEntry.Audio.Item();
                mEntry.Audio.OrderDone();
                RefreshBoardViews();
                if (board.DoneOrders > mDoneBefore)
                {
                    BeginPotAnim(FindPotOfOrder(order));
                }

                if (board.Won)
                {
                    mEnded = true;
                    mEntry.MarkCleared();
                    mEntry.Audio.Win();
                    if (board.DoneOrders <= mDoneBefore)
                    {
                        ShowResult(true);
                    }
                }
                else if (board.Lost)
                {
                    mEnded = true;
                    mEntry.Audio.Fail();
                    ShowResult(false);
                }
            }
        }

        private void ShowResult(bool win)
        {
            if (mRoot.Find("Result") != null)
            {
                return;
            }

            var mask = new GameObject("Result", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mask.transform.SetParent(mRoot, false);
            HuoUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.5f);
            image.raycastTarget = true;

            Sprite panelSprite = win
                ? (mEntry.Art.Win != null ? mEntry.Art.Win : mEntry.Art.WinTitle)
                : mEntry.Art.LoseBg;
            var panel = HuoUi.Picture(mask.transform, panelSprite != null ? panelSprite : mEntry.Pixel,
                panelSprite != null ? Color.white : new Color(0.98f, 0.94f, 0.86f));
            panel.raycastTarget = true;
            HuoUi.Place(panel.rectTransform, 0f, 40f, 760f, 520f);

            if (win && mEntry.Art.WinIcon != null)
            {
                var icon = HuoUi.Picture(panel.transform, mEntry.Art.WinIcon, Color.white);
                HuoUi.Place(icon.rectTransform, 0f, 120f, 140f, 140f);
            }

            var title = HuoUi.Label(panel.transform, mEntry.Font, win ? "过关" : "空位满了", 52);
            HuoUi.Place(title.rectTransform, 0f, 20f, 500f, 70f);

            if (win && mEntry.HasNext())
            {
                var next = HuoUi.Button(panel.transform, mEntry.Art.GreenBtn != null ? mEntry.Art.GreenBtn : mEntry.Pixel,
                    mEntry.Font, "下一关", 34, Color.white, () =>
                    {
                        mEntry.Audio.Click();
                        mEntry.StartLevel(mEntry.Index + 1);
                    });
                HuoUi.Place((RectTransform)next.transform, 0f, -90f, 280f, 90f);
            }

            var retry = HuoUi.Button(panel.transform, mEntry.Art.BlueBtn != null ? mEntry.Art.BlueBtn : mEntry.Pixel,
                mEntry.Font, "再来一次", 34, Color.white, () =>
                {
                    mEntry.Audio.Retry();
                    mEntry.Restart();
                });
            HuoUi.Place((RectTransform)retry.transform, -160f, -190f, 240f, 80f);

            var home = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "回主页", 32, new Color(0.93f, 0.90f, 0.82f), () =>
            {
                mEntry.Audio.Click();
                mEntry.ShowHome();
            });
            HuoUi.Place((RectTransform)home.transform, 160f, -190f, 240f, 80f);
        }

        private void ShowSettings()
        {
            mEntry.Audio.Click();
            var mask = new GameObject("Settings", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mask.transform.SetParent(mRoot, false);
            HuoUi.Stretch((RectTransform)mask.transform);
            var image = mask.GetComponent<Image>();
            image.sprite = mEntry.Pixel;
            image.color = new Color(0f, 0f, 0f, 0.45f);
            image.raycastTarget = true;

            var panelSprite = mEntry.Art.SettingsBg != null ? mEntry.Art.SettingsBg : mEntry.Pixel;
            var panel = HuoUi.Picture(mask.transform, panelSprite,
                mEntry.Art.SettingsBg != null ? Color.white : new Color(0.98f, 0.96f, 0.90f));
            panel.raycastTarget = true;
            HuoUi.Place(panel.rectTransform, 0f, 40f, 720f, 560f);

            var title = HuoUi.Label(panel.transform, mEntry.Font, "设置", 48);
            HuoUi.Place(title.rectTransform, 0f, 180f, 400f, 60f);

            var musicOn = HuoSave.Data.music != 0;
            var music = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, musicOn ? "音乐 开" : "音乐 关", 34,
                new Color(0.95f, 0.78f, 0.42f), () =>
                {
                    HuoSave.Data.music = HuoSave.Data.music != 0 ? 0 : 1;
                    HuoSave.Save();
                    mEntry.Audio.ApplyMusic();
                    Destroy(mask);
                    ShowSettings();
                });
            HuoUi.Place((RectTransform)music.transform, 0f, 70f, 420f, 80f);

            var soundOn = HuoSave.Data.sound != 0;
            var sound = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, soundOn ? "音效 开" : "音效 关", 34,
                new Color(0.95f, 0.78f, 0.42f), () =>
                {
                    HuoSave.Data.sound = HuoSave.Data.sound != 0 ? 0 : 1;
                    HuoSave.Save();
                    mEntry.Audio.Click();
                    Destroy(mask);
                    ShowSettings();
                });
            HuoUi.Place((RectTransform)sound.transform, 0f, -20f, 420f, 80f);

            var home = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "回主页", 34, new Color(0.93f, 0.90f, 0.82f), () =>
            {
                mEntry.Audio.Click();
                mEntry.ShowHome();
            });
            HuoUi.Place((RectTransform)home.transform, 0f, -110f, 280f, 76f);

            var close = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "关闭", 34, new Color(0.93f, 0.90f, 0.82f), () =>
            {
                mEntry.Audio.Click();
                Destroy(mask);
            });
            HuoUi.Place((RectTransform)close.transform, 0f, -200f, 280f, 76f);
        }

        private static Color FoodColor(int food)
        {
            var h = (food * 37) % 360;
            return Color.HSVToRGB(h / 360f, 0.45f, 0.9f);
        }
    }
}
