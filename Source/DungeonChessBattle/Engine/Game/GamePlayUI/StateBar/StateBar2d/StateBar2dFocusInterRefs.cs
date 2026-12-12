using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using DungeonChessBattle.Game.GamePlayUI.StateBar.BuffState;
using DungeonChessBattle.Game.GamePlayUI.UserUiSettings;
using SkillProgressBarControl = DungeonChessBattle.Game.GamePlayUI.StateBar.SkillProgressBar.SkillProgressBar;
namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBar2d;

/// <summary>
/// StateBar2d_Focus 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class StateBar2dFocusInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<StateBar2dFocusInterRefs> _logger = ServiceLocator.GetLogger<StateBar2dFocusInterRefs>();

    /// <summary>玩家 UI 设置资源。</summary>
    [Export]
    public PlayerUISettings? PlayerUISettingsRef
    {
        get; set;
    }

    /// <summary>Buff 图标容器组件。</summary>
    [Export]
    public ContainerBuffs? HboxContainerBuffsRef
    {
        get; set;
    }

    /// <summary>血条状态组件。</summary>
    [Export]
    public HpStateBar? PanelFocusStateRef
    {
        get; set;
    }

    /// <summary>施法进度条组件。</summary>
    [Export]
    public SkillProgressBarControl? PanelSkillProgressBarRef
    {
        get; set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (PlayerUISettingsRef == null)
            GamePlayUiLog.Ready_PlayerUISettingsRefAssigned_Error(_logger);
        if (HboxContainerBuffsRef == null)
            GamePlayUiLog.Ready_HboxContainerBuffsRefAssigned(_logger);
        if (PanelFocusStateRef == null)
            GamePlayUiLog.Ready_PanelFocusStateRefAssigned(_logger);
        if (PanelSkillProgressBarRef == null)
            GamePlayUiLog.Ready_PanelSkillProgressBarRefAssigned(_logger);
    }
}
