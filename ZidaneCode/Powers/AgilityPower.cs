using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class AgilityPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DecimalVar("CritDamage", 0m)
    ];

    public override Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        UpdateCritDamage();

        DisplayAmountChanged -= UpdateCritDamage;
        DisplayAmountChanged += UpdateCritDamage;

        return Task.CompletedTask;
    }

    private void UpdateCritDamage()
    {
        DynamicVars["CritDamage"].BaseValue =
            Amount * 0.5m;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        DisplayAmountChanged -= UpdateCritDamage;

        return Task.CompletedTask;
    }
}