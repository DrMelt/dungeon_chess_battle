using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.MainScene;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class MainSceneLog
{
    [LoggerMessage(EventId = 2700, Level = LogLevel.Information, Message = "_Ready Initialized.")]
    internal static partial void Ready_ReadyInitialized(ILogger logger);

    [LoggerMessage(EventId = 2701, Level = LogLevel.Error, Message = "_frontUI is not assigned!")]
    internal static partial void ValidateExports_FrontUIAssigned(ILogger logger);

    [LoggerMessage(EventId = 2702, Level = LogLevel.Error, Message = "_battleAssembleScene is not assigned!")]
    internal static partial void ValidateExports_BattleAssembleSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2703, Level = LogLevel.Error, Message = "_replayAssembleScene is not assigned!")]
    internal static partial void ValidateExports_ReplayAssembleSceneAssigned(ILogger logger);

    [LoggerMessage(EventId = 2704, Level = LogLevel.Information, Message = "Battle started for room: {RoomId}")]
    internal static partial void OnBattleStarted_BattleStartedRoom(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2705, Level = LogLevel.Information, Message = "Entered battle.")]
    internal static partial void OnBattleStarted_EnteredBattle(ILogger logger);

    [LoggerMessage(EventId = 2706, Level = LogLevel.Information, Message = "Exited battle.")]
    internal static partial void ExitBattle_ExitedBattle(ILogger logger);

    [LoggerMessage(EventId = 2707, Level = LogLevel.Information, Message = "战斗会话终结，退出战斗。")]
    internal static partial void OnBattleSessionLost_Message(ILogger logger);

    [LoggerMessage(EventId = 2708, Level = LogLevel.Warning, Message = "回放已在进行中，忽略重复启动。")]
    internal static partial void StartReplay_Message(ILogger logger);

}
