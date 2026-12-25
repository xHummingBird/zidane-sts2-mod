using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Basic;

public class Steal()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Basic,
        TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(40),
        new CardsVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await ZidaneStealAnimations.Steal(
            choiceContext,
            this,
            play,
            DynamicVars["Gil"].IntValue);

        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}