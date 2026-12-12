using DungeonChessBattle.Game.BattleScene;
using DungeonChessBattle.Game.GamePanels;
using DungeonChessBattle.Game.ReplayUI;
using DungeonChessBattle.Game.Services;
using DungeonChessBattle.Replay.Format;
using DungeonChessBattle.Session.Contracts;
using ErrorOr;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.MainScene;

/// <summary>
/// 主场景入口脚本，挂载到 MainScene 根节点。
/// 负责服务事件订阅转发、前厅图层显隐仲裁，以及战斗/回放两套完整组装场景的互斥加载与释放：
/// 进入战斗实例化 battle 组装场景（根即 BattleCoordinator），启动回放实例化 replay 组装场景
/// （根即 ReplayCoordinator，自带回放表现），退出即释放，同一时刻至多存在一套。
/// 战斗子系统生命周期编排归 BattleCoordinator，回放引擎生命周期归 ReplayCoordinator，本节点不碰其内部。
/// </summary>
public partial class MainScene : Node
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<MainScene> _logger = ServiceLocator.GetLogger<MainScene>();

    #region Exports

    [Export]
    private Control? _frontUI;

    /// <summary>在线战斗组装场景，根节点为 BattleCoordinator，OnBattleStarted 时实例化。</summary>
    [Export]
    private PackedScene? _battleAssembleScene;

    /// <summary>回放组装场景，根节点为 ReplayCoordinator（自带回放表现），StartReplay 时实例化。</summary>
    [Export]
    private PackedScene? _replayAssembleScene;

    #endregion

    #region State

    /// <summary>前厅图层仲裁，统一收发 FrontUI 容器显隐。</summary>
    private FrontLayer? _frontLayer;

    /// <summary>在场战斗组装场景，未在战斗中为 null。</summary>
    private BattleCoordinator? _battleCoordinator;

    /// <summary>在场回放组装场景，未在回放中为 null。</summary>
    private ReplayCoordinator? _replayCoordinator;

    #endregion

    /// <summary>
    /// 进入场景树：装配 mod 内容。
    /// `_Ready` 自底向上触发，子面板的 `_Ready` 早于主场景的 `_Ready` 取数（GameLobby 就在其 `_Ready`
    /// 里填副本下拉），故装配必须挂在 `_EnterTree`——父节点先于全部子节点进入场景树，这才真是最早时机。
    /// </summary>
    public override void _EnterTree()
    {
        ModManager.EnsureInitialized();
    }

    /// <summary>
    /// 节点就绪：校验导出引用、订阅战斗服务事件、构造前厅图层仲裁。
    /// </summary>
    public override void _Ready()
    {
        ValidateExports();

        // 订阅战斗启动事件（服务层事实源，GameLobby 为纯显示层不桥接）
        ServiceLocator.ClientService.OnBattleStarted += OnBattleStarted;
        // 订阅战斗会话终结事件：重连失败或完全断开时退出战斗
        ServiceLocator.ClientService.OnBattleSessionLost += OnBattleSessionLost;

        _frontLayer = new FrontLayer(_frontUI);

        MainSceneLog.Ready_ReadyInitialized(_logger);
    }

    private void ValidateExports()
    {
        if (_frontUI == null)
            MainSceneLog.ValidateExports_FrontUIAssigned(_logger);
        if (_battleAssembleScene == null)
            MainSceneLog.ValidateExports_BattleAssembleSceneAssigned(_logger);
        if (_replayAssembleScene == null)
            MainSceneLog.ValidateExports_ReplayAssembleSceneAssigned(_logger);
    }

    // =============================================================
    // 进入/退出战斗
    // =============================================================

    /// <summary>进入战斗：加载战斗组装场景并驱动其编排器，首次进入隐藏前厅图层。</summary>
    private void OnBattleStarted(RoomId roomId)
    {
        if (_logger.IsEnabled(LogLevel.Information))
            MainSceneLog.OnBattleStarted_BattleStartedRoom(_logger, roomId);

        bool wasInBattle = _battleCoordinator?.IsInBattle ?? false;
        var coordinator = EnsureBattleAssembly();
        if (coordinator == null)
            return;

        // 重连恢复由 BattleCoordinator.EnterBattle 内部处理（先退出旧绑定再重入）
        coordinator.EnterBattle(roomId);
        if (!wasInBattle)
            _frontLayer?.EnterBattle();

        MainSceneLog.OnBattleStarted_EnteredBattle(_logger);
    }

    /// <summary>战斗组装场景在场则复用，缺席即实例化并挂到本节点下。</summary>
    private BattleCoordinator? EnsureBattleAssembly()
    {
        if (_battleCoordinator != null)
            return _battleCoordinator;
        if (_battleAssembleScene == null)
            return null;

        var assemble = _battleAssembleScene.Instantiate<BattleCoordinator>();
        AddChild(assemble);
        assemble.OnBattleFinished = ExitBattle;
        _battleCoordinator = assemble;
        return assemble;
    }

    /// <summary>退出战斗：解绑编排器、释放战斗组装场景并恢复前厅。</summary>
    private void ExitBattle()
    {
        var coordinator = _battleCoordinator;
        // 幂等保护：战斗结束回调与会话终结可能先后触发，仅首次生效
        if (coordinator == null || !coordinator.IsInBattle)
            return;

        // 主动断开房间连接并清空会话缓存，防止后续房间意外断开时误重连已离开的房间
        ServiceLocator.ClientService.LeaveRoom();

        coordinator.ExitBattle();
        _battleCoordinator = null;
        coordinator.QueueFree();

        // 恢复前厅 UI（FrontUI 容器 + 大厅面板）
        _frontLayer?.ExitBattle();

        MainSceneLog.ExitBattle_ExitedBattle(_logger);
    }

    /// <summary>战斗会话终结：重连失败或完全断开时退出战斗，避免被困在无响应的战斗画面。</summary>
    private void OnBattleSessionLost()
    {
        if (_battleCoordinator == null || !_battleCoordinator.IsInBattle)
            return;
        MainSceneLog.OnBattleSessionLost_Message(_logger);
        ExitBattle();
    }

    // =============================================================
    // 回放装配
    // =============================================================

    /// <summary>
    /// 启动回放：实例化回放组装场景并加载记录，成功返回 <c>Result.Success</c> 供入口面板决定导航去向。
    /// 本层拒绝与引擎门控不通过都以错误交回调用方提示，失败即回收场景，不留半启动态。
    /// </summary>
    public ErrorOr<Success> StartReplay(ReplayRecording recording)
    {
        if (_replayCoordinator != null)
        {
            MainSceneLog.StartReplay_Message(_logger);
            return MainSceneErrors.AssemblyBusy("回放");
        }
        if (_replayAssembleScene == null)
            return MainSceneErrors.AssemblySceneMissing("回放");

        var replay = _replayAssembleScene.Instantiate<ReplayCoordinator>();
        AddChild(replay);
        replay.ReplayStarted += OnReplayStarted;
        replay.ReplayFinished += OnReplayFinished;
        var loaded = replay.LoadReplay(recording);
        if (loaded.IsError)
        {
            // 门控原因由回放编排层记录并随错误带出，这里只回收场景
            replay.QueueFree();
            return loaded.FirstError;
        }

        _replayCoordinator = replay;
        return Result.Success;
    }

    /// <summary>回放启动：隐藏前厅图层。</summary>
    private void OnReplayStarted() => _frontLayer?.EnterReplay();

    /// <summary>回放结束：释放回放组装场景并恢复前厅。</summary>
    private void OnReplayFinished()
    {
        var replay = _replayCoordinator;
        if (replay == null)
            return;

        _replayCoordinator = null;
        replay.ReplayStarted -= OnReplayStarted;
        replay.ReplayFinished -= OnReplayFinished;
        replay.QueueFree();
        _frontLayer?.ExitReplay();
    }

    /// <summary>
    /// 节点退出场景树：取消战斗服务事件订阅。
    /// </summary>
    public override void _ExitTree()
    {
        ServiceLocator.ClientService.OnBattleStarted -= OnBattleStarted;
        ServiceLocator.ClientService.OnBattleSessionLost -= OnBattleSessionLost;
    }
}
