using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class HighTidePower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;

        if (card.Owner != Owner.Player)
            return Task.CompletedTask;

        if (card is not IDyneCard)
            return Task.CompletedTask;

        if (!card.IsUpgradable)
            return Task.CompletedTask;

        Flash();

        CardCmd.Upgrade(card);

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player)
            return;

        if (Owner.HasPower<TrancePower>())
            return;

        if (TranceManager.IsFull(player))
            return;

        Flash();

        TranceManager.GainTrance(player, Amount);

        await TranceManager.CheckTranceReady(
            Owner,
            choiceContext,
            Owner,
            null);
    }
}