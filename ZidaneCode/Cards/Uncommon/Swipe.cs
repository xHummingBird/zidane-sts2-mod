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
        await ZidaneAttackAnimations.Strike(
            this,
            choiceContext,
            play);

        // Gain Block equal to actual damage dealt.
        // Requires damage-result capture.
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}