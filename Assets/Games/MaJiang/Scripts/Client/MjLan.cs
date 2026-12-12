//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 局域网一桌。房主握有牌墙，空位由电脑补，断线则摸牌就打、应答就过
//---

using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using MaJiang.Common;
using MyGame;

namespace MaJiang.Client
{

    /// <summary>
    /// 房主权威的一桌。客人只收自己的牌和公开步。
    /// 开打后不再入座。房主掉线这间房就结束。
    /// </summary>
    public sealed class MjLan
    {

        public const int ModeOff = 0;

        public const int ModeHost = 1;

        public const int ModeGuest = 2;

        public int Mode;

        public bool Playing;

        public bool Busy;

        public readonly MjLook Look = new MjLook();

        public string Note = "";

        private MjTable mTable;

        private readonly byte[] mKind = new byte[MjTile.SeatCount];

        private readonly byte[] mReady = new byte[MjTile.SeatCount];

        private readonly string[] mName = new string[MjTile.SeatCount];

        private readonly int[] mPeer = new int[MjTile.SeatCount];

        private readonly byte[] mBody = new byte[MjWire.MaxBody];

        private readonly byte[] mSnapHead = new byte[MjWire.MaxBody];

        private readonly byte[] mSnapRiver = new byte[MjWire.MaxBody];

        private readonly MjLook mSendLook = new MjLook();

        private System.Random mRandom;

        private int mKey = -1;

        private float mWait;

        private Action mChanged;

        private Action<string> mDead;

        public bool IsHost => Mode == ModeHost;

        public bool IsGuest => Mode == ModeGuest;

        public bool InRoom => IsHost || (IsGuest && Look.Self > 0 && mKind[Look.Self] == MjWire.SeatHuman);

        public bool AllowAgain => IsHost && mTable != null && mTable.Phase == MjTable.PhaseOver;

