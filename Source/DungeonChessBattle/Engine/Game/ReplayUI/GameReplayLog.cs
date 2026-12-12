using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.ReplayUI;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GameReplayLog
{
    [LoggerMessage(EventId = 2500, Level = LogLevel.Error, Message = "回放引擎构建失败：{Reason}")]
    internal static partial void LoadReplay_Reason(ILogger logger, string reason);

    [LoggerMessage(EventId = 2501, Level = LogLevel.Information, Message = "回放加载完成：{RoomId}，单位 {UnitCount}")]
    internal static partial void LoadReplay_RoomIdUnitCount(ILogger logger, string roomId, int unitCount);

    [LoggerMessage(EventId = 2502, Level = LogLevel.Error, Message = "ReplayHudInterRefs node not found.")]
    internal static partial void Ready_ReplayHudInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2503, Level = LogLevel.Error, Message = "PlayButton is not assigned!")]
    internal static partial void Ready_PlayButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2504, Level = LogLevel.Error, Message = "SpeedButton is not assigned!")]
    internal static partial void Ready_SpeedButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2505, Level = LogLevel.Error, Message = "ExitButton is not assigned!")]
    internal static partial void Ready_ExitButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2506, Level = LogLevel.Error, Message = "ProgressSlider is not assigned!")]
    internal static partial void Ready_ProgressSliderAssigned(ILogger logger);

    [LoggerMessage(EventId = 2507, Level = LogLevel.Error, Message = "TimeLabel is not assigned!")]
    internal static partial void Ready_TimeLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2508, Level = LogLevel.Error, Message = "ReplayInputPanelInterRefs node not found.")]
    internal static partial void Ready_ReplayInputPanelInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2509, Level = LogLevel.Error, Message = "ListLabel is not assigned!")]
    internal static partial void Ready_ListLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2510, Level = LogLevel.Error, Message = "CounterLabel is not assigned!")]
    internal static partial void Ready_CounterLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2511, Level = LogLevel.Error, Message = "PrevButton is not assigned!")]
    internal static partial void Ready_PrevButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2512, Level = LogLevel.Error, Message = "NextButton is not assigned!")]
    internal static partial void Ready_NextButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2513, Level = LogLevel.Error, Message = "ReplayItemInterRefs node not found.")]
    internal static partial void Ready_ReplayItemInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2514, Level = LogLevel.Error, Message = "InfoLabel is not assigned!")]
    internal static partial void Ready_InfoLabelAssigned(ILogger logger);

    [LoggerMessage(EventId = 2515, Level = LogLevel.Error, Message = "ActionButton is not assigned!")]
    internal static partial void Ready_ActionButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2516, Level = LogLevel.Error, Message = "PlayButton is not assigned!")]
    internal static partial void Ready_PlayButtonAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2517, Level = LogLevel.Error, Message = "ReplayPanelInterRefs node not found.")]
    internal static partial void Ready_ReplayPanelInterRefsNodeFound(ILogger logger);

    [LoggerMessage(EventId = 2518, Level = LogLevel.Error, Message = "回放装配根未注入，播放不可用。")]
    internal static partial void Ready_Message(ILogger logger);

    [LoggerMessage(EventId = 2519, Level = LogLevel.Warning, Message = "回放本地副本无法读取或版本不兼容，无法启动: {RoomId}（{Status}）")]
    internal static partial void OnPlayPressed_RoomIdStatus(ILogger logger, string roomId, Services.ReplayGateStatus status);

    [LoggerMessage(EventId = 2520, Level = LogLevel.Error, Message = "ReplayListContainer is not assigned!")]
    internal static partial void Ready_ReplayListContainerAssigned(ILogger logger);

    [LoggerMessage(EventId = 2521, Level = LogLevel.Error, Message = "ReplayItemScene is not assigned!")]
    internal static partial void Ready_ReplayItemSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2522, Level = LogLevel.Error, Message = "RefreshButton is not assigned!")]
    internal static partial void Ready_RefreshButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2523, Level = LogLevel.Error, Message = "CloseButton is not assigned!")]
    internal static partial void Ready_CloseButtonAssigned(ILogger logger);

    [LoggerMessage(EventId = 2524, Level = LogLevel.Error, Message = "StatusLabel is not assigned!")]
    internal static partial void Ready_StatusLabelAssigned(ILogger logger);

}
