using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Sacrifice()
    : ZidaneCard(
        0,
        CardType.Skill,
        CardRarity.Rare,
        TargetType.Self),
        IThieveryCard
{
    private bool HasPlayedDyneThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IDyneCard);

    private bool CanActivateDyne =>
        !IsCanonical &&
        Owner?.Creature.HasPower<TrancePower>() == true &&
        !HasPlayedDyneThisTurn;

    protected override bool ShouldGlowGoldInternal =>
        CanActivateDyne;
    
    public override TargetType TargetType =>
        CanActivateDyne
            ? TargetType.AllEnemies
            : TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill,
        HoverTipFactory.FromCard<MeoTwister>(IsUpgraded)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // DYNE
        if (CanActivateDyne)
        {
            var card = CombatState.CreateCard<MeoTwister>(Owner);

            if (IsUpgraded)
                CardCmd.Upgrade(card);
            card.AddKeyword(CardKeyword.Exhaust);
            await CardCmd.AutoPlay(
                choiceContext,
                card,
                null);

            return;
        }

        // SELECT UP TO 2 CARDS
        List<CardModel> selectedCards =
            (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(
                    SelectionScreenPrompt,
                    0,
                    DynamicVars.Cards.IntValue),
                context: choiceContext,
                player: Owner,
                filter: null,
                source: this))
            .ToList();

        // EXHAUST SELECTED CARDS
        foreach (CardModel card in selectedCards)
        {
            await CardCmd.Exhaust(
                choiceContext,
                card);
        }

        // GAIN ENERGY EQUAL TO CARDS EXHAUSTED
        if (selectedCards.Count > 0)
        {
            await PlayerCmd.GainEnergy(
                selectedCards.Count,
                Owner);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}