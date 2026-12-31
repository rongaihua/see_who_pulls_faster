//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 斗地主入口。单机和房主共用一桌，客人只提交叫分和出牌
//---

using System;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DouDiZhu.Common;
using MyGame;
using GameObject = UnityEngine.GameObject;

namespace DouDiZhu.Client
{

    /// <summary>
    /// 挂在入口场景的 Entry 上。单机时你是座位 0，另外两家是电脑。
    /// 局域网房主也是座位 0，判定在这张桌上。客人没有自己的桌子。
    /// </summary>
    public sealed class DdzEntry : MonoBehaviour
    {

        /// <summary>叫分限时，秒。</summary>
        public const float BidLimit = 15f;

        /// <summary>出牌限时，秒。</summary>
        public const float PlayLimit = 20f;

        private enum Mode
        {
            None,
            Solo,
            Host,
            Guest,
        }

        private Mode mMode;

        private DdzTable mTable;

        private readonly DdzSnapshot mSnap = new DdzSnapshot();

        private readonly int[] mKind = new int[3];

        private readonly int[] mPeer = { -1, -1, -1 };

        private readonly string[] mName = { "", "", "" };

        private readonly int[] mFace = { -1, -1, -1 };

        private readonly byte[] mBody = new byte[192];

        private readonly int[] mBuf = new int[20];

        private readonly int[] mHand = new int[20];

        private GameObject mView;

        private DdzPlayView mPlay;

        private DdzJoinView mJoin;

        private RectTransform mRoot;

        private Texture2D mPixel;

        private float mThink;

        private float mAiWait;

        private int mKey = -1;

        private bool mDid;

        private bool mTrustee;

        private int mRecordEpoch = -1;

        private string mNote = "";

        /// <summary>当前这一屏要画的局面。</summary>
        public DdzSnapshot Snap => mSnap;

        /// <summary>界面字体。</summary>
        public Font Font { get; private set; }

        /// <summary>界面白块。</summary>
        public Sprite Sprite { get; private set; }

        /// <summary>主页或连接失败时的那一句。</summary>
        public string Note => mNote;

        /// <summary>这台机器是房主。</summary>
        public bool IsHost => mMode == Mode.Host;

        /// <summary>这台机器可以再开一局。</summary>
        public bool CanAgain => mMode == Mode.Solo || mMode == Mode.Host;

        /// <summary>自己开了托管，叫分和出牌由电脑代打。</summary>
        public bool Trustee => mTrustee;

        /// <summary>这一手已经想了多久。牌桌不在这台机器上时是 0。</summary>
        public float TurnElapsed => mThink;

        /// <summary>这一座的头像。空位是 -1。</summary>
        public int FaceOf(int seat)
        {
            if (seat < 0 || seat >= 3)
            {
                return -1;
            }

            return mFace[seat];
        }

        /// <summary>改头像并记住。主页重铺一次。</summary>
        public void SetFace(int face)
        {
            DdzSave.SetFace(face);
            ShowHome();
        }

        /// <summary>房间里这一座怎么显示。</summary>
        public string SeatLine(int seat)
        {
            if (seat < 0 || seat >= 3)
            {
                return "";
            }

            if (mKind[seat] == DdzWire.SeatEmpty)
            {
                return (seat + 1) + "  空位";
            }

            var name = string.IsNullOrEmpty(mName[seat]) ? "玩家" : mName[seat];
            if (mKind[seat] == DdzWire.SeatAi)
            {
                return (seat + 1) + "  " + name + "  电脑";
            }

            return (seat + 1) + "  " + name;
        }

        private void Awake()
        {
            HubEntry.UseLandscape();
            G.Init();
            HubEntry.SweepUnused();
            Font = HubFont.Get();

            mPixel = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var fill = new Color32(255, 255, 255, 255);
            var pixels = new Color32[16];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = fill;
            }

