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

        /// <summary>浅色设置。</summary>
        public Sprite SettingsLight;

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

        /// <summary>结算底。</summary>
        public Sprite ResultBg;

        /// <summary>胜利奖杯。</summary>
        public Sprite ResultTrophy;

        /// <summary>带箭头的胜利奖杯。</summary>
        public Sprite ResultTrophy2;

        /// <summary>奖杯光。</summary>
        public Sprite ResultTrophyGlow;

        /// <summary>结算星星。</summary>
        public Sprite ResultStar;

        /// <summary>没点亮的星星。</summary>
        public Sprite ResultStarOff;

        /// <summary>新纪录。</summary>
        public Sprite ResultRecord;

        /// <summary>正确率。</summary>
        public Sprite ResultAccuracy;

        /// <summary>碰撞次数。</summary>
        public Sprite ResultCrash;

        /// <summary>提示次数。</summary>
        public Sprite ResultHint;

        /// <summary>物品底。</summary>
        public Sprite ResultItemBg;

        /// <summary>撒花。</summary>
        public Sprite ResultConfetti;

        /// <summary>结算时间底。</summary>
        public Sprite ResultTimeBg;

        /// <summary>极限踩点。</summary>
        public Sprite ResultClose;

        /// <summary>过关点赞。</summary>
        public Sprite ResultLike;

        /// <summary>过关小星。</summary>
        public Sprite ResultLikeStar;

        /// <summary>失败大心。</summary>
        public Sprite RebornHeart;

        /// <summary>失败大钟。</summary>
        public Sprite RebornTime;

        /// <summary>裂开的心。</summary>
        public Sprite HeartBreak;

        /// <summary>烟花星。</summary>
        public Sprite FireworkStar;

        /// <summary>黄色烟花星。</summary>
        public Sprite FireworkStarYellow;

        /// <summary>光球。</summary>
        public Sprite GlowBall;

        /// <summary>光晕。</summary>
        public Sprite GlowFade;

        /// <summary>深色时间底。</summary>
        public Sprite TimeBgDark;

        /// <summary>深色时钟。</summary>
        public Sprite ClockDark;

        /// <summary>深色按钮。</summary>
        public Sprite ButtonDark;

        /// <summary>深色设置。</summary>
        public Sprite SettingsDark;

        /// <summary>蓝道具底。</summary>
        public Sprite ToolBlue;

        /// <summary>道具数量底。</summary>
        public Sprite CountBg;

        /// <summary>问号。</summary>
        public Sprite Help;

        /// <summary>深色问号。</summary>
        public Sprite HelpDark;

        /// <summary>提示示意图。</summary>
        public Sprite HintDemo;

        /// <summary>画线示意图。</summary>
        public Sprite GuideDemo;

        /// <summary>放大缩小底。</summary>
        public Sprite ZoomBg;

        /// <summary>放大缩小条。</summary>
        public Sprite ZoomTrack;

        /// <summary>放大缩小滑块。</summary>
        public Sprite ZoomHandle;

        /// <summary>放大。</summary>
        public Sprite ZoomPlus;

        /// <summary>缩小。</summary>
        public Sprite ZoomMinus;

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
            SettingsLight = LoadSprite("settings_light");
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
            ResultBg = LoadSprite("result_bg");
            ResultTrophy = LoadSprite("result_trophy");
            ResultTrophy2 = LoadSprite("result_trophy2");
            ResultTrophyGlow = LoadSprite("result_trophy_glow");
            ResultStar = LoadSprite("result_star");
            ResultStarOff = LoadSprite("result_star_off");
            ResultRecord = LoadSprite("result_record");
            ResultAccuracy = LoadSprite("result_accuracy");
            ResultCrash = LoadSprite("result_crash");
            ResultHint = LoadSprite("result_hint");
            ResultItemBg = LoadSprite("result_item_bg");
            ResultConfetti = LoadSprite("result_confetti");
            ResultTimeBg = LoadSprite("result_time_bg");
            ResultClose = LoadSprite("result_close");
            ResultLike = LoadSprite("result_like1");
            ResultLikeStar = LoadSprite("result_like2");
            RebornHeart = LoadSprite("reborn_heart");
            RebornTime = LoadSprite("reborn_time");
            HeartBreak = LoadSprite("heart_break");
            FireworkStar = LoadSprite("firework_star");
            FireworkStarYellow = LoadSprite("firework_star_yellow");
            GlowBall = LoadSprite("glow_ball");
            GlowFade = LoadSprite("glow_fade");
            TimeBgDark = LoadSprite("time_bg_dark");
            ClockDark = LoadSprite("clock_dark");
            ButtonDark = LoadSprite("btn_dark1");
            if (ButtonDark == null)
            {
                ButtonDark = LoadSprite("btn_dark");
            }

            SettingsDark = LoadSprite("settings_dark");
            ToolBlue = LoadSprite("tool_blue");
            CountBg = LoadSprite("count_bg");
            Help = LoadSprite("help");
            HelpDark = LoadSprite("help2");
            HintDemo = LoadSprite("hint_demo");
            GuideDemo = LoadSprite("guide_demo");
            ZoomBg = LoadSprite("zoom_bg");
            ZoomTrack = LoadSprite("zoom_size");
            if (ZoomTrack == null)
            {
                ZoomTrack = LoadSprite("zoom_track");
            }

            ZoomHandle = LoadSprite("zoom_handle");
            ZoomPlus = LoadSprite("zoom_plus");
            ZoomMinus = LoadSprite("zoom_minus");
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
