using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Client;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class ClientLog
{
    [LoggerMessage(EventId = 3100, Level = LogLevel.Debug, Message = "连接状态 {From} -> {To}")]
    internal static partial void SetState_FromTo(ILogger logger, ClientConnectionState from, ClientConnectionState to);

    [LoggerMessage(EventId = 3101, Level = LogLevel.Warning, Message = "忽略房间标识非法的重定向：{RoomId}")]
    internal static partial void ApplyBattleRedirect_RoomId(ILogger logger, string roomId);

    [LoggerMessage(EventId = 3102, Level = LogLevel.Information, Message = "收到战斗重定向: {RoomId} → {Host}:{Port}")]
    internal static partial void ApplyBattleRedirect_RoomIdHostPort(ILogger logger, Session.Contracts.RoomId roomId, string host, int port);

    [LoggerMessage(EventId = 3103, Level = LogLevel.Information, Message = "重连至房间端口: {Host}:{Port}, RoomId={RoomId}")]
    internal static partial void ReconnectToRoom_RoomId(ILogger logger, string host, int port, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 3104, Level = LogLevel.Error, Message = "重连至房间端口失败")]
    internal static partial void ReconnectToRoom_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3105, Level = LogLevel.Warning, Message = "无法自动重连：缺少缓存的房间 ID")]
    internal static partial void AttemptReconnectToRoom_ID(ILogger logger);

    [LoggerMessage(EventId = 3106, Level = LogLevel.Information, Message = "尝试重连到房间 '{RoomId}' (playerId={PlayerId})...")]
    internal static partial void AttemptReconnectToRoom_PlayerId(ILogger logger, Session.Contracts.RoomId roomId, string playerId);

    [LoggerMessage(EventId = 3107, Level = LogLevel.Information, Message = "已连接到 {Host}:{Port}")]
    internal static partial void OnConnectionEstablished_HostPort(ILogger logger, string host, int port);

    [LoggerMessage(EventId = 3108, Level = LogLevel.Information, Message = "连接已断开")]
    internal static partial void OnConnectionLost_Message(ILogger logger);

    [LoggerMessage(EventId = 3109, Level = LogLevel.Warning, Message = "连接超时 ({State}，{Elapsed}s)")]
    internal static partial void HandleConnectTimeout_S(ILogger logger, ClientConnectionState state, int elapsed);

    [LoggerMessage(EventId = 3110, Level = LogLevel.Debug, Message = "断开连接异常")]
    internal static partial void HandleConnectTimeout_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3111, Level = LogLevel.Warning, Message = "主线程动作执行异常")]
    internal static partial void Update_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3112, Level = LogLevel.Warning, Message = "房间客户端更新异常")]
    internal static partial void Update_Message_Warning(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3113, Level = LogLevel.Warning, Message = "已连接到服务器")]
    internal static partial void Connect_Message(ILogger logger);

    [LoggerMessage(EventId = 3114, Level = LogLevel.Error, Message = "连接失败")]
    internal static partial void Connect_Message_Error(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3115, Level = LogLevel.Debug, Message = "大厅客户端断开异常")]
    internal static partial void Disconnect_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3116, Level = LogLevel.Debug, Message = "房间客户端断开异常")]
    internal static partial void Disconnect_Message_Debug(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3117, Level = LogLevel.Information, Message = "连接已断开")]
    internal static partial void Disconnect_Message_Information(ILogger logger);

    [LoggerMessage(EventId = 3118, Level = LogLevel.Debug, Message = "房间客户端断开异常")]
    internal static partial void LeaveRoom_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 3119, Level = LogLevel.Information, Message = "已离开房间")]
    internal static partial void LeaveRoom_Message_Information(ILogger logger);

    [LoggerMessage(EventId = 3120, Level = LogLevel.Warning, Message = "登入失败: {Error}")]
    internal static partial void WirePersistentEvents_Error(ILogger logger, string? error);

    [LoggerMessage(EventId = 3121, Level = LogLevel.Warning, Message = "重连失败: {Error}")]
    internal static partial void WirePersistentEvents_Error_Warning(ILogger logger, string error);

    [LoggerMessage(EventId = 3122, Level = LogLevel.Information, Message = "房间连接意外断开，尝试自动重连...")]
    internal static partial void WirePersistentEvents_Message(ILogger logger);

}
