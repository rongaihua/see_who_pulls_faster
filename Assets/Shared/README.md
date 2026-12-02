# Shared（跨游戏共用）

放**多个游戏都会用到**的 Unity 侧代码和资源，目前为空，等第二个游戏进来再往里搬。

## 适合放这里

- 通用 UI 组件、弹窗框架、加载页
- 通用 Shader、材质、字体、图集
- 通用编辑器工具（`Shared/Editor`）
- 与具体玩法无关的 Unity 侧工具类

## 不适合放这里

- 纯 C#、不依赖 Unity 的公共逻辑 → 放 `Packages/my-game-libra`
- 只有某一个游戏用的东西 → 放 `Assets/Games/<游戏名>/`
- 游戏专属的 asmdef / 场景 / 资源 → 放各自的游戏目录

## 建议结构

```
Assets/Shared/
  Scripts/
    Runtime/      共用运行时（建议单独 asmdef：MyGame.Shared.Unity）
    Editor/       共用编辑器工具
  Resources/
    Common/       共用 Resources 资源（key 前缀 "Common/..."）
  Art/            共用美术资源
```

新增共用程序集时记得建独立 asmdef，不要让游戏直接往 `Assembly-CSharp` 里塞代码。
