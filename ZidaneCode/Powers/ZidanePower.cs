using BaseLib.Abstracts;
using BaseLib.Extensions;
using Zidane.ZidaneCode.Extensions;
using Godot;

namespace Zidane.ZidaneCode.Powers;

public abstract class ZidanePower : CustomPowerModel
{
    //Loads from Zidane/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}