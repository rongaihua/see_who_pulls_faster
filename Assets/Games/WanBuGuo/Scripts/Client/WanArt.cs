//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-19
// Desc: 打开界面时读一次玩不过你啊的图。读不到的那一张退回色块
//---

using UnityEngine;

namespace WanBuGuo.Client
{

    /// <summary>本局用到的图。缺图时对应字段为空。</summary>
    public sealed class WanArt
    {

        /// <summary>箭头头，默认朝上。</summary>
        public Sprite Head;

        /// <summary>另一种箭头头。</summary>
        public Sprite HeadB;

        /// <summary>第三种箭头头。</summary>
        public Sprite HeadC;

        /// <summary>挡住时的红头。</summary>
        public Sprite HeadRed;

        /// <summary>箭头身体，默认横放，两格长。</summary>
        public Sprite Body;

        /// <summary>挡住时的红身体。</summary>
        public Sprite BodyRed;

        /// <summary>折角上的点。</summary>
        public Sprite SnakeDot;

        /// <summary>巨大箭头。</summary>
        public Sprite Giant;

        /// <summary>原作干净箭头头，默认朝上。</summary>
        public Sprite Arrow;

        /// <summary>棋盘点。</summary>
        public Sprite Dot;

        /// <summary>辅助线箭头。</summary>
        public Sprite ArrowMark;

        /// <summary>生命。</summary>
        public Sprite Heart;

        /// <summary>空心。</summary>
        public Sprite HeartOff;

        /// <summary>按钮底。</summary>
        public Sprite Button;

        /// <summary>提示。</summary>
        public Sprite Hint;

        /// <summary>辅助线开。</summary>
        public Sprite GuideOn;

        /// <summary>辅助线关。</summary>
        public Sprite GuideOff;

        /// <summary>设置。</summary>
        public Sprite Settings;

        /// <summary>时钟。</summary>
        public Sprite Clock;

        /// <summary>时间底。</summary>
        public Sprite TimeBg;

        /// <summary>标志。</summary>
        public Sprite Logo;

        /// <summary>上板面。</summary>
        public Sprite Board;

        /// <summary>道具按钮底。</summary>
        public Sprite ToolBg;

        /// <summary>木桩。</summary>
        public Sprite Block;

        /// <summary>木桩将消失。</summary>
        public Sprite BlockGlow;

        /// <summary>木桩剩余不多。</summary>
        public Sprite BlockRed;

        /// <summary>黑洞。</summary>
        public Sprite Hole;

        /// <summary>黑洞光。</summary>
        public Sprite HoleGlow;

        /// <summary>黑洞旋转帧。</summary>
        public readonly Sprite[] HoleFrames = new Sprite[4];

        /// <summary>管道。</summary>
        public Sprite Pipe;

        /// <summary>管道弯头。</summary>
        public Sprite PipeL;

        /// <summary>传送门一头。</summary>
        public Sprite Portal;

        /// <summary>传送门另一头。</summary>
        public Sprite PortalB;

        /// <summary>传送门光。</summary>
        public Sprite PortalGlow;

        /// <summary>另一头的光。</summary>
        public Sprite PortalBGlow;

        /// <summary>满血通关。</summary>
        public Sprite ResultPerfect;

        /// <summary>失败心。</summary>
        public Sprite ResultHeart;

        /// <summary>失败钟。</summary>
        public Sprite ResultClock;

        /// <summary>连击字。</summary>
        public Sprite Combo;

        /// <summary>读 Resources 里的图。</summary>
        public void Load()
        {
            Head = MakeTintable(LoadSprite("head"));
            HeadB = MakeTintable(LoadSprite("head_b"));
            HeadC = MakeTintable(LoadSprite("head_c"));
            HeadRed = LoadSprite("head_red");
            Body = MakeTintable(LoadSprite("body"));
            BodyRed = LoadSprite("body_red");
            SnakeDot = LoadSprite("snake_dot");
            Giant = MakeTintable(LoadSprite("giant"));
            Arrow = MakeTintable(LoadSprite("arrow"));
            Dot = LoadSprite("dot");
            ArrowMark = LoadSprite("arrow_mark");
            Heart = LoadSprite("heart_on");
            if (Heart == null)
            {
                Heart = LoadSprite("heart");
            }

            HeartOff = LoadSprite("heart_off");
            Button = LoadSprite("btn1");
            if (Button == null)
            {
                Button = LoadSprite("btn");
            }

            Hint = LoadSprite("hint_bulb");
            if (Hint == null)
            {
                Hint = LoadSprite("hint");
            }

            GuideOn = LoadSprite("guide_on");
            GuideOff = LoadSprite("guide_off");
            Settings = LoadSprite("settings");
            Clock = LoadSprite("clock");
            TimeBg = LoadSprite("time_bg");
            Logo = LoadSprite("logo");
            Board = LoadSprite("board");
            ToolBg = LoadSprite("tool_bg");
            Block = LoadSprite("block");
            BlockGlow = LoadSprite("block_glow");
            BlockRed = LoadSprite("block_red");
            Hole = LoadSprite("hole");
            HoleGlow = LoadSprite("hole_glow");
            HoleFrames[0] = LoadSprite("hole_0");
            HoleFrames[1] = LoadSprite("hole_1");
            HoleFrames[2] = LoadSprite("hole_2");
            HoleFrames[3] = LoadSprite("hole_3");
            Pipe = LoadSprite("pipe_u");
            if (Pipe == null)
            {
                Pipe = LoadSprite("pipe");
            }

            PipeL = LoadSprite("pipe_l");
            Portal = LoadSprite("portal_glow");
            if (Portal == null)
            {
                Portal = LoadSprite("portal");
            }

            PortalB = LoadSprite("portal_b_glow");
            if (PortalB == null)
            {
                PortalB = LoadSprite("portal_b");
            }

            PortalGlow = LoadSprite("portal_frame");
            PortalBGlow = LoadSprite("portal_b");
            ResultPerfect = LoadSprite("result_perfect");
            ResultHeart = LoadSprite("result_heart");
            ResultClock = LoadSprite("result_clock");
            Combo = LoadSprite("combo");
        }

        private static Sprite LoadSprite(string name)
        {
            return Resources.Load<Sprite>("WanBuGuo/Art/" + name);
        }

        /// <summary>黑箭头染不上色。把不透明像素改成白，整条才能跟着颜色走。</summary>
        private static Sprite MakeTintable(Sprite src)
        {
            if (src == null || src.texture == null)
            {
                return src;
            }

            var srcTex = src.texture;
            var width = srcTex.width;
            var height = srcTex.height;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixels;
            if (srcTex.isReadable)
            {
                pixels = srcTex.GetPixels32();
            }
            else
            {
                var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
                var prev = RenderTexture.active;
                Graphics.Blit(srcTex, rt);
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                pixels = tex.GetPixels32();
            }
            var dark = 0;
            var light = 0;
            for (var i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < 8)
                {
                    continue;
                }

                if (pixels[i].r + pixels[i].g + pixels[i].b < 40)
                {
                    dark++;
                }
                else
                {
                    light++;
                }
            }

            if (dark > light)
            {
                for (var i = 0; i < pixels.Length; i++)
                {
                    pixels[i].r = 255;
                    pixels[i].g = 255;
                    pixels[i].b = 255;
                }

            }

            tex.SetPixels32(pixels);
            tex.Apply(false, false);
            var rect = src.rect;
            var pivot = new Vector2(src.pivot.x / rect.width, src.pivot.y / rect.height);
            return Sprite.Create(tex, rect, pivot, src.pixelsPerUnit);
        }
    }
}
