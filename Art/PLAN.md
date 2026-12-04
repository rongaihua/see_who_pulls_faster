# 开发计划

《看谁先上车》复刻工程。目标是把原作的**玩法、关卡、观感**尽量还原到能玩的程度，
再补上体力、广告、道具这些外围系统。

- 美术/配置来源：`Art/`（微信小游戏缓存快照，只做本地对照，**不随包发布**）
- 参考实现：`Assets/Games/SeeWho/Scripts/{Common,Client}`
- 进度同步：每完成一块就更新本文件和 `README.md`

---

## 一、现状（已完成）

| 模块 | 位置 |
|---|---|
| 工程骨架（Unity 2022.3 + libra 子模块） | `Assets/`、`Packages/` |
| 球堆核心：吸球、下落、发车、胜负 | `Common/Balls/BallGame.cs` |
| 掉落队列：初始盘面 + 从顶部补充 | `BallGame.PullRefill` |
| 关卡生成器（色块 + 车队 + 贪心验关） | `Common/Balls/BallGenerator.cs` |
| 真实关卡（1001–3000，2000 关） | `Assets/Games/SeeWho/Res/Levels.bytes`（二进制包，一个文件） |
| 关卡加载走 libra `ResMgr` + 二进制索引 | `Client/Game/LevelLoader.cs`、`Common/LevelPack.cs` |
| uGUI 界面（主页 / 球坑 / 循环跑道 / 四列车位 / 浮层） | `Client/Game/GameView.cs` |
| 美术：主页背景、大巴士、18 色小人、9 张 pixelMap 底图 | `Resources/SeeWho/Art` |
| 循环跑道（只有没跑道数据的老关卡才用）：球坑下面一条圆角环线 | `GameView.BuildLoop` / `BuildLoopPath` |
| 发车：车位上升 → 上跑道 → 边开边拉 → 拉满开走，可同时 6 辆 | `GameView.Dispatch` / `UpdateRoadBuses` |
| 拉人规则：同色 + 离车 3 格内 + 最近优先，实时拉 | `GameView.TryPick` / `Pick` / `SyncColumn` |
| 同色 3 辆合车：容量相加 | `GameView.TryMergeRoadBuses` |
| 判负：跑道上 6 辆都绕完一圈拉不到人才算卡死（单车不再弹） | `UpdateRoadBuses` 末尾判定 |
| 跑道顶边按球坑下沿现算（屏幕变高也不脱开） | `mLoopTopCanvas` |
| 跑道按原作 `road` 分三档宽 | `LoopWidthForRoad` |
| 关卡数据带 `road` + `roadCells`（20×20 跑道掩码）+ `roadPath`（车行折线） | `Tools/SeeWho/ArtExtract/export_levels.py` |
| 盘内跑道：盘面 20×20，人铺满非跑道格，路画在人下面 | `GameView.RefreshBoard` / `BuildBoardRoad` |
| 车沿原作 `loop_path_root` 的折线开，两端在盘底 | `GameView.BuildRoadPath` |
| 车距 + 车头朝向：前车太近就跟着走，车身沿切线转 | `GameView.GapAhead` / `FindStartDistance` / `PathAngle` |
| 多车道：路面 2 格宽（中心线 ±0.5 格两条车道），同车道保持车距 | `export_levels.offset_path`、`GameView.PathNormal` / `BusPoint` |
| 提示按“车够得着”的格子挑列（路面周围 3 格半），避免发到死颜色 | `GameView.BuildReachMask` / `BestColumn` |
| 金币：首通 +50 / 重复 +10，提示 20，看广告（占位）+50 | `Common/Wallet.cs`、`GameView.AwardCoins` |
| 选关页：一页 50 关，已通关绿 / 可打黄 / 未解锁灰 | `GameView.BuildSelect` / `RebuildSelectGrid` |
| 红绿灯 + 栏杆闸机：红灯停、绿灯抬杆开走 | `GameView.BuildTrafficLight` / `UpdateTrafficLight` / `BuildBarrier` |
| 体力：上限 5、15 分钟回 1、离线回复、第 2 关起扣 | `Common/Energy.cs`、`GameView` 左上角体力条 |
| 车队容量和球数**严格相等**（每种颜色分别相等），通关时车位不剩车 | `export_levels.py`、`BallGenerator.BuildDeck` |
| 自动打关自检：用真实取人流程打 6 个真实关 + 1 个生成关 | `SeeWho.Editor.UiPreview.PlayTest` |
| 入口页：`loading_bg` 背景 + 标题 + 开始按钮，**直接序列化在 entry_SeeWho.unity**，点开始才进第 N 关主页 | `entry_SeeWho.unity`、`EntrySceneBuilder`、`GameEntry.OnStartClicked` |
| 下落 / 补位跳过跑道格（一列一个槽位） | `BallGame.Drop` / `PullRefill` / `FirstEmptySlot` |
| 车队队列：车头在最上面，发走后往上补位 | `GameView.RefreshBuses` |
| 点击输入（整列矩形判定，不依赖 Button 射线） | `GameView.Update` |
| 离线自检（dotnet） | `Tools/SeeWho/LevelLab` |
| 拆图 / 导关卡 / 渲染盘面脚本 | `Tools/SeeWho/ArtExtract` |

