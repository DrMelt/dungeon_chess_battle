# 大厅

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Contracts["契约值类型<br>DungeonChessBattle/Lobby/Contracts"]
    Protocol["协议<br>DungeonChessBattle/Lobby/Protocol"]
    Client["客户端<br>DungeonChessBattle/Lobby/Client"]
    Server["服务器<br>DungeonChessBattle/Lobby/Server"]

    Protocol --> Contracts
    Client --> Protocol
    Server --> Contracts
    Server --> Protocol
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 契约值类型 | `DungeonChessBattle.Lobby.Contracts` | [lobby-contracts](lobby-contracts.md) |
| 协议 | `DungeonChessBattle.Lobby.Protocol` | [lobby-protocol](lobby-protocol.md) |
| 客户端 | `DungeonChessBattle.Lobby.Client` | [lobby-client](lobby-client.md) |
| 服务器 | `DungeonChessBattle.Lobby.Server` | [lobby-server](lobby-server.md) |
