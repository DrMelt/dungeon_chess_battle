using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBarList;

/// <summary>
/// StateBarList 的导出引用集合，将 [Export] 字段从主脚本分离到独立节点。
/// </summary>
public partial class StateBarListInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<StateBarListInterRefs> _logger = ServiceLocator.GetLogger<StateBarListInterRefs>();

    /// <summary>迷你状态条纵向排列容器。</summary>
    [Export]
    public VBoxContainer? VBoxContainerRef
    {
        get; set;
    }

    /// <summary>迷你状态条使用的场景资源。</summary>
    [Export]
    public PackedScene? ClickableStateBarPKS
    {
        get; set;
    }

    /// <summary>
    /// 节点就绪时校验所有导出引用是否已赋值，缺失时打印错误日志。
    /// </summary>
    public override void _Ready()
    {
        if (VBoxContainerRef == null)
            GamePlayUiLog.Ready_VBoxContainerRefAssigned(_logger);
        if (ClickableStateBarPKS == null)
            GamePlayUiLog.Ready_ClickableStateBarPKSAssigned(_logger);
    }
}