---

## 二、未完成清单

### A. 玩法规则（最影响"像不像"）

- [x] **车必须坐满才开走**：拉满才离场；没满继续绕，单辆拉不到人不判负
- [x] **边开边拉（实时）**：车在跑道上按“同色 + 3 格内 + 最近”一个人一个人地拉
- [x] **掉落/补位动画**：拉走一个，上面的往下落、顶上补人，逐帧缓动
- [x] **同时最多 6 辆在路上**：可以连点几列同时发，跑道上限 6 辆
- [x] **同色 3 辆合车**：容量相加
- [x] **盘内跑道（20×20）**：盘面 20×20，人铺满非跑道格，车沿盘内折线开（见第六节）
- [x] **车距 + 车头朝向**：前车太近就跟着走，入口被占就在回程段排队；车身沿跑道切线转，数字反向转回来保持可读
- [x] **多车道**：路面 2 格宽，车走中心线 ±0.5 格两条车道，同车道保持车距
- [ ] **地形格不可吸**：pixelMap 现在只是半透明底图，不是真正的"不可吸地形"
- [ ] **连击 combo**：截图里的 `连击 x120`
- [ ] **失败/复活**：卡死现在只能重开，原作可以看广告续

### B. 关卡数据

- [x] 导出全部 **2000 关**（配置里 1001–3000 全导，打包成 `Levels.bytes`）
- [x] 调色板补到 **9 色**（棕色，`GameView.Palette` / `SpriteMap`；9 色覆盖全部关卡，没有跳过的了）
- [x] 关卡选择页 / 进度展示（主页「选关」，一页 50 关，按最高解锁关数上锁）

### C. 外围系统

- [x] 体力：上限 5、15 分钟回 1、看广告 +5、第 2 关起扣（本地存档，离线也回；广告先直接给奖励）
- [ ] 广告（微信激励视频）：加车位、加体力、道具获取——**SDK 还没接**
- [ ] 道具：消除 / 打乱 / 磁铁
- [x] 金币闭环：首通 +50 / 重复 +10、提示一次 20、看广告 +50（占位）、金币存档
- [ ] 商店：用金币买道具（消除 / 打乱 / 磁铁）
- [ ] 收藏画（4 章 × 500 关解锁）
- [ ] 排行榜 / 邀请有礼 / 订阅礼包 / 游戏圈
- [x] 本地存档：金币、已通关标记、解锁进度、体力（都在 PlayerPrefs）

### D. 表现

- [ ] 表情气泡（emoji 飘出来）
- [ ] 音效 + 背景音乐（libra 有 `MusicMgr` / `SoundMgr`，还没接）
- [x] 红绿灯：车拉满后先开到出口，红灯停 0.45 秒转绿再开走
- [x] 栏杆闸机：红灯横杆、绿灯抬杆（和红绿灯同一套状态）
- [x] 主页顶部金币 HUD（右上角，和体力对称）
- [ ] 多分辨率适配（现在只按 1080×1920 调）

### E. 工程与上线

- [ ] 真机资源包：`Assets/Games/SeeWho/Res` 在 build 下读不到，要接 AssetBundle / 分包流程
- [ ] 对象池：现在每次刷新重建 500+ 个 Image
- [x] 关卡合并：2000 关导成一个带索引的二进制包 `Levels.bytes`（2.6 MB，一次读入）
- [x] 自检：LevelLab（吸球/下落/生成/盘内跑道/体力）+ 自动打关（真实关卡解析）
- [ ] `GameView` 拆分（已 1100 行）
- [ ] 微信小游戏转换、首包 < 4MB、分包、审核
- [ ] 数据埋点

---

## 三、建议的下一步

按性价比排：

1. **广告 SDK / 卡死复活** —— 外围闭环，依赖微信激励视频
2. **道具商店** —— 金币已经能赚能花，接着做消除/打乱/磁铁
3. **对象池 + 资源包** —— 上线前的工程门槛

---

## 四、技术债

| 问题 | 影响 | 计划 |
|---|---|---|
| `GameView` 2295 行 | 改布局难 | 拆成 Board / Bus / Hud 三个视图 |
| 每次刷新重建全部 Image | 发车时 GC 抖动 | 换对象池，只更新位置和显隐 |
| 关卡包一次读入 2.6 MB | 内存常驻（可接受） | 关卡再多就按章分包 |
| 编辑器截图工具手搓 UI | 和运行时略有差异 | 抽公共的视图工厂（入口页已经改成读场景） |

