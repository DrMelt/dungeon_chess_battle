# 战斗

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Contracts["数据契约<br>DungeonChessBattle/Battle/Contracts"]
    Config["内容配置<br>DungeonChessBattle/Battle/Config/{Contracts,Registry}"]
    Runtime["运行时对象<br>DungeonChessBattle/Battle/Runtime"]
    Logic["战斗世界<br>DungeonChessBattle/Battle/Logic"]
    Entities["实体同步<br>DungeonChessBattle/Battle/Entities"]
    ModContract["mod 契约与入口<br>DungeonChessBattle/Battle/Modding/{Entry,Contracts}"]
    ModManager["mod 装配<br>DungeonChessBattle/Battle/Modding/Manager"]
    Online["在线战斗客户端<br>DungeonChessBattle/Battle/Client"]
    RoomContract["房间服务契约<br>DungeonChessBattle/Battle/Server/Contracts"]
    RoomServer["房间服务器<br>DungeonChessBattle/Battle/Server/Room"]

    Config --> Contracts
    Runtime --> Contracts
    Runtime --> Config
    Logic --> Contracts
    Logic --> Config
    Logic --> Runtime
    Entities --> Contracts
    Entities --> Runtime
    ModContract --> Config
    ModManager --> Config
    ModManager --> ModContract
    Online --> Contracts
    Online --> Config
    Online --> Runtime
    Online --> Logic
    Online --> Entities
    RoomServer --> Contracts
    RoomServer --> Config
    RoomServer --> Runtime
    RoomServer --> Logic
    RoomServer --> Entities
    RoomServer --> RoomContract
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 数据契约 | `DungeonChessBattle.Battle.Contracts` | [battle-contracts](battle-contracts.md) |
| 内容配置 | `DungeonChessBattle.Battle.Config.Contracts` | [battle-config-contracts](battle-config-contracts.md) |
| 内容配置 | `DungeonChessBattle.Battle.Config.Registry` | [battle-config-registry](battle-config-registry.md) |
| 运行时对象 | `DungeonChessBattle.Battle.Runtime` | [battle-runtime](battle-runtime.md) |
| 战斗世界 | `DungeonChessBattle.Battle.Logic` | [battle-logic](battle-logic.md) |
| 实体同步 | `DungeonChessBattle.Battle.Entities` | [battle-entities](battle-entities.md) |
| mod 入口 | `DungeonChessBattle.Battle.Modding.Entry` | [battle-modding-entry](battle-modding-entry.md) |
| mod 契约 | `DungeonChessBattle.Battle.Modding.Contracts` | [battle-modding-contracts](battle-modding-contracts.md) |
| mod 装配 | `DungeonChessBattle.Battle.Modding.Manager` | [battle-mod-manager](battle-mod-manager.md) |
| 在线战斗客户端 | `DungeonChessBattle.Battle.Client` | [battle-client](battle-client.md) |
| 房间服务契约 | `DungeonChessBattle.Battle.Server.Contracts` | [battle-server-contracts](battle-server-contracts.md) |
| 房间服务器 | `DungeonChessBattle.Battle.Server` | [battle-server](battle-server.md) |