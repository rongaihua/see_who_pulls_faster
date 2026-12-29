//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-29
// Desc: 打开界面时读一次捞火锅啊的图。读不到的那一张退回色块
//---

using LaoHuoGuo.Common;
using UnityEngine;

namespace LaoHuoGuo.Client
{

    /// <summary>本局用到的图。缺图时对应字段为空。</summary>
    public sealed class HuoArt
    {

        /// <summary>主页底。</summary>
        public Sprite HomeBg;

        /// <summary>开始按钮。</summary>
        public Sprite Start;

        /// <summary>主页设置。</summary>
        public Sprite HomeSettings;

        /// <summary>对局底。</summary>
        public Sprite PlayBg;

        /// <summary>鸳鸯锅。</summary>
        public Sprite Pot;

        /// <summary>小锅。</summary>
        public Sprite PotSmall;

        /// <summary>蒸锅。</summary>
        public Sprite PotSteam;

        /// <summary>普通锅。</summary>
        public Sprite PotPlain;

        /// <summary>订单牌。</summary>
        public readonly Sprite[] Orders = new Sprite[4];

        /// <summary>订单完成。</summary>
        public Sprite OrderDone;

        /// <summary>空位。</summary>
        public readonly Sprite[] Holes = new Sprite[3];

        /// <summary>盘子。</summary>
        public readonly Sprite[] Plates = new Sprite[5];

        /// <summary>解锁空位。</summary>
        public Sprite PropUnlock;

        /// <summary>清空空位。</summary>
        public Sprite PropClear;

        /// <summary>重新上菜。</summary>
        public Sprite PropShuffle;

        /// <summary>完成订单。</summary>
        public Sprite PropFinish;

        /// <summary>对局设置。</summary>
        public Sprite PlaySettings;

        /// <summary>关卡底。</summary>
        public Sprite StageBg;

        /// <summary>返回。</summary>
        public Sprite Back;

        /// <summary>标题条。</summary>
        public Sprite TitleBar;

        /// <summary>过关。</summary>
        public Sprite Win;

        /// <summary>过关标题。</summary>
        public Sprite WinTitle;

        /// <summary>失败底。</summary>
        public Sprite LoseBg;

        /// <summary>绿按钮。</summary>
        public Sprite GreenBtn;

        /// <summary>蓝按钮。</summary>
        public Sprite BlueBtn;

        /// <summary>设置底。</summary>
        public Sprite SettingsBg;

        /// <summary>开关开。</summary>
        public Sprite SwitchOn;

        /// <summary>开关关。</summary>
        public Sprite SwitchOff;

        /// <summary>玻璃盖。</summary>
        public Sprite Cover;

        /// <summary>打开的盖。</summary>
        public Sprite LidOpen;

        /// <summary>胜利图标。</summary>
        public Sprite WinIcon;

        /// <summary>加载底。</summary>
        public Sprite Loading;

        private readonly Sprite[] mFood = new Sprite[1004];

        /// <summary>读 Resources 里的图。</summary>
        public void Load()
        {
            HomeBg = LoadSprite("hgzjm_bg1");
            Start = LoadSprite("hgzjm_ksan");
            HomeSettings = LoadSprite("hgzjm_sz_icon");
            PlayBg = LoadSprite("hgxc_yxjm_bg2");
            if (PlayBg == null)
            {
                PlayBg = LoadSprite("hgxc_yxjm_bg1");
            }

            if (PlayBg == null)
            {
                PlayBg = LoadSprite("hgxc_yxjm_bg");
            }

            Pot = LoadSprite("02_鸳鸯锅_无灶炉_透明");
            PotSmall = LoadSprite("hgxc_yxjm_xhg");
            PotSteam = LoadSprite("hgxc_yxjm_zmg");
            PotPlain = LoadSprite("hgxc_yxjm_hg");
            if (PotPlain == null)
            {
                PotPlain = LoadSprite("hgxc_yxjm_hg1");
            }

            Orders[0] = LoadSprite("hgxc_yxjm_dd1");
            Orders[1] = LoadSprite("hgxc_yxjm_dd2");
            Orders[2] = LoadSprite("hgxc_yxjm_dd3");
            Orders[3] = LoadSprite("hgxc_yxjm_dd4");
            OrderDone = LoadSprite("hgxc_yxjm_ddwc");
            Holes[0] = LoadSprite("hgxc_yxjm_kw1");
            Holes[1] = LoadSprite("hgxc_yxjm_kw2");
            Holes[2] = LoadSprite("hgxc_yxjm_kw3");
            for (var i = 0; i < Plates.Length; i++)
            {
                Plates[i] = LoadSprite("hgxc_yxjm_pz" + (i + 1));
            }

            PropUnlock = LoadSprite("hgxc_yxjm_jskw_icon");
            PropClear = LoadSprite("hgxc_yxjm_qkkw_icon");
            PropShuffle = LoadSprite("hgxc_yxjm_cxsj_icon");
            PropFinish = LoadSprite("hgxc_yxjm_wcdd_icon");
            PlaySettings = LoadSprite("hgxc_yxjm_sz_icon");
            StageBg = LoadSprite("hgxc_yxjm_gqdb");
            Back = LoadSprite("hgxc_yxjm_ht");
            TitleBar = LoadSprite("hgxc_yxjm_bt");
            Win = LoadSprite("hgxc_yxjm_tg");
            WinTitle = LoadSprite("hgxc_yxjm_tgbt");
            LoseBg = LoadSprite("hgfhtc_db");
            GreenBtn = LoadSprite("sbtc_lvan_icon");
            BlueBtn = LoadSprite("sbtc_laan_icon");
            SettingsBg = LoadSprite("sztc_db1");
            SwitchOn = LoadSprite("sztc_k_txt");
            SwitchOff = LoadSprite("sztc_g_txt");
            Cover = LoadSprite("GlassCover");
            LidOpen = LoadSprite("Lid_Open");
            WinIcon = LoadSprite("WinIcon");
            Loading = LoadSprite("loding_bg");

            for (var i = 0; i < HuoFoods.Ids.Length; i++)
            {
                var id = HuoFoods.Ids[i];
                if (id >= 0 && id < mFood.Length)
                {
                    mFood[id] = Resources.Load<Sprite>("LaoHuoGuo/Food/" + HuoFoods.SpriteName(id));
                }
            }
        }

        /// <summary>食材图。没有就空。</summary>
        public Sprite Food(int id)
        {
            if (id < 0 || id >= mFood.Length)
            {
                return null;
            }

            return mFood[id];
        }

        /// <summary>按盘子序号取一张盘子图。</summary>
        public Sprite Plate(int index)
        {
            if (Plates.Length == 0)
            {
                return null;
            }

            return Plates[index % Plates.Length];
        }

        /// <summary>按订单序号取一张订单牌。</summary>
        public Sprite Order(int index)
        {
            if (Orders.Length == 0)
            {
                return null;
            }

            var sprite = Orders[index % Orders.Length];
            return sprite != null ? sprite : Orders[0];
        }

        /// <summary>空位图。</summary>
        public Sprite Hole(int index)
        {
            var sprite = Holes[index % Holes.Length];
            return sprite != null ? sprite : Holes[0];
        }

        private static Sprite LoadSprite(string name)
        {
            return Resources.Load<Sprite>("LaoHuoGuo/Art/" + name);
        }
    }
}
