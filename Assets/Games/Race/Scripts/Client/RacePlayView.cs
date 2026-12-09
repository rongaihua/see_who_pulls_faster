//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-09
// Desc: 一场竞速的画面。赛道搭一次，车按入口的那一拍走
//---

using Race.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Race.Client
{

    /// <summary>
    /// 一场的画面。车的位置只读入口那四辆，这里只挪图片。
    /// 换场时入口会拆掉这个界面。
    /// </summary>
    public sealed class RacePlayView : MonoBehaviour
    {

        private const float BoardX = 0f;
        private const float BoardY = 30f;
        private const float FitW = 1560f;
        private const float FitH = 680f;

        private static readonly Color[] CarColor =
        {
            new Color(0.92f, 0.22f, 0.16f),
            new Color(0.2f, 0.45f, 0.85f),
            new Color(0.95f, 0.75f, 0.15f),
            new Color(0.25f, 0.7f, 0.35f)
        };

        private RaceEntry mEntry;
        private int mEpoch;
        private float mAcc;
        private float mScale;
        private float mOriginX;
        private float mOriginY;
        private Image[] mCars;
        private Text mStatus;
        private int mShownLap = -1;
        private int mShownPlace;
        private int mShownTenth = -1;
        private bool mShownOver;

        /// <summary>按这一条赛道把路面和四辆车摆好。</summary>
        public void Init(RaceEntry entry)
        {
            mEntry = entry;
            mEpoch = entry.Epoch;
            RaceArt.Load();
            var font = entry.Font;
            var sprite = entry.Sprite;
            var track = entry.Track;
            Fit(track);
            Backdrop(sprite);

            mStatus = RaceUi.Label(transform, font, string.Empty, 40);
            RaceUi.Place(mStatus.rectTransform, 0f, 490f, 900f, 44f);
            var hint = RaceUi.Label(transform, font, "按住转向。按住刹车。松手就是油门。", 28);
            RaceUi.Place(hint.rectTransform, 0f, 445f, 900f, 32f);

            DrawRoad(track, sprite);
            mCars = new Image[RaceSim.CarCount];
            var length = 28f * mScale;
            var width = 16f * mScale;
            if (length < 18f)
            {
                length = 18f;
            }

            if (width < 12f)
            {
                width = 12f;
            }

            for (var i = 0; i < mCars.Length; i++)
            {
                var art = RaceArt.Car(i);
                var color = i < CarColor.Length ? CarColor[i] : Color.white;
                var image = RaceUi.Block(transform, art != null ? art : sprite, art != null ? Color.white : color);
                var carH = width;
                if (art != null && art.rect.width > 1f)
                {
                    carH = length * art.rect.height / art.rect.width;
                }

                RaceUi.Place(image.rectTransform, 0f, 0f, length, carH);
                mCars[i] = image;
            }

            var left = RaceUi.Button(transform, sprite, font, "左转", 36, new Color(0.18f, 0.28f, 0.42f), null);
            RaceUi.Place(left.GetComponent<RectTransform>(), -620f, -470f, 240f, 88f);
            left.gameObject.AddComponent<RaceHold>().Init(entry.HoldLeft);

            var right = RaceUi.Button(transform, sprite, font, "右转", 36, new Color(0.18f, 0.28f, 0.42f), null);
            RaceUi.Place(right.GetComponent<RectTransform>(), 620f, -470f, 240f, 88f);
            right.gameObject.AddComponent<RaceHold>().Init(entry.HoldRight);

            var brake = RaceUi.Button(transform, sprite, font, "刹车", 36, new Color(0.42f, 0.2f, 0.14f), null);
            RaceUi.Place(brake.GetComponent<RectTransform>(), 0f, -470f, 240f, 88f);
            brake.gameObject.AddComponent<RaceHold>().Init(entry.HoldBrake);

            var again = RaceUi.Button(transform, sprite, font, "重开这场", 32, new Color(0.45f, 0.16f, 0.13f),
                entry.Restart);
            RaceUi.Place(again.GetComponent<RectTransform>(), -700f, 470f, 280f, 72f);
            var home = RaceUi.Button(transform, sprite, font, "主页", 32, new Color(0.22f, 0.26f, 0.28f),
                entry.ShowHome);
            RaceUi.Place(home.GetComponent<RectTransform>(), 700f, 470f, 280f, 72f);
            Note();
            PlaceCars();
        }

        private void Update()
        {
            if (mEntry == null || mEntry.Epoch != mEpoch || !mEntry.Playing)
            {
                return;
            }

            if (!mEntry.Over)
            {
                mAcc += Time.deltaTime;
                var steps = 0;
                while (mAcc >= RaceSim.TickDt && steps < 4)
                {
                    mAcc -= RaceSim.TickDt;
                    if (mEntry.Epoch != mEpoch)
                    {
                        return;
                    }

                    mEntry.Tick();
                    steps++;
                }

                if (steps == 4 && mAcc > RaceSim.TickDt)
                {
                    mAcc = RaceSim.TickDt;
                }
            }

            Note();
            PlaceCars();
        }

        private void Fit(RaceTrack track)
        {
            var w = track.MaxX - track.MinX;
            var h = track.MaxY - track.MinY;
            if (w < 1f)
            {
                w = 1f;
            }

            if (h < 1f)
            {
                h = 1f;
            }

            var sx = FitW / w;
            var sy = FitH / h;
            mScale = sx < sy ? sx : sy;
            mOriginX = (track.MinX + track.MaxX) * 0.5f;
            mOriginY = (track.MinY + track.MaxY) * 0.5f;
        }

        private void Backdrop(Sprite sprite)
        {
            var art = RaceArt.Grass;
            var image = RaceUi.Block(transform, art != null ? art : sprite,
                art != null ? Color.white : new Color(0.18f, 0.42f, 0.2f));
            if (art != null)
            {
                image.type = Image.Type.Tiled;
            }

            RaceUi.Stretch(image.rectTransform);
        }

        private void DrawRoad(RaceTrack track, Sprite sprite)
        {
            var asphalt = RaceArt.Asphalt;
            var roadSprite = asphalt != null ? asphalt : sprite;
            var road = asphalt != null ? Color.white : new Color(0.22f, 0.24f, 0.28f);
            var line = new Color(0.86f, 0.84f, 0.7f, 0.7f);
            var thick = track.Width * mScale;
            var mark = thick * 0.08f;
            if (mark < 4f)
            {
                mark = 4f;
            }

            var count = track.Count;
            for (var i = 0; i < count; i++)
            {
                var j = i + 1;
                if (j >= count)
                {
                    j = 0;
                }

                var x0 = track.X[i];
                var y0 = track.Y[i];
                var x1 = track.X[j];
                var y1 = track.Y[j];
                var dx = x1 - x0;
                var dy = y1 - y0;
                var len = Mathf.Sqrt(dx * dx + dy * dy) * mScale + 3f;
                var ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                Map((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, out var sx, out var sy);
                var slab = RaceUi.Block(transform, roadSprite, road);
                if (asphalt != null)
                {
                    slab.type = Image.Type.Tiled;
                }

                RaceUi.Place(slab.rectTransform, sx, sy, len, thick);
                slab.rectTransform.localEulerAngles = new Vector3(0f, 0f, ang);
                var mid = RaceUi.Block(transform, sprite, line);
                RaceUi.Place(mid.rectTransform, sx, sy, len, mark);
                mid.rectTransform.localEulerAngles = new Vector3(0f, 0f, ang);
            }

            var fx = track.X[1] - track.X[0];
            var fy = track.Y[1] - track.Y[0];
            Map(track.X[0], track.Y[0], out var lx, out var ly);
            var start = RaceUi.Block(transform, sprite, Color.white);
            RaceUi.Place(start.rectTransform, lx, ly, thick, 8f);
            start.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(fy, fx) * Mathf.Rad2Deg + 90f);
        }

        private void PlaceCars()
        {
            var cars = mEntry.Cars;
            var n = cars.Length < mCars.Length ? cars.Length : mCars.Length;
            for (var i = 0; i < n; i++)
            {
                var car = cars[i];
                Map(car.X, car.Y, out var x, out var y);
                var rect = mCars[i].rectTransform;
                rect.anchoredPosition = new Vector2(x, y);
                rect.localEulerAngles = new Vector3(0f, 0f, car.Angle * Mathf.Rad2Deg);
            }
        }

        private void Note()
        {
            var over = mEntry.Over;
            var car = mEntry.Cars[0];
            var tenth = (int)(mEntry.Time * 10f);
            var lap = car.Lap + 1;
            if (lap > RaceTrack.Laps)
            {
                lap = RaceTrack.Laps;
            }

            var place = mEntry.Place();
            if (tenth == mShownTenth && lap == mShownLap && place == mShownPlace && over == mShownOver)
            {
                return;
            }

            mShownTenth = tenth;
            mShownLap = lap;
            mShownPlace = place;
            mShownOver = over;
            if (over && !car.Finished)
            {
                mStatus.text = "超时";
                return;
            }

            if (over)
            {
                mStatus.text = "第 " + place + " 名，" + mEntry.Time.ToString("0.0") + " 秒";
                return;
            }

            mStatus.text = "第 " + lap + " 圈  第 " + place + " 名  " + mEntry.Time.ToString("0.0");
        }

        private void Map(float x, float y, out float sx, out float sy)
        {
            sx = (x - mOriginX) * mScale + BoardX;
            sy = (y - mOriginY) * mScale + BoardY;
        }
    }
}
