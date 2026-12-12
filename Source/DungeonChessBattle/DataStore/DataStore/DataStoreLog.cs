using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Server.DataStore;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class DataStoreLog
{
    [LoggerMessage(EventId = 6100, Level = LogLevel.Information, Message = "Room '{RoomId}' registered (prepare), HasPassword={HasPwd}")]
    internal static partial void TryRegisterRoom_RoomRegisteredPrepareHasPassword(ILogger logger, Session.Contracts.RoomId roomId, bool hasPwd);

    [LoggerMessage(EventId = 6101, Level = LogLevel.Information, Message = "Room '{RoomId}' registered with host '{Host}' (atomic)")]
    internal static partial void TryRegisterRoomWithHost_RoomRegisteredHostAtomic(ILogger logger, Session.Contracts.RoomId roomId, string host);

    [LoggerMessage(EventId = 6102, Level = LogLevel.Information, Message = "Host of room '{RoomId}' transferred to '{NewHost}' (old host '{OldHost}' left).")]
    internal static partial void RemovePlayerByConnection_HostRoomTransferredOld(ILogger logger, Session.Contracts.RoomId roomId, string newHost, string oldHost);

    [LoggerMessage(EventId = 6103, Level = LogLevel.Information, Message = "Room '{RoomId}' removed (last player '{Player}' left).")]
    internal static partial void RemovePlayerByConnection_RoomRemovedLastPlayer(ILogger logger, Session.Contracts.RoomId roomId, string player);

    [LoggerMessage(EventId = 6104, Level = LogLevel.Information, Message = "Player '{Player}' removed from room '{RoomId}' (disconnected)")]
    internal static partial void RemovePlayerByConnection_PlayerRemovedRoomDisconnected(ILogger logger, string player, Session.Contracts.RoomId roomId);

}