        /// <summary>本机局域网地址。没有就写回环。</summary>
        public static string LocalIp()
        {
            try
            {
                var nics = NetworkInterface.GetAllNetworkInterfaces();
                for (var i = 0; i < nics.Length; i++)
                {
                    var nic = nics[i];
                    if (nic.OperationalStatus != OperationalStatus.Up ||
                        nic.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    {
                        continue;
                    }

                    var addresses = nic.GetIPProperties().UnicastAddresses;
                    for (var j = 0; j < addresses.Count; j++)
                    {
                        var address = addresses[j].Address;
                        if (address.AddressFamily != AddressFamily.InterNetwork)
                        {
                            continue;
                        }

                        var text = address.ToString();
                        if (text.StartsWith("169.254."))
                        {
                            continue;
                        }

                        return text;
                    }
                }
            }
            catch (Exception)
            {
            }

            return "127.0.0.1";
        }

        public string Address => LocalIp() + ":" + MjWire.Port;

        /// <summary>局面变了就刷新，房主掉线就结束。</summary>
        public void Bind(System.Random random, Action changed, Action<string> dead)
        {
            mRandom = random;
            mChanged = changed;
            mDead = dead;
        }

        /// <summary>停掉监听和连接。</summary>
        public void Stop()
        {
            Mode = ModeOff;
            Playing = false;
            Busy = false;
            mTable = null;
            if (G.IsReady)
            {
                G.App.Net.Stop();
            }
        }

        /// <summary>自己当房主，坐座位 0。</summary>
        public bool Host(string name)
        {
            Stop();
            try
            {
                G.App.Net.StartServer(MjWire.Port);
            }
            catch (Exception)
            {
                Note = "端口被占用";
                return false;
            }

            Mode = ModeHost;
            ClearSeats();
            mName[0] = MjWire.Clip(name);
            mKind[0] = MjWire.SeatHuman;
            mReady[0] = MjWire.ReadyOn;
            mPeer[0] = -1;
            Look.Self = 0;
            Note = "";
            return true;
        }

        /// <summary>连向房主。地址可以带端口。</summary>
        public bool Join(string text, string name)
        {
            var ip = text == null ? "" : text.Trim();
            var port = MjWire.Port;
            var colon = ip.LastIndexOf(':');
            if (colon > 0 && int.TryParse(ip.Substring(colon + 1), out var parsed) && parsed > 0 && parsed < 65536)
            {
                port = parsed;
                ip = ip.Substring(0, colon).Trim();
            }

            if (ip.Length == 0)
            {
                Note = "先填房主的地址";
                return false;
            }

            Stop();
            Mode = ModeGuest;
            ClearSeats();
            mName[0] = MjWire.Clip(name);
            Note = "正在连接";
            G.App.Net.Connect(ip, port);
            return true;
        }

        public void ToggleReady()
        {
            if (!IsGuest)
            {
                return;
            }

            var mine = Look.Self;
            mReady[mine] = mReady[mine] == MjWire.ReadyOn ? MjWire.ReadyOff : MjWire.ReadyOn;
            mBody[0] = mReady[mine];
            G.App.Net.Send(MjWire.Ready, mBody, 1);
        }

        public string ReadyLabel => mReady[Look.Self] == MjWire.ReadyOn ? "取消准备" : "准备";

        /// <summary>房主开局。空位改成电脑。开打后不再加人。</summary>
        public void StartMatch()
        {
            if (!IsHost || mTable != null)
            {
                return;
            }

            FillAi();
            mTable = new MjTable();
            if (!mTable.Begin(new RandomIndexRng(mRandom)))
            {
                mTable = null;
                Note = "这一局没能开起来";
                mChanged?.Invoke();
                return;
            }

            Playing = true;
            Note = "";
            mKey = -1;
            mWait = 0f;
            mBody[0] = MjWire.ReadyStart;
            G.App.Net.Send(MjWire.Ready, mBody, 1);
            SendRoster();
            SendDeals();
            Publish(0);
        }

        /// <summary>房主再来一局。分数和庄家留着。</summary>
        public void Again()
        {
            if (!AllowAgain)
            {
                return;
            }

            if (!mTable.Next(new RandomIndexRng(mRandom)))
            {
                return;
            }

            Note = "";
            mKey = -1;
            mWait = 0f;
            mBody[0] = MjWire.ReadyStart;
            G.App.Net.Send(MjWire.Ready, mBody, 1);
            SendDeals();
            Publish(0);
        }

        /// <summary>出牌或吃碰杠胡过。客人只发请求。</summary>
        public void Act(byte act, byte tile)
        {
            if (IsGuest)
            {
                if (Busy || !Playing)
                {
                    return;
                }

                Busy = true;
                var n = MjWire.WriteAct(act, tile, mBody);
                G.App.Net.Send(MjWire.Act, mBody, n);
                return;
            }

            if (!IsHost || mTable == null)
            {
                return;
            }

            var before = mTable.EventCount;
            if (!mTable.Apply(0, act, tile))
            {
                return;
            }

            Publish(before);
        }

        public string SeatLine(int seat)
        {
            if (seat < 0 || seat >= MjTile.SeatCount)
            {
                return "";
            }

            if (mKind[seat] == MjWire.SeatEmpty)
            {
                return (seat + 1) + "  空位";
            }

            var name = string.IsNullOrEmpty(mName[seat]) ? "玩家" : mName[seat];
            if (mKind[seat] == MjWire.SeatAi)
            {
                return (seat + 1) + "  " + name + "  电脑";
            }

            var ready = mReady[seat] == MjWire.ReadyOn ? "  已准备" : "";
            if (mTable != null && seat != 0 && mPeer[seat] < 0)
            {
                return (seat + 1) + "  " + name + "  断线";
            }

            return (seat + 1) + "  " + name + ready;
        }

        public void OnConnected()
        {
            if (!IsGuest)
            {
                return;
            }

            var n = MjWire.WriteJoin(mName[0], mBody);
            G.App.Net.Send(MjWire.Join, mBody, n);
            Note = "已经连上，等待开局";
            mChanged?.Invoke();
        }

        public void OnFailed(string reason)
        {
            if (!IsGuest)
            {
                return;
            }

            var ended = Playing;
            Stop();
            Note = ended ? "房主掉线，房间结束" : (string.IsNullOrEmpty(reason) ? "连接断开" : reason);
            mDead?.Invoke(Note);
        }

        public void OnClosed(int peer)
        {
            if (!IsHost)
            {
                return;
            }

            var seat = FindPeer(peer);
            if (seat < 0)
            {
                return;
            }

            mPeer[seat] = -1;
            if (mTable == null)
            {
                mKind[seat] = MjWire.SeatEmpty;
                mName[seat] = "";
                mReady[seat] = 0;
                SendRoster();
                mChanged?.Invoke();
                return;
            }

            mWait = 0f;
            SendRoster();
            Paint();
        }

        public void OnPacket(NetPacket packet)
        {
            if (IsHost)
            {
                OnHost(packet);
                return;
            }

            if (IsGuest)
            {
                OnGuest(packet);
            }
        }

        /// <summary>电脑立刻补，断线的人停一会再托管。</summary>
        public void Tick(float dt)
        {
            if (!IsHost || mTable == null || mTable.Phase == MjTable.PhaseOver)
            {
                return;
            }

            var key = mTable.Phase * 10 + mTable.Turn + mTable.EventCount * 20;
            if (key != mKey)
            {
                mKey = key;
                mWait = 0f;
            }

            mWait += dt;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (!mTable.Needs(seat))
                {
                    continue;
                }

                mSendLook.Copy(mTable, seat, null);
                if (!mSendLook.OnlyPass())
                {
                    continue;
                }

                var before = mTable.EventCount;
                if (!mTable.Apply(seat, MjTable.ActPass, 0))
                {
                    continue;
                }

                mWait = 0f;
                Publish(before);
                return;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (!mTable.Needs(seat) || mKind[seat] != MjWire.SeatAi || mWait < MjWire.AiDelay)
                {
                    continue;
                }

                byte act;
                byte tile;
                if (MjAi.Choose(mTable, seat, out act, out tile))
                {
                    var before = mTable.EventCount;
                    if (mTable.Apply(seat, act, tile))
                    {
                        mWait = 0f;
                        Publish(before);
                    }
                }

                return;
            }

            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                if (!mTable.Needs(seat) || !Away(seat) || mWait < MjWire.AwayLimit)
                {
                    continue;
                }

                byte act;
                byte tile;
                if (!MjWire.Timeout(mTable, seat, out act, out tile))
                {
                    continue;
                }

                var before = mTable.EventCount;
                if (mTable.Apply(seat, act, tile))
                {
                    mWait = 0f;
                    Publish(before);
                }

                return;
            }
        }

