using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Character;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class Prestidigitation()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Uncommon,
        TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CardModel? card = CardFactory.GetDistinctForCombat(
            Owner,
            ModelDb.Character<Character.Zidane>()
                .CardPool
                .GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                .Where(c =>
                    c is IThieveryCard &&
                    c.Rarity != CardRarity.Basic &&
                    c.Rarity != CardRarity.Ancient &&
                    c.Rarity != CardRarity.Token),
            1,
            Owner.RunState.Rng.CombatCardGeneration)
            .FirstOrDefault();

        if (card == null)
            return;

        if (IsUpgraded)
            CardCmd.Upgrade(card);

        card.SetToFreeThisTurn();

        await CardPileCmd.AddGeneratedCardToCombat(
            card,
            PileType.Hand,
            Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Exhaust);
    }
}