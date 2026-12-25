using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Common;

public class StealGil()
    : ZidaneCard(
        0,
        CardType.Skill,
        CardRarity.Common,
        TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(50)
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
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(20);
    }
}