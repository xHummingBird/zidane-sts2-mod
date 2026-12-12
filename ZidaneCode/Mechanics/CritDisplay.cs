using System.Globalization;
using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Mechanics;

public partial class CritDisplay : ZidaneResourceDisplay
{
    // =============================================================
    // ASSETS
    // =============================================================

    protected override string ScenePath =>
        "res://Zidane/scenes/crit_display.tscn";

    protected override string TexturePath =>
        "res://Zidane/images/charui/crit_ui.png";

    // =============================================================
    // POSITION
    // =============================================================

    protected override Vector2 DisplayPosition =>
        new(-30f, 90f);

    protected override Vector2 LabelOffset =>
        new(0f, 9f);

    protected override Vector2 TipOffset =>
        new(-80f, -340f);

    protected override int FontSize => 19;

    // =============================================================
    // HOVER TIP
    // =============================================================

    protected override IHoverTip HoverTip =>
        ZidaneStaticHoverTips.Critical;

    // =============================================================
    // CRITICAL
    // =============================================================

    protected override decimal MaximumValue => 100m;

    protected override Color FullColor =>
        new("ffcc44");

    protected override decimal GetValue()
    {
        return Relic?.EffectiveCritChance ?? 25m;
    }

    protected override string FormatValue(decimal value)
    {
        if (value >= 100m)
            return "100%";

        return value.ToString(
            "0.0",
            CultureInfo.InvariantCulture) + "%";
    }
}