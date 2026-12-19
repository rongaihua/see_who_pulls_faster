//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 发牌、出牌、报牌、吃碰杠听胡和流局的声音。打开牌桌时读一次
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

        private static bool sTing;

        private static byte sPhase;

        private static readonly byte[] sRiver = new byte[MjTile.SeatCount];

        private static readonly byte[] sMeld = new byte[MjTile.SeatCount];

        private static readonly byte[] sKind = new byte[MjTile.SeatCount * 4];

        private static readonly byte[] sHand = new byte[MjTile.DealerCount + 1];

        private static readonly int[] sCount = new int[MjTile.KindCount];

        private static AudioClip sDeal;

        private static AudioClip sDiscard;

        private static AudioClip sClaim;

        private static AudioClip sWin;

        private static AudioClip sClick;

        private static AudioClip sChi;

        private static AudioClip sPeng;

        private static AudioClip sGang;

        private static AudioClip sTingClip;

        private static AudioClip sHu;

        private static AudioClip sZimo;

        private static AudioClip sLiuju;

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
            sSfx.spatialBlend = 0f;
            sSfx.volume = 1f;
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
            sTing = false;
        }

        /// <summary>局面变了就配一声。没变就不出声。</summary>
        public static void Hear(MjLook look)
        {
            Load();
            if (look == null)
            {
                return;
            }

            var ting = IsTing(look);
            if (!sHeard)
            {
                sHeard = true;
                sTing = ting;
                Save(look);
                if (look.Phase == MjTable.PhasePlay && NoRiver(look))
                {
                    Shot(sDeal);
                }

                return;
            }

            var won = look.Phase == MjTable.PhaseOver && sPhase != MjTable.PhaseOver && !look.DrawGame;
            var drawn = look.Phase == MjTable.PhaseOver && sPhase != MjTable.PhaseOver && look.DrawGame;
            var dealt = look.Phase == MjTable.PhasePlay && sPhase != MjTable.PhasePlay && OpeningBoard(look);
            var discard = false;
            var claim = false;
            var kong = false;
            var spoken = byte.MaxValue;
            var claimKind = byte.MaxValue;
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
                    claimKind = look.MeldKind[seat * 4 + n - 1];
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
                Shot((look.LastFan & MjFan.Self) != 0 ? sZimo : sHu);
            }
            else if (drawn)
            {
                Shot(sLiuju);
            }
            else if (dealt)
            {
                Shot(sDeal);
            }
            else if (kong)
            {
                Shot(sDiscard);
                Shot(sGang);
            }
            else if (claim)
            {
                Shot(sClaim);
                Shot(claimKind == MjClaim.MeldChow ? sChi : sPeng);
            }
            else if (discard)
            {
                Shot(sDiscard);
                Shot(Call(spoken));
            }

            if (ting && !sTing && look.Phase != MjTable.PhaseOver)
            {
                Shot(sTingClip);
            }

            sTing = ting;
            Save(look);
        }

        private static bool IsKong(byte kind)
        {
            return kind == MjClaim.MeldMingKong || kind == MjClaim.MeldAnKong || kind == MjClaim.MeldBuKong;
        }

        /// <summary>自己打出一张后，再摸进一张就能胡。</summary>
        private static bool IsTing(MjLook look)
        {
            if (look.Phase == MjTable.PhaseOver)
            {
                return false;
            }

            var melds = look.MeldN[look.Self];
            var n = look.MineCount;
            if (n != MjTile.HandCount - 3 * melds)
            {
                return false;
            }

            for (var i = 0; i < MjTile.KindCount; i++)
            {
                sCount[i] = 0;
            }

            for (var i = 0; i < n; i++)
            {
                sHand[i] = look.Mine[i];
                sCount[look.Mine[i]]++;
            }

            var meldShown = melds < 4 ? melds : 4;
            for (var i = 0; i < meldShown; i++)
            {
                var tile = look.MeldTile[look.Self * 4 + i];
                var kind = look.MeldKind[look.Self * 4 + i];
                if (kind == MjClaim.MeldChow)
                {
                    sCount[tile]++;
                    sCount[tile + 1]++;
                    sCount[tile + 2]++;
                }
                else
                {
                    sCount[tile] += kind == MjClaim.MeldPong ? 3 : 4;
                }
            }

            for (var tile = 0; tile < MjTile.KindCount; tile++)
            {
                if (sCount[tile] >= MjTile.Copies)
                {
                    continue;
                }

                sHand[n] = (byte)tile;
                if (MjWin.IsWin(sHand, n + 1, melds))
                {
                    return true;
                }
            }

            return false;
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

        /// <summary>新开一局才算发牌。吃碰之后从应牌回到出牌，河里可能暂时没牌，不能当成发牌。</summary>
        private static bool OpeningBoard(MjLook look)
        {
            if (!NoRiver(look))
            {
                return false;
            }

            for (var seat = 0; seat < MjTile.SeatCount; seat++)
            {
                if (look.MeldN[seat] > 0)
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
            sChi = Resources.Load<AudioClip>("MaJiang/Audio/chi");
            sPeng = Resources.Load<AudioClip>("MaJiang/Audio/peng");
            sGang = Resources.Load<AudioClip>("MaJiang/Audio/gang");
            sTingClip = Resources.Load<AudioClip>("MaJiang/Audio/ting");
            sHu = Resources.Load<AudioClip>("MaJiang/Audio/hu");
            sZimo = Resources.Load<AudioClip>("MaJiang/Audio/zimo");
            sLiuju = Resources.Load<AudioClip>("MaJiang/Audio/liuju");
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

            if (clip.loadState == AudioDataLoadState.Unloaded)
            {
                clip.LoadAudioData();
            }

            sSfx.PlayOneShot(clip);
        }
    }
}