            mPixel.SetPixels32(pixels);
            mPixel.Apply(false, true);
            Sprite = Sprite.Create(mPixel, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
            DdzAudio.Bind(gameObject);
            DdzSave.Load();
            if (G.IsReady)
            {
                G.Events.On<NetPacket>(OnPacket);
                G.Events.On<NetConnected>(OnConnected);
                G.Events.On<NetFailed>(OnFailed);
                G.Events.On<NetPeerClosed>(OnClosed);
            }

            SetupCamera();
            SetupCanvas();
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
                G.App.Net.Stop();
            }

            DdzArt.Clear();
            DdzAudio.Clear();
            HubFont.Drop();
            if (G.IsReady)
            {
                G.Destroy();
            }

            if (Sprite != null)
            {
                Destroy(Sprite);
            }

            if (mPixel != null)
            {
                Destroy(mPixel);
            }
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
            Drive();
        }

        /// <summary>改名字并记住。</summary>
        public void SetName(string name)
        {
            DdzSave.SetName(name);
        }

        /// <summary>你和两个电脑。</summary>
        public void StartSolo()
        {
            mNote = "";
            DropNet();
            mMode = Mode.Solo;
            mTrustee = false;
            mName[0] = DdzSave.Data != null ? DdzSave.Data.name : "玩家";
            mName[1] = "电脑甲";
            mName[2] = "电脑乙";
            mKind[0] = DdzWire.SeatHuman;
            mKind[1] = DdzWire.SeatAi;
            mKind[2] = DdzWire.SeatAi;
            PaintFaces();
            mTable = DdzTable.Start(Environment.TickCount);
            mRecordEpoch = -1;
            OpenPlay();
        }

        /// <summary>自己当房主，等人加入。</summary>
        public void HostRoom()
        {
            mNote = "";
            DropNet();
            try
            {
                G.App.Net.StartServer(DdzWire.Port);
            }
            catch (Exception)
            {
                Fail("端口被占用");
                return;
            }

            mMode = Mode.Host;
            ClearSeats();
            mName[0] = DdzSave.Data != null ? DdzSave.Data.name : "玩家";
            mKind[0] = DdzWire.SeatHuman;
            mFace[0] = DdzSave.Face;
            OpenRoom();
        }

        /// <summary>去填房主地址。</summary>
        public void ShowJoin()
        {
            mNote = "";
            OpenView("Join");
            mJoin = mView.AddComponent<DdzJoinView>();
            mJoin.Init(this);
        }

        /// <summary>连向房主。地址可以带端口。</summary>
        public void JoinRoom(string text)
        {
            if (!LanAddress.Parse(text, DdzWire.Port, out var ip, out var port))
            {
                SetJoin("先填房主的地址");
                return;
            }

            DropNet();
            mMode = Mode.Guest;
            ClearSeats();
            SetJoin("正在连接");
            G.App.Net.Connect(ip, port);
        }

        /// <summary>房主开局。空位改成电脑。</summary>
        public void BeginMatch()
        {
            if (mMode != Mode.Host || mTable != null)
            {
                return;
            }

            for (var seat = 1; seat < 3; seat++)
            {
                if (mKind[seat] == DdzWire.SeatHuman)
                {
                    continue;
                }

                mKind[seat] = DdzWire.SeatAi;
                mName[seat] = seat == 1 ? "电脑甲" : "电脑乙";
            }

            PaintFaces();
            mTable = DdzTable.Start(Environment.TickCount);
            mRecordEpoch = -1;
            mTrustee = false;
            SendRoster();
            OpenPlay();
            Publish();
        }

        /// <summary>再来一局。客人等房主。</summary>
        public void Again()
        {
            if (mMode == Mode.Solo)
            {
                StartSolo();
                return;
            }

            if (mMode != Mode.Host)
            {
                return;
            }

            mTable = DdzTable.Start(Environment.TickCount);
            mRecordEpoch = -1;
            mTrustee = false;
            mNote = "";
            OpenPlay();
            Publish();
        }

