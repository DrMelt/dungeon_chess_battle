using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GamePresentationLog
{
    [LoggerMessage(EventId = 2800, Level = LogLevel.Error, Message = "PlayerInterfaceRes is not assigned!")]
    internal static partial void Ready_PlayerInterfaceResAssigned(ILogger logger);

    [LoggerMessage(EventId = 2801, Level = LogLevel.Error, Message = "TargetDecalRef is not assigned!")]
    internal static partial void Ready_TargetDecalRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2802, Level = LogLevel.Error, Message = "PlayerUISettingsRes is not assigned!")]
    internal static partial void Ready_PlayerUISettingsResAssigned(ILogger logger);

    [LoggerMessage(EventId = 2803, Level = LogLevel.Error, Message = "_sessionRef is not assigned!")]
    internal static partial void Ready_SessionRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2804, Level = LogLevel.Error, Message = "_targetMarkPackedScene is not assigned!")]
    internal static partial void Ready_TargetMarkPackedSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2805, Level = LogLevel.Debug, Message = "Mark unit={UnitId}: visible={Visible}, radius={Radius}")]
    internal static partial void UpdateMark_MarkUnitVisibleRadius(ILogger logger, Battle.Contracts.Combat.UnitId unitId, bool visible, float radius);

    [LoggerMessage(EventId = 2806, Level = LogLevel.Warning, Message = "[UnitTargetMarks] 阵营关系未知，目标标记着色置灰。")]
    internal static partial void UpdateMark_UnitTargetMarks(ILogger logger);

    [LoggerMessage(EventId = 2807, Level = LogLevel.Error, Message = "范围提示场景根未实现 IRectRangeHint，已回收：{ScenePath}")]
    internal static partial void ShowRangeHint_IRectRangeHint(ILogger logger, string scenePath);

    [LoggerMessage(EventId = 2808, Level = LogLevel.Error, Message = "_sessionRef is not assigned!")]
    internal static partial void Ready_SessionRefAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2809, Level = LogLevel.Error, Message = "UnitMeshInstanceRef is not assigned!")]
    internal static partial void Ready_UnitMeshInstanceRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2810, Level = LogLevel.Error, Message = "UnitShowAreaRef is not assigned!")]
    internal static partial void Ready_UnitShowAreaRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2811, Level = LogLevel.Error, Message = "unitShowRef is not assigned!")]
    internal static partial void Ready_UnitShowRefAssigned(ILogger logger);

}
