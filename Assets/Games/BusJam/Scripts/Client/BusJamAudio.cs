//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 程序化音效。网页版是 WebAudio 合成的，这里用同样的思路生成 AudioClip。
//---------------------------------------------------------------------------------------

using System.Collections.Generic;
using UnityEngine;

namespace BusJam.Client
{
    /// <summary>音效种类</summary>
    public enum BusJamSfx
    {
        Click,
        Go,
        Honk,
        Board,
        Full,
        Depart,
        Reveal,
        Shuffle,
        Win,
        Stuck,
    }

    /// <summary>
    /// 不带音频文件：第一次要用某个音效时按包络和波形算一段 PCM。
    /// 音色照着网页版的 WebAudio 合成器来，音量压得比较低。
    /// </summary>
    public static class BusJamAudio
    {
        private const int SampleRate = 44100;
        private static readonly Dictionary<BusJamSfx, AudioClip> Clips = new Dictionary<BusJamSfx, AudioClip>();
        private static AudioSource sSfx;
        private static AudioSource sBgm;
        private static bool sOn = true;

        /// <summary>绑定声源。音效和背景音乐各一个。</summary>
        public static void Bind(AudioSource sfx, AudioSource bgm)
        {
            sSfx = sfx;
            sBgm = bgm;
            ApplyEnabled();
        }

        /// <summary>开关声音</summary>
        public static void SetEnabled(bool on)
        {
            sOn = on;
            ApplyEnabled();
        }

        /// <summary>换背景音乐</summary>
        public static void PlayBgm(AudioClip clip)
        {
            if (sBgm == null || clip == null)
            {
                return;
            }

            sBgm.clip = clip;
            sBgm.loop = true;
            if (sOn)
            {
                sBgm.Play();
            }
        }

        /// <summary>播一个音效</summary>
        public static void Play(BusJamSfx kind)
        {
            if (!sOn || sSfx == null)
            {
                return;
            }

            var clip = Get(kind);
            if (clip != null)
            {
                sSfx.PlayOneShot(clip);
            }
        }

        private static void ApplyEnabled()
        {
            if (sBgm == null)
            {
                return;
            }

            sBgm.mute = !sOn;
            if (sOn && sBgm.clip != null && !sBgm.isPlaying)
            {
                sBgm.Play();
            }
        }

        private static AudioClip Get(BusJamSfx kind)
        {
            if (Clips.TryGetValue(kind, out var clip))
            {
                return clip;
            }

            clip = Build(kind);
            Clips[kind] = clip;
            return clip;
        }

        private static AudioClip Build(BusJamSfx kind)
        {
            var samples = new List<float>(SampleRate);
            switch (kind)
            {
                case BusJamSfx.Click:
                    Tone(samples, 800f, 600f, 0.05f, 0, 0.08f, 0f);
                    break;
                case BusJamSfx.Go:
                    Tone(samples, 90f, 230f, 0.3f, 3, 0.1f, 0f);
                    Tone(samples, 180f, 440f, 0.24f, 1, 0.1f, 0f);
                    break;
                case BusJamSfx.Honk:
                    Tone(samples, 370f, 360f, 0.12f, 2, 0.1f, 0f);
                    Tone(samples, 370f, 360f, 0.16f, 2, 0.1f, 0.15f);
                    break;
                case BusJamSfx.Board:
                    Tone(samples, 540f, 700f, 0.07f, 1, 0.12f, 0f);
                    break;
                case BusJamSfx.Full:
                    Tone(samples, 660f, 660f, 0.14f, 1, 0.16f, 0f);
                    Tone(samples, 880f, 880f, 0.14f, 1, 0.16f, 0f);
                    Tone(samples, 1100f, 1100f, 0.14f, 1, 0.16f, 0f);
                    break;
                case BusJamSfx.Depart:
                    Noise(samples, 0.45f, 0.1f);
                    break;
                case BusJamSfx.Reveal:
                    Tone(samples, 600f, 1200f, 0.15f, 0, 0.12f, 0f);
                    break;
                case BusJamSfx.Shuffle:
                    Noise(samples, 0.35f, 0.16f);
                    Tone(samples, 500f, 500f, 0.08f, 0, 0.1f, 0f);
                    Tone(samples, 700f, 700f, 0.08f, 0, 0.1f, 0.05f);
                    Tone(samples, 900f, 900f, 0.08f, 0, 0.1f, 0f);
                    Tone(samples, 1200f, 1200f, 0.08f, 0, 0.1f, 0f);
                    break;
                case BusJamSfx.Win:
                    Tone(samples, 523f, 523f, 0.22f, 1, 0.16f, 0f);
                    Tone(samples, 659f, 659f, 0.22f, 1, 0.16f, 0f);
                    Tone(samples, 784f, 784f, 0.22f, 1, 0.16f, 0f);
                    Tone(samples, 1047f, 1047f, 0.22f, 1, 0.16f, 0f);
                    Tone(samples, 1319f, 1319f, 0.22f, 1, 0.16f, 0f);
                    break;
                default:
                    Tone(samples, 300f, 180f, 0.4f, 0, 0.16f, 0f);
                    break;
            }

            if (samples.Count == 0)
            {
                samples.Add(0f);
            }

            var clip = AudioClip.Create("busjam_" + kind, samples.Count, 1, SampleRate, false);
            clip.SetData(samples.ToArray(), 0);
            return clip;
        }

        /// <summary>
        /// 加一段波形。wave：0 正弦，1 三角，2 方波，3 锯齿。频率指数从 f0 滑到 f1。
        /// </summary>
        private static void Tone(List<float> samples, float f0, float f1, float duration, int wave, float volume,
            float gap)
        {
            var count = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            var phase = 0f;
            for (var i = 0; i < count; i++)
            {
                var t = i / (float)count;
                var frequency = f0 * Mathf.Pow(Mathf.Max(1f, f1) / Mathf.Max(1f, f0), t);
                phase += 2f * Mathf.PI * frequency / SampleRate;
                var value = Wave(wave, phase);
                var attack = Mathf.Clamp01(i / (0.012f * SampleRate));
                var envelope = attack * volume * Mathf.Pow(0.0001f / volume, t);
                samples.Add(value * envelope);
            }

            AddGap(samples, gap);
        }

        private static float Wave(int wave, float phase)
        {
            switch (wave)
            {
                case 1:
                    return 2f / Mathf.PI * Mathf.Asin(Mathf.Sin(phase));
                case 2:
                    return Mathf.Sin(phase) >= 0f ? 1f : -1f;
                case 3:
                {
                    var t = Mathf.Repeat(phase / (2f * Mathf.PI), 1f);
                    return 2f * t - 1f;
                }

                default:
                    return Mathf.Sin(phase);
            }
        }

        private static void Noise(List<float> samples, float duration, float volume)
        {
            var count = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            var low = 0f;
            for (var i = 0; i < count; i++)
            {
                var t = i / (float)count;
                var white = Random.value * 2f - 1f;
                low += 0.18f * (white - low);
                var attack = Mathf.Clamp01(i / (0.01f * SampleRate));
                var envelope = attack * volume * Mathf.Pow(0.0001f / volume, t);
                samples.Add(low * envelope);
            }
        }

        private static void AddGap(List<float> samples, float gap)
        {
            var count = Mathf.RoundToInt(gap * SampleRate);
            for (var i = 0; i < count; i++)
            {
                samples.Add(0f);
            }
        }
    }
}
