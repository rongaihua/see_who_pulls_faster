# 玩不过你啊（WanBuGuo）

竖屏。画布 `1080×1920`，打开入口时锁 `Portrait`。回到总入口再锁回竖屏。

入口场景 `Assets/Games/WanBuGuo/Scenes/entry_WanBuGuo.unity`。总入口点「玩不过你啊」。

点一条箭头。头朝前的格子一直空到棋盘边、黑洞、管道或传送门，这条就离开。前方有别的箭头或还没消失的木桩，就扣一滴血。生命 3。时间用完或生命用完，这一关失败。长按看前进方向。提示标出一条现在能走的箭头。辅助线画出各条箭头的前方。底部滑条、双指或滚轮缩放棋盘，放大后拖动查看。木桩上的数字是还要移走几条箭头。管道和传送门一直留在盘上。

关卡文本在 `Resources/WanBuGuo/levels.txt`。现在能玩 1216 关：主线第 1 到 5 关，以及远程包 LevelConfigs7、8、9 里的关。LevelConfigs 到 LevelConfigs6 没有下到，这 1795 关不进选关。选关按钮写的是原作关卡号。

存档键 `wanbuguo.save.v1`，记解锁、音乐和音效。

图和声音来自本机微信缓存，打开界面时读一次。箭头头用原作干净箭头图，身体画成干净色线，转弯处不另加点，颜色按条区分，挡住时整条变红。点中后沿折线滑出棋盘；挡住则向前一顿再弹回。黑洞循环原作漩涡帧，传送门用红蓝门框并轻轻缩放。木桩、黑洞、管道、传送门从原作 Spine 图集裁出。字体用原作 `Game012`。某张图读不到，那一处退回色块。许可见 `ThirdParty/NOTICE.txt`。缓存快照在 `Art/WanBuGuo/`。

商店、广告、分享领奖、侧边栏、添加到桌面、排行榜、兑换码、问卷、登录、体力、皮肤商店没有做。

程序集 `wanbuguo_common`、`wanbuguo_client`、`wanbuguo_editor`。规则在 `Scripts/Common`，不引用 Unity。

编辑器菜单 `WanBuGuo/验证全部关卡`。抽出关卡和图的脚本是 `Tools/WanBuGuo/extract_cache.py`。
