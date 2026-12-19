using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Powers;

public class TrancePower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var ownerCreature = Owner;
        var zidane = Owner?.Player.Character as Character.Zidane;
        if (ownerCreature != null && zidane != null)
        {
            AudioHelper.PlayRandomTrance();
            zidane.PlayAnimation(ownerCreature, "transform");
            SfxCmd.Play("res://Zidane/sfx/trance_2.wav", 0.7f);
            await Task.Delay(67);
            SfxCmd.Play("res://Zidane/sfx/trance_1.wav", 0.7f);
            await Task.Delay(1000);
            zidane.PlayAnimation(ownerCreature, "idle");
        }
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

        // Reset Trance only when the final turn expires.
        if (Owner.GetPowerAmount<TrancePower>() <= 1)
        {
            TranceManager.Reset(Owner.Player);
        }

        await PowerCmd.Decrement(this);
    }
}