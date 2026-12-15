//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 发牌、出牌、报牌、吃碰杠和胡牌的声音。打开牌桌时读一次
//---

using MaJiang.Common;
using UnityEngine;

namespace MaJiang.Client
{

    /// <summary>牌桌声音。某段读不到就不出声。</summary>
    public static class MjAudio
    {

        private static AudioSource sSfx;

        private static bool sLoaded;

        private static bool sHeard;

        private static byte sPhase;

        private static readonly byte[] sRiver = new byte[MjTile.SeatCount];

        private static readonly byte[] sMeld = new byte[MjTile.SeatCount];

        private static readonly byte[] sKind = new byte[MjTile.SeatCount * 4];

        private static AudioClip sDeal;

        private static AudioClip sDiscard;

        private static AudioClip sClaim;

        private static AudioClip sWin;

        private static AudioClip sClick;

        private static readonly AudioClip[] sCall = new AudioClip[MjTile.KindCount];

        /// <summary>挂在入口上。牌桌拆掉重建时声音还在。</summary>
        public static void Bind(GameObject host)
        {
            if (sSfx != null || host == null)
            {
                return;
            }

            sSfx = host.AddComponent<AudioSource>();
            sSfx.playOnAwake = false;
            Load();
        }

        /// <summary>点按钮的一声。</summary>
        public static void Click()
        {
            Load();
            Shot(sClick);
        }

        /// <summary>回到主页。下一局的第一声从发牌算起。</summary>
        public static void Forget()
        {
            sHeard = false;
        }

        /// <summary>局面变了就配一声。没变就不出声。</summary>
        public static void Hear(MjLook look)
        {
            Load();
            if (look == null)
            {
                return;
            }

            if (!sHeard)
            {
                sHeard = true;
                Save(look);
                if (look.Phase == MjTable.PhasePlay && NoRiver(look))
                {
                    Shot(sDeal);
                }

                return;
            }

            var won = look.Phase == MjTable.PhaseOver && sPhase != MjTable.PhaseOver && !look.DrawGame;
            var dealt = look.Phase == MjTable.PhasePlay && sPhase != MjTable.PhasePlay;
            var discard = false;
            var claim = false;
            var kong = false;
            var spoken = byte.MaxValue;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                var river = look.RiverN[seat];
                if (river > sRiver[seat])
                {
                    discard = true;
                    if (river > 0)
                    {
                        spoken = look.River[seat * MjLook.RiverMax + river - 1];
                    }
                }

                var n = look.MeldN[seat];
                if (n > sMeld[seat])
                {
                    claim = true;
                }

                var shown = n < 4 ? n : 4;
                for (var i = 0; i < shown; i++)
                {
                    var kind = look.MeldKind[seat * 4 + i];
                    var at = seat * 4 + i;
                    if (kind != sKind[at] && IsKong(kind))
                    {
                        kong = true;
                    }
                }
            }

            if (won)
            {
                Shot(sWin);
            }
            else if (dealt)
            {
                Shot(sDeal);
            }
            else if (kong)
            {
                Shot(sDiscard);
            }
            else if (claim)
            {
                Shot(sClaim);
            }
            else if (discard)
            {
                Shot(sDiscard);
                Shot(Call(spoken));
            }

            Save(look);
        }

        private static bool IsKong(byte kind)
        {
            return kind == MjClaim.MeldMingKong || kind == MjClaim.MeldAnKong || kind == MjClaim.MeldBuKong;
        }

        private static bool NoRiver(MjLook look)
        {
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (look.RiverN[seat] > 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static void Save(MjLook look)
        {
            sPhase = look.Phase;
            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                sRiver[seat] = look.RiverN[seat];
                var n = look.MeldN[seat];
                sMeld[seat] = n;
                var shown = n < 4 ? n : 4;
                for (var i = 0; i < 4; i++)
                {
                    sKind[seat * 4 + i] = i < shown ? look.MeldKind[seat * 4 + i] : (byte)0;
                }
            }
        }

        private static void Load()
        {
            if (sLoaded)
            {
                return;
            }

            sLoaded = true;
            sDeal = Resources.Load<AudioClip>("MaJiang/Audio/deal");
            sDiscard = Resources.Load<AudioClip>("MaJiang/Audio/discard");
            sClaim = Resources.Load<AudioClip>("MaJiang/Audio/claim");
            sWin = Resources.Load<AudioClip>("MaJiang/Audio/win");
            sClick = Resources.Load<AudioClip>("MaJiang/Audio/click");
            for (var i = 0; i < sCall.Length; i++)
            {
                sCall[i] = Resources.Load<AudioClip>("MaJiang/Audio/call" + i);
            }
        }

        private static AudioClip Call(byte tile)
        {
            if (tile >= sCall.Length)
            {
                return null;
            }

            return sCall[tile];
        }

        private static void Shot(AudioClip clip)
        {
            if (sSfx == null || clip == null)
            {
                return;
            }

            sSfx.PlayOneShot(clip);
        }
    }
}
