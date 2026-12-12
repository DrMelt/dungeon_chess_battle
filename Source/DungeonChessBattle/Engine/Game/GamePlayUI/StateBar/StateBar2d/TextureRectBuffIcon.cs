using System.Globalization;
using DungeonChessBattle.Battle.Contracts.Buffs;
using DungeonChessBattle.Battle.Contracts.Combat;
using DungeonChessBattle.Game.Services;
using Godot;
using Microsoft.Extensions.Logging;

namespace DungeonChessBattle.Game.GamePlayUI.StateBar.StateBar2d;

/// <summary>
/// Buff 图标控件，展示单个 Buff 的图标、持续时间与层数，并区分来源颜色。
/// 数据源为 Buff 视图（<see cref="IBuffView"/>），图标按 Buff 键取自展示取数入口。
/// </summary>
public partial class TextureRectBuffIcon : TextureRect
{
    /// <summary>日志记录器。</summary>
    private static readonly ILogger<TextureRectBuffIcon> _logger = ServiceLocator.GetLogger<TextureRectBuffIcon>();

    /// <summary>来自焦点单位的 Buff 文字颜色（绿色）。</summary>
    [Export]
    private Color fromFocusUnit = new(0.3f, 0.9f, 0.3f, 1);
    /// <summary>来自其他单位的 Buff 文字颜色（灰色）。</summary>
    [Export]
    private Color fromOther = new(0.8f, 0.8f, 0.8f, 1);

    /// <summary>层数标签。</summary>
    [ExportGroup("Internal Parameters")]
    [Export]
    private Label? superpositionsLabelRef;
    /// <summary>持续时间标签。</summary>
    [Export]
    private Label? durationLabelRef;

    /// <summary>当前绑定的 Buff 数据。</summary>
    public IBuffView? BindingBuffData
    {
        get; private set;
    }

    /// <summary>
    /// 节点就绪：校验导出引用是否已赋值。
    /// </summary>
    public override void _Ready()
    {
        if (superpositionsLabelRef == null)
            GamePlayUiLog.Ready_SuperpositionsLabelRefAssigned(_logger);
        if (durationLabelRef == null)
            GamePlayUiLog.Ready_DurationLabelRefAssigned(_logger);
    }

    /// <summary>当前绑定的焦点单位身份视图，用于判断 Buff 来源颜色。</summary>
    private IUnitIdentityView? _focusUnit;

    /// <summary>
    /// 绑定并展示 Buff 信息：设置图标、持续时间、层数及来源颜色。
    /// 同单位且关键字段未变化时跳过，供缓存同步器每帧刷新复用。
    /// </summary>
    /// <param name="buff">要展示的 Buff 视图。</param>
    /// <param name="focusUnit">当前焦点单位身份视图，用于判断 Buff 来源颜色。</param>
    public void SetBuffIcon(IBuffView buff, IUnitIdentityView focusUnit)
    {
        bool contentChanged = !(_focusUnit == focusUnit && SameContent(buff));
        BindingBuffData = buff;
        _focusUnit = focusUnit;

        // 剩余时间标签由 _Process 每帧刷新，不参与短路；仅内容变化时重设图标/层数/颜色。
        if (!contentChanged)
            return;

        if (durationLabelRef == null || superpositionsLabelRef == null)
            return;

        UpdateDurationLabel();
        superpositionsLabelRef.Text = buff.Stacks.ToString(CultureInfo.CurrentCulture);

        durationLabelRef.LabelSettings.FontColor =
            buff.SourceUnitId == focusUnit.UnitId ? fromFocusUnit : fromOther;

        // 节点随 Buff 复用，未声明图标时置空以清除上一个 Buff 的图标
        Texture = ServiceLocator.ModAssets?.Registry.GetBuff(buff.BuffTypeId)?.Icon;
    }

    /// <summary>仅比较决定图标外观的稳定字段；剩余时间经 _Process 每帧刷新，不纳入短路判定。</summary>
    private bool SameContent(IBuffView other) =>
        BindingBuffData != null
        && BindingBuffData.BuffTypeId == other.BuffTypeId
        && BindingBuffData.Stacks == other.Stacks
        && BindingBuffData.SourceUnitId == other.SourceUnitId
        && BindingBuffData.DamageType == other.DamageType;

    /// <summary>每帧按本地剩余时间刷新剩余秒数标签，平滑倒数。</summary>
    public override void _Process(double delta)
    {
        UpdateDurationLabel();
    }

    /// <summary>按本地 Buff 剩余时间刷新剩余秒数标签。</summary>
    private void UpdateDurationLabel()
    {
        if (durationLabelRef == null || _focusUnit == null || BindingBuffData == null)
            return;
        durationLabelRef.Text = BindingBuffData.Remaining.ToString("F0", CultureInfo.CurrentCulture);
    }
}
