using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Common;

public class SpareChange()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move)
    ];

    protected override bool IsPlayable =>
        base.IsPlayable &&
        Owner?.GetRelic<ZidaneRelicBase>()?.StoredGil >= 40;
    
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var relic = Owner?.GetRelic<ZidaneRelicBase>();

            return relic != null &&
                   Math.Max(0, relic.StoredGil - 40) < 100;
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Owner.Relics
            .OfType<ZidaneRelicBase>()
            .FirstOrDefault();

        relic?.SpendGil(40);
        SfxCmd.Play(PlayerCmd.goldMediumSfx);

        bool doubleHit =
            relic != null &&
            relic.StoredGil < 100;

        if (doubleHit)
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
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}