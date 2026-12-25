using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Common;

public class Pilfer()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Common,
        TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(40)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal,
        HoverTipFactory.FromPower<TroublePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int amount = DynamicVars["Gil"].IntValue;

        if (play.Target?.HasPower<TroublePower>() == true)
            amount *= 2;

        await ZidaneStealAnimations.Steal(
            choiceContext,
            this,
            play,
            amount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(10);
    }
}