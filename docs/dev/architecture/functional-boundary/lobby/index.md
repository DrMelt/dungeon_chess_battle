# 大厅

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Shared["共用值类型<br>DungeonChessBattle/Lobby/Shared"]
    Protocol["协议<br>DungeonChessBattle/Lobby/Protocol"]
    Client["客户端<br>DungeonChessBattle/Lobby/Client"]
    Server["服务器<br>DungeonChessBattle/Lobby/Server"]

    Protocol --> Shared
    Client --> Protocol
    Server --> Shared
    Server --> Protocol
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 共用值类型 | `DungeonChessBattle.Lobby.Shared` | [lobby-shared](lobby-shared.md) |
| 协议 | `DungeonChessBattle.Lobby.Protocol` | [lobby-protocol](lobby-protocol.md) |
| 客户端 | `DungeonChessBattle.Lobby.Client` | [lobby-client](lobby-client.md) |
| 服务器 | `DungeonChessBattle.Lobby.Server` | [lobby-server](lobby-server.md) |
