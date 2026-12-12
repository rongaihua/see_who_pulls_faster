//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 发牌、叫分、出牌、春天和胜负的声音。打开牌桌时读一次
//---

using UnityEngine;
using DouDiZhu.Common;

namespace DouDiZhu.Client
{

    /// <summary>牌桌声音。短音效叠在背景音乐上。</summary>
    public static class DdzAudio
    {

        private static AudioSource sSfx;

        private static AudioSource sBgm;

        private static bool sReady;

        private static AudioClip sDeal;

        private static AudioClip sSelect;

        private static AudioClip sPlay;

        private static AudioClip sPlayLong;

        private static AudioClip sBomb;

        private static AudioClip sRocket;

        private static AudioClip sStraight;

        private static AudioClip sPairs;

        private static AudioClip sPlane;

        private static AudioClip sSpring;

        private static AudioClip sSpringBack;

        private static AudioClip sWin;

        private static AudioClip sLose;

        private static AudioClip sBottom;

        private static AudioClip sLandlord;

        private static AudioClip sHurry;

        private static AudioClip sPass;

        private static AudioClip sVoiceStraight;

        private static AudioClip sVoicePairs;

        private static AudioClip sVoicePlane;

        private static AudioClip sVoiceBomb;

        private static AudioClip sVoiceRocket;

        private static AudioClip sVoiceTriple1;

        private static AudioClip sVoiceTriple2;

        private static AudioClip sVoiceFour2;

        private static AudioClip sVoiceFourPairs;

        private static readonly AudioClip[] sBid = new AudioClip[4];

        private static readonly AudioClip[] sOne = new AudioClip[DdzCard.Ranks];

        private static readonly AudioClip[] sTwo = new AudioClip[DdzCard.Two + 1];

        private static int sEpoch = -2;

        private static int sPhase = -1;

        private static int sTurn = -1;

        private static int sBidValue = -1;

        private static int sLastCount = -1;

        private static int sLastHash;

        /// <summary>挂在入口上。牌桌拆掉重建时声音还在。</summary>
        public static void Bind(GameObject host)
        {
            if (sSfx != null || host == null)
            {
                return;
            }

            sSfx = host.AddComponent<AudioSource>();
            sSfx.playOnAwake = false;
            sBgm = host.AddComponent<AudioSource>();
            sBgm.playOnAwake = false;
            sBgm.loop = true;
            Load();
        }

        /// <summary>新的一桌。背景音乐从头放，发牌声等下一帧的局面。</summary>
        public static void BeginTable()
        {
            sEpoch = -2;
            sPhase = -1;
            sTurn = -1;
            sBidValue = -1;
            sLastCount = -1;
            sLastHash = 0;
            Load();
            if (sBgm == null)
            {
                return;
            }

            sBgm.clip = Resources.Load<AudioClip>("DouDiZhu/Audio/bgm");
            if (sBgm.clip != null && !sBgm.isPlaying)
            {
                sBgm.Play();
            }
        }

        /// <summary>离开牌桌就停背景音乐。</summary>
        public static void EndTable()
        {
            if (sBgm != null)
            {
                sBgm.Stop();
            }
        }

        /// <summary>点牌或滑牌抬起来的那一声。</summary>
        public static void Select()
        {
            Shot(sSelect);
        }

        /// <summary>快到点了提醒一声。</summary>
        public static void Hurry()
        {
            Shot(sHurry);
        }

        /// <summary>局面变了就配一声。没变就不出声。</summary>
        public static void Hear(DdzSnapshot snap)
        {
            Load();
            if (sEpoch == -2)
            {
                Remember(snap);
                if (snap.Phase == DdzTable.PhaseBid)
                {
                    Shot(sDeal);
                }

                return;
            }

            if (snap.Epoch != sEpoch)
            {
                Shot(sDeal);
                Remember(snap);
                return;
            }

            if (sPhase == DdzTable.PhaseBid && snap.Phase == DdzTable.PhaseBid)
            {
                if (snap.Bid != sBidValue && snap.Bid >= 1 && snap.Bid <= 3)
                {
                    Shot(sBid[snap.Bid]);
                }
                else if (snap.Turn != sTurn && snap.Bid == sBidValue)
                {
                    Shot(sBid[0]);
                }
            }

            if (sPhase != DdzTable.PhasePlay && snap.Phase == DdzTable.PhasePlay)
            {
                Shot(sBottom);
                Shot(sLandlord);
            }

            var hash = Hash(snap);
            if (snap.Phase == DdzTable.PhasePlay && snap.LastCount > 0 &&
                (snap.LastCount != sLastCount || hash != sLastHash))
            {
                PlayHand(snap);
            }
            else if (snap.Phase == DdzTable.PhasePlay && sPhase == DdzTable.PhasePlay &&
                     snap.Turn != sTurn && snap.LastCount == sLastCount && hash == sLastHash)
            {
                Shot(sPass);
            }

            if (sPhase != DdzTable.PhaseOver && snap.Phase == DdzTable.PhaseOver)
            {
                PlayResult(snap);
            }

            Remember(snap);
            sLastHash = hash;
        }

