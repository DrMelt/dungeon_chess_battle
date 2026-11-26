# 战斗

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Shared["共用形状<br>DungeonChessBattle/Battle/Shared"]
    Config["内容配置<br>DungeonChessBattle/Battle/Config/{Shared,Registry}"]
    Runtime["运行时对象<br>DungeonChessBattle/Battle/Runtime/Shared"]
    Logic["战斗世界<br>DungeonChessBattle/Battle/Logic"]
    Entities["实体同步<br>DungeonChessBattle/Battle/Entities"]
    ModContract["mod 接口<br>DungeonChessBattle/Battle/Mod/{Interface,Shared}"]
    ModManager["mod 装配<br>DungeonChessBattle/Battle/Mod/Manager"]
    Online["在线战斗客户端<br>DungeonChessBattle/Battle/Client"]
    RoomContract["房间服务接口<br>DungeonChessBattle/Battle/Server/Shared"]
    RoomServer["房间服务器<br>DungeonChessBattle/Battle/Server/Room"]

    Config --> Shared
    Runtime --> Shared
    Runtime --> Config
    Logic --> Shared
    Logic --> Config
    Logic --> Runtime
    Entities --> Shared
    Entities --> Runtime
    ModContract --> Config
    ModManager --> Config
    ModManager --> ModContract
    Online --> Shared
    Online --> Config
    Online --> Runtime
    Online --> Logic
    Online --> Entities
    RoomServer --> Shared
    RoomServer --> Config
    RoomServer --> Runtime
    RoomServer --> Logic
    RoomServer --> Entities
    RoomServer --> RoomContract
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 共用形状 | `DungeonChessBattle.Battle.Shared` | [battle-shared](battle-shared.md) |
| 内容配置 | `DungeonChessBattle.Battle.Config.Shared` | [battle-config-shared](battle-config-shared.md) |
| 内容配置 | `DungeonChessBattle.Battle.Config.Registry` | [battle-config-registry](battle-config-registry.md) |
| 运行时对象 | `DungeonChessBattle.Battle.Runtime.Shared` | [battle-runtime-shared](battle-runtime-shared.md) |
| 战斗世界 | `DungeonChessBattle.Battle.Logic` | [battle-logic](battle-logic.md) |
| 实体同步 | `DungeonChessBattle.Battle.Entities` | [battle-entities](battle-entities.md) |
| mod 接口 | `DungeonChessBattle.Battle.Mod.Interface` | [battle-mod-interface](battle-mod-interface.md) |
| mod 接口 | `DungeonChessBattle.Battle.Mod.Shared` | [battle-mod-shared](battle-mod-shared.md) |
| mod 装配 | `DungeonChessBattle.Battle.Mod.Manager` | [battle-mod-manager](battle-mod-manager.md) |
| 在线战斗客户端 | `DungeonChessBattle.Battle.Client` | [battle-client](battle-client.md) |
| 房间服务接口 | `DungeonChessBattle.Battle.Server.Shared` | [battle-server-shared](battle-server-shared.md) |
| 房间服务器 | `DungeonChessBattle.Battle.Server` | [battle-server](battle-server.md) |