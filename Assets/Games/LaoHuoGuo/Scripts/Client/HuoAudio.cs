//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 捞火锅啊的音乐和音效。缺一段就跳过
//---

using UnityEngine;

namespace LaoHuoGuo.Client
{

    /// <summary>声音。开关跟存档走。</summary>
    public sealed class HuoAudio
    {

        private AudioSource mMusic;
        private AudioSource mSound;
        private AudioClip mClick;
        private AudioClip mFood;
        private AudioClip mItem;
        private AudioClip mPot;
        private AudioClip mPlate;
        private AudioClip mPlateClear;
        private AudioClip mPlateHit;
        private AudioClip mClear;
        private AudioClip mNewPlate;
        private AudioClip mWin;
        private AudioClip mLose;
        private AudioClip mDie;
        private AudioClip mRetry;
        private AudioClip mUnlock;
        private AudioClip mCountdown;
        private AudioClip mIce;
        private AudioClip mAttr2;
        private AudioClip mAttr5;
        private AudioClip mBoom;
        private AudioClip mBoomStep;
        private AudioClip mBgm;
        private AudioClip mGuide1;
        private AudioClip mGuide2;
        private AudioClip mGuide3;
        private readonly AudioClip[] mCombo = new AudioClip[12];
        private readonly AudioClip[] mConflate = new AudioClip[3];

        /// <summary>挂到入口物体上。</summary>
        public void Bind(GameObject host)
        {
            mMusic = host.AddComponent<AudioSource>();
            mMusic.playOnAwake = false;
            mMusic.loop = true;
            mMusic.spatialBlend = 0f;
            mSound = host.AddComponent<AudioSource>();
            mSound.playOnAwake = false;
            mSound.spatialBlend = 0f;
            mClick = Load("click");
            mFood = Load("food");
            mItem = Load("item");
            mPot = Load("pot");
            mPlate = Load("plate");
            mPlateClear = Load("plateclear");
            mPlateHit = Load("platehit");
            mClear = Load("clear");
            mNewPlate = Load("newplate");
            mWin = Load("win");
            mLose = Load("lose");
            mDie = Load("die");
            mRetry = Load("retry");
            mUnlock = Load("unlock");
            mCountdown = Load("countdown");
            mIce = Load("ice");
            mAttr2 = Load("attr2");
            mAttr5 = Load("attr5");
            mBoom = Load("boom");
            mBoomStep = Load("boomstep");
            mBgm = Load("bgm");
            mGuide1 = Load("guide1");
            mGuide2 = Load("guide2");
            mGuide3 = Load("guide3");
            for (var i = 0; i < mCombo.Length; i++)
            {
                mCombo[i] = Load("combo" + (i + 1));
            }

            for (var i = 0; i < mConflate.Length; i++)
            {
                mConflate[i] = Load("conflate" + (i + 1));
            }
        }

        /// <summary>按存档决定要不要播背景音乐。</summary>
        public void ApplyMusic()
        {
            if (mMusic == null)
            {
                return;
            }

            if (HuoSave.Data != null && HuoSave.Data.music != 0 && mBgm != null)
            {
                if (mMusic.clip != mBgm)
                {
                    mMusic.clip = mBgm;
                }

                if (!mMusic.isPlaying)
                {
                    mMusic.Play();
                }
            }
            else
            {
                mMusic.Stop();
            }
        }

        /// <summary>按钮。</summary>
        public void Click()
        {
            Play(mClick);
        }

        /// <summary>点食材。</summary>
        public void Food()
        {
            Play(mFood);
        }

        /// <summary>道具。</summary>
        public void Item()
        {
            Play(mItem);
        }

        /// <summary>进锅。</summary>
        public void Pot()
        {
            Play(mPot);
        }

        /// <summary>盘子。</summary>
        public void Plate()
        {
            Play(mPlate);
        }

        /// <summary>空盘消失。</summary>
        public void PlateClear()
        {
            Play(mPlateClear != null ? mPlateClear : mClear);
        }

        /// <summary>盘子相撞。</summary>
        public void PlateHit()
        {
            Play(mPlateHit != null ? mPlateHit : mPlate);
        }

        /// <summary>清空或三消。</summary>
        public void Clear()
        {
            Play(mClear);
        }

        /// <summary>新盘子。</summary>
        public void NewPlate()
        {
            Play(mNewPlate);
        }

        /// <summary>过关。</summary>
        public void Win()
        {
            Play(mWin);
        }

        /// <summary>失败。</summary>
        public void Fail()
        {
            Play(mLose != null ? mLose : mDie);
        }

        /// <summary>重开。</summary>
        public void Retry()
        {
            Play(mRetry);
        }

        /// <summary>解锁空位。</summary>
        public void Unlock()
        {
            Play(mUnlock);
        }

        /// <summary>只剩一个空位。</summary>
        public void LastHole()
        {
            Play(mCountdown);
        }

        /// <summary>冰块一类的提示音。</summary>
        public void Ice()
        {
            Play(mIce);
        }

        /// <summary>开局提示。</summary>
        public void Guide(int stage)
        {
            if (stage == 1)
            {
                Play(mGuide1);
            }
            else if (stage == 2)
            {
                Play(mGuide2);
            }
            else if (stage == 3)
            {
                Play(mGuide3);
            }
        }

        /// <summary>连击。超出十二段就用最后一段。</summary>
        public void Combo(int combo)
        {
            if (combo <= 1)
            {
                return;
            }

            var index = combo - 2;
            if (index >= mCombo.Length)
            {
                index = mCombo.Length - 1;
            }

            Play(mCombo[index]);
            var conflate = combo - 2;
            if (conflate >= mConflate.Length)
            {
                conflate = mConflate.Length - 1;
            }

            if (conflate >= 0)
            {
                Play(mConflate[conflate]);
            }
        }

        /// <summary>完成订单时带一下属性音。</summary>
        public void OrderDone()
        {
            Play(mAttr2 != null ? mAttr2 : mAttr5);
        }

        /// <summary>洗牌或炸弹一类的动作音。</summary>
        public void Boom()
        {
            Play(mBoom != null ? mBoom : mBoomStep);
        }

        private void Play(AudioClip clip)
        {
            if (clip == null || mSound == null || HuoSave.Data == null || HuoSave.Data.sound == 0)
            {
                return;
            }

            mSound.PlayOneShot(clip);
        }

        private static AudioClip Load(string name)
        {
            return Resources.Load<AudioClip>("LaoHuoGuo/Audio/" + name);
        }
    }
}
