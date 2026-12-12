using MegaCrit.Sts2.Core.Entities.Creatures;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneExtensions
{
    public static bool IsTrance(this Creature creature)
        => creature.HasPower<TrancePower>();
}