        private static void PlayHand(DdzSnapshot snap)
        {
            if (!DdzPattern.TryParse(snap.Last, snap.LastCount, out var pattern))
            {
                Shot(snap.LastCount >= 6 ? sPlayLong : sPlay);
                return;
            }

            var rank = pattern.Key;
            switch (pattern.Kind)
            {
                case DdzPattern.Single:
                    Shot(rank >= 0 && rank < sOne.Length ? sOne[rank] : sPlay);
                    break;
                case DdzPattern.Pair:
                    Shot(rank >= 0 && rank < sTwo.Length ? sTwo[rank] : sPlay);
                    break;
                case DdzPattern.TripleOne:
                    Shot(sVoiceTriple1);
                    break;
                case DdzPattern.TriplePair:
                    Shot(sVoiceTriple2);
                    break;
                case DdzPattern.Straight:
                    Shot(sStraight);
                    Shot(sVoiceStraight);
                    break;
                case DdzPattern.PairRun:
                    Shot(sPairs);
                    Shot(sVoicePairs);
                    break;
                case DdzPattern.Plane:
                case DdzPattern.PlaneSingle:
                case DdzPattern.PlanePair:
                    Shot(sPlane);
                    Shot(sVoicePlane);
                    break;
                case DdzPattern.FourTwo:
                    Shot(sPlayLong);
                    Shot(sVoiceFour2);
                    break;
                case DdzPattern.FourPairs:
                    Shot(sPlayLong);
                    Shot(sVoiceFourPairs);
                    break;
                case DdzPattern.Bomb:
                    Shot(sBomb);
                    Shot(sVoiceBomb);
                    break;
                case DdzPattern.Rocket:
                    Shot(sRocket);
                    Shot(sVoiceRocket);
                    break;
                default:
                    Shot(snap.LastCount >= 6 ? sPlayLong : sPlay);
                    break;
            }
        }

        private static void PlayResult(DdzSnapshot snap)
        {
            var me = snap.MySeat >= 0 && snap.MySeat < 3 ? snap.MySeat : 0;
            var landlord = snap.Landlord == me;
            var won = (snap.Winner == 1 && landlord) || (snap.Winner == 2 && !landlord);
            if (snap.Spring == 1 && won)
            {
                Shot(sSpring);
                return;
            }

            if (snap.Spring == 2 && won)
            {
                Shot(sSpringBack);
                return;
            }

            Shot(won ? sWin : sLose);
        }

        private static void Remember(DdzSnapshot snap)
        {
            sEpoch = snap.Epoch;
            sPhase = snap.Phase;
            sTurn = snap.Turn;
            sBidValue = snap.Bid;
            sLastCount = snap.LastCount;
            sLastHash = Hash(snap);
        }

        private static int Hash(DdzSnapshot snap)
        {
            var hash = snap.LastCount;
            for (var i = 0; i < snap.LastCount && i < snap.Last.Length; i++)
            {
                hash = hash * 67 + snap.Last[i] + 1;
            }

            return hash;
        }

        private static void Shot(AudioClip clip)
        {
            if (sSfx == null || clip == null)
            {
                return;
            }

            sSfx.PlayOneShot(clip);
        }

        private static void Load()
        {
            if (sReady)
            {
                return;
            }

            sReady = true;
            sDeal = Clip("deal");
            sSelect = Clip("select");
            sPlay = Clip("play");
            sPlayLong = Clip("play_long");
            sBomb = Clip("bomb");
            sRocket = Clip("rocket");
            sStraight = Clip("straight");
            sPairs = Clip("pairs");
            sPlane = Clip("plane");
            sSpring = Clip("spring");
            sSpringBack = Clip("spring_back");
            sWin = Clip("win");
            sLose = Clip("lose");
            sBottom = Clip("bottom");
            sLandlord = Clip("landlord");
            sHurry = Clip("hurry");
            sPass = Clip("pass");
            sVoiceStraight = Clip("v_straight");
            sVoicePairs = Clip("v_pairs");
            sVoicePlane = Clip("v_plane");
            sVoiceBomb = Clip("v_bomb");
            sVoiceRocket = Clip("v_rocket");
            sVoiceTriple1 = Clip("v_triple1");
            sVoiceTriple2 = Clip("v_triple2");
            sVoiceFour2 = Clip("v_four2");
            sVoiceFourPairs = Clip("v_fourpairs");
            for (var i = 0; i < sBid.Length; i++)
            {
                sBid[i] = Clip("bid" + i);
            }

            for (var i = 0; i < sOne.Length; i++)
            {
                sOne[i] = Clip("v1_" + i);
            }

            for (var i = 0; i < sTwo.Length; i++)
            {
                sTwo[i] = Clip("v2_" + i);
            }
        }

        private static AudioClip Clip(string name)
        {
            return Resources.Load<AudioClip>("DouDiZhu/Audio/" + name);
        }
    }
}
