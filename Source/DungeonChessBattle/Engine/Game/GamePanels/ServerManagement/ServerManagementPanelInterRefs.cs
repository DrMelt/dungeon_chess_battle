using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePanels.ServerManagement;

/// <summary>
/// ServerManagementPanel 的导出引用集合。
/// </summary>
public partial class ServerManagementPanelInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<ServerManagementPanelInterRefs> _logger = ServiceLocator.GetLogger<ServerManagementPanelInterRefs>();

    /// <summary>服务器端口输入框。</summary>
    [Export]
    public LineEdit? PortInput
    {
        get; private set;
    }
    /// <summary>启动服务器按钮。</summary>
    [Export]
    public Button? StartButton
    {
        get; private set;
    }
    /// <summary>停止服务器按钮。</summary>
    [Export]
    public Button? StopButton
    {
        get; private set;
    }
    /// <summary>关闭面板按钮。</summary>
    [Export]
    public Button? CloseButton
    {
        get; private set;
    }
    /// <summary>服务器状态标签。</summary>
    [Export]
    public Label? StatusLabel
    {
        get; private set;
    }
    /// <summary>服务器密码输入框。</summary>
    [Export]
    public LineEdit? PasswordInput
    {
        get; private set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (PortInput == null)
            GamePanelsLog.Ready_PortInputAssigned_Error(_logger);
        if (StartButton == null)
            GamePanelsLog.Ready_StartButtonAssigned(_logger);
        if (StopButton == null)
            GamePanelsLog.Ready_StopButtonAssigned(_logger);
        if (CloseButton == null)
            GamePanelsLog.Ready_CloseButtonAssigned_Error(_logger);
        if (StatusLabel == null)
            GamePanelsLog.Ready_StatusLabelAssigned_Error_4(_logger);
        if (PasswordInput == null)
            GamePanelsLog.Ready_PasswordInputAssigned_Error(_logger);
    }
}
