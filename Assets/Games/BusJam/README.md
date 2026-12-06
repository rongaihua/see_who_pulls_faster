# 公交大堵车（BusJam）

网页版《Bus Jam》的 Unity uGUI 复刻。原版是 three.js 3D，这里按本工程其它复刻的惯例做成 2D 俯视：
环形车道上 4 人一排的乘客不停逆时针转，两股人流从上方汇入，点开一条路把车停到下面 8 个车位，
让同色乘客上车，清空停车场并送走所有人。

- 原版：<https://fparro-netizen.github.io/bus-jam/>
- 原工程：`D:\Work\MyProjects\bus-jam`（规则、关卡、求解器、配色都来自这里）
- 本目录：`Assets/Games/BusJam`

## 目录

```
Assets/Games/BusJam/
  Scenes/
    entry_BusJam.unity          入口场景（相机 + Entry + EventSystem，界面运行时建）
  Scripts/
    Common/                     busjam_common：纯 C#，不依赖 Unity
      BusJamConst.cs            环、车位、颜色、几何常量
      BusJamLevel.cs            关卡/车辆数据结构、停车场网格
      BusJamState.cs            一局状态、逐 tick 规则、快照
      BusJamMacro.cs            求解器用的宏观模型
      BusJamSolver.cs           DFS 求解
      BusJamBoosters.cs         洗牌、排序、派单序列
      BusJamRng.cs              和网页版逐位一致的随机数
      BusJamShapes.cs           钻石/心形/圆形/六边形/蝴蝶轮廓
      BusJamJamLayout.cs        45 度停车场坐标
    Client/                     busjam_client：uGUI 和表现
      BusJamGameEntry.cs        入口：建画布、读关卡、切主页/关卡
      BusJamHomeView.cs         主页、选关
      BusJamGameView.cs         关卡界面、输入、道具、结算
      BusJamGameView.Stage.cs   车/人/尘土的表现和事件动画
      BusJamStage.cs            自绘网格层（一个 Graphic 画一堆四边形）
      BusJamArt.cs              运行时图集：圆角、圆点、箭头、纯色
      BusJamUi.cs               运行时搭 uGUI 的小工具
      BusJamLayout.cs           世界坐标 ↔ 画布坐标
      BusJamWorldBuilder.cs     环道、人流路径、地砖、出入场路径
      BusJamLevelLoader.cs      读 Resources 里的关卡 JSON
      BusJamSave.cs             解锁/星星/声音
      BusJamAudio.cs            程序化音效
      BusJamTapCatcher.cs       透明点击层
      BusJamPlayTestRunner.cs   编辑器 Play 冒烟测试（构建里裁掉）
    Editor/                     busjam_editor：仅 Editor
      BusJamEntrySceneBuilder.cs 生成入口场景并加入 Build Settings
      BusJamVerify.cs            批量求解 + 逐 tick 模拟验证 36 关
      BusJamPlayTest.cs          Play 冒烟测试菜单/快捷键
  Resources/BusJam/Levels/levels.json   36 关数据
  README.md
  Plans~/BusJamTodo.md         待办和验收
```

`Tools/BusJam/export-levels.mjs` 从网页版工程重新导出 `levels.json`。

## asmdef

| 程序集 | 位置 | 引用 | 说明 |
|---|---|---|---|
| `busjam_common` | `Scripts/Common` | 无 | 纯 C#，`noEngineReferences` |
| `busjam_client` | `Scripts/Client` | `busjam_common`、`MyGame.Shared`、`MyGame.Client` | uGUI 客户端 |
| `busjam_editor` | `Scripts/Editor` | `busjam_client`、`busjam_common`、`MyGame.*` | 仅 Editor |

## 玩法与规则

- 环 50 行 × 4 人 = 200 个位置，每 tick 走一行，屏幕上逆时针。
- 一整行 4 人同色才上车；公交车剩余座位不足 4 个时不上。
- 两股人流在环的汇入点补空行。优先让更长的队列走（平手走右边），这样合并顺序和帧率无关。
- 8 个车位固定开放，车停到最左边的空位，开到车位后才开始上客。
- 满员后约 7 tick 离场并腾出车位。
- 点车只看车头方向到停车场边界是否为空。
- 没有失败：8 个车位都占着且环上没人能上、也没有人能再进环时，一整圈后弹 Shuffle / Undo / Restart。
- 星星：不用道具 3 星，用 1–2 个 2 星，其余 1 星；Undo 不算。

## 关卡数据

`Resources/BusJam/Levels/levels.json` 从网页版 `levels.js` 导出：

```json
{
  "levels": [
    {
      "number": 1, "w": 11, "h": 11, "shape": "diamond",
      "ring": "012... (200 个字符，'.' 为空)",
      "streams": ["...", "..."],
      "vehicles": [{"x": 0, "y": 0, "dir": "N", "len": 2, "seats": 8, "color": 0, "mystery": 0}]
    }
  ]
}
```

