# 回放

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Format["格式定义<br>DungeonChessBattle/Replay/Format"]
    Protocol["协议<br>DungeonChessBattle/Replay/Protocol"]
    Engine["回放引擎<br>DungeonChessBattle/Replay/Replay"]
    Client["回放获取客户端<br>DungeonChessBattle/Replay/Client"]
    Server["回放服务端<br>DungeonChessBattle/Replay/Server"]

    Protocol --> Format
    Engine --> Format
    Client --> Protocol
    Server --> Protocol
    Server --> Format
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 格式定义 | `DungeonChessBattle.Replay.Format` | [replay-format](replay-format.md) |
| 协议 | `DungeonChessBattle.Replay.Protocol` | [replay-protocol](replay-protocol.md) |
| 回放引擎 | `DungeonChessBattle.Replay` | [replay](replay.md) |
| 回放获取客户端 | `DungeonChessBattle.Replay.Client` | [replay-client](replay-client.md) |
| 回放服务端 | `DungeonChessBattle.Replay.Server` | [replay-server](replay-server.md) |