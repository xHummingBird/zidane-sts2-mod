using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class StormImpulse() : ZidaneCard(
    1,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new CalculationBaseVar(0m),
        new CalculationExtraVar(1m),

        new CalculatedHitCountVar("CalculatedHits")
            .WithMultiplier(
                (CardModel card, Creature? target) =>
                    CombatManager.Instance.History
                        .CardPlaysFinished.Count(entry =>
                            entry.HappenedThisTurn(card.CombatState) &&
                            entry.CardPlay.Card.Type == CardType.Attack &&
                            entry.CardPlay.Player == card.Owner))
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner != null &&
        CombatState != null &&
        CombatManager.Instance.History.CardPlaysFinished.Any(entry =>
            entry.HappenedThisTurn(CombatState) &&
            entry.CardPlay.Card.Type == CardType.Attack &&
            entry.CardPlay.Player == Owner);

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target == null)
            return;

        int hitCount = (int)
            ((CalculatedVar)DynamicVars["CalculatedHits"])
                .Calculate(play.Target);

        if (hitCount <= 0)
            return;

        await ZidaneAttackAnimations.Storm(
            this,
            choiceContext,
            play,
            hitCount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}