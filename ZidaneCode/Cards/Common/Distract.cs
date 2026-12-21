using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Powers;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Common;

public class Distract()
    : ZidaneCard(
        0,
        CardType.Skill,
        CardRarity.Common,
        TargetType.AllEnemies), ITrouble
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TroublePower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TroublePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        foreach (var enemy in CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<TroublePower>(
                choiceContext,
                enemy,
                DynamicVars["TroublePower"].IntValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["TroublePower"].UpgradeValueBy(1);
    }
}
