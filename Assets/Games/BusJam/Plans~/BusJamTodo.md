# 公交大堵车 · 待办

2026-12-06。从网页版 `D:\Work\MyProjects\bus-jam` 移植到本工程 `Assets/Games/BusJam`。
只排还没对齐和需要真机确认的事。原版的 3D 模型、粒子、微信侧功能不做。

## 已经落地

- [x] `busjam_common`：环、车位、逐 tick 规则、快照、卡死判定、宏观模型、DFS 求解器、洗牌/排序，全部按网页版 `core.js` 移植。
- [x] `busjam_client`：入口、主页、6×6 选关、关卡 HUD、Undo/Shuffle/Sort/Restart、通关/卡死面板、Toast、声音开关。
- [x] 2D 俯视表现：环道、两股人流、8 个车位、停车场轮廓和地砖、车辆、乘客、上下车、尘土、车顶箭头、已上座的人头。
- [x] 36 关 `Resources/BusJam/Levels/levels.json`（32–82 辆车，344–984 名乘客，0–27 辆 `?` 车）。
- [x] 运行时图集 + 程序化音效，不依赖美术/音频文件。
- [x] `BusJam/生成入口场景`、`BusJam/自动验证全部关卡`、`BusJam/Play 冒烟测试` 三个编辑器菜单。
- [x] `Scenes/entry_BusJam.unity` 和 `ProjectSettings/EditorBuildSettings.asset` 里的场景项。
- [x] 存档：解锁进度、每关星星、声音开关（PlayerPrefs，key `busjam.save.v1`）。
- [x] 和网页版一致的道具规则：Shuffle 每个候选都用求解器验证，Sort 只调整人流，Undo 不扣星。
- [x] Unity 2022.3.62f3 导入/编译 0 error。
- [x] 36/36 关求解 + 逐 tick 模拟验证通过。
- [x] Play 冒烟测试通过：第 1 关开局 360 人，点 4 辆车后上车 16 人，第 36 关 984 人，主页正常。
- [x] 修掉自绘网格不显示的问题：`BusJamStage` 的 GameObject 显式带 `CanvasRenderer`。
- [x] 车位徽章从车身上移到车位下沿，不再压住车。
- [x] `BusJam/Play 本关`（Ctrl+Shift+B）直接试玩，绕过总入口的 Play 起始场景。
- [x] 总入口第三个按钮：HubEntry 加 `BusJamScene/OpenBusJam`，Hub 场景加 `BusJam` 按钮，`onClick` 指向 `OpenBusJam`；点击测试 `1 entry_BusJam`。

## 待办

### 1. 真机/多分辨率验收

- [x] 1080×1920（1125×2436 截图）看主页、第 1 关开局、点车中局、第 36 关。
- [ ] 高屏（20:9）和 16:9 各看一次：HUD、车位徽章、底栏不重叠，环和停车场都在屏幕内。
- [ ] Tablet / 4:3：`BusJamLayout` 的 `top=180 / bottom=Height-210` 在矮屏上要再看，必要时调比例。
- [ ] 横屏先锁死竖屏（工程默认 AutoRotation，进游戏时最好锁 Portrait）。
- [ ] 真机音频：9 种音效同时上车时的叠加音量；`BusJamAudio` 没有做 Board 节流。

### 2. 总入口（已接，按场景名加载）

- [x] `Packages/my-game-libra/Base/Client/HubEntry.cs` 加 `BusJamScene = "entry_BusJam"` 和 `OpenBusJam()`。
- [x] Hub 场景 `Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity` 加第三个 `BusJam` 按钮（菜单 `BusJam/接入总入口（第三个按钮）` 生成），`onClick` 指向 `HubEntry.OpenBusJam`。
- [ ] `MyGame.HubBgm.Game` 枚举没有加 `BusJam`；目前借 `RandomClip()`，想给 BusJam 单独 BGM 再改。
- [x] `Assets/Games/README.md`、根 `README.md` 的“现有游戏”表加一行。
- [ ] **提交子模块**：`Packages/my-game-libra` 现在是 dirty（`Base/Client/HubEntry.cs`、`Res/Hub/Scenes/entry.unity`），要单独 commit，再在主工程提交 submodule 指针。
- [ ] 更彻底的做法：Hub 改成读“场景名列表”生成按钮，不再每加一个游戏就复制一次按钮。

### 3. 视觉对齐（2D 版够用，想更像原版再做）

- [ ] 环道/人流道：现在是人流道白色条纹 + 环道白色地面，接缝处有硬边；可以补弧形过渡、底部黄色矮沿、岛内深色地面。
- [ ] 人流道和乘客的横向位置再对一次（截图里队首看起来略偏出白道），检查 `StreamPoint` 的 lane 偏移和 `BuildStatic` 的带宽。
- [ ] 未揭晓的 `?` 车：现在只是灰车。可以加一个问号字形/小图，或整辆车盖一层灰色问号。
- [ ] 车顶细节：现在只有车顶箭头和挡风玻璃。可以补车窗条、车轮、车头灯、双层的第二层。
- [ ] 车位：VIP 金字、车位编号、空位提示；徽章已经在车位下沿。
- [ ] 主页 PLAY 按钮里 “PLAY” 和 “LEVEL N” 挤在一起，调一下 `Sub` 的 y 或按钮高度。
- [ ] 主页预览的环只有一圈点，可以做成 4 条车道 + 颜色块，和实际玩法更像。
- [ ] 通关/卡死弹窗可以换成和 SeeWho / 挑战消除 一致的风格和动效。

### 4. 交互和表现

