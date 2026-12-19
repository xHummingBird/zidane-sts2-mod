using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneStaticHoverTips
{
    public static readonly IHoverTip Critical = new HoverTip(
        new LocString("static_hover_tips", "ZIDANE_CRITICAL.title"),
        new LocString("static_hover_tips", "ZIDANE_CRITICAL.description")
    );

    public static readonly IHoverTip Gil = new HoverTip(
        new LocString("static_hover_tips", "ZIDANE_GIL.title"),
        new LocString("static_hover_tips", "ZIDANE_GIL.description")
    );

    public static readonly IHoverTip Trance = new HoverTip(
        new LocString("static_hover_tips", "ZIDANE_TRANCE.title"),
        new LocString("static_hover_tips", "ZIDANE_TRANCE.description")
    );
    
    public static readonly IHoverTip ThiefSkill = new HoverTip(
        new LocString("static_hover_tips", "ZIDANE_THIEF_SKILL.title"),
        new LocString("static_hover_tips", "ZIDANE_THIEF_SKILL.description")
    );
    
    public static readonly IHoverTip Steal = new HoverTip(
        new LocString("static_hover_tips", "ZIDANE_STEAL.title"),
        new LocString("static_hover_tips", "ZIDANE_STEAL.description")
    );
}