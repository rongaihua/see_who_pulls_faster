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
  Scenes/                入口场景（entry.unity，由编辑器菜单生成）
  Scripts/
    Editor/              编辑器工具（seewho_editor）：入口场景、界面截图
    Game/
      Client/            客户端逻辑（seewho_client）
        Entry/           入口 GameEntry
        Game/            界面 GameView + uGUI 小工具 UiKit + 关卡读取 LevelLoader
      Common/            纯 C# 公共逻辑，不依赖 Unity（seewho_common）
        Balls/           当前的球堆玩法：球盘、发车、吸球、下落、生成器
        Level/           第一版的排队上车规则（留着做备用玩法）
  Resources/SeeWho/      字体、UI 图、拆出来的小人和关卡 JSON
Art/                     缓存快照 + 工程文档
  CACHE.md               快照说明（AppID、来源目录、校验）
  PLAN.md                开发计划（现状、阶段、技术债）
  README.md              本文件
  icon/ local/ packages/ 缓存本体，只做本地对照，不打进包
Packages/
  manifest.json          Unity 包依赖
  my-game-libra/         libra 子模块，嵌入式包
ProjectSettings/
  ProjectVersion.txt     Unity 版本
Tools/
  LevelLab/              离线自检程序（dotnet，不依赖 Unity）
  ArtExtract/            拆图 + 导关卡脚本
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

缓存快照已经放进工程的 `Art/` 目录（`Art/local/.../usr/gamecaches`），拆图脚本在 `Tools/ArtExtract/extract_art.py`：

```bash
python Tools/ArtExtract/extract_art.py Art/local/wx641f825d5dce9ea9/usr/gamecaches Assets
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
- 颜色编号到精灵编号做了映射（`GameView.SpriteMap`），只挑鲜艳的 8 个：橙、黄、浅绿、青、蓝、粉、红、淡紫；
- 木牌上的关卡标题、沙地 + 草绿边框的球坑、四列车位，都是按原作的配色用 uGUI 画的；
- 车位区是一块道路风格的浅蓝底（外框深、内里浅），能发的那辆车额外加一圈白边，其余半透明。

> 这些素材版权属于原作者，只用于本地原型对照，别打包发布。

## 入口场景

打开工程后点菜单 **SeeWho/生成入口场景**，会生成 `Assets/Scenes/entry.unity` 并加进 Build Settings。场景里只有一个挂着 `GameEntry` 的 Entry 物体，`GameEntry` 负责初始化 libra 的 `MyGame.G`、准备相机，然后起一局。

命令行生成（CI / 无界面）：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.EntrySceneBuilder.Build
```

## 球堆玩法（`Common/Balls`）

规则（`BallGame`）：

1. 球盘按 `Width × Height` 存颜色，第 0 行在最下面；
2. 底部四列各摆最多 3 辆车，**最前面那辆排在最上面**，只能发每列最前面那辆；
3. 车发出后**先从车位往上升**，接到球坑下面的**循环跑道**（`GameView.BuildLoop`，圆角闭环）；
4. 车沿跑道绕圈，边开边拉人：只拉**同色**、**离车 3 格以内**、**离得最近**的人，一个人一个人的拉（实时，动画同步）；
5. 拉满（车身数字归零）就开走；**没拉满就绕圈**，如果绕完一整圈一个人都没拉到 → **判失败**；
6. 拉走一个人，那一列上面的往下落，掉落队列从顶上补人；球盘清空就通关。

跑道上不会站人：跑道画在球坑外面，球坑里只有球人。

车身上的数字 = `容量 × 10`，和原作一样是 100 / 200 这种写法。

| 类 | 职责 |
|---|---|
| `BallLevel` | 静态数据：球盘尺寸、颜色、`Cells`、车队 `Deck` |
| `BusCard` | 一辆车：颜色 + 容量 |
| `BallGame` | 局面：发车（`PopBus`）、拉人（`Take`）、下落、补位、胜负判定 |
| `BallGenerator` | 造关卡：先铺同色色块，再配够用的车队，最后用贪心验一遍能通关 |

> 关卡的每种颜色的人数，是按车队里这种颜色的**总容量**铺的（`Tools/ArtExtract/export_levels.py`），
> 所以“每辆车都拉满”在数据上是刚好能对上的。

