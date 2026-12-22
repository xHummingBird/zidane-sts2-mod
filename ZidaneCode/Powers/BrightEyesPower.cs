using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class BrightEyesPower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private int _appliedCritChance;

    public override Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        var player = Owner.Player;

        _appliedCritChance = (int)Math.Round(CritManager.GetCritical(player));
        CritManager.AddCriticalChance(player, _appliedCritChance);

        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player != null)
            CritManager.RemoveCriticalChance(oldOwner.Player, _appliedCritChance);

        return Task.CompletedTask;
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

        await PowerCmd.Decrement(this);
    }
}
