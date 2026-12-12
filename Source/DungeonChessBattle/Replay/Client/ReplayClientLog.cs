using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Replay.Client;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class ReplayClientLog
{
    [LoggerMessage(EventId = 7100, Level = LogLevel.Debug, Message = "回放列表服务端侧不可用，仅呈现本地条目: {Status}")]
    internal static partial void GetServerListAsync_Status(ILogger logger, ReplayTransportStatus status);

    [LoggerMessage(EventId = 7101, Level = LogLevel.Warning, Message = "回放列表响应解析失败")]
    internal static partial void TryListAsync_Message(ILogger logger, Exception? exception);

    [LoggerMessage(EventId = 7102, Level = LogLevel.Warning, Message = "回放请求超时: {Url}")]
    internal static partial void GetAsync_Url(ILogger logger, Exception? exception, Uri url);

    [LoggerMessage(EventId = 7103, Level = LogLevel.Warning, Message = "回放请求失败: {Url}")]
    internal static partial void GetAsync_Url_Warning(ILogger logger, Exception? exception, Uri url);

}