- [ ] 点被挡住的车：现在只有车身抖一下 + Honk。可以加阻挡车闪烁、路线上画红色提示。
- [ ] 上车音效每 0.05 秒最多播一次（原版有节流），现在 8 个车位同时上车会叠 8 个音。
- [ ] 卡死面板出现时的音效、按钮 pulse。
- [ ] 拖拽/滑动选车（原版是点，先不做）。
- [ ] 暂停时停 tick 和音效。

### 5. 性能

- [ ] 真机看 `BusJamStage` 的顶点数：36 关地砖 + 200 乘客 + 82 辆车，理论上 2 个 draw call；确认 Canvas 没被别的 UI 打断合批。
- [ ] `Update` 里每帧重建四边形列表，确认没有每帧 GC（`List.Clear/Add` 复用，但 `BusJamUi.Text` 每帧不改）。
- [ ] 低端机（iPhone 11 / 骁龙 7 系）60 fps；必要时把静态层缓存成 `Mesh` 或降乘客圆点细分。
- [ ] 环上 200 人 + 人流 800 人的状态数据每帧遍历，确认没有 LINQ。

### 6. 颜色和可读性

- [ ] 工程是 Gamma 色彩空间、uGUI 无光照，颜色是直接写的 sRGB 十六进制；在真机上截图，按 `tools/de2000.py` 的 CIEDE2000 检查 9 色的区分度（原版是按渲染后颜色调的，不能直接假设一致）。
- [ ] 色盲模式：给 9 色加符号/纹理（原版没有，属于增强）。
- [ ] 深色（black）车顶箭头和徽章文字的对比度。

### 7. 数据与工具

- [ ] `Tools/BusJam/export-levels.mjs` 目前从网页版工程读 `site/js/levels.js`，路径用参数传；README 已写用法。
- [ ] `Tools/BusJam/LevelLab`（dotnet 控制台，引用 `Scripts/Common/**/*.cs`）做离线回归：求解 36 关、随机模拟、洗牌不变量。参考 `Tools/SeeWho/LevelLab`。
- [ ] 关卡生成器（`generate` / `planSequence` / `greedyPlayRate`）没有移植；要改关卡时先在网页版生成再导出 JSON。
- [ ] 关卡数据版本：`levels.json` 没有版本号；以后改格式加 `version` 字段。

### 8. 测试

- [x] `BusJamVerify`：36 关求解 + 逐 tick 模拟到通关。
- [x] `BusJamPlayTest`：Play 冒烟（两关 + 主页 + 截图）。
- [ ] EditMode 测试：`BusJamConst` 的 BoardCell/JoinCell、`BusJamState.Step` 的整行上车、`IsStuck`、`Snapshot/Restore` 环旋转、`BusJamSolver` 36 关、`BusJamBoosters.Shuffle` 108 次不变量。
- [ ] 对照网页版 `simcheck`：macro 落点一致、36 关随机中段点车都能赢或卡死。
- [ ] PlayMode 自动点完第 1 关并断言通关面板（现在只点到第 4 辆）。

### 9. 工程化

- [x] `BusJamGameEntry.cs.meta` 的 GUID 写死给场景引用；其它 `.meta` 由 Unity 首次导入生成并已提交。
- [x] `entry_BusJam.unity` 的场景 GUID 已写进 `EditorBuildSettings.asset`。
- [x] `Plans~` 不进包（Unity 忽略 `~` 结尾目录）。
- [ ] 包体：关卡 JSON 165 KB，进 Resources 会被打进来；可接受。
- [ ] 清理 Play 冒烟测试的临时产物：`busjam-playtest-result.txt`、`busjam-playtest-*.png` 放工程根目录，记得别提交（`.gitignore` 还没加）。

## 明确不做

- 3D 模型、等距相机、Lit 材质、阴影、粒子（原版是 three.js 3D，本工程按 uGUI 复刻惯例做 2D）。
- 广告、内购、体力、排行榜、分享、微信侧功能。
- 局内存档、云存档、账号。
- 关卡生成器、编辑器内调关 UI（先用网页版生成再导出）。
- `?` 车的颜色揭晓动画（现在是灰色 → 路径通了变彩色）。

## 验收

每改完一批：

- [x] Unity 2022.3.62f3 打开工程，Console 0 error。
- [x] `BusJam/自动验证全部关卡` → 36/36。
- [x] `BusJam/Play 冒烟测试` → `1 OK`，4 张截图。
- [x] `BusJam/Play 本关` 能直接进第 1 关（不依赖总入口按钮）。
- [x] 主页、第 1 关开局、点车中局、第 36 关截图。
- [x] 总入口点 `BusJam` 按钮能进第 1 关：`BusJam/测试总入口按钮` 返回 `1 entry_BusJam`。
- [ ] 高屏和 16:9 各进一次，底栏贴底、HUD 不压住环。
- [ ] 真机 60 fps、音效叠音、色盲/对比度。

## 风险

- **点选换算**：`BusJamLayout` 的局部坐标是“左下为原点、y 向上”，`Card` 布局是“锚点 + pivot”，两者混用容易错位；真机先点第 1 关的几辆车确认。Play 冒烟已经点过 4 辆，1080×1920 没问题。
- **Canvas 合批**：静态层/动态层共用一张图集才是一个材质；如果中间插了带别的贴图的 UI，会打断合批。
- **Hub 子模块**：`HubEntry` 和 Hub 场景已经改在 `Packages/my-game-libra` 里，属于子模块改动；提交时先提交子模块，再提交主工程的 submodule 指针。
- **颜色**：Gamma + uGUI 直接色和网页版 three.js 的光照结果不同，9 色对比需要真机复验。
- **高屏/矮屏**：`BusJamLayout` 的上下边距是固定像素，极端比例下可能需要按 `Screen.safeArea` 调整。
