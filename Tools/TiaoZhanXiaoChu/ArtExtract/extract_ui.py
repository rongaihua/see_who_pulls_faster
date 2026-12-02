#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把《挑战消除》UI 弹窗/道具/页签用到的原版图按语义名拷进工程。"""

import os
import shutil
import sys

E = r"F:\Myself\Projects\tiaozhanxiaochu\extracted\22"
A = r"F:\Myself\Projects\see_who_pulls_faster\Assets\Games\TiaoZhanXiaoChu\Resources\Tzxc"

MAP = {
    # 主页页签 / 底栏
    r"packages\home\resources\components\home-page\tab_collectSelected-0ba54.png": "Art/tab_collect_on.png",
    r"packages\home\resources\components\home-page\tab_shopSelected-cca03.png": "Art/tab_shop_on.png",
    r"packages\home\resources\components\home-page\img_bottomDock_b-8668d.png": "Art/dock_home.png",
    # 关卡道具徽章 / 底栏 / 关卡牌
    r"packages\first-level\resources\components\gameplay-hud\btnIconBadge_helicopter-8fe3b.png": "Art/badge_helicopter.png",
    r"packages\first-level\resources\components\gameplay-hud\btnIconBadge_speed-bb9f6.png": "Art/badge_speed.png",
    r"packages\first-level\resources\components\gameplay-hud\btnIconBadge_quickPeople-82b97.png": "Art/badge_quick.png",
    r"packages\first-level\resources\components\gameplay-hud\btnIconBadge_primary-7895c.png": "Art/badge_primary.png",
    r"packages\first-level\resources\components\gameplay-hud\button_add-d2e5d.png": "Art/button_add.png",
    r"packages\first-level\resources\components\gameplay-hud\button_add2-28f8f.png": "Art/button_add2.png",
    r"packages\first-level\resources\components\gameplay-hud\img_bottomDock-4f998.png": "Art/img_bottom_dock.png",
    r"packages\first-level\resources\components\gameplay-hud\bottom-97bce.png": "Art/img_bottom.png",
    r"packages\first-level\resources\components\gameplay-hud\imgText_levelSign-0bc0f.png": "Art/img_level_sign.png",
    # 通关
    r"packages\ui-result\resources\components\level-complete-popup\tittle_gxtg-7162c.png": "Art/tittle_gxtg.png",
    r"packages\ui-result\resources\components\level-complete-popup\btn_nextOriginal-0fdd0.png": "Art/btn_next_original.png",
    r"packages\ui-result\resources\components\level-complete-popup\btn_homeOriginal-dee25.png": "Art/btn_home_original.png",
    # 失败
    r"packages\ui-result\resources\components\game-over-popup\popup-2d771.png": "Art/popup_gameover.png",
    r"packages\ui-result\resources\components\game-over-popup\button_cxks-92865.png": "Art/btn_restart_gameover.png",
    r"packages\ui-result\resources\components\game-over-popup\icon_heart_no-f920a.png": "Art/icon_heart_no.png",
    r"packages\shared-core\resources\shared\ui\stamina\icon_heart_big-4efc7.png": "Art/icon_heart_big.png",
    # 复活
    r"packages\ui-result\resources\components\revive-popup\img_panel-059fe.png": "Art/revive_panel.png",
    r"packages\ui-result\resources\components\revive-popup\btn_coin_revive-d20c5.png": "Art/btn_coin_revive.png",
    r"packages\ui-result\resources\components\revive-popup\btn_revive-0282b.png": "Art/btn_revive.png",
    r"packages\ui-result\resources\components\revive-popup\home-93ab1.png": "Art/btn_home_small.png",
    # 暂停设置
    r"packages\ui-gameplay\resources\components\settings-popup\img_panel_s-356f3.png": "Art/settings_panel_s.png",
    r"packages\ui-gameplay\resources\components\settings-popup\img_panel-d9950.png": "Art/settings_panel.png",
    r"packages\ui-gameplay\resources\components\settings-popup\btn_restart-696d7.png": "Art/btn_restart.png",
    r"packages\ui-gameplay\resources\components\settings-popup\btn_backHome-cd20a.png": "Art/btn_back_home.png",
    r"packages\ui-gameplay\resources\components\settings-popup\btn_nextLevel-86bdf.png": "Art/btn_next_level.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_music-35907.png": "Art/icon_music.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_music_dis-4bc61.png": "Art/icon_music_off.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_sound-fe573.png": "Art/icon_sound.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_sound_dis-15689.png": "Art/icon_sound_off.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_haptic-adfba.png": "Art/icon_haptic.png",
    r"packages\ui-gameplay\resources\components\settings-popup\icon_haptic_dis-70310.png": "Art/icon_haptic_off.png",
    r"packages\ui-gameplay\resources\components\settings-popup\bubble_tggk-18ce9.png": "Art/bubble_tggk.png",
    # 商店
    r"packages\ui-home\resources\components\shop-page\store_card-eb8d2.png": "Art/store_card.png",
    r"packages\ui-home\resources\components\shop-page\store_card_b-53743.png": "Art/store_card_b.png",
    r"packages\ui-home\resources\components\shop-page\button_mf3-e567c.png": "Art/btn_price.png",
    r"packages\ui-home\resources\components\shop-page\button_video-87e74.png": "Art/btn_video.png",
    r"packages\ui-home\resources\components\shop-page\button_mfsx-ebcc7.png": "Art/btn_refresh.png",
    r"packages\ui-home\resources\components\shop-page\card_sdsx-1b260.png": "Art/card_sdsx.png",
    r"packages\ui-home\resources\components\shop-page\icon_zk-8d7e8.png": "Art/icon_sale.png",
    r"packages\ui-home\resources\components\shop-page\title_gxhd-1f6b8.png": "Art/title_gxhd.png",
    # 签到
    r"packages\home\resources\components\home-page\popup_qdjl-a4c52.png": "Art/daily_panel.png",
    r"packages\home\resources\components\home-page\card5-f11d0.png": "Art/daily_card.png",
    r"packages\home\resources\components\home-page\card6-f554c.png": "Art/daily_card7.png",
    r"packages\home\resources\components\home-page\language_tick-e22fd.png": "Art/daily_tick.png",
    r"packages\home\resources\components\home-page\button_lq1-6794b.png": "Art/btn_claim.png",
    r"packages\home\resources\components\home-page\button_lq3-bfff0.png": "Art/btn_got.png",
    # 图鉴
    r"packages\ui-home\resources\components\collection-page\popup_sczs-0f0c6.png": "Art/collect_panel.png",
    r"packages\ui-home\resources\components\collection-page\tittle_sc-ab4e3.png": "Art/collect_title.png",
    r"packages\ui-home\resources\components\collection-page\card_ysc-60768.png": "Art/collect_count.png",
    r"packages\ui-home\resources\components\collection-page\card1-abebe.png": "Art/collect_card.png",
    r"packages\ui-home\resources\components\collection-page\card2-09709.png": "Art/collect_locked.png",
    r"packages\ui-home\resources\components\collection-page\icon_fdj-14c37.png": "Art/collect_zoom.png",
}

