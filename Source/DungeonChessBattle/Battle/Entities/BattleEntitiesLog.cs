using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Battle.Entities;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class BattleEntitiesLog
{
    [LoggerMessage(EventId = 1400, Level = LogLevel.Information, Message = "{Message}")]
    internal static partial void Information(ILogger logger, string message);

    [LoggerMessage(EventId = 1401, Level = LogLevel.Warning, Message = "{Message}")]
    internal static partial void Warning(ILogger logger, string message);

    [LoggerMessage(EventId = 1402, Level = LogLevel.Error, Message = "{Message}")]
    internal static partial void Error(ILogger logger, string message);

}
