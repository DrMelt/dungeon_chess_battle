using System.Collections.Concurrent;
using DungeonChessBattle.Replay.Format;
using DungeonChessBattle.Battle.Server.Contracts;
using DungeonChessBattle.Server.DataStore.Contracts;
using DungeonChessBattle.Session.Contracts;
using Microsoft.Extensions.Logging;
using DungeonChessBattle.Battle.Config.Contracts;
using ErrorOr;

namespace DungeonChessBattle.Battle.Server;

/// <summary>
/// 战斗房间生命周期管理器，协调层。
/// 负责战斗房间服务器的创建、查找、销毁与端口分配，以及空房清理。
/// 战斗房间内实体同步与战斗逻辑由 <see cref="BattleRoomServer"/> 承担；
/// 大厅业务，准备、组队与快照，由 Server.Lobby 的 GameLobby 承担。
/// 大厅级状态数据由 <see cref="IGameStateStore"/> 持有，本类不直接存储业务状态。
/// 经 <see cref="IBattleRoomManager"/> 接口供大厅协调层调用，接口只暴露端口等原语，
/// 不泄漏 BattleRoomServer 实现细节。
/// 线程所有权：房间线程通过 BattleRoomServer.RoomEmpty 事件仅向队列投递 roomId，
/// 由后台清理循环 <see cref="ProcessPendingRoomCleanups"/> 消费执行销毁。
/// </summary>
/// <param name="loggerFactory">日志工厂。</param>
/// <param name="stateStore">大厅级状态存储。</param>
/// <param name="config">战斗侧配置切片，房间端口池起点。</param>
/// <param name="replayStore">回放存储，房间销毁时归档战斗输入回放。</param>
/// <param name="content">内容注册表只读视图，房间副本配置、单位配置与录制回放修订号来源。</param>
public sealed class BattleRoomManager(ILoggerFactory loggerFactory, IGameStateStore stateStore,
    BattleServerConfig config, IReplayStore replayStore,
    IContentRegistryView content) : IBattleRoomManager
{
    private readonly ILogger<BattleRoomManager> _logger = loggerFactory.CreateLogger<BattleRoomManager>();
    private readonly ILoggerFactory _loggerFactory = loggerFactory;
    private readonly IGameStateStore _stateStore = stateStore;
    private readonly BattleServerConfig _config = config;
    private readonly IReplayStore _replayStore = replayStore;
    private readonly IContentRegistryView _content = content;

    /// <summary>房间服务器注册表，线程安全。准备阶段房间不在此表中。</summary>
    private readonly ConcurrentDictionary<RoomId, BattleRoomServer> _roomServers = new();

    /// <summary>
    /// 空房间投递队列：房间线程在无活跃连接且初始化完成后投递 roomId，
    /// 后台清理循环消费并执行移除。保证 _roomServers / 端口池仅在
    /// 清理循环内被修改，线程所有权。
    /// </summary>
    private readonly ConcurrentQueue<RoomId> _pendingEmptyRooms = new();

    // 端口池：从配置的 FirstRoomPort 开始递增分配，大厅端口之后
    private int _nextPort = config.FirstRoomPort;
    private readonly ConcurrentQueue<int> _portPool = new();

    /// <summary>房间首帧初始化的等待上限；超出即按启动失败处理，房间不登记。</summary>
    private static readonly TimeSpan InitializeTimeout = TimeSpan.FromSeconds(10);

    /// <summary>当前所有房间服务器，快照。</summary>
    public ICollection<BattleRoomServer> RoomServers => _roomServers.Values;

    /// <summary>
    /// 从端口池获取或递增分配一个房间端口。仅协调线程调用。
    /// </summary>
    private int AllocatePort()
    {
        if (_portPool.TryDequeue(out int port))
            return port;
        return Interlocked.Increment(ref _nextPort);
    }

    /// <summary>
    /// 回收房间端口到端口池。仅协调线程调用。
    /// </summary>
    private void RecyclePort(int port)
    {
        _portPool.Enqueue(port);
    }

    /// <summary>
    /// 消费空房间投递队列并执行房间移除。由协调线程每轮循环调用。
    /// </summary>
    public void ProcessPendingRoomCleanups()
    {
        while (_pendingEmptyRooms.TryDequeue(out RoomId roomId))
            RemoveRoom(roomId);
    }

    /// <summary>
    /// 房间无活跃连接事件处理：仅入队，由协调线程消费执行移除。
    /// 不做 ContainsKey 预检：事件可能发生在 _roomServers 注册完成前
    /// 初始化完成后、注册前客户端连入又断开，预检会丢弃事件导致
    /// 空房间永久泄漏。RemoveRoom 本身幂等，重复入队无害。
    /// </summary>
    private void OnRoomEmptied(RoomId roomId)
    {
        _pendingEmptyRooms.Enqueue(roomId);

        if (_logger.IsEnabled(LogLevel.Information))
            _logger.LogInformation("Room '{RoomId}' queued for removal (no active connections).", roomId);
    }

    // ─── 战斗房间生命周期 ───

    /// <summary>
    /// 开始战斗：先解析房间副本配置，再创建 BattleRoomServer 并等待其完成首帧初始化。
    /// 副本缺失、初始化超时与初始化失败都以错误返回，失败的房间退订事件、停止并回收端口，不留半启动态。
    /// 初始化，根实体、Logic 房间与单位迁移，全部在房间线程完成；
    /// 本方法仅执行生命周期控制，不触碰 EntityManager。
    /// </summary>
    /// <param name="roomId">房间 ID。</param>
    /// <returns>房间监听端口。</returns>
    public ErrorOr<int> StartRoomBattle(RoomId roomId)
    {
        // 副本配置先解析：房间引用的副本必须在场，缺失即拒绝启动，不把失败带进房间线程。
        // Store 中的副本键由大厅经内容注册表校验后写入，长度必在值对象约束内，查询不会因转换校验抛异常
        string? dungeonKey = _stateStore.GetRoomConfig(roomId)?.DungeonKey;
        if (_content.GetDungeon(dungeonKey) is not { } dungeon)
            return BattleRoomErrors.UnknownDungeon(roomId, dungeonKey);

        int port = AllocatePort();
        var server = new BattleRoomServer(port, roomId, _loggerFactory, _config, _stateStore, _content, dungeon);
        server.Start();

        // 房间全部活跃连接断开后自动销毁，闭合 RoomEmpty 事件链，仅入队
        server.RoomEmpty += OnRoomEmptied;

        // 等待首帧初始化完成，保证客户端连入时根实体已就绪。
        // 超时与初始化失败都同步清理，否则会留下没有实体的空房间与泄漏的端口
        if (!server.WaitUntilInitialized(InitializeTimeout))
        {
            DiscardRoom(server, port);
            return BattleRoomErrors.InitializeTimeout(roomId, (int)InitializeTimeout.TotalSeconds);
        }

        var initialized = server.InitializeResult;
        if (initialized.IsError)
        {
            DiscardRoom(server, port);
            return BattleRoomErrors.InitializeFailed(roomId, initialized.FirstError.Description);
        }

        _roomServers[roomId] = server;

        if (_logger.IsEnabled(LogLevel.Information))
            _logger.LogInformation("Room '{RoomId}' battle started on port {Port}",
                roomId, port);

        return port;
    }

    /// <summary>
    /// 丢弃未登记的房间服务器：退订空房事件、停止房间线程，线程停稳才回收端口。
    /// 线程未停时端口仍被它使用，回收会让下一个房间与它争用。仅协调线程调用。
    /// </summary>
    private void DiscardRoom(BattleRoomServer server, int port)
    {
        server.RoomEmpty -= OnRoomEmptied;
        if (!server.Stop())
        {
            if (_logger.IsEnabled(LogLevel.Warning))
                _logger.LogWarning("Room '{RoomId}' 线程未在期限内停止，端口 {Port} 不回收", server.RoomId, port);
            return;
        }

        RecyclePort(port);
    }

    /// <summary>
    /// 获取房间服务器，仅战斗中的房间有此数据。
    /// </summary>
    public BattleRoomServer? GetRoomServer(RoomId roomId)
    {
        _roomServers.TryGetValue(roomId, out var server);
        return server;
    }

    /// <summary>查询战斗中房间的监听端口；非战斗中的房间返回 false。</summary>
    public bool TryGetRoomPort(RoomId roomId, out int port)
    {
        var server = GetRoomServer(roomId);
        port = server?.Port ?? 0;
        return server != null;
    }

    /// <summary>重连登记玩家到房间：仅房间既有同名会话才允许，返回是否成功。</summary>
    public bool RegisterPlayer(RoomId roomId, string playerId, string playerName)
        => GetRoomServer(roomId)?.RegisterPlayer(playerId, playerName) ?? false;

    /// <summary>归档一次回放到存储：容器字节流与参与者记录主键。元数据由归档自身携带，本层不另存摘要。</summary>
    private void ArchiveReplay(ReplayRecording recording)
    {
        var participants = new List<string>(recording.Meta.Players.Count);
        foreach (var player in recording.Meta.Players)
            participants.Add(_stateStore.ResolvePlayerRecordId(player.PlayerName));
        _replayStore.Add(recording.Meta.RoomId, ReplayArchive.Encode(recording), participants);
    }

    /// <summary>
    /// 停止房间服务器并回收端口；房间线程已退出，回放内容稳定，归档供大厅查询与下载。
    /// 线程未在期限内退出即不回收端口也不归档，回放内容仍归它。仅协调线程调用。
    /// </summary>
    private void StopAndArchive(BattleRoomServer server)
    {
        if (!server.Stop())
        {
            if (_logger.IsEnabled(LogLevel.Warning))
                _logger.LogWarning("Room '{RoomId}' 线程未在期限内停止，端口与回放归档跳过", server.RoomId);
            return;
        }

        RecyclePort(server.Port);
        if (server.BuildReplayRecording() is { } recording)
            ArchiveReplay(recording);
    }

    /// <summary>
    /// 移除并停止房间服务器，同时清理 store 中的房间状态。
    /// 由后台清理循环调用，等待初始化成功后房间线程已可安全 Join。
    /// </summary>
    public bool RemoveRoom(RoomId roomId)
    {
        bool removed;
        if (_roomServers.TryRemove(roomId, out var server))
        {
            server.RoomEmpty -= OnRoomEmptied;
            StopAndArchive(server);
            removed = true;
            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Room '{RoomId}' removed on port {Port}", roomId, server.Port);
        }
        else
        {
            removed = false;
        }

        _stateStore.RemoveRoomState(roomId);
        return removed;
    }

    /// <summary>
    /// 停止所有房间服务器并清空大厅状态。
    /// </summary>
    public void StopAll()
    {
        while (!_roomServers.IsEmpty)
        {
            foreach (var (roomId, server) in _roomServers)
            {
                if (_roomServers.TryRemove(roomId, out _))
                {
                    server.RoomEmpty -= OnRoomEmptied;
                    StopAndArchive(server);
                }
            }
        }
        _pendingEmptyRooms.Clear();
        _stateStore.ClearAllState();
    }

    /// <summary>
    /// 输出所有房间的基本信息，用于控制台命令 rooms。
    /// </summary>
    public void ListRooms()
    {
        foreach (var room in _stateStore.ListActiveRooms())
        {
            bool isBattle = _roomServers.ContainsKey(room.RoomId);
            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("  {RoomId}: Phase={Phase}, HasPassword={HasPwd}",
                    room.RoomId, isBattle ? "Battle" : "Prepare", room.HasPassword);
        }
    }
}
