using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Zidane.ZidaneCode.Relics;

public class CinnasHammer : ZidaneRelic
{
    private bool _triggeredThisCombat;

    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override Task BeforeCombatStart()
    {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner || _triggeredThisCombat)
            return;

        _triggeredThisCombat = true;

        CardModel? card =
            CardFactory.GetDistinctForCombat(
                Owner,
                Owner.Character.CardPool.GetUnlockedCards(
                    Owner.UnlockState,
                    Owner.RunState.CardMultiplayerConstraint)
                    .Where(c => c.Type == CardType.Power),
                1,
                Owner.RunState.Rng.CombatCardGeneration)
            .FirstOrDefault();

        if (card == null)
            return;

        CardCmd.ApplyKeyword(
            card,
            CardKeyword.Retain);

        Flash();

        await CardPileCmd.AddGeneratedCardToCombat(
            card,
            PileType.Hand,
            Owner);
    }
}