        /// <summary>回主页，并停掉局域网。</summary>
        public void Leave()
        {
            mNote = "";
            mTrustee = false;
            DropNet();
            ShowHome();
        }

        /// <summary>打开或关掉托管。打开后这一手重新按电脑的节奏想。</summary>
        public void ToggleTrustee()
        {
            mTrustee = !mTrustee;
            mKey = -1;
            mThink = 0f;
            mDid = false;
            RefreshPlay();
        }

        /// <summary>叫分。客人发给房主，单机和房主直接落在桌上。</summary>
        public void SubmitBid(int score)
        {
            if (mTrustee)
            {
                return;
            }

            if (mMode == Mode.Guest)
            {
                SendAct(DdzWire.ActBid, score, null, 0);
                return;
            }

            if (mTable == null || mTable.Turn != 0)
            {
                return;
            }

            var err = mTable.BidAct(0, score);
            if (err != null)
            {
                mNote = err;
                RefreshPlay();
                return;
            }

            mNote = "";
            After();
        }

        /// <summary>出这些牌。</summary>
        public void SubmitPlay(int[] cards, int count)
        {
            if (mTrustee)
            {
                return;
            }

            if (mMode == Mode.Guest)
            {
                SendAct(DdzWire.ActPlay, count, cards, count);
                return;
            }

            if (mTable == null || mTable.Turn != 0)
            {
                return;
            }

            var err = mTable.PlayAct(0, cards, count);
            if (err != null)
            {
                mNote = err;
                RefreshPlay();
                return;
            }

            mNote = "";
            After();
        }

        /// <summary>不出。</summary>
        public void SubmitPass()
        {
            if (mTrustee)
            {
                return;
            }

            if (mMode == Mode.Guest)
            {
                SendAct(DdzWire.ActPass, 0, null, 0);
                return;
            }

            if (mTable == null || mTable.Turn != 0)
            {
                return;
            }

            var err = mTable.PassAct(0);
            if (err != null)
            {
                mNote = err;
                RefreshPlay();
                return;
            }

            mNote = "";
            After();
        }

        private void Drive()
        {
            if (mMode == Mode.Guest)
            {
                DriveGuest();
                return;
            }

            if (mTable == null)
            {
                return;
            }

            if (mTable.Phase == DdzTable.PhaseOver)
            {
                Record();
                return;
            }

            var key = mTable.Epoch * 8 + mTable.Phase * 3 + mTable.Turn;
            if (key != mKey)
            {
                mKey = key;
                mThink = 0f;
                mDid = false;
                mNote = "";
                mAiWait = AutoSeat(mTable.Turn) ? ThinkSpan() : 0f;
            }

            if (mDid)
            {
                return;
            }

            mThink += Time.unscaledDeltaTime;
            var seat = mTable.Turn;
            var auto = AutoSeat(seat);
            var limit = auto ? mAiWait : mTable.Phase == DdzTable.PhaseBid ? BidLimit : PlayLimit;
            if (mThink < limit)
            {
                return;
            }

            var err = auto ? ActAi(seat) : ActTimeout(seat);
            mDid = true;
            if (err != null)
            {
                mNote = err;
                RefreshPlay();
                return;
            }

            mNote = "";
            After();
        }

        /// <summary>电脑想一会儿再动。同一手算出来的秒数不变，至少两秒，不会把整段限时耗完。</summary>
        private float ThinkSpan()
        {
            return ThinkSpan(mTable.Phase, mTable.Turn, mTable.Epoch, mTable.Bid, mTable.LastCount,
                mTable.HandCount(mTable.Turn));
        }

