using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class DualWieldPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override int ModifyCardPlayCount(
        CardModel card,
        Creature? target,
        int playCount)
    {
        if (card.Owner.Creature != Owner)
            return playCount;

        if (card.Type != CardType.Attack)
            return playCount;

        if (card is IDyneCard)
            return playCount;

        int attacksPlayedThisTurn =
            CombatManager.Instance.History.CardPlaysStarted.Count(
                entry =>
                    entry.Actor == Owner &&
                    entry.CardPlay.IsFirstInSeries &&
                    entry.HappenedThisTurn(CombatState) &&
                    entry.CardPlay.Card.Type == CardType.Attack &&
                    entry.CardPlay.Card is not IDyneCard);

        if (attacksPlayedThisTurn >= Amount)
            return playCount;

        return playCount + 1;
    }

    public override Task AfterModifyingCardPlayCount(
        CardModel card)
    {
        Flash();

        return Task.CompletedTask;
    }
}