---

## 五、约束与风险

1. `Art/` 里的素材和配置版权属于原作者，只用于本地对照，发布包不能带；
2. `.wxapkg` 是 `V1MMWX` 加密的，代码解不出来，规则只能靠配置反推；
3. 关卡 JSON 走 `Assets/Games/SeeWho/Res` + libra `ResMgr`，编辑器可用，**真机需要资源包流程**；
4. 单次会话上下文有限，每轮结束都会提交并同步本文件，方便换会话接着做。

---

## 六、已完成：盘内跑道（20×20）

**结果**：跑道画在盘面里面了。盘面固定 20×20（每格 39px），人铺满所有非跑道格（开局盘面是满的），
跑道是 **2 格宽的路面**（左右两条车道）；车从盘底的口子进、沿着路开、边开边拉，拉满从另一个口子出去，
再从盘面下面绕回入口（闭环）。

**为什么是 20×20**：原作是 40×40（`pixelMap` 800×800 = 40×40 点阵），手机上每格只有 25px 太小；
两格并一格后每格 39px（盘高 780 / 20），小人看得清，2 格宽的路面也够两辆车并排。

### 6.1 导出（`Tools/SeeWho/ArtExtract/export_levels.py`）

- `width/height` 固定 20，`cells` 20×20；
- `roadCells`：跑道路面掩码（1 = 路，不能站人）；
- `roadPath`：车行折线（格坐标、y 向上、两端落在盘底），Unity 端直接拿它当路线；
- 人的初始数量 = 盘上非跑道格数（盘面铺满），超出的人数进 `refill`；颜色按色块铺；
- **不再导出 `gate`**：原作 `gate` 对 road 4/11/12/13/21/22 是两条线甚至断开的（看起来是路沿/双线，
  不是一条能走的路），直接铺会出断头路。现在改用原作的**车行折线** `loop_path_root`，
  按 `gate` 的包围盒拉满（左右各留一格，免得车压到盘框），再把中心线 ±0.5 格的两条车道栅格化成 **2 格宽路面**——路和车必然对得上。
- `road_path` 里有的点带第三个分量（比如 `[1.9, -4.4, -0.2]`），用前两个。

### 6.2 Unity 数据 / 规则

- `BallLevel`：加 `RoadCells` + `RoadPath`，以及 `IsRoad` / `SlotCount` / `SlotY`（Common 不依赖 Unity，
  点用自己定义的 `RoadPoint` 结构）；
- `LevelLoader`：读 `roadCells` / `roadPath`，校验“人不能站在跑道上”，再按槽位把人压到底；
  颜色数把车队颜色也算进去（防止某种颜色盘上没有、`IsValid` 误判）；
- `BallGame`：下落和补位都走槽位——跑道格永远是空的；取走一个之后，上面的人按槽位往下补，
  补位补在现有人的最上面一格（`FirstEmptySlot`）。

### 6.3 画面 / 车

- `RefreshBoard`：20×20 时 `mCellSize = min(1000/20, 780/20) = 39`；老关卡仍走原来的 600 上限
  （给盘外的圆角环留位置）；
- `BuildBoardRoad`：在 PitMap 之后、小人之前铺路块，先深色路肩（1.16 格）再浅色路面（1.02 格），
  所以人站在路两边、路上没人；
- `BuildRoadPath`：把 `roadPath` 换成画布坐标，两端从盘底下面接起来闭成环
  （重采样 16px + 三点平滑 ×2，再按弧长取点）；
- 车升到“离这一列最近的盘底入口”（两个口子取近的），车尺寸缩到 1.9 格 × 1.05 格，
  速度从 900 降到 540px/s；
- 拉人半径改成 `3 格 + 半格`（原来是按 110px 的旧路宽算的）。

### 6.4 验收（已做）

1. 导出 1001–1100：96 关读到数据（1001 人少是原作本身人少），全部 20×20、人不在跑道格上、
   路面 4 邻接连通、折线两端都在盘底（y ≤ 1）；
2. `Tools/SeeWho/LevelLab`：新增“盘内跑道”用例（槽位、下落跳过跑道、补位到最上面、路上始终没人），全过；
3. 客户端全量编译（临时 `dotnet` 工程引用 Unity 程序集）0 错误；
4. 临时工程里跑 `UiPreview.Capture` 出截图，检查路、人、车位的相对位置（见 `Preview/SeeWho/`）。

### 6.5 已知问题 / 下一步

- 人越过跑道格往下落（一列一个槽位），视觉上会“滑过”路面一格；要严格挡住得按格段分槽；
- 盘底的回程段只走路线、没画路面（在盘面和车位之间的空隙里，不明显）；
- 两条车道在急转弯处会挤在一起（车道偏移是沿法线算的，没做变道）；
- 盘面满员时 360+ 小人 + 100 个路块，全是 Image，对象池还没做。
