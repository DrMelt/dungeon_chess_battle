using LiteNetLib;
using LiteNetLib.Utils;
using LiteEntitySystem;
using LiteEntitySystem.Transport;
using DungeonChessBattle.Battle.Client.Diagnostics;
using DungeonChessBattle.Battle.Entities;
using DungeonChessBattle.Battle.Entities.Requests;
using DungeonChessBattle.Battle.Entities.SyncData;
using DungeonChessBattle.Battle.Logic;
using DungeonChessBattle.Battle.Logic.Movement;
using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Battle.Contracts.Events;
using DungeonChessBattle.Battle.Contracts.ValueObjects;
using DungeonChessBattle.Battle.Runtime.Combat;
using DungeonChessBattle.Session.Contracts;
using Microsoft.Extensions.Logging;
using DungeonChessBattle.Battle.Config.Contracts;

namespace DungeonChessBattle.Battle.Client;

/// <summary>
/// 房间战斗客户端，负责与房间端口的 LES 二进制协议 0xDC 通信。
/// 实现 <see cref="IClientBattleSession"/>（写侧组合 <see cref="IClientBattleService"/>，
/// 读侧自持单位读数 <see cref="Units"/> 与 <see cref="FindUnit"/>），
/// 管理 LES Entity：BattleRoomEntity、UnitPawn、UnitController。
/// 在线端构建 BattleScene（领域单位 BattleUnit 提供只读视图），由 <see cref="ClientBattleLoop"/> 每渲染帧
/// 把网络 SyncVar 读数回填进领域单位；当前在线端不跑本地结算，移动与伤害一律服务端权威；
/// 房间同步状态经 <see cref="BattleRoomState"/> 投影统一读取；本端读数由 Game 层表现层统一数据源
/// （<c>BattleSessionContext</c>）投影给 UI，UI 不直接绑定本类。
/// 实体创建回调与模型构建见 RoomBattleClient.EntityMapping。
/// </summary>
public partial class RoomBattleClient(ILogger<RoomBattleClient> logger,
    IContentRegistryView content) : NetworkClientBase(logger), IClientBattleSession
{
    /// <summary>
    /// LES 两级缓冲目标水位下界，秒。<c>PreloadNextState</c> 按 <c>NetworkJitter × 1.5</c> 加本值
    /// 同时约束下行插值缓冲与服务端输入队列，水位除以 tick 宽度即 <c>TickLag</c> 的 debt 与 queue 两段。
    /// 框架默认 0.025 在 128 Hz 下折成 3.2 tick。
    /// </summary>
    private const float BufferLowestSeconds = 0.002f;

    /// <summary>
    /// LES 两级缓冲目标水位上界，秒。与下界的张开幅度须大于 <c>TimeSpeedChangeCoef</c> 的 ±10% 调节量，
    /// 否则客户端 tick 节拍在区间两端反复摆动。框架默认 0.05。
    /// </summary>
    private const float BufferHighestSeconds = 0.006f;

    private ClientEntityManager? _entityManager;

    private BattleRoomEntity? _roomEntity;
    private RoomId _currentRoomId;
    private readonly Lock _lock = new();

    /// <summary>
    /// 战斗阶段变化事件。
    /// 直读 BattleRoomEntity SyncVar 轮询检测到阶段变化时触发。
    /// </summary>
    public event Action<BattlePhaseChange>? BattlePhaseChanged;

    /// <summary>战斗事件日志事件。</summary>
    public event Action<BattleEventBatch>? BattleEventsReceived;

    /// <summary>本地内容与服务端不一致事件。</summary>
    public event Action<BattleContentMismatch>? ContentMismatchDetected;

    // 本地玩家的 UnitController，在 OnUnitControllerCreated 回调中识别并缓存
    private UnitController? _localController;

    /// <summary>上一次已知的战斗阶段值，用于检测 SyncVar 变化。</summary>
    private BattlePhase _lastKnownPhase = BattlePhase.Waiting;

    // 传输统计，仅房间链路，主线程驱动，无并发
    private long _bytesIn;
    private int _packetsIn;
    private float _secondAccumulator;
    private int _packetsInPerSecond;
    private long _bytesInPerSecond;
    private int _packetsOutPerSecond;
    private long _bytesOutPerSecond;
    private CountingNetPeer? _countingPeer;

    // 下行状态流健康：A/B tick 差每帧采样、每秒结算，用于抓状态跳号
    private int _spreadSamples;
    private int _spreadSum;
    private int _spreadMax;
    private float _stateSpreadAvgPerSecond;
    private int _stateSpreadMaxPerSecond;

    /// <summary>在线端战斗世界：领域单位 BattleUnit 作为展示源，状态由 SyncVar 回填。</summary>
    private BattleScene? _battleScene;

    /// <summary>本次房间会话是否已上报内容不一致；上报后不尝试构建战斗世界。</summary>
    private bool _contentMismatchReported;

    /// <summary>网络实体 ID 到领域单位映射，展示回填与取数定位。</summary>
    private readonly Dictionary<ushort, BattleUnit> _battleUnitByNetId = [];

    /// <summary>网络实体 ID 到 UnitPawn 映射，SyncVar 读数回填的定位载体。</summary>
    private readonly Dictionary<ushort, UnitPawn> _pawnByNetId = [];

    /// <summary>在线客户端战斗世界，领域单位容器；构建前为 null。</summary>
    internal BattleScene? BattleScene => _battleScene;

    /// <summary>网络实体 ID 到 UnitPawn 的映射，供展示回填定位载体。</summary>
    internal IReadOnlyDictionary<ushort, UnitPawn> PawnByNetId => _pawnByNetId;

    /// <summary>本地玩家控制器，用于注入移动输入；未就绪为 null。</summary>
    internal UnitController? LocalController => _localController;

    /// <summary>当前房间同步状态投影，来自服务端权威 BattleRoomEntity；未同步时为默认。</summary>
    internal BattleRoomState RoomState => _roomEntity is { } room
        ? new BattleRoomState(room.RoomId.Value, room.DungeonKey.Value,
            (BattlePhase)room.BattlePhase.Value, room.BattleStartUnixTime.Value)
        : default;

    /// <summary>房间当前阶段（来自服务端同步 BattleRoomEntity），未同步时为 Waiting。</summary>
    internal BattlePhase RoomPhase => RoomState.Phase;

    /// <summary>本地玩家单位网络 ID，控制器就绪后写入，0 表示未就绪。</summary>
    private ushort _localNetId;

    /// <summary>清理房间会话本地状态：实体缓存、战斗世界、阶段检测基准与传输统计。</summary>
    private void ClearRoomSessionState()
    {
        _entityManager = null;
        _localController = null;
        _battleScene = null;
        _contentMismatchReported = false;
        _battleUnitByNetId.Clear();
        _pawnByNetId.Clear();
        _localNetId = 0;
        _eventLog.Clear();
        _lastKnownPhase = BattlePhase.Waiting;
        ResetTrafficCounters();
        lock (_lock)
        {
            _roomEntity = null;
            _currentRoomId = RoomId.None;
        }
    }

    /// <summary>重连时清理房间会话状态。</summary>
    protected override void OnReconnectCleanup()
    {
        base.OnReconnectCleanup();
        ClearRoomSessionState();
    }

    /// <summary>断开连接时清理房间会话状态。</summary>
    protected override void OnDisconnectCleanup()
    {
        base.OnDisconnectCleanup();
        ClearRoomSessionState();
    }

    /// <summary>轮询网络事件后驱动实体同步与展示回填，结算每秒流量并检测战斗阶段变化。</summary>
    protected override void UpdateAfterPollEvents(float delta)
    {
        // 副本键同步后构建战斗世界；未同步时为空操作，随下一帧重试
        EnsureBattleScene();
        _entityManager?.Update();
        SampleStateSpread();

        // 展示取数由 ClientBattleLoop（LocalSingleton）在 LES 主循环内驱动：
        // VisualUpdate 每渲染帧回填 SyncVar 读数进本地 BattleScene，表现层经统一数据源直读。

        // 每秒流量统计结算，每秒一次，换算并重置累加器
        _secondAccumulator += delta;
        if (_secondAccumulator >= 1f)
        {
            _secondAccumulator -= 1f;
            _bytesInPerSecond = _bytesIn;
            _packetsInPerSecond = _packetsIn;
            _bytesOutPerSecond = _countingPeer?.BytesOut ?? 0;
            _packetsOutPerSecond = _countingPeer?.PacketsOut ?? 0;
            _bytesIn = 0;
            _packetsIn = 0;
            _stateSpreadAvgPerSecond = _spreadSamples > 0 ? (float)_spreadSum / _spreadSamples : 0f;
            _stateSpreadMaxPerSecond = _spreadMax;
            _spreadSamples = 0;
            _spreadSum = 0;
            _spreadMax = 0;
            _countingPeer?.ResetTraffic();
        }

        // 检测 BattlePhase 投影变化，LES 无公开 Changed 事件，通过轮询检测
        var phase = RoomState.Phase;
        if (phase != _lastKnownPhase)
        {
            _lastKnownPhase = phase;
            var roomId = _currentRoomId;
            if (!roomId.IsDefault)
                BattlePhaseChanged?.Invoke(new BattlePhaseChange(roomId, phase));
        }
    }

    /// <summary>
    /// 副本键同步后就绪时构建在线战斗世界：领域单位 BattleUnit 作为展示源。
    /// 副本键未同步返回并随下一帧重试；构建时补注册已到达的单位。
    /// 副本不在本地内容中即本地内容与服务端漂移：放弃构建并上报，由装配层退出战斗。
    /// </summary>
    private void EnsureBattleScene()
    {
        if (_battleScene != null || _contentMismatchReported)
            return;
        if (_roomEntity is not { } room || string.IsNullOrWhiteSpace(room.DungeonKey.Value))
            return;

        var dungeonKey = room.DungeonKey.Value;
        // 同步键来自服务端，进查询前先过值对象约束：超限即漂移，不让转换校验的异常冒到查询
        if (RestrictedString.TryCreate(dungeonKey, DungeonKeyId.MaxLength) is null)
        {
            ReportContentMismatch($"invalid dungeon key '{dungeonKey}'");
            return;
        }

        if (content.GetDungeon(dungeonKey) is not { } dungeon)
        {
            ReportContentMismatch($"unknown dungeon key '{dungeonKey}'");
            return;
        }

        _battleScene = new BattleScene(
            dungeon.RelationsResolver,
            new PhysicsMovementScene(dungeon.Layout));
        foreach (var unit in _battleUnitByNetId.Values)
            _battleScene.AddUnit(unit);
    }

    /// <summary>Pawn 创建时构建领域单位并注册；战斗世界未就绪时先存映射，构建时统一补注册。
    /// 本地 <c>BattleScene</c> 只作回填容器，<c>Tick</c> 在在线端没有调用点，配置字段不参与本端结算。</summary>
    private void AddPawnUnit(UnitPawn pawn)
    {
        if (_battleUnitByNetId.ContainsKey(pawn.Id))
            return;

        string unitKey = pawn.UnitKeyName.Value;
        // 同步键同样先过值对象约束再进查询
        if (RestrictedString.TryCreate(unitKey, UnitConfigKey.MaxLength) is null)
        {
            ReportContentMismatch($"invalid unit config key '{unitKey}'");
            return;
        }

        // 基础数值经内容只读视图共享服务端同份配置；未知配置键即本地内容与服务端漂移，与副本键一致地上报
        if (content.GetUnit(unitKey) is not { } config)
        {
            ReportContentMismatch($"unknown unit config key '{unitKey}'");
            return;
        }
        var unit = new BattleUnit
        {
            UnitId = pawn.Id,
            UnitName = pawn.UnitKeyName.Value,
            Camps = pawn.CampTags,
            BaseConfig = config.BaseConfig,
            Skills = config.Skills,
            HateRule = config.HateRule,
            HateFactor = config.HateFactor,
            Health = config.BaseConfig.MaxHealth,
            Position = pawn.Position.Value,
        };
        _battleUnitByNetId[pawn.Id] = unit;
        _pawnByNetId[pawn.Id] = pawn;
        _battleScene?.AddUnit(unit);
    }

    /// <summary>
    /// 本地内容与服务端不一致：只上报一次，此后不构建本地战斗世界。
    /// 由装配层退出战斗并提示玩家，本端保留网络连接，不做缺内容的降级呈现。
    /// </summary>
    private void ReportContentMismatch(string reason)
    {
        if (_contentMismatchReported)
            return;
        _contentMismatchReported = true;
        logger.LogError("本地内容与服务端不一致，不再构建本地战斗世界：{Reason}", reason);
        var roomId = _currentRoomId;
        if (!roomId.IsDefault)
            ContentMismatchDetected?.Invoke(new BattleContentMismatch(roomId, reason));
    }

    /// <inheritdoc />
    public IReadOnlyList<IBattleUnitView> Units => _battleScene?.Units ?? [];

    /// <inheritdoc />
    public IBattleUnitView? FindUnit(UnitId unitId) => _battleScene?.FindUnit(unitId);

    /// <summary>本地玩家单位视图，控制器未就绪返回 null。</summary>
    public IBattleUnitView? LocalUnit => FindUnit(_localNetId);

    /// <summary>本地玩家聚焦目标单位视图，读本地领域单位的回填值；无聚焦目标或目标已被清 0 返回 null。</summary>
    public IBattleUnitView? LocalFocus =>
        _battleUnitByNetId.TryGetValue(_localNetId, out var unit) && !unit.FocusTarget.IsDefault
            ? FindUnit(unit.FocusTarget)
            : null;

    /// <summary>
    /// 处理房间端口接收的二进制包：先识别可靠消息帧，其余 0xDC 帧交 LES 反序列化。
    /// 反序列化的异常在接收点收口，畸形帧丢弃并记一条警告，不中断主循环。
    /// </summary>
    protected override void OnNetworkReceiveInternal(ReadOnlySpan<byte> data)
    {
        _bytesIn += data.Length;
        _packetsIn++;
        if (ReliableMessageFrame.TryReadBody(data, out var body))
        {
            HandleReliableServerMessage(body);
            return;
        }
        if (data.Length == 0 || data[0] != BattleRoomProtocol.PacketHeader)
            return;

        try
        {
            _entityManager?.Deserialize(data);
        }
        catch (Exception ex) when (IsMalformedFrame(ex))
        {
            _logger.LogWarning(ex, "Discard malformed entity sync frame: {Reason}", ex.Message);
        }
    }

    /// <summary>畸形帧判据：序列化格式违规与超限值构造，两条接收路径共用同一份口径。</summary>
    private static bool IsMalformedFrame(Exception ex) => ex is InvalidDataException or ArgumentException;

    /// <summary>
    /// 处理服务器可靠消息：解码整帧战斗事件日志并触发 <see cref="BattleEventsReceived"/>。
    /// 消息体已由 <see cref="ReliableMessageFrame"/> 从帧中提取；连接内可靠有序，断线重连期间的事件不补发。
    /// </summary>
    private void HandleReliableServerMessage(NetDataReader body)
    {
        if (_roomEntity == null)
            return;
        ReliableBattleEventLog log;
        try
        {
            log = new ReliableBattleEventLog();
            log.Deserialize(body);
        }
        catch (Exception ex) when (IsMalformedFrame(ex))
        {
            _logger.LogWarning(ex, "Discard malformed reliable battle event log: {Reason}", ex.Message);
            return;
        }
        if (log.Events is not { Length: > 0 })
            return;
        var decoded = new List<IBattleEvent>(log.Events.Length);
        foreach (var e in log.Events)
        {
            if (BattleEventCoder.Decode(e) is { } domainEvent)
                decoded.Add(domainEvent);
        }
        var roomId = _currentRoomId;
        if (!roomId.IsDefault)
        {
            _eventLog.Append(decoded, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            BattleEventsReceived?.Invoke(new BattleEventBatch(roomId, decoded));
        }
    }

    /// <summary>
    /// 连接建立时创建客户端实体管理器并订阅各实体类型的创建事件。
    /// 用计数装饰器包装 LES peer，采集出站流量。
    /// </summary>
    protected override void OnPeerConnectedInternal(NetPeer peer)
    {
        var lesPeer = new LiteNetLibNetPeer(peer, assignToTag: true);
        var countingPeer = new CountingNetPeer(lesPeer);
        _countingPeer = countingPeer;
        var typesMap = EntityTypesRegistry.EntityTypesMap;
        _entityManager = new ClientEntityManager(typesMap, countingPeer, BattleRoomProtocol.PacketHeader)
        {
            // 重设两级缓冲水位：默认值在 128 Hz 下折成 3.2/6.4 tick，本地回环的 TickLag 几乎全由此撑起。
            // 该水位只够本地链路，公网部署需按 RTT 与抖动分档，否则插值饥饿。
            PreferredBufferTimeLowest = BufferLowestSeconds,
            PreferredBufferTimeHighest = BufferHighestSeconds
        };

        // 订阅所有同步 Entity 类型的创建事件
        _entityManager.GetEntities<BattleRoomEntity>()
            .SubscribeToConstructed(OnRoomEntityCreated, callOnExisting: true);
        _entityManager.GetEntities<UnitPawn>()
            .SubscribeToConstructed(OnPawnEntityCreated, callOnExisting: true);
        _entityManager.GetEntities<UnitController>()
            .SubscribeToConstructed(OnUnitControllerCreated, callOnExisting: true);

        // 展示取数：ClientBattleLoop 的 VisualUpdate 每渲染帧把 SyncVar 读数回填进本地 BattleScene。
        _entityManager.AddLocalSingleton(new ClientBattleLoop(this));

        if (_logger.IsEnabled(LogLevel.Information))
            _logger.LogInformation("LES EntityManager created for peer {PeerId}", peer.Id);
    }

    /// <summary>对端断开时清理房间会话状态。</summary>
    /// <param name="peer">断开的对端。</param>
    /// <param name="disconnectInfo">断开信息。</param>
    protected override void OnPeerDisconnectedInternal(NetPeer peer, DisconnectInfo disconnectInfo)
    {
        base.OnPeerDisconnectedInternal(peer, disconnectInfo);
        ClearRoomSessionState();
    }

    /// <summary>
    /// 战斗开始时间（服务端权威，UTC Unix 秒），经房间同步状态投影读取。
    /// 房间实体尚未同步时返回 null；Running 阶段调用时实体必然已同步。
    /// </summary>
    public long? BattleStartUnixTime => RoomState.BattleStartUnixTime;

    /// <summary>
    /// 经可靠请求通道向服务端发起施法：服务端输入门面接管该按键，回执 true 仅表示意图已投递，不含可施放性结论。
    /// 施法者由服务端从请求来源控制器携带的单位推导，不接收客户端指定。
    /// </summary>
    /// <param name="targetNetId">目标单位网络实体 ID，范围伤害技能传 0。</param>
    /// <param name="skillId">技能配置键。</param>
    /// <param name="targetPosX">位置目标 X，范围伤害技能使用。</param>
    /// <param name="targetPosZ">位置目标 Z，范围伤害技能使用。</param>
    public void CastSkill(ushort targetNetId, string skillId,
        float targetPosX = 0f, float targetPosZ = 0f)
    {
        var controller = _localController;
        if (controller == null)
            return;

        var req = new CastSkillRequest
        {
            SkillKey = skillId,
            TargetNetId = targetNetId,
            TargetPosX = targetPosX,
            TargetPosZ = targetPosZ,
        };
        controller.SendCastSkillRequest(req, onResult =>
        {
            if (!onResult && _logger.IsEnabled(LogLevel.Information))
                _logger.LogInformation("CastSkill rejected by server: skill={SkillId}, target={TargetId}",
                    skillId, targetNetId);
        });
    }

    /// <summary>
    /// 经可靠请求通道请求设置本地玩家单位的聚焦目标，服务端校验并写回权威状态。
    /// 聚焦持有者由服务端从请求来源控制器携带的单位推导，不接收客户端指定。
    /// </summary>
    /// <param name="targetNetId">目标单位网络实体 ID，传 0 表示清除聚焦目标。</param>
    public void SetFocusTarget(ushort targetNetId)
    {
        var controller = _localController;
        if (controller == null)
            return;

        controller.SendSetFocusTargetRequest(new SetFocusTargetRequest { TargetNetId = targetNetId }, onResult =>
        {
            if (!onResult && _logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("SetFocusTarget rejected by server: target={TargetId}", targetNetId);
        });

        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("SetFocusTarget: unit={UnitId} -> target={TargetId}", _localNetId, targetNetId);
    }

    /// <summary>Godot UI 层调用，提交当前帧的移动输入到 LES 框架。
    /// 框架自动进行 Delta 编码、UDP 发送、预测回滚。
    /// </summary>
    public void SubmitPlayerInput(System.Numerics.Vector2 moveDir)
    {
        if (_localController != null)
        {
            _localController.SubmitInput(moveDir);
            if (_logger.IsEnabled(LogLevel.Trace))
                _logger.LogTrace("Input submitted: dir={MoveDir}", moveDir);
        }
        else if (_logger.IsEnabled(LogLevel.Warning) && moveDir != System.Numerics.Vector2.Zero)
        {
            _logger.LogWarning("Local controller not ready, input dropped: dir={MoveDir}", moveDir);
        }
    }

    /// <summary>IClientBattleService 接口的输入提交实现，float 参数版。</summary>
    void IClientBattleService.SubmitPlayerInput(float moveX, float moveY)
    {
        SubmitPlayerInput(new System.Numerics.Vector2(moveX, moveY));
    }

    #region 网络状态统计

    /// <summary>获取传输层指标快照：往返与单向延迟、每秒收发、累计丢包率、本端出站可靠队列积压。</summary>
    public TransportMetrics TransportMetrics
    {
        get
        {
            var peer = _serverPeer;
            return new TransportMetrics(
                peer?.RoundTripTime ?? 0, peer?.Ping ?? 0,
                _packetsInPerSecond, _bytesInPerSecond, _packetsOutPerSecond, _bytesOutPerSecond,
                peer?.Statistics.PacketLossPercent ?? 0,
                peer?.GetPacketsCountInReliableQueue(true) ?? 0);
        }
    }

    /// <summary>
    /// 获取 LES 实体同步的原始读数；未连接或未进入战斗时返回 null。
    /// 只搬运 <c>ClientEntityManager</c> 直读值，换算与可信判据在 <see cref="BattleEntityMetrics"/>。
    /// </summary>
    public BattleEntityMetrics? BattleEntityMetrics
    {
        get
        {
            var em = _entityManager;
            if (em == null)
                return null;
            return new BattleEntityMetrics(
                em.Tickrate, (int)em.ServerSendRate,
                em.Tick, em.LastProcessedTick, em.LastReceivedTick,
                em.ServerTick, em.RawServerTick, em.RawTargetServerTick,
                em.StoredCommands, em.EntitiesCount, em.ServerInputBuffer,
                em.LerpBufferCount, em.LerpBufferTimeLength,
                em.NetworkJitter, em.AverageJitter, em.StateSize, em.PendingToRemoveEntites,
                _stateSpreadAvgPerSecond, _stateSpreadMaxPerSecond);
        }
    }

    /// <summary>
    /// 每帧采样正在播的 A 与目标 B 之间的服务端 tick 差。该差是 LES 插值节拍的乘数：
    /// 恒为 1 说明状态连续，跳到 2 以上即下行状态缺号，消费速率跌到 tickrate/倍。
    /// </summary>
    private void SampleStateSpread()
    {
        if (_entityManager is not { } em)
            return;
        int spread = Utils.SequenceDiff(em.RawTargetServerTick, em.RawServerTick);
        if (spread < 0)
            return;
        _spreadSamples++;
        _spreadSum += spread;
        if (spread > _spreadMax)
            _spreadMax = spread;
    }

    /// <summary>
    /// 获取完整网络状态快照，对外唯一入口。
    /// </summary>
    public NetworkStatusSnapshot NetworkStatus
    {
        get
        {
            var peer = _serverPeer;
            string host = peer?.Address.ToString() ?? "";
            int port = peer?.Port ?? 0;
            return new NetworkStatusSnapshot(IsConnected, host, port, TransportMetrics, BattleEntityMetrics);
        }
    }

    /// <summary>清零传输与状态流统计，每秒结算由 UpdateAfterPollEvents 处理，此处仅全量清零。</summary>
    private void ResetTrafficCounters()
    {
        _bytesIn = 0;
        _packetsIn = 0;
        _secondAccumulator = 0;
        _packetsInPerSecond = 0;
        _bytesInPerSecond = 0;
        _packetsOutPerSecond = 0;
        _bytesOutPerSecond = 0;
        _spreadSamples = 0;
        _spreadSum = 0;
        _spreadMax = 0;
        _stateSpreadAvgPerSecond = 0;
        _stateSpreadMaxPerSecond = 0;
        _countingPeer = null;
    }

    #endregion
}