        private float ThinkSpan(int phase, int seat, int epoch, int bid, int lastCount, int cards)
        {
            var n = epoch * 17 + phase * 3 + seat * 11 + bid * 5 + lastCount;
            var unit = ((n * 1103515245 + 12345) & 0x7fffffff) % 1000 / 1000f;
            float span;
            float cap;
            if (phase == DdzTable.PhaseBid)
            {
                span = 2.6f + unit * 5.2f;
                cap = BidLimit - 0.4f;
            }
            else if (cards <= 2)
            {
                span = 2f + unit * 1.6f;
                cap = PlayLimit - 0.4f;
            }
            else if (lastCount == 0)
            {
                span = 2.2f + unit * 3.6f;
                cap = PlayLimit - 0.4f;
            }
            else
            {
                span = 2.8f + unit * 5.4f;
                cap = PlayLimit - 0.4f;
            }

            if (span < 2f)
            {
                span = 2f;
            }

            if (span > cap)
            {
                span = cap;
            }

            return span;
        }

        private bool IsAi(int seat)
        {
            if (mMode == Mode.Solo)
            {
                return seat != 0;
            }

            return seat >= 0 && seat < 3 && mKind[seat] == DdzWire.SeatAi;
        }

        /// <summary>这一座现在由电脑出主意。自己开了托管也算。</summary>
        private bool AutoSeat(int seat)
        {
            return IsAi(seat) || (mTrustee && seat == 0);
        }

        /// <summary>客人没有桌子。开了托管就按快照里自己的牌叫分或出牌。</summary>
        private void DriveGuest()
        {
            if (!mTrustee)
            {
                return;
            }

            var snap = mSnap;
            if (snap.Phase != DdzTable.PhaseBid && snap.Phase != DdzTable.PhasePlay)
            {
                return;
            }

            var me = snap.MySeat;
            if (me < 0 || me >= 3 || snap.Turn != me)
            {
                return;
            }

            var key = snap.Epoch * 8 + snap.Phase * 3 + snap.Turn;
            if (key != mKey)
            {
                mKey = key;
                mThink = 0f;
                mDid = false;
                mAiWait = ThinkSpan(snap.Phase, me, snap.Epoch, snap.Bid, snap.LastCount, snap.MineCount);
            }

            if (mDid)
            {
                return;
            }

            mThink += Time.unscaledDeltaTime;
            if (mThink < mAiWait)
            {
                return;
            }

            mDid = true;
            ActGuestTrustee(snap, me);
        }

        private void ActGuestTrustee(DdzSnapshot snap, int me)
        {
            if (snap.Phase == DdzTable.PhaseBid)
            {
                SendAct(DdzWire.ActBid, DdzAi.ChooseBid(snap.Mine, snap.MineCount, snap.Bid), null, 0);
                return;
            }

            var target = default(DdzPattern);
            if (snap.LastCount > 0)
            {
                DdzPattern.TryParse(snap.Last, snap.LastCount, out target);
            }

            var opp = 99;
            for (var i = 0; i < 3; i++)
            {
                if (i != me && snap.HandCount[i] < opp)
                {
                    opp = snap.HandCount[i];
                }
            }

            var count = DdzAi.ChoosePlay(snap.Mine, snap.MineCount, target, opp, mBuf);
            if (count == 0)
            {
                SendAct(DdzWire.ActPass, 0, null, 0);
                return;
            }

            SendAct(DdzWire.ActPlay, count, mBuf, count);
        }

        private string ActAi(int seat)
        {
            var n = mTable.CopyHand(seat, mHand);
            if (mTable.Phase == DdzTable.PhaseBid)
            {
                return mTable.BidAct(seat, DdzAi.ChooseBid(mHand, n, mTable.Bid));
            }

            var count = DdzAi.ChoosePlay(mHand, n, mTable.LastPattern, mTable.OtherMin(seat), mBuf);
            if (count == 0)
            {
                return mTable.PassAct(seat);
            }

            return mTable.PlayAct(seat, mBuf, count);
        }

