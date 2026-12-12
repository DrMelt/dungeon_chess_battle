using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Battle.Server;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class BattleServerLog
{
    [LoggerMessage(EventId = 1100, Level = LogLevel.Information, Message = "Room '{RoomId}' queued for removal (no active connections).")]
    internal static partial void OnRoomEmptied_RoomQueuedRemovalActive(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 1101, Level = LogLevel.Information, Message = "Room '{RoomId}' battle started on port {Port}")]
    internal static partial void StartRoomBattle_RoomBattleStartedPort(ILogger logger, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Warning, Message = "Room '{RoomId}' 线程未在期限内停止，端口 {Port} 不回收")]
    internal static partial void DiscardRoom_Room(ILogger logger, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 1103, Level = LogLevel.Warning, Message = "Room '{RoomId}' 线程未在期限内停止，端口与回放归档跳过")]
    internal static partial void StopAndArchive_Room(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 1104, Level = LogLevel.Information, Message = "Room '{RoomId}' removed on port {Port}")]
    internal static partial void RemoveRoom_RoomRemovedPort(ILogger logger, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 1105, Level = LogLevel.Information, Message = "  {RoomId}: Phase={Phase}, HasPassword={HasPwd}")]
    internal static partial void ListRooms_PhaseHasPassword(ILogger logger, Session.Contracts.RoomId roomId, string phase, bool hasPwd);

    [LoggerMessage(EventId = 1106, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Initialized from store: {UnitCount} units migrated.")]
    internal static partial void InitializeFromStore_RoomIdInitializedStoreUnits(ILogger logger, Session.Contracts.RoomId roomId, int unitCount);

    [LoggerMessage(EventId = 1107, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Battle started, phase={Phase}")]
    internal static partial void StartBattle_RoomIdBattleStartedPhase(ILogger logger, Session.Contracts.RoomId roomId, Battle.Contracts.Combat.BattlePhase phase);

    [LoggerMessage(EventId = 1108, Level = LogLevel.Trace, Message = "[RoomId: {RoomId}] PawnInput: {Unit} dir={Dir}, dt={Dt}")]
    internal static partial void OnPawnInput_RoomIdPawnInputDirDt(ILogger logger, Session.Contracts.RoomId roomId, string unit, System.Numerics.Vector2 dir, float dt);

    [LoggerMessage(EventId = 1109, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] 事件编码失败：{Reason}")]
    internal static partial void HandleBattleFrameEvents_RoomId(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 1110, Level = LogLevel.Warning, Message = "[RoomId: {RoomId}] Connection rejected: invalid key '{Key}' from {RemoteEP}")]
    internal static partial void OnConnectionRequest_RoomIdConnectionRejectedInvalid(ILogger logger, Session.Contracts.RoomId roomId, string key, System.Net.IPEndPoint remoteEP);

    [LoggerMessage(EventId = 1111, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Duplicate connection for playerId '{PlayerId}', replacing old peer.")]
    internal static partial void OnPeerConnected_RoomIdDuplicateConnectionPlayerId(ILogger logger, Session.Contracts.RoomId roomId, string playerId);

    [LoggerMessage(EventId = 1112, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Player '{PlayerId}' disconnected (session retained).")]
    internal static partial void OnPeerDisconnected_RoomIdPlayerDisconnectedSession(ILogger logger, Session.Contracts.RoomId roomId, string playerId);

    [LoggerMessage(EventId = 1113, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Peer disconnected: {PeerId}, playerId={PlayerId}, Reason={Reason}")]
    internal static partial void OnPeerDisconnected_RoomIdPeerDisconnectedPlayerId(ILogger logger, Session.Contracts.RoomId roomId, int peerId, string? playerId, LiteNetLib.DisconnectReason reason);

    [LoggerMessage(EventId = 1114, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] Error: {SocketError} from {EndPoint}")]
    internal static partial void OnNetworkError_RoomIdError(ILogger logger, Session.Contracts.RoomId roomId, System.Net.Sockets.SocketError socketError, System.Net.IPEndPoint endPoint);

    [LoggerMessage(EventId = 1115, Level = LogLevel.Warning, Message = "[RoomId: {RoomId}] Reconnect rejected: session for '{PlayerId}' missing or name mismatch (session='{Existing}', requested='{Requested}').")]
    internal static partial void RegisterPlayer_RoomIdReconnectRejectedSession(ILogger logger, Session.Contracts.RoomId roomId, string playerId, string? existing, string requested);

    [LoggerMessage(EventId = 1116, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] New player connect: peer={PeerId}, connectionKey={Key}")]
    internal static partial void HandleNewPlayerConnect_RoomIdNewPlayerConnect(ILogger logger, Session.Contracts.RoomId roomId, int peerId, string key);

    [LoggerMessage(EventId = 1117, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Player session established: '{PlayerName}', peer={PeerId}")]
    internal static partial void HandleNewPlayerConnect_RoomIdPlayerSessionEstablished(ILogger logger, Session.Contracts.RoomId roomId, string playerName, int peerId);

    [LoggerMessage(EventId = 1118, Level = LogLevel.Warning, Message = "[RoomId: {RoomId}] Reconnect: session not found for playerId '{PlayerId}', treating as new.")]
    internal static partial void HandlePlayerReconnect_RoomIdReconnectSessionFound(ILogger logger, Session.Contracts.RoomId roomId, string playerId);

    [LoggerMessage(EventId = 1119, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Player '{PlayerName}' ({PlayerId}) reconnected (peer={PeerId}).")]
    internal static partial void HandlePlayerReconnect_RoomIdPlayerReconnectedPeer(ILogger logger, Session.Contracts.RoomId roomId, string playerName, string playerId, int peerId);

    [LoggerMessage(EventId = 1120, Level = LogLevel.Debug, Message = "[RoomId: {RoomId}] Player '{PlayerName}' has no prepare unit, controller skipped.")]
    internal static partial void TryBindPlayerController_RoomIdPlayerPrepareUnit(ILogger logger, Session.Contracts.RoomId roomId, string playerName);

    [LoggerMessage(EventId = 1121, Level = LogLevel.Warning, Message = "[RoomId: {RoomId}] Player '{PlayerName}' prepare unit '{UnitName}' pawn not found.")]
    internal static partial void TryBindPlayerController_RoomIdPlayerPrepareUnit_Warning(ILogger logger, Session.Contracts.RoomId roomId, string playerName, string unitName);

    [LoggerMessage(EventId = 1122, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] Bind skipped: pawn {Unit} (netId={NetId}) of player '{PlayerName}' is destroyed.")]
    internal static partial void TryBindPlayerController_RoomIdBindSkippedPawn(ILogger logger, Session.Contracts.RoomId roomId, string unit, ushort netId, string playerName);

    [LoggerMessage(EventId = 1123, Level = LogLevel.Information, Message = "[RoomId: {RoomId}] Bound controller: player '{PlayerName}' -> unit '{UnitName}' (campOption={CampOptionKey}).")]
    internal static partial void TryBindPlayerController_RoomIdBoundControllerPlayer(ILogger logger, Session.Contracts.RoomId roomId, string playerName, string unitName, string campOptionKey);

    [LoggerMessage(EventId = 1124, Level = LogLevel.Debug, Message = "[RoomId: {RoomId}] Old peer {OldPeerId} disconnected for playerId '{PlayerId}' (replaced by new).")]
    internal static partial void ReplaceExistingConnection_RoomIdOldPeerDisconnected(ILogger logger, Session.Contracts.RoomId roomId, int oldPeerId, string playerId);

    [LoggerMessage(EventId = 1125, Level = LogLevel.Debug, Message = "[RoomId: {RoomId}] Player command taken: {Command}.")]
    internal static partial void SubmitAndRecord_RoomIdPlayerCommandTaken(ILogger logger, Session.Contracts.RoomId roomId, Battle.Contracts.Inputs.PlayerCommand command);

    [LoggerMessage(EventId = 1126, Level = LogLevel.Warning, Message = "[RoomId: {RoomId}] Player command rejected: {Command}.")]
    internal static partial void SubmitAndRecord_RoomIdPlayerCommandRejected(ILogger logger, Session.Contracts.RoomId roomId, Battle.Contracts.Inputs.PlayerCommand command);

    [LoggerMessage(EventId = 1127, Level = LogLevel.Information, Message = "Room '{RoomId}' started on port {Port} (thread: {ThreadName})")]
    internal static partial void Start_RoomStartedPortThread(ILogger logger, Session.Contracts.RoomId roomId, int port, string threadName);

    [LoggerMessage(EventId = 1128, Level = LogLevel.Warning, Message = "Room '{RoomId}' thread not stopped in {Timeout}s, shared state left to it")]
    internal static partial void Stop_RoomThreadStoppedS(ILogger logger, Session.Contracts.RoomId roomId, double timeout);

    [LoggerMessage(EventId = 1129, Level = LogLevel.Information, Message = "Room '{RoomId}' stopped on port {Port}")]
    internal static partial void Stop_RoomStoppedPort(ILogger logger, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 1130, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] Initialization interrupted.")]
    internal static partial void RunLoop_RoomIdInitializationInterrupted(ILogger logger, Exception? exception, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 1131, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] Initialization failed: {Reason}")]
    internal static partial void RunLoop_RoomIdInitializationFailed(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 1132, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] StartBattle failed.")]
    internal static partial void RunLoop_RoomIdStartBattleFailed(ILogger logger, Exception? exception, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 1133, Level = LogLevel.Error, Message = "[RoomId: {RoomId}] Unhandled exception in room tick.")]
    internal static partial void RunLoop_RoomIdUnhandledExceptionRoom(ILogger logger, Exception? exception, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 1134, Level = LogLevel.Critical, Message = "[RoomId: {RoomId}] Too many consecutive tick failures, stopping room.")]
    internal static partial void RunLoop_RoomIdTooManyConsecutive(ILogger logger, Session.Contracts.RoomId roomId);

}
