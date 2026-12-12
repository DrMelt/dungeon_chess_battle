using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Battle.Client;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class BattleClientLog
{
    [LoggerMessage(EventId = 1300, Level = LogLevel.Information, Message = "Connected. PeerId={PeerId}")]
    internal static partial void OnPeerConnected_ConnectedPeerId(ILogger logger, int peerId);

    [LoggerMessage(EventId = 1301, Level = LogLevel.Information, Message = "Disconnected. Reason={Reason}")]
    internal static partial void OnPeerDisconnected_DisconnectedReason(ILogger logger, LiteNetLib.DisconnectReason reason);

    [LoggerMessage(EventId = 1302, Level = LogLevel.Information, Message = "Room entity created: {RoomId}, phase={Phase}, startUnix={StartUnix}, dungeonKey={DungeonKey}")]
    internal static partial void OnRoomEntityCreated_RoomEntityCreatedPhase(ILogger logger, string roomId, Contracts.Combat.BattlePhase phase, long startUnix, string dungeonKey);

    [LoggerMessage(EventId = 1303, Level = LogLevel.Information, Message = "UnitPawn entity created: {UnitName}, Camps={Camps}, Pos={Position}")]
    internal static partial void OnPawnEntityCreated_UnitPawnEntityCreatedCamps(ILogger logger, string unitName, string camps, System.Numerics.Vector2 position);

    [LoggerMessage(EventId = 1304, Level = LogLevel.Information, Message = "UnitController constructed: PawnName={PawnName}, IsLocalControlled={IsLocalControlled}, AlreadyBound={AlreadyBound}")]
    internal static partial void OnUnitControllerCreated_UnitControllerConstructedPawnNameIsL(ILogger logger, string pawnName, bool isLocalControlled, bool alreadyBound);

    [LoggerMessage(EventId = 1305, Level = LogLevel.Information, Message = "Local UnitController bound: {PawnName}")]
    internal static partial void OnUnitControllerCreated_LocalUnitControllerBound(ILogger logger, string pawnName);

    [LoggerMessage(EventId = 1306, Level = LogLevel.Error, Message = "本地内容与服务端不一致，不再构建本地战斗世界：{Reason}")]
    internal static partial void ReportContentMismatch_Reason(ILogger logger, string reason);

    [LoggerMessage(EventId = 1307, Level = LogLevel.Warning, Message = "Discard malformed entity sync frame: {Reason}")]
    internal static partial void OnNetworkReceiveInternal_DiscardMalformedEntitySync(ILogger logger, Exception? exception, string reason);

    [LoggerMessage(EventId = 1308, Level = LogLevel.Warning, Message = "Discard malformed reliable battle event log: {Reason}")]
    internal static partial void HandleReliableServerMessage_DiscardMalformedReliableBattle(ILogger logger, Exception? exception, string reason);

    [LoggerMessage(EventId = 1309, Level = LogLevel.Information, Message = "LES EntityManager created for peer {PeerId}")]
    internal static partial void OnPeerConnectedInternal_LESEntityManagerCreatedPeer(ILogger logger, int peerId);

    [LoggerMessage(EventId = 1310, Level = LogLevel.Information, Message = "CastSkill rejected by server: skill={SkillId}, target={TargetId}")]
    internal static partial void CastSkill_CastSkillRejectedServerSkill(ILogger logger, string skillId, ushort targetId);

    [LoggerMessage(EventId = 1311, Level = LogLevel.Debug, Message = "SetFocusTarget rejected by server: target={TargetId}")]
    internal static partial void SetFocusTarget_SetFocusTargetRejectedServerTarget(ILogger logger, ushort targetId);

    [LoggerMessage(EventId = 1312, Level = LogLevel.Debug, Message = "SetFocusTarget: unit={UnitId} -> target={TargetId}")]
    internal static partial void SetFocusTarget_SetFocusTargetUnitTarget(ILogger logger, ushort unitId, ushort targetId);

    [LoggerMessage(EventId = 1313, Level = LogLevel.Trace, Message = "Input submitted: dir={MoveDir}")]
    internal static partial void SubmitPlayerInput_InputSubmittedDir(ILogger logger, System.Numerics.Vector2 moveDir);

    [LoggerMessage(EventId = 1314, Level = LogLevel.Warning, Message = "Local controller not ready, input dropped: dir={MoveDir}")]
    internal static partial void SubmitPlayerInput_LocalControllerReadyInput(ILogger logger, System.Numerics.Vector2 moveDir);

}