        private string ActTimeout(int seat)
        {
            if (mTable.Phase == DdzTable.PhaseBid)
            {
                return mTable.BidAct(seat, 0);
            }

            var n = mTable.CopyHand(seat, mHand);
            var count = DdzAi.Timeout(mHand, n, mTable.LastCount == 0, mBuf);
            if (count == 0)
            {
                return mTable.PassAct(seat);
            }

            return mTable.PlayAct(seat, mBuf, count);
        }

        private void After()
        {
            if (mMode == Mode.Host)
            {
                Publish();
            }
            else
            {
                Fill(0);
                RefreshPlay();
            }

            Record();
        }

        private void Record()
        {
            if (mMode != Mode.Solo || mTable == null || mTable.Phase != DdzTable.PhaseOver)
            {
                return;
            }

            if (mRecordEpoch == mTable.Epoch)
            {
                return;
            }

            mRecordEpoch = mTable.Epoch;
            var landlord = mTable.Landlord == 0;
            var won = (mTable.Winner == 1 && landlord) || (mTable.Winner == 2 && !landlord);
            DdzSave.Add(won, mTable.Delta(0));
        }

        private void Publish()
        {
            Fill(0);
            var view = DdzWire.WriteView(mSnap, mBody);
            G.App.Net.Send(DdzWire.View, mBody, view);
            for (var seat = 1; seat < 3; seat++)
            {
                if (mPeer[seat] < 0 || mKind[seat] != DdzWire.SeatHuman)
                {
                    continue;
                }

                var count = mTable.CopyHand(seat, mHand);
                var hand = DdzWire.WriteHand(mTable.Epoch, seat, mHand, count, mBody);
                G.App.Net.SendTo(mPeer[seat], DdzWire.Hand, mBody, hand);
            }

            RefreshPlay();
        }

        private void Fill(int mySeat)
        {
            mTable.CopyTo(mSnap, mySeat);
            for (var i = 0; i < 3; i++)
            {
                mSnap.Names[i] = mName[i];
                mSnap.Face[i] = mFace[i];
            }

            mSnap.Note = mNote;
        }

        private void OnPacket(NetPacket packet)
        {
            if (mMode == Mode.Host)
            {
                OnHost(packet);
            }
            else if (mMode == Mode.Guest)
            {
                OnGuest(packet);
            }
        }

        private void OnHost(NetPacket packet)
        {
            if (packet.Type == DdzWire.Join)
            {
                OnJoin(packet.PeerId, packet.Body);
                return;
            }

            if (packet.Type != DdzWire.Act || mTable == null)
            {
                return;
            }

            if (!DdzWire.ReadAct(packet.Body, packet.Body.Length, out var epoch, out var kind, out var value, mBuf))
            {
                return;
            }

            var seat = FindPeer(packet.PeerId);
            if (seat < 0)
            {
                return;
            }

            if (epoch != mTable.Epoch)
            {
                Reject(packet.PeerId, "已经重发");
                return;
            }

            string err;
            if (kind == DdzWire.ActBid)
            {
                err = mTable.BidAct(seat, value);
            }
            else if (kind == DdzWire.ActPlay)
            {
                err = mTable.PlayAct(seat, mBuf, value);
            }
            else if (kind == DdzWire.ActPass)
            {
                err = mTable.PassAct(seat);
            }
            else
            {
                return;
            }

            if (err != null)
            {
                Reject(packet.PeerId, err);
                return;
            }

            mNote = "";
            After();
        }

        private void OnJoin(int peer, byte[] body)
        {
            if (FindPeer(peer) >= 0)
            {
                return;
            }

            if (mTable != null)
            {
                Reject(peer, "已经开局");
                return;
            }

            var seat = mKind[1] == DdzWire.SeatEmpty ? 1 : mKind[2] == DdzWire.SeatEmpty ? 2 : -1;
            if (seat < 0)
            {
                Reject(peer, "人满了");
                return;
            }

            var face = 0;
            if (!DdzWire.ReadJoin(body, body.Length, out var name, out face) || string.IsNullOrEmpty(name))
            {
                name = "玩家";
            }

            mPeer[seat] = peer;
            mKind[seat] = DdzWire.SeatHuman;
            mName[seat] = name;
            mFace[seat] = FreeFace(face, seat);
            mBody[0] = (byte)seat;
            G.App.Net.SendTo(peer, DdzWire.Seat, mBody, 1);
            SendRoster();
            if (mPlay == null)
            {
                OpenRoom();
            }
        }

