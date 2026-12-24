# Subway Dash Unity

Unity 版的迷你地铁跑酷，核心逻辑全在一个脚本里（`Assets/Scripts/SubwayRunner.cs`，约 170 行），纯基础几何体，零外部资源、零第三方包。

## 运行

1. 用 Unity 6000.6.6f1 打开本项目
2. 打开 `Assets/Scenes/Main.unity`
3. 点 Play

## 操作

| 按键 | 动作 |
| --- | --- |
| ← / → 或 A / D | 左右换道 |
| ↑ / W / 空格 | 跳跃（过橙色矮栏） |
| ↓ / S | 滑行（过青色横杆） |
| 空格 / R | 结束后重开 |

## 规则

- 红色列车只能换道躲开
- 橙色矮栏要跳，青色横杆要滑
- 吃金色金币加分，速度随距离变快
- 最高分存在 `PlayerPrefs`

## 重新生成场景

菜单 `Tools > Build Runner Scene` 会重建 `Assets/Scenes/Main.unity`（也可以命令行 `-executeMethod SetupScene.Build`）。
