# 看谁先上车（SeeWho）

《看谁先上车》的复刻练习：上面是装满彩球的坑，下面是等发车的巴士，点每列最前面的车，
它会把坑里同色的球吸走，上面的球往下落。完整玩法、进度和技术债见 `Art/README.md`、`Art/PLAN.md`。

## 目录

```
Assets/Games/SeeWho/
  Scenes/
    entry_SeeWho.unity          游戏入口场景（背景 + 标题 + 开始按钮，由编辑器菜单生成）
  Scripts/
    Common/                     seewho_common：纯 C#，不依赖 Unity
      Balls/                    球堆玩法（球盘、发车、吸球、下落、生成器）
      Level/                    第一版排队上车规则（备用玩法）
      LevelPack.cs              关卡二进制包
      Energy.cs / Wallet.cs     体力、金币
    Client/                     seewho_client：Unity 客户端
      Entry/GameEntry.cs        入口，初始化 libra 的 App
      Game/GameView.cs          主界面
      Game/LevelLoader.cs       读关卡包
      Game/UiKit.cs             uGUI 小工具
    Editor/                     seewho_editor：编辑器工具
      EntrySceneBuilder.cs      生成入口场景
      UiPreview.cs              截图预览 + 自动打关自检
  Resources/SeeWho/             Resources.Load 资源（key 统一 "SeeWho/..."）
    Art/                        背景、大巴士、18 色小人、9 张盘面底图
    Fonts/                      阿里妈妈方圆体
    UI/                         圆角九宫格、按钮、车辆部件
    Levels/                     预留目录
  Res/
    Levels.bytes                关卡包（2000 关，不在 Resources 里）
    ui_texture/loading_bg.jpeg  入口页背景
```

## asmdef

| 程序集 | 位置 | 引用 | 说明 |
|---|---|---|---|
| `seewho_common` | `Scripts/Common` | 无 | 纯 C#，`noEngineReferences` |
| `seewho_client` | `Scripts/Client` | `seewho_common`、`MyGame.*`、`Unity.TextMeshPro` | 客户端 |
| `seewho_editor` | `Scripts/Editor` | `seewho_client`、`seewho_common`、`MyGame.*` | 仅 Editor |

## 资源 key

| key | 文件 |
|---|---|
| `SeeWho/Art/bg_level` | `Resources/SeeWho/Art/bg_level.png` |
| `SeeWho/Art/bg_home` | `Resources/SeeWho/Art/bg_home.png` |
| `SeeWho/Art/bus_home` | `Resources/SeeWho/Art/bus_home.png` |
| `SeeWho/Art/pitmap_00` … `pitmap_08` | `Resources/SeeWho/Art/pitmap_XX.png` |
| `SeeWho/Art/People/person_00` … `person_17` | `Resources/SeeWho/Art/People/person_XX.png` |
| `SeeWho/UI/circle` 等 | `Resources/SeeWho/UI/*.png` |
| `SeeWho/Fonts/AlimamaFangYuanTiVF_Thin` | `Resources/SeeWho/Fonts/*.ttf` |

> `Resources` 目录放在游戏目录下不影响 key：Unity 合并所有 `Resources` 目录后按子路径算 key，
> 所以只要保持 `Resources/SeeWho/...` 这个层级，`SeeWho/...` 就不用改。

## 关卡包

- 文件：`Assets/Games/SeeWho/Res/Levels.bytes`（约 2.6 MB，2000 关，id 1001–3000）。
- 读取：`LevelLoader` 先走 libra `ResMgr.LoadResSync<TextAsset>("Assets/Games/SeeWho/Res/Levels.bytes")`；
  没有 `ResMgr` 时（编辑器截图工具）直接读工程文件。
- 重新导出：`python Tools/SeeWho/ArtExtract/export_levels.py <zs_game_config.json> Assets 1001 3000`。

## 编辑器菜单

| 菜单 | 作用 |
|---|---|
| `SeeWho/生成入口场景` | 生成 `Scenes/entry_SeeWho.unity` 并加入 Build Settings |
| `SeeWho/截入口页预览` | 渲染入口页到 `Preview/SeeWho/ui_entry.png` |
| `SeeWho/截界面预览` | 渲染主页/球坑等预览图到 `Preview/SeeWho/` |
| `SeeWho/截选关页预览` | 渲染选关页 |
| `SeeWho/自动打关自检` | 批量打关，验证通关时车位和盘面都清空 |

命令行示例：

```bash
Unity.exe -batchmode -quit -projectPath <工程路径> -executeMethod SeeWho.Editor.UiPreview.PlayTest
```

## 离线工具

```bash
cd Tools/SeeWho/LevelLab
dotnet run -c Release
```

`LevelLab` 直接编译 `Assets/Games/SeeWho/Scripts/Common/**/*.cs`，不依赖 Unity，
覆盖规则、求解器、生成器、球堆玩法、关卡包和体力/金币。
