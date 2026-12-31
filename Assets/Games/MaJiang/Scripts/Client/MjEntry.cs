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

        /// <summary>问某一家是不是只能过。不拿去画，避免盖掉自己那一份画面。</summary>
        private readonly MjLook mProbe = new MjLook();

        private readonly int[] mShown = new int[MjTile.SeatCount];

        private int mScreen;

        private bool mPaint;

        private Text mStatus;

        private InputField mNameField;

        private Coroutine mLoop;

        private bool mBusy;

        private bool mSettled;

        private bool mDealt;

        private readonly int[] mBase = new int[MjTile.SeatCount];

        private readonly int[] mDelta = new int[MjTile.SeatCount];

        private bool mHaveBase;

        private int mClockKey = int.MinValue;

        private float mClockDue;

        private bool mClockFired;

        private const float ClockSeconds = 10f;

        private string mNote = "";

        private string mHomeNote = "";

        private void Awake()
        {
            HubEntry.UseLandscape();
            G.Init();
            HubEntry.SweepUnused();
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
            mFont = HubFont.Get();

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

            MjArt.Clear();
            MjAudio.Clear();
            HubFont.Drop();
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
            if (mLan != null && mLan.IsHost && !mBusy)
            {
                mLan.Tick(Time.unscaledDeltaTime);
            }

            TouchClock();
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
            mDealt = false;
            mHaveBase = false;
            mClockKey = int.MinValue;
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
            MjUi.Place(title.rectTransform, 0f, 430f, 800f, 80f);
            var record = "胜 " + data.wins + "    负 " + data.losses + "    流局 " + data.draws;
            var line = MjUi.Label(mHome.transform, mFont, record, 36);
            MjUi.Place(line.rectTransform, 0f, 350f, 900f, 44f);
            var score = MjUi.Label(mHome.transform, mFont, "累计 " + data.score0, 40);
            MjUi.Place(score.rectTransform, 0f, 300f, 900f, 44f);
            PaintFaces(ShowHome);
            var solo = MjUi.Button(mHome.transform, mSprite, mFont, "单机", 60, new Color(0.16f, 0.42f, 0.28f),
                StartSolo);
            MjUi.Place(solo.GetComponent<RectTransform>(), 0f, -40f, 780f, 100f);
            var lan = MjUi.Button(mHome.transform, mSprite, mFont, "局域网", 60, new Color(0.18f, 0.32f, 0.42f),
                ShowNet);
            MjUi.Place(lan.GetComponent<RectTransform>(), 0f, -160f, 780f, 100f);
            var note = MjUi.Label(mHome.transform, mFont, mHomeNote, 30);
            MjUi.Place(note.rectTransform, 0f, -260f, 900f, 44f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f),
                HubEntry.OpenHub);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -400f, 540f, 100f);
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
            MjUi.Place(title.rectTransform, 0f, 420f, 800f, 72f);
            mNameField = MjUi.Field(mHome.transform, mSprite, mFont, MjSave.Name, "你的名字", 36);
            MjUi.Place(mNameField.GetComponent<RectTransform>(), 0f, 330f, 640f, 72f);
            PaintFaces(ShowNet);
            var host = MjUi.Button(mHome.transform, mSprite, mFont, "创建房间", 60, new Color(0.16f, 0.42f, 0.28f),
                CreateRoom);
            MjUi.Place(host.GetComponent<RectTransform>(), 0f, -20f, 780f, 108f);
            var join = MjUi.Button(mHome.transform, mSprite, mFont, "加入", 60, new Color(0.18f, 0.32f, 0.42f), ShowJoin);
            MjUi.Place(join.GetComponent<RectTransform>(), 0f, -150f, 780f, 108f);
            var back = MjUi.Button(mHome.transform, mSprite, mFont, "返回", 54, new Color(0.22f, 0.32f, 0.26f), Leave);
            MjUi.Place(back.GetComponent<RectTransform>(), 0f, -340f, 540f, 108f);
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
            var ip = mLan.IsHost ? "地址 " + mLan.Address : "已经坐下";
            var line = MjUi.Label(mHome.transform, mFont, ip, 32);
            MjUi.Place(line.rectTransform, 0f, 300f, 1000f, 44f);
            if (mLan.IsHost)
            {
                var tipText = mLan.Address.StartsWith("127.")
                    ? "没找到 WiFi 地址，先连上 WiFi 再建房"
                    : "两台手机连同一个 WiFi，关掉 VPN；连不上多为路由器开了 AP 隔离";
                var tip = MjUi.Label(mHome.transform, mFont, tipText, 24);
                MjUi.Place(tip.rectTransform, 0f, 248f, 1500f, 36f);
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                var x = -540f + seat * 360f;
                var face = mLan.FaceOf(seat);
                if (face >= 0)
                {
                    MjUi.Avatar(mHome.transform, mSprite, face, x, 175f, 88f, false);
                }

                var who = MjUi.Label(mHome.transform, mFont, mLan.SeatLine(seat), 32);
                MjUi.Place(who.rectTransform, x, 100f, 320f, 56f);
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

        /// <summary>十六张头像。点一张就记下，再回到刚才那一页。</summary>
        private void PaintFaces(UnityEngine.Events.UnityAction again)
        {
            var pick = MjSave.Face;
            const int cols = 8;
            const float size = 64f;
            const float gap = 12f;
            var span = cols * size + (cols - 1) * gap;
            var origin = -span * 0.5f + size * 0.5f;
            var top = mScreen == 1 ? 230f : 220f;
            for (var i = 0; i < MjArt.AvatarCount; i++)
            {
                var col = i % cols;
                var row = i / cols;
                var x = origin + col * (size + gap);
                var y = top - row * (size + gap);
                var face = i;
                var button = MjUi.Button(mHome.transform, mSprite, mFont, "", 8, new Color(0f, 0f, 0f, 0f), () =>
                {
                    RememberName();
                    MjSave.SetFace(face);
                    again();
                }, false);
                MjUi.Place(button.GetComponent<RectTransform>(), x, y, size + 8f, size + 8f);
                MjUi.Avatar(button.transform, mSprite, face, 0f, 0f, size, face == pick);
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
            if (mBusy)
            {
                return;
            }

            if (mLan != null && mLan.Playing)
            {
                mLan.Act(MjTable.ActDiscard, tile);
                return;
            }

            if (mTable == null || mTable.Phase != MjTable.PhasePlay || mTable.Turn != 0)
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
            if (mBusy)
            {
                return;
            }

            if (mLan != null && mLan.Playing)
            {
                mLan.Act(act, tile);
                return;
            }

            if (mTable == null || !mTable.Needs(0))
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
            var opening = mTable != null && IsOpening(PlayingLook());
            if (!opening)
            {
                if (!PassIdle())
                {
                    mNote = "这一步没走通";
                    mBusy = false;
                    Refresh();
                    yield break;
                }

                Refresh();
            }

            yield return null;
            if (opening)
            {
                yield return DealAnim();
                mDealt = true;
                if (!PassIdle())
                {
                    mNote = "这一步没走通";
                    mBusy = false;
                    Refresh();
                    yield break;
                }
            }

            Refresh();
            while (mTable != null && mTable.Phase != MjTable.PhaseOver)
            {
                var seat = NextDecider();
                if (seat <= 0)
                {
                    if (seat < 0)
                    {
                        mNote = "这一步没走通";
                    }

                    break;
                }

                while (Time.unscaledTime < mClockDue)
                {
                    yield return null;
                }

                if (mTable == null || mTable.Phase == MjTable.PhaseOver)
                {
                    break;
                }

                if (!mTable.Needs(seat))
                {
                    continue;
                }

                if (!StepAi(seat) || !PassIdle())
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

        /// <summary>
        /// 这一拍真正要拿主意的那一家。出牌就是当前这一家。
        /// 吃碰杠胡从出牌者起逆时针，跳过只能过的人。没有要等人的就是 -1。
        /// </summary>
        private int NextDecider()
        {
            if (mTable == null)
            {
                return -1;
            }

            if (mTable.Phase == MjTable.PhasePlay)
            {
                return mTable.Turn;
            }

            if (mTable.Phase != MjTable.PhaseCall && mTable.Phase != MjTable.PhaseRob)
            {
                return -1;
            }

            for (var step = 1; step < MjTile.SeatCount; step++)
            {
                var seat = (mTable.Turn + step) % MjTile.SeatCount;
                if (mTable.Needs(seat) && !IdlePass(seat))
                {
                    return seat;
                }
            }

            return -1;
        }

        /// <summary>只能过的应答当场收掉。收完才轮到下一家出牌，倒计时不在中间各家来回跳。</summary>
        private bool PassIdle()
        {
            if (mTable == null)
            {
                return false;
            }

            var guard = 0;
            while (guard++ < MjTile.SeatCount)
            {
                var seat = IdleSeat();
                if (seat < 0)
                {
                    return true;
                }

                if (!mTable.Apply(seat, MjTable.ActPass, 0))
                {
                    return false;
                }
            }

            return IdleSeat() < 0;
        }

        private int IdleSeat()
        {
            if (mTable == null || (mTable.Phase != MjTable.PhaseCall && mTable.Phase != MjTable.PhaseRob))
            {
                return -1;
            }

            for (var step = 1; step < MjTile.SeatCount; step++)
            {
                var seat = (mTable.Turn + step) % MjTile.SeatCount;
                if (IdlePass(seat))
                {
                    return seat;
                }
            }

            return -1;
        }

        private bool IdlePass(int seat)
        {
            if (mTable == null || !mTable.Needs(seat))
            {
                return false;
            }

            mProbe.Copy(mTable, seat, null);
            return mProbe.OnlyPass();
        }

        private bool StepAi(int seat)
        {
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

            var look = PlayingLook();
            if (look == null || Dealing(look))
            {
                return;
            }

            if (IsOpening(look) && mDealt)
            {
                for (var seat = 0; seat < mBase.Length; seat++)
                {
                    mBase[seat] = look.Score[seat];
                }

                mHaveBase = true;
            }
            else if (!IsOpening(look))
            {
                mDealt = false;
            }

            if (!mDealt && IsOpening(look) && mLoop == null)
            {
                mBusy = true;
                mLoop = StartCoroutine(LanDeal());
                return;
            }

            var lan = mLan != null && mLan.Playing;
            MjAudio.Hear(look);
            int[] hand = null;
            if (look.Phase == MjTable.PhaseOver && mHaveBase)
            {
                for (var seat = 0; seat < mDelta.Length; seat++)
                {
                    mDelta[seat] = look.Score[seat] - mBase[seat];
                }

                hand = mDelta;
            }

            mView.Draw(mPlay.transform, mSprite, mFont, look, lan ? mLan.Busy : mBusy, lan ? mLan.Note : mNote,
                !lan || mLan.AllowAgain, -1, hand, ActingSeat(look));
            TouchClock();
        }

        /// <summary>发牌动画还在播。这一拍不重画整手，倒计时也先藏着。</summary>
        private bool Dealing(MjLook look)
        {
            return mBusy && !mDealt && IsOpening(look);
        }

        /// <summary>倒计时贴在要出牌、或真有吃碰杠胡的那一家。只能过的人不占这一拍。</summary>
        private int ActingSeat(MjLook look)
        {
            if (look == null || look.Phase == MjTable.PhaseOver || look.Phase == 0 || Dealing(look))
            {
                return -1;
            }

            if (mLan != null && mLan.Playing)
            {
                if (look.Phase == MjTable.PhasePlay)
                {
                    return look.Turn;
                }

                return look.HasChoice() ? look.Self : -1;
            }

            return NextDecider();
        }

        /// <summary>
        /// 电脑想一会儿再动。同一拍算出来的秒数不变。
        /// 过得快些，出牌和吃碰至少两秒，不会把你的十秒耗完。
        /// </summary>
        private float ThinkSpan(int seat)
        {
            if (mTable == null)
            {
                return 2f;
            }

            byte act;
            byte tile;
            var pass = MjAi.Choose(mTable, seat, out act, out tile) && act == MjTable.ActPass;
            var n = mTable.Phase * 13 + seat * 11 + mTable.WallLeft * 3 + mTable.Pending + mTable.Turn * 5;
            int mixed;
            unchecked
            {
                mixed = (n * 1103515245 + 12345) & 0x7fffffff;
            }

            var unit = mixed % 1000 / 1000f;
            var span = pass ? 1.1f + unit * 0.8f : 2f + unit * 2.2f;
            if (span > ClockSeconds - 0.4f)
            {
                span = ClockSeconds - 0.4f;
            }

            return span;
        }

        /// <summary>出牌倒计时跟这一轮走。轮到你才从十秒倒数，到点单机替你打。电脑用同一只钟，想一会儿再动。局域网只显示。</summary>
        private void TouchClock()
        {
            if (mView == null || mPlay == null)
            {
                return;
            }

            var look = LiveLook();
            var actor = ActingSeat(look);
            if (look == null || actor < 0)
            {
                mClockKey = int.MinValue;
                mView.ShowClock(-1);
                return;
            }

            var key = (actor << 24) | (look.Phase << 20) | (look.Turn << 16) | (look.WallLeft << 8) | look.Pending;
            if (key != mClockKey)
            {
                mClockKey = key;
                var soloAi = (mLan == null || !mLan.Playing) && actor != look.Self;
                mClockDue = Time.unscaledTime + (soloAi ? ThinkSpan(actor) : ClockSeconds);
                mClockFired = false;
            }

            var left = mClockDue - Time.unscaledTime;
            if (left < 0f)
            {
                left = 0f;
            }

            mView.ShowClock(Mathf.CeilToInt(left));
            if (left > 0f || mClockFired || mBusy || mLan != null && mLan.Playing || mTable == null || !mTable.Needs(0))
            {
                return;
            }

            mClockFired = true;
            byte act;
            byte tile;
            if (MjAi.Choose(mTable, 0, out act, out tile) && mTable.Apply(0, act, tile))
            {
                BeginLoop();
            }
        }

        private MjLook LiveLook()
        {
            if (mLan != null && mLan.Playing)
            {
                return mLan.Look;
            }

            if (mTable != null)
            {
                return mLook;
            }

            return null;
        }

        /// <summary>局域网开局不走单机循环。发完这一手再把牌桌交回去。</summary>
        private IEnumerator LanDeal()
        {
            yield return DealAnim();
            mDealt = true;
            mBusy = false;
            mLoop = null;
            Refresh();
        }

        /// <summary>按发牌顺序落下。三轮每家四张，再每家一张，庄家多一张。</summary>
        private IEnumerator DealAnim()
        {
            var dealt = 0;
            for (var round = 0; round < 3; round++)
            {
                for (var step = 0; step < MjTile.SeatCount; step++)
                {
                    dealt += 4;
                    PaintDeal(dealt);
                    yield return new WaitForSeconds(0.09f);
                }
            }

            for (var step = 0; step < MjTile.SeatCount; step++)
            {
                dealt += 1;
                PaintDeal(dealt);
                yield return new WaitForSeconds(0.09f);
            }

            PaintDeal(dealt + 1);
            yield return new WaitForSeconds(0.12f);
        }

        private void PaintDeal(int dealt)
        {
            var look = PlayingLook();
            if (look == null || mPlay == null || mView == null)
            {
                return;
            }

            var lan = mLan != null && mLan.Playing;
            MjAudio.Hear(look);
            mView.Draw(mPlay.transform, mSprite, mFont, look, true, lan ? mLan.Note : mNote, !lan || mLan.AllowAgain,
                dealt);
        }

        private MjLook PlayingLook()
        {
            if (mLan != null && mLan.Playing)
            {
                return mLan.Look;
            }

            if (mTable == null)
            {
                return null;
            }

            for (var seat = 0; seat < mShown.Length; seat++)
            {
                mShown[seat] = mBook[seat] + mTable.Score(seat) - mMark[seat];
            }

            mLook.Copy(mTable, 0, mShown);
            PaintSoloFaces();
            return mLook;
        }

        /// <summary>单机四家的名字和头像。电脑避开你选的那一张。</summary>
        private void PaintSoloFaces()
        {
            mLook.Names[0] = MjSave.Name;
            mLook.Face[0] = MjSave.Face;
            mLook.Names[1] = "电脑下家";
            mLook.Names[2] = "电脑对家";
            mLook.Names[3] = "电脑上家";
            mLook.Face[1] = MjArt.FreeFace(mLook.Face, 1, 1);
            mLook.Face[2] = MjArt.FreeFace(mLook.Face, 2, 9);
            mLook.Face[3] = MjArt.FreeFace(mLook.Face, 3, 4);
        }

        private static bool IsOpening(MjLook look)
        {
            if (look.Phase != MjTable.PhasePlay || look.ShowOpen)
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (look.RiverN[seat] != 0 || look.MeldN[seat] != 0)
                {
                    return false;
                }

                var want = seat == look.Dealer ? MjTile.DealerCount : MjTile.HandCount;
                if (look.HandCount[seat] != want)
                {
                    return false;
                }
            }

            return true;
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
