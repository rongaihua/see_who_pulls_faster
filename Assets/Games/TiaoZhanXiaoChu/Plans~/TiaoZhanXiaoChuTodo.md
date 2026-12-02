# 挑战消除 · 待办

2026-12-02。对照原包 `F:\Myself\Projects\tiaozhanxiaochu\extracted\22` 和克隆 `Assets\Games\TiaoZhanXiaoChu`。只排还没对齐的事。微信广告、侧边栏、加桌面、二维码不做。

## 已经落地

- 830 关包。第 20 关用离线 fallback。超过清单的关号从第 10 关循环。
- 规则：车位、联动、隐藏、吸尘器、洗牌、无人机、加槽、加速、复活、体力、金币、商店、签到、分享。
- 蚂蚁还在飞时不算失败。高屏锁宽度，相框和车位用 MainPage 的坐标，只有底栏下移。
- 启动页用原版加载图、标题、进度条。主页和关卡底用原版浅蓝渐变加小猪纹。开始、分享、签到用原版按钮。六张相框都进轮换。
- 主页 / 关卡两首循环音乐。点击、放盒子、消格、车位清空、道具、复活、金币、商店、弹窗、胜负已接原版音效。
- 声源在入口物体上，`OnDestroy` 里停。加载页挂在入口 Root 下，`CloseViews` 拆掉。

## 1. 主页按 HomePage 摆

原件 `packages/home/resources/components/home-page/HomePage-b576e.lh`。

- [x] logo 用原图，中心 (540, 740)，尺寸 734×718。
- [x] 设置按钮中心 (103, 163)，111×111，图是 `btnIcon_settings`。
- [x] 分享、签到用原版整图 168×203，坐标是按钮中心。分享 `btn_share`（圆标加「分享奖励」）在 (114, 1308)。签到是右侧 `button2`，已接 `btn_daily`，在 (974, 1307)。`icon_share_badge` 是 168×140 的残图（只有圆标，没有蓝条），已删，不要再接。左侧 (114, 782) 加桌面、(114, 1050)「访问福利」不做；`icon_daily_badge` 是访问福利裁掉蓝条后的礼物，同样不要当签到按钮。
- [x] 开始按钮中心 (540, 1425)，544×284，底图 `strat_game`（已接 `btn_start`）。「第 N 关」放进按钮里的文字区，不要压住图上的「开始游戏」。按钮上的心和体力数字按原件的 (452, -61)、128×128 放。
- [x] 底栏 y=1689、高 235，底图 `img_bottomDock`。三个页签用未选中图；当前页用 `tab_*Selected`。图鉴、商店打开时切对应选中态，关掉回到主页选中。
- [x] 现在主页顶上那条自制金币体力条，原版主页没有。金币体力只留在开始按钮的心和商店里，这条顶栏去掉。

## 2. 关卡界面按 MainPage 摆

原件 `packages/first-level/resources/components/gameplay-hud/MainPage-c019b.lh`。

- [x] 四个道具不要再用圆底加小字。换成原版徽章图：`btnIconBadge_helicopter`、`btnIconBadge_speed`、`btnIconBadge_quickPeople`、`btnIconBadge_primary`。数量写在徽章上。
- [x] 底栏用关卡包里的 `img_bottomDock`，不要纯色块。
- [x] 关卡牌用 `imgText_levelSign`，字还是「关卡」加数字。
- [x] 车位底用 `land`，洞用 `hole`。这两张已经在用，只核对 138×118 和原坐标，不再改规则。

## 3. 弹窗换成原版图

每张弹窗按自己的 lh 摆，固定字写在图上的就不要再用代码盖一层同样的字。按钮热区跟原按钮图对齐。

