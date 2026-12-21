using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Powers;

public class BanditPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player)
            return Task.CompletedTask;

        if (cardPlay.Card is not IStealCard)
            return Task.CompletedTask;

        var relic = Owner.Player.Relics
            .OfType<ZidaneRelicBase>()
            .FirstOrDefault();

        if (relic == null)
            return Task.CompletedTask;

        Flash();

        relic.GainGil(Amount);

        return Task.CompletedTask;
    }
}