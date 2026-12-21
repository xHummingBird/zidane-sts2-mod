using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Rare;

public class LifeDrain()
    : ZidaneCard(
            2,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new GilVar(60)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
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

        Owner.GetRelic<ZidaneRelicBase>()?
            .StealGil(DynamicVars["Gil"].IntValue);

        // Heal using the actual damage result.
        // Requires damage-result capture from the attack.
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}