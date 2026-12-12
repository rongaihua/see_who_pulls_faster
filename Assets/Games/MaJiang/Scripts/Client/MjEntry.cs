//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 大众麻将入口。单机是你和三家电脑，累计分在一局结束时才写入
//---

using System.Collections;
using MaJiang.Common;
using MyGame;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MaJiang.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。打开时锁横屏，画布按 1920×1080。
    /// 主页分单机和局域网。半局退出不写存档。
    /// </summary>
    public sealed class MjEntry : MonoBehaviour
    {

        private const float kWidth = 1920f;

        private const float kHeight = 1080f;

        private Texture2D mPixel;

        private Sprite mSprite;

        private Font mFont;

        private RectTransform mCanvas;

        private UnityEngine.GameObject mHome;

        private UnityEngine.GameObject mPlay;

        private MjTable mTable;

        private MjPlayView mView;

        private readonly int[] mBook = new int[MjTile.SeatCount];

        private readonly int[] mMark = new int[MjTile.SeatCount];

        private System.Random mRandom;

        private MjLan mLan;

        private readonly MjLook mLook = new MjLook();

        private readonly int[] mShown = new int[MjTile.SeatCount];

        private int mScreen;

        private bool mPaint;

        private Text mStatus;

        private InputField mNameField;

        private Coroutine mLoop;

        private bool mBusy;

        private bool mSettled;

        private string mNote = "";

        private string mHomeNote = "";

        private void Awake()
        {
            HubEntry.UseLandscape();
            G.Init();
            MjSave.Load();
            mRandom = new System.Random();
            mLan = new MjLan();
            mLan.Bind(mRandom, OnLan, OnLanDead);
            if (G.IsReady)
            {
                G.Events.On<NetPacket>(OnPacket);
                G.Events.On<NetConnected>(OnConnected);
                G.Events.On<NetFailed>(OnFailed);
                G.Events.On<NetPeerClosed>(OnClosed);
            }
            mFont = Resources.Load<Font>("SeeWho/Fonts/AlimamaFangYuanTiVF_Thin");
            if (mFont == null)
            {
                mFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            mPixel = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var fill = new Color32(255, 255, 255, 255);
            var pixels = new Color32[16];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = fill;
            }

            mPixel.SetPixels32(pixels);
            mPixel.Apply(false, true);
            mSprite = Sprite.Create(mPixel, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
            SetupCamera();
            mCanvas = SetupCanvas();
            mView = new MjPlayView();
            mView.Bind(Leave, Again, Discard, Act);
            MjAudio.Bind(gameObject);
            ReadBook();
            ShowHome();
        }

        private void OnDestroy()
        {
            if (G.IsReady)
            {
                G.Events.Off<NetPacket>(OnPacket);
                G.Events.Off<NetConnected>(OnConnected);
                G.Events.Off<NetFailed>(OnFailed);
                G.Events.Off<NetPeerClosed>(OnClosed);
            }

            if (mLan != null)
            {
                mLan.Stop();
            }

            if (mSprite != null)
            {
                Destroy(mSprite);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }

            G.Destroy();
        }

        private void Update()
        {
            if (!G.IsReady)
            {
                return;
            }

            var ms = (int)(Time.unscaledDeltaTime * 1000f);
            if (ms < 1)
            {
                ms = 1;
            }

            G.App.Update(ms);
            if (mLan != null && mLan.IsHost)
            {
                mLan.Tick(Time.unscaledDeltaTime);
            }

            if (!mPaint)
            {
                return;
            }

            mPaint = false;
            if (mPlay != null && mLan != null && mLan.Playing)
            {
                Refresh();
            }
        }

        private void ShowHome()
        {
            if (mLoop != null)
            {
                StopCoroutine(mLoop);
                mLoop = null;
            }

            mBusy = false;
            mScreen = 0;
            mPaint = false;
            MjAudio.Forget();
            mStatus = null;
            if (mPlay != null)
            {
                Destroy(mPlay);
                mPlay = null;
            }

            if (mHome != null)
            {
                Destroy(mHome);
            }

            mHome = new UnityEngine.GameObject("Home", typeof(RectTransform));
            mHome.transform.SetParent(mCanvas, false);
            MjUi.Stretch((RectTransform)mHome.transform);
            var data = MjSave.Data;
            var title = MjUi.Label(mHome.transform, mFont, "大众麻将", 72);
            MjUi.Place(title.rectTransform, 0f, 380f, 800f, 96f);
            var record = "胜 " + data.wins + "    负 " + data.losses + "    流局 " + data.draws;
            var line = MjUi.Label(mHome.transform, mFont, record, 36);
            MjUi.Place(line.rectTransform, 0f, 270f, 900f, 52f);
            var score = MjUi.Label(mHome.transform, mFont, "累计 " + data.score0, 44);
            MjUi.Place(score.rectTransform, 0f, 180f, 900f, 60f);
            var solo = MjUi.Button(mHome.transform, mSprite, mFont, "单机", 60, new Color(0.16f, 0.42f, 0.28f),
                StartSolo);
            MjUi.Place(solo.GetComponent<RectTransform>(), 0f, 40f, 780f, 144f);
            var lan = MjUi.Button(mHome.transform, mSprite, mFont, "局域网", 60, new Color(0.18f, 0.32f, 0.42f),
                ShowNet);
            MjUi.Place(lan.GetComponent<RectTransform>(), 0f, -140f, 780f, 144f);
            var note = MjUi.Label(mHome.transform, mFont, mHomeNote, 30);
            MjUi.Place(note.rectTransform, 0f, -270f, 900f, 48f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f),
                HubEntry.OpenHub);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -420f, 540f, 126f);
        }

        private void ShowNet()
        {
            mHomeNote = "";
            if (mLan != null)
            {
                mLan.Stop();
            }

            OpenPage();
            mScreen = 1;
            var title = MjUi.Label(mHome.transform, mFont, "局域网", 64);
            MjUi.Place(title.rectTransform, 0f, 360f, 800f, 88f);
            mNameField = MjUi.Field(mHome.transform, mSprite, mFont, MjSave.Name, "你的名字", 36);
            MjUi.Place(mNameField.GetComponent<RectTransform>(), 0f, 200f, 640f, 88f);
            var host = MjUi.Button(mHome.transform, mSprite, mFont, "创建房间", 60, new Color(0.16f, 0.42f, 0.28f),
                CreateRoom);
            MjUi.Place(host.GetComponent<RectTransform>(), 0f, 40f, 780f, 138f);
            var join = MjUi.Button(mHome.transform, mSprite, mFont, "加入", 60, new Color(0.18f, 0.32f, 0.42f), ShowJoin);
            MjUi.Place(join.GetComponent<RectTransform>(), 0f, -140f, 780f, 138f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f), Leave);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -360f, 540f, 126f);
        }

        private void ShowJoin()
        {
            RememberName();
            OpenPage();
            mScreen = 2;
            var title = MjUi.Label(mHome.transform, mFont, "加入房间", 64);
            MjUi.Place(title.rectTransform, 0f, 360f, 800f, 88f);
            var hint = MjUi.Label(mHome.transform, mFont, "房主屏幕上的地址", 32);
            MjUi.Place(hint.rectTransform, 0f, 250f, 800f, 44f);
            var field = MjUi.Field(mHome.transform, mSprite, mFont, "", "192.168.1.8", 36);
            MjUi.Place(field.GetComponent<RectTransform>(), 0f, 140f, 680f, 88f);
            var go = MjUi.Button(mHome.transform, mSprite, mFont, "连接", 60, new Color(0.16f, 0.42f, 0.28f),
                () => Connect(field.text));
            MjUi.Place(go.GetComponent<RectTransform>(), 0f, 0f, 780f, 138f);
            mStatus = MjUi.Label(mHome.transform, mFont, "", 32);
            mStatus.color = new Color(1f, 0.86f, 0.62f);
            MjUi.Place(mStatus.rectTransform, 0f, -140f, 900f, 52f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f), Leave);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -320f, 540f, 126f);
        }

        private void ShowRoom()
        {
            OpenPage();
            mScreen = 3;
            var title = MjUi.Label(mHome.transform, mFont, mLan.IsHost ? "房间" : "等待开局", 64);
            MjUi.Place(title.rectTransform, 0f, 400f, 800f, 80f);
            var ip = mLan.IsHost ? mLan.Address : "已经坐下";
            var line = MjUi.Label(mHome.transform, mFont, ip, 32);
            MjUi.Place(line.rectTransform, 0f, 300f, 1000f, 44f);
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                var who = MjUi.Label(mHome.transform, mFont, mLan.SeatLine(seat), 32);
                MjUi.Place(who.rectTransform, -540f + seat * 360f, 150f, 320f, 80f);
            }

            if (mLan.IsHost)
            {
                var start = MjUi.Button(mHome.transform, mSprite, mFont, "开始", 60, new Color(0.16f, 0.42f, 0.28f),
                    mLan.StartMatch);
                MjUi.Place(start.GetComponent<RectTransform>(), 0f, -20f, 720f, 132f);
                var wait = MjUi.Label(mHome.transform, mFont, "没来的座位由电脑打", 28);
                MjUi.Place(wait.rectTransform, 0f, -150f, 800f, 40f);
            }
            else
            {
                var ready = MjUi.Button(mHome.transform, mSprite, mFont, mLan.ReadyLabel, 60,
                    new Color(0.18f, 0.32f, 0.42f), mLan.ToggleReady);
                MjUi.Place(ready.GetComponent<RectTransform>(), 0f, -20f, 720f, 132f);
            }

            mStatus = MjUi.Label(mHome.transform, mFont, mLan.Note ?? "", 30);
            MjUi.Place(mStatus.rectTransform, 0f, -230f, 900f, 44f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f), Leave);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -420f, 540f, 126f);
        }

        private void CreateRoom()
        {
            RememberName();
            if (mLan == null || !mLan.Host(MjSave.Name))
            {
                mHomeNote = mLan != null ? mLan.Note : "没能开房";
                ShowHome();
                return;
            }

            ShowRoom();
        }

        private void Connect(string text)
        {
            if (mLan == null)
            {
                return;
            }

            if (!mLan.Join(text, MjSave.Name))
            {
                if (mStatus != null)
                {
                    mStatus.text = mLan.Note ?? "";
                }

                return;
            }

            if (mStatus != null)
            {
                mStatus.text = mLan.Note ?? "";
            }
        }

        private void RememberName()
        {
            if (mNameField != null)
            {
                MjSave.SetName(mNameField.text);
            }
        }

        private void OpenPage()
        {
            if (mLoop != null)
            {
                StopCoroutine(mLoop);
                mLoop = null;
            }

            if (mPlay != null)
            {
                Destroy(mPlay);
                mPlay = null;
            }

            if (mHome != null)
            {
                Destroy(mHome);
            }

            mStatus = null;
            mNameField = null;
            mHome = new UnityEngine.GameObject("Page", typeof(RectTransform));
            mHome.transform.SetParent(mCanvas, false);
            MjUi.Stretch((RectTransform)mHome.transform);
            var felt = MjUi.Block(mHome.transform, mSprite, MjUi.Felt);
            MjUi.Stretch(felt.rectTransform);
        }

        private void OnLan()
        {
            if (mLan == null)
            {
                return;
            }

            if (mLan.Playing)
            {
                EnsureLanPlay();
                return;
            }

            if (mLan.InRoom)
            {
                ShowRoom();
                return;
            }

            if (mScreen == 2 && mStatus != null)
            {
                mStatus.text = mLan.Note ?? "";
            }
        }

        private void OnLanDead(string note)
        {
            mHomeNote = note ?? "";
            ShowHome();
        }

        private void EnsureLanPlay()
        {
            mScreen = 4;
            if (mHome != null)
            {
                Destroy(mHome);
                mHome = null;
            }

            if (mPlay == null)
            {
                mPlay = new UnityEngine.GameObject("Play", typeof(RectTransform));
                mPlay.transform.SetParent(mCanvas, false);
                MjUi.Stretch((RectTransform)mPlay.transform);
            }

            mPaint = true;
        }

        private void OnPacket(NetPacket packet)
        {
            if (mLan != null)
            {
                mLan.OnPacket(packet);
            }
        }

        private void OnConnected(NetConnected _)
        {
            if (mLan != null)
            {
                mLan.OnConnected();
            }
        }

        private void OnFailed(NetFailed failed)
        {
            if (mLan != null)
            {
                mLan.OnFailed(failed.Reason);
            }
        }

        private void OnClosed(NetPeerClosed closed)
        {
            if (mLan != null)
            {
                mLan.OnClosed(closed.PeerId);
            }
        }

        private void StartSolo()
        {
            if (mLan != null)
            {
                mLan.Stop();
            }

            mTable = new MjTable();
            for (var i = 0; i < mMark.Length; i++)
            {
                mMark[i] = 0;
            }

            ReadBook();
            mSettled = false;
            mNote = "";
            if (!mTable.Begin(new RandomIndexRng(mRandom)))
            {
                mHomeNote = "这一局没能开起来";
                ShowHome();
                return;
            }

            OpenPlay();
        }

        private void Again()
        {
            if (mLan != null && mLan.IsHost)
            {
                mLan.Again();
                return;
            }

            if (mTable == null || mBusy || mTable.Phase != MjTable.PhaseOver)
            {
                return;
            }

            mSettled = false;
            mNote = "";
            if (!mTable.Next(new RandomIndexRng(mRandom)))
            {
                return;
            }

            OpenPlay();
        }

        private void Leave()
        {
            if (mLan != null)
            {
                mLan.Stop();
            }

            mHomeNote = "";
            ShowHome();
        }

        private void OpenPlay()
        {
            if (mHome != null)
            {
                Destroy(mHome);
                mHome = null;
            }

            if (mPlay == null)
            {
                mPlay = new UnityEngine.GameObject("Play", typeof(RectTransform));
                mPlay.transform.SetParent(mCanvas, false);
                MjUi.Stretch((RectTransform)mPlay.transform);
            }

            BeginLoop();
        }

        private void BeginLoop()
        {
            if (mLoop != null)
            {
                StopCoroutine(mLoop);
            }

            mLoop = StartCoroutine(Run());
        }

        private void Discard(byte tile)
        {
            if (mLan != null && mLan.Playing)
            {
                mLan.Act(MjTable.ActDiscard, tile);
                return;
            }

            if (mBusy || mTable == null || mTable.Phase != MjTable.PhasePlay || mTable.Turn != 0)
            {
                return;
            }

            if (!mTable.Apply(0, MjTable.ActDiscard, tile))
            {
                return;
            }

            BeginLoop();
        }

        private void Act(byte act, byte tile)
        {
            if (mLan != null && mLan.Playing)
            {
                mLan.Act(act, tile);
                return;
            }

            if (mBusy || mTable == null || !mTable.Needs(0))
            {
                return;
            }

            if (!mTable.Apply(0, act, tile))
            {
                return;
            }

            BeginLoop();
        }

        private IEnumerator Run()
        {
            mBusy = true;
            yield return null;
            Refresh();
            while (mTable != null && mTable.Phase != MjTable.PhaseOver)
            {
                if (mTable.Needs(0))
                {
                    mLook.Copy(mTable, 0, mShown);
                    if (!mLook.OnlyPass())
                    {
                        break;
                    }

                    if (!mTable.Apply(0, MjTable.ActPass, 0))
                    {
                        mNote = "这一步没走通";
                        break;
                    }

                    continue;
                }

                yield return new WaitForSeconds(0.22f);
                if (!StepAi())
                {
                    mNote = "这一步没走通";
                    break;
                }

                Refresh();
            }

            if (mTable != null && mTable.Phase == MjTable.PhaseOver)
            {
                Fold();
                mNote = ResultText();
            }

            mBusy = false;
            Refresh();
        }

        private bool StepAi()
        {
            var seat = -1;
            if (mTable.Phase == MjTable.PhasePlay)
            {
                seat = mTable.Turn;
            }
            else
            {
                for (var i = 1; i < MjTile.SeatCount; i++)
                {
                    if (mTable.Needs(i))
                    {
                        seat = i;
                        break;
                    }
                }
            }

            if (seat <= 0)
            {
                return false;
            }

            byte act;
            byte tile;
            return MjAi.Choose(mTable, seat, out act, out tile) && mTable.Apply(seat, act, tile);
        }

        private void Fold()
        {
            if (mSettled || mTable == null || MjSave.Data == null)
            {
                return;
            }

            mSettled = true;
            for (var seat = 0; seat < mBook.Length; seat++)
            {
                mBook[seat] += mTable.Score(seat) - mMark[seat];
                mMark[seat] = mTable.Score(seat);
            }

            var data = MjSave.Data;
            if (mTable.DrawGame)
            {
                data.draws++;
            }
            else if (mTable.Winner == 0)
            {
                data.wins++;
            }
            else
            {
                data.losses++;
            }

            MjSave.Store(mBook[0], mBook[1], mBook[2], mBook[3], data.wins, data.losses, data.draws);
        }

        private void Refresh()
        {
            if (mPlay == null || mView == null)
            {
                return;
            }

            if (mLan != null && mLan.Playing)
            {
                MjAudio.Hear(mLan.Look);
                mView.Draw(mPlay.transform, mSprite, mFont, mLan.Look, mLan.Busy, mLan.Note, mLan.AllowAgain);
                return;
            }

            if (mTable == null)
            {
                return;
            }

            for (var seat = 0; seat < mShown.Length; seat++)
            {
                mShown[seat] = mBook[seat] + mTable.Score(seat) - mMark[seat];
            }

            mLook.Copy(mTable, 0, mShown);
            MjAudio.Hear(mLook);
            mView.Draw(mPlay.transform, mSprite, mFont, mLook, mBusy, mNote, true);
        }

        private void ReadBook()
        {
            for (var seat = 0; seat < mBook.Length; seat++)
            {
                mBook[seat] = MjSave.Score(seat);
            }
        }

        private string ResultText()
        {
            if (mTable.DrawGame)
            {
                return "流局，庄家继续";
            }

            var who = mTable.Winner == 0 ? "你" : mTable.Winner == 1 ? "下家" : mTable.Winner == 2 ? "对家" : "上家";
            var how = (mTable.LastFan & MjFan.Self) != 0 ? "自摸" :
                (mTable.LastFan & MjFan.Rob) != 0 ? "抢杠" : "点炮";
            var skip = how == "自摸" ? MjFan.Self : how == "抢杠" ? MjFan.Rob : 0;
            return who + how + "  " + FanText(mTable.LastFan, skip) + mTable.LastTotal + "番";
        }

        private static string FanText(int mask, int skip)
        {
            mask &= ~skip;
            var text = "";
            text = AddFan(text, mask, MjFan.Thirteen, "十三幺");
            text = AddFan(text, mask, MjFan.Big4, "大四喜");
            text = AddFan(text, mask, MjFan.Seven3, "三豪华");
            text = AddFan(text, mask, MjFan.Big3, "大三元");
            text = AddFan(text, mask, MjFan.Seven2, "双豪华");
            text = AddFan(text, mask, MjFan.Small4, "小四喜");
            text = AddFan(text, mask, MjFan.Honor, "字一色");
            text = AddFan(text, mask, MjFan.Seven1, "豪华七对");
            text = AddFan(text, mask, MjFan.Dragon, "一条龙");
            text = AddFan(text, mask, MjFan.Small3, "小三元");
            text = AddFan(text, mask, MjFan.Pure, "清一色");
            text = AddFan(text, mask, MjFan.Seven, "七对");
            text = AddFan(text, mask, MjFan.AllOut, "全求人");
            text = AddFan(text, mask, MjFan.Mixed, "混一色");
            text = AddFan(text, mask, MjFan.Pung, "碰碰胡");
            text = AddFan(text, mask, MjFan.Bottom, "海底");
            text = AddFan(text, mask, MjFan.Rob, "抢杠");
            text = AddFan(text, mask, MjFan.Blossom, "杠上开花");
            text = AddFan(text, mask, MjFan.Self, "自摸");
            text = AddFan(text, mask, MjFan.Closed, "门清");
            text = AddFan(text, mask, MjFan.Duan, "断幺");
            text = AddFan(text, mask, MjFan.Ping, "平胡");
            return text;
        }

        private static string AddFan(string text, int mask, int bit, string name)
        {
            if ((mask & bit) == 0)
            {
                return text;
            }

            return text + name + " ";
        }

        private static void SetupCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = MjUi.Felt;
        }

        private RectTransform SetupCanvas()
        {
            var go = new UnityEngine.GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(kWidth, kHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var root = (RectTransform)go.transform;
            MjUi.Stretch(root);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new UnityEngine.GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }

            return root;
        }
    }
}
