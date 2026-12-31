# 开源游戏清单选型分析（面向本工程：2D 小游戏合集）

> **本文档评估的外部资料**：公众号文章《想做游戏别从零写引擎了：红警、主题医院、Doom等180 多款游戏源码，被整理进同一个开源项目！》所介绍的仓库。
>
> - 清单首页：https://github.com/bobeff/open-source-games
> - README 原文：https://github.com/bobeff/open-source-games/blob/main/README.md
> - 清单许可（CC0，仅覆盖清单本身）：https://github.com/bobeff/open-source-games/blob/main/LICENSE
>
> **本文档的用途**：从这 165 条开源游戏里，筛出「一个人 + 本机 Unity 2022.3.62f3 + 本工程的 2D 合集架构」能真正做出来的品类，
> 并给出每个工程的源码地址，方便直接去读。
>
> **评估日期**：2026-12-06。条目数按 README 逐条统计为 **165 条游戏**（另有 9 条外部清单索引，合计 174）；文章口径是 181 条，差异来自是否把子条目（引擎源码、分支版本）单独计入。

---

## 0. 先说结论

**这份清单和本工程（超休闲/休闲 2D 小游戏合集）的直接交集很小。** 165 条里绝大部分是 C/C++/Rust/Java 写的**桌面游戏或引擎重制**，没有一条是"公交排队""消除""上车"这类超休闲玩法。它能提供的是三样东西：

1. **数据结构与算法参考**：消除/连连看的死局检测与洗牌、网格落点判定、波次刷怪、队列状态机；
2. **"一个人能做到多大"的标尺**：Mindustry、VVVVVV、Shattered Pixel Dungeon 都是单人/极小团队作品；
3. **避开不该碰的品类**：RTS（25 条）、开放世界 RPG（23 条）、第一人称（36 条）全是数十人年的工程量。

按本工程的实际情况（2D + UGUI + Resources/ResPack + asmdef 分游戏），可行的是这几类：

| 档位 | 品类 | 条数 | 与本工程契合度 | 代表工程 |
|---|---|---|---|---|
| **A** | 解谜 / 益智 | 3 | 最高，直接对应「挑战消除」 | Whatajong、BlockOut II |
| **A** | 2D 回合制 Roguelike | 7 | 高，内容可程序生成 | Brogue CE、Shattered Pixel Dungeon |
| **A** | 2D 弹幕 / 俯视射击 | 2 | 高，纯 2D 无性能压力 | Taisei、Hypersomnia |
| **B** | 2D 平台跳跃 | 12 | 中，机制简单但关卡产能大 | VVVVVV、Rigel Engine |
| **B** | 塔防 / 迷你工厂 | 1+1 | 中，网格+波次与本工程工具链相近 | Server Survival、Mindustry |
| **B** | 台球 / 迷你高尔夫 | 2 | 中，3D 但场景极小 | Pooltool、Open Golf |
| **B** | 回合制策略（小地图） | 13 | 中低，AI 是深坑 | fheroes2、Wesnoth、Unciv |
| **C** | RTS / 开放世界 RPG / 3D 第三人称 / 3D 竞速 / 复古 FPS | 25/23/8/12/36 | **不建议单人投入** | OpenRA、OpenMW、Overgrowth、SuperTuxKart |

**一句话**：想从这份清单里找"能抄的玩法"，找不到；想找"能抄的系统结构和关卡数据结构"，A 档三个品类够用很久。

---

## 1. 本机与工程现状（实测，非估计）

### 1.1 硬件

> 2026-12-08 在本机重测。清单条目的评估日期仍是 2026-12-06。

| 项目 | 实测值 | 对开发的影响 |
|---|---|---|
| CPU | Intel Core i9-12900KF，16 核（8P+8E）/ 24 线程，WMI 基频 3.2GHz（规格睿频至 5.2GHz） | 脚本编译、打 AssetBundle 可以当日常步骤；本工程这种 2D 体量没有 CPU 压力 |
| 内存 | 48GB（3×16GB Micron DDR5-4800，当前运行 4000MT/s；可用约 47.7GB） | 编辑器、Rider、浏览器可以同时开；中等 3D 场景不用为内存腾空间 |
| 独显 | NVIDIA GeForce RTX 3070，**8GB** 显存，PCIe 4.0 x16 | 2D/UGUI 余量很大；4K 下 URP 中等场景够用。HDRP、多盏实时光、实时 GI 在 4K 编辑器里要控规模 |
| 显卡驱动 | 610.60（WDDM 32.0.16.1060，2026-06-09） | 现行 NVIDIA 驱动，和 Unity 2022.3 匹配 |
| 显示 | 物理显示器 3840×2160；同时有 `OrayIddDriver` 17.1.58.818（向日葵虚拟显示器，2022-11-15） | 全分辨率 Game 视图本身就是 4K。远程桌面下再叠一层虚拟显示，帧数和 GPU 占用都会失真，不能用来测性能 |
| C 盘 | 共 200GB，剩 47.4GB | **项目与 Library 不要放 C 盘**，中等项目 Library 就 5~10GB |
| D 盘 | 共 752GB，剩 466GB（DATA1） | 空闲够用，本工程不在这 |
| E 盘 | 共 1863GB，剩 1671GB | 空闲最多，适合放缓存和归档 |
| F 盘 | 共 932GB，剩 731GB | 本工程在 `F:\Myself\Projects\see_who_pulls_faster`，位置正确 |

### 1.2 Unity

| 项目 | 实测值 |
|---|---|
| 编辑器 | `F:\ProgramFiles\Editor`（2022.3.62f3） |
| 已装模块 | **Android**、**iOS**、**Windows Standalone** |
| 未装模块 | **WebGL、Linux、macOS、UWP** |

两个直接后果：

1. 想发网页试玩（itch.io 是最省事的曝光渠道）**必须先补装 WebGL Build Support**，约 1.5GB，编辑器所在的 F 盘有空间；
2. iOS 模块已经装上。本机是 Windows，签名安装包仍要在 Mac 上用 Xcode 编。

### 1.3 本工程架构（见 `Assets/Games/README.md`）

- 多游戏合集，每个游戏 `Assets/Games/<游戏名>/`，自成一个 asmdef，游戏之间不互相引用；
- 纯逻辑放 `Scripts/Common`（不依赖 Unity），表现层放 `Scripts/Client`，工具放 `Scripts/Editor`；
- 运行期资源走 `Resources/<游戏名>/...`，大资源走 `Res/`，二进制打包走 `ResPackSettings`；
- 现有三个游戏：**SeeWho**（看谁先上车）、**TiaoZhanXiaoChu**（挑战消除）、**BusJam**（公交大堵车）。

这个架构意味着：**性能瓶颈不在渲染，而在"每个游戏的内容产能"**。所以选品类的第一标准是"一个人能不能把内容填满"，第二才是技术难度。

---

## 2. 现有三个游戏 ↔ 清单里最接近的参考