        private void OnHost(NetPacket packet)
        {
            if (packet.Type == MjWire.Join)
            {
                TakeJoin(packet.PeerId, packet.Body);
                return;
            }

            var seat = FindPeer(packet.PeerId);
            if (seat < 0)
            {
                return;
            }

            if (packet.Type == MjWire.Ready && packet.Body != null && packet.Body.Length > 0 && mTable == null)
            {
                var flag = packet.Body[0];
                if (flag == MjWire.ReadyOn || flag == MjWire.ReadyOff)
                {
                    mReady[seat] = flag;
                    SendRoster();
                    mChanged?.Invoke();
                }

                return;
            }

            if (packet.Type != MjWire.Act || mTable == null)
            {
                return;
            }

            byte act;
            byte tile;
            if (!MjWire.ReadAct(packet.Body, packet.Body == null ? 0 : packet.Body.Length, out act, out tile))
            {
                return;
            }

            var before = mTable.EventCount;
            if (!mTable.Apply(seat, act, tile))
            {
                SendTurn(seat);
                return;
            }

            Publish(before);
        }

        private void TakeJoin(int peer, byte[] body)
        {
            var name = MjWire.ReadJoin(body, body == null ? 0 : body.Length);
            if (mTable != null)
            {
                var seat = FindAway(name);
                if (seat < 0)
                {
                    var n = MjWire.WriteReject("已经开局", mBody);
                    G.App.Net.SendTo(peer, MjWire.Roster, mBody, n);
                    return;
                }

                mPeer[seat] = peer;
                SendRoster();
                SendSnap(seat);
                SendTurn(seat);
                Paint();
                return;
            }

            var empty = -1;
            for (var i = 1; i < MjTile.SeatCount; i++)
            {
                if (mKind[i] == MjWire.SeatEmpty)
                {
                    empty = i;
                    break;
                }
            }

            if (empty < 0)
            {
                var n = MjWire.WriteReject("人满了", mBody);
                G.App.Net.SendTo(peer, MjWire.Roster, mBody, n);
                return;
            }

            mPeer[empty] = peer;
            mKind[empty] = MjWire.SeatHuman;
            mName[empty] = name;
            mReady[empty] = 0;
            SendRoster();
            mChanged?.Invoke();
        }

