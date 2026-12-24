using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class SyphonArmor()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Uncommon,
        TargetType.AnyEnemy),
        IStealCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(30),
        new BlockVar(7, ValueProp.Move)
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
            this,
            play,
            DynamicVars["Gil"].IntValue);

        if (play.Target == null)
            return;

        decimal blockAmount = DynamicVars.Block.PreviewValue;

        await CommonActions.CardBlock(this, play);

        if (play.Target.Block > 0)
        {
            await CreatureCmd.LoseBlock(
                choiceContext,
                play.Target,
                blockAmount,
                Owner.Creature);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(20);
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
