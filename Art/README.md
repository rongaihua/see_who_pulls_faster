# see_who_pulls_faster

《看谁先上车》的复刻练习工程（Unity + uGUI）。

玩法照着原作第 22 关的样子做：上面是一个装满彩球的坑，下面是四列等着发车的巴士，
点每列最前面那辆车，它会把坑里同色的球吸走，上面的球往下落。

## 环境

- Unity **2022.3.62f3**（和 PixelCar 同一个版本）
- 依赖 [my-game-libra](https://github.com/rongaihua/my-game-libra)，以 git submodule 的形式放在 `Packages/my-game-libra`

## 拉取

```bash
git clone --recursive git@github.com:rongaihua/see_who_pulls_faster.git
```

已经 clone 过、但子模块是空的：

```bash
git submodule update --init --recursive
```

## 目录

```
Assets/
  Games/                    每个游戏一个独立目录，以后可以整目录拆成单独工程
    SeeWho/                 《看谁先上车》
      Scenes/               游戏入口场景（entry_SeeWho.unity，由编辑器菜单生成）
      Scripts/
        Editor/             编辑器工具（seewho_editor）：入口场景、界面截图
        Client/             客户端逻辑（seewho_client）
          Entry/            入口 GameEntry
          Game/             界面 GameView + uGUI 小工具 UiKit + 关卡读取 LevelLoader
        Common/             纯 C# 公共逻辑，不依赖 Unity（seewho_common）
          Balls/            当前的球堆玩法：球盘、发车、吸球、下落、生成器
          Level/            第一版的排队上车规则（留着做备用玩法）
          LevelPack.cs      关卡二进制包（2000 关，带 id 索引）
      Res/                  按路径读的资源（不在 Resources 里，走 ResMgr 按路径读）
        Levels.bytes        关卡包
        ui_texture/         入口页背景
      Resources/SeeWho/     字体、UI 图、拆出来的小人（Resources.Load 的 key 仍是 "SeeWho/..."）
  Shared/                   以后多个游戏共用的 Unity 侧代码/资源（现在为空）
  Games/README.md           多游戏目录约定、新增游戏和工程拆分的做法
Art/                        缓存快照 + 工程文档
  CACHE.md                  快照说明（AppID、来源目录、校验）
  PLAN.md                   开发计划（现状、阶段、技术债）
  README.md                 本文件
  icon/ local/ packages/    缓存本体，只做本地对照，不打进包
Packages/
  manifest.json             Unity 包依赖
  my-game-libra/            libra 子模块，嵌入式包
ProjectSettings/
  ProjectVersion.txt        Unity 版本
Tools/
  SeeWho/
    LevelLab/               离线自检程序（dotnet，不依赖 Unity）
    ArtExtract/             拆图 + 导关卡脚本
```

## libra 的引用方式

和 PixelCar 一样走「嵌入式包」：libra 直接放在 `Packages/my-game-libra`，Unity 会把它当本地包自动加载，**不需要**在 `manifest.json` 里写依赖。`Packages/packages-lock.json` 里会显示成 `"source": "embedded"`。

业务代码只要在自己的 asmdef 里引用它的程序集：

```json
"references": [
    "MyGame.Shared",
    "MyGame.Client"
]
```

子模块当前固定在 `4391b44`（添加音乐管理器），和 PixelCar 用的是同一个提交。

## 美术资源（从缓存拆的）

缓存快照已经放进工程的 `Art/` 目录（`Art/local/.../usr/gamecaches`），拆图脚本在 `Tools/SeeWho/ArtExtract/extract_art.py`：

```bash
python Tools/SeeWho/ArtExtract/extract_art.py Art/local/wx641f825d5dce9ea9/usr/gamecaches Assets
```

拆出来的东西：

| 文件 | 来源 | 说明 |
|---|---|---|
| `Resources/SeeWho/Art/bg_level.png` | `prefabs/179444969224831.png` | 关卡背景：蓝天、草地、彩旗、木牌。**缓存里扩展名是 .png，内容其实是 webp**，脚本会转成真 PNG |
| `Resources/SeeWho/Art/bg_home.png` | `prefabs/179428655497023.jpg` | 主页背景：公交站、马路、行道树 |
| `Resources/SeeWho/Art/bus_home.png` | `prefabs/17942865459276.png` | 主页的大巴士（从宽幅插画右侧裁出来） |
| `Resources/SeeWho/Art/People/person_00..17.png` | `prefabs/179428657819468.png` | 小人精灵图（8 列 × 2 行，列宽 48）切出来的 18 种颜色 |

切图要点：

- 精灵图里人物是紧密排列的，直接按格子切会带进隔壁的像素，所以每格用**连通域取最大一块**再裁包围盒；
- 颜色编号到精灵编号做了映射（`GameView.SpriteMap`），只挑鲜艳的 9 个：橙、黄、浅绿、青、蓝、粉、红、淡紫、棕；
- 木牌上的关卡标题、沙地 + 草绿边框的球坑、四列车位，都是按原作的配色用 uGUI 画的；
- 车位区是一块道路风格的浅蓝底（外框深、内里浅），能发的那辆车额外加一圈白边，其余半透明。

> 这些素材版权属于原作者，只用于本地原型对照，别打包发布。

## 入口场景

打开工程后点菜单 **SeeWho/生成入口场景**，会生成 `Assets/Games/SeeWho/Scenes/entry_SeeWho.unity` 并加进 Build Settings。场景里只有一个挂着 `GameEntry` 的 Entry 物体，`GameEntry` 负责初始化 libra 的 `MyGame.G`、准备相机。

现在启动流程是**两段**：

1. **入口页直接序列化在 `entry_SeeWho.unity` 里**：全屏背景 `Assets/Games/SeeWho/Res/ui_texture/loading_bg.jpeg`（按 **Sprite** 导入）+ 标题“看谁先上车” + **开始游戏**按钮，都是场景里的 UI 物体，不运行时加载；
2. 点开始后 `GameEntry.OnStartClicked()` 把入口画布 `SetActive(false)`，再 `CreateView() + View.ShowHome()`，出现原来的**第 N 关**主页（大巴士 + 绿色关卡按钮），再点那个按钮才真正开局。

入口页用菜单 **SeeWho/生成入口场景**（`EntrySceneBuilder`）生成：背景、标题、按钮、EventSystem、相机都摆进场景，按钮的 `onClick` 用**持久化监听**指向 `GameEntry.OnStartClicked`，`GameEntry.mEntryCanvas` 也由它序列化好。

> `loading_bg.jpeg` 的导入类型必须是 **Sprite（2D and UI）**，场景里的 Background Image 直接引用这个 Sprite；重新导入时别改回 Default，否则场景里的引用会丢。

命令行生成场景：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.EntrySceneBuilder.Build
```

入口页也可以单独截一张预览图（见后面“界面预览”）。

## 球堆玩法（`Common/Balls`）

规则（`BallGame`）：

1. 球盘按 `Width × Height` 存颜色，第 0 行在最下面；
2. 底部四列各摆最多 3 辆车，**最前面那辆排在最上面**，只能发每列最前面那辆；
3. 车发出后**先从车位往上升**，落到盘面底部的跑道口（盘内有跑道时），或者盘外的圆角环（老关卡兜底）；
4. 车沿跑道开，边开边拉人：只拉**同色**、**离车 3 格以内**、**离得最近**的人，一个人一个人的拉（实时，动画同步）；
5. 拉满（车身数字归零）就开走；**没拉满就绕圈**，如果绕完一整圈一个人都没拉到 → **判失败**；
6. 拉走一个人，那一列上面的往下落，掉落队列从顶上补人；球盘清空就通关。
   **车队总容量和球数是严格相等的**，所以通关那一刻，车位上一辆车都不会剩。

**跑道上不会站人**：真实关卡是 20×20 的盘面，跑道（`roadCells`）画在盘面里面、小人下面，
人只铺在非跑道格上；下落的槽位也会跳过跑道格。

车身上的数字 = `容量 × 10`，和原作一样是 100 / 200 这种写法。

| 类 | 职责 |
|---|---|
| `BallLevel` | 静态数据：球盘尺寸、颜色、`Cells`、车队 `Deck`、`RoadCells` + `RoadPath` |
| `BusCard` | 一辆车：颜色 + 容量 |
| `BallGame` | 局面：发车（`PopBus`）、拉人（`Take`）、下落、补位、胜负判定 |
| `BallGenerator` | 造关卡：先铺同色色块，再配够用的车队，最后用贪心验一遍能通关 |

> 关卡的每种颜色的人数，是按车队里这种颜色的**总容量**铺的（`Tools/SeeWho/ArtExtract/export_levels.py`），
> 所以“每辆车都拉满”在数据上是刚好能对上的。

生成器会保证**车队总容量严格等于球数**（每种颜色分别相等）：每辆车都必须发出去、发满，
所以通关时车位上一辆车都不会剩下。真实关卡的 `bus` 容量和人数本来也是严格统一的。

### 发车与盘内跑道

点车之后不是瞬间刷新，而是整段实时演出（`GameView.Dispatch` + `UpdateRoadBuses`）：

- 车位上的那辆先藏起来，换成一辆车**从车位往上升**，落到离这一列最近的盘底跑道口；
- **跑道上最多同时 6 辆车**（`MaxRoadBuses`），可以连着点几列一起发；车位只重建自己这一列；
- 每辆车沿 `roadPath` 闭环开（`BuildRoadPath`：折线 → 画布坐标 → 盘底闭回 → 重采样 16px → 三点平滑 ×2），
  路面是 **2 格宽**、分左右两条车道（±0.5 格），同车道保持 2.2 格车距、入口被占就在回程段排队；
  车身按跑道切线转向（数字反着转回来，保持可读）；
  每 0.05 秒找一个**同色、离车 3 格以内、最近**的人拉走；
- 被拉走的人变成飞向车的精灵，那一列上面的往下落、掉落队列从顶上补人（`Pick` / `SyncColumn`，逐帧缓动）；
- 「提示」按“车在跑道上够得着”的格子挑列（`BuildReachMask`），不会把车发到当前拉不到人的颜色上；
- 车身数字随剩余容量递减；**拉满后不再拉人，先沿路开到出口的闸机前停 0.45 秒，红灯转绿、抬杆后再向右开走**（`BuildTrafficLight` / `BuildBarrier`）；
- 绕完一整圈一个人都没拉到的那辆车会一直绕（别的车把路让开它可能就拉到了）；
  **跑道上 6 辆车全都绕了一圈拉不到人**、或者**车位已经空了、剩下的车也都绕完一圈拉不到人**，才判卡死。

路面的形状来自原作 `roadNCXHCfg` 的车行折线（`loop_path_root`），导出时按 `gate` 的包围盒铺到 20×20 里，
再把中心线左右各 0.5 格的两条车道栅格化成 **2 格宽的路面**；`BuildBoardRoad` 铺成道路块（深色路肩 + 浅色路面），
画在 PitMap 之后、小人之前。
没有 `roadPath` 的老关卡（程序生成的）继续用盘外的圆角环（`BuildLoop`）。

## 体力

- 上限 5，**15 分钟回 1**，离线也照常回（存 `seewho.energy` / `seewho.energy.next` 两个 PlayerPrefs，读的时候按时间补）；
- **第 1 关免费**，第 2 关起每进一关扣 1；「重开」不扣；
- 左上角随时显示 `体力 5/5` 或 `体力 3/5  12:34`，点一下相当于看广告 **+5**（微信激励视频还没接，先直接给）；
- 纯逻辑在 `Assets/Games/SeeWho/Scripts/Common/Energy.cs`，`Tools/SeeWho/LevelLab` 里有离线用例（扣费、离线回复、封顶）。

## 金币与选关

- 金币：**第一次通关 +50，重复通关 +10**；「提示」一次 **20**；右上角金币条点一下当看广告 **+50**（广告还没接）；
- 存 `seewho.coins`；每关通关后再存 `seewho.cleared.<关号>`，`seewho.level` 记最高解锁关；
- 主页「选关」打开选关页：**一页 50 关（10×5）**，已通关绿色、能打黄色、没解锁灰色，底部翻页（2000 关共 40 页）；
- 点已解锁的关卡直接进关，照样扣 1 点体力；选关页和金币逻辑分别在 `GameView.BuildSelect` / `Common/Wallet.cs`。

## 第一版排队规则（`Common/Level`）

最早的版本：队伍先进先出，队头能上就上、上不了就去候车区，车满发车。现在客户端没接它，但规则、求解器（BFS 最少步数）和生成器都还能用，离线自检里也还在跑。

## 真实关卡数据

`Tools/SeeWho/ArtExtract/export_levels.py` 把缓存里 `zs_game_config.json` 的 `levelNCXHCfg` 导出成**一个二进制包**：

```bash
python Tools/SeeWho/ArtExtract/export_levels.py Art/local/wx641f825d5dce9ea9/usr/config/wx_ksxsc/zs_game_config.json Assets 1001 3000
```

- 关号换算：**原作 id = 1000 + 界面关号**，第 22 关就是 1022；
- 配置里正好 **2000 关（1001–3000）全部导出**；每关人数 = **车容量**（`bus` 里的数字 ÷ 10），初始盘面铺满所有非跑道格
  （20×20 去掉跑道后约 340–360 人，人少的小关就只铺那么多），其余的作为**掉落队列**，吸掉人之后从顶部补进来；
- 盘面固定 **20×20**（原作 40×40 两格并一格，39px 一格）；跑道导出成 `roadCells`（1 格宽路面掩码）
  和 `roadPath`（车行折线，两端在盘底），不再直接导 `gate`（对部分 road 是双线/断开的）；
- `bus` 是分波的车队，`颜色_数字` 里的数字 **除以 10 就是容量**（100 → 10 人，200 → 20 人）；
- 调色板现在是 **9 色**（多一个棕色），配置里队列最多就是 9 色，所以**没有关卡被跳过**了。

导出结果是 **`Assets/Games/SeeWho/Res/Levels.bytes`**（约 2.6 MB，**不在 Resources 里**），格式：

```
文件头 12 字节：magic "SWLV" + 版本 u8 + 标志 u8 + 保留 u16 + 关卡数 u32
索引：每关 12 字节（id u32 / offset u32 / length u32）
关卡数据：u8 width/height/colorCount/columns/visible/roadSize
          u16 deckCount/refillCount/pathCount/roadId
          i8 cells[] / u8 roadCells[] / u8 deck[] / u8 refill[] / u16 roadPath[]
```

运行时 `LevelLoader` 通过 libra 的 `ResMgr` 一次读进 `TextAsset.bytes`，交给 `Common/LevelPack.cs` 解析索引：

```csharp
var handle = MyGame.G.ResMgr.LoadResSync<TextAsset>("Assets/Games/SeeWho/Res/Levels.bytes");
var pack = LevelPack.Parse((handle.Asset as TextAsset).bytes, out _);
pack.TryDecode(1022, out var level);
```

读不到再走 `BallGenerator` 程序生成。

## 离线自检

```bash
cd Tools/SeeWho/LevelLab
dotnet run -c Release
```

会跑两套规则的断言（吸球、下落、生成、可通关、体力、二进制关卡包解析），再打印样例；全过时退出码为 0。

还有一个**自动打关**自检（在编辑器里用真实取人流程打几关，检查“通关时车位和盘面都空了”）：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.UiPreview.PlayTest
```

日志里会打印 `自动打关 L4：过关=True 发车=40 车位剩=0 盘面剩=0  OK`，全过时退出码为 0。

## 界面预览

没有显示器时可以让 Unity 直接渲染一张 PNG：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.UiPreview.Capture
```

输出到工程根目录的 `Preview/SeeWho/ui_easy.png`、`ui_hard.png`、`ui_mid.png`，另外 `ui_color9.png` 是 9 色关卡的预览。
入口页单独出图：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.UiPreview.CaptureEntry
```

输出 `Preview/SeeWho/ui_entry.png`（读取 `entry_SeeWho.unity` 里的 EntryCanvas 渲染，不改场景）。
`ui_mid` 会先走几步、再把两辆车摆到盘内跑道上，方便检查车的大小和位置。

> 预览工具里画布尺寸要**先**定成 1080×1920 再 `StartGame`：跑道折线的坐标是按画布尺寸算的，
> 先开局再改分辨率的话，车会跑到屏幕外面（这个坑已经踩过了）。

## 下一步

**盘内跑道（20×20）已经做完**，实现细节、验收记录和已知问题见 `PLAN.md` 第六节。简版：

1. 导出 20×20：人铺满非跑道格，跑道导 `roadCells` + `roadPath`（原作车行折线）；
2. Unity 侧铺路块（画在人下面），下落/补位跳过跑道格（一列一个槽位），路上永远没人；
3. 车升到最近的盘底入口，沿折线开，盘底闭回成环；
4. 兜底：没有跑道数据的老关卡继续用盘外的圆角环（`BuildLoop`）。

之后再做：关卡选择页 / 金币闭环、广告/道具这些外围系统。

> 小提示：盘面路径、`pixelMap` 底图和 `roadNCXHCfg` 的对应关系只能靠配置反推，
> 如果发现某条 road 的车道形态和原作不像，优先调 `export_levels.py` 里 `road_path` 的映射，
> 不要直接铺 `gate`（有几条 road 的 gate 是断的）。
