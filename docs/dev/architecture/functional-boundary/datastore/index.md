# 服务端存储

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Store["存储实现<br>DungeonChessBattle/DataStore/DataStore"]
    StoreContracts["存储契约<br>DungeonChessBattle/DataStore/Contracts"]

    Store --> StoreContracts
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 存储契约 | `DungeonChessBattle.Server.DataStore.Contracts` | [server-datastore-contracts](server-datastore-contracts.md) |
| 存储实现 | `DungeonChessBattle.Server.DataStore` | [server-datastore](server-datastore.md) |
