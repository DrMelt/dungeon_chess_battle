# 项目结构

```mermaid
flowchart TD
    Engine["引擎端<br>DungeonChessBattle/Engine/{Game,Contracts,Display,Modding}"]
    Client["客户端门面<br>DungeonChessBattle/Client/Client"]
    Session["房间标识<br>DungeonChessBattle/Session/Contracts"]
    Battle["战斗<br>DungeonChessBattle/Battle/{Contracts,Config,Runtime,Logic,Entities,Modding,Client,Server}"]
    Lobby["大厅<br>DungeonChessBattle/Lobby/{Contracts,Protocol,Client,Server}"]
    DataStore["服务端存储<br>DungeonChessBattle/DataStore/{DataStore,Contracts}"]
    Replay["回放<br>DungeonChessBattle/Replay/{Replay,Format,Protocol,Client,Server}"]
    Server["服务端宿主<br>DungeonChessBattle/Server/Host"]

    Engine --> Battle
    Engine --> Client
    Engine --> Session
    Engine --> Lobby
    Engine --> Replay
    Client --> Battle
    Client --> Lobby
    Client --> Session
    Battle --> Session
    Battle --> Replay
    Battle --> DataStore
    Lobby --> Battle
    Lobby --> DataStore
    Lobby --> Session
    DataStore --> Battle
    DataStore --> Lobby
    DataStore --> Session
    Replay --> Battle
    Replay --> DataStore
    Replay --> Session
    Server --> Battle
    Server --> Lobby
    Server --> Replay
    Server --> DataStore
```

| 域 | 文件 |
| --- | --- |
| 引擎端 | [engine](engine/index.md) |
| 客户端门面 | [client](client/index.md) |
| 房间标识 | [session](session/index.md) |
| 战斗 | [battle](battle/index.md) |
| 大厅 | [lobby](lobby/index.md) |
| 服务端存储 | [datastore](datastore/index.md) |
| 回放 | [replay](replay/index.md) |
| 服务端宿主 | [server](server/index.md) |
