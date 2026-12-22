using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Tempest()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5, ValueProp.Move),
        new HitCountVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (IsUpgraded)
        {
            await ZidaneAttackAnimations.Rumble(
                this,
                choiceContext,
                play);
        }
        else
        {
            await ZidaneAttackAnimations.Swift(
                this,
                choiceContext,
                play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(1);
    }
}