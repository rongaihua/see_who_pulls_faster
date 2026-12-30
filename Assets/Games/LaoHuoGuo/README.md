# 捞火锅啊（LaoHuoGuo）

竖屏。画布 `1080×1920`，打开入口时锁 `Portrait`。回到总入口再锁回竖屏。

入口场景 `Assets/Games/LaoHuoGuo/Scenes/entry_LaoHuoGuo.unity`。总入口点「捞火锅啊」。

点盘子上的一份食材。对得上当前亮着的订单，就进锅。对不上就进底下的空位。空位里如果有当前订单要的食材，会自动进锅。订单全部完成就过关。空位满了，这一关失败。开局五个空位，可以再开两个。道具有解锁空位、清空空位、重新随机、完成订单，每关各一次。

原作缓存里的 `LevelData`、`FoodData` 等表仍是加密文本，这一版没有解开。现在能玩 60 关，按读到的订单、盘子、空位规则排出，并且用和局内同一套点菜规则确认能过。食材图用缓存里的 `hgsc_*_icon`。

存档键 `laohuoguo.save.v1`，记解锁、音乐和音效。

图和声音来自本机微信缓存，打开界面时读一次。主页用原作主页底和开始按钮。局内用原作对局底、灶上的小锅、红汤白汤、锅盖、订单牌、圆盘和长盘、暂存小盘、关卡条和道具图标。字体用原作 `hotpot-round-hand-v19`。某张图读不到，那一处退回色块。许可见 `ThirdParty/NOTICE.txt`。缓存快照在 `Art/LaoHuoGuo/`。

商店、广告、分享、排行榜、游戏圈、登录、体力没有做。

程序集 `laohuoguo_common`、`laohuoguo_client`、`laohuoguo_editor`。规则在 `Scripts/Common`，不引用 Unity。

编辑器菜单 `LaoHuoGuo/验证全部关卡`。解包和抽图脚本在 `Tools/LaoHuoGuo/`。
