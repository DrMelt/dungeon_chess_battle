using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using DungeonChessBattle.Game.GamePlayUI.UserUiSettings;
namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBar2d;

/// <summary>
/// HpStateBar 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class HpStateBarInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<HpStateBarInterRefs> _logger = ServiceLocator.GetLogger<HpStateBarInterRefs>();

    /// <summary>玩家 UI 设置资源，用于获取阵营颜色。</summary>
    [Export]
    public PlayerUISettings? PlayerUISettingsRef
    {
        get; set;
    }

    /// <summary>血量进度条。</summary>
    [Export]
    public ProgressBar? ProgressBarRef
    {
        get; set;
    }

    /// <summary>生命/护盾百分比标签。</summary>
    [Export]
    public Label? LabelPercentRef
    {
        get; set;
    }

    /// <summary>生命/护盾数值标签。</summary>
    [Export]
    public Label? LabelCurrentValueRef
    {
        get; set;
    }

    /// <summary>单位名称标签。</summary>
    [Export]
    public Label? LabelObjectNameRef
    {
        get; set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (PlayerUISettingsRef == null)
            GamePlayUiLog.Ready_PlayerUISettingsRefAssigned(_logger);
        if (ProgressBarRef == null)
            GamePlayUiLog.Ready_ProgressBarRefAssigned_Error(_logger);
        if (LabelPercentRef == null)
            GamePlayUiLog.Ready_LabelPercentRefAssigned(_logger);
        if (LabelCurrentValueRef == null)
            GamePlayUiLog.Ready_LabelCurrentValueRefAssigned(_logger);
        if (LabelObjectNameRef == null)
            GamePlayUiLog.Ready_LabelObjectNameRefAssigned(_logger);
    }
}
