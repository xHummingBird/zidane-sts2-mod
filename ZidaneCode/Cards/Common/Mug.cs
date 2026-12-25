using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Common;

public class Mug()
    : ZidaneCard(
            1,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4, ValueProp.Move),
        new GilVar(30)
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
        await ZidaneAttackAnimations.Strike(
            this,
            choiceContext,
            play,
            stealVfx: true);

        var relic = Owner.GetRelic<ZidaneRelicBase>();

        if (relic == null || play.Target == null)
            return;

        int baseGil =
            DynamicVars["Gil"].IntValue;

        int gilStolen =
            relic.GetStealAmount(baseGil);

        // STEAL GIL
        relic.GainGil(gilStolen);

        // DEAL 10% OF GIL STOLEN AS UNPOWERED DAMAGE
        await CreatureCmd.Damage(
            choiceContext,
            play.Target,
            gilStolen / 10m,
            ValueProp.Unpowered,
            this,
            play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars["Gil"].UpgradeValueBy(20);
    }
}