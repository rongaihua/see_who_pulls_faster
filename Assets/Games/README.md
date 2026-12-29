# 游戏目录约定

这个 Unity 工程准备放多个小游戏。每个游戏放在 `Assets/Games/<游戏名>/` 下，自成一块；
以后要拆分工程时，把这个目录（连同 `Tools/<游戏名>/`）整体拷走即可。

## 目录结构

```
Assets/
  Games/
    <游戏名>/                 每个游戏一个目录，用英文大驼峰
      Scenes/                 场景（入口场景、关卡场景等）
      Scripts/
        Common/               纯 C#，不依赖 Unity（客户端 / 服务端 / 离线工具共用）
        Client/               Unity 客户端逻辑（界面、表现）
        Editor/               编辑器工具，只在 Editor 平台编译
      Resources/<游戏名>/     运行时 Resources.Load 的资源（图、字体、预制体）
      Res/                    按路径读的二进制 / 大资源（不进 Resources）
      README.md               这个游戏的说明
```

## 约定

1. **游戏文件只放 `Assets/Games/<游戏名>/`**。`Assets` 根下不再放具体游戏的
   `Scenes/`、`Scripts/`、`Resources/`、`Res/`，根目录只留 `Games/`。
2. **每个游戏用自己的 asmdef**，命名用 `<游戏名小写>_common`、`<游戏名小写>_client`、
   `<游戏名小写>_editor`。游戏之间不要互相引用；跨游戏复用的代码和资源放
   `Packages/my-game-libra`。
3. **Resources 的 key 用游戏名做前缀**，例如 `Resources.Load("SeeWho/Art/bg_level")`。
   `Resources` 目录可以放在游戏目录里，Unity 会合并所有 `Resources` 目录，key 仍按
   `Resources` 下面的子路径计算，所以不同游戏各用自己的前缀就不会撞名。
4. **不走 Resources 的二进制 / 大资源放 `Res/`**，代码里写工程全路径，例如
   `Assets/Games/SeeWho/Res/Levels.bytes`。
5. **工具按游戏分目录**：`Tools/<游戏名>/...`。离线工具引用游戏 Common 源码时用相对路径，
   例如 `..\..\..\Assets\Games\SeeWho\Scripts\Common\**\*.cs`。
6. **一个游戏一个入口场景**，文件名是 `entry_<游戏名>.unity`。Build Settings 第 0 个是总入口
   `Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity`，后面再挂各游戏场景。游戏之间仍不互相引用，总入口只按场景名加载。
7. 目录名、asmdef 名、命名空间统一用英文；显示名、注释、文档可以用中文。

## 新增一个游戏

1. 在 `Assets/Games/` 下建 `<游戏名>/`，按上面的结构建 `Scenes`、`Scripts/{Common,Client,Editor}`、
   `Resources/<游戏名>`、`Res`。
2. 复制 `SeeWho` 的 asmdef 骨架，改 `name`、`rootNamespace`、`references`，保证不引用别的游戏。
3. 资源放进 `Resources/<游戏名>/`，代码里用 `<游戏名>/...` 作 key；二进制资源放进 `Res/`。
4. 建入口场景，加入 Build Settings（`File > Build Settings` 或改 `ProjectSettings/EditorBuildSettings.asset`）。
5. 在 `Tools/<游戏名>/` 放这个游戏的离线工具和导表脚本。
6. 在 `Assets/Games/<游戏名>/README.md` 写清楚玩法、场景、资源 key、工具用法。

## 以后拆分工程

1. 新建 Unity 工程，保留 `Packages/my-game-libra`（git submodule）。
2. 把 `Assets/Games/<游戏名>` 拷到新工程同路径。共用部分已经在 `Packages/my-game-libra` 里。
3. 把 `Tools/<游戏名>` 拷过去。
4. Build Settings 只保留这个游戏的场景。
5. 检查 asmdef 引用，去掉其他游戏的程序集和资源。
6. 把 `Art/` 下属于这个游戏的缓存快照、文档按需带走（`Art/` 不随包发布）。

## 现有游戏

| 游戏 | 目录 | 入口场景 | 说明 |
|---|---|---|---|
| 总入口 | `Packages/my-game-libra/Res/Hub` | `Packages/com.rongaihua.my-game-libra/Res/Hub/Scenes/entry.unity` | 启动场景，按钮进入各游戏 |
| 看谁先上车（SeeWho） | `Assets/Games/SeeWho` | `Assets/Games/SeeWho/Scenes/entry_SeeWho.unity` | 见 `SeeWho/README.md` |
| 挑战消除（TiaoZhanXiaoChu） | `Assets/Games/TiaoZhanXiaoChu` | `Assets/Games/TiaoZhanXiaoChu/Scenes/entry_TiaoZhanXiaoChu.unity` | 见 `TiaoZhanXiaoChu/README.md` |
| 公交大堵车（BusJam） | `Assets/Games/BusJam` | `Assets/Games/BusJam/Scenes/entry_BusJam.unity` | 见 `BusJam/README.md` |
| 连连看（LianLianKan） | `Assets/Games/LianLianKan` | `Assets/Games/LianLianKan/Scenes/entry_LianLianKan.unity` | 见 `LianLianKan/README.md` |
| 小地牢（LittleRogue） | `Assets/Games/LittleRogue` | `Assets/Games/LittleRogue/Scenes/entry_LittleRogue.unity` | 见 `LittleRogue/README.md` |
| 蹬墙（WallKick） | `Assets/Games/WallKick` | `Assets/Games/WallKick/Scenes/entry_WallKick.unity` | 见 `WallKick/README.md` |
| 守塔（ShouTa） | `Assets/Games/ShouTa` | `Assets/Games/ShouTa/Scenes/entry_ShouTa.unity` | 见 `ShouTa/README.md` |
| 推杆（Putt） | `Assets/Games/Putt` | `Assets/Games/Putt/Scenes/entry_Putt.unity` | 见 `Putt/README.md` |
| 经营（Town） | `Assets/Games/Town` | `Assets/Games/Town/Scenes/entry_Town.unity` | 见 `Town/README.md` |
| 遭遇（ZaoYu） | `Assets/Games/ZaoYu` | `Assets/Games/ZaoYu/Scenes/entry_ZaoYu.unity` | 见 `ZaoYu/README.md` |
| 弹幕（DanMu） | `Assets/Games/DanMu` | `Assets/Games/DanMu/Scenes/entry_DanMu.unity` | 见 `DanMu/README.md` |
| 斗地主（DouDiZhu） | `Assets/Games/DouDiZhu` | `Assets/Games/DouDiZhu/Scenes/entry_DouDiZhu.unity` | 见 `DouDiZhu/README.md` |
| 大众麻将（MaJiang） | `Assets/Games/MaJiang` | `Assets/Games/MaJiang/Scenes/entry_MaJiang.unity` | 见 `MaJiang/README.md` |
| 玩不过你啊（WanBuGuo） | `Assets/Games/WanBuGuo` | `Assets/Games/WanBuGuo/Scenes/entry_WanBuGuo.unity` | 见 `WanBuGuo/README.md` |
| 捞火锅啊（LaoHuoGuo） | `Assets/Games/LaoHuoGuo` | `Assets/Games/LaoHuoGuo/Scenes/entry_LaoHuoGuo.unity` | 见 `LaoHuoGuo/README.md` |
