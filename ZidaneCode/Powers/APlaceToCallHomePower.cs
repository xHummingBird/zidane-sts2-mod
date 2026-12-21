using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class APlaceToCallHomePower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner.Player)
            return;

        IReadOnlyList<CardModel> pool =
            player.Character.CardPool
                .GetUnlockedCards(
                    player.UnlockState,
                    player.RunState.CardMultiplayerConstraint)
                .Where(card =>
                    card is IStealCard ||
                    card is IThieveryCard)
                .Where(card =>
                    card.Rarity != CardRarity.Basic &&
                    card.Rarity != CardRarity.Ancient &&
                    card.Rarity != CardRarity.Token)
                .ToList();

        if (pool.Count == 0)
            return;

        CardModel[] cards = new CardModel[Amount];

        Rng rng =
            player.RunState.Rng.CombatCardGeneration;

        for (int i = 0; i < Amount; i++)
        {
            CardModel card =
                CardFactory.GetDistinctForCombat(
                    player,
                    pool,
                    1,
                    rng).First();

            CardCmd.ApplyKeyword(
                card,
                CardKeyword.Exhaust);

            cards[i] = card;
        }

        Flash();

        await CardPileCmd.AddGeneratedCardsToCombat(
            cards,
            PileType.Hand,
            player);
    }
}