# see_who_pulls_faster

Unity 多游戏复刻练习工程（Unity 2022.3 + uGUI）。

## 游戏

| 游戏 | 目录 | 说明 |
|---|---|---|
| 看谁先上车（SeeWho） | `Assets/Games/SeeWho` | 点巴士吸同色球，复刻原作 2000 关。见 `Assets/Games/SeeWho/README.md` |
| 挑战消除（TiaoZhanXiaoChu） | `Assets/Games/TiaoZhanXiaoChu` | 放颜料罐、蚂蚁吃同色像素；830 关。见 `Assets/Games/TiaoZhanXiaoChu/README.md` |
| 公交大堵车（BusJam） | `Assets/Games/BusJam` | 颜色分拣 + 停车场解谜，36 关。见 `Assets/Games/BusJam/README.md` |

## 约定

- 每个游戏一个自包含目录 `Assets/Games/<游戏名>/`，工具放 `Tools/<游戏名>/`，
  以后可以整目录拆成独立工程。详见 `Assets/Games/README.md`。
- 共用代码和资源都在 `Packages/my-game-libra`（git submodule）。总入口、背景音乐、音乐盒在包里的 `Res/Hub`。
- SeeWho 的原作缓存快照和开发文档在 `Art/`（不随包发布）。

## 拉取

```bash
git clone --recursive git@github.com:rongaihua/see_who_pulls_faster.git
```

已经 clone 过、子模块是空的：

```bash
git submodule update --init --recursive
```
