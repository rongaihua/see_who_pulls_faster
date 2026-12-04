# 挑战消除（TiaoZhanXiaoChu）

微信小游戏《挑战消除》（AppID `wx5ec96ed7ce300187`）的 2D 复刻。
上面是一幅由彩色像素拼成的画，下面有 5 列带数字的颜料罐；把罐子放到车位上，
蚂蚁就会从罐子跳进底部的洞口，沿着已经挖空的路去吃同色像素并把它们搬走。

> 原作是 LayaAir 3D 工程（蚂蚁、罐子都是 3D 模型），这里是 uGUI 2D 复刻：
> 保留关卡、颜色、容量、联动/隐藏、寻路和道具规则，表现换成像素块 + 2D 蚂蚁。

## 目录

```
Assets/Games/TiaoZhanXiaoChu/
  Scenes/entry_TiaoZhanXiaoChu.unity  游戏入口场景（菜单生成）
  Scripts/
    Common/                         tzxc_common：纯 C# 规则
      TzxcTypes.cs                  关卡/盒子/目标的数据结构
      TzxcPack.cs                   关卡二进制包
      TzxcBoard.cs                  盘面 + 寻路（Dijkstra）
      TzxcGame.cs                   队列、车位、联动、吸尘器、洗牌
      TzxcSimulator.cs              离线自动打关（验证关卡包）
    Client/                         tzxc_client：uGUI
      TzxcGameEntry.cs              入口/主页与游戏切换/读关卡包
      TzxcHomeView.cs               主页、选关、商店、设置
      TzxcGameView.cs               游戏界面（墙、车位、队列、蚂蚁、道具、结算）
      TzxcTextures.cs               关卡缩略图 + 带斜角的墙纹理
      TzxcUiKit.cs                  取图/建文字/按钮的小工具
      TzxcPlayerData.cs             金币、体力、解锁进度
    Editor/                         tzxc_editor
      TzxcEntrySceneBuilder.cs      生成入口场景
      TzxcImportSettings.cs         把 Resources/Tzxc 下的图按 Sprite 导入
      TzxcPreview.cs                截图 + 自动打关自检
      TzxcVerify.cs                 batchmode 一次性验证入口
  Resources/Tzxc/
    Art/                            墙框、logo、罐子、蚂蚁、按钮、金币、体力等
    Fonts/HYYouYuan.ttf             中文圆体
    Levels.bytes                    关卡包副本（构建时兜底）
  Res/Levels.bytes                  关卡包（编辑器走 ResMgr，构建走 Resources 副本）
```

## 界面与音频

- 启动页：原版加载图 + 标题 + 进度条。
- 主页：原版 logo、开始按钮、分享/签到按钮、底部 plaid 底栏和三个页签（选中态切换）。
- 底纹：`Pattern` 只是一张 RawImage，材质球 `Tzxc/Materials/PatternScroll` 负责重复和 UV 滚动，不再逐行生成 Tile。
- 关卡页：六个相框按关号轮换（100 关用狮子），原版道具徽章、关卡牌、底部 dock。
- 盆：原版盆不是 PNG，而是 3D 网格 `BoxOpen-6d714.lm` 渲染出的 `can` / `can_rim`；`can` 只染盆身，`can_rim` 保留白色盆沿和深色开口，数字按盆身明暗自动切黑/白。
- 联动盆：只要属于同一个 `LinkGroup` 就一直画连接线，一眼能看到伙伴；能不能放仍由队列位置和两个相邻空位决定。
- 弹窗：通关、失败、复活、暂停、商店、签到、图鉴全部换成原版图。
- 音频：`Resources/Tzxc/Audio` 下是原版 BGM 和音效，入口物体上挂 `AudioSource`，`OnDestroy` 停。

## 玩法规则

- 盘面是 `38×52`（第 1 关是 `30×30`）的像素画，每格一个颜色索引。
- 底部有 5 列盒子队列，每只盒子有颜色和容量；容量 = 它能搬走的像素数。
- 9 个车位：下排 5 个默认解锁，上排 4 个要“加槽”解锁，上排中间是蚂蚁洞。
- 点队列最前面的盒子，它会飞到第一个空车位；联动盒子（∞）要两个相邻空位一起放。
- 车位上的盒子会持续派蚂蚁：蚂蚁从洞出发，沿底边走到盒子对应的入口列，
  穿过已经挖空的格子去吃同色像素，再原路搬回洞里。
