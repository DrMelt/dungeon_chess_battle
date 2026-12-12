using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

using DungeonChessBattle.Game.GamePlayUI.UserInterface;
using DungeonChessBattle.Game.GamePlayUI.UserUiSettings;
namespace DungeonChessBattle.Game.Effects.TargetMark;

/// <summary>
/// 目标标记节点的资源引用集合，用于集中管理场景中引用的 UI 资源与贴花。
/// </summary>
public partial class Node3dTargetMarkInterRefs : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<Node3dTargetMarkInterRefs> _logger = ServiceLocator.GetLogger<Node3dTargetMarkInterRefs>();

    /// <summary>
    /// 玩家界面资源。
    /// </summary>
    [Export]
    public PlayerInterfaceRes? PlayerInterfaceRes
    {
        get; private set;
    }

    /// <summary>
    /// 目标标记贴花引用。
    /// </summary>
    [Export]
    public Decal? TargetDecalRef
    {
        get; private set;
    }

    /// <summary>
    /// 玩家 UI 设置资源，提供友方、中立、敌方阵营颜色。
    /// </summary>
    [Export]
    public PlayerUISettings? PlayerUISettingsRes
    {
        get; private set;
    }

    /// <summary>
    /// 节点就绪时校验关键导出引用是否已赋值。
    /// </summary>
    public override void _Ready()
    {
        if (PlayerInterfaceRes == null)
            GamePresentationLog.Ready_PlayerInterfaceResAssigned(_logger);
        if (TargetDecalRef == null)
            GamePresentationLog.Ready_TargetDecalRefAssigned(_logger);
        if (PlayerUISettingsRes == null)
            GamePresentationLog.Ready_PlayerUISettingsResAssigned(_logger);
    }
}
