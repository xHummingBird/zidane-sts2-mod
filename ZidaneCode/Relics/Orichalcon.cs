using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Relics;

public class Orichalcon : ZidaneRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        if (cardSource is not IThieveryCard &&
            cardSource is not IDyneCard)
            return 1m;

        return 1.25m;
    }
}