- 被吃掉的像素变成空洞，后面的蚂蚁可以穿过它去吃更里面的像素。
- 隐藏盒子（?）到第一行才翻面；吸尘器清掉一个颜色的**全部剩余像素和同色盒子**。
- 全部像素吃完通关；盒子用完或卡死（没空位、也没盒子能吃）则失败，扣 1 点体力。

## 道具

| 道具 | 规则 | 每关初始 |
|---|---|---|
| 无人机 | 拿队列前两行里的任意普通盒子 | 2 |
| 加速 | 蚂蚁/派发速度 ×2 | 无限切换 |
| 洗牌 | 打乱普通队列盒子的颜色和容量 | 2 |
| 吸尘器 | 清掉一个颜色的全部像素和盒子 | 5 |
| 加槽 | 解锁一个上排车位 | 2 |

> 吸尘器给 4 次是照自动打关结果定的：改包前的 54 关里最多一关用 4 次。

## 关卡包

`Levels.bytes` 共 830 关。1–50 里第 20 关仍用离线 fallback（线上这一关带冰、锁、钥匙、隧道，当前规则不跑）。
51 关以后从 `https://sl233.com/ant/laya/new-props/manifest.json` 拉，单关地址是 `l/{关号}.{md5}.json`。
清单目前 830 关，超过清单的关号会在 10 关之后循环。重新下载见缓存目录里的 `fetch_remote_levels.py`。
格式见 `Tools/TiaoZhanXiaoChu/ArtExtract/export_levels.py`：

```
"TZXC" | ver u8 | paletteCount u8 | RGB×N | levelCount u16
level: id u16, w u8, h u8, cells w*h (255=空)
       colCount u8, col: boxCount u8
       box: color u8, capacity u8, flags u8 (bit0 隐藏, bit1 非普通), linkGroup u8
```

## 编辑器菜单

| 菜单 | 作用 |
|---|---|
| `TiaoZhanXiaoChu/生成入口场景` | 生成 `Scenes/entry_TiaoZhanXiaoChu.unity` 并加入 Build Settings |
| `TiaoZhanXiaoChu/截主页预览` | 输出 `Preview/TiaoZhanXiaoChu/home.png` |
| `TiaoZhanXiaoChu/截游戏预览` | 输出 `Preview/TiaoZhanXiaoChu/game_100.png` |
| `TiaoZhanXiaoChu/自动打关自检` | 跑全部关卡离线自动打关 |

一次性验证（生成场景 + 全部关卡自检 + 全套界面截图）：

```bash
Unity.exe -batchMode -quit -projectPath <工程路径> \
  -executeMethod Tzxc.Editor.TzxcVerify.RunAll
```

只出截图：

```bash
Unity.exe -batchMode -quit -projectPath <工程路径> \
  -executeMethod Tzxc.Editor.TzxcVerify.CaptureOnly
```

## 验证结果

- Unity batch 导入/编译：0 错误。
- 自动打关：改包之前的 54 关能过，单关最多用吸尘器 4 次。现在的 830 关没有再逐关自动打。
- 原版界面：启动页、主页、关卡页、通关/失败/复活/暂停/商店/签到/图鉴均已按原图重做。
- 音频：主页/关卡 BGM，点击、放盒、消格、车位清空、道具、复活、金币、商店、弹窗、胜负已接。
- 入口页和游戏页截图：`Preview/TiaoZhanXiaoChu/home.png`、`game_100.png`，
  与参考截图同一套布局（1080×1920）。

## 打包

启动场景是总入口 `Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity`。本游戏场景是
`Assets/Games/TiaoZhanXiaoChu/Scenes/entry_TiaoZhanXiaoChu.unity`，由总入口按钮加载。
只打包《挑战消除》时，把这个场景拖到最上面（或只勾选它）。

## 资源与版权

美术、关卡、配置来自微信小游戏缓存快照，版权属于原作者，仅用于本地复刻练习，
不随发布包分发。重新导出见 `Tools/TiaoZhanXiaoChu/ArtExtract/README.md`。
