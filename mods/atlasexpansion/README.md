# 异界天赋树扩展

在常规异界天赋树旁新增一个可展开的环形异界天赋树窗口，助你推进终局进程。扩展节点按异界天赋预设共享你真实的异界天赋点，并可用撤销石正常撤销。

## 主要功能

- **可交互的环形扩展窗口：** 在异界天赋树界面点击 **异界扩展** 按钮（或随时按 `Ctrl+Shift+G`）打开，可平移、缩放、查看完整提示，并就地分配或撤销节点。
- **共享异界天赋点与预设：** 每次分配都会从当前异界天赋预设的天赋点池中扣除，因此在预设 I、II、III 之间切换时，扩展加点方案也会自动切换。
- **完整的熔炉锻造分支：** 在任意联盟中让地图出现 **熔炉锻造**，并可投入多个集群提升熔炉锻造出现几率（最高 100%）、熔炉武器天赋树经验（最高 2 倍）、新揭示节点的品阶、天赋树保底深度，以及额外掉落火岩矿簇与水晶矿簇。
- **惊喜熔炉基石天赋：** 同时启用 **惊喜装备** 时，可解锁 10 点基石天赋，将分阶的惊喜词缀融入新揭示与合成的熔炉天赋树——包括传奇武器与盾牌。

## 注意事项

- **可选 LECE 界面：** 原生环形窗口通过 LECE（`atlasexpansion.Client.dll`）运行；未使用 LECE 时，仍可通过聊天查看并分配所有节点。
- **聊天命令：** 所有聊天命令均列在 Waypoint 的 **命令** 标签页中；游戏内可使用 `/atlasexp`、`/atlasexp list`、`/atlasexp alloc <节点ID>`、`/atlasexp refund <节点ID>`、`/atlasexp reset`。
- **设置：** 可在 Waypoint 的模组面板或 `data/mods/atlasexpansion.json` 中调整 `crucibleBaseSpawnChance`、`excitingKeystoneCost`、`excitingModChancePerNode`、`excitingMaxNodesPerTree` 以及开关快捷键（默认为 `Ctrl+Shift+G`）。
- **面向模组作者（`AtlasExpansionApi`）：** 其他模组可以从中心枢纽 `atlas_core` 向外注册自己的分支，按当前生效预设查询已分配节点（`HasNode`、`StatTotal`），并订阅 `AllocationsChanged`。
- **简体中文版说明：** 本分支是个人简体汉化版。服务端聊天/节点/设置文案与 LECE 客户端界面均已中文化，并依据中文字体的实际字宽与字高调整了控件尺寸；内部 ID、协议、设置键名与数值保持不变。
