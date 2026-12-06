//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 《公交大堵车》主页和选关
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using BusJam.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BusJam.Client
{
    /// <summary>
    /// 主页：标题、开始、选关、声音、回总入口。选关是 6×6 的 36 关。
    /// </summary>
    public sealed class BusJamHomeView : MonoBehaviour
    {
        private BusJamGameEntry mEntry;
        private Text mPlayLabel;
        private Text mSoundLabel;
        private Text mStarsTotal;
        private GameObject mLevelsPanel;
        private RectTransform mGrid;
        private BusJamStage mPreview;

        /// <summary>由入口调用，搭界面</summary>
        public void Init(BusJamGameEntry entry)
        {
            mEntry = entry;
            var root = (RectTransform)transform;
            BusJamUi.Stretch(root);

            BusJamUi.Solid("Background", root, new Color(0.84f, 0.90f, 0.96f));

            BuildPreview(root);
            BuildHeader(root);
            BuildCenter(root);
            BuildLevelsPanel(root);
            Refresh();
        }

        /// <summary>标题和两块大圆，用游戏里的图集画，不额外带图</summary>
        private void BuildPreview(RectTransform root)
        {
            var go = new GameObject("Preview", typeof(RectTransform), typeof(CanvasRenderer));
            var rect = (RectTransform)go.transform;
            rect.SetParent(root, false);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(1080f, 1920f);

            mPreview = go.AddComponent<BusJamStage>();
            mPreview.raycastTarget = false;
            mPreview.SetQuads(PreviewQuads());
        }

        private List<BusJamQuad> PreviewQuads()
        {
            var quads = new List<BusJamQuad>(128);
            var center = new Vector2(0f, 80f);
            quads.Add(new BusJamQuad
            {
                Center = center,
                Size = new Vector2(820f, 460f),
                Angle = 0f,
                Color = new Color(1f, 1f, 1f, 0.55f),
                Shape = BusJamShape.Round,
            });

            for (var i = 0; i < 36; i++)
            {
                var angle = i / 36f * Mathf.PI * 2f;
                var x = Mathf.Cos(angle) * 300f;
                var y = Mathf.Sin(angle) * 160f;
                var color = BusJamUi.Hex(BusJamConst.ColorOf(i % 9));
                quads.Add(new BusJamQuad
                {
                    Center = center + new Vector2(x, y),
                    Size = new Vector2(36f, 28f),
                    Angle = 0f,
                    Color = color,
                    Shape = BusJamShape.Round,
                });
            }

            for (var k = 0; k < 8; k++)
            {
                var color = BusJamUi.Hex(BusJamConst.ColorOf(k % 9));
                quads.Add(new BusJamQuad
                {
                    Center = new Vector2((k - 3.5f) * 108f, -280f),
                    Size = new Vector2(78f, 46f),
                    Angle = 0f,
                    Color = color,
                    Shape = BusJamShape.Round,
                });
            }

            return quads;
        }

        private void BuildHeader(RectTransform root)
        {
            var hub = BusJamUi.Button("Hub", root, "返回", new Color(0.16f, 0.32f, 0.56f, 0.94f), 24,
                MyGame.HubEntry.OpenHub);
            BusJamUi.TopLeft(hub.image.rectTransform, 24f, 24f, 140f, 66f);

            var sound = BusJamUi.Button("Sound", root, "声音开", new Color(0.16f, 0.32f, 0.56f, 0.94f), 22,
                () =>
                {
                    var on = mEntry.ToggleSound();
                    mSoundLabel.text = on ? "声音开" : "声音关";
                    BusJamAudio.Play(BusJamSfx.Click);
                });
            BusJamUi.Place(sound.image.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-24f, -24f), new Vector2(220f, 66f));
            mSoundLabel = sound.transform.Find("Label").GetComponent<Text>();
        }

        private void BuildCenter(RectTransform root)
        {
            var title = BusJamUi.Text("Title", root, "疯狂捡快递", 96, new Color(0.11f, 0.22f, 0.40f),
                TextAnchor.MiddleCenter);
            BusJamUi.TopCenter(title.rectTransform, 170f, 960f, 200f);
            title.fontStyle = FontStyle.Bold;

            var tagline = BusJamUi.Text("Tagline", root, "把包裹送上同色的货车", 34,
                new Color(0.22f, 0.34f, 0.48f), TextAnchor.MiddleCenter);
            BusJamUi.TopCenter(tagline.rectTransform, 360f, 960f, 60f);

            var play = BusJamUi.Button("Play", root, "开始", new Color(0.95f, 0.72f, 0.12f), 54,
                () => { BusJamAudio.Play(BusJamSfx.Click); mEntry.PlayLast(); });
            play.transform.Find("Label").GetComponent<Text>().color = new Color(0.28f, 0.18f, 0.02f);
            BusJamUi.BottomCenter(play.image.rectTransform, 380f, 620f, 132f);
            mPlayLabel = BusJamUi.Text("Sub", play.transform, "第 1 关", 26, new Color(0.28f, 0.18f, 0.02f, 0.85f));
            BusJamUi.Place(mPlayLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 16f), new Vector2(560f, 34f));

            var levels = BusJamUi.Button("Levels", root, "选关", new Color(0.20f, 0.46f, 0.86f), 36,
                () => { BusJamAudio.Play(BusJamSfx.Click); ShowLevels(true); });
            BusJamUi.BottomCenter(levels.image.rectTransform, 226f, 620f, 104f);

            var footer = BusJamUi.Text("Footer", root,
                "8 个月台全开  ·  重分拣、优先、撤销不限次数  ·  无广告", 24,
                new Color(0.30f, 0.37f, 0.46f), TextAnchor.MiddleCenter);
            BusJamUi.BottomCenter(footer.rectTransform, 56f, 980f, 34f);
        }

        private void BuildLevelsPanel(RectTransform root)
        {
            var panel = BusJamUi.Solid("LevelsPanel", root, new Color(0.04f, 0.08f, 0.14f, 0.62f), true);
            BusJamUi.Stretch(panel.rectTransform);
            mLevelsPanel = panel.gameObject;

            var card = BusJamUi.Image("Card", panel.transform, BusJamArt.Round, new Color(0.97f, 0.98f, 1f));
            BusJamUi.Center(card.rectTransform, 0f, 980f, 1180f);

            var title = BusJamUi.Text("Title", card.transform, "选关", 54, new Color(0.11f, 0.18f, 0.30f));
            BusJamUi.TopCenter(title.rectTransform, 42f, 600f, 70f);

            mStarsTotal = BusJamUi.Text("Stars", card.transform, "星星 0 / 108", 30,
                new Color(0.95f, 0.62f, 0.05f));
            BusJamUi.TopCenter(mStarsTotal.rectTransform, 112f, 600f, 40f);

            mGrid = BusJamUi.Rect("Grid", card.transform);
            BusJamUi.Place(mGrid, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -40f), new Vector2(960f, 900f));

            var back = BusJamUi.Button("Back", card.transform, "返回", new Color(0.22f, 0.30f, 0.42f), 26,
                () => { BusJamAudio.Play(BusJamSfx.Click); ShowLevels(false); });
            BusJamUi.BottomCenter(back.image.rectTransform, 34f, 320f, 84f);

            mLevelsPanel.SetActive(false);
        }

        /// <summary>打开/关闭选关，每次打开重排格子</summary>
        public void ShowLevels(bool show)
        {
            mLevelsPanel.SetActive(show);
            if (show)
            {
                RebuildGrid();
                RefreshStars();
            }
        }

        private void RebuildGrid()
        {
            for (var i = mGrid.childCount - 1; i >= 0; i--)
            {
                Destroy(mGrid.GetChild(i).gameObject);
            }

            const float cell = 138f;
            const float gap = 10f;
            var count = mEntry.Levels.Count;
            for (var i = 0; i < count; i++)
            {
                var index = i;
                var row = i / 6;
                var col = i % 6;
                var unlocked = BusJamSave.IsUnlocked(i);
                var color = unlocked
                    ? new Color(1f, 1f, 1f, 1f)
                    : new Color(0.78f, 0.81f, 0.86f, 0.65f);
                var button = BusJamUi.Button("Level" + (i + 1), mGrid, string.Empty, color, 40, null);
                BusJamUi.Place(button.image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2((col - 2.5f) * (cell + gap), (2.5f - row) * (cell + gap)),
                    new Vector2(cell, cell));

                var number = BusJamUi.Text("Number", button.transform, (i + 1).ToString(), 44,
                    unlocked ? new Color(0.14f, 0.22f, 0.34f) : new Color(0.45f, 0.49f, 0.55f));
                BusJamUi.Place(number.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(0f, 16f), new Vector2(cell - 12f, 50f));

                var stars = BusJamSave.StarsOf(i);
                var starText = BusJamUi.Text("Stars", button.transform, Stars(stars), 22,
                    unlocked ? new Color(0.95f, 0.62f, 0.05f) : new Color(0.55f, 0.58f, 0.63f));
                BusJamUi.Place(starText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(0f, 12f), new Vector2(cell - 10f, 26f));

                if (unlocked)
                {
                    button.onClick.AddListener(() =>
                    {
                        BusJamAudio.Play(BusJamSfx.Click);
                        mEntry.StartLevel(index);
                    });
                }
            }
        }

        private static string Stars(int stars)
        {
            switch (stars)
            {
                case 3:
                    return "***";
                case 2:
                    return "**-";
                case 1:
                    return "*--";
                default:
                    return "---";
            }
        }

        private void Refresh()
        {
            if (mEntry == null || mEntry.Levels.Count == 0)
            {
                return;
            }

            var index = BusJamSave.Data != null ? BusJamSave.Data.last : 0;
            index = Mathf.Clamp(index, 0, mEntry.Levels.Count - 1);
            mPlayLabel.text = "第 " + mEntry.Levels[index].Number + " 关";
            mSoundLabel.text = BusJamSave.Sound ? "声音开" : "声音关";
            RefreshStars();
        }

        private void RefreshStars()
        {
            if (mStarsTotal == null || mEntry == null)
            {
                return;
            }

            var total = 0;
            for (var i = 0; i < mEntry.Levels.Count; i++)
            {
                total += BusJamSave.StarsOf(i);
            }

            mStarsTotal.text = "星星 " + total + " / " + mEntry.Levels.Count * 3;
        }
    }
}
