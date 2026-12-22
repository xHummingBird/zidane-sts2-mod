using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Rare;

public class SoulSteal()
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
        // ATTACK WITH STEAL VFX
        AttackCommand attack =
            await ZidaneAttackAnimations.Strike(
                this,
                choiceContext,
                play,
                stealVfx: true);

        // STEAL GIL
        Owner.GetRelic<ZidaneRelicBase>()?
            .StealGil(DynamicVars["Gil"].IntValue);

        // TOTAL DAMAGE DEALT
        decimal damageDealt =
            attack.Results
                .SelectMany(results => results)
                .Sum(result =>
                    result.TotalDamage +
                    result.OverkillDamage);

        // HEAL EQUAL TO DAMAGE DEALT
        if (damageDealt > 0)
        {
            await CreatureCmd.Heal(
                Owner.Creature,
                damageDealt);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}