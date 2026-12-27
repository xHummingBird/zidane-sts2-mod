using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Mechanics;

public partial class TranceDisplay : ZidaneResourceDisplay
{
    protected override string ScenePath =>
        "res://Zidane/scenes/trance_display.tscn";

    protected override string TexturePath =>
        Player?.Creature.HasPower<TrancePower>() == true
            ? "res://Zidane/images/charui/trance_full.png"
            : "res://Zidane/images/charui/trance_ui.png";
    
    protected override bool ShouldHideLabel =>
        Player?.Creature.HasPower<TrancePower>() == true;

    protected override Vector2 DisplayPosition =>
        new(-50f, -50f);
    
    protected override Vector2 TipOffset =>
        new(-10f, -430f);
    
    protected override Vector2 LabelOffset =>
        new(0f, 16f);

    protected override int FontSize => 22;

    protected override IHoverTip HoverTip =>
        ZidaneStaticHoverTips.Trance;

    protected override decimal MaximumValue => 100m;

    protected override Color FullColor =>
        new("c060ff");

    protected override decimal GetValue()
    {
        if (Player == null)
            return 0m;

        return TranceManager.GetTrance(Player);
    }
}