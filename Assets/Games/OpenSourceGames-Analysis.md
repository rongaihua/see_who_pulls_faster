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

| 项目 | 实测值 | 对开发的影响 |
|---|---|---|
| CPU | Intel i7-4790 4C/8T @3.6GHz（2014） | 脚本编译、打 AssetBundle 慢 2~4 倍；2D 项目基本无感 |
| 内存 | 16GB | 编辑器 4~6GB 尚可；开 3D 场景 + Rider + 浏览器会换页 |
| 独显 | AMD R9 370，**2GB** 显存（GCN 1.0） | 2D/UGUI 完全够；3D 低模 1080p 够；HDRP、多光源 URP、实时 GI 不现实 |
| 显卡驱动 | 26.20.12028.2（2019 年） | AMD 已停止 GCN 1.0 新驱动支持，是 Unity 2022.3 唯一的硬风险，建议升到该卡最后一版稳定版 |
| 虚拟显示 | 存在 `OrayIddDriver`（向日葵虚拟显示器） | 远程桌面下 Game 视图掉帧、GPU 占用虚高，测性能会被误导 |
| C 盘 | 剩 28.9GB | **项目与 Library 不要放 C 盘**，中等项目 Library 就 5~10GB |
| D 盘 | 剩 737GB | 本工程在 D 盘，位置正确 |

### 1.2 Unity

| 项目 | 实测值 |
|---|---|
| 编辑器 | `D:\softs\Unity\Editor`（2022.3.62f3） |
| 已装模块 | **Android**、**Windows Standalone** |
| 未装模块 | **WebGL、iOS、Linux、macOS、UWP** |

两个直接后果：

1. 想发网页试玩（itch.io 是最省事的曝光渠道）**必须先补装 WebGL Build Support**，约 1.5GB，D 盘有空间；
2. 移动端只能 Android，iOS 现在做不了。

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
| First-Person | 36 | 低（3D，且本机吃力） | Doom、Quake、Wolfenstein 3D |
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

**周期**：单玩法 1~2 个月出成品版。

### A2. 2D 回合制 Roguelike ⭐ 想要"耐玩"就选它

- [Brogue CE](https://github.com/tmewett/BrogueCE) — C 语言，极简主义，地牢生成/视野/敌人 AI 都短小精悍，是**读得完的完整游戏**。`https://sites.google.com/site/broguegame/`
- [Shattered Pixel Dungeon](https://github.com/00-Evan/shattered-pixel-dungeon) — Java/libGDX，物品表、怪物表、楼层表结构完整，是"数据驱动设计"的范本。`https://shatteredpixel.com`
- [Dungeon Crawl Stone Soup](https://github.com/crawl/crawl) — 体量过大，只用来查特定算法。`https://crawl.develz.org`
- [Cataclysm: DDA](https://github.com/CleverRaven/Cataclysm-DDA) — 同上，需求驱动的巨型项目。

**Unity 落地**：Tilemap + ScriptableObject 数据表 + 一个 Tick 调度器驱动所有 actor。全部 2D，2GB 显存无压力。
**周期**：核心循环 2~3 周，战斗+物品 3~4 周，地图生成 2 周，存档+UI 2 周，内容填充 6~10 周。

### A3. 2D 弹幕 / 俯视射击

- [Taisei Project](https://github.com/taisei-project/taisei) — 东方同人，C+SDL，弹幕发射器、判定圈、回放系统写得极清楚。`https://taisei-project.org`
- [Hypersomnia](https://github.com/TeamHypersomnia/Hypersomnia) — 俯视竞技射击，**只学单机部分**，联机 netcode 是单人项目坟墓。`https://hypersomnia.io`

**Unity 落地**：对象池 + 手写圆形碰撞（别用 MeshCollider 做弹幕）+ 固定步长模拟。
**周期**：核心 3~4 周，关卡/Boss 6~8 周，打磨 4 周。

---

## 5. B 档：能做，但必须先砍到"一个人能填满"的规模

| 品类 | 参考工程（含地址） | 落地要点 | 周期 |
|---|---|---|---|
| 2D 平台跳跃 | [VVVVVV](https://github.com/TerryCavanagh/VVVVVV)（重力翻转一个机制撑起整款游戏）、[Rigel Engine](https://github.com/lethal-guitar/RigelEngine)（2D 引擎结构清晰）、[DDraceNetwork](https://github.com/ddnet/ddnet)（合作平台跳跃+联机） | 代码不难，难在关卡产能：成熟 2D 平台要 40~80 关 | 3~4 个月 |
| 塔防 / 迷你工厂 | [Server Survival](https://github.com/pshenok/server-survival)（Web 塔防，逻辑极干净）、[Mindustry](https://github.com/Anuken/Mindustry)（**单人开发**的活证据，Java/libGDX，2D 网格） | 砍到：一张图、10 种建筑、20 波 | 3~6 个月 |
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
| 3D 竞速 | [SuperTuxKart](https://github.com/supertuxkart/stk-code)、[Speed Dreams](https://forge.a-lec.org/xavi/speed-dreams-code)、[Stunt Rally](https://github.com/stuntrally/stuntrally3) | 载具物理 + 赛道美术 + AI 车手，2GB 显存也扛不住资产规模 |
| 体素沙盒 | [Minosoft](https://github.com/bixilon/minosoft) | Unity 能做，但区块网格化、LOD、内存管理是专业级工程；16GB 内存做大地图易崩 |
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

1. **不要为这份清单开新游戏**。先用它优化现有三个游戏：把「死局检测 / 洗牌 / 网格落点 / 队列状态机」这四个轮子做进 `Packages/my-game-libra`，三个游戏共用。
2. **想加第四款**，优先级：解谜（复用现有工具链，1~2 个月）> Roguelike（内容可生成，3~6 个月）> 弹幕（2~4 个月）。
3. **补装 WebGL Build Support**（约 1.5GB，D 盘有空间），否则以后发网页试玩要返工。
4. **升显卡驱动**到 R9 370 最后一版稳定版（现驱动 2019 年，是 2022.3 唯一硬风险）。
5. **`Library`、`GI Cache`、`Package Cache` 全部指到 D 盘**，C 盘只剩 28.9GB。

---

# 附录 A：全量工程地址索引（17 类 165 条 + 9 条外部清单）

> 格式：`- **项目名** — 源码地址`。地址取自清单 README，均为各项目官方仓库。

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
Unity       D:\softs\Unity\Editor            2022.3.62f3
模块        Android、Windows Standalone      （缺 WebGL、iOS）
工程        D:\Work\SKR\see_who_pulls_faster
CPU         i7-4790 4C/8T                    2014 年
内存        16 GB
GPU         R9 370 2GB（GCN 1.0）            驱动 26.20.12028.2（2019）
C 盘剩余    28.9 GB                          ← 不要放 Library
D 盘剩余    737 GB                           ← 项目、Library、GI Cache 都放这
虚拟显示     OrayIddDriver                    ← 远程桌面下测性能会失真
```

**注意**：`.md` 文件放在 `Assets/` 下会被 Unity 当 `TextAsset` 导入（体积很小，不影响构建）。若不想进包，可将其移出 `Assets/` 或用 `.bytes` 之外的处理；当前放在 `Assets/Games/` 仅作文档用途，无需额外操作。