        private void OnGuest(NetPacket packet)
        {
            if (packet.Type == DdzWire.Seat && packet.Body != null && packet.Body.Length > 0)
            {
                mSnap.MySeat = packet.Body[0];
                return;
            }

            if (packet.Type == DdzWire.Roster)
            {
                if (DdzWire.ReadRoster(packet.Body, packet.Body.Length, mKind, mFace, mName))
                {
                    ShowRoster();
                }

                return;
            }

            if (packet.Type == DdzWire.Hand)
            {
                if (DdzWire.ReadHand(packet.Body, packet.Body.Length, out _, out _, mSnap.Mine, out var count))
                {
                    mSnap.MineCount = count;
                    DdzCard.Sort(mSnap.Mine, mSnap.MineCount);
                    RefreshPlay();
                }

                return;
            }

            if (packet.Type == DdzWire.View)
            {
                var prev = mSnap.Epoch;
                if (!DdzWire.ReadView(packet.Body, packet.Body.Length, mSnap))
                {
                    return;
                }

                if (mSnap.Epoch != prev)
                {
                    mSnap.MineCount = 0;
                }

                for (var i = 0; i < 3; i++)
                {
                    mSnap.Names[i] = mName[i];
                    mSnap.Face[i] = mFace[i];
                }

                mSnap.Note = mNote;
                if (mPlay == null)
                {
                    OpenPlay();
                }
                else
                {
                    mPlay.Refresh();
                }

                return;
            }

            if (packet.Type == DdzWire.Reject && packet.Body != null)
            {
                mNote = Encoding.UTF8.GetString(packet.Body);
                mSnap.Note = mNote;
                RefreshPlay();
            }
        }

        private void OnConnected(NetConnected _)
        {
            if (mMode != Mode.Guest)
            {
                return;
            }

            var name = DdzSave.Data != null ? DdzSave.Data.name : "玩家";
            var n = DdzWire.WriteJoin(name, DdzSave.Face, mBody);
            G.App.Net.Send(DdzWire.Join, mBody, n);
            SetJoin("已经连上，等待开局");
        }

        private void OnFailed(NetFailed failed)
        {
            if (mMode != Mode.Guest)
            {
                return;
            }

            var reason = string.IsNullOrEmpty(failed.Reason) ? "连接断开" : failed.Reason;
            Fail(reason);
        }

        private void OnClosed(NetPeerClosed closed)
        {
            if (mMode != Mode.Host)
            {
                return;
            }

            var seat = FindPeer(closed.PeerId);
            if (seat < 0)
            {
                return;
            }

            mPeer[seat] = -1;
            if (mTable == null)
            {
                mKind[seat] = DdzWire.SeatEmpty;
                mName[seat] = "";
                mFace[seat] = -1;
                SendRoster();
                OpenRoom();
                return;
            }

            mKind[seat] = DdzWire.SeatAi;
            mName[seat] = seat == 1 ? "电脑甲" : "电脑乙";
            if (mFace[seat] < 0)
            {
                mFace[seat] = FreeFace(seat == 1 ? 1 : 9, seat);
            }

            SendRoster();
            Fill(0);
            RefreshPlay();
        }

        private void SendRoster()
        {
            var n = DdzWire.WriteRoster(mKind, mFace, mName, mBody);
            G.App.Net.Send(DdzWire.Roster, mBody, n);
        }

