using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using ModRowListControl = DungeonChessBattle.Game.GamePanels.ModManagement.ModRowList.ModRowList;
namespace DungeonChessBattle.Game.GamePanels.ModManagement;

/// <summary>
/// ModManagementPanel 的导出引用集合。
/// </summary>
public partial class ModManagementPanelInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<ModManagementPanelInterRefs> _logger = ServiceLocator.GetLogger<ModManagementPanelInterRefs>();

    /// <summary>mod 行列表，封装行卡片挂载与空态提示的自动显隐。</summary>
    [Export]
    public ModRowListControl? ModRowList
    {
        get; private set;
    }
    /// <summary>面板摘要标签：状态主体、装载错误与操作提示一体，置于列表下方。</summary>
    [Export]
    public Label? StatusLabel
    {
        get; private set;
    }
    /// <summary>重新扫描 mods 目录按钮。</summary>
    [Export]
    public Button? RescanButton
    {
        get; private set;
    }
    /// <summary>打开 mods 目录按钮。</summary>
    [Export]
    public Button? OpenFolderButton
    {
        get; private set;
    }
    /// <summary>关闭面板按钮。</summary>
    [Export]
    public Button? CloseButton
    {
        get; private set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (ModRowList == null)
            GamePanelsLog.Ready_ModRowListAssigned(_logger);
        if (StatusLabel == null)
            GamePanelsLog.Ready_StatusLabelAssigned_Error(_logger);
        if (RescanButton == null)
            GamePanelsLog.Ready_RescanButtonAssigned(_logger);
        if (OpenFolderButton == null)
            GamePanelsLog.Ready_OpenFolderButtonAssigned(_logger);
        if (CloseButton == null)
            GamePanelsLog.Ready_CloseButtonAssigned(_logger);
    }
}
