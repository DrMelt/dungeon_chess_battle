using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using UnitSelectPanelControl = DungeonChessBattle.Game.GamePanels.RoomPreparation.UnitSelectPanel.UnitSelectPanel;
namespace DungeonChessBattle.Game.GamePanels.RoomPreparation;

/// <summary>
/// RoomPreparation 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class RoomPreparationInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<RoomPreparationInterRefs> _logger = ServiceLocator.GetLogger<RoomPreparationInterRefs>();

    /// <summary>房间副标题：房主标签。</summary>
    [ExportGroup("Labels")]
    [Export]
    public Label? HostLabel
    {
        get; private set;
    }
    /// <summary>房间副标题：副本键标签，显示客户端映射表解析的副本名。</summary>
    [Export]
    public Label? DungeonNameLabel
    {
        get; private set;
    }
    /// <summary>房间副标题：人数标签。</summary>
    [Export]
    public Label? PlayersLabel
    {
        get; private set;
    }
    /// <summary>操作状态提示标签。</summary>
    [Export]
    public Label? StatusLabel
    {
        get; private set;
    }
    /// <summary>房间描述信息标签。</summary>
    [Export]
    public Label? InfoLabel
    {
        get; private set;
    }
    /// <summary>打开单位选择面板按钮。</summary>
    [ExportGroup("Buttons")]
    [Export]
    public Button? SelectUnitButton
    {
        get; private set;
    }
    /// <summary>取消当前已选单位按钮。</summary>
    [Export]
    public Button? RemoveUnitButton
    {
        get; private set;
    }
    /// <summary>开始战斗按钮。</summary>
    [Export]
    public Button? StartBattleButton
    {
        get; private set;
    }
    /// <summary>返回大厅按钮。</summary>
    [Export]
    public Button? BackButton
    {
        get; private set;
    }
    /// <summary>已选单位卡片网格容器。</summary>
    [ExportGroup("Containers")]
    [Export]
    public GridContainer? UnitCardGrid
    {
        get; private set;
    }
    /// <summary>单位选择面板引用。</summary>
    [ExportGroup("Panels")]
    [Export]
    public UnitSelectPanelControl? UnitSelectPanel
    {
        get; private set;
    }
    /// <summary>单个单位卡片使用的场景资源。</summary>
    [ExportGroup("Scene Resources")]
    [Export]
    public PackedScene? UnitCardScene
    {
        get; private set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (HostLabel == null)
            GamePanelsLog.Ready_HostLabelAssigned_Error(_logger);
        if (DungeonNameLabel == null)
            GamePanelsLog.Ready_DungeonNameLabelAssigned(_logger);
        if (PlayersLabel == null)
            GamePanelsLog.Ready_PlayersLabelAssigned_Error(_logger);
        if (StatusLabel == null)
            GamePanelsLog.Ready_StatusLabelAssigned_Error_3(_logger);
        if (InfoLabel == null)
            GamePanelsLog.Ready_InfoLabelAssigned(_logger);
        if (SelectUnitButton == null)
            GamePanelsLog.Ready_SelectUnitButtonAssigned(_logger);
        if (RemoveUnitButton == null)
            GamePanelsLog.Ready_RemoveUnitButtonAssigned(_logger);
        if (StartBattleButton == null)
            GamePanelsLog.Ready_StartBattleButtonAssigned(_logger);
        if (BackButton == null)
            GamePanelsLog.Ready_BackButtonAssigned_Error(_logger);
        if (UnitCardGrid == null)
            GamePanelsLog.Ready_UnitCardGridAssigned(_logger);
        if (UnitSelectPanel == null)
            GamePanelsLog.Ready_UnitSelectPanelAssigned(_logger);
        if (UnitCardScene == null)
            GamePanelsLog.Ready_UnitCardSceneAssigned(_logger);
    }
}
