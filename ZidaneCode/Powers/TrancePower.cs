using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Zidane.ZidaneCode.Powers;

public class TrancePower : ZidanePower
{
    private const string _damageIncrease = "DamageIncrease";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("DamageIncrease", 1.5m),
    ];
    
    public override async Task AfterBlockCleared(Creature creature)
    {
        if (creature == base.Owner)
        {
            Flash();
            await PowerCmd.Decrement(this);
        }
    }
}