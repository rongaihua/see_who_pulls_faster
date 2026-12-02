# 挑战消除 · 资源/关卡提取说明

## 输入

微信小游戏缓存快照（本机在 `F:\Myself\Projects\tiaozhanxiaochu`）：

```
applet/
  packages/wx5ec96ed7ce300187/     # 22 个 wxapkg，V1MMWX 加密
  local/wx5ec96ed7ce300187/        # 存档、配置、layaCache 关卡缓存
```

## 1. 解开 wxapkg

```bash
python unpack_wxapkg.py <packages/wx5ec96ed7ce300187> <输出目录>
```

PC 微信的加密格式：

- 文件头 6 字节 `V1MMWX`；
- `key = PBKDF2-SHA1(password=appid, salt="saltiest", iterations=1000, keyLen=32)`；
- `IV = "the iv: 16 bytes"`；
- 前 1024 字节 AES-256-CBC 解密，**只取前 1023 字节**（第 1024 字节是 PKCS7 填充）；
- 剩余字节逐字节 XOR，key 是 appid 的倒数第 2 个字符（这里是 `8`）。

解出来的包是标准 wxapkg：`0xBE` + 头 + 文件表。注意这套包的文件表在 **偏移 14** 处
（比标准头多 4 字节），文件 offset 是绝对偏移，脚本里两种头都做了兼容。

解出 862 个文件，主要是：

- `packages/ant-level-fallback-01-25/.../levels/*.json`：1–25 关
- `packages/ant-level-fallback-26-50/.../levels/*.json`：26–50 关
- `packages/first-level/resources/ant/levels/level_1-*.json`：第 1 关（30×30）
- `packages/*/resources/**/*.png`：UI、墙框、道具图
- `resources/font/HYYouYuan-*.ttf`：中文圆体

## 2. 挑图 + 生成 2D 用图

```bash
python extract_assets.py <解包后的 22 目录> <工程 Assets 目录>
```

## 2.1 补弹窗/道具/页签图

```bash
python extract_ui.py
```

把主页页签选中态、关卡道具徽章、通关/失败/复活/暂停/商店/签到/图鉴用到的原图，
按语义名拷进 `Resources/Tzxc/Art`，音频拷进 `Resources/Tzxc/Audio`。

输出到 `Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/Art`：

- 直接拷：`logo`、5 个墙框（狮/狐/猫头鹰/鸭/仓鼠）、`land`、`hole`、
  金币/体力/设置/解锁/加速、无人机/洗牌/吸尘器、底部 dock、页签、`太棒了` 等；
- 生成：主背景（米色 + 淡图案）、`btn`（灰度高光按钮，Unity 里染色）、
  `panel`（弹窗底）、`can`（灰度颜料罐，染色）、`ant`（2D 蚂蚁）、`glow`、`dot`；
- 字体：`HYYouYuan.ttf`。

## 3. 恢复调色板

关卡只存颜色索引，调色板要自己恢复：

- fallback 每关配一张 `images/level_N-*.png`，是原作像素画的 5 倍缩略图（正好 `38×5 × 52×5`）；
- 按关卡 JSON 的 `itemColumns[x].items[y].color` 去缩略图对应格子中心采色，
  对同一索引取众数，得到 41 个高频颜色；再补上第 1 关和 100–103 关用到的
  `25/38/46`，48 个索引就齐了。
- 结果存 `palette.json`（`{索引: {rgb, hex}}`），导出关卡包时写进包头。

## 4. 导关卡包

```bash
python export_levels.py <解包后的 22 目录> <local/wx5ec96ed7ce300187> <工程 Assets 目录>
```

会同时写：

- `Assets/Games/TiaoZhanXiaoChu/Res/Levels.bytes`（编辑器走 ResMgr）
- `Assets/Games/TiaoZhanXiaoChu/Resources/Tzxc/Levels.bytes`（构建时兜底）

关卡包里现在 830 关（1–50 离线 + 51 起线上清单），每关都校验“盒子总容量 == 像素总数”。

## 备注

- 原作的 3D 蚂蚁、3D 颜料罐、Spine 弹窗没有复刻，统一换成 2D 图；
- 关卡里的 `hiddens` / `linkeds` 已实现；`ices` / `keys` / `tunnels` 现有 830 关没用到，
  数据里保留 flags 位，后续要加可以直接扩。
