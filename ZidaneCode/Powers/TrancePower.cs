using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Cards.Ancient;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Powers;

public class TrancePower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private IEnumerable<ReverseGaia> GetReverseGaiaCards()
    {
        return Owner.Player.PlayerCombatState?
            .AllCards
            .OfType<ReverseGaia>()
            ?? Enumerable.Empty<ReverseGaia>();
    }

    private async Task ReturnReverseGaiaToHand()
    {
        var existingCard =
            GetReverseGaiaCards().FirstOrDefault();

        if (existingCard == null)
        {
            var card =
                CombatState.CreateCard<ReverseGaia>(
                    Owner.Player);

            if (Owner.Player.GetRelic<UltimaWeapon>() != null)
                CardCmd.Upgrade(card);

            await CardPileCmd.AddGeneratedCardToCombat(
                card,
                PileType.Hand,
                Owner.Player);

            return;
        }

        if (Owner.Player.GetRelic<UltimaWeapon>() != null &&
            !existingCard.IsUpgraded)
        {
            CardCmd.Upgrade(existingCard);
        }

        if (existingCard.Pile?.Type != PileType.Hand)
        {
            await CardPileCmd.Add(
                existingCard,
                PileType.Hand);
        }
    }

    public override async Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        var ownerCreature = Owner;
        var zidane =
            Owner?.Player.Character as Character.Zidane;

        if (ownerCreature != null && zidane != null)
        {
            AudioHelper.PlayRandomTrance();

            zidane.PlayAnimation(
                ownerCreature,
                "transform");

            SfxCmd.Play(
                "res://Zidane/sfx/trance_2.wav",
                0.7f);

            await Task.Delay(67);

            SfxCmd.Play(
                "res://Zidane/sfx/trance_1.wav",
                0.7f);

            await Task.Delay(1000);

            zidane.PlayAnimation(
                ownerCreature,
                "idle");
        }

        await ReturnReverseGaiaToHand();
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Side)
            return;

        await ReturnReverseGaiaToHand();
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != Owner.Side)
            return;

        if (!participants.Contains(Owner))
            return;

        if (Owner.GetPowerAmount<TrancePower>() <= 1)
        {
            TranceManager.Reset(Owner.Player);
        }

        await PowerCmd.Decrement(this);
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        TranceManager.Reset(oldOwner.Player);

        if (oldOwner.Player?.Character is Character.Zidane zidane)
        {
            zidane.PlayAnimation(
                oldOwner,
                "idle");
        }

        var reverseGaiaCards = oldOwner.Player?.PlayerCombatState?
            .AllCards
            .OfType<ReverseGaia>()
            .Where(card => card.Pile?.Type != PileType.Exhaust)
            .ToList();

        if (reverseGaiaCards == null)
            return;

        foreach (var card in reverseGaiaCards)
        {
            await CardCmd.Exhaust(
                new ThrowingPlayerChoiceContext(),
                card);
        }
    }
}