AUDIO = {
    r"packages\audio-gameplay\resources\audio\ant\Obj_Linked_remove-79fa9.mp3": "linked_remove.mp3",
    r"packages\audio-gameplay\resources\audio\ant\Obj_Hidden_remove-eea60.mp3": "hidden_remove.mp3",
    r"packages\audio-gameplay\resources\audio\game\Booster_Vacuum_running-d9064.mp3": "vacuum_running.mp3",
    r"packages\audio-gameplay\resources\audio\game\Booster_Vacuum_Pixel-d6f87.mp3": "vacuum_pixel.mp3",
    r"packages\audio-gameplay\resources\audio\ant\Capacity_warning_count-bab71.mp3": "capacity_warning.mp3",
    r"packages\audio-gameplay\resources\audio\ui\Confetti-c5a37.mp3": "confetti.mp3",
}


def main():
    ok = 0
    for src, rel in MAP.items():
        path = os.path.join(E, src)
        if not os.path.exists(path):
            print("MISS", src)
            continue
        dst = os.path.join(A, rel)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        shutil.copyfile(path, dst)
        ok += 1
    for src, name in AUDIO.items():
        path = os.path.join(E, src)
        if not os.path.exists(path):
            print("MISS", src)
            continue
        dst = os.path.join(A, "Audio", name)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        shutil.copyfile(path, dst)
        ok += 1
    print("copied", ok)


if __name__ == "__main__":
    main()
