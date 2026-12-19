//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 玩不过你啊的音乐和音效。缺一段就跳过
//---

using UnityEngine;

namespace WanBuGuo.Client
{

    /// <summary>声音。开关跟存档走。</summary>
    public sealed class WanAudio
    {

        private AudioSource mMusic;
        private AudioSource mSound;
        private AudioClip mClick;
        private AudioClip mMove;
        private AudioClip mError;
        private AudioClip mFail;
        private AudioClip mWin;
        private AudioClip mBgm;
        private AudioClip mGiant;
        private AudioClip mKey;
        private AudioClip mComboFx;
        private readonly AudioClip[] mCombo = new AudioClip[9];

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
            mMove = Load("move");
            mError = Load("error");
            mFail = Load("fail");
            mWin = Load("win");
            mBgm = Load("bgm");
            mGiant = Load("giant_move");
            mKey = Load("key_move");
            mComboFx = Load("combo_fx");
            for (var i = 0; i < mCombo.Length; i++)
            {
                mCombo[i] = Load("combo" + (i + 1));
            }
        }

        /// <summary>按存档决定要不要播背景音乐。</summary>
        public void ApplyMusic()
        {
            if (mMusic == null)
            {
                return;
            }

            if (WanSave.Data != null && WanSave.Data.music != 0 && mBgm != null)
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

        /// <summary>箭头离开。</summary>
        public void Move()
        {
            Play(mMove);
        }

        /// <summary>巨大箭头离开。</summary>
        public void GiantMove()
        {
            Play(mGiant != null ? mGiant : mMove);
        }

        /// <summary>关键一步。</summary>
        public void KeyMove()
        {
            Play(mKey != null ? mKey : mMove);
        }

        /// <summary>撞上。</summary>
        public void Error()
        {
            Play(mError);
        }

        /// <summary>失败。</summary>
        public void Fail()
        {
            Play(mFail);
        }

        /// <summary>过关。</summary>
        public void Win()
        {
            Play(mWin);
        }

        /// <summary>连击。超出九段就用最后一段。</summary>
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
            Play(mComboFx);
        }

        private void Play(AudioClip clip)
        {
            if (clip == null || mSound == null || WanSave.Data == null || WanSave.Data.sound == 0)
            {
                return;
            }

            mSound.PlayOneShot(clip);
        }

        private static AudioClip Load(string name)
        {
            return Resources.Load<AudioClip>("WanBuGuo/Audio/" + name);
        }
    }
}
