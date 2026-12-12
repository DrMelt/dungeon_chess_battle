using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Game.BattleScene;
using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBarClickable;

/// <summary>
/// 迷你状态条组件，展示单个单位的 Buff、血条与施法进度。
/// 鼠标悬停时显示高亮外框，点击时请求选中绑定单位。
/// </summary>
public partial class ClickableStateBar : Control
{

    /// <summary>日志记录器。</summary>
    private static readonly ILogger<ClickableStateBar> _logger = ServiceLocator.GetLogger<ClickableStateBar>();

    /// <summary>导出引用集合节点。</summary>
    public ClickableStateBarInterRefs? InterRefs
    {
        get; private set;
    }

    /// <summary>战斗会话上下文引用，点击状态条时经其请求选中绑定单位。</summary>
    public BattleSessionContext? SessionRef
    {
        get; set;
    }

    /// <summary>鼠标是否悬停在该状态条上。</summary>
    private bool mouseOn;

    /// <summary>当前绑定的单位只读视图。</summary>
    private IBattleUnitView? bindingUnit;

    /// <summary>
    /// 节点就绪：获取引用集合，并监听鼠标悬停与左键点击事件。
    /// </summary>
    public override void _Ready()
    {
        InterRefs = GetNode<ClickableStateBarInterRefs>("ClickableStateBarInterRefs");
        MouseEntered += () =>
        {
            mouseOn = true;
            if (InterRefs?.OutlineRef != null)
                InterRefs.OutlineRef.Visible = true;
        };
        MouseExited += () =>
        {
            mouseOn = false;
            if (InterRefs?.OutlineRef != null)
                InterRefs.OutlineRef.Visible = false;
        };
        GuiInput += OnGuiInput;
    }

    /// <summary>
    /// 处理鼠标左键点击，请求选中当前绑定的单位并消费事件。
    /// </summary>
    /// <param name="event">输入事件。</param>
    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseBtn
            && mouseBtn.ButtonIndex == MouseButton.Left
            && mouseBtn.Pressed
            && bindingUnit != null)
        {
            if (SessionRef == null)
                GamePlayUiLog.OnGuiInput_SessionRefAssigned(_logger);
            else
                SessionRef.SetLocalFocusTarget(bindingUnit.UnitId);
            AcceptEvent();
        }
    }

    /// <summary>
    /// 绑定要展示的单位视图。
    /// </summary>
    /// <param name="unit">目标单位只读视图。</param>
    public void BindUnitState(IBattleUnitView unit)
    {
        bindingUnit = unit;
    }

    /// <summary>
    /// 每帧刷新子组件的单位展示。
    /// </summary>
    /// <param name="delta">距上一帧的秒数。</param>
    public override void _Process(double delta)
    {
        if (InterRefs == null || bindingUnit == null)
            return;
        InterRefs.ContainerBuffsRef?.UpdateUIWithUnit(bindingUnit);
        InterRefs.HpStateBarRef?.UpdateUIWithUnit(bindingUnit, SessionRef);
        InterRefs.SkillProgressBarRef?.UpdateUIWithUnit(bindingUnit);
    }
}
