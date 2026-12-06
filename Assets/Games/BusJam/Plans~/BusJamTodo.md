# 疯狂捡快递（BusJam）· 待办

2026-12-06。从网页版 `D:\Work\MyProjects\bus-jam` 移植到本工程 `Assets/Games/BusJam`。
规则、求解器、36 关不动。局内场地从 2D 俯视换成内置管线的正交 3D，界面仍是 uGUI。

换皮来源是公众号《一款开源挪车小游戏，可二次开发，我推荐 5 个主题》（仓库 <https://github.com/fparro-netizen/bus-jam>）。
文章配图是概念图，不是仓库里的渲染。五个主题里先做了 **04 疯狂捡快递**，另外四个写在文末，还没开工。

## 已经落地

- [x] `busjam_common`：环、车位、逐 tick 规则、快照、卡死判定、宏观模型、DFS 求解器、洗牌/排序，全部按网页版 `core.js` 移植。
- [x] `busjam_client`：入口、主页、6×6 选关、关卡 HUD、Undo/Shuffle/Sort/Restart、通关/卡死面板、Toast、声音开关。
- [x] 第一版 2D 俯视：环道、两股人流、8 个车位、停车场、车辆、乘客、尘土。局内场地后来换成下面的 3D，图集仍给按钮和主页用。
- [x] 04 疯狂捡快递：`BusJamDepot` 正交 3D 分拣中心。玩法坐标仍是 x 向右、z 向下。约 54° 俯视，`BusJam/Lambert` + `BusJam/Unlit`，一盏软阴影方向光。场地在场景根上，不挂屏幕画布。
- [x] 场地内容：网格地面、环形传送带和护栏、两条支流、岛、8 个月台、45° 地砖、后墙、货架、隔离桩。纸箱是牛皮箱 + 色带。货车是车头、玻璃、货厢、车轮、箭头。未揭晓的车是灰车加问号贴图。`DrawMeshInstanced` 按颜色画。
- [x] 文案换成快递：主页「疯狂捡快递 / 把包裹送上同色的货车」，HUD「辆货车 · 个包裹」，道具「重分拣 / 优先」。总入口按钮文字也改成「疯狂捡快递」。
- [x] 九色仍用 `BusJamConst.ColorHex`。快递里颜色就是配送区域，没有另做区域图标。
- [x] 接上 3D 场地后修过三处编译/运行错误：`Shelf` 颜色字段和方法重名、`AmbientMode` / `ShadowCastingMode` / `LightProbeUsage` 要 `using UnityEngine.Rendering`、`MaterialPropertyBlock` 不能写在字段初始化里。
- [x] 36 关 `Resources/BusJam/Levels/levels.json`（32–82 辆车，344–984 名乘客，0–27 辆 `?` 车）。
- [x] 运行时图集 + 程序化音效，不依赖美术/音频文件。
- [x] `BusJam/生成入口场景`、`BusJam/自动验证全部关卡`、`BusJam/Play 冒烟测试` 三个编辑器菜单。
- [x] `Scenes/entry_BusJam.unity` 和 `ProjectSettings/EditorBuildSettings.asset` 里的场景项。
- [x] 存档：解锁进度、每关星星、声音开关（PlayerPrefs，key `busjam.save.v1`）。
- [x] 和网页版一致的道具规则：Shuffle 每个候选都用求解器验证，Sort 只调整人流，Undo 不扣星。
- [x] Unity 2022.3.62f3：2D 移植时 Console 0 error。3D 场地的编译错误已经修掉，这一版还没再跑冒烟测试。
- [x] 36/36 关求解 + 逐 tick 模拟验证通过（规则未改，仍有效）。
- [x] Play 冒烟测试通过（2D 场地时期）：第 1 关开局 360 人，点 4 辆车后上车 16 人，第 36 关 984 人，主页正常。3D 场地要重看。
- [x] 修掉自绘网格不显示的问题：`BusJamStage` 的 GameObject 显式带 `CanvasRenderer`。
- [x] 车位徽章从车身上移到车位下沿，不再压住车。
- [x] `BusJam/Play 本关`（Ctrl+Shift+B）直接试玩，绕过总入口的 Play 起始场景。
- [x] 总入口第三个按钮：HubEntry 加 `BusJamScene/OpenBusJam`，Hub 场景加 `BusJam` 按钮，`onClick` 指向 `OpenBusJam`；点击测试 `1 entry_BusJam`。按钮文案已改成「疯狂捡快递」。

## 待办

### 1. 真机/多分辨率验收

