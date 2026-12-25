using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Common;

public class Pickpocket()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Common,
        TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(30),
        new PowerVar<WeakPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal,
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // Steal Gil using the shared animation.
        await ZidaneStealAnimations.Steal(
            choiceContext,
            this,
            play,
            DynamicVars["Gil"].IntValue);

        // Apply Weak after Zidane retreats.
        if (play.Target == null)
            return;

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            play.Target,
            DynamicVars.Weak.IntValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(10);
        DynamicVars.Weak.UpgradeValueBy(1m);
    }
}