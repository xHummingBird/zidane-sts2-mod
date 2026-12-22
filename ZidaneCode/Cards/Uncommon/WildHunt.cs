using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class WildHunt() : ZidaneCard(
    0,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    protected override bool HasEnergyCostX => true;
    
    protected override bool ShouldGlowGoldInternal =>
        (Owner?.Creature?.GetPower<AgilityPower>()?.Amount ?? 0) >= 15;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int agility =
            Owner?.Creature?.GetPower<AgilityPower>()?.Amount ?? 0;

        int hitCount =
            ResolveEnergyXValue() + (agility >= 15 ? 1 : 0);

        if (hitCount <= 0)
            return;

        await ZidaneAttackAnimations.StormRandom(
            this,
            choiceContext,
            play,
            hitCount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}