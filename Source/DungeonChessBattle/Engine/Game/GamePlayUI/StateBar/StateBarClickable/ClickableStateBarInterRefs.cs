using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using DungeonChessBattle.Game.GamePlayUI.StateBar.BuffState;
using DungeonChessBattle.Game.GamePlayUI.StateBar.StateBar2d;
using SkillProgressBarControl = DungeonChessBattle.Game.GamePlayUI.StateBar.SkillProgressBar.SkillProgressBar;
namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBarClickable;

/// <summary>
/// ClickableStateBar 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class ClickableStateBarInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<ClickableStateBarInterRefs> _logger = ServiceLocator.GetLogger<ClickableStateBarInterRefs>();

    /// <summary>Buff 图标容器组件。</summary>
    [Export]
    public ContainerBuffs? ContainerBuffsRef
    {
        get; set;
    }

    /// <summary>悬停高亮外框。</summary>
    [Export]
    public Panel? OutlineRef
    {
        get; set;
    }

    /// <summary>血条状态组件。</summary>
    [Export]
    public HpStateBar? HpStateBarRef
    {
        get; set;
    }

    /// <summary>施法进度条组件。</summary>
    [Export]
    public SkillProgressBarControl? SkillProgressBarRef
    {
        get; set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (ContainerBuffsRef == null)
            GamePlayUiLog.Ready_ContainerBuffsRefAssigned(_logger);
        if (OutlineRef == null)
            GamePlayUiLog.Ready_OutlineRefAssigned(_logger);
        if (HpStateBarRef == null)
            GamePlayUiLog.Ready_HpStateBarRefAssigned(_logger);
        if (SkillProgressBarRef == null)
            GamePlayUiLog.Ready_SkillProgressBarRefAssigned(_logger);
    }
}