36 关：32–82 辆车、344–984 名乘客、0–27 辆 `?` 车，座位 8/16/24。
每关都经过原版求解器验证可解；本移植在 `BusJamVerify` 里再验证一遍。

重新导出（在网页版工程可用的机器上）：

```bash
node Tools/BusJam/export-levels.mjs D:/Work/MyProjects/bus-jam
```

## 场景与菜单

入口场景只放三样东西：`Main Camera`（正交、纯色底）、`Entry`（挂 `BusJamGameEntry`）、`EventSystem`。
画布、两层自绘网格和全部 uGUI 在 `BusJamGameEntry.Awake` 里建。

| 菜单 | 作用 |
|---|---|
| `BusJam/生成入口场景` | 重新生成 `Scenes/entry_BusJam.unity` 并加入 Build Settings |
| `BusJam/自动验证全部关卡` | 36 关全部求解 + 逐 tick 模拟到通关 |
| `BusJam/接入总入口（第三个按钮）`（Ctrl+Shift+H） | 在 Hub 场景复制一个按钮，接到 `HubEntry.OpenBusJam` |
| `BusJam/Play 本关`（Ctrl+Shift+B） | 打开入口场景直接试玩（绕过总入口的 Play 起始场景） |
| `BusJam/测试总入口按钮`（Ctrl+Shift+K） | 进 Hub Play，点一次第三个按钮，确认活动场景变成 `entry_BusJam` |
| `BusJam/Play 冒烟测试`（Ctrl+Shift+T） | 打开入口场景进 Play，跑第 1 关/第 36 关/主页，出 4 张截图 |

Play 冒烟测试也可以用一个标记文件触发：在工程根目录放 `busjam-playtest.flag`，回到 Unity 等刷新。
结果写到工程根目录 `busjam-playtest-result.txt`（`1 OK` / `2 FAIL` / `3 超时`）和 Editor.log，
截图写到工程根目录 `busjam-playtest-1..4.png`。

一次性验证：

```bash
Unity.exe -batchMode -quit -projectPath <工程路径> \
  -executeMethod BusJam.Editor.BusJamVerify.RunAll
```

`BusJamVerify` 退出码：0 全部通过，1 有关卡失败。

## 验证结果（2026-12-06）

- Unity 2022.3.62f3 导入/编译：0 error。
- `BusJam/自动验证全部关卡`：**36/36 关通过**。第 1 关 32 辆车/32 步；第 36 关 82 辆车/82 步；
  每关的求解节点数都等于步数（关卡本身被生成器构造成贪心可解）。
- `BusJam/Play 冒烟测试`：`1 OK`。第 1 关开局 360 名乘客、8 个空位；点 4 辆车后 moves=4、上车 16、
  等待 344；第 36 关 984 名乘客；最后回到主页。
- 截图（`/Preview/` 不进包、也不进 git）：
  `Preview/BusJam/home.png`、`level1.png`、`level1-play.png`、`level36.png`。

## 资源与表现

- 不依赖任何美术文件：圆角矩形、圆点、箭头在运行时画进一张 256×256 图集，uGUI 和自绘网格共用。
- 静态层和动态层各一个 `Graphic`；游戏画面 2 个 draw call（HUD 另算），最多约 1500 个四边形。
- 音效按网页版 WebAudio 的波形/包络在运行时生成 `AudioClip`，没有音频文件。
- 背景音乐复用总入口的随机曲目（`MyGame.HubBgm.RandomClip`）。

## 实现注意

- 自绘网格的 GameObject 必须**显式带 `CanvasRenderer`**：
  `new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer))`。
  只加 `BusJamStage` 时如果 CanvasRenderer 没被补上，Graphic 不会注册重建，画面就是空的
  （这个坑已经踩过，`SetQuads` 照常执行但 `OnPopulateMesh` 永远不调用）。
- 世界坐标是 x 向右、z 向下；`BusJamLayout` 把它换算成画布局部坐标（左下为原点、y 向上）。
  别把 UI 的“顶部向下”坐标直接塞进 Graphic。
- 环的相位是 `rot + tickAcc - 0.5`，让画面上的人比规则晚半行到车位，上车看起来才自然。

## 和网页版的差异

- 3D 等距视角改成 2D 俯视；车辆是圆角矩形加车顶箭头，乘客是圆点。
- 没有做 `?` 的字形，灰色车表示未揭晓；没有做车轮、车窗条、双层细节。
- 没有做局内存档、暂停、震动、排行榜。
- 总入口第三个按钮已经接好：`HubEntry.OpenBusJam()` + Hub 场景里的 `BusJam` 按钮（改的是 `Packages/my-game-libra` 子模块）。

## 版权

玩法和关卡来自网页版 Bus Jam；本目录是学习用的 Unity 移植，不随发布包分发原版资源。
