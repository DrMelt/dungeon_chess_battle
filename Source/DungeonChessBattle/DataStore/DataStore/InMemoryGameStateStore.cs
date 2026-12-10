using System.Collections.Concurrent;
using DungeonChessBattle.Lobby.Contracts;
using DungeonChessBattle.Battle.Contracts.ValueObjects;
using DungeonChessBattle.Server.DataStore.Contracts;
using DungeonChessBattle.Session.Contracts;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Server.DataStore;

/// <summary>
/// 基于进程内 ConcurrentDictionary 的状态存储实现。
/// 收敛大厅级房间状态、玩家状态与准备单位数据的存储逻辑。
/// </summary>
public sealed class InMemoryGameStateStore(ILoggerFactory loggerFactory) : IGameStateStore, IDisposable
{
    private readonly ILogger<InMemoryGameStateStore> _logger = loggerFactory.CreateLogger<InMemoryGameStateStore>();

    /// <summary>房间配置注册表，招募板使用。</summary>
    private readonly ConcurrentDictionary<RoomId, GameRoom> _roomConfigs = new();

    /// <summary>房间密码字典。null 表示无密码房间。</summary>
    private readonly ConcurrentDictionary<RoomId, string?> _roomPasswords = new();

    /// <summary>房主玩家名表：房间 ID 到房主 displayName。</summary>
    private readonly ConcurrentDictionary<RoomId, string> _roomHosts = new();

    /// <summary>玩家准备状态表：房间 ID 到玩家名与是否已准备的映射。</summary>
    private readonly ConcurrentDictionary<RoomId, ConcurrentDictionary<string, bool>> _roomReadyStates = new();

    /// <summary>房间内玩家的连接归属表：connectionId 到房间 ID 与玩家名的映射。</summary>
    private readonly ConcurrentDictionary<string, (RoomId RoomId, string PlayerName)> _peerPlayers = new();

    /// <summary>玩家记录注册表：登入名字到记录主键。名字首次出现时自动登记，回放按记录主键归档与查询。</summary>
    private readonly ConcurrentDictionary<string, string> _playerRecords = new();

    /// <summary>大厅登录会话表：connectionId 到登录名，服务端权威身份，连接断开时清理。</summary>
    private readonly ConcurrentDictionary<string, string> _loginSessions = new();
    // 会话凭证双向登记：凭证 → 玩家名（HTTP 侧解析用），连接 → 凭证（换发与撤销用）
    private readonly ConcurrentDictionary<string, string> _sessionPlayerNames = new();
    private readonly ConcurrentDictionary<string, string> _connectionSessions = new();

    /// <summary>房间内玩家的 playerId 映射表：房间 ID 到玩家名与 playerId 的映射。</summary>
    private readonly ConcurrentDictionary<RoomId, ConcurrentDictionary<string, string>> _roomPlayerIds = new();

    /// <summary>准备阶段单位数据表：房间 ID 到单位配置键、阵营选项键、玩家名与玩家 ID 的列表；阵营由副本配置按选项键解析。</summary>
    private readonly ConcurrentDictionary<RoomId, List<(string UnitConfigKey, string CampOptionKey, string PlayerName, string PlayerId)>> _prepareUnits = new();

    /// <summary>
    /// 房间级锁表：房间ID → 锁对象，串行化同一房间的读改写，保证
    /// List&lt;T&gt; 操作、可变模型字段读改写、peer 归属清理与注册互斥。
    /// 条目不随房间删除而移除，房间数量有限，避免锁对象被回收后
    /// 新旧锁对象错位导致的 ABA 竞态。
    /// </summary>
    private readonly ConcurrentDictionary<RoomId, object> _roomLocks = new();

    /// <summary>获取指定房间的锁对象，常驻，不回收。</summary>
    private object GetRoomLock(RoomId roomId) => _roomLocks.GetOrAdd(roomId, _ => new object());

    /// <summary>
    /// 深拷贝房间配置快照，
    /// 供外部以只读方式消费，避免绕过房间锁修改 Store 内可变对象。
    /// 战斗单位状态由 Logic 层权威持有，不进入 Store 深拷贝。
    /// </summary>
    private static GameRoom CloneRoom(GameRoom source)
    {
        var copy = new GameRoom(source.RoomId)
        {
            DungeonKey = source.DungeonKey,
            Description = source.Description,
            HostName = source.HostName,
            MaxPlayers = source.MaxPlayers,
            CurrentPlayers = source.CurrentPlayers,
            Password = source.Password,
            CreatedAt = source.CreatedAt,
            Status = source.Status,
        };
        return copy;
    }