- [x] 通关：`ui-result/.../level-complete-popup`。标题 `tittle_gxtg`，下一关 `btn_nextOriginal`，回主页 `btn_homeOriginal`。金币数字用代码写。
- [x] 失败：`ui-result/.../game-over-popup`。面板 `popup`，重开 `button_cxks`，心用 `icon_heart_no`。
- [x] 复活：`ui-result/.../revive-popup`。面板 `img_panel`，金币复活 `btn_coin_revive`，放弃回主页用 `home`。
- [x] 暂停：`ui-gameplay/.../settings-popup`。继续、重开、回主页、声音开关按那份 lh。声音开关仍走现有的 `TzxcPlayerData.Sound`，关掉时 `TzxcAudio.ApplySound` 停音乐。
- [x] 商店：`ui-home/.../shop-page`。卡片 `store_card`，价格保持现在的 720/1280、1080/1920、1260/2380。买成功仍播 `shop`。
- [x] 签到：`home/.../DailyCheckInPage-e63df.lh`。七天奖励还是现在这套（100 金币、200 金币、洗牌、无人机、150 金币、200 金币、吸尘器加槽）。领过的格子用原版已领按钮。
- [x] 图鉴列表先维持格子缩略图。原版图鉴页的框和关闭按钮按 `collection-page` 换上。单张收集图没有本地文件，有地址再下，没有就不要空着等。

## 4. 蚂蚁继续用 2D，把节奏对齐

Laya 的 `Ant-1973e.lh` 是蒙皮网格加 VAT，不进 Unity。不另做一套 3D。

原控制器 `Ant-Ant-c69a2.controller.json`：Idle 50 帧 / 2.04 秒，Jump 30 帧 / 1.25 秒、速度 2，Walk 20 帧 / 0.79 秒、速度 1.5。

- [x] 路上用 Walk 的周期，靠近洞的那一下用 Jump 的时长，进洞后消失用 `ant-hole-disappear` 的长度。
- [x] 搬着砖往回走时换 WalkHold 的节奏，砖块还在现有的携带点上。
- [x] 脸贴图是黑底，不贴到 2D 蚂蚁上。

## 5. 还没接的声音

文件在 `packages/audio-gameplay` 和 `packages/audio-core`。有对应动作才接，没有动作的不先拷进来。

- [x] 联动盒被拿走：`Obj_Linked_remove`。隐藏盒翻面：`Obj_Hidden_remove`。
- [x] 吸尘器持续：`Booster_Vacuum_running` 循环到清完，每格 `Booster_Vacuum_Pixel`，开始仍用已经接上的 `vacuum`。
- [x] 车位快满：`Capacity_warning_count`。只在剩下最后一格空位时响一次。
- [x] 通关彩带：`Confetti` 和已经接上的 `Firework` 一起播。粒子图集先不做成粒子系统。

## 6. 明确不做

- 微信侧边栏、加桌面、广告、分享海报、二维码。
- 关卡 JSON 里的冰、锁、钥匙、隧道、箱子、藤蔓、绳子、剪刀、锤子、蛇、门、保险柜、幕布、云、火箭、蜘蛛、水、炸弹。现有 829 份线上关和 fallback 第 20 关里这些数组都是空的，只有隐藏和联动有数据。以后拿到非空关卡再开规则，不提前写。
- 不重新下载 830 关，不改关卡包格式。
- 不把 830 关再自动打一遍。改规则之后再跑会碰到这些机制的关。

## 完成情况（2026-12-02）

1–5 节的检查项已经落地；验收的编译检查通过，界面截图覆盖
启动页、主页、商店、签到、图鉴、第 100 关、复活、通关、失败、暂停（1080×1920）。
高屏/16:9 只做了布局逻辑（底栏贴底、相框不拉伸），没有单独截图。

## 验收

每改完一批：

- [x] `uloop compile-check --project-path F:\Myself\Projects\see_who_pulls_faster`，0 error。
- [ ] 看启动页、主页、第 1 关、卡住复活、失败、通关。高屏和 16:9 各一次，底栏贴底，相框不拉变形。（1080×1920 已看；高屏/16:9 待看）
