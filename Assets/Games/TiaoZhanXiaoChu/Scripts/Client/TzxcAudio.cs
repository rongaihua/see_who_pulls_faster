//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Desc: 《挑战消除》音乐和音效。声源挂在入口物体上，跟入口一起销毁
//---------------------------------------------------------------------------------------

using UnityEngine;

namespace Tzxc.Client
{
    /// <summary>
    /// 背景音乐走声源自己的循环，短音效用 PlayOneShot 叠在上面。
    /// 开关在 TzxcPlayerData.Sound，ApplySound 跟这个开关走。
    /// </summary>
    public static class TzxcAudio
    {
        private static AudioSource sSource;
        private static AudioClip sMusic;
        private static AudioClip sHome;
        private static AudioClip sGame;
        private static AudioClip sStart;
        private static AudioClip sWin;
        private static AudioClip sLose;
        private static AudioClip sClick;
        private static AudioClip sTap;
        private static AudioClip sTapFail;
        private static AudioClip sHole;
        private static AudioClip sItem;
        private static AudioClip sVacuum;
        private static AudioClip sRevive;
        private static AudioClip sCoin;
        private static AudioClip sShop;
        private static AudioClip sPopupOpen;
        private static AudioClip sPopupClose;
        private static AudioClip sFirework;
        private static AudioClip sLinkedRemove;
        private static AudioClip sHiddenRemove;
        private static AudioClip sVacuumRunning;
        private static AudioClip sVacuumPixel;
        private static AudioClip sCapacityWarning;
        private static AudioClip sConfetti;
        private static AudioClip[] sPops;
        private static int sPopIndex;
        private static bool sLoaded;

        public static void Bind(AudioSource source)
        {
            sSource = source;
            if (sLoaded || source == null)
            {
                return;
            }

            sLoaded = true;
            sHome = Resources.Load<AudioClip>("Tzxc/Audio/bgm_home");
            sGame = Resources.Load<AudioClip>("Tzxc/Audio/bgm_game");
            sStart = Resources.Load<AudioClip>("Tzxc/Audio/start");
            sWin = Resources.Load<AudioClip>("Tzxc/Audio/win");
            sLose = Resources.Load<AudioClip>("Tzxc/Audio/lose");
            sClick = Resources.Load<AudioClip>("Tzxc/Audio/click");
            sTap = Resources.Load<AudioClip>("Tzxc/Audio/tap");
            sTapFail = Resources.Load<AudioClip>("Tzxc/Audio/tap_fail");
            sHole = Resources.Load<AudioClip>("Tzxc/Audio/hole");
            sItem = Resources.Load<AudioClip>("Tzxc/Audio/item");
            sVacuum = Resources.Load<AudioClip>("Tzxc/Audio/vacuum");
            sRevive = Resources.Load<AudioClip>("Tzxc/Audio/revive");
            sCoin = Resources.Load<AudioClip>("Tzxc/Audio/coin");
            sShop = Resources.Load<AudioClip>("Tzxc/Audio/shop");
            sPopupOpen = Resources.Load<AudioClip>("Tzxc/Audio/popup_open");
            sPopupClose = Resources.Load<AudioClip>("Tzxc/Audio/popup_close");
            sFirework = Resources.Load<AudioClip>("Tzxc/Audio/firework");
            sLinkedRemove = Resources.Load<AudioClip>("Tzxc/Audio/linked_remove");
            sHiddenRemove = Resources.Load<AudioClip>("Tzxc/Audio/hidden_remove");
            sVacuumRunning = Resources.Load<AudioClip>("Tzxc/Audio/vacuum_running");
            sVacuumPixel = Resources.Load<AudioClip>("Tzxc/Audio/vacuum_pixel");
            sCapacityWarning = Resources.Load<AudioClip>("Tzxc/Audio/capacity_warning");
            sConfetti = Resources.Load<AudioClip>("Tzxc/Audio/confetti");
            sPops = new AudioClip[7];
            for (var i = 0; i < sPops.Length; i++)
            {
                sPops[i] = Resources.Load<AudioClip>("Tzxc/Audio/pop" + (i + 1).ToString());
            }
        }

        public static void Clear()
        {
            if (sSource != null)
            {
                sSource.Stop();
            }

            sSource = null;
            sMusic = null;
        }

        public static void PlayHome()
        {
            Loop(sHome);
        }

        public static void PlayGame()
        {
            Loop(sGame);
        }

        /// <summary>
        /// 声音开关变了就停掉或接上当前这首。
        /// </summary>
        public static void ApplySound()
        {
            if (sSource == null || !Application.isPlaying)
            {
                return;
            }

            if (!TzxcPlayerData.Sound || sMusic == null)
            {
                if (sSource.isPlaying)
                {
                    sSource.Stop();
                }

                return;
            }

            if (sSource.clip == sMusic && sSource.isPlaying)
            {
                return;
            }

            sSource.clip = sMusic;
            sSource.loop = true;
            sSource.Play();
        }

        public static void PlayStart()
        {
            Play(sStart);
        }

        public static void PlayWin()
        {
            Play(sWin);
            Play(sFirework);
            Play(sConfetti);
        }

        public static void PlayLinkedRemove()
        {
            Play(sLinkedRemove);
        }

        public static void PlayHiddenRemove()
        {
            Play(sHiddenRemove);
        }

        public static void PlayVacuumRunning()
        {
            Play(sVacuumRunning);
        }

        public static void PlayVacuumPixel()
        {
            Play(sVacuumPixel);
        }

        public static void PlayCapacityWarning()
        {
            Play(sCapacityWarning);
        }

        public static void PlayLose()
        {
            Play(sLose);
        }

        public static void PlayClick()
        {
            Play(sClick);
        }

        public static void PlayTap()
        {
            Play(sTap);
        }

        public static void PlayTapFail()
        {
            Play(sTapFail);
        }

        public static void PlayPop()
        {
            if (sPops == null || sPops.Length == 0)
            {
                return;
            }

            var clip = sPops[sPopIndex];
            sPopIndex++;
            if (sPopIndex >= sPops.Length)
            {
                sPopIndex = 0;
            }

            Play(clip);
        }

        public static void PlayHole()
        {
            Play(sHole);
        }

        public static void PlayItem()
        {
            Play(sItem);
        }

        public static void PlayVacuum()
        {
            Play(sVacuum);
        }

        public static void PlayRevive()
        {
            Play(sRevive);
        }

        public static void PlayCoin()
        {
            Play(sCoin);
        }

        public static void PlayShop()
        {
            Play(sShop);
        }

        public static void PlayPopup()
        {
            Play(sPopupOpen);
        }

        public static void PlayPopupClose()
        {
            Play(sPopupClose);
        }

        private static void Loop(AudioClip clip)
        {
            sMusic = clip;
            ApplySound();
        }

        private static void Play(AudioClip clip)
        {
            if (!Application.isPlaying || !TzxcPlayerData.Sound || sSource == null || clip == null)
            {
                return;
            }

            sSource.PlayOneShot(clip);
        }
    }
}
