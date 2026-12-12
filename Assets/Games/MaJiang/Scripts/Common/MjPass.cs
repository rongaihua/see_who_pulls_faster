//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 过胡、过碰。弃过的那一张，要等自己再摸进牌才解禁
//---

namespace MaJiang.Common
{

    /// <summary>
    /// 一家的过手。过胡只拦那一张的胡，过碰只拦那一张的碰，不拦明杠和吃。
    /// 自己摸牌或杠后补牌时清掉。
    /// </summary>
    public sealed class MjPass
    {

        private long mHu;

        private long mPong;

        /// <summary>这张牌刚才弃过胡。</summary>
        public bool BlocksHu(byte tile)
        {
            return (mHu & (1L << tile)) != 0;
        }

        /// <summary>这张牌刚才弃过碰。</summary>
        public bool BlocksPong(byte tile)
        {
            return (mPong & (1L << tile)) != 0;
        }

        /// <summary>弃胡这一张。</summary>
        public void PassHu(byte tile)
        {
            if (tile < MjTile.KindCount)
            {
                mHu |= 1L << tile;
            }
        }

        /// <summary>弃碰这一张。</summary>
        public void PassPong(byte tile)
        {
            if (tile < MjTile.KindCount)
            {
                mPong |= 1L << tile;
            }
        }

        /// <summary>摸进一张，过手解开。</summary>
        public void Drawn()
        {
            mHu = 0;
            mPong = 0;
        }
    }
}