| 本工程游戏 | 玩法本质 | 清单里的直接对应 | 最接近的参考工程 | 能借鉴什么 |
|---|---|---|---|---|
| SeeWho 看谁先上车 | 排队、判定、顺序 | 无 | [Server Survival](https://github.com/pshenok/server-survival)（流量与容量）、[OpenTTD](https://github.com/OpenTTD/OpenTTD)（站点排队） | 队列状态机、点位容量、波次刷人节奏 |
| TiaoZhanXiaoChu 挑战消除 | 消除、配对、死局 | **弱对应** | [Whatajong](https://github.com/masylum/whatajong)（连连看：配对 + 死局检测 + 洗牌）、[BlockOut II](https://sourceforge.net/projects/blockout/files/blockout/BlockOut%202.5)（网格堆叠 + 落点判定） | 死局检测算法、自动洗牌、连击计分、网格数据表示 |
| BusJam 公交大堵车 | 多色队列、装载、拥堵 | 无 | [Mindustry](https://github.com/Anuken/Mindustry)（网格 + 物流流量） | 网格寻路、容量与阻塞判定、可视化调试 |

**这是本文档最重要的发现**：超休闲品类这份清单一条都没有，所以**不要指望从里面抄玩法**；能抄的是"网格数据结构、死局检测、队列状态机、关卡编辑器"这类**底层轮子**，而这些恰好是你三个游戏共用的部分，应该沉淀到 `Packages/my-game-libra`，而不是每个游戏各写一遍。

---

## 3. 清单结构（18 类，165 条）

| 分类 | 条数 | 对本工程价值 | 代表工程 |
|---|---|---|---|
| Action | 1 | 低（唯一一条强依赖联机） | Hypersomnia |
| Adventure | 6 | 低（桌面冒险/太空模拟） | Endless Sky、Pioneer |
| Business & Tycoon | 5 | 低（系统复杂度高） | OpenTTD、OpenRCT2、CorsixTH |
| City-Building | 8 | 低中 | Cytopia、Julius |
| First-Person | 36 | 低（3D，和本工程 2D 合集方向不符） | Doom、Quake、Wolfenstein 3D |
| **Platformers** | 12 | **中**（2D 机制可借鉴） | VVVVVV、Rigel Engine |
| **Puzzle** | 3 | **最高**（体量小、算法清晰） | Whatajong、BlockOut II |
| Racing | 12 | 低（3D 竞速劝退） | SuperTuxKart、Stunt Rally |
| RTS | 25 | 低（单人不可行） | OpenRA、0 A.D.、Warzone 2100 |
| **Roguelikes** | 7 | **高**（源码干净、体量可控） | Brogue CE、Shattered Pixel Dungeon |
| RPG | 23 | 低（内容量非单人可及） | OpenMW、Daggerfall Unity |
| Sandbox | 1 | 低（仅 Minosoft） | Minosoft |
| **Shoot 'em up** | 2 | **高**（纯 2D） | Taisei、SDL Sopwith |
| Sport | 2 | 中（小场景物理） | Pooltool、Open Golf |
| Third-Person | 8 | 低（3D 动作） | Overgrowth、OpenRW |
| Tower Defence | 1 | 中（网格+波次，工具链相近） | Server Survival |
| **Turn-Based** | 13 | **中**（2D、无实时压力） | fheroes2、Wesnoth、Unciv |
| Other lists | 9 | — | 二次索引 |

**读数**：塔防、沙盒、动作各只有 1 条，想做这些只能当起点；Roguelike / Platformer / Puzzle 三类质量最高且体量最贴合单人，而 Puzzle 恰好是你已经在做的方向。

---

## 4. A 档：现在就适合一个人 + 本机做

### A1. 解谜 / 益智 ⭐ 与本工程最匹配

- [Whatajong](https://github.com/masylum/whatajong) — 麻将连连看，`https://whatajong.com`。规则、配对判定、洗牌逻辑都非常短，是最适合直接翻译成 C# 的一份。
- [BlockOut II](https://sourceforge.net/projects/blockout/files/blockout/BlockOut%202.5) — 3D 俄罗斯方块（实际是 2.5D 网格），`http://www.blockout.net/blockout2`。落点判定与旋转矩阵可参考。

**Unity 落地**（贴合本工程架构）：
- 纯逻辑放 `Scripts/Common`（网格状态、配对、死局检测、洗牌），不引用 UnityEngine，方便 Editor 里跑批量验证；
- 表现层 `Scripts/Client` 用 UGUI + 对象池；
- 关卡放 `Res/`，用 `ResPackSettings` 打包，避免进 Resources 撑内存。

**周期（一个人）**：单玩法 1~2 个月出成品版。由编码代理完成的重估见第 9 节。

### A2. 2D 回合制 Roguelike ⭐ 想要"耐玩"就选它

- [Brogue CE](https://github.com/tmewett/BrogueCE) — C 语言，极简主义，地牢生成/视野/敌人 AI 都短小精悍，是**读得完的完整游戏**。`https://sites.google.com/site/broguegame/`
- [Shattered Pixel Dungeon](https://github.com/00-Evan/shattered-pixel-dungeon) — Java/libGDX，物品表、怪物表、楼层表结构完整，是"数据驱动设计"的范本。`https://shatteredpixel.com`
- [Dungeon Crawl Stone Soup](https://github.com/crawl/crawl) — 体量过大，只用来查特定算法。`https://crawl.develz.org`
- [Cataclysm: DDA](https://github.com/CleverRaven/Cataclysm-DDA) — 同上，需求驱动的巨型项目。

**Unity 落地**：Tilemap + ScriptableObject 数据表 + 一个 Tick 调度器驱动所有 actor。全部 2D，本机无压力。
**周期（一个人）**：核心循环 2~3 周，战斗+物品 3~4 周，地图生成 2 周，存档+UI 2 周，内容填充 6~10 周。由编码代理完成的重估见第 9 节。

### A3. 2D 弹幕 / 俯视射击

- [Taisei Project](https://github.com/taisei-project/taisei) — 东方同人，C+SDL，弹幕发射器、判定圈、回放系统写得极清楚。`https://taisei-project.org`
- [Hypersomnia](https://github.com/TeamHypersomnia/Hypersomnia) — 俯视竞技射击，**只学单机部分**，联机 netcode 是单人项目坟墓。`https://hypersomnia.io`

**Unity 落地**：对象池 + 手写圆形碰撞（别用 MeshCollider 做弹幕）+ 固定步长模拟。
**周期（一个人）**：核心 3~4 周，关卡/Boss 6~8 周，打磨 4 周。由编码代理完成的重估见第 9 节。

---

## 5. B 档：能做，但必须先砍到"一个人能填满"的规模

下表「周期」仍是一个人手写的日历。由编码代理完成、并砍到表里那个规模时，见第 9 节。

| 品类 | 参考工程（含地址） | 落地要点 | 周期（一个人） |
|---|---|---|---|
| 2D 平台跳跃 | [VVVVVV](https://github.com/TerryCavanagh/VVVVVV)（重力翻转一个机制撑起整款游戏）、[Rigel Engine](https://github.com/lethal-guitar/RigelEngine)（2D 引擎结构清晰）、[DDraceNetwork](https://github.com/ddnet/ddnet)（合作平台跳跃+联机） | 代码不难，难在关卡产能：成熟 2D 平台要 40~80 关 | 3~4 个月 |
| 塔防 / 迷你工厂 | [Server Survival](https://github.com/pshenok/server-survival)（Web 塔防，逻辑极干净）、[Mindustry](https://github.com/Anuken/Mindustry)（**单人开发**的活证据，Java/libGDX，2D 网格） | 砍到：八张图、10 种建筑、每张 20 波 | 3~6 个月 |
| 台球 / 迷你高尔夫 | [Pooltool](https://github.com/ekiefl/pooltool)、[Open Golf](https://github.com/mgerdes/Open-Golf) | 3D 但场景极小；台球的旋转/摩擦调参比想象中难 | 2~3 个月 |
| 俯视 2D 竞速 | [Dust Racing 2D](https://github.com/juzzlin/DustRacing2D)（带关卡编辑器思路）、[Trigger Rally](https://sourceforge.net/projects/trigger-rally) | 俯视视角绕开 3D 车辆与赛道美术，是唯一适合单人的竞速形态 | 3~5 个月 |
| 2D 等距经营/城建 | [OpenTTD](https://github.com/OpenTTD/OpenTTD)、[OpenRCT2](https://github.com/OpenRCT2/OpenRCT2)、[Julius](https://github.com/bvschaik/julius)、[Cytopia](https://github.com/CytopiaTeam/Cytopia) | 经济系统与居民 AI 是无底洞，OpenTTD 迭代了 20 年 | 6~12 个月 |
| 回合制策略（小地图） | [fheroes2](https://github.com/ihhub/fheroes2)、[Wesnoth](https://github.com/wesnoth/wesnoth)、[Unciv](https://github.com/yairm210/Unciv) | 2D 无实时压力，但 AI 是硬仗，容易做成"堆兵平推" | 6~12 个月 |

---

## 6. C 档：明确不建议

| 品类 | 参考工程（含地址） | 劝退原因 |
|---|---|---|
| 即时战略 | [OpenRA](https://github.com/OpenRA/OpenRA)、[0 A.D.](https://gitea.wildfiregames.com/0ad/0ad)、[Warzone 2100](https://github.com/Warzone2100/warzone2100)、[Widelands](https://github.com/widelands/widelands) | 寻路、编队、AI、平衡、战役内容，任一项吃半年；玩家品质预期极高 |
| 开放世界 RPG | [OpenMW](https://github.com/OpenMW/openmw)、[GemRB](https://gemrb.org)、[Veloren](https://github.com/veloren/veloren)、[Space Station 14](https://github.com/space-wizards/space-station-14) | 内容量工业级，单人做出来必然"空旷 Demo" |
| Unity RPG 参考 | [Daggerfall Unity](https://github.com/Interkarma/daggerfall-unity)（`https://www.dfworkshop.net`） | **清单里唯一的 Unity 工程**，可读架构，但它是数据驱动的重制，需原版数据、代码量数十万行，抄不动 |
| 3D 第三人称 | [Overgrowth](https://github.com/WolfireGames/overgrowth)、[OpenRW](https://github.com/rwengine/openrw)、[Lugaru](https://github.com/WolfireGames/lugaru) | 角色动画、镜头、关卡美术三样都要专业能力；Overgrowth 的程序化动画是 10 年积累 |
| 3D 竞速 | [SuperTuxKart](https://github.com/supertuxkart/stk-code)、[Speed Dreams](https://forge.a-lec.org/xavi/speed-dreams-code)、[Stunt Rally](https://github.com/stuntrally/stuntrally3) | 载具物理 + 赛道美术 + AI 车手，单人填不满这一套资产 |
| 体素沙盒 | [Minosoft](https://github.com/bixilon/minosoft) | Unity 能做，但区块网格化、LOD、流式加载是专业级工程 |
| 复古 FPS | [Doom](https://github.com/id-Software/DOOM)、[Quake](https://github.com/id-Software/Quake)、[Wolfenstein 3D](https://github.com/id-Software/wolf3d) | 代码门槛不高（id 官方开源），但关卡美术与敌人动画产能远大于代码 |

---

## 7. 三个必须提前知道的法律/工程坑

**① 这些仓库基本不含原版素材。**
清单里大多是"引擎重制"（OpenTTD、Julius、OpenMW、DevilutionX、OpenXcom……），要求自备原版游戏数据文件（`.dat`/`.pak`/`.wad`）。许可证只覆盖**代码**，不覆盖美术、音频、字体、剧情文本。**不能当免费素材库。**

**② GPL 传染性。**
- GPLv2：OpenTTD、Wesnoth、Warzone 2100、Widelands
- GPLv3：Shattered Pixel Dungeon、Mindustry、OpenRA、OpenMW
- 清单本身 CC0，但**只覆盖清单文本**，不覆盖清单里任何游戏

GPL 的规则是：发布衍生作品就得同样开源。做商业项目时正确姿势是**读思路、不抄代码、不链接**。

**③ 反编译/解包项目是法务红线。**
[SM64](https://github.com/n64decomp/sm64)、[Zelda 3](https://github.com/snesrev/zelda3)、[Portal64](https://github.com/mwpenny/portal64-still-alive)、[RE3](https://github.com/VideogameSources/gta3-decomp-alt)、[Severed Chains](https://github.com/Legend-of-Dragoon-Modding/Severed-Chains) 这类，即使代码是 clean-room 重写，也涉及原版资产与 IP，**只能学习，不能发行**。

> 结论：把清单当**参考书**，不要当**素材库或代码库**。唯一能整本读完的是 [Brogue CE](https://github.com/tmewett/BrogueCE)。

---

## 8. 执行建议

1. **四个轮子已经做完**（2026-12-08）。死局检测、洗牌、网格落点、队列游标在 `Packages/my-game-libra/Base/Core/Play/`，三个游戏改为调用，局面仍留在各自的字段上。
2. **弹幕已经做完**（2026-12-10）。五关在 `Assets/Games/DanMu/`。见第 9.13 节。165 条里排进来的小游戏都接上了，第 12 批不做。顺序和状态在第 9.0.1 节。
3. **补装 WebGL Build Support**（约 1.5GB，编辑器在 F 盘，空间够），否则以后发网页试玩要返工。
4. **测性能时避开向日葵远程桌面**（`OrayIddDriver` 仍在）。全分辨率 Game 视图已经是 4K，再叠虚拟显示，帧数和 GPU 占用都会失真。
5. **`Library`、`GI Cache`、`Package Cache` 跟工程放 F 盘**。C 盘剩 47.4GB，不要指过去。
6. **斗地主已经做完**（2026-12-12）。不在 165 条里。横屏，单机和局域网。见第 9.14 节。
7. **大众麻将已经做完**（2026-12-12）。不在 165 条里。横屏，单机和局域网。见第 9.15 节。
8. **玩不过你啊已经做完**（2026-12-19）。不在 165 条里。竖屏。见第 9.16 节。
9. **捞火锅啊已经做完**（2026-12-29）。不在 165 条里。竖屏。见第 9.17 节。

---

## 9. 若由编码代理完成：周期重估（2026-12-08）

第 4、5 节的「月」是一个人从读源码、写逻辑、搭界面到自己试玩的日历。下面改成：**本仓库里的编码代理连续实现，你每完成一版玩一轮**。编译、改错、接到总入口都算在里面。你隔几天才看，墙钟会拉长，写代码的工作量不变。

法律约束不变：读思路、重写，不把 C/Java 源码译进工程，不带原版素材。所以下面没有「把 Brogue 搬进 Unity」这一项，只有按那个规模重写一款小游戏。

### 9.0 范围对照

12 批的状态只用：已完成、下一件、未做、不做。序号是开工顺序，做完不改号。源码是竖线分隔的表，预览才画出网格。做完一个，先改这一行的「状态」和「实际接上」，再改第 9.0.1 节里这一批每一条的状态，然后在下面写「成品已经接上」。改范围时改「砍到」。9.1 到 9.13 只写这一项怎么接上。165 条原工程各自的顺序和状态在第 9.0.1 节。

| 序号 | 项 | 状态 | 原作 | 砍到 | 实际接上 |
| --- | --- | --- | --- | --- | --- |
| 1 | 四个轮子 | 已完成 | 三个游戏各自一份死局、洗牌、落点、队列 | 抽到 `my-game-libra`，局面仍留在各游戏 | `Base/Core/Play/`，三个游戏改为调用 |
| 2 | 连连看 | 已完成 | Whatajong：整份连连看 | 约 50 个有解牌面 | 50 个，4×4 到 6×7，横屏，`LianLianKan/` |
| 3 | 小地牢 | 已完成 | Brogue：一整本互动物 | 程序地牢，8 种怪，15 件物品，8～12 层 | 十层，8 种怪，15 件物品，横屏，`LittleRogue/` |
| 4 | 弹幕 | 已完成 | Taisei：完整弹幕和回放 | 竖屏，5 关 3 个 Boss，擦弹和残机，不做回放 | 五关，三个 Boss，竖屏，`DanMu/` |
| 5 | 蹬墙 | 已完成 | 成熟 2D 平台 40～80 关 | 一个机制，80 关 | 蹬墙，八十关，竖屏，`WallKick/` |
| 6 | 守塔 | 已完成 | Mindustry：多图工厂 | 8 张图，10 种建筑，每张 20 波 | 8 张图，10 种建筑，每张 20 波，`ShouTa/` |
| 7 | 推杆 | 已完成 | Open Golf：整套高尔夫 | 18 洞 | 十八洞，一洞最多 8 杆，`Putt/` |
| 8 | 台球 | 已完成 | Pooltool：3D 球桌 | 能打完的 8 球 | 俯视八球，横屏，`Pool/` |
| 9 | 竞速 | 已完成 | Dust Racing 2D：关卡编辑器和多条赛道；代码 GPL | 俯视 8 条赛道 | 8 条，三圈，四车，横屏；代码未译；图 CC BY-SA，`Race/` |
| 10 | 等距经营 | 已完成 | OpenTTD、OpenRCT2、Julius、Cytopia：多场景，经济和居民 AI | 不砍：十二张图，生产链、就业、贸易、住房升级 | 十二张图，十六种建筑，横屏，可缩放，`Town/` |
| 11 | 回合制策略 | 已完成 | fheroes2、Wesnoth、Unciv：战役和完整 AI | 小地图遭遇战，简单 AI | 八张图，横屏，简单 AI，`ZaoYu/` |
| 12 | C 档 | 不做 | RTS、开放世界、3D 第三人称、3D 竞速、复古 FPS | 不收成小游戏 | — |

### 9.0.1 165 条开工顺序和状态（2026-12-10）

165 条按上面 12 批排成顺序 1–165。一批只落成一款，同一批的状态相同。进行中没有。第 4 到 11 批已经做完。第 12 批不做。没有下一件。

总入口原有三款（看谁先上车、挑战消除、公交大堵车）和四个轮子本身不在这 165 条里，都已完成。附录 A 另有 9 条外部清单，只是索引，不进顺序。OpenGOAL、Super Mario 64、Portal64 从原类别拆到第 12 批末尾。

| 状态 | 条数 | 顺序 |
| --- | --- | --- |
| 已完成 | 54 | 1–54 |
| 未完成 | 0 | — |
| 不做 | 111 | 55–165 |
| 进行中 | 0 | — |

#### 第 1 批 四个轮子 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 1 | BlockOut II | Puzzle | 已完成 | 网格落点，在四个轮子里 |

#### 第 2 批 连连看 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 2 | Whatajong | Puzzle | 已完成 | `LianLianKan/` |

#### 第 3 批 小地牢 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 3 | Brogue CE | Roguelikes | 已完成 | `LittleRogue/` |
| 4 | Shattered Pixel Dungeon | Roguelikes | 已完成 | 同批，不另开 |
| 5 | Dungeon Crawl Stone Soup | Roguelikes | 已完成 | 同批，不另开 |
| 6 | Cataclysm: Dark Days Ahead | Roguelikes | 已完成 | 同批，不另开 |
| 7 | NetHack | Roguelikes | 已完成 | 同批，不另开 |
| 8 | Meritous | Roguelikes | 已完成 | 同批，不另开 |
| 9 | OpenNefia | Roguelikes | 已完成 | 同批，不另开 |

#### 第 4 批 弹幕 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 10 | Taisei Project | Shoot 'em up | 已完成 | `DanMu/` |
| 11 | Hypersomnia | Action | 已完成 | 同批，不另开 |
| 12 | SDL Sopwith | Shoot 'em up | 已完成 | 同批，不另开 |

#### 第 5 批 蹬墙 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 13 | VVVVVV | Platformers | 已完成 | `WallKick/` |
| 14 | Rigel Engine | Platformers | 已完成 | 同批，不另开 |
| 15 | DDraceNetwork | Platformers | 已完成 | 同批，不另开 |
| 16 | Commander-Genius | Platformers | 已完成 | 同批，不另开 |
| 17 | Commander Keen in Keen Dreams | Platformers | 已完成 | 同批，不另开 |
| 18 | Omnispeak | Platformers | 已完成 | 同批，不另开 |
| 19 | Jumpy | Platformers | 已完成 | 同批，不另开 |
| 20 | Punchy | Platformers | 已完成 | 同批，不另开 |
| 21 | Frogatto & Friends | Platformers | 已完成 | 同批，不另开 |
| 22 | Sonic Robo Blast 2 | Platformers | 已完成 | 同批，不另开 |

#### 第 6 批 守塔 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 23 | Server Survival | Tower Defence | 已完成 | `ShouTa/` |
| 24 | Mindustry | RTS | 已完成 | 同批，不另开 |

#### 第 7 批 推杆 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 25 | Open Golf | Sport | 已完成 | `Putt/` |

#### 第 8 批 台球 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 26 | Pooltool | Sport | 已完成 | `Pool/` |

#### 第 9 批 竞速 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 27 | Dust Racing 2D | Racing | 已完成 | `Race/` |
| 28 | Trigger Rally | Racing | 已完成 | 同批，不另开 |

#### 第 10 批 等距经营 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 29 | OpenTTD | Business and Tycoon | 已完成 | `Town/` |
| 30 | OpenRCT2 | Business and Tycoon | 已完成 | 同批，不另开 |
| 31 | Julius | City-Building | 已完成 | 同批，不另开 |
| 32 | Cytopia | City-Building | 已完成 | 同批，不另开 |
| 33 | IsoCity | City-Building | 已完成 | 同批，不另开 |
| 34 | CorsixTH | Business and Tycoon | 已完成 | 同批，不另开 |
| 35 | Hurry Curry! | Business and Tycoon | 已完成 | 同批，不另开 |
| 36 | OpenLoco | Business and Tycoon | 已完成 | 同批，不另开 |
| 37 | Akhenaten | City-Building | 已完成 | 同批，不另开 |
| 38 | Citybound | City-Building | 已完成 | 同批，不另开 |
| 39 | Egregoria | City-Building | 已完成 | 同批，不另开 |
| 40 | micropolisJS | City-Building | 已完成 | 同批，不另开 |
| 41 | Unknown Horizons | City-Building | 已完成 | 同批，不另开 |

#### 第 11 批 回合制策略 · 已完成

| 顺序 | 项目 | 类别 | 状态 | 落成 |
| --- | --- | --- | --- | --- |
| 42 | fheroes2 | Turn-Based | 已完成 | `ZaoYu/` |
| 43 | The Battle for Wesnoth | Turn-Based | 已完成 | 同批，不另开 |
| 44 | Unciv | Turn-Based | 已完成 | 同批，不另开 |
| 45 | Ancient Beast | Turn-Based | 已完成 | 同批，不另开 |
| 46 | Athena Crisis | Turn-Based | 已完成 | 同批，不另开 |
| 47 | C-evo | Turn-Based | 已完成 | 同批，不另开 |
| 48 | FreeCol | Turn-Based | 已完成 | 同批，不另开 |
| 49 | Freeciv | Turn-Based | 已完成 | 同批，不另开 |
| 50 | FreeOrion | Turn-Based | 已完成 | 同批，不另开 |
| 51 | Hnefatafl | Turn-Based | 已完成 | 同批，不另开 |
| 52 | OpenPanzer | Turn-Based | 已完成 | 同批，不另开 |
| 53 | OpenXcom | Turn-Based | 已完成 | 同批，不另开 |
| 54 | VCMI | Turn-Based | 已完成 | 同批，不另开 |

#### 第 12 批 C 档与计划外 · 不做

即时战略（Mindustry 已归第 6 批）：

| 顺序 | 项目 | 类别 | 状态 |
| --- | --- | --- | --- |
| 55 | 0 A.D. | RTS | 不做 |
| 56 | BAR | RTS | 不做 |
| 57 | Dune II The Maker | RTS | 不做 |
| 58 | Freeserf.net | RTS | 不做 |
| 59 | KeeperFX | RTS | 不做 |
| 60 | OpenAge | RTS | 不做 |
| 61 | OpenHV | RTS | 不做 |
| 62 | OpenRA | RTS | 不做 |
| 63 | Permafrost Engine | RTS | 不做 |
| 64 | Standard Of Iron | RTS | 不做 |
| 65 | Warzone 2100 | RTS | 不做 |
| 66 | Widelands | RTS | 不做 |
| 67 | Zero-K | RTS | 不做 |
| 68 | OpenBW | RTS | 不做 |
| 69 | Strategus | RTS | 不做 |
| 70 | War1gus | RTS | 不做 |
| 71 | Wargus | RTS | 不做 |
| 72 | Wyrmsun | RTS | 不做 |
| 73 | Stargus | RTS | 不做 |
| 74 | Warsmash Mod Engine | RTS | 不做 |
| 75 | C&C Remastered Collection | RTS | 不做 |
| 76 | Generals / Zero Hour | RTS | 不做 |
| 77 | Red Alert | RTS | 不做 |
| 78 | Tiberian Dawn | RTS | 不做 |

角色扮演：

| 顺序 | 项目 | 类别 | 状态 |
| --- | --- | --- | --- |
| 79 | Ambermoon.net | RPG | 不做 |
| 80 | Daggerfall Unity | RPG | 不做 |
| 81 | Exult | RPG | 不做 |
| 82 | Fallout Community Edition | RPG | 不做 |
| 83 | Fallout 2 Community Edition | RPG | 不做 |
| 84 | GemRB | RPG | 不做 |
| 85 | Kandria | RPG | 不做 |
| 86 | Naev | RPG | 不做 |
| 87 | Oolite | RPG | 不做 |
| 88 | OpenEnroth | RPG | 不做 |
| 89 | OpenMW | RPG | 不做 |
| 90 | OpenNox | RPG | 不做 |
| 91 | reone | RPG | 不做 |
| 92 | Severed Chains | RPG | 不做 |
| 93 | Space Station 14 | RPG | 不做 |
| 94 | Ultima VII: Revisited | RPG | 不做 |
| 95 | Veloren | RPG | 不做 |
| 96 | Abyss Engine | RPG | 不做 |
| 97 | DevilutionX | RPG | 不做 |
| 98 | Freeablo | RPG | 不做 |
| 99 | Open Diablo II | RPG | 不做 |
| 100 | OpenKO | RPG | 不做 |
| 101 | OpenKore | RPG | 不做 |

第三人称：

| 顺序 | 项目 | 类别 | 状态 |
| --- | --- | --- | --- |
| 102 | C&C Renegade | Third-Person | 不做 |
| 103 | CroftEngine | Third-Person | 不做 |
| 104 | Lugaru | Third-Person | 不做 |
| 105 | OpenLara | Third-Person | 不做 |
| 106 | OpenRW | Third-Person | 不做 |
| 107 | Overgrowth | Third-Person | 不做 |
| 108 | RE3 | Third-Person | 不做 |
| 109 | Tomb Engine | Third-Person | 不做 |

三维竞速（俯视两条已归第 9 批）：

| 顺序 | 项目 | 类别 | 状态 |
| --- | --- | --- | --- |
| 110 | ManiaDrive | Racing | 不做 |
| 111 | Rigs of Rods | Racing | 不做 |
| 112 | RVGL | Racing | 不做 |
| 113 | Speed Dreams | Racing | 不做 |
| 114 | Stunt Rally | Racing | 不做 |
| 115 | SuperTuxKart | Racing | 不做 |
| 116 | TORCS | Racing | 不做 |
| 117 | VDrift | Racing | 不做 |
| 118 | Yorg | Racing | 不做 |
| 119 | wipEout | Racing | 不做 |

沙盒、第一人称、冒险，以及拆出的反编译：

| 顺序 | 项目 | 类别 | 状态 |
| --- | --- | --- | --- |
| 120 | Minosoft | Sandbox | 不做 |
| 121 | .kkrieger | First-Person | 不做 |
| 122 | Anarch | First-Person | 不做 |
| 123 | AssaultCube | First-Person | 不做 |
| 124 | Cube 2: Sauerbraten | First-Person | 不做 |
| 125 | Descent 3 | First-Person | 不做 |
| 126 | Liblast | First-Person | 不做 |
| 127 | Red Eclipse | First-Person | 不做 |
| 128 | Surreal Engine | First-Person | 不做 |
| 129 | The Dark Mod | First-Person | 不做 |
| 130 | Xonotic | First-Person | 不做 |
| 131 | AvP Forever | First-Person | 不做 |
| 132 | avpmp | First-Person | 不做 |
| 133 | NakedAVP | First-Person | 不做 |
| 134 | Duke Nukem 3D | First-Person | 不做 |
| 135 | Shadow Warrior | First-Person | 不做 |
| 136 | BuildGDX | First-Person | 不做 |
| 137 | EDuke32 | First-Person | 不做 |
| 138 | JFDuke3D | First-Person | 不做 |
| 139 | JFShadowWarrior | First-Person | 不做 |
| 140 | NBlood | First-Person | 不做 |
| 141 | NuBuildGDX | First-Person | 不做 |
| 142 | Raze | First-Person | 不做 |
| 143 | Doom | First-Person | 不做 |
| 144 | DOOM64-RE | First-Person | 不做 |
| 145 | Doom 3 BFG | First-Person | 不做 |
| 146 | Quake | First-Person | 不做 |
| 147 | Quake II | First-Person | 不做 |
| 148 | Quake III Arena | First-Person | 不做 |
| 149 | Wolfenstein 3D | First-Person | 不做 |
| 150 | CatacombGL | First-Person | 不做 |
| 151 | Chocolate Doom | First-Person | 不做 |
| 152 | ZDoom / UZDoom | First-Person | 不做 |
| 153 | Chocolate Quake | First-Person | 不做 |
| 154 | FTEQW | First-Person | 不做 |
| 155 | ECWolf | First-Person | 不做 |
| 156 | Wolf4SDL | First-Person | 不做 |
| 157 | Dead Ascend | Adventure | 不做 |
| 158 | Endless Sky | Adventure | 不做 |
| 159 | Pioneer | Adventure | 不做 |
| 160 | ScummVM | Adventure | 不做 |
| 161 | The Legend of Zelda: Twilight Princess | Adventure | 不做 |
| 162 | Zelda 3 | Adventure | 不做 |
| 163 | OpenGOAL | Platformers | 不做 |
| 164 | Super Mario 64 | Platformers | 不做 |
| 165 | Portal64 | Puzzle | 不做 |

合计 165。已完成 54 条，未完成 0 条，不做 111 条，进行中 0 条。

### 9.1 完成线对齐本仓库，不是商店包

和 BusJam、挑战消除同一档，才叫成品：

- `Scripts/Common` 纯逻辑，`Scripts/Client` 用 uGUI，`Scripts/Editor` 能批量验证；
- 有主页、完整一局、胜负、本地存档，并挂进总入口；
- 画面用运行时生成的图（BusJam 的圆角、色块、箭头这一档），不备原版切图；
- 关卡要么生成后验证有解，要么写到下面写明的数量；
- `uloop compile-check` 为 0 error。

「可玩」是这条线的约四分之一：一个循环能打完，手感只过一轮。挑战消除那种对照原版一张张切图，不在这张表里；新游戏没有素材来源，硬要插画再另加一轮，不并进代码周期。

### 9.2 重估

| 项 | 一个人（原文） | 可玩 | 成品 | 仍然慢在哪 |
|---|---|---|---|---|
| 四个轮子进 `my-game-libra`（死局、洗牌、网格落点、队列状态机），并接回现有三个游戏 | 未单列，排在开新游戏之前 | 1~2 天（只抽出，带验证） | 3~5 天（三个游戏都改完并回归） | 三套现有规则语义不一样，接回去要逐个对关 |
| 解谜，Whatajong 式连连看，约 50 个有解牌面，含洗牌 | 1~2 个月 | 2~3 天 | 1~1.5 周 | 点选手感、难度曲线 |
| 2D 回合制 Roguelike，小体量：程序地牢、视野、8 种怪、15 件物品、约 8~12 层、死亡重开 | 3~6 个月 | 1 周 | 3~4 周 | 数值和「下一层还想不想玩」；不做 Brogue 那一本互动物 |
| 2D 弹幕，竖屏，5 关 3 个 Boss，擦弹和残机，不做回放 | 2~4 个月 | 4~6 天 | 2~3 周 | 弹幕密了之后只能人眼看读不读得清 |
| 2D 平台，一个机制撑住，80 关 | 3~4 个月（按 40~80 关） | 1 周 | 2~3 周 | 关要人玩才知道是不是好关 |
| 塔防，8 张图、10 种建筑、每张 20 波 | 3~6 个月 | 1 周 | 2 周 | 伤害和经济数值 |
| 迷你高尔夫，18 洞 | 含在台球 2~3 个月里 | 4~6 天 | 1.5~2 周 | 洞型好不好玩 |
| 台球，能打完的 8 球 | 2~3 个月 | 1 周 | 2~3 周 | 库边、摩擦、旋转，手感不跟代码量走 |
| 俯视竞速，8 条赛道 | 3~5 个月 | 1 周 | 2~3 周 | 车的加速和碰撞手感 |
| 等距经营，十二张图，生产链、就业、贸易、住房升级 | 6~12 个月 | 已接上 | 已接上 | 居民先上班再去市场。不是 OpenTTD 移植 |
| 回合制策略，小地图遭遇战，简单 AI | 6~12 个月 | 1.5~2 周 | 4~6 周 | AI 不平推，要连打几局 |

C 档不改建议。寻路、编队、一局遭遇我可以在 2~4 周做出能跑的切片，做完仍是空场景，玩家预期也不是小游戏合集。周期变短不构成开工理由。

### 9.3 顺序

人手日历里，弹幕（2~4 个月）短于 Roguelike（3~6 个月），是因为关卡和 Boss 得一个人磨。代理实现时内容改由生成器和数据表填，这段差距消失。

成品墙钟变成：解谜 1~1.5 周，弹幕 2~3 周，小体量 Roguelike 3~4 周。只追最短成品，弹幕快于 Roguelike。仍把 Roguelike 排在弹幕前面，是同样几周换来的重复可玩性更高，和第 8 节的优先级一致。

开工顺序和每一项砍到哪，以第 9.0 节的序号为准。165 条各自的状态在第 9.0.1 节。第 4 到 11 号已经做完。第 12 号 C 档不做。

### 9.4 连连看

成品已经接上（2026-12-08）：`Assets/Games/LianLianKan/`。横屏。主页、本地存档、50 个有解牌面，难度从 4×4 收到 6×7。`uloop compile-check` 为 0 error。编辑器菜单 `LianLianKan/验证全部关卡` 检查每一关都能摆开。

### 9.5 小地牢

成品已经接上（2026-12-08）：`Assets/Games/LittleRogue/`。横屏。十层程序地牢，视野，8 种怪，15 件物品，死亡重开，主页和本地存档，总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `LittleRogue/验证地牢` 确认 8 个种子都能从第一层走到第十层。

### 9.6 蹬墙

成品已经接上（2026-12-10）：`Assets/Games/WallKick/`。竖屏，唯一多出来的跳法是蹬墙。八十关，这是原先「成熟 2D 平台 40～80 关」的上限。前四十关从平地收到蹬墙，后四十关换起点和井的位置，仍是台阶、缺口、刺和井道。掉落和刺只重开这一关。主页关卡列表可以滑动，本地存档、总入口有按钮。已经打完最后一关的存档，关卡变多后会打开新的下一关。`uloop compile-check` 为 0 error。编辑器菜单 `WallKick/验证全部关卡` 用和局内同一套跳跃，确认八十关都能到终点。

### 9.7 守塔

成品已经接上（2026-12-10）：`Assets/Games/ShouTa/`。八张图，十种建筑，每张二十波。蛇形、宽折、窄廊、竖折、内折、台阶、螺旋、急弯。守住一张再开下一张。漏怪扣生命，生命归零这局结束。主页、本地存档、总入口有按钮。已经守住过旧的一张图的存档会打开第二张。`uloop compile-check` 为 0 error。编辑器菜单 `ShouTa/验证全部波次` 用和局内同一套出怪和攻击，确认八张图的预定布局都能守住，并且一座不盖会失守。

### 9.8 推杆

成品已经接上（2026-12-08）：`Assets/Games/Putt/`。俯视十八洞。往后拉、松手，球往反方向滚，碰边会弹，太快会越过洞口。一洞最多 8 杆，第八杆没进就收杆记 8，整轮不会卡在一洞上。主页、本地记分卡、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `Putt/验证全部球洞` 用和局内同一拍，确认十八洞都有一杆能进。

### 9.9 台球

成品已经接上（2026-12-09）：`Assets/Games/Pool/`。横屏。俯视八球，你和对方轮流打。开球后先进哪一组，那一组就归你，清完再打黑 8。犯规对方自由球。黑 8 提前落袋，或打黑 8 时白球一起落袋，这一局就输。往后拉、松手击球，按下的点偏离球心会带侧旋或跟进。主页、本地胜负、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `Pool/验证一局能打完` 用和局内同一拍，确认摩擦、碰库、侧旋、胜负，以及摆好的一局能分出胜负。

### 9.10 竞速

成品已经接上（2026-12-09）：`Assets/Games/Race/`。横屏。俯视三圈，你和三辆车一起跑。按住左右转向，松手就是油门，按住刹车减速。冲出赛道会被拉回来并减速，车和车会分开。跑完三圈记名次和最好成绩，并开放下一条。一百秒没跑完算超时，不记成绩，也不开放下一条。中途回主页不记。八条赛道：椭圆、长环、弯月、圆角、发卡、方环、五边、大圈。主页、本地成绩、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `Race/验证全部赛道` 用和局内同一拍，确认加速、出界、碰车，以及八条赛道都能跑完。

Dust Racing 2D 的代码是 GPLv3，没有翻译它的代码。图是 CC BY-SA 3.0，草地、沥青和四辆车已裁进 `Assets/Games/Race/Resources/Race`，署名在 `ThirdParty/NOTICE.txt`。赛道仍是原来的折线。按钮和起跑线没有对应的图，仍是色块。

### 9.11 等距经营

成品已经接上（2026-12-11）：`Assets/Games/Town/`。横屏。十二张图：平原、河岸、林地、丘陵、旱地、河谷、港湾、大镇、工镇、学镇、商埠、都城。十六种建筑：道路、住房、农田、水井、市场、作坊、园子、粮仓、货栈、伐木、泥场、码头、医馆、祠堂、学堂、戏台。

人每个月先走到岗位，再走到市场。田和井沿路把粮水送进市场或粮仓，不用人守。作坊、伐木、泥场、货栈、码头、医馆、祠堂、学堂、戏台要有人上班才运转。作坊挨着林子直接出货，否则消耗货栈里的木或泥。码头把货装船，计入出口。住房从棚升到屋、宅、院：有货升屋，挨着园子或开着的戏台升宅，医馆、祠堂、学堂都有人上班才升院。吃不饱会降级，棚户再挨就搬走。过关看的是这个月一开始就住在镇上的人，不是月底刚搬进来的。

河岸和河谷要修桥。林地和河谷要作坊把住房升到屋。港湾和商埠要码头出口。大镇和学镇、都城、工镇人一多，不盖粮仓就装不下。工镇的作坊不挨林子，要伐木和货栈。学镇和都城要住房升到院。守住一张再开下一张。主页、本地存档、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `Town/验证全部图` 用和局内同一套收支，确认十二张图的预定盖法都能守住。什么都不盖会失败。拆掉这张图靠的桥、作坊、园子、粮仓、码头、伐木、货栈或文教会失败。

OpenTTD、OpenRCT2 是 GPL，Julius 要自备原版数据，Cytopia 仓库的 `license.txt` 是 GPLv3，图不拿，代码也不翻译。这一批仍是这一款《经营》，不是把那四个工程各自搬进来。IsoCity 是 MIT。住房、农田、水井、市场、作坊、园子、水面和林子用了它的图，裁进 `Assets/Games/Town/Resources/Town`，署名在 `ThirdParty/NOTICE.txt`。粮仓原来的仓库图上有 SimCity 字样，已换成即梦生成的木仓。路、草地、石头、沙地、泉眼没有原图，用的是即梦生成的菱形。货栈、伐木、泥场、码头、医馆、祠堂、学堂、戏台没有能用的原图，格子是色块。IsoCity、Cytopia 都能滚轮缩放并拖动地图，这一版同样可以，双指也行。

### 9.12 回合制策略

成品已经接上（2026-12-10）：`Assets/Games/ZaoYu/`。横屏。八张小图：平原、林地、高地、渡口、侧翼、夺旗、突围、坚守。五种兵：枪、弓、骑、步、法。枪克骑，骑冲两格有冲锋，弓在丘上打得更远，林挡住远程。你和对方轮流，一支兵一回合走一次再打一下。对方会看克制和地形，骑不去贴枪，血少会退。平原和夺旗要占住旗并撑过对方的回合，突围走到出口，坚守守到第 5 回合，其余四张在回合上限前消灭对方。赢过一张再开下一张。主页、本地存档、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `ZaoYu/验证全部图` 用和局内同一套走法，确认八张图稳妥都能过，干站会输，除渡口外只往前冲会输。骑对着枪和残血的步时，稳妥去打那支步，平推去撞枪。

fheroes2、Wesnoth 是 GPL，还要自备原版数据。Unciv 的图不能当素材。没有翻译那些代码。地块和兵是运行时生成的色块。

### 9.13 弹幕

成品已经接上（2026-12-10）：`Assets/Games/DanMu/`。竖屏。五关：前哨、夹道、守门、回环、终局。守门是门将，终局里先打扇将再打环将，一共三个 Boss。拖动左右移动，自动射击。判定比机身小，擦过加分，挨打掉残机，残机归零这一关失手。过一关再开下一关，残机带着走。中途回主页，继续时从这一关开头再打。主页、本地存档、总入口有按钮。`uloop compile-check` 为 0 error。编辑器菜单 `DanMu/验证全部关` 用和局内同一拍，确认五关贴着弹列都能过而且擦得到弹，站在出生点不动会输，五关能连着打完。

Taisei 的角色和弹幕图是东方同人美术，不拿。Hypersomnia 是 AGPL，不复制图，也不翻译代码。自机、敌人和弹是运行时生成的色块。

### 9.14 斗地主

成品已经接上（2026-12-12）：`Assets/Games/DouDiZhu/`。不在 165 条里，所以不改第 9.0 节那张已完成的对照表。横屏。经典三人斗地主：叫分 1 到 3，叫 3 分立刻当地主；三家都不叫就重发，连续三次没人叫，座位 0 以 1 分当地主。牌型有单张、对子、三张、三带一、三带一对、顺子、连对、飞机、四带两单、四带两对、炸弹、王炸。春天、反春天，打出的炸弹和王炸翻倍。单机是你和两个电脑，主页记胜负和累计分。局域网由房主开房，同一 Wi-Fi 下输入 IP 加入，端口 29100。房主判定，手牌只发给本人。空位由电脑补上。有人掉线，这一座改由电脑打完这一局。房主掉线则本局结束。叫分 15 秒、出牌 20 秒，倒计时贴在当前这一家旁边，不写进顶上的提示。超时由房主代打最小的一张或不出。叫分和出牌时可以开托管，开了就按电脑那套代打，先出时还有小牌就不先出 2 和王，取消后回到自己打。轮到电脑也走这只钟，至少想两秒再动，不会一到手就出。牌面用战舰工程里那副 54 张牌，扣着的牌用那里的牌背。左右两家按剩余张数在名字底下把牌背横过来竖着排，不亮牌面。左右两家这一轮打出的牌单张竖着，从左往右横着排，间距保持 28。自己打出的牌横着排。不出放在这一家旁边，两家都不要之后收掉。一局结束在牌桌中间结算：你赢了或你输了，三家各写胜负和这一局的分，再来一局在这块面板上。出牌、叫分、炸弹、飞机、顺子、连对、春天和胜负用那里的音效。牌桌是一张俯视的青毡椭圆桌。图读不到就退回绿毡。按住牌划过旁边的牌，松手后从划过的牌里挑最长的顺子、连对或飞机带对；连对的对数不少于顺子张数才用连对，有飞机带对就优先。划过的牌里没有这三种时，跟牌改挑最小的一手能压住的。轮到别人时也可以点选手牌。提示找不到能压住的牌就直接不出。点不出时，已经抬起的牌落回原位。主页可以点一张头像，牌桌、房间和结算里三家名字旁边都有头像。局域网名单带着头像编号，撞了就换一张空着的。`uloop compile-check` 为 0 error。编辑器菜单 `DouDiZhu/验证一局` 用和局内同一套出牌，确认牌型、滑牌、春天、三次不叫、三十个种子都能打完且分数相抵，公开包能在本机连上。

### 9.15 大众麻将

成品已经接上（2026-12-12）：`Assets/Games/MaJiang/`。不在 165 条里，所以不改第 9.0 节那张已完成的对照表。横屏。大众麻将：136 张，无花，四人逆时针。吃只吃上家，碰和明杠不限来源，暗杠和补杠从墙尾补。多家同时要时胡先于碰和明杠，再先于吃，同一档截胡。牌型是四面子一对将、七对、十三幺。过胡过碰要过手。番相加，清混字、七对各档、大小三元、大小四喜只留高的，十三幺只再加自摸。点炮放炮者付，自摸另三家付。杠当时结，流局不退。谁胡谁庄，流局连庄。单机是你和三家电脑。电脑能胡就胡，听牌不拆，暗杠不破坏听牌才杠，先打孤张字牌，不看别人的手牌。打完可以再来一局。累计胜负在一局结束时写入，中途返回不留半局。局域网由房主开房，同一 Wi-Fi 下输入 IP 加入，端口 29136。房主判定，暗牌只发给本人，公开步才广播。空位由电脑补上。开打后不再入座。有人掉线，停 8 秒后摸牌就打、应答就过；用原来的名字重连，快照分包拼回去要和房主一致。房主掉线则房间结束。牌面用 FluffyStuff `riichi-mahjong-tiles` 的 Regular 图，CC0，花色垫在象牙色牌底上。牌桌底是一张生成的绿毡，没有牌、没有字，读不到就退回绿底。没摸的牌用牌背排成四面墙，每边十七墩上下两张，张数跟牌墙剩下的一样，发牌时跟着已经发出的张数变短。左右两家的手牌侧放，打出的牌也侧放，两列竖着排。河牌和文字按钮比原来大一倍半。发牌、吃碰、胡牌和按钮用 Kenney 的 CC0 短音效。出牌和杠的落牌声用 Kenney Impact Sounds 的轻木击。报出的牌名，以及吃、碰、杠、听、胡、自摸、流局，都是即梦 Seed TTS 3.0「天津小哥」生成的，末尾的「AI生成」已剪掉，没有从别的麻将里拷人声。单机轮到谁，倒计时就在谁旁边：你是十秒出牌，到点替你打；三家电脑用同一只钟。没牌可要的过牌马上收掉，倒计时不跟着各家跳；要出牌或真有吃碰时，钟停在这一家，逆时针交给下一家，至少想两秒再动，并报出打出的牌。某张图或一段声音读不到就跳过。不从连连看借。主页可以点一张头像，牌桌、房间和结算里四家名字旁边都有头像。局域网名单带着头像编号，撞了就换一张空着的。总入口有按钮。编译为 0 error。编辑器菜单 `MaJiang/验证牌墙`、`MaJiang/验证吃碰杠`、`MaJiang/验证内核`、`MaJiang/验证电脑`、`MaJiang/验证联网` 用和局内同一套规则，确认发牌、吃碰杠、胡牌番种和二十个种子都能打完且分数相抵，客人跟下来的局面和房主一致。

### 9.16 玩不过你啊

成品已经接上（2026-12-19）：`Assets/Games/WanBuGuo/`。不在 165 条里，所以不改第 9.0 节那张已完成的对照表。竖屏。点一条箭头，头前方一直空到棋盘边、黑洞、管道或传送门，这条就离开。挡住就扣一滴血。还没通过的关，生命和时限按关卡表乘 3；已经通过的关重玩仍用原表。长按看方向，提示和辅助线可以直接用。木桩要移走对应数量的箭头才消失。管道和传送门一直留在盘上。画面用干净色线和原作箭头头，转弯处不另加点，黑洞漩涡、水管和传送门框，箭头离开时沿折线滑出，挡住时红闪并弹回。局内时间底、缩放条、道具底用原作图。结算用原作结算底、奖杯、星星和撒花。底部滑条可缩放，放大后拖动棋盘。缓存和远程包里能读到的棋盘是 1216 关：主线第 1 到 5 关，以及 LevelConfigs7、8、9。LevelConfigs 到 LevelConfigs6 共 1795 关没有下到，选关里不出现。图和声音来自本机微信缓存，版权仍归原作者，只作本地复刻。商店、广告、分享、侧边栏、排行、兑换码、问卷、登录、体力、皮肤商店没有做。总入口有按钮。编译用 Unity 2022.3.62f3，0 error。编辑器菜单 `WanBuGuo/验证全部关卡` 用和局内同一套离开规则检查这些关。

### 9.17 捞火锅啊

成品已经接上（2026-12-29）：`Assets/Games/LaoHuoGuo/`。不在 165 条里，所以不改第 9.0 节那张已完成的对照表。竖屏。点盘子上的一份食材。对得上当前亮着的订单，就进锅。对不上就进底下的空位。空位里如果有当前订单要的食材，会自动进锅。订单全部完成就过关。空位满了，这一关失败。开局五个空位，可以再开两个。道具有解锁空位、清空空位、重新随机、完成订单，每关各一次。原作缓存里的 LevelData、FoodData 等表仍是加密文本，这一版没有解开。现在能玩 60 关，按读到的订单、盘子、空位规则排出。食材图、灶上的小锅、红汤白汤、锅盖、圆盘和长盘、订单牌、暂存小盘、关卡条、道具、主页底、开始按钮、对局底和能读到的音效都用缓存里的原图原声。字体用原作 hotpot-round-hand-v19。图和声音来自本机微信缓存，版权仍归原作者，只作本地复刻。商店、广告、分享、排行榜、游戏圈、登录、体力没有做。总入口有按钮。编译用 Unity 2022.3.62f3，0 error。编辑器菜单 `LaoHuoGuo/验证全部关卡` 用和局内同一套点菜规则检查这些关。

165 条的顺序和状态在第 9.0.1 节。第 4 到 11 批都接上了。第 12 批不做。

---

# 附录 A：全量工程地址索引（17 类 165 条 + 9 条外部清单）

> 格式：`- **项目名** — 源码地址`。地址取自清单 README，均为各项目官方仓库。每条的开工顺序和状态在第 9.0.1 节。

## Action（1）

- **Hypersomnia** — https://github.com/TeamHypersomnia/Hypersomnia

## Adventure（6）

- **Dead Ascend** — https://github.com/larpon/DeadAscend
- **Endless Sky** — https://github.com/endless-sky/endless-sky
- **Pioneer** — https://github.com/pioneerspacesim/pioneer
- **ScummVM** — https://github.com/scummvm/scummvm
- **The Legend of Zelda: Twilight Princess（反编译）** — https://github.com/zeldaret/tp
- **Zelda 3（反编译）** — https://github.com/snesrev/zelda3

## Business and Tycoon（5）

- **CorsixTH**（主题医院重制） — https://github.com/CorsixTH/CorsixTH
- **Hurry Curry!** — https://codeberg.org/hurrycurry/hurrycurry
- **OpenLoco** — https://github.com/OpenLoco/OpenLoco
- **OpenRCT2** — https://github.com/OpenRCT2/OpenRCT2
- **OpenTTD** — https://github.com/OpenTTD/OpenTTD

## City-Building（8）

- **Akhenaten** — https://github.com/dalerank/Akhenaten
- **Citybound** — https://github.com/citybound/citybound
- **Cytopia** — https://github.com/CytopiaTeam/Cytopia
- **Egregoria** — https://github.com/Uriopass/Egregoria
- **IsoCity** — https://github.com/amilich/isometric-city
- **Julius**（凯撒大帝 3 重制） — https://github.com/bvschaik/julius
- **micropolisJS** — https://github.com/graememcc/micropolisJS
- **Unknown Horizons** — https://github.com/unknown-horizons/unknown-horizons ／FIFE 引擎 https://github.com/fifengine/fifengine ／Godot 移植 https://github.com/unknown-horizons/godot-port

## First-Person（36）

**主条目**
- **.kkrieger** — https://github.com/farbrausch/fr_public/tree/master/werkkzeug3_kkrieger
- **Anarch** — https://gitlab.com/drummyfish/anarch
- **AssaultCube** — https://github.com/assaultcube/AC ／CUBE 引擎 https://github.com/bsegovia/cube
- **Cube 2: Sauerbraten** — https://sourceforge.net/projects/sauerbraten
- **Descent 3** — https://github.com/kevinbentley/Descent3
- **Liblast** — https://codeberg.org/liblast/liblast
- **Red Eclipse** — https://github.com/redeclipse/base
- **Surreal Engine**（UT 引擎重实现） — https://github.com/dpjudas/SurrealEngine
- **The Dark Mod** — https://svn.thedarkmod.com/publicsvn/darkmod_src/trunk
- **Xonotic** — https://gitlab.com/xonotic/xonotic

**Aliens Versus Predator 源码移植**
- **AvP Forever** — https://github.com/dreamer/avp-forever
- **avpmp** — https://github.com/mbait/avpmp
- **NakedAVP** — https://github.com/atsb/NakedAVP

**Build 引擎系**
- **Duke Nukem 3D** — https://github.com/videogamepreservation/dukenukem3d
- **Shadow Warrior** — https://github.com/Azarien/shadow-warrior
- **BuildGDX** — https://github.com/vogonsorg/BuildGDX
- **EDuke32** — https://voidpoint.io/terminx/eduke32
- **JFDuke3D** — https://github.com/jonof/jfduke3d
- **JFShadowWarrior** — https://www.jonof.id.au/jfsw
- **NBlood** — https://github.com/NBlood/NBlood
- **NuBuildGDX** — https://github.com/atsb/NuBuildGDX
- **Raze** — https://github.com/ZDoom/Raze

**id Software 官方源码**
- **Doom** — https://github.com/id-Software/DOOM
- **DOOM64-RE** — https://github.com/Erick194/DOOM64-RE
- **Doom 3 BFG** — https://github.com/id-Software/DOOM-3-BFG
- **Quake** — https://github.com/id-Software/Quake
- **Quake II** — https://github.com/id-Software/Quake-2
- **Quake III Arena** — https://github.com/id-Software/Quake-III-Arena
- **Wolfenstein 3D** — https://github.com/id-Software/wolf3d

**id 系源码移植**
- **CatacombGL** — https://github.com/ArnoAnsems/CatacombGL
- **Chocolate Doom** — https://github.com/chocolate-doom/chocolate-doom
- **ZDoom / UZDoom** — https://github.com/UZDoom/UZDoom
- **Chocolate Quake** — https://github.com/Henrique194/chocolate-quake
- **FTEQW** — https://github.com/fte-team/fteqw
- **ECWolf** — https://bitbucket.org/ecwolf/ecwolf
- **Wolf4SDL** — https://github.com/lazd/wolf4sdl

## Platformers（12）

- **Commander-Genius** — https://gitlab.com/Dringgstein/Commander-Genius
- **Commander Keen in Keen Dreams** — https://github.com/keendreams/keen
- **Omnispeak** — https://github.com/sulix/omnispeak
- **DDraceNetwork** — https://github.com/ddnet/ddnet
- **Jumpy** — https://github.com/fishfolk/jumpy
- **Punchy** — https://github.com/fishfolk/punchy
- **Frogatto & Friends** — https://github.com/frogatto/frogatto
- **OpenGOAL**（Jak & Daxter 移植） — https://github.com/water111/jak-project
- **Rigel Engine**（Duke Nukem II 重制） — https://github.com/lethal-guitar/RigelEngine
- **Sonic Robo Blast 2** — https://git.do.srb2.org/STJr/SRB2
- **Super Mario 64（反编译）** — https://github.com/n64decomp/sm64
- **VVVVVV** — https://github.com/TerryCavanagh/VVVVVV

## Puzzle（3）

- **BlockOut II** — https://sourceforge.net/projects/blockout/files/blockout/BlockOut%202.5
- **Portal64** — https://github.com/mwpenny/portal64-still-alive
- **Whatajong** — https://github.com/masylum/whatajong

## Racing（12）

- **Dust Racing 2D** — https://github.com/juzzlin/DustRacing2D
- **ManiaDrive** — http://maniadrive.raydium.org/index.php?downloads=yes
- **Rigs of Rods** — https://github.com/RigsOfRods/rigs-of-rods
- **RVGL**（Re-Volt 移植） — https://gitlab.com/re-volt
- **Speed Dreams** — https://forge.a-lec.org/xavi/speed-dreams-code
- **Stunt Rally** — https://github.com/stuntrally/stuntrally3
- **SuperTuxKart** — https://github.com/supertuxkart/stk-code
- **TORCS** — https://sourceforge.net/projects/torcs
- **Trigger Rally** — https://sourceforge.net/projects/trigger-rally
- **VDrift** — https://github.com/VDrift/vdrift
- **Yorg** — https://github.com/cflavio/yorg
- **wipEout（重写）** — https://github.com/phoboslab/wipeout-rewrite

## Real-Time strategies（25）

**主条目**
- **0 A.D.** — https://gitea.wildfiregames.com/0ad/0ad
- **BAR（Beyond All Reason）** — https://github.com/beyond-all-reason/Beyond-All-Reason ／Spring 引擎 https://github.com/spring/spring
- **Dune II The Maker** — https://github.com/stefanhendriks/Dune-II---The-Maker
- **Freeserf.net** — https://github.com/Pyrdacor/freeserf.net
- **KeeperFX**（地下城守护者） — https://github.com/dkfans/keeperfx
- **Mindustry** — https://github.com/Anuken/Mindustry
- **OpenAge** — https://github.com/SFTtech/openage
- **OpenHV** — https://github.com/OpenHV/OpenHV
- **OpenRA**（红警） — https://github.com/OpenRA/OpenRA
- **Permafrost Engine** — https://github.com/eduard-permyakov/permafrost-engine
- **Standard Of Iron** — https://github.com/djeada/Standard-of-Iron
- **Warzone 2100** — https://github.com/Warzone2100/warzone2100
- **Widelands** — https://github.com/widelands/widelands
- **Zero-K** — https://github.com/ZeroK-RTS/Zero-K

**暴雪系重实现**
- **OpenBW** — https://github.com/OpenBW/openbw
- **Strategus** — https://github.com/Wargus/stratagus
- **War1gus** — https://github.com/Wargus/war1gus
- **Wargus** — https://github.com/Wargus/wargus
- **Wyrmsun** — https://github.com/Andrettin/Wyrmsun
- **Stargus** — https://github.com/Wargus/stargus
- **Warsmash Mod Engine** — https://github.com/Retera/WarsmashModEngine

**Westwood / EA 官方源码**
- **C&C Remastered Collection** — https://github.com/electronicarts/CnC_Remastered_Collection
- **Generals / Zero Hour** — https://github.com/electronicarts/CnC_Generals_Zero_Hour
- **Red Alert** — https://github.com/electronicarts/CnC_Red_Alert
- **Tiberian Dawn** — https://github.com/electronicarts/CnC_Tiberian_Dawn

## Roguelikes（7）

- **Brogue CE** — https://github.com/tmewett/BrogueCE
- **Cataclysm: Dark Days Ahead** — https://github.com/CleverRaven/Cataclysm-DDA
- **Dungeon Crawl Stone Soup** — https://github.com/crawl/crawl
- **NetHack** — https://github.com/NetHack/NetHack
- **Meritous** — https://github.com/Patashu/Meritous
- **OpenNefia**（Elona 引擎重实现） — https://github.com/OpenNefia/OpenNefia
- **Shattered Pixel Dungeon** — https://github.com/00-Evan/shattered-pixel-dungeon

## Role-Playing（23）

**主条目**
- **Ambermoon.net** — https://github.com/Pyrdacor/Ambermoon.net
- **Daggerfall Unity**（**唯一 Unity 工程**） — https://github.com/Interkarma/daggerfall-unity
- **Exult**（创世纪 7） — https://github.com/exult/exult
- **Fallout Community Edition** — https://github.com/alexbatalov/fallout1-ce
- **Fallout 2 Community Edition** — https://github.com/alexbatalov/fallout2-ce
- **GemRB**（博德之门引擎） — https://gemrb.org
- **Kandria** — https://codeberg.org/shirakumo/kandria
- **Naev** — https://codeberg.org/naev/naev
- **Oolite** — https://github.com/OoliteProject/oolite
- **OpenEnroth**（魔法门 6-8） — https://github.com/OpenEnroth/OpenEnroth
- **OpenMW**（上古卷轴 3） — https://github.com/OpenMW/openmw
- **OpenNox** — https://github.com/noxworld-dev/opennox
- **reone**（星战 KOTOR） — https://github.com/seedhartha/reone
- **Severed Chains**（龙骑士传说反编译） — https://github.com/Legend-of-Dragoon-Modding/Severed-Chains
- **Space Station 14** — https://github.com/space-wizards/space-station-14
- **Ultima VII: Revisited** — https://github.com/ViridianGames/U7Revisited
- **Veloren** — https://github.com/veloren/veloren

**暗黑破坏神系**
- **Abyss Engine** — https://github.com/AbyssEngine/AbyssEngine
- **DevilutionX**（暗黑 1） — https://github.com/diasurgical/devilutionX
- **Freeablo** — https://github.com/wheybags/freeablo
- **Open Diablo II** — https://github.com/OpenDiablo2/OpenDiablo2

**MMORPG**
- **OpenKO**（骑士 Online） — https://github.com/Open-KO/KnightOnline
- **OpenKore**（仙境传说助手） — https://github.com/OpenKore/openkore

## Sandbox（1）

- **Minosoft**（Minecraft 客户端） — https://github.com/bixilon/minosoft

## Shoot 'em up（2）

- **SDL Sopwith** — https://github.com/fragglet/sdl-sopwith
- **Taisei Project** — https://github.com/taisei-project/taisei

## Sport（2）

- **Open Golf** — https://github.com/mgerdes/Open-Golf
- **Pooltool** — https://github.com/ekiefl/pooltool

## Third-Person（8）

- **C&C Renegade** — https://github.com/electronicarts/CnC_Renegade
- **CroftEngine**（古墓丽影 1） — https://github.com/stohrendorf/CroftEngine
- **Lugaru** — https://github.com/WolfireGames/lugaru
- **OpenLara** — https://github.com/XProger/OpenLara
- **OpenRW**（GTA III） — https://github.com/rwengine/openrw
- **Overgrowth** — https://github.com/WolfireGames/overgrowth
- **RE3**（GTA III / VC 反编译） — https://github.com/VideogameSources/gta3-decomp-alt
- **Tomb Engine** — https://github.com/TombEngine/TombEngine

## Tower Defence（1）

- **Server Survival** — https://github.com/pshenok/server-survival

## Turn-Based strategies（13）

- **Ancient Beast** — https://github.com/FreezingMoon/AncientBeast
- **Athena Crisis** — https://github.com/nkzw-tech/athena-crisis
- **C-evo** — http://c-evo.org/files/files.php
- **fheroes2**（英雄无敌 2） — https://github.com/ihhub/fheroes2
- **FreeCol** — https://github.com/FreeCol/freecol
- **Freeciv** — https://github.com/freeciv/freeciv
- **FreeOrion** — https://github.com/freeorion/freeorion
- **Hnefatafl** — https://github.com/dcampbell24/hnefatafl
- **OpenPanzer**（Panzer General II） — https://github.com/nicupavel/openpanzer
- **OpenXcom**（X-COM） — https://github.com/OpenXcom/OpenXcom
- **The Battle for Wesnoth** — https://github.com/wesnoth/wesnoth
- **Unciv**（文明 5 重制） — https://github.com/yairm210/Unciv
- **VCMI**（英雄无敌 3） — https://github.com/vcmi/vcmi

## Other lists（9）

- **Awesome Game Remakes** — https://github.com/radek-sprta/awesome-game-remakes
- **Awesome Open Source Games** — https://github.com/michelpereira/awesome-open-source-games
- **Games on GitHub** — https://github.com/leereilly/games
- **Libre Game Wiki** — https://libregamewiki.org
- **FOSS 引擎替代项目清单** — https://forum.openmw.org/viewtopic.php?p=57882
- **List of Open Source Games** — https://trilarion.github.io/opensourcegames
- **Mac Source Ports** — https://www.macsourceports.com
- **Open Source Game Clones** — https://osgameclones.com
- **Wikipedia: List of open-source video games** — https://en.wikipedia.org/wiki/List_of_open-source_video_games

---

# 附录 B：本机开发环境备忘

```
Unity       F:\ProgramFiles\Editor             2022.3.62f3
模块        Android、iOS、Windows Standalone   （缺 WebGL、Linux、macOS、UWP）
工程        F:\Myself\Projects\see_who_pulls_faster
CPU         i9-12900KF 16C/24T（8P+8E）        WMI 基频 3.2GHz，规格睿频至 5.2GHz
内存        48 GB（3×16GB DDR5-4800 @4000）
GPU         RTX 3070 8GB，PCIe 4.0 x16         驱动 610.60（2026-06-09）
显示        3840×2160                          OrayIddDriver 仍在，远程桌面下测性能会失真
C 盘剩余    47.4 GB / 200 GB                   ← 不要放 Library
D 盘剩余    466 GB / 752 GB
E 盘剩余    1671 GB / 1863 GB
F 盘剩余    731 GB / 932 GB                    ← 工程、Library、GI Cache 放这
```

**注意**：`.md` 文件放在 `Assets/` 下会被 Unity 当 `TextAsset` 导入（体积很小，不影响构建）。若不想进包，可将其移出 `Assets/` 或用 `.bytes` 之外的处理；当前放在 `Assets/Games/` 仅作文档用途，无需额外操作。

