using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Zidane.ZidaneCode.Character;
using Zidane.ZidaneCode.Extensions;
using Godot;

namespace Zidane.ZidaneCode.Relics;

[Pool(typeof(ZidaneRelicPool))]
public abstract class ZidaneRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".BigRelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}