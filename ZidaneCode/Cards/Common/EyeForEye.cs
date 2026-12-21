using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Common;

public class EyeForEye()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    private bool CanDoubleHit
    {
        get
        {
            var creature = Owner?.Creature;

            if (creature == null)
                return false;

            return creature.CurrentHp * 100m <
                   creature.MaxHp *
                   DynamicVars["HpThreshold"].BaseValue;
        }
    }

    protected override bool ShouldGlowGoldInternal =>
        CanDoubleHit;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10, ValueProp.Move),
        new DynamicVar("HpThreshold", 30)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var creature = Owner.Creature;

        if (CanDoubleHit)
        {
            await ZidaneAttackAnimations.Swift(
                this,
                choiceContext,
                play);
        }
        else
        {
            await ZidaneAttackAnimations.Strike(
                this,
                choiceContext,
                play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HpThreshold"].UpgradeValueBy(20);
    }
}