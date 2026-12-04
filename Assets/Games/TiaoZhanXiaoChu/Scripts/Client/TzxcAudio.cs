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
        private static AudioClip sSceneBgm;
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

        /// <summary>
        /// 声源挂上后把音效从 Resources 读进来，只读一次。
        /// </summary>
        public static void Bind(AudioSource source)
        {
            sSource = source;
            if (sLoaded || source == null)
            {
                return;
            }

            sLoaded = true;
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

        /// <summary>
        /// 入口销毁时停音乐并丢掉声源。AudioClip 是 Resources，不在这里销毁。
        /// </summary>
        public static void Clear()
        {
            if (sSource != null)
            {
                sSource.Stop();
            }

            sSource = null;
            sMusic = null;
            sSceneBgm = null;
        }

        /// <summary>主页和关卡都用玩家给蚁挑选的那一首，没选过就随机。</summary>
        public static void PlayHome()
        {
            Loop(SceneClip());
        }

        /// <summary>关卡循环跟主页同一首。</summary>
        public static void PlayGame()
        {
            Loop(SceneClip());
        }

        /// <summary>
        /// 这一次进游戏只定一次。没选过就随机，中途回主页不再换。
        /// </summary>
        private static AudioClip SceneClip()
        {
            if (sSceneBgm == null)
            {
                sSceneBgm = MyGame.HubBgm.Clip(MyGame.HubBgm.Game.TiaoZhan);
            }

            return sSceneBgm;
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

        /// <summary>开局短音效。</summary>
        public static void PlayStart()
        {
            Play(sStart);
        }

        /// <summary>胜利，叠上烟花和彩带。</summary>
        public static void PlayWin()
        {
            Play(sWin);
            Play(sFirework);
            Play(sConfetti);
        }

        /// <summary>联动的两只罐子一起进车位。</summary>
        public static void PlayLinkedRemove()
        {
            Play(sLinkedRemove);
        }

        /// <summary>问号盒露出来。</summary>
        public static void PlayHiddenRemove()
        {
            Play(sHiddenRemove);
        }

        /// <summary>吸尘器运转。</summary>
        public static void PlayVacuumRunning()
        {
            Play(sVacuumRunning);
        }

        /// <summary>吸尘器吸掉像素。</summary>
        public static void PlayVacuumPixel()
        {
            Play(sVacuumPixel);
        }

        /// <summary>只剩一个空车位。</summary>
        public static void PlayCapacityWarning()
        {
            Play(sCapacityWarning);
        }

        /// <summary>失败。</summary>
        public static void PlayLose()
        {
            Play(sLose);
        }

        /// <summary>按钮点击。</summary>
        public static void PlayClick()
        {
            Play(sClick);
        }

        /// <summary>点盒子并且放得下去。</summary>
        public static void PlayTap()
        {
            Play(sTap);
        }

        /// <summary>点了盒子但放不下去。</summary>
        public static void PlayTapFail()
        {
            Play(sTapFail);
        }

        /// <summary>蚂蚁吃掉一格。七段音效轮流，避免连吃同一声。</summary>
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

        /// <summary>罐子从车位消失。</summary>
        public static void PlayHole()
        {
            Play(sHole);
        }

        /// <summary>用掉一个道具。</summary>
        public static void PlayItem()
        {
            Play(sItem);
        }

        /// <summary>点下吸尘器。</summary>
        public static void PlayVacuum()
        {
            Play(sVacuum);
        }

        /// <summary>花金币复活。</summary>
        public static void PlayRevive()
        {
            Play(sRevive);
        }

        /// <summary>得到金币。</summary>
        public static void PlayCoin()
        {
            Play(sCoin);
        }

        /// <summary>商店买成。</summary>
        public static void PlayShop()
        {
            Play(sShop);
        }

        /// <summary>弹窗打开。</summary>
        public static void PlayPopup()
        {
            Play(sPopupOpen);
        }

        /// <summary>弹窗关掉。</summary>
        public static void PlayPopupClose()
        {
            Play(sPopupClose);
        }

        /// <summary>
        /// 换当前循环曲，再按声音开关决定播不播。
        /// </summary>
        private static void Loop(AudioClip clip)
        {
            sMusic = clip;
            ApplySound();
        }

        /// <summary>
        /// 叠一个短音效。没进 Play、声音关着、没有声源或没有片段就不响。
        /// </summary>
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
