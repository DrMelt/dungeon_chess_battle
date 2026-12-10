# 引擎端

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Main["主工程<br>DungeonChessBattle/Engine/Game"]
    Contracts["展示契约<br>DungeonChessBattle/Engine/Contracts"]
    Display["展示注册表<br>DungeonChessBattle/Engine/Display/Registry"]
    ModManager["mod 装配<br>DungeonChessBattle/Engine/Modding/Manager"]
    ModContract["mod 契约与入口<br>DungeonChessBattle/Engine/Modding/{Entry,Contracts}"]

    Main --> Contracts
    Main --> Display
    Main --> ModManager
    Main --> ModContract
    Display --> Contracts
    ModManager --> Display
    ModManager --> Contracts
    ModManager --> ModContract
    ModContract --> Display
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 主工程 | `DungeonChessBattle.Game` | [game](game.md) |
| 展示契约 | `DungeonChessBattle.Game.Contracts` | [game-contracts](game-contracts.md) |
| 展示注册表 | `DungeonChessBattle.Game.Display.Registry` | [game-display-registry](game-display-registry.md) |
| mod 装配 | `DungeonChessBattle.Game.Modding.Manager` | [game-mod-manager](game-mod-manager.md) |
| mod 入口 | `DungeonChessBattle.Game.Modding.Entry` | [game-modding-entry](game-modding-entry.md) |
| mod 契约 | `DungeonChessBattle.Game.Modding.Contracts` | [game-modding-contracts](game-modding-contracts.md) |