        private void SendAct(byte kind, int value, int[] cards, int count)
        {
            var n = DdzWire.WriteAct(mSnap.Epoch, kind, kind == DdzWire.ActPlay ? count : value, cards, mBody);
            G.App.Net.Send(DdzWire.Act, mBody, n);
        }

        private void Reject(int peer, string reason)
        {
            var raw = Encoding.UTF8.GetBytes(reason ?? "");
            G.App.Net.SendTo(peer, DdzWire.Reject, raw, raw.Length);
        }

        private int FindPeer(int peer)
        {
            for (var seat = 1; seat < 3; seat++)
            {
                if (mPeer[seat] == peer)
                {
                    return seat;
                }
            }

            return -1;
        }

        private void ShowRoster()
        {
            if (mPlay != null)
            {
                for (var i = 0; i < 3; i++)
                {
                    mSnap.Names[i] = mName[i];
                    mSnap.Face[i] = mFace[i];
                }

                mPlay.Refresh();
                return;
            }

            OpenRoom();
        }

        private void ShowHome()
        {
            OpenView("Home");
            mView.AddComponent<DdzHomeView>().Init(this);
        }

        private void OpenRoom()
        {
            OpenView("Room");
            mView.AddComponent<DdzRoomView>().Init(this);
        }

        private void OpenPlay()
        {
            mKey = -1;
            mThink = 0f;
            mDid = false;
            if (mTable != null)
            {
                Fill(0);
            }

            OpenView("Play");
            mPlay = mView.AddComponent<DdzPlayView>();
            mPlay.Init(this);
        }

        private void RefreshPlay()
        {
            if (mMode != Mode.Guest && mTable != null)
            {
                Fill(0);
            }
            else
            {
                mSnap.Note = mNote;
            }

            if (mPlay != null)
            {
                mPlay.Refresh();
            }
        }

        private void SetJoin(string text)
        {
            mNote = text ?? "";
            if (mJoin != null)
            {
                mJoin.SetStatus(mNote);
            }
        }

        private void Fail(string reason)
        {
            mNote = reason;
            DropNet();
            ShowHome();
        }

        private void DropNet()
        {
            mTable = null;
            mMode = Mode.None;
            if (G.IsReady)
            {
                G.App.Net.Stop();
            }

            ClearSeats();
        }

        private void ClearSeats()
        {
            for (var i = 0; i < 3; i++)
            {
                mKind[i] = DdzWire.SeatEmpty;
                mPeer[i] = -1;
                mName[i] = "";
                mFace[i] = -1;
            }
        }

        /// <summary>真人留下自己的头像。电脑从固定的两张起，避开已经坐下的人。</summary>
        private void PaintFaces()
        {
            mFace[0] = DdzSave.Face;
            for (var seat = 1; seat < 3; seat++)
            {
                if (mKind[seat] == DdzWire.SeatHuman && mFace[seat] >= 0)
                {
                    mFace[seat] = FreeFace(mFace[seat], seat);
                    continue;
                }

                if (mKind[seat] == DdzWire.SeatAi)
                {
                    mFace[seat] = FreeFace(seat == 1 ? 1 : 9, seat);
                }
            }
        }

        /// <summary>这一座想用 face。前面的座位已经占了就往后找。</summary>
        private int FreeFace(int face, int seat)
        {
            return DdzArt.FreeFace(mFace, seat, face);
        }

        private void OpenView(string name)
        {
            mPlay = null;
            mJoin = null;
            if (mView != null)
            {
                Destroy(mView);
                mView = null;
            }

            mView = new GameObject(name, typeof(RectTransform));
            mView.transform.SetParent(mRoot, false);
            DdzUi.Stretch((RectTransform)mView.transform);
        }

        private void SetupCamera()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.16f, 0.1f, 1f);
        }

        private void SetupCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            mRoot = (RectTransform)go.transform;
            DdzUi.Stretch(mRoot);
            if (FindObjectOfType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
        }
    }
}