- [x] 1080×1920（1125×2436 截图）看主页、第 1 关开局、点车中局、第 36 关。
- [ ] 高屏（20:9）和 16:9 各看一次：HUD、车位徽章、底栏不重叠，传送带和月台都在屏幕内。
- [ ] Tablet / 4:3：取景在 `BusJamDepot.Fit`（上边距 150、下边距 188，相对 1080 宽的画布）。矮屏上 HUD、月台、底栏会不会叠在一起，要再看。
- [ ] 横屏先锁死竖屏（工程默认 AutoRotation，进游戏时最好锁 Portrait）。
- [ ] 真机音频：9 种音效同时上车时的叠加音量；`BusJamAudio` 没有做 Board 节流。

### 2. 总入口（已接，按场景名加载）

- [x] `Packages/my-game-libra/Base/Client/HubEntry.cs` 加 `BusJamScene = "entry_BusJam"` 和 `OpenBusJam()`。
- [x] Hub 场景 `Packages/my-game-libra/Res/Hub/Scenes/entry.unity` 加第三个按钮（菜单 `BusJam/接入总入口（第三个按钮）` 生成），`onClick` 指向 `HubEntry.OpenBusJam`。按钮文字已从「公交大堵车」改成「疯狂捡快递」。
- [ ] `MyGame.HubBgm.Game` 枚举没有加 `BusJam`；目前借 `RandomClip()`，想给 BusJam 单独 BGM 再改。
- [x] `Assets/Games/README.md`、根 `README.md` 的“现有游戏”表加一行。
- [ ] **提交子模块**：`Packages/my-game-libra` 现在是 dirty（`Base/Client/HubEntry.cs`、`Res/Hub/Scenes/entry.unity`），要单独 commit，再在主工程提交 submodule 指针。
- [ ] 更彻底的做法：Hub 改成读“场景名列表”生成按钮，不再每加一个游戏就复制一次按钮。

### 3. 当前主题还要看的

快递这场的代码已经接上。下面是还没在 Play 里确认、或文章里有但这次没做的。

- [ ] 进 `entry_BusJam` 看一局：传送带、8 个月台、停车场都落在 HUD 和底栏之间；车头朝环；问号和车顶箭头朝向对；纸箱不要陷进地里。
- [ ] 人流和传送带的横向位置再对一次，看 `StreamPoint` 的 lane 偏移和 `BusJamDepot` 里两条支路的带宽。
- [ ] 车位：VIP 金字、车位编号、空位提示。徽章已经在月台下沿。
- [ ] 通关/卡死弹窗可以换成和 SeeWho / 挑战消除 一致的风格和动效。文案已经是「今日送完了」「月台满了」。
- [ ] 区域图标。文章把九色对应商业中心、居民小区、大学城、工业园、步行街、郊区、乡村、旅游景区、机场，包裹和车上都有图标。现在只靠颜色区分。
- [ ] 圆润的 Q 版货车。现在是方块车头、货厢和车轮。
- [ ] 物流公司升级：社区快递站 → 城市分拣中心 → 智能物流园 → 航空物流中心。过关解锁一块新背景，不进核心循环。和另外四个主题的外围成长一起做。
- [x] 2D 版的环道接缝、灰车问号、车轮车窗、主页 “PLAY / LEVEL N” 挤在一起、主页只有一圈点：局内已经换成 3D 场地，主页改成「开始」+「第 N 关」，预览是传送带、包裹和货车。这些不再做。

### 4. 交互和表现

- [ ] 点被挡住的车：现在只有车身抖一下 + Honk。可以加阻挡车闪烁、路线上画红色提示。
- [ ] 上车音效每 0.05 秒最多播一次（原版有节流），现在 8 个车位同时上车会叠 8 个音。
- [ ] 卡死面板出现时的音效、按钮 pulse。
- [ ] 拖拽/滑动选车（原版是点，先不做）。
- [ ] 暂停时停 tick 和音效。

### 5. 性能

- [ ] 真机看实例绘制：纸箱和货车按 1023 一批 `DrawMeshInstanced`，阴影是整批一次。本机是 2014 i7 / R9 370 2GB，先确认第 36 关能稳住。
- [ ] `Update` 每帧清空再填动态批次。确认 `List.Clear/Add` 复用，没有每帧 new 网格或材质。
- [ ] 低端机（iPhone 11 / 骁龙 7 系）60 fps。场地已经是网格，不再走 `BusJamStage` 的四边形合批。
- [ ] 环上 200 人 + 人流 800 人的状态数据每帧遍历，确认没有 LINQ。

