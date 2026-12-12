using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Mechanics;

public partial class GilDisplay : ZidaneResourceDisplay
{
    protected override string ScenePath =>
        "res://Zidane/scenes/gil_display.tscn";

    protected override string TexturePath =>
        "res://Zidane/images/charui/gil_ui.png";

    protected override Vector2 DisplayPosition =>
        new(75f, -50f);

    protected override Vector2 LabelOffset =>
        new(0f, 17);

    protected override Vector2 TipOffset =>
        new(-145f, -310f);

    protected override int FontSize => 22;

    protected override IHoverTip HoverTip =>
        ZidaneStaticHoverTips.Gil;

    protected override decimal MaximumValue =>
        Relic?.MaxGil ?? 500;

    protected override Color FullColor =>
        new("ffd700");

    protected override decimal GetValue()
    {
        return Relic?.StoredGil ?? 0m;
    }
}