    // ─── IRoomStateStore ───

    /// <inheritdoc />
    public bool TryRegisterRoom(RoomId roomId, string? password, GameRoom config)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomConfigs.TryAdd(roomId, config))
                return false;

            _roomPasswords[roomId] = password;
            _prepareUnits[roomId] = [];
            _roomReadyStates[roomId] = [];
            _roomPlayerIds[roomId] = [];

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Room '{RoomId}' registered (prepare), HasPassword={HasPwd}",
                    roomId, password != null);
            return true;
        }
    }

    /// <inheritdoc />
    public bool TryRegisterRoomWithHost(RoomId roomId, string? password, GameRoom config,
        string hostName, string hostPlayerId, string hostConnectionId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!TryRegisterRoom(roomId, password, config))
                return false;

            // 单锁内完成房主登记，复用 RegisterRoomPlayer 的同锁内联逻辑，
            // 避免对外再取一次锁时房间可能已被并发移除）
            _roomHosts[roomId] = hostName;
            var states = _roomReadyStates.GetOrAdd(roomId, _ => new ConcurrentDictionary<string, bool>());
            states.TryAdd(hostName, false);
            _peerPlayers[hostConnectionId] = (roomId, hostName);
            if (!string.IsNullOrEmpty(hostPlayerId))
                RegisterRoomPlayerId(roomId, hostName, hostPlayerId);

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Room '{RoomId}' registered with host '{Host}' (atomic)",
                    roomId, hostName);
            return true;
        }
    }

    /// <inheritdoc />
    public bool RoomExists(RoomId roomId) => _roomConfigs.ContainsKey(roomId);

    /// <inheritdoc />
    public GameRoom? GetRoomConfig(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomConfigs.TryGetValue(roomId, out var config))
                return null;
            // 深拷贝：阻止调用方绕过房间锁直接改写 Store 内的可变配置对象
            return CloneRoom(config);
        }
    }

    /// <inheritdoc />
    public bool IsRoomMember(RoomId roomId, string playerId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomPlayerIds.TryGetValue(roomId, out var ids))
                return false;
            return ids.Values.Any(id => id == playerId);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<GameRoom> ListActiveRooms()
    {
        // 跨房间枚举统一不加锁，避免多锁获取顺序造成死锁，
        // 依赖 ConcurrentDictionary 的弱一致性快照语义；字段可能略旧，可接受。
        return [.. _roomConfigs
            .Where(kvp => kvp.Value.Status != RoomStatus.Finished)
            .Select(kvp => CloneRoom(kvp.Value))
            .OrderByDescending(r => r.CreatedAt)];
    }

    /// <inheritdoc />
    public void UpdateRoomStatus(RoomId roomId, RoomStatus status)
    {
        lock (GetRoomLock(roomId))
        {
            if (_roomConfigs.TryGetValue(roomId, out var config))
                config.Status = status;
        }
    }

    /// <inheritdoc />
    public void UpdatePlayerCount(RoomId roomId, int count)
    {
        lock (GetRoomLock(roomId))
        {
            if (_roomConfigs.TryGetValue(roomId, out var config))
                config.CurrentPlayers = count;
        }
    }

    /// <inheritdoc />
    public int IncrementPlayerCount(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (_roomConfigs.TryGetValue(roomId, out var config))
            {
                config.CurrentPlayers++;
                return config.CurrentPlayers;
            }
            return 0;
        }
    }

    /// <inheritdoc />
    public bool ValidateRoomPassword(RoomId roomId, string? password)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomPasswords.TryGetValue(roomId, out var storedPassword))
                return false;
            return storedPassword == null || storedPassword == password;
        }
    }

    /// <inheritdoc />
    public void RemoveRoomState(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            _roomPasswords.TryRemove(roomId, out _);
            _roomConfigs.TryRemove(roomId, out _);
            _prepareUnits.TryRemove(roomId, out _);
            _roomHosts.TryRemove(roomId, out _);
            _roomReadyStates.TryRemove(roomId, out _);
            _roomPlayerIds.TryRemove(roomId, out _);
            // 清理 peerPlayers 中属于该房间的条目，与 RegisterRoomPlayer 互斥
            foreach (var kv in _peerPlayers)
            {
                if (kv.Value.RoomId == roomId)
                    _peerPlayers.TryRemove(kv.Key, out _);
            }
        }
    }

    /// <inheritdoc />
    public void ClearAllState()
    {
        // 仅在服务端停止流程调用，此时后台线程均已 Join，不存在并发写入。
        _roomPasswords.Clear();
        _roomConfigs.Clear();
        _prepareUnits.Clear();
        _roomHosts.Clear();
        _roomReadyStates.Clear();
        _roomPlayerIds.Clear();
        _peerPlayers.Clear();
        _playerRecords.Clear();
        _loginSessions.Clear();
        _sessionPlayerNames.Clear();
        _connectionSessions.Clear();
        // 锁表随状态一并清空
        _roomLocks.Clear();
    }

    /// <summary>
    /// 释放存储，装配层使用 using 管理生命周期时调用。
    /// 与停机流程等价：清空全部状态；调用方应确保后台线程已 Join
    /// GameServer.Stop 与 GameLobby.StopAll 已保证。
    /// </summary>
    public void Dispose() => ClearAllState();

    // ─── IPlayerStateStore ───

    /// <inheritdoc />
    public void SetRoomHost(RoomId roomId, string hostName)
    {
        lock (GetRoomLock(roomId))
        {
            _roomHosts[roomId] = hostName;
            // 将房主登记为房间成员，准备状态默认未准备，房主的准备状态不参与全员判定
            var states = _roomReadyStates.GetOrAdd(roomId, _ => new ConcurrentDictionary<string, bool>());
            states.TryAdd(hostName, false);
        }
    }

    /// <inheritdoc />
    public void RegisterRoomPlayer(RoomId roomId, string playerName, string playerId, string connectionId)
    {
        lock (GetRoomLock(roomId))
        {
            var states = _roomReadyStates.GetOrAdd(roomId, _ => new ConcurrentDictionary<string, bool>());
            states.TryAdd(playerName, false);
            _peerPlayers[connectionId] = (roomId, playerName);
            RegisterRoomPlayerId(roomId, playerName, playerId);
        }
    }

    /// <inheritdoc />
    public void RegisterRoomPlayerId(RoomId roomId, string playerName, string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return;

        lock (GetRoomLock(roomId))
        {
            var ids = _roomPlayerIds.GetOrAdd(roomId, _ => new ConcurrentDictionary<string, string>());
            ids[playerName] = playerId;
        }
    }

    /// <inheritdoc />
    public Dictionary<string, string> GetRoomPlayerIds(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (_roomPlayerIds.TryGetValue(roomId, out var ids))
                return new Dictionary<string, string>(ids);
            return [];
        }
    }

    /// <inheritdoc />
    public bool TrySetPlayerReady(RoomId roomId, string playerName, bool ready)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomReadyStates.TryGetValue(roomId, out var states) || !states.ContainsKey(playerName))
                return false;

            // 房主身份不参与准备判定
            if (_roomHosts.TryGetValue(roomId, out var hostName) && hostName == playerName)
                return false;

            // 未选择角色不能准备
            if (ready && !PlayerHasUnitLocked(roomId, playerName))
                return false;

            states[playerName] = ready;
            return true;
        }
    }

    /// <inheritdoc />
    public bool IsPlayerReady(RoomId roomId, string playerName)
    {
        lock (GetRoomLock(roomId))
        {
            return _roomReadyStates.TryGetValue(roomId, out var states)
                && states.TryGetValue(playerName, out var ready) && ready;
        }
    }

    /// <inheritdoc />
    public bool AreAllPlayersUnitSelected(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomReadyStates.TryGetValue(roomId, out var states) || states.IsEmpty)
                return false;
            if (!_prepareUnits.TryGetValue(roomId, out _))
                return false;

            return states.Keys.All(playerName => PlayerHasUnitLocked(roomId, playerName));
        }
    }

    /// <summary>判断房间锁内玩家是否已选择至少一个准备单位。</summary>
    private bool PlayerHasUnitLocked(RoomId roomId, string playerName)
    {
        if (!_prepareUnits.TryGetValue(roomId, out var units))
            return false;
        return units.Any(u => u.PlayerName == playerName);
    }

    /// <inheritdoc />
    public bool IsAllOthersReady(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_roomReadyStates.TryGetValue(roomId, out var states))
                return false;

            if (_roomHosts.TryGetValue(roomId, out var hostName))
            {
                foreach (var kv in states)
                {
                    if (kv.Key == hostName)
                        continue;
                    if (!kv.Value)
                        return false;
                }
                return true;
            }

            // 无房主记录时退化为全部成员检查
            return states.Values.All(ready => ready);
        }
    }

    /// <inheritdoc />
    public RoomStateSnapshot GetRoomState(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            string hostName = _roomHosts.TryGetValue(roomId, out var host) ? host : "";
            // 副本键原样取出：Store 不认识内容默认值，未选定即空串，解析归大厅侧经内容视图完成
            string dungeonKey = _roomConfigs.TryGetValue(roomId, out var config) ? config.DungeonKey : string.Empty;
            var players = new List<PlayerReadyState>();
            if (_roomReadyStates.TryGetValue(roomId, out var states))
            {
                foreach (var kv in states)
                    players.Add(new PlayerReadyState(kv.Key, kv.Value));
            }
            return new RoomStateSnapshot(hostName, dungeonKey, players);
        }
    }

    /// <inheritdoc />
    public bool IsConnectionRoomHost(string connectionId, RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_peerPlayers.TryGetValue(connectionId, out var entry))
                return false;
            if (entry.RoomId != roomId)
                return false;
            return _roomHosts.TryGetValue(roomId, out var host) && entry.PlayerName == host;
        }
    }

    /// <inheritdoc />
    public bool IsConnectionInRoom(string connectionId, RoomId roomId)
    {
        if (_peerPlayers.TryGetValue(connectionId, out var entry))
            return entry.RoomId == roomId;
        return false;
    }

    /// <inheritdoc />
    public RoomId GetRoomIdForConnection(string connectionId)
    {
        // 单条目 TryGetValue 由 ConcurrentDictionary 保证原子性，
        // 无需房间锁；读到的归属可能略旧，但连接归属仅作身份校验用。
        if (_peerPlayers.TryGetValue(connectionId, out var entry))
            return entry.RoomId;
        return RoomId.None;
    }

    /// <inheritdoc />
    public string? GetPlayerNameForConnection(string connectionId)
    {
        // 单条目 TryGetValue 由 ConcurrentDictionary 保证原子性，
        // 无需房间锁；读到的归属可能略旧，但连接归属仅作身份校验用。
        if (_peerPlayers.TryGetValue(connectionId, out var entry))
            return entry.PlayerName;
        return null;
    }

    /// <inheritdoc />
    public string ResolvePlayerRecordId(string playerName)
    {
        // 单条目 GetOrAdd 原子；名字首次出现自动登记，记录主键与连接无关，进程生命周期内稳定
        return _playerRecords.GetOrAdd(playerName, _ => Guid.NewGuid().ToString("N"));
    }

    /// <inheritdoc />
    public bool TryRegisterLoginSession(string connectionId, string playerName)
    {
        // 登录名是服务端权威身份，非法名字直接拒绝，不做降级，避免身份名与显示名漂移
        if (string.IsNullOrWhiteSpace(playerName) || playerName.Length > PlayerName.MaxLength)
            return false;
        _loginSessions[connectionId] = playerName;
        return true;
    }

    /// <inheritdoc />
    public string? GetLoginPlayerName(string connectionId)
    {
        _loginSessions.TryGetValue(connectionId, out var playerName);
        return playerName;
    }

    /// <inheritdoc />
    public void RemoveLoginSession(string connectionId)
    {
        _loginSessions.TryRemove(connectionId, out _);
        // 凭证随会话作废：连接都没了，HTTP 侧不该还留着身份
        if (_connectionSessions.TryRemove(connectionId, out var token))
            _sessionPlayerNames.TryRemove(token, out _);
    }

    /// <inheritdoc />
    public string? IssueSessionToken(string connectionId)
    {
        if (!_loginSessions.TryGetValue(connectionId, out var playerName))
            return null;

        // 换发即撤销旧凭证：一条连接同时最多一条有效凭证，不留双活身份
        if (_connectionSessions.TryRemove(connectionId, out var stale))
            _sessionPlayerNames.TryRemove(stale, out _);

        string token = Guid.NewGuid().ToString("N");
        _connectionSessions[connectionId] = token;
        _sessionPlayerNames[token] = playerName;
        return token;
    }

    /// <inheritdoc />
    public string? GetSessionPlayerName(string sessionToken)
    {
        if (string.IsNullOrEmpty(sessionToken))
            return null;
        _sessionPlayerNames.TryGetValue(sessionToken, out var playerName);
        return playerName;
    }

    /// <inheritdoc />
    public RoomId RemovePlayerByConnection(string connectionId)
    {
        // 锁外先取房间用于定位锁对象，弱一致性，允许
        if (!_peerPlayers.TryGetValue(connectionId, out var entry))
            return RoomId.None;

        lock (GetRoomLock(entry.RoomId))
        {
            // 锁内重新确认，避免 connectionId 已被并发重新归属到其他房间
            if (!_peerPlayers.TryRemove(connectionId, out var current))
                return RoomId.None;

            RoomId roomId = current.RoomId;
            string leavingName = current.PlayerName;

            // 移除准备状态、playerId 映射与该玩家的准备单位，任何阶段都执行，避免状态残留
            if (_roomReadyStates.TryGetValue(roomId, out var states))
                states.TryRemove(leavingName, out _);
            if (_roomPlayerIds.TryGetValue(roomId, out var ids))
                ids.TryRemove(leavingName, out _);
            if (_prepareUnits.TryGetValue(roomId, out var units))
                units.RemoveAll(u => u.PlayerName == leavingName);

            // 仅准备阶段房间维护人数、房主转让与空房删除；
            // 战斗中房间的生命周期由 BattleRoomManager 全权负责，本方法不触碰。
            if (_roomConfigs.TryGetValue(roomId, out var config) && config.Status == RoomStatus.Waiting)
            {
                config.CurrentPlayers = Math.Max(0, config.CurrentPlayers - 1);

                // 房主退出：转让给剩余玩家，房主表与招募板配置同步更新，保持一致
                if (_roomHosts.TryGetValue(roomId, out var hostName) && hostName == leavingName)
                {
                    string? newHost = states?.Keys.FirstOrDefault(name => name != leavingName);
                    if (newHost != null)
                    {
                        _roomHosts[roomId] = newHost;
                        config.HostName = newHost;
                        if (_logger.IsEnabled(LogLevel.Information))
                            _logger.LogInformation("Host of room '{RoomId}' transferred to '{NewHost}' (old host '{OldHost}' left).",
                                roomId, newHost, leavingName);
                    }
                    else
                    {
                        _roomHosts.TryRemove(roomId, out _);
                    }
                }

                // 最后一人退出：删除房间全部状态
                if (config.CurrentPlayers <= 0)
                {
                    RemoveRoomState(roomId);
                    if (_logger.IsEnabled(LogLevel.Information))
                        _logger.LogInformation("Room '{RoomId}' removed (last player '{Player}' left).",
                            roomId, leavingName);
                    return RoomId.None; // 房间已删除，调用方无需广播
                }
            }

            if (_logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("Player '{Player}' removed from room '{RoomId}' (disconnected)",
                    leavingName, roomId);
            return roomId;
        }
    }

    /// <inheritdoc />
    public bool AddPrepareUnit(RoomId roomId, string unitConfigKey, string campOptionKey, string playerName, string playerId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_prepareUnits.TryGetValue(roomId, out var units))
                return false;

            // 已准备的玩家不能更改角色
            if (_roomReadyStates.TryGetValue(roomId, out var states)
                && states.TryGetValue(playerName, out var ready) && ready)
                return false;

            units.Add((unitConfigKey, campOptionKey, playerName, playerId));
            return true;
        }
    }

    /// <inheritdoc />
    public bool RemovePrepareUnit(RoomId roomId, string unitConfigKey, string ownerName)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_prepareUnits.TryGetValue(roomId, out var units))
                return false;

            // 已准备的玩家不能更改角色
            if (_roomReadyStates.TryGetValue(roomId, out var states)
                && states.TryGetValue(ownerName, out var ready) && ready)
                return false;

            // 阵营由服务端权威指派，同玩家同单位配置键唯一，无需匹配阵营
            return units.RemoveAll(
                u => u.UnitConfigKey == unitConfigKey && u.PlayerName == ownerName) > 0;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<UnitSelection> GetPrepareUnits(RoomId roomId)
    {
        lock (GetRoomLock(roomId))
        {
            if (!_prepareUnits.TryGetValue(roomId, out var units))
                return [];
            return [.. units.Select(u => new UnitSelection(u.UnitConfigKey, u.CampOptionKey, u.PlayerName, u.PlayerId))];
        }
    }
}
