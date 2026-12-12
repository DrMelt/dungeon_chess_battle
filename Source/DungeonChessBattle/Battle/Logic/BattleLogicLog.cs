using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Battle.Logic;

/// <summary>模块日志消息声明，方法由 LoggerMessage 源生成器实现。</summary>
internal static partial class BattleLogicLog
{
    [LoggerMessage(EventId = 1500, Level = LogLevel.Error, Message = "仇恨效果未落账：持有者 {HolderUnitId}，操作 {Op}，{Reason}")]
    internal static partial void Tick_HolderUnitIdOpReason(ILogger logger, Contracts.Combat.UnitId holderUnitId, Contracts.Combat.HateEffectOp op, string reason);

    [LoggerMessage(EventId = 1501, Level = LogLevel.Error, Message = "Buff 效果结算失败：单位 {UnitId}，Buff {BuffTypeId}，{Reason}")]
    internal static partial void TickBuffs_Buff(ILogger logger, Contracts.Combat.UnitId unitId, Contracts.ValueObjects.BuffTypeId buffTypeId, string reason);

    [LoggerMessage(EventId = 1502, Level = LogLevel.Error, Message = "技能结算失败：施法者 {CasterUnitId}，技能 {SkillId}，{Reason}")]
    internal static partial void ResolveCast_CasterUnitIdSkillIdReason(ILogger logger, Contracts.Combat.UnitId casterUnitId, Contracts.Combat.SkillKeyId skillId, string reason);

}
