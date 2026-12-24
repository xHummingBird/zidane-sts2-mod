using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Rare;

public class YouAreNotAlone() : ZidaneCard(
    3,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AllEnemies)
{
    // =============================================================
    // DYNAMIC VARS
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(20m, ValueProp.Move)
    ];

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (IsClone)
            return Task.CompletedTask;

        int cardsPlayedThisTurn =
            CombatManager.Instance.History.CardPlaysFinished.Count(
                entry =>
                    entry.CardPlay.Card.Owner == Owner &&
                    entry.HappenedThisTurn(CombatState));

        ReduceCostBy(cardsPlayedThisTurn);

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        ReduceCostBy(1);

        return Task.CompletedTask;
    }

    private void ReduceCostBy(int amount)
    {
        if (amount <= 0)
            return;

        EnergyCost.AddThisTurn(-amount);
    }

    // =============================================================
    // RANDOM SELECTION
    // =============================================================

    private int SelectAttack(int count)
    {
        Rng rng = Owner.RunState.Rng.CombatTargets;

        return rng.NextInt(0, count);
    }

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int enemyCount =
            CombatState.HittableEnemies.Count;

        if (enemyCount == 0)
            return;

        // Non-Zidane fallback: AoE damage without animation.
        if (Owner?.Character is not Character.Zidane)
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(this, play)
                .TargetingAllOpponents(CombatState)
                .WithNoAttackerAnim()
                .Execute(choiceContext);

            return;
        }

        if (enemyCount == 1)
        {
            // All seven party members.
            int selection = SelectAttack(7);

            switch (selection)
            {
                case 0:
                    await YouAreNotAloneAttacks.Quina(
                        this, choiceContext, play);
                    break;

                case 1:
                    await YouAreNotAloneAttacks.Freya(
                        this, choiceContext, play);
                    break;

                case 2:
                    await YouAreNotAloneAttacks.Amarant(
                        this, choiceContext, play);
                    break;

                case 3:
                    await YouAreNotAloneAttacks.Eiko(
                        this, choiceContext, play);
                    break;

                case 4:
                    await YouAreNotAloneAttacks.Steiner(
                        this, choiceContext, play);
                    break;

                case 5:
                    await YouAreNotAloneAttacks.Garnet(
                        this, choiceContext, play);
                    break;

                case 6:
                    await YouAreNotAloneAttacks.Vivi(
                        this, choiceContext, play);
                    break;
            }
        }
        else
        {
            // AoE party-member animations.
            int selection = SelectAttack(3);

            switch (selection)
            {
                case 0:
                    await YouAreNotAloneAttacks.Steiner(
                        this, choiceContext, play);
                    break;

                case 1:
                    await YouAreNotAloneAttacks.Garnet(
                        this, choiceContext, play);
                    break;

                case 2:
                    await YouAreNotAloneAttacks.Vivi(
                        this, choiceContext, play);
                    break;
            }
        }
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}