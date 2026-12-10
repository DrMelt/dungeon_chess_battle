using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Battle.Contracts.Events;
using DungeonChessBattle.Battle.Contracts.ValueObjects;
using ErrorOr;

namespace DungeonChessBattle.Battle.Entities.SyncData;

/// <summary>
/// 领域战斗事件与 SyncBattleEvent 的双向映射，事件类型 tag 与槽位语义唯一权威来源。
/// 服务端编码整帧事件日志，客户端解码回领域事件；新增领域事件类型只需补充本类 tag 与映射。
/// 编码遇未登记的事件类型以错误返回，解码遇未知 tag 返回 null，两者都由调用方跳过，网络协议向前兼容。
/// tag 只增不改不复用：7 随单位死亡事件一并退役，死亡由生命值派生。
/// </summary>
public static class BattleEventCoder
{
    /// <summary>单位受到伤害。</summary>
    public const byte TypeDamage = 1;

    /// <summary>单位接受治疗。</summary>
    public const byte TypeHeal = 2;

    /// <summary>仇恨修改请求。</summary>
    public const byte TypeHateRequested = 3;

    /// <summary>单位获得 Buff。</summary>
    public const byte TypeBuffApplied = 4;

    /// <summary>单位失去 Buff。</summary>
    public const byte TypeBuffExpired = 5;

    /// <summary>技能读条完成并结算。</summary>
    public const byte TypeCastCompleted = 6;

    /// <summary>技能开始读条施法。</summary>
    public const byte TypeCastStarted = 8;

    /// <summary>施法读条被主动取消，含移动打断。</summary>
    public const byte TypeCastCanceled = 9;

    /// <summary>编码单个领域事件；未登记映射的事件类型以错误返回，由调用方按丢弃处理。</summary>
    public static ErrorOr<SyncBattleEvent> Encode(IBattleEvent evt)
    {
        return evt switch
        {
            DamageOccurred d => new SyncBattleEvent
            {
                Type = TypeDamage,
                A = d.SourceUnitId,
                B = d.TargetUnitId,
                C = (byte)d.DamageType,
                Value = d.AppliedDamage,
            },
            HealOccurred h => new SyncBattleEvent
            {
                Type = TypeHeal,
                A = h.SourceUnitId,
                B = h.TargetUnitId,
                Value = h.ActualHeal,
            },
            HateRequested hr => new SyncBattleEvent
            {
                Type = TypeHateRequested,
                A = hr.HolderUnitId,
                B = hr.SourceUnitId,
                C = (byte)hr.Op,
                Value = hr.Value,
            },
            BuffApplied ba => new SyncBattleEvent
            {
                Type = TypeBuffApplied,
                A = ba.TargetUnitId,
                C = (ushort)ba.StackCount,
                Key = ba.BuffTypeId.Value,
            },
            BuffExpired be => new SyncBattleEvent { Type = TypeBuffExpired, A = be.TargetUnitId, Key = be.BuffTypeId.Value },
            CastCompleted cc => new SyncBattleEvent
            {
                Type = TypeCastCompleted,
                A = cc.CasterUnitId,
                C = cc.TargetUnitId?.Value ?? 0,
                Key = cc.SkillId.Id,
            },
            CastStarted cs => new SyncBattleEvent
            {
                Type = TypeCastStarted,
                A = cs.CasterUnitId,
                C = cs.TargetUnitId?.Value ?? 0,
                Key = cs.SkillId.Id,
            },
            CastCanceled ccl => new SyncBattleEvent
            {
                Type = TypeCastCanceled,
                A = ccl.CasterUnitId,
                Key = ccl.SkillId.Id,
            },
            _ => BattleEventErrors.UnknownType(evt.GetType().Name),
        };
    }

    /// <summary>解码单个同步事件为领域事件；未知 tag 或字符串身份键非法返回 null，由调用方按丢弃处理。</summary>
    public static IBattleEvent? Decode(SyncBattleEvent e)
    {
        if ((e.Type is TypeCastStarted or TypeCastCompleted or TypeCastCanceled)
            && !IsUsableKey(e.Key, SkillKeyId.MaxKeyLength))
            return null;
        if (e.Type is TypeBuffApplied or TypeBuffExpired && !IsUsableKey(e.Key, BuffTypeId.MaxLength))
            return null;
        return e.Type switch
        {
            TypeDamage => new DamageOccurred(e.A, e.B, e.Value, (DamageType)e.C),
            TypeHeal => new HealOccurred(e.A, e.B, e.Value),
            TypeHateRequested => new HateRequested(e.A, e.B, (HateEffectOp)e.C, e.Value),
            TypeBuffApplied => new BuffApplied(e.A, new BuffTypeId(e.Key), e.C),
            TypeBuffExpired => new BuffExpired(e.A, new BuffTypeId(e.Key)),
            TypeCastCompleted => new CastCompleted(e.A, new SkillKeyId(e.Key), e.C == 0 ? null : new UnitId(e.C)),
            TypeCastStarted => new CastStarted(e.A, new SkillKeyId(e.Key), e.C == 0 ? null : new UnitId(e.C)),
            TypeCastCanceled => new CastCanceled(e.A, new SkillKeyId(e.Key)),
            _ => null,
        };
    }

    /// <summary>字符串身份键是否可用：非空且长度不超该类型键的上限。</summary>
    private static bool IsUsableKey(string? key, ushort maxLength) =>
        !string.IsNullOrEmpty(key) && key.Length <= maxLength;
}