        private void OnGuest(NetPacket packet)
        {
            if (packet.Type == MjWire.Roster)
            {
                string reject;
                if (!MjWire.ReadRoster(packet.Body, packet.Body == null ? 0 : packet.Body.Length, out var self, mKind,
                        mReady, mName, out reject))
                {
                    Stop();
                    Note = string.IsNullOrEmpty(reject) ? "没能坐下" : reject;
                    mDead?.Invoke(Note);
                    return;
                }

                Look.Self = self;
                for (var i = 0; i < mName.Length; i++)
                {
                    Look.Names[i] = mName[i];
                }

                mChanged?.Invoke();
                return;
            }

            if (packet.Type == MjWire.Deal)
            {
                if (MjWire.ReadDeal(packet.Body, packet.Body == null ? 0 : packet.Body.Length, Look))
                {
                    Playing = true;
                    Busy = false;
                    Note = "";
                    for (var i = 0; i < mName.Length; i++)
                    {
                        Look.Names[i] = mName[i];
                    }

                    mChanged?.Invoke();
                }

                return;
            }

            if (!Playing)
            {
                return;
            }

            if (packet.Type == MjWire.Event)
            {
                if (MjWire.ReadEvent(packet.Body, packet.Body == null ? 0 : packet.Body.Length, Look))
                {
                    Busy = false;
                    mChanged?.Invoke();
                }

                return;
            }

            if (packet.Type == MjWire.Draw && packet.Body != null && packet.Body.Length > 0)
            {
                Look.TakeDrawn(packet.Body[0]);
                Busy = false;
                mChanged?.Invoke();
                return;
            }

            if (packet.Type == MjWire.Turn)
            {
                if (MjWire.ReadTurn(packet.Body, packet.Body == null ? 0 : packet.Body.Length, Look))
                {
                    if (Look.OnlyPass())
                    {
                        Act(MjTable.ActPass, 0);
                    }
                    else
                    {
                        Busy = false;
                    }

                    mChanged?.Invoke();
                }

                return;
            }

            if (packet.Type == MjWire.Settle)
            {
                if (MjWire.ReadSettle(packet.Body, packet.Body == null ? 0 : packet.Body.Length, Look))
                {
                    Busy = false;
                    Note = Look.ResultText();
                    mChanged?.Invoke();
                }

                return;
            }

            if (packet.Type == MjWire.Snap &&
                Look.ReadSnap(packet.Body, packet.Body == null ? 0 : packet.Body.Length))
            {
                Playing = true;
                Busy = false;
                Note = Look.Phase == MjTable.PhaseOver ? Look.ResultText() : "";
                mChanged?.Invoke();
            }
        }

