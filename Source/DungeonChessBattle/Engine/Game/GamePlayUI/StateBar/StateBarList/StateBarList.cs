using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Game.Common;
using DungeonChessBattle.Game.BattleScene;
using Godot;

using DungeonChessBattle.Game.GamePlayUI.StateBar.StateBarClickable;
namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBarList;

/// <summary>
/// 状态条列表容器，按阵营展示所有单位的迷你状态条。
/// 每帧从战斗会话上下文直读单位集合与本地阵营，签名变化时重建列表。
/// </summary>
public partial class StateBarList : Control
{
    /// <summary>导出引用集合节点。</summary>
    public StateBarListInterRefs? InterRefs
    {
        get; private set;
    }

    private StateBarListInterRefs InterRefsOrThrow =>
        InterRefs ?? throw new InvalidOperationException("[StateBarList] InterRefs has not been initialized.");

    /// <summary>战斗会话上下文引用，提供单位集合并向下传递给可点击状态条做聚焦与着色。</summary>
    [Export]
    private BattleSessionContext? _sessionRef;

    /// <summary>可点击状态条缓存，键为单位网络实体 ID，仅在单位增删时建/删条。</summary>
    private readonly CacheSynchronizer<ushort, IBattleUnitView, ClickableStateBar> _bars;

    /// <summary>过滤后仅含本地阵营单位的源列表，Sync 每帧复用避免分配。</summary>
    private readonly List<IBattleUnitView> _filteredUnits = [];

    /// <summary>构造函数：注入键提取、创建、移除与更新回调。</summary>
    public StateBarList()
    {
        _bars = new(GetKey, CreateBar, RemoveBar, UpdateBar);
    }

    /// <summary>
    /// 节点就绪：获取引用集合节点。
    /// </summary>
    public override void _Ready()
    {
        InterRefs = GetNode<StateBarListInterRefs>("StateBarListInterRefs");
    }

    /// <summary>提取单位网络实体 ID 作为条键。</summary>
    private static ushort GetKey(IBattleUnitView unit) => unit.UnitId;

    /// <summary>创建可点击状态条并挂载到列表容器。</summary>
    private ClickableStateBar CreateBar()
    {
        var bar = InterRefsOrThrow.ClickableStateBarPKS?.Instantiate<ClickableStateBar>()
            ?? throw new InvalidOperationException("[StateBarList] ClickableStateBarPKS is not assigned or instantiation failed.");
        var container = InterRefsOrThrow.VBoxContainerRef
            ?? throw new InvalidOperationException("[StateBarList] VBoxContainerRef is not assigned.");
        bar.SessionRef = _sessionRef;
        container.AddChild(bar);
        return bar;
    }

    /// <summary>移除可点击状态条。</summary>
    private static void RemoveBar(ClickableStateBar bar) => bar.QueueFree();

    /// <summary>更新可点击状态条绑定的单位。</summary>
    private static void UpdateBar(ClickableStateBar bar, IBattleUnitView unit) => bar.BindUnitState(unit);

    /// <summary>
    /// 每帧直读单位集合，过滤本地阵营后同步状态条缓存，单位增删时自动建/删条。
    /// </summary>
    /// <param name="delta">距上一帧的秒数。</param>
    public override void _Process(double delta)
    {
        var session = _sessionRef;
        if (session == null || InterRefs == null)
            return;

        _filteredUnits.Clear();
        if (session.LocalUnit?.Camps is { Count: > 0 } localCamps)
            foreach (var unit in session.Units.Where(u => u.Camps.Any(camp => localCamps.Contains(camp))))
                _filteredUnits.Add(unit);
        _bars.Sync(_filteredUnits);
    }
}
