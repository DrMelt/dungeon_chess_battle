using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Battle.Contracts.ValueObjects;
using DungeonChessBattle.Game.Contracts.Display;

namespace DungeonChessBattle.Game.Display.Registry;

/// <summary>
/// 展示注册表：<see cref="IDisplayRegistry"/> 条目读面与 <see cref="IDisplayRegistrar"/> 条目写面的实现。
/// 条目数据同键后写覆盖，未声明字段沿用被覆盖者。
/// 装配在启动期单线程完成，之后只读查询，无锁。
/// </summary>
public sealed class DisplayRegistry : IDisplayRegistrar, IDisplayRegistry
{
    private readonly Dictionary<SkillKeyId, SkillDisplay> _skills = [];
    private readonly Dictionary<BuffTypeId, BuffDisplay> _buffs = [];
    private readonly Dictionary<UnitConfigKey, UnitDisplay> _units = [];
    private readonly Dictionary<DungeonKeyId, DungeonDisplay> _dungeons = [];

    /// <inheritdoc/>
    public void RegisterSkill(SkillDisplay display)
    {
        if (display.SkillId.IsDefault)
            return;
        _skills[display.SkillId] = _skills.TryGetValue(display.SkillId, out var prev)
            ? prev.Merge(display)
            : display;
    }

    /// <inheritdoc/>
    public void RegisterBuff(BuffDisplay display)
    {
        if (display.BuffTypeId.IsDefault)
            return;
        _buffs[display.BuffTypeId] = _buffs.TryGetValue(display.BuffTypeId, out var prev)
            ? prev.Merge(display)
            : display;
    }

    /// <inheritdoc/>
    public void RegisterUnit(UnitDisplay display)
    {
        if (display.ConfigKey.IsDefault)
            return;
        _units[display.ConfigKey] = _units.TryGetValue(display.ConfigKey, out var prev)
            ? prev.Merge(display)
            : display;
    }

    /// <inheritdoc/>
    public void RegisterDungeon(DungeonDisplay display)
    {
        if (display.DungeonKey.IsDefault)
            return;
        _dungeons[display.DungeonKey] = _dungeons.TryGetValue(display.DungeonKey, out var prev)
            ? prev.Merge(display)
            : display;
    }

    /// <inheritdoc/>
    public SkillDisplay? GetSkill(SkillKeyId skillId) => _skills.GetValueOrDefault(skillId);

    /// <inheritdoc/>
    public BuffDisplay? GetBuff(BuffTypeId buffTypeId) => _buffs.GetValueOrDefault(buffTypeId);

    /// <inheritdoc/>
    public DungeonDisplay? GetDungeon(DungeonKeyId dungeonKey) => _dungeons.GetValueOrDefault(dungeonKey);

    /// <inheritdoc/>
    public UnitDisplay? GetUnit(UnitConfigKey configKey) => _units.GetValueOrDefault(configKey);
}
