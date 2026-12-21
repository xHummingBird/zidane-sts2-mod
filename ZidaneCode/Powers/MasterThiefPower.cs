using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class MasterThiefPower : ZidanePower
{
    private bool _triggeredThisTurn;

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
            _triggeredThisTurn = false;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player)
            return;

        if (cardPlay.Card is not IStealCard)
            return;

        if (_triggeredThisTurn)
            return;

        _triggeredThisTurn = true;

        Flash();

        await PlayerCmd.GainEnergy(
            Amount,
            Owner.Player);
    }
}