        private void Publish(int before)
        {
            for (var i = before; i < mTable.EventCount; i++)
            {
                var n = MjWire.WriteEvent(mTable, i, mBody);
                G.App.Net.Send(MjWire.Event, mBody, n);
                var ev = mTable.EventAt(i);
                if (ev.Kind != MjTable.EvDraw && ev.Kind != MjTable.EvReplace)
                {
                    continue;
                }

                var count = mTable.HandCount(ev.Seat);
                if (count < 1)
                {
                    continue;
                }

                var tile = mTable.HandAt(ev.Seat, count - 1);
                var drawN = MjWire.WriteDraw(tile, mBody);
                SendToSeat(ev.Seat, MjWire.Draw, drawN);
            }

            if (mTable.Phase == MjTable.PhaseOver)
            {
                var n = MjWire.WriteSettle(mTable, mBody);
                G.App.Net.Send(MjWire.Settle, mBody, n);
                Note = "";
            }
            else
            {
                for (var seat = 1; seat < MjTile.SeatCount; seat++)
                {
                    SendTurn(seat);
                }
            }

            Paint();
        }

        private void SendTurn(int seat)
        {
            if (mPeer[seat] < 0 || mKind[seat] != MjWire.SeatHuman)
            {
                return;
            }

            mSendLook.Copy(mTable, seat, null);
            var n = MjWire.WriteTurn(mSendLook, mBody);
            G.App.Net.SendTo(mPeer[seat], MjWire.Turn, mBody, n);
        }

        private void SendSnap(int seat)
        {
            mSendLook.Copy(mTable, seat, null);
            int headN;
            int riverN;
            if (!MjWire.WriteSnap(mSendLook, mSnapHead, out headN, mSnapRiver, out riverN))
            {
                return;
            }

            G.App.Net.SendTo(mPeer[seat], MjWire.Snap, mSnapHead, headN);
            if (riverN > 0)
            {
                G.App.Net.SendTo(mPeer[seat], MjWire.Snap, mSnapRiver, riverN);
            }
        }

        private void SendDeals()
        {
            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                var n = MjWire.WriteDeal(mTable, seat, mBody);
                SendToSeat(seat, MjWire.Deal, n);
            }
        }

        private void SendToSeat(int seat, byte type, int length)
        {
            if (length < 1 || seat <= 0 || mPeer[seat] < 0 || mKind[seat] != MjWire.SeatHuman)
            {
                return;
            }

            G.App.Net.SendTo(mPeer[seat], type, mBody, length);
        }

        private void SendRoster()
        {
            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                if (mPeer[seat] < 0)
                {
                    continue;
                }

                var n = MjWire.WriteRoster(seat, mKind, mReady, mName, mBody);
                G.App.Net.SendTo(mPeer[seat], MjWire.Roster, mBody, n);
            }
        }

        private void Paint()
        {
            Look.Copy(mTable, 0, null);
            for (var seat = 0; seat < mName.Length; seat++)
            {
                var name = mName[seat];
                if (mTable != null && seat != 0 && mKind[seat] == MjWire.SeatHuman && mPeer[seat] < 0 &&
                    !string.IsNullOrEmpty(name))
                {
                    name += " 断线";
                }

                Look.Names[seat] = name;
            }

            if (mTable.Phase == MjTable.PhaseOver)
            {
                Note = Look.ResultText();
            }

            mChanged?.Invoke();
        }

        private void FillAi()
        {
            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                if (mKind[seat] == MjWire.SeatHuman)
                {
                    continue;
                }

                mKind[seat] = MjWire.SeatAi;
                mName[seat] = seat == 1 ? "电脑下家" : seat == 2 ? "电脑对家" : "电脑上家";
                mReady[seat] = 0;
                mPeer[seat] = -1;
            }
        }

        private bool Away(int seat)
        {
            return mKind[seat] == MjWire.SeatHuman && mPeer[seat] < 0;
        }

        private int FindPeer(int peer)
        {
            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                if (mPeer[seat] == peer)
                {
                    return seat;
                }
            }

            return -1;
        }

        private int FindAway(string name)
        {
            for (var seat = 1; seat < MjTile.SeatCount; seat++)
            {
                if (mKind[seat] == MjWire.SeatHuman && mPeer[seat] < 0 && mName[seat] == name)
                {
                    return seat;
                }
            }

            return -1;
        }

        private void ClearSeats()
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                mKind[seat] = MjWire.SeatEmpty;
                mReady[seat] = 0;
                mName[seat] = "";
                mPeer[seat] = -1;
            }
        }
    }
}
