using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.Modding.Manager;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GameModdingLog
{
    [LoggerMessage(EventId = 2900, Level = LogLevel.Information, Message = "展示装配开始：启用 {Count} 个 mod，展示声明不可用 {Blocked} 个")]
    internal static partial void Assemble_Mod(ILogger logger, int count, int blocked);

    [LoggerMessage(EventId = 2901, Level = LogLevel.Error, Message = "展示装配失败：{ModId}：{Reason}")]
    internal static partial void LogDisplayFailed_ModIdReason(ILogger logger, string modId, string reason);

    [LoggerMessage(EventId = 2902, Level = LogLevel.Information, Message = "重扫 mod 目录：启用 {Enabled} 个，停用 {Disabled} 个，拒载 {Rejected} 个")]
    internal static partial void Rescan_Mod(ILogger logger, int enabled, int disabled, int rejected);

    [LoggerMessage(EventId = 2903, Level = LogLevel.Warning, Message = "{ModId} 不在当前扫描结果内，启停未落盘")]
    internal static partial void SetEnabled_ModId(ILogger logger, string modId);

    [LoggerMessage(EventId = 2904, Level = LogLevel.Error, Message = "启用集不可读，启停未落盘：{Reason}")]
    internal static partial void SetEnabled_Reason(ILogger logger, string reason);

    [LoggerMessage(EventId = 2905, Level = LogLevel.Error, Message = "启用集写入失败，启停未落盘：{Reason}")]
    internal static partial void SetEnabled_Reason_Error(ILogger logger, string reason);

    [LoggerMessage(EventId = 2906, Level = LogLevel.Information, Message = "mod {ModId} 已{Action}，装配是一次性的，重启进程后生效")]
    internal static partial void SetEnabled_Mod(ILogger logger, string modId, string action);

    [LoggerMessage(EventId = 2907, Level = LogLevel.Error, Message = "展示声明读取失败：{ModId}：{Reason}")]
    internal static partial void Read_ModIdReason(ILogger logger, string modId, string reason);

}
