//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》启动页：原版底图、标题和进度条
//---------------------------------------------------------------------------------------

using UnityEngine;
using UnityEngine.UI;

namespace Tzxc.Client
{
    /// <summary>
    /// 进主页前的加载页。实例挂在入口的 Root 下，CloseViews 时一起拆掉。
    /// </summary>
    public sealed class TzxcLoadingView : MonoBehaviour
    {
        private static readonly string[] PercentText = BuildPercentText();

        private Image mFill;
        private Text mPercentText;
        private int mPercent = -1;

        /// <summary>
        /// 预制里已经有架子时只按屏幕重铺底图并接上进度。
        /// </summary>
        public void Open(TzxcGameEntry entry)
        {
            if (transform.Find("Stage") == null)
            {
                BuildShell();
            }

            var canvas = entry.ReferenceSize();
            var background = transform.Find("Background");
            if (background != null)
            {
                var image = background.GetComponent<Image>();
                Cover(image.rectTransform, image.sprite, canvas.x, canvas.y);
            }

            var fill = TzxcUi.FindNamed(transform, "Fill");
            mFill = fill != null ? fill.GetComponent<Image>() : null;
            var percent = TzxcUi.FindNamed(transform, "Percent");
            mPercentText = percent != null ? percent.GetComponent<Text>() : null;
            mPercent = -1;
            SetProgress(0f);
        }

        /// <summary>
        /// 搭加载页架子。编辑器把它存成预制。
        /// </summary>
        public void BuildShell()
        {
            var full = (RectTransform)transform;
            full.anchorMin = Vector2.zero;
            full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero;
            full.offsetMax = Vector2.zero;
            full.localScale = Vector3.one;

            var background = TzxcUi.Image("Background", full, "loading_bg", Color.white);
            Cover(background.rectTransform, background.sprite, 1080f, 1920f);

            var stage = TzxcUi.Rect("Stage", full);
            stage.anchorMin = new Vector2(0.5f, 0.5f);
            stage.anchorMax = new Vector2(0.5f, 0.5f);
            stage.pivot = new Vector2(0.5f, 0.5f);
            stage.anchoredPosition = Vector2.zero;
            stage.sizeDelta = new Vector2(1080f, 1920f);

            var slogan = TzxcUi.Image("Slogan", stage, "loading_slogan", Color.white);
            slogan.preserveAspect = true;
            TzxcUi.Center(slogan.rectTransform, 540f, 349f, 675f, 439f);

            var track = TzxcUi.Image("Track", stage, "loading_bar_track", Color.white);
            TzxcUi.Center(track.rectTransform, 540f, 1657f, 786f, 66f);

            var fill = TzxcUi.Image("Fill", stage, "loading_bar", Color.white);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;
            TzxcUi.Center(fill.rectTransform, 540f, 1657f, 786f, 66f);

            var percent = TzxcUi.OutlinedText("Percent", stage, PercentText[0], 38, Color.white);
            var outline = percent.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = new Color(36f / 255f, 40f / 255f, 59f / 255f, 1f);
            }

            TzxcUi.Center(percent.rectTransform, 540f, 1657f, 200f, 66f);
        }

        public void SetProgress(float progress)
        {
            var percent = Mathf.Clamp(Mathf.RoundToInt(progress * 100f), 0, 100);
            if (mFill != null)
            {
                mFill.fillAmount = percent / 100f;
            }

            if (percent == mPercent || mPercentText == null)
            {
                return;
            }

            mPercent = percent;
            mPercentText.text = PercentText[percent];
        }

        private static void Cover(RectTransform rect, Sprite sprite, float canvasW, float canvasH)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            var width = 720f;
            var height = 1440f;
            if (sprite != null && sprite.rect.height > 1f)
            {
                width = sprite.rect.width;
                height = sprite.rect.height;
            }

            var scale = Mathf.Max(canvasW / width, canvasH / height);
            rect.sizeDelta = new Vector2(width * scale, height * scale);
        }

        private static string[] BuildPercentText()
        {
            var values = new string[101];
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = i.ToString() + "%";
            }

            return values;
        }
    }
}