### 6. 颜色和可读性

- [ ] 工程是 Gamma。局内场地有 Lambert 和一盏方向光，按钮仍是 uGUI 直接色。真机截图后按 `tools/de2000.py` 的 CIEDE2000 检查 9 色区分度（原版是按渲染后颜色调的）。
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

## 另外四个换皮

文章给了 5 个主题，04 已经在做。换皮都保留环、车位、求解器和 36 关，只换场地、物件和文案。仍用 Built-in，不上 URP/HDRP。外围成长（过关解锁新场地）四个主题都能加，现在都没做。

- [ ] **01 奶茶出单啦**。场景是奶茶店。9 色对应草莓、芒果、抹茶、蓝莓、巧克力、原味、葡萄、西瓜、蝴蝶花奶茶。一套杯子，换液体颜色、杯贴和顶部配料。配色奶油、浅粉、薄荷绿，圆角小店。素材复用最高。
- [ ] **02 水果大丰收**。玩家是水果分拣员，把采下来的水果装上同色运输车。草莓、橙子、香蕉、苹果、葡萄、蓝莓、青柠等，形状和颜色一起区分，所以不能只换贴图颜色。外围是农场：过关解锁果园、仓库、农产品商店，不做种植。
- [ ] **03 花花小镇**。玩家经营鲜花小镇的花店，把不同品种装车送给居民和花店。配色浅粉、奶油白、嫩绿，场景用花店、玻璃温室、木围栏、花园小径。外围是装修和小镇建设（新花店、温室、花园、集市、婚礼花房），不做育种。
- [ ] **05 玩具总动员**。玩家管理玩具厂，把玩具打包送到玩具店。马卡龙色，木货架、彩色积木、礼盒、玩具工坊。外围是玩具图鉴和车间（积木、毛绒、机械、太空）。每种玩具要单独网格，美术成本高于奶茶和快递，放在最后。

## 明确不做

- URP/HDRP、按种类各做一套独立模型（玩具主题除外，那个单独立项）、把公众号 AI 概念图 1:1 复刻。
- 广告、内购、体力、排行榜、分享、微信侧功能。
- 局内存档、云存档、账号。
- 关卡生成器、编辑器内调关 UI（先用网页版生成再导出）。
- `?` 车的颜色揭晓动画（现在是灰车问号 → 路径通了换成彩色货车）。

## 验收

每改完一批：

- [x] Unity 2022.3.62f3：2D 移植时 Console 0 error。3D 场地的编译和构造期报错已修，还没再跑一遍验收。
- [x] `BusJam/自动验证全部关卡` → 36/36（规则未改）。
- [x] `BusJam/Play 冒烟测试` → `1 OK`，4 张截图（2D 场地时期）。
- [x] `BusJam/Play 本关` 能直接进第 1 关（不依赖总入口按钮）。
- [x] 主页、第 1 关开局、点车中局、第 36 关截图（2D 场地时期）。
- [x] 总入口点 `BusJam` 按钮能进第 1 关：`BusJam/测试总入口按钮` 返回 `1 entry_BusJam`。
- [ ] 高屏和 16:9 各进一次，底栏贴底、HUD 不压住传送带和月台。
- [ ] Play 进第 1 关：3D 场地、货车、纸箱、问号、箭头可见，点车能停到月台。
- [ ] 真机 60 fps、音效叠音、色盲/对比度。

## 风险

- **点选**：屏幕射线打 y=0 平面，再交给原来的 `PickVehicle`。2D 时期的 `BusJamLayout` 不再负责玩法点击。3D 相机还没在 Play 里对过第 1 关的几辆车。
- **实例颜色**：`SetVectorArray` 每次提交满 1023 的颜色缓冲，绘制数量是这一批的实际个数。颜色错了或报数组长度，再改成和绘制数量一样长。
- **换皮成本**：奶茶和快递可以一套网格换颜色；水果要形状；玩具要按种类建模。先不要为了换皮改规则。
- **Hub 子模块**：`HubEntry` 和 Hub 场景已经改在 `Packages/my-game-libra` 里，属于子模块改动；提交时先提交子模块，再提交主工程的 submodule 指针。
- **颜色**：Gamma 下 Lambert 的结果和网页版 three.js 不一定一样，9 色对比需要真机复验。按钮仍是 uGUI 直接色。
- **高屏/矮屏**：`BusJamDepot.Fit` 的上下边距按 1080 宽画布的固定像素换算，极端比例下可能要按 `Screen.safeArea` 调整。
