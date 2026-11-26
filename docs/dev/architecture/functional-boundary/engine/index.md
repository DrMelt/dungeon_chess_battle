# 引擎端

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Main["主工程<br>DungeonChessBattle/Engine/Game"]
    Shared["共用展示形状<br>DungeonChessBattle/Engine/Shared"]
    Display["展示注册表<br>DungeonChessBattle/Engine/Display/Registry"]
    ModManager["mod 装配<br>DungeonChessBattle/Engine/Mod/Manager"]
    ModContract["mod 接口<br>DungeonChessBattle/Engine/Mod/{Interface,Shared}"]

    Main --> Shared
    Main --> Display
    Main --> ModManager
    Main --> ModContract
    Display --> Shared
    ModManager --> Display
    ModManager --> Shared
    ModManager --> ModContract
    ModContract --> Display
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 主工程 | `DungeonChessBattle.Game` | [game](game.md) |
| 共用展示形状 | `DungeonChessBattle.Game.Shared` | [game-shared](game-shared.md) |
| 展示注册表 | `DungeonChessBattle.Game.Display.Registry` | [game-display-registry](game-display-registry.md) |
| mod 装配 | `DungeonChessBattle.Game.Mod.Manager` | [game-mod-manager](game-mod-manager.md) |
| mod 接口 | `DungeonChessBattle.Game.Mod.Interface` | [game-mod-interface](game-mod-interface.md) |
| mod 接口 | `DungeonChessBattle.Game.Mod.Shared` | [game-mod-shared](game-mod-shared.md) |
