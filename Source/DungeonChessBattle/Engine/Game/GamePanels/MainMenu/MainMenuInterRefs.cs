using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePanels.MainMenu;

/// <summary>
/// MainMenu 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class MainMenuInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<MainMenuInterRefs> _logger = ServiceLocator.GetLogger<MainMenuInterRefs>();

    /// <summary>服务器地址输入框。</summary>
    [Export]
    public LineEdit? HostInput
    {
        get; private set;
    }
    /// <summary>服务器端口输入框。</summary>
    [Export]
    public LineEdit? PortInput
    {
        get; private set;
    }
    /// <summary>连接服务器按钮。</summary>
    [Export]
    public Button? ConnectButton
    {
        get; private set;
    }
    /// <summary>打开服务器管理面板按钮。</summary>
    [Export]
    public Button? ServerManageButton
    {
        get; private set;
    }
    /// <summary>打开 mod 管理面板按钮。</summary>
    [Export]
    public Button? ModManageButton
    {
        get; private set;
    }
    /// <summary>连接状态提示标签。</summary>
    [Export]
    public Label? StatusLabel
    {
        get; private set;
    }
    /// <summary>用户名输入框。</summary>
    [Export]
    public LineEdit? UserNameInput
    {
        get; private set;
    }
    /// <summary>密码输入框。</summary>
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
        if (HostInput == null)
            GamePanelsLog.Ready_HostInputAssigned(_logger);
        if (PortInput == null)
            GamePanelsLog.Ready_PortInputAssigned(_logger);
        if (ConnectButton == null)
            GamePanelsLog.Ready_ConnectButtonAssigned(_logger);
        if (ServerManageButton == null)
            GamePanelsLog.Ready_ServerManageButtonAssigned(_logger);
        if (ModManageButton == null)
            GamePanelsLog.Ready_ModManageButtonAssigned(_logger);
        if (StatusLabel == null)
            GamePanelsLog.Ready_StatusLabelAssigned(_logger);
        if (UserNameInput == null)
            GamePanelsLog.Ready_UserNameInputAssigned(_logger);
        if (PasswordInput == null)
            GamePanelsLog.Ready_PasswordInputAssigned(_logger);
    }
}
