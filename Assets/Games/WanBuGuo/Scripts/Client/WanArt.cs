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

        /// <summary>箭头身体，默认横放。</summary>
        public Sprite Body;

        /// <summary>巨大箭头。</summary>
        public Sprite Giant;

        /// <summary>棋盘点。</summary>
        public Sprite Dot;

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

        /// <summary>标志。</summary>
        public Sprite Logo;

        /// <summary>上板面。</summary>
        public Sprite Board;

        /// <summary>道具按钮底。</summary>
        public Sprite ToolBg;

        /// <summary>木桩。</summary>
        public Sprite Block;

        /// <summary>黑洞。</summary>
        public Sprite Hole;

        /// <summary>管道。</summary>
        public Sprite Pipe;

        /// <summary>传送门一头。</summary>
        public Sprite Portal;

        /// <summary>传送门另一头。</summary>
        public Sprite PortalB;

        /// <summary>满血通关。</summary>
        public Sprite ResultPerfect;

        /// <summary>读 Resources 里的图。</summary>
        public void Load()
        {
            Head = LoadSprite("head");
            Body = LoadSprite("body");
            Giant = LoadSprite("giant");
            Dot = LoadSprite("dot");
            Heart = LoadSprite("heart_on");
            if (Heart == null)
            {
                Heart = LoadSprite("heart");
            }

            HeartOff = LoadSprite("heart_off");
            Button = LoadSprite("btn");
            Hint = LoadSprite("hint_bulb");
            if (Hint == null)
            {
                Hint = LoadSprite("hint");
            }

            GuideOn = LoadSprite("guide_on");
            GuideOff = LoadSprite("guide_off");
            Settings = LoadSprite("settings");
            Clock = LoadSprite("clock");
            Logo = LoadSprite("logo");
            Board = LoadSprite("board");
            ToolBg = LoadSprite("tool_bg");
            Block = LoadSprite("block");
            Hole = LoadSprite("hole");
            Pipe = LoadSprite("pipe");
            Portal = LoadSprite("portal");
            PortalB = LoadSprite("portal_b");
            ResultPerfect = LoadSprite("result_perfect");
        }

        private static Sprite LoadSprite(string name)
        {
            return Resources.Load<Sprite>("WanBuGuo/Art/" + name);
        }
    }
}
