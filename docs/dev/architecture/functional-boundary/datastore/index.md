# 服务端存储

上层结构见[项目结构](../index.md)。

```mermaid
flowchart TD
    Store["存储实现<br>DungeonChessBattle/DataStore/DataStore"]
    StoreShared["存储抽象<br>DungeonChessBattle/DataStore/Shared"]

    Store --> StoreShared
```

| 子域 | 项目 | 文件 |
| --- | --- | --- |
| 存储抽象 | `DungeonChessBattle.Server.DataStore.Shared` | [server-datastore-shared](server-datastore-shared.md) |
| 存储实现 | `DungeonChessBattle.Server.DataStore` | [server-datastore](server-datastore.md) |
