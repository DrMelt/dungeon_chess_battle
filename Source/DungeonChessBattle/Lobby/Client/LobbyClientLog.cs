using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Lobby.Client;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class LobbyClientLog
{
    [LoggerMessage(EventId = 4200, Level = LogLevel.Warning, Message = "连接大厅失败")]
    internal static partial void StartAsync_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 4201, Level = LogLevel.Warning, Message = "请求失败")]
    internal static partial void FireAndForget_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 4202, Level = LogLevel.Warning, Message = "创建房间失败: {Error}")]
    internal static partial void RequestCreateRoom_Error(ILogger logger, string? error);

    [LoggerMessage(EventId = 4203, Level = LogLevel.Warning, Message = "创建房间回包房间标识非法：{RoomId}")]
    internal static partial void RequestCreateRoom_RoomId(ILogger logger, string roomId);

    [LoggerMessage(EventId = 4204, Level = LogLevel.Warning, Message = "加入房间失败: {Error}")]
    internal static partial void RequestJoinRoom_Error(ILogger logger, string? error);

    [LoggerMessage(EventId = 4205, Level = LogLevel.Warning, Message = "加入房间回包房间标识非法：{RoomId}")]
    internal static partial void RequestJoinRoom_RoomId(ILogger logger, string roomId);

    [LoggerMessage(EventId = 4206, Level = LogLevel.Warning, Message = "丢弃房间标识非法的快照：{RoomId}")]
    internal static partial void HandleRoomSnapshot_RoomId(ILogger logger, string roomId);

}