生成器会保证车队总容量约是球数的 1.35 倍，并且至少能摆满所有车位；否则一步吸空就会过不去。

### 发车与循环跑道

点车之后不是瞬间刷新，而是整段实时演出（`GameView.Dispatch` + `UpdateRoadBuses`）：

- 车位上的那辆先藏起来，换成一辆车**从车位往上升**，接到球坑下面的循环跑道；
- **跑道上最多同时 6 辆车**（`MaxRoadBuses`），可以连着点几列一起发；车位只重建自己这一列；
- 每辆车沿跑道绕圈（`BuildLoopPath` 采样的闭环折线），每 0.05 秒找一个**同色、离车 3 格以内、最近**的人拉走；
- 被拉走的人变成飞向车的精灵，那一列上面的往下落、掉落队列从顶上补人（`Pick` / `SyncColumn`，逐帧缓动）；
- 车身数字随剩余容量递减，拉满后向右开走并淡出；
- 绕完一整圈一个人都没拉到的那辆车会一直绕（别的车把路让开它可能就拉到了）；
  **只有跑道上 6 辆车全都绕了一圈拉不到人** 才判卡死。

跑道是一个圆角环（`UiKit.CreateRingSprite` 生成的环贴图），顶边紧贴着球坑的绿边框，所以**跑道上不会有人**；
球坑底部离跑道最近，够得着的就是最下面 3 行，人堆会随着拉人往下落、补位，慢慢把里面的人翻出来。

## 第一版排队规则（`Common/Level`）

最早的版本：队伍先进先出，队头能上就上、上不了就去候车区，车满发车。现在客户端没接它，但规则、求解器（BFS 最少步数）和生成器都还能用，离线自检里也还在跑。

## 真实关卡数据

`Tools/ArtExtract/export_levels.py` 把缓存里 `zs_game_config.json` 的 `levelNCXHCfg` 导成工程能读的 JSON：

```bash
python Tools/ArtExtract/export_levels.py Art/local/wx641f825d5dce9ea9/usr/config/wx_ksxsc/zs_game_config.json Assets 1001 1100
```

- 关号换算：**原作 id = 1000 + 界面关号**，第 22 关就是 1022；
- 每关人数 = **车容量**（`bus` 里的数字 ÷ 10）：其中一小批（111–137 人）摆在初始盘面上，其余作为**掉落队列**，吸掉人之后从顶部补进来；
- `bus` 是分波的车队，`颜色_数字` 里的数字 **除以 10 就是容量**（100 → 10 人，200 → 20 人）；
- 颜色超过 8 种的关卡先跳过（我们的调色板只有 8 色），读不到就回退到程序生成。

导出结果放 `Assets/Res/SeeWho/Levels/level_XXXX.json`（**不在 Resources 里**），运行时 `LevelLoader` 通过 libra 的 `ResMgr` 按工程路径加载：

```csharp
var handle = MyGame.G.ResMgr.LoadResSync<TextAsset>("Assets/Res/SeeWho/Levels/level_1022.json");
var json = (handle.Asset as TextAsset).text;
```

读不到再走 `BallGenerator` 程序生成。

## 离线自检

```bash
cd Tools/LevelLab
dotnet run -c Release
```

会跑两套规则的断言（吸球、下落、生成、可通关），再打印样例；全过时退出码为 0。

## 界面预览

没有显示器时可以让 Unity 直接渲染一张 PNG：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.UiPreview.Capture
```

输出到工程根目录的 `Preview/ui_easy.png`、`ui_hard.png`、`ui_mid.png`。

## 下一步

**当前正在进行的那一块，完整步骤和验收标准见 `PLAN.md` 第六节「盘内跑道（20×20）」**，简版：

1. 导出改 20×20：人从盘底往上铺、跳过 `gate` 跑道格，`cells`/`gate` 的 y 翻转（原作 y 向下，我们 y 向上）；
2. Unity 侧读 `gate`，盘内铺道路块（画在人下面），人不再站到跑道上；
3. 车沿 gate 格串成的闭环开，上升口在盘底 gate 口，车缩到约 2 格宽；
4. 兜底：没有 `gate` 数据的关卡继续用现在的圆角环（`BuildLoop`）。

之后再做：多车道（现在 6 辆车会叠在一条环线上）、体力/广告/道具这些外围系统。
