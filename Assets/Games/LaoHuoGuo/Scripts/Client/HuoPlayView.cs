//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊局内。点盘子面上的食材，对上订单进锅，其余进空位
//---

using LaoHuoGuo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace LaoHuoGuo.Client
{

    /// <summary>一关的画面。点一次按盘面重画。</summary>
    public sealed class HuoPlayView : MonoBehaviour
    {

        private HuoEntry mEntry;
        private int mEpoch;
        private RectTransform mRoot;
        private Text mTip;
        private int mCombo;
        private bool mEnded;

        /// <summary>搭界面并画出这一关。</summary>
        public void Init(HuoEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            mRoot = (RectTransform)transform;
            HuoUi.Stretch(mRoot);
            mCombo = 0;
            mEnded = false;
            Draw();
            entry.Audio.NewPlate();
            entry.Audio.Guide(entry.Board.Level.Stage);
        }

        private void Draw()
        {
            for (var i = mRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(mRoot.GetChild(i).gameObject);
            }

            var entry = mEntry;
            var board = entry.Board;
            var font = entry.Font;
            var bgSprite = entry.Art.PlayBg != null ? entry.Art.PlayBg : entry.Pixel;
            var bg = HuoUi.Picture(mRoot, bgSprite, entry.Art.PlayBg != null ? Color.white : new Color(0.35f, 0.14f, 0.10f), false);
            HuoUi.Stretch(bg.rectTransform);

            var backSprite = entry.Art.Back != null ? entry.Art.Back : entry.Pixel;
            var back = HuoUi.Button(mRoot, backSprite, font, entry.Art.Back != null ? string.Empty : "返回", 28,
                entry.Art.Back != null ? Color.white : new Color(0.93f, 0.90f, 0.82f), () =>
                {
                    entry.Audio.Click();
                    entry.ShowHome();
                });
            HuoUi.Place((RectTransform)back.transform, -440f, 860f, 110f, 110f);

            var settingsSprite = entry.Art.PlaySettings != null ? entry.Art.PlaySettings : entry.Pixel;
            var settings = HuoUi.Button(mRoot, settingsSprite, font, entry.Art.PlaySettings != null ? string.Empty : "设置", 28,
                entry.Art.PlaySettings != null ? Color.white : new Color(0.93f, 0.90f, 0.82f), ShowSettings);
            HuoUi.Place((RectTransform)settings.transform, 440f, 860f, 110f, 110f);

            if (entry.Art.StageBg != null)
            {
                var stageBg = HuoUi.Picture(mRoot, entry.Art.StageBg, Color.white);
                HuoUi.Place(stageBg.rectTransform, 0f, 860f, 280f, 90f);
            }

            var stage = HuoUi.Label(mRoot, font, "第 " + board.Level.Stage + " 关", 40);
            stage.color = Color.white;
            HuoUi.Place(stage.rectTransform, 0f, 860f, 280f, 50f);

            DrawOrders(board, font);
            DrawPlates(board);
            DrawHoles(board);
            DrawProps(board, font);

            mTip = HuoUi.Label(mRoot, font, TipText(board), 28);
            mTip.color = new Color(1f, 0.94f, 0.82f);
            HuoUi.Place(mTip.rectTransform, 0f, -620f, 960f, 40f);

            if (board.Won || board.Lost)
            {
                ShowResult(board.Won);
            }
        }

        private void DrawOrders(HuoBoard board, Font font)
        {
            var potSprite = mEntry.Art.Pot != null ? mEntry.Art.Pot : mEntry.Art.PotPlain;
            if (potSprite == null)
            {
                potSprite = mEntry.Pixel;
            }

            var pot = HuoUi.Picture(mRoot, potSprite, mEntry.Art.Pot != null || mEntry.Art.PotPlain != null ? Color.white : new Color(0.7f, 0.2f, 0.12f));
            HuoUi.Place(pot.rectTransform, 0f, 620f, 420f, 260f);

            var shown = 0;
            for (var i = 0; i < board.OrderCount && shown < board.VisibleOrders; i++)
            {
                if (!board.OrderVisible(i))
                {
                    continue;
                }

                var x = (shown - (board.VisibleOrders - 1) * 0.5f) * 220f;
                var cardSprite = mEntry.Art.Order(shown);
                var card = HuoUi.Picture(mRoot, cardSprite != null ? cardSprite : mEntry.Pixel,
                    cardSprite != null ? Color.white : new Color(0.96f, 0.90f, 0.78f));
                HuoUi.Place(card.rectTransform, x, 430f, 200f, 150f);
                var food = board.OrderFood(i);
                var foodSprite = mEntry.Art.Food(food);
                var icon = HuoUi.Picture(mRoot, foodSprite != null ? foodSprite : mEntry.Circle,
                    foodSprite != null ? Color.white : new Color(0.85f, 0.45f, 0.22f));
                HuoUi.Place(icon.rectTransform, x, 445f, 90f, 90f);
                var left = HuoUi.Label(mRoot, font, "x" + board.OrderLeft(i), 28);
                left.color = new Color(0.35f, 0.16f, 0.08f);
                HuoUi.Place(left.rectTransform, x, 385f, 120f, 36f);
                shown++;
            }
        }

        private void DrawPlates(HuoBoard board)
        {
            var count = board.PlateCount;
            var cols = count <= 6 ? 3 : 4;
            var rows = (count + cols - 1) / cols;
            var cellW = cols == 3 ? 280f : 230f;
            var cellH = 200f;
            var originY = 160f;
            for (var i = 0; i < count; i++)
            {
                var plate = i;
                var col = i % cols;
                var row = i / cols;
                var x = (col - (cols - 1) * 0.5f) * cellW;
                var y = originY - row * cellH;
                var plateSprite = mEntry.Art.Plate(i);
                var button = HuoUi.Button(mRoot, plateSprite != null ? plateSprite : mEntry.Circle, mEntry.Font, string.Empty, 20,
                    plateSprite != null ? Color.white : new Color(0.92f, 0.88f, 0.80f), () => OnPlate(plate));
                HuoUi.Place((RectTransform)button.transform, x, y, 180f, 180f);

                var size = board.PlateSize(i);
                var show = size < 4 ? size : 4;
                for (var k = 0; k < show; k++)
                {
                    var food = board.PlateFood(i, size - show + k);
                    var sprite = mEntry.Art.Food(food);
                    var icon = HuoUi.Picture(button.transform, sprite != null ? sprite : mEntry.Circle,
                        sprite != null ? Color.white : FoodColor(food));
                    var lift = (k - (show - 1) * 0.5f) * 10f;
                    HuoUi.Place(icon.rectTransform, lift, 8f + k * 8f, 78f, 78f);
                }

                if (size > 0 && mEntry.Art.Cover != null && board.Level.Stage >= 20 && size >= 4)
                {
                    var cover = HuoUi.Picture(button.transform, mEntry.Art.Cover, new Color(1f, 1f, 1f, 0.55f));
                    HuoUi.Place(cover.rectTransform, 0f, 10f, 150f, 90f);
                }
            }
        }

        private void DrawHoles(HuoBoard board)
        {
            var slots = board.HoleCap;
            for (var i = 0; i < slots; i++)
            {
                var x = (i - (slots - 1) * 0.5f) * 130f;
                var locked = i >= board.SlotCount;
                var holeSprite = mEntry.Art.Hole(i);
                var hole = HuoUi.Picture(mRoot, holeSprite != null ? holeSprite : mEntry.Circle,
                    locked ? new Color(1f, 1f, 1f, 0.35f) : (holeSprite != null ? Color.white : new Color(0.85f, 0.80f, 0.72f)));
                HuoUi.Place(hole.rectTransform, x, -430f, 110f, 110f);
                if (locked)
                {
                    continue;
                }

                var food = board.HoleFood(i);
                if (food <= 0)
                {
                    continue;
                }

                var sprite = mEntry.Art.Food(food);
                var icon = HuoUi.Picture(mRoot, sprite != null ? sprite : mEntry.Circle,
                    sprite != null ? Color.white : FoodColor(food));
                HuoUi.Place(icon.rectTransform, x, -430f, 78f, 78f);
            }
        }

        private void DrawProps(HuoBoard board, Font font)
        {
            DrawProp(-360f, mEntry.Art.PropUnlock, "解锁空位", board.UnlockLeft, font, UseUnlock);
            DrawProp(-120f, mEntry.Art.PropClear, "清空空位", board.ClearLeft, font, UseClear);
            DrawProp(120f, mEntry.Art.PropShuffle, "重新上菜", board.ShuffleLeft, font, UseShuffle);
            DrawProp(360f, mEntry.Art.PropFinish, "完成订单", board.FinishLeft, font, UseFinish);
        }

        private void DrawProp(float x, Sprite sprite, string title, int left, Font font, UnityEngine.Events.UnityAction click)
        {
            var button = HuoUi.Button(mRoot, sprite != null ? sprite : mEntry.Pixel, font, sprite != null ? string.Empty : title, 22,
                left > 0 ? (sprite != null ? Color.white : new Color(0.93f, 0.82f, 0.55f)) : new Color(0.7f, 0.7f, 0.7f, 0.8f), click);
            HuoUi.Place((RectTransform)button.transform, x, -780f, 120f, 120f);
            var label = HuoUi.Label(mRoot, font, title, 22);
            label.color = Color.white;
            HuoUi.Place(label.rectTransform, x, -860f, 160f, 30f);
        }

        private void OnPlate(int plate)
        {
            if (mEnded || mEntry.Epoch != mEpoch)
            {
                return;
            }

            var board = mEntry.Board;
            var before = board.HoleUsed;
            var result = board.ClickPlate(plate);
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
                if (result == HuoClickResult.Triple)
                {
                    mEntry.Audio.Clear();
                }
            }

            if (board.HoleUsed == board.SlotCount - 1 && board.HoleUsed > before)
            {
                mEntry.Audio.LastHole();
            }

            if (result == HuoClickResult.Win)
            {
                mEnded = true;
                mEntry.MarkCleared();
                mEntry.Audio.Win();
            }
            else if (result == HuoClickResult.Lose)
            {
                mEnded = true;
                mEntry.Audio.Fail();
            }

            Draw();
        }

        private void UseUnlock()
        {
            if (mEnded)
            {
                return;
            }

            if (mEntry.Board.UnlockSlot())
            {
                mEntry.Audio.Item();
                mEntry.Audio.Unlock();
                Draw();
            }
        }

        private void UseClear()
        {
            if (mEnded)
            {
                return;
            }

            if (mEntry.Board.ClearHoles())
            {
                mEntry.Audio.Item();
                mEntry.Audio.Clear();
                Draw();
            }
        }

        private void UseShuffle()
        {
            if (mEnded)
            {
                return;
            }

            if (mEntry.Board.ShufflePlates(mEntry.Board.Level.Stage * 31 + mEntry.Epoch))
            {
                mEntry.Audio.Item();
                mEntry.Audio.Boom();
                Draw();
            }
        }

        private void UseFinish()
        {
            if (mEnded)
            {
                return;
            }

            if (mEntry.Board.FinishOrder())
            {
                mEntry.Audio.Item();
                mEntry.Audio.OrderDone();
                if (mEntry.Board.Won)
                {
                    mEnded = true;
                    mEntry.MarkCleared();
                    mEntry.Audio.Win();
                }

                Draw();
            }
        }

        private void ShowResult(bool win)
        {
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
            HuoUi.Place((RectTransform)retry.transform, win && mEntry.HasNext() ? -160f : 0f, -190f, 240f, 80f);

            var home = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "回主页", 32, new Color(0.93f, 0.90f, 0.82f), () =>
            {
                mEntry.Audio.Click();
                mEntry.ShowHome();
            });
            HuoUi.Place((RectTransform)home.transform, win && mEntry.HasNext() ? 160f : 0f, win && mEntry.HasNext() ? -190f : -190f, 240f, 80f);
            if (!(win && mEntry.HasNext()))
            {
                HuoUi.Place((RectTransform)home.transform, 160f, -190f, 240f, 80f);
                HuoUi.Place((RectTransform)retry.transform, -160f, -190f, 240f, 80f);
            }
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
            HuoUi.Place(panel.rectTransform, 0f, 40f, 720f, 520f);

            var title = HuoUi.Label(panel.transform, mEntry.Font, "设置", 48);
            HuoUi.Place(title.rectTransform, 0f, 160f, 400f, 60f);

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
            HuoUi.Place((RectTransform)music.transform, 0f, 50f, 420f, 80f);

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
            HuoUi.Place((RectTransform)sound.transform, 0f, -50f, 420f, 80f);

            var close = HuoUi.Button(panel.transform, mEntry.Pixel, mEntry.Font, "关闭", 34, new Color(0.93f, 0.90f, 0.82f), () =>
            {
                mEntry.Audio.Click();
                Destroy(mask);
            });
            HuoUi.Place((RectTransform)close.transform, 0f, -160f, 280f, 76f);
        }

        private static string TipText(HuoBoard board)
        {
            if (board.Won)
            {
                return "完成订单即可通关";
            }

            if (board.Lost)
            {
                return "只剩一个空位了";
            }

            if (board.HoleUsed >= board.SlotCount - 1)
            {
                return "只剩一个空位了";
            }

            return "点订单上的食材。对不上的进空位，三个相同就消掉。";
        }

        private static Color FoodColor(int food)
        {
            var h = (food * 37) % 360;
            return Color.HSVToRGB(h / 360f, 0.45f, 0.9f);
        }
    }
}
