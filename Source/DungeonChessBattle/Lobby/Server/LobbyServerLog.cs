using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Lobby.Server;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class LobbyServerLog
{
    [LoggerMessage(EventId = 4100, Level = LogLevel.Warning, Message = "{Desc}: invalid server password (room '{RoomId}').")]
    internal static partial void ValidateServerPassword_InvalidServerPasswordRoom(ILogger logger, string desc, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4101, Level = LogLevel.Information, Message = "Room '{RoomId}' created (prepare), player='{Player}' ({PlayerId}).")]
    internal static partial void HandleCreateRoomAsync_RoomCreatedPreparePlayer(ILogger logger, Session.Contracts.RoomId roomId, string player, string playerId);

    [LoggerMessage(EventId = 4102, Level = LogLevel.Information, Message = "Player '{Player}' ({PlayerId}) joined room '{RoomId}' (prepare).")]
    internal static partial void HandleJoinRoomAsync_PlayerJoinedRoomPrepare(ILogger logger, string player, string playerId, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4103, Level = LogLevel.Information, Message = "Sent listing of {Count} rooms.")]
    internal static partial void HandleListRoomsAsync_SentListingRooms(ILogger logger, int count);

    [LoggerMessage(EventId = 4104, Level = LogLevel.Warning, Message = "Player '{Player}' set_ready rejected in room '{RoomId}' (ready={Ready}).")]
    internal static partial void HandleSetReadyAsync_PlayerSetReadyRejected(ILogger logger, string player, Session.Contracts.RoomId roomId, bool ready);

    [LoggerMessage(EventId = 4105, Level = LogLevel.Information, Message = "Player '{Player}' {Action} in room '{RoomId}'.")]
    internal static partial void HandleSetReadyAsync_PlayerRoom(ILogger logger, string player, string action, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4106, Level = LogLevel.Error, Message = "房间快照广播失败，房间 {RoomId}：{Reason}")]
    internal static partial void BroadcastRoomSnapshotAsync_RoomIdReason(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 4107, Level = LogLevel.Debug, Message = "Broadcast room snapshot to room '{RoomId}' ({PlayerCount} players, {UnitCount} units)")]
    internal static partial void BuildAndSendRoomSnapshotAsync_BroadcastRoomSnapshotPlayers(ILogger logger, Session.Contracts.RoomId roomId, int playerCount, int unitCount);

    [LoggerMessage(EventId = 4108, Level = LogLevel.Warning, Message = "start_battle: room '{RoomId}' not found.")]
    internal static partial void HandleStartBattleAsync_StartBattleRoomFound(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4109, Level = LogLevel.Warning, Message = "start_battle: connection of room '{RoomId}' is not the host, rejected.")]
    internal static partial void HandleStartBattleAsync_StartBattleConnectionRoom(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4110, Level = LogLevel.Warning, Message = "start_battle: room '{RoomId}' has not-ready players, rejected.")]
    internal static partial void HandleStartBattleAsync_StartBattleRoomReady(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4111, Level = LogLevel.Warning, Message = "start_battle: room '{RoomId}' has players without unit selection, rejected.")]
    internal static partial void HandleStartBattleAsync_StartBattleRoomPlayers(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 4112, Level = LogLevel.Error, Message = "start_battle: room '{RoomId}' 战斗房间未启动：{Reason}")]
    internal static partial void HandleStartBattleAsync_StartBattleRoom(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 4113, Level = LogLevel.Information, Message = "Room '{RoomId}' battle started on port {Port}.")]
    internal static partial void HandleStartBattleAsync_RoomBattleStartedPort(ILogger logger, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 4114, Level = LogLevel.Information, Message = "Player '{PlayerName}' ({PlayerId}) reconnected to room '{RoomId}' on port {Port}.")]
    internal static partial void HandleReconnectRoomAsync_PlayerReconnectedRoomPort(ILogger logger, string playerName, string playerId, Session.Contracts.RoomId roomId, int port);

    [LoggerMessage(EventId = 4115, Level = LogLevel.Information, Message = "Player left room '{RoomId}'.")]
    internal static partial void HandleLeaveRoomAsync_PlayerLeftRoom(ILogger logger, Session.Contracts.RoomId roomId);

}
