using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Common;
using Zidane.ZidaneCode.Cards.Rare;
using Zidane.ZidaneCode.Cards.Token;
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
    
    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner)
            return 0m;

        if (cardSource is not FreeEnergy)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        return Amount;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        DisplayAmountChanged -= UpdateCritDamage;

        return Task.CompletedTask;
    }
    
    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card is not QuickStrike)
            return false;

        if (card.Owner.Creature != Owner)
            return false;

        if (Amount < 10)
            return false;

        if (card.Pile?.Type is not (PileType.Hand or PileType.Play))
            return false;

        modifiedCost = 0m;
        return true;
    }
    
    public override decimal ModifyBlockAdditive(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource is not SpeedMaster)
            return 0m;

        if (cardSource.Owner.Creature != Owner)
            return 0m;

        if (!props.IsPoweredCardOrMonsterMoveBlock())
            return 0m;

        return Amount;
    }
}