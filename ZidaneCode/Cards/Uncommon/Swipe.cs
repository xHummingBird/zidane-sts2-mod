using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class Swipe()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // ATTACK
        AttackCommand attack =
            await ZidaneAttackAnimations.Strike(
                this,
                choiceContext,
                play);

        // TOTAL DAMAGE DEALT
        decimal damageDealt =
            attack.Results
                .SelectMany(results => results)
                .Sum(result =>
                    result.TotalDamage +
                    result.OverkillDamage);

        // GAIN BLOCK EQUAL TO DAMAGE DEALT
        if (damageDealt > 0)
        {
            await CreatureCmd.GainBlock(
                Owner.Creature,
                damageDealt,
                ValueProp.Unpowered,
                play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}