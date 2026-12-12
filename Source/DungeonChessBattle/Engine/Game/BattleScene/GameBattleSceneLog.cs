using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.BattleScene;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class GameBattleSceneLog
{
    [LoggerMessage(EventId = 2600, Level = LogLevel.Information, Message = "Battle entered: {RoomId}")]
    internal static partial void EnterBattle_BattleEntered(ILogger logger, Session.Contracts.RoomId roomId);

    [LoggerMessage(EventId = 2601, Level = LogLevel.Information, Message = "战斗中止，本地内容与服务端不一致：{RoomId}（{Reason}）")]
    internal static partial void OnContentMismatch_RoomIdReason(ILogger logger, Session.Contracts.RoomId roomId, string reason);

    [LoggerMessage(EventId = 2602, Level = LogLevel.Information, Message = "Battle finished detected via LES sync.")]
    internal static partial void DeferredBattlePhase_BattleFinishedDetectedVia(ILogger logger);

    [LoggerMessage(EventId = 2603, Level = LogLevel.Error, Message = "playerInterfaceResRef is not assigned!")]
    internal static partial void Ready_PlayerInterfaceResRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2604, Level = LogLevel.Error, Message = "sessionRef is not assigned!")]
    internal static partial void Ready_SessionRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2605, Level = LogLevel.Error, Message = "cameraRef is not assigned!")]
    internal static partial void Ready_CameraRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2606, Level = LogLevel.Warning, Message = "sessionRef is not assigned!")]
    internal static partial void UnhandledInput_SessionRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2607, Level = LogLevel.Debug, Message = "Clicked: target={TargetId}, raycastHit={Hit}")]
    internal static partial void UnhandledInput_ClickedTargetRaycastHit(ILogger logger, Battle.Contracts.Combat.UnitId targetId, bool hit);

    [LoggerMessage(EventId = 2608, Level = LogLevel.Warning, Message = "sessionRef is not assigned!")]
    internal static partial void SwitchToNextEnemy_SessionRefAssigned(ILogger logger);

    [LoggerMessage(EventId = 2609, Level = LogLevel.Debug, Message = "SwitchToNextEnemy: no local unit.")]
    internal static partial void SwitchToNextEnemy_SwitchToNextEnemyLocalUnit(ILogger logger);

    [LoggerMessage(EventId = 2610, Level = LogLevel.Debug, Message = "SwitchToNextEnemy: no living enemy targets.")]
    internal static partial void SwitchToNextEnemy_SwitchToNextEnemyLivingEnemyTargets(ILogger logger);

    [LoggerMessage(EventId = 2611, Level = LogLevel.Debug, Message = "SwitchToNextEnemy: -> target={TargetId}")]
    internal static partial void SwitchToNextEnemy_SwitchToNextEnemyTarget(ILogger logger, ushort targetId);

    [LoggerMessage(EventId = 2612, Level = LogLevel.Error, Message = "[BattleSessionContext] 战斗 Running 阶段阵营关系仍未装配（DungeonKey 未同步），技能目标选择与聚焦切换将被拒绝。")]
    internal static partial void OnBattleRunning_BattleSessionContextRunningDungeonKey(ILogger logger);

    [LoggerMessage(EventId = 2613, Level = LogLevel.Error, Message = "_sessionRef is not assigned!")]
    internal static partial void Ready_SessionRefAssigned_Error(ILogger logger);

    [LoggerMessage(EventId = 2614, Level = LogLevel.Warning, Message = "副本 '{DungeonKey}' 无环境场景资源，战场缺少地面与光照。")]
    internal static partial void RebuildEnvironment_DungeonKey(ILogger logger, string dungeonKey);

    [LoggerMessage(EventId = 2615, Level = LogLevel.Error, Message = "playerInterfaceRes is not assigned!")]
    internal static partial void Ready_PlayerInterfaceResAssigned(ILogger logger);

    [LoggerMessage(EventId = 2616, Level = LogLevel.Error, Message = "outLineMeshInstance is not assigned!")]
    internal static partial void Ready_OutLineMeshInstanceAssigned(ILogger logger);

    [LoggerMessage(EventId = 2617, Level = LogLevel.Error, Message = "_sessionRef is not assigned!")]
    internal static partial void Ready_SessionRefAssigned_Error_2(ILogger logger);

    [LoggerMessage(EventId = 2618, Level = LogLevel.Information, Message = "Spawned unit '{UnitName}' at {Position}")]
    internal static partial void SpawnUnit_SpawnedUnit(ILogger logger, string unitName, System.Numerics.Vector2 position);

}
