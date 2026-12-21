using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Cards.Ancient;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Powers;

public class TranceReadyPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    // =============================================================
    // FIND TRANCE CARDS
    // =============================================================

    private IEnumerable<CardModel> GetTranceCards()
    {
        return Owner.Player.PlayerCombatState?
            .AllCards
            .OfType<Trance>()
            ?? Enumerable.Empty<Trance>();
    }

    // =============================================================
    // WHEN POWER IS APPLIED
    // =============================================================

    public override async Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        var existingCard = GetTranceCards()
            .FirstOrDefault();

        Flash();

        if (existingCard == null)
        {
            var card =
                CombatState.CreateCard<Trance>(
                    Owner.Player);

            if (Owner.Player.GetRelic<Exploda>() != null)
                CardCmd.Upgrade(card);
            
            await CardPileCmd.AddGeneratedCardToCombat(
                card,
                PileType.Hand,
                Owner.Player);
        }
        else if (existingCard.Pile?.Type != PileType.Hand)
        {
            if (Owner.Player.GetRelic<Exploda>() != null)
                CardCmd.Upgrade(existingCard);
            await CardPileCmd.Add(
                existingCard,
                PileType.Hand);
        }
    }

    // =============================================================
    // START OF TURN
    // =============================================================

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Side)
            return;

        var playerState =
            Owner.Player.PlayerCombatState;

        if (playerState == null)
            return;

        var tranceCards = GetTranceCards()
            .Where(card =>
                card.Pile?.Type != PileType.Hand)
            .ToList();

        if (tranceCards.Count == 0)
            return;

        Flash();
        
        foreach (var card in tranceCards)
            if (Owner.Player.GetRelic<Exploda>() != null)
                CardCmd.Upgrade(card);
        
        await CardPileCmd.Add(
            tranceCards,
            PileType.Hand);
    }
}