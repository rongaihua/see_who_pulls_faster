# BusJam 离线工具

## export-levels.mjs

从网页版 `D:\Work\MyProjects\bus-jam` 导出 36 关到
`Assets/Games/BusJam/Resources/BusJam/Levels/levels.json`。

```bash
# 在 Unity 工程根目录
node Tools/BusJam/export-levels.mjs D:/Work/MyProjects/bus-jam

# 指定输出
node Tools/BusJam/export-levels.mjs D:/Work/MyProjects/bus-jam /tmp/levels.json
```

关卡数据来自网页版 `site/js/levels.js`，每关都由原版求解器验证过可解。
网页版规则/求解器在 `site/js/core.js`，Unity 侧的移植在
`Assets/Games/BusJam/Scripts/Common`。
