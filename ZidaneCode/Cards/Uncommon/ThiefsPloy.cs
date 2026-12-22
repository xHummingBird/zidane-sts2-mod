using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class ThiefsPloy()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Uncommon,
        TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ThiefsPloyPower>(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ThiefsPloyPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Power<ThiefsPloyPower>().BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<ThiefsPloyPower>()
            .UpgradeValueBy(